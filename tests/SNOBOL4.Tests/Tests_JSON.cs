using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_JSON : TestBase {
        const string bslash = "\\", tabch = "\t", lf = "\n", cr = "\r", dq = "\"", dig = "0123456789", hex = "0123456789abcdefABCDEF";
        static string _jxn = "", _jxk = "", _jxs = "";
        static readonly List<object?> vs = new();
        static readonly List<string> ks = new();
        static readonly Stack<(int vb, int kb)> frames = new();
        static int dep, maxdep, nObj, nArr, nStr, nInt, nReal, nBool, nNull;
        static readonly Dictionary<char, string> esc = new() { ['"'] = dq, ['\\'] = bslash, ['/'] = "/", ['b'] = "\b", ['f'] = "\f", ['n'] = lf, ['r'] = cr, ['t'] = tabch };
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string jdec(string s) {
            if (s.IndexOf('\\') < 0) return s;
            var r = new StringBuilder();
            for (int i = 0; i < s.Length; i++) {
                if (s[i] != '\\') r.Append(s[i]);
                else if (s[++i] == 'u') { r.Append((char)int.Parse(s.Substring(i + 1, 4), NumberStyles.HexNumber)); i += 4; }
                else r.Append(esc[s[i]]);
            }
            return r.ToString();
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static void init() { vs.Clear(); ks.Clear(); frames.Clear(); dep = maxdep = nObj = nArr = nStr = nInt = nReal = nBool = nNull = 0; }
        static void pobj() { dep++; maxdep = Math.Max(dep, maxdep); frames.Push((vs.Count, ks.Count)); }
        static void parr() => pobj();
        static void ekey() => ks.Add(jdec(_jxk));
        static void estr() { nStr++; vs.Add(jdec(_jxs)); }
        static void etru() { nBool++; vs.Add(true); }
        static void efal() { nBool++; vs.Add(false); }
        static void enul() { nNull++; vs.Add(null); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static void eobj() {
            var (vb, kb) = frames.Pop();
            var t = new Dictionary<string, object?>();
            for (int i = 0; i < vs.Count - vb; i++) t[ks[kb + i]] = vs[vb + i];
            vs.RemoveRange(vb, vs.Count - vb);
            ks.RemoveRange(kb, ks.Count - kb);
            dep--;
            nObj++;
            vs.Add(t);
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static void earr() { var (vb, _) = frames.Pop(); var a = vs.GetRange(vb, vs.Count - vb); vs.RemoveRange(vb, vs.Count - vb); dep--; nArr++; vs.Add(a); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static void @enum() {
            if (_jxn.IndexOfAny(new[] { '.', 'e', 'E' }) < 0) { nInt++; vs.Add(long.Parse(_jxn, CultureInfo.InvariantCulture)); }
            else { nReal++; vs.Add(double.Parse(_jxn, CultureInfo.InvariantCulture)); }
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN js_ws           = FENCE(SPAN(" " + tabch + lf + cr) | ε());
        static readonly PATTERN js_escape       = σ(bslash)
                                                + ( ANY(dq + "/bfnrt" + bslash)
                                                  | σ("u") + ANY(hex) + ANY(hex) + ANY(hex) + ANY(hex)
                                                  );
        static readonly PATTERN js_chunk        = BREAK(dq + bslash + lf + cr);
        static readonly PATTERN js_strbody      = js_chunk + ARBNO(js_escape + js_chunk);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN js_number       = ( FENCE(σ("-") | ε())
                                                    + (σ("0") | ANY("123456789") + FENCE(SPAN(dig) | ε()))
                                                    + FENCE(σ(".") + SPAN(dig) | ε())
                                                    + FENCE(ANY("eE") + FENCE(ANY("+-") | ε()) + SPAN(dig) | ε())
                                                  ) % (v => _jxn = v);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN js_key          = σ(dq) + js_strbody % (v => _jxk = v) + σ(dq) + λ(ekey);
        static readonly PATTERN js_string       = σ(dq) + js_strbody % (v => _jxs = v) + σ(dq) + λ(estr);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN js_member       = js_ws + js_key + js_ws + σ(":") + ζ(() => js_element);
        static readonly PATTERN js_object       = σ("{") + λ(pobj)
                                                + (js_member + ARBNO(σ(",") + js_member) | js_ws)
                                                + σ("}") + λ(eobj) + FENCE();
        static readonly PATTERN js_array        = σ("[") + λ(parr)
                                                + (ζ(() => js_element) + ARBNO(σ(",") + ζ(() => js_element)) | js_ws)
                                                + σ("]") + λ(earr) + FENCE();
        static readonly PATTERN js_value        = js_string
                                                | js_number + λ(@enum)
                                                | js_object
                                                | js_array
                                                | σ("true") + λ(etru)
                                                | σ("false") + λ(efal)
                                                | σ("null") + λ(enul)
                                                ;
        static readonly PATTERN js_element      = js_ws + ζ(() => js_value) + js_ws;
        static readonly PATTERN js_json         = POS(0) + λ(init) + js_element + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static bool Parse(string src, out object? root) { root = null; if (Engine.FULLMATCH(src, js_json) == null) return false; root = vs[0]; return true; }
        static object? Root(string src) { Assert.True(Parse(src, out var root), "JSON match failed"); return root; }
        static string DataType(object? v) => v switch { Dictionary<string, object?> => "jobj", List<object?> => "ARRAY", long => "INTEGER", double => "REAL", _ => "STRING" };
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string Report(string src) {
            if (!Parse(src, out var root)) return "Pattern match failed\n";
            return $"input bytes={Encoding.UTF8.GetByteCount(src)}\nroot={DataType(root)}\nobjects={nObj}\narrays={nArr}\nstrings={nStr}\nintegers={nInt}\nreals={nReal}\n"
                 + $"booleans={nBool}\nnulls={nNull}\nmaxdepth={maxdep}\n";
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        const string json_in = "{\"name\":\"SNOBOL4\",\"version\":4,\"tags\":[\"string\",\"pattern\"],\"active\":true,\"score\":null}\n";
        const string json_out = "input bytes=86\nroot=jobj\nobjects=1\narrays=1\nstrings=3\nintegers=1\nreals=0\nbooleans=1\nnulls=1\nmaxdepth=2\n";
        const string citm_out = "input bytes=1727204\nroot=jobj\nobjects=10937\narrays=10451\nstrings=735\nintegers=14392\nreals=0\nbooleans=0\nnulls=1263\nmaxdepth=8\n";
        const string twitter_out = "input bytes=631514\nroot=jobj\nobjects=1264\narrays=1050\nstrings=4754\nintegers=2108\nreals=1\nbooleans=2791\nnulls=1946\nmaxdepth=10\n";
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void json_in_matches_oracle() => Assert.Equal(json_out, Report(json_in));
        [Fact] public void citm_catalog_matches_oracle() => Assert.Equal(citm_out, Report(File.ReadAllText("citm_catalog.json")));
        [Fact] public void twitter_matches_oracle() => Assert.Equal(twitter_out, Report(File.ReadAllText("twitter.json")));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly string JSON_sample =
            @"{  ""list"":
      [ {
        ""id"": 1,
        ""first_name"": ""Jeanette"",
        ""last_name"": ""Penddreth"",
        ""email"": ""jpenddreth0@census.gov"",
        ""gender"": ""Female"",
        ""average"": 0.75,
        ""single"": true,
        ""ip_address"": ""26.58.193.2"",
        ""start_date"": ""2025-02-06""
        }
      , {
        ""id"": 2,
        ""first_name"": ""Giavani"",
        ""last_name"": ""Frediani"",
        ""email"": ""gfrediani1@senate.gov"",
        ""gender"": ""Male"",
        ""average"": -1.25,
        ""single"": false,
        ""ip_address"": ""229.179.4.212"",
        ""start_date"": ""2024-12-31""
        }
      ]
}";
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static List<object?> JsonList() => (List<object?>)((Dictionary<string, object?>)Root(JSON_sample)!)["list"]!;
        static Dictionary<string, object?> Rec(int i) => (Dictionary<string, object?>)JsonList()[i]!;
        [Fact] public void json_list_length_is_2() => Assert.Equal(2, JsonList().Count);
        [Fact] public void r0_id() => Assert.Equal(1L, Rec(0)["id"]);
        [Fact] public void r0_first_name() => Assert.Equal("Jeanette", Rec(0)["first_name"]);
        [Fact] public void r0_last_name() => Assert.Equal("Penddreth", Rec(0)["last_name"]);
        [Fact] public void r0_email() => Assert.Equal("jpenddreth0@census.gov", Rec(0)["email"]);
        [Fact] public void r0_gender() => Assert.Equal("Female", Rec(0)["gender"]);
        [Fact] public void r0_average() => Assert.Equal(0.75, Rec(0)["average"]);
        [Fact] public void r0_single() => Assert.Equal(true, Rec(0)["single"]);
        [Fact] public void r0_ip_address() => Assert.Equal("26.58.193.2", Rec(0)["ip_address"]);
        [Fact] public void r0_start_date() => Assert.Equal("2025-02-06", Rec(0)["start_date"]);
        [Fact] public void r1_id() => Assert.Equal(2L, Rec(1)["id"]);
        [Fact] public void r1_first_name() => Assert.Equal("Giavani", Rec(1)["first_name"]);
        [Fact] public void r1_last_name() => Assert.Equal("Frediani", Rec(1)["last_name"]);
        [Fact] public void r1_email() => Assert.Equal("gfrediani1@senate.gov", Rec(1)["email"]);
        [Fact] public void r1_gender() => Assert.Equal("Male", Rec(1)["gender"]);
        [Fact] public void r1_average() => Assert.Equal(-1.25, Rec(1)["average"]);
        [Fact] public void r1_single() => Assert.Equal(false, Rec(1)["single"]);
        [Fact] public void r1_ip_address() => Assert.Equal("229.179.4.212", Rec(1)["ip_address"]);
        [Fact] public void r1_start_date() => Assert.Equal("2024-12-31", Rec(1)["start_date"]);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("0", "INTEGER")]
            [InlineData("-0", "INTEGER")]
            [InlineData("42", "INTEGER")]
            [InlineData("-3", "INTEGER")]
            [InlineData("3.14", "REAL")]
            [InlineData("-1.25", "REAL")]
            [InlineData("1e10", "REAL")]
            [InlineData("1E+2", "REAL")]
            [InlineData("-1.5e-3", "REAL")]
            public void number_parses(string src, string type) => Assert.Equal(type, DataType(Root(src)));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("\"hello\"", "hello")]
            [InlineData("\"\"", "")]
            [InlineData("\"hello world\"", "hello world")]
            [InlineData("\"a\\nb\"", "a\nb")]
            [InlineData("\"\\\"q\\\"\"", "\"q\"")]
            [InlineData("\"a\\/b\\\\c\"", "a/b\\c")]
            [InlineData("\"caf\\u00e9\"", "café")]
            public void string_decodes(string src, string expected) => Assert.Equal(expected, Root(src));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("true", true)]
            [InlineData("false", false)]
            public void bool_parses(string src, bool expected) => Assert.Equal(expected, Root(src));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("{}", "jobj", 0)]
            [InlineData(" { } ", "jobj", 0)]
            [InlineData("[]", "ARRAY", 0)]
            [InlineData(" [ ] ", "ARRAY", 0)]
            [InlineData("[1, \"two\", 3.0, true, null]", "ARRAY", 5)]
            [InlineData("{\"a\": [1, {\"b\": null}], \"c\": {}}", "jobj", 2)]
            public void container_parses(string src, string type, int count) {
                var root = Root(src);
                Assert.Equal(type, DataType(root));
                Assert.Equal(count, root is List<object?> a ? a.Count : ((Dictionary<string, object?>)root!).Count);
            }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void null_parses() { Assert.True(Parse("null", out var root)); Assert.Null(root); }
        [Fact] public void nested_maxdepth() { Assert.True(Parse("{\"a\": [1, {\"b\": [[]]}]}", out _)); Assert.Equal(5, maxdep); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData("+7")]
            [InlineData("01")]
            [InlineData("1.")]
            [InlineData(".5")]
            [InlineData("1e")]
            [InlineData("-")]
            [InlineData("\"abc")]
            [InlineData("\"a\\xb\"")]
            [InlineData("\"a\nb\"")]
            [InlineData("{")]
            [InlineData("[1,]")]
            [InlineData("[1 2]")]
            [InlineData("{,}")]
            [InlineData("{\"a\" 1}")]
            [InlineData("{a: 1}")]
            [InlineData("True")]
            public void invalid_json_fails(string src) => Assert.False(Parse(src, out _));
    }
}

using System.Collections.Generic;
using System.IO;
using System.Linq;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_Porter : TestBase {
        const string VOWELS = "aeiou";
        static string _stem = "";
        static string? _target = null;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static bool cons(int i) { char c = _stem[i]; if (VOWELS.Contains(c)) return false; if (c != 'y') return true; return i == 0 || !cons(i - 1); }
        static bool vowelinstem() { for (int i = 0; i < _stem.Length; i++) if (!cons(i)) return true; return false; }
        static bool doublec(int j) => j >= 1 && _stem[j] == _stem[j - 1] && cons(j);
        static bool cvc(int i) => i >= 2 && cons(i) && !cons(i - 1) && cons(i - 2) && !"wxy".Contains(_stem[i]);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static int m() {
            int L = _stem.Length, i = 0, n = 0;
            while (i < L && cons(i)) i++;
            while (i < L) {
                while (i < L && !cons(i)) i++;
                if (i == L) return n;
                n++;
                while (i < L && cons(i)) i++;
            }
            return n;
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static int m_of(string s) { var save = _stem; _stem = s; var r = m(); _stem = save; return r; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN g_vis           = Λ(vowelinstem);
        static readonly PATTERN g_m_gt_0        = Λ(() => m() > 0);
        static readonly PATTERN g_m_gt_1        = Λ(() => m() > 1);
        static readonly PATTERN g_m_eq_1        = Λ(() => m() == 1);
        static readonly PATTERN g_not_cvc_last  = Λ(() => !cvc(_stem.Length - 1));
        static readonly PATTERN g_stem_not_m    = Λ(() => _stem[^1] != 'm');
        static readonly PATTERN g_stem_last_st  = Λ(() => "st".Contains(_stem[^1]));
        static readonly PATTERN g_m_ll_gt_1     = Λ(() => m_of(_stem + "ll") > 1);
        static PATTERN target(string t) => λ(() => _target = t);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN a_s1_P          = RTAB(2) + (σ("at") | σ("bl") | σ("iz")) + RPOS(0);
        static void a_s1ab_cleanup() {
            int L = _stem.Length;
            if (Engine.SEARCH(_stem, a_s1_P) != null) _target = "e";
            else if (doublec(L - 1) && !"lsz".Contains(_stem[L - 1])) { _stem = _stem[..^1]; _target = ""; }
            else if (m() == 1 && cvc(L - 1)) _target = "e";
            else _target = "";
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p1a             = POS(0)
                                                + ( RTAB(4) * (v => _stem = v) + σ("sses") + target("ss")
                                                  | RTAB(3) * (v => _stem = v) + σ("ies")  + target("i")
                                                  | RTAB(2) * (v => _stem = v) + σ("ss")   + target("ss")
                                                  | RTAB(1) * (v => _stem = v) + σ("s")    + target("")
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p1b             = POS(0)
                                                + ( RTAB(3) * (v => _stem = v) + σ("eed") + (g_m_gt_0 + target("ee") | ε())
                                                  | RTAB(2) * (v => _stem = v) + σ("ed")  + g_vis + λ(a_s1ab_cleanup)
                                                  | RTAB(3) * (v => _stem = v) + σ("ing") + g_vis + λ(a_s1ab_cleanup)
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p1c             = POS(0)
                                                + ( RTAB(1) * (v => _stem = v) + σ("y") + g_vis + target("i")
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p2              = POS(0)
                                                + ( RTAB(7) * (v => _stem = v) + σ("ational") + g_m_gt_0 + target("ate")
                                                  | RTAB(6) * (v => _stem = v) + σ("tional")  + g_m_gt_0 + target("tion")
                                                  | RTAB(4) * (v => _stem = v) + σ("enci")    + g_m_gt_0 + target("ence")
                                                  | RTAB(4) * (v => _stem = v) + σ("anci")    + g_m_gt_0 + target("ance")
                                                  | RTAB(4) * (v => _stem = v) + σ("izer")    + g_m_gt_0 + target("ize")
                                                  | RTAB(3) * (v => _stem = v) + σ("bli")     + g_m_gt_0 + target("ble")
                                                  | RTAB(4) * (v => _stem = v) + σ("alli")    + g_m_gt_0 + target("al")
                                                  | RTAB(5) * (v => _stem = v) + σ("entli")   + g_m_gt_0 + target("ent")
                                                  | RTAB(3) * (v => _stem = v) + σ("eli")     + g_m_gt_0 + target("e")
                                                  | RTAB(5) * (v => _stem = v) + σ("ousli")   + g_m_gt_0 + target("ous")
                                                  | RTAB(7) * (v => _stem = v) + σ("ization") + g_m_gt_0 + target("ize")
                                                  | RTAB(5) * (v => _stem = v) + σ("ation")   + g_m_gt_0 + target("ate")
                                                  | RTAB(4) * (v => _stem = v) + σ("ator")    + g_m_gt_0 + target("ate")
                                                  | RTAB(5) * (v => _stem = v) + σ("alism")   + g_m_gt_0 + target("al")
                                                  | RTAB(7) * (v => _stem = v) + σ("iveness") + g_m_gt_0 + target("ive")
                                                  | RTAB(7) * (v => _stem = v) + σ("fulness") + g_m_gt_0 + target("ful")
                                                  | RTAB(7) * (v => _stem = v) + σ("ousness") + g_m_gt_0 + target("ous")
                                                  | RTAB(5) * (v => _stem = v) + σ("aliti")   + g_m_gt_0 + target("al")
                                                  | RTAB(5) * (v => _stem = v) + σ("iviti")   + g_m_gt_0 + target("ive")
                                                  | RTAB(6) * (v => _stem = v) + σ("biliti")  + g_m_gt_0 + target("ble")
                                                  | RTAB(4) * (v => _stem = v) + σ("logi")    + g_m_gt_0 + target("log")
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p3              = POS(0)
                                                + ( RTAB(5) * (v => _stem = v) + σ("icate") + g_m_gt_0 + target("ic")
                                                  | RTAB(5) * (v => _stem = v) + σ("ative") + g_m_gt_0 + target("")
                                                  | RTAB(5) * (v => _stem = v) + σ("alize") + g_m_gt_0 + target("al")
                                                  | RTAB(5) * (v => _stem = v) + σ("iciti") + g_m_gt_0 + target("ic")
                                                  | RTAB(4) * (v => _stem = v) + σ("ical")  + g_m_gt_0 + target("ic")
                                                  | RTAB(3) * (v => _stem = v) + σ("ful")   + g_m_gt_0 + target("")
                                                  | RTAB(4) * (v => _stem = v) + σ("ness")  + g_m_gt_0 + target("")
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p4              = POS(0)
                                                + ( RTAB(2) * (v => _stem = v) + σ("al")    + g_m_gt_1 + target("")
                                                  | RTAB(4) * (v => _stem = v) + σ("ance")  + g_m_gt_1 + target("")
                                                  | RTAB(4) * (v => _stem = v) + σ("ence")  + g_m_gt_1 + target("")
                                                  | RTAB(2) * (v => _stem = v) + σ("er")    + g_m_gt_1 + target("")
                                                  | RTAB(2) * (v => _stem = v) + σ("ic")    + g_m_gt_1 + target("")
                                                  | RTAB(4) * (v => _stem = v) + σ("able")  + g_m_gt_1 + target("")
                                                  | RTAB(4) * (v => _stem = v) + σ("ible")  + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ant")   + g_m_gt_1 + target("")
                                                  | RTAB(5) * (v => _stem = v) + σ("ement") + g_m_gt_1 + target("")
                                                  | RTAB(4) * (v => _stem = v) + σ("ment")  + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ent")   + g_m_gt_1 + g_stem_not_m + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ion")   + g_m_gt_1 + g_stem_last_st + target("")
                                                  | RTAB(2) * (v => _stem = v) + σ("ou")    + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ism")   + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ate")   + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("iti")   + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ous")   + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ive")   + g_m_gt_1 + target("")
                                                  | RTAB(3) * (v => _stem = v) + σ("ize")   + g_m_gt_1 + target("")
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p5a             = POS(0)
                                                + ( RTAB(1) * (v => _stem = v) + σ("e")
                                                    + ( g_m_gt_1
                                                      | g_m_eq_1 + g_not_cvc_last
                                                      )
                                                    + target("")
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN p5b             = POS(0)
                                                + ( RTAB(2) * (v => _stem = v) + σ("ll") + g_m_ll_gt_1 + target("l")
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN[] steps         = { p1a, p1b, p1c, p2, p3, p4, p5a, p5b };
        static string stemmer(string token) {
            if (token.Length <= 2) return token;
            token = token.ToLowerInvariant();
            foreach (var p in steps) { _target = null; if (Engine.SEARCH(token, p) != null && _target != null) token = _stem + _target; }
            return token;
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("tr", 0)]
            [InlineData("ee", 0)]
            [InlineData("tree", 0)]
            [InlineData("y", 0)]
            [InlineData("by", 0)]
            [InlineData("trouble", 1)]
            [InlineData("oats", 1)]
            [InlineData("trees", 1)]
            [InlineData("ivy", 1)]
            [InlineData("troubles", 2)]
            [InlineData("private", 2)]
            [InlineData("oaten", 2)]
            [InlineData("orrery", 2)]
            public void measure(string s, int expected) => Assert.Equal(expected, m_of(s));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("caresses", "caress")]
            [InlineData("ponies", "poni")]
            [InlineData("cats", "cat")]
            [InlineData("feed", "feed")]
            [InlineData("agreed", "agre")]
            [InlineData("plastered", "plaster")]
            [InlineData("motoring", "motor")]
            [InlineData("sing", "sing")]
            [InlineData("hopping", "hop")]
            [InlineData("falling", "fall")]
            [InlineData("filing", "file")]
            [InlineData("happy", "happi")]
            [InlineData("relational", "relat")]
            [InlineData("adjustment", "adjust")]
            [InlineData("abandoned", "abandon")]
            [InlineData("abandonment", "abandon")]
            [InlineData("absorbency", "absorb")]
            [InlineData("absorbent", "absorb")]
            [InlineData("marketing", "market")]
            [InlineData("markets", "market")]
            [InlineData("university", "univers")]
            [InlineData("universe", "univers")]
            [InlineData("volume", "volum")]
            [InlineData("volumes", "volum")]
            [InlineData("running", "run")]
            [InlineData("taxing", "tax")]
            [InlineData("hopeful", "hope")]
            [InlineData("goodness", "good")]
            [InlineData("troubled", "troubl")]
            [InlineData("electrically", "electr")]
            [InlineData("aged", "ag")]
            [InlineData("aweary", "aweari")]
            [InlineData("baying", "bai")]
            [InlineData("beds", "bed")]
            [InlineData("a", "a")]
            [InlineData("by", "by")]
            public void spot_check(string word, string expected) => Assert.Equal(expected, stemmer(word));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void corpus_all_23531_words() {
            var words = File.ReadAllLines("porter_voc.txt");
            var expected = File.ReadAllLines("porter_output.txt");
            Assert.Equal(words.Length, expected.Length);
            var failures = new List<string>();
            for (int i = 0; i < words.Length; i++) { var got = stemmer(words[i]); if (got != expected[i]) failures.Add($"  [{i + 1}] \"{words[i]}\" → \"{got}\" (expected \"{expected[i]}\")"); }
            Assert.True(failures.Count == 0, $"{failures.Count} of {words.Length} stems incorrect:\n" + string.Join("\n", failures.Take(20)));
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void corpus_stats() {
            var words = File.ReadAllLines("porter_voc.txt");
            var expected = File.ReadAllLines("porter_output.txt");
            Assert.Equal(23531, words.Length);
            Assert.Equal(14402, words.Zip(expected).Count(p => p.First != p.Second));
        }
    }
}

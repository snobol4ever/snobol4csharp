using System.Collections.Generic;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_Primitives : TestBase {
        static string word = "", num = "", n = "", a = "", b = "", rw = "", rn = "", ctag = "", found = "", w = "", chunk = "";
        static string pre = "", suf = "", body = "", tail = "", tok = "", k = "", v = "", first = "", rest = "";
        static string kw = "", ch = "", ex = "", cs = "", dlm = "";
        static int pos, r, len, t, rt;
        static List<object>? tree = null;
        static readonly Dictionary<string, string> groups = new();
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN pr_nStack       = POS(0) + nPush() + σ("a") + nInc() + σ("b") + nInc() + σ("c") + nInc() + nPop() + RPOS(0);
        static readonly PATTERN pr_nStackAlt    = POS(0)
                                                + nPush()
                                                + (σ("x") + nInc() | σ("a") + nInc())
                                                + (σ("y") + nInc() | σ("b") + nInc())
                                                + (σ("z") + nInc() | σ("c") + nInc())
                                                + Reduce("Test")
                                                + nPop()
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN pr_ShiftTag     = POS(0) + SPAN(ALPHA) % (x => word = x) + Shift("Word") + Pop(p => tree = p) + RPOS(0);
        static readonly PATTERN pr_ShiftValue   = POS(0) + SPAN(DIGITS) % (x => n = x) + Shift("Int", () => (object)int.Parse(n)) + Pop(p => tree = p) + RPOS(0);
        static readonly PATTERN pr_ReducePair   = POS(0)
                                                + nPush()
                                                + SPAN(UCASE) % (x => a = x) + Shift("A") + nInc()
                                                + SPAN(LCASE) % (x => b = x) + Shift("B") + nInc()
                                                + Reduce("Pair")
                                                + nPop()
                                                + Pop(p => tree = p)
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN pr_Atom         = ANY(ALPHA)
                                                | σ("(") + ζ(() => pr_Expr) + σ(")")
                                                ;
        static readonly PATTERN pr_Expr         = pr_Atom + ARBNO((σ("+") | σ("-")) + pr_Atom);
        static readonly PATTERN pr_Expression   = POS(0) + pr_Expr + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN pr_ΦDigits      = POS(0) + Φ(@"\d+", (g, x) => groups[g] = x) + RPOS(0);
        static readonly PATTERN pr_ΦGroups      = POS(0) + Φ(@"(?<word>[a-z]+)(?<num>\d+)", (g, x) => { if (g == "word") word = x; if (g == "num") num = x; });
        static readonly PATTERN pr_φNope        = POS(0) + φ(@"(?<ctag>[a-z]+)", (g, x) => ctag = x) + σ("NOPE") + RPOS(0);
        static readonly PATTERN pr_φTag         = POS(0) + φ(@"(?<ctag>[a-z]+)", (g, x) => ctag = x) + RPOS(0);
        static readonly PATTERN pr_Percent      = POS(0) + SPAN(ALPHA) % (x => rw = x) + SPAN(DIGITS) % (x => rn = x) + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN pr_σ            = POS(0) + σ(() => kw) + RPOS(0);
        static readonly PATTERN pr_POS          = POS(() => pos) + SPAN(DIGITS) % (x => found = x);
        static readonly PATTERN pr_RPOS         = POS(0) + SPAN(ALPHA) % (x => w = x) + RPOS(() => r);
        static readonly PATTERN pr_LEN          = POS(0) + LEN(() => len) % (x => chunk = x) + RPOS(0);
        static readonly PATTERN pr_TAB          = POS(0) + TAB(() => t) % (x => pre = x) + REM() % (x => suf = x);
        static readonly PATTERN pr_RTAB         = POS(0) + RTAB(() => rt) % (x => body = x) + REM() % (x => tail = x);
        static readonly PATTERN pr_ANY          = POS(0) + ANY(() => ch) + RPOS(0);
        static readonly PATTERN pr_NOTANY       = POS(0) + NOTANY(() => ex) + RPOS(0);
        static readonly PATTERN pr_SPAN         = POS(0) + SPAN(() => cs) % (x => tok = x) + RPOS(0);
        static readonly PATTERN pr_NSPAN        = POS(0) + NSPAN(() => cs) % (x => tok = x) + RPOS(0);
        static readonly PATTERN pr_BREAK        = POS(0) + BREAK(() => dlm) % (x => k = x) + σ(() => dlm) + REM() % (x => v = x);
        static readonly PATTERN pr_BREAKX       = POS(0) + BREAKX(() => dlm) % (x => first = x) + σ(() => dlm) + REM() % (x => rest = x);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN pr_Identifier   = POS(0) + ANY(ALPHA) + NSPAN(ALNUM) + RPOS(0);
        static readonly PATTERN pr_Real         = POS(0) + ~ANY("+-") + SPAN(DIGITS) + ~(σ(".") + NSPAN(DIGITS)) + RPOS(0);
        static readonly PATTERN pr_Arbno        = POS(0) + ARBNO(σ("ab")) + RPOS(0);
        static readonly PATTERN pr_Bal          = POS(0) + BAL() + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void nStack_basic_counter() => AssertMatch("abc", pr_nStack);
        [Fact] public void nStack_with_alternation() => AssertMatch("abc", pr_nStackAlt);
        [Fact] public void Shift_tag_only_then_Pop() { tree = null; Engine.FULLMATCH("hello", pr_ShiftTag); Assert.Equal("Word", tree![0]); }
        [Fact] public void Shift_with_value_expression() { tree = null; Engine.FULLMATCH("42", pr_ShiftValue); Assert.Equal("Int", tree![0]); Assert.Equal(42, tree[1]); }
        [Fact] public void Reduce_wraps_two_children() { tree = null; Engine.FULLMATCH("HELLOworld", pr_ReducePair); Assert.Equal("Pair", tree![0]); Assert.Equal(2, tree.Count - 1); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("a")]
            [InlineData("a+b")]
            [InlineData("(a+b)")]
            [InlineData("a+(b+c)")]
            public void ζ_func_simple_recursion_matches(string s) => AssertMatch(s, pr_Expression);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void ζ_func_no_match_on_bare_operator() => AssertNoMatch("1+", pr_Expression);
        [Fact] public void Φ_matches_digits() => AssertMatch("123", pr_ΦDigits);
        [Fact] public void Φ_no_match_alpha() => AssertNoMatch("abc", pr_ΦDigits);
        [Fact] public void Φ_named_groups_written_immediately() { word = num = ""; Engine.SEARCH("hello42", pr_ΦGroups); Assert.Equal(("hello", "42"), (word, num)); }
        [Fact] public void φ_silent_on_failure() { ctag = "before"; Engine.FULLMATCH("abc123", pr_φNope); Assert.Equal("before", ctag); }
        [Fact] public void φ_fires_on_success() { ctag = "before"; Engine.FULLMATCH("abc", pr_φTag); Assert.Equal("abc", ctag); }
        [Fact] public void percent_operator_captures_on_success() { rw = rn = ""; Engine.FULLMATCH("hello42", pr_Percent); Assert.Equal(("hello", "42"), (rw, rn)); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void σ_deferred_reads_variable_at_match_time() {
            kw = "hello";
            AssertMatch("hello", pr_σ);
            AssertNoMatch("world", pr_σ);
            kw = "world";
            AssertMatch("world", pr_σ);
            AssertNoMatch("hello", pr_σ);
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void POS_deferred() { pos = 2; found = ""; Engine.SEARCH("ab42cd", pr_POS); Assert.Equal("42", found); }
        [Fact] public void RPOS_deferred() { r = 0; AssertMatch("hello", pr_RPOS); r = 3; AssertNoMatch("hello", pr_RPOS); }
        [Fact] public void LEN_deferred() { len = 3; AssertMatch("abc", pr_LEN); Assert.Equal("abc", chunk); AssertNoMatch("ab", pr_LEN); len = 2; AssertMatch("ab", pr_LEN); }
        [Fact] public void TAB_deferred() { t = 3; Engine.FULLMATCH("abcdef", pr_TAB); Assert.Equal(("abc", "def"), (pre, suf)); }
        [Fact] public void RTAB_deferred() { rt = 2; Engine.FULLMATCH("abcdef", pr_RTAB); Assert.Equal(("abcd", "ef"), (body, tail)); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("a", true)]
            [InlineData("b", false)]
            public void ANY_deferred(string subject, bool shouldMatch) { ch = "aeiou"; Assert.Equal(shouldMatch, Engine.FULLMATCH(subject, pr_ANY) != null); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("b", true)]
            [InlineData("a", false)]
            public void NOTANY_deferred(string subject, bool shouldMatch) { ex = "aeiou"; Assert.Equal(shouldMatch, Engine.FULLMATCH(subject, pr_NOTANY) != null); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void SPAN_deferred() {
            cs = DIGITS;
            AssertMatch("123", pr_SPAN);
            AssertNoMatch("abc", pr_SPAN);
            cs = ALPHA;
            AssertMatch("abc", pr_SPAN);
            AssertNoMatch("123", pr_SPAN);
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void NSPAN_deferred_accepts_empty() { cs = DIGITS; AssertMatch("123", pr_NSPAN); AssertMatch("", pr_NSPAN); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void BREAK_deferred() {
            dlm = ":";
            Engine.SEARCH("name:val", pr_BREAK);
            Assert.Equal(("name", "val"), (k, v));
            dlm = "=";
            Engine.SEARCH("x=42", pr_BREAK);
            Assert.Equal(("x", "42"), (k, v));
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void BREAKX_deferred() { dlm = ","; Engine.SEARCH("a,b,c", pr_BREAKX); Assert.Equal(("a", "b,c"), (first, rest)); }
        [Fact] public void identifier_matches() => AssertMatch("Hello42", pr_Identifier);
        [Fact] public void identifier_no_match_leading_digit() => AssertNoMatch("1bad", pr_Identifier);
        [Fact] public void real_number_matches() => AssertMatch("+3.14", pr_Real);
        [Fact] public void ARBNO_repeating_literal() => AssertMatch("ababab", pr_Arbno);
        [Fact] public void BAL_balanced_expression() => AssertMatch("(a+b)", pr_Bal);
    }
}

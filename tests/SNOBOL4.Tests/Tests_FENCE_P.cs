using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_FENCE_P : TestBase {
        static string X = "-", Y = "-", M = "-", STR = "-";
        static bool fired;
        static List<object>? tree;
        static readonly Action<string> x = v => X = v, y = v => Y = v, m = v => M = v;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN f_A1            = FENCE(σ("a") | σ("ab")) + RPOS(0);
        static readonly PATTERN f_A2            = FENCE(σ("a") | σ("ab")) % m;
        static readonly PATTERN f_A3            = FENCE(σ("a") + σ("x") | σ("ab")) % m + RPOS(0);
        static readonly PATTERN f_A4            = (FENCE(σ("a")) + σ("x") | σ("ab")) % m + RPOS(0);
        static readonly PATTERN f_A5            = (FENCE((σ("a") | σ("ab")) % x) + RPOS(0) | σ("ab")) % m;
        static readonly PATTERN f_A6            = (FENCE(σ("a") % x + σ("b") % y) + σ("z") | σ("ab")) % m;
        static readonly PATTERN f_A7            = FENCE(σ("x")) | σ("ab");
        static readonly PATTERN f_A8            = ARBNO(FENCE(σ("a") | σ("aa"))) % m + RPOS(0);
        static readonly PATTERN f_A9            = (FENCE(σ("a") + ABORT()) | σ("ab")) % m;
        static readonly PATTERN f_A10           = (FENCE(σ("a") + FENCE() + σ("x")) | σ("ab")) % m;
        static readonly PATTERN f_A11           = FENCE(FENCE(σ("a") | σ("ab")) + σ("c") | σ("abc")) % m;
        static readonly PATTERN f_A12           = FENCE(σ("a") | σ("ab")) % m | σ("ab") % x;
        static readonly PATTERN f_A13           = (FENCE(ε() % x) + σ("z") | σ("b")) % m;
        static readonly PATTERN f_A14           = (FENCE(σ("a") + FENCE()) + σ("x") | σ("ab")) % m;
        static readonly PATTERN f_U1            = (FENCE(σ("a") | σ("ab")) + σ("b")) % m + RPOS(0);
        static readonly PATTERN f_U2            = (FENCE(σ("a") | σ("ab")) + RPOS(0)) % m;
        static readonly PATTERN f_U3            = (FENCE(σ("a")) + FENCE() + σ("b")) % m + RPOS(0);
        static readonly PATTERN f_S1            = FENCE(SUCCEED()) + FAIL();
        static readonly PATTERN f_S2            = (FENCE(σ("a") * x) + σ("z") | σ("ab")) % m;
        static readonly PATTERN f_S3            = FENCE(SUCCEED()) + σ("z") % m;
        static readonly PATTERN f_L1            = FENCE(λ(() => fired = true)) + σ("z") | σ("b");
        static readonly PATTERN f_L2            = FENCE(λ(() => fired = true)) + σ("b");
        static readonly PATTERN f_M             = FENCE(BREAK(",") | REM()) * (v => STR = v) + Λ(() => STR != "");
        static readonly PATTERN f_T1            = (FENCE(σ("a") | σ("ab")) + σ("x") | σ("ab")) + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN f_R1            = nPush()
                                                + (FENCE(Shift("t") + nInc()) + σ("z") | σ("b") + Shift("u") + nInc())
                                                + Reduce("R")
                                                + nPop()
                                                + Pop(t => tree = t);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static void Reset() { X = Y = M = STR = "-"; fired = false; tree = null; }
        static string Show(Slice? r) => $"{(r == null ? "null" : r.Value.ToString())} X={X} Y={Y} M={M}";
        static string Match(string s, PATTERN p) { Reset(); return Show(Engine.MATCH(s, p)); }
        static string Search(string s, PATTERN p) { Reset(); return Show(Engine.SEARCH(s, p)); }
        static string Bounded(Func<string> f) { var t = Task.Run(f); return t.Wait(5000) ? t.Result : "timeout"; }
        static string Tree(object o) => o is List<object> l ? "(" + string.Join(" ", l.Select(Tree)) + ")" : o.ToString()!;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string Traced(string s, PATTERN p) {
            var w = new StringWriter();
            TRACE(TraceLevel.Info, 4, w);
            try { Engine.MATCH(s, p); } finally { TRACE(TraceLevel.Off); }
            return w.ToString().Replace("\r", "");
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void A1_alternative_inside_FENCE_is_not_retried() => Assert.Equal("null X=- Y=- M=-", Match("ab", f_A1));
        [Fact] public void A2_FENCE_succeeds_with_first_match_of_P() => Assert.Equal("[0:1] X=- Y=- M=a", Match("ab", f_A2));
        [Fact] public void A3_P_backtracks_internally_to_find_first_match() => Assert.Equal("[0:2] X=- Y=- M=ab", Match("ab", f_A3));
        [Fact] public void A4_backtracking_past_FENCE_is_allowed() => Assert.Equal("[0:2] X=- Y=- M=ab", Match("ab", f_A4));
        [Fact] public void A5_conditional_capture_inside_failed_FENCE_never_fires() => Assert.Equal("[0:2] X=- Y=- M=ab", Match("ab", f_A5));
        [Fact] public void A6_cursor_restored_after_FENCE_fails() => Assert.Equal("[0:2] X=- Y=- M=ab", Match("ab", f_A6));
        [Fact] public void A7_FENCE_fails_when_P_fails() => Assert.Equal("[0:2] X=- Y=- M=-", Match("ab", f_A7));
        [Fact] public void A8_FENCE_inside_ARBNO() => Assert.Equal("[0:3] X=- Y=- M=aaa", Match("aaa", f_A8));
        [Fact] public void A9_ABORT_inside_P_aborts_match() => Assert.Equal("null X=- Y=- M=-", Match("ab", f_A9));
        [Fact] public void A10_FENCE_pattern_inside_P_aborts_match() => Assert.Equal("null X=- Y=- M=-", Match("ab", f_A10));
        [Fact] public void A11_nested_FENCE() => Assert.Equal("[0:3] X=- Y=- M=abc", Match("abc", f_A11));
        [Fact] public void A12_alternative_after_successful_FENCE_not_taken() => Assert.Equal("[0:1] X=- Y=- M=a", Match("ab", f_A12));
        [Fact] public void A13_null_capture_inside_failed_FENCE_never_fires() => Assert.Equal("[0:1] X=- Y=- M=b", Match("b", f_A13));
        [Fact] public void A14_FENCE_pattern_inside_committed_P_is_not_reached() => Assert.Equal("[0:2] X=- Y=- M=ab", Match("ab", f_A14));
        [Fact] public void U1_search_tries_next_start_position() => Assert.Equal("[1:3] X=- Y=- M=ab", Search("aab", f_U1));
        [Fact] public void U2_search_fails_when_only_retry_is_inside_FENCE() => Assert.Equal("null X=- Y=- M=-", Search("xab", f_U2));
        [Fact] public void U3_FENCE_pattern_still_aborts_search() => Assert.Equal("null X=- Y=- M=-", Search("aab", f_U3));
        [Fact] public void S1_SUCCEED_inside_FENCE_is_not_retried() => Assert.Equal("null X=- Y=- M=-", Bounded(() => Match("x", f_S1)));
        [Fact] public void S2_immediate_capture_inside_P_is_not_undone() => Assert.Equal("[0:2] X=a Y=- M=ab", Match("ab", f_S2));
        [Fact] public void S3_search_continues_past_FENCE_of_SUCCEED() => Assert.Equal("[2:3] X=- Y=- M=z", Bounded(() => Search("xyz", f_S3)));
        [Fact] public void L1_λ_inside_failed_FENCE_never_runs() { Reset(); Assert.Equal("[0:1]", Engine.MATCH("b", f_L1)?.ToString()); Assert.False(fired); }
        [Fact] public void L2_λ_inside_successful_FENCE_runs() { Reset(); Assert.Equal("[0:1]", Engine.MATCH("b", f_L2)?.ToString()); Assert.True(fired); }
        [Fact] public void R1_Shift_and_nInc_inside_failed_FENCE_are_discarded() { Reset(); Assert.NotNull(Engine.MATCH("b", f_R1)); Assert.Equal("(R (u))", Tree(tree!)); }
        [Fact] public void M1_manual_example_comma_first_fails() { Reset(); Assert.Null(Engine.MATCH(",abc", f_M)); }
        [Fact] public void M2_manual_example_text_before_comma() { Reset(); Assert.Equal("[0:2]", Engine.MATCH("ab,c", f_M)?.ToString()); Assert.Equal("ab", STR); }
        [Fact] public void M3_manual_example_no_comma_matches_to_end() { Reset(); Assert.Equal("[0:3]", Engine.MATCH("abc", f_M)?.ToString()); Assert.Equal("abc", STR); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void T1_trace_indentation_restored_after_failed_FENCE() {
            var expected = "'    '|   0|'ab  '     POS(0) SUCCESS(0,0)=\n"
                         + "'   a'|   1|'b   '             σ(\"a\") SUCCESS(0,1)=a\n"
                         + "'  ab'|   2|'    '         σ(\"ab\") SUCCESS(0,2)=ab\n"
                         + "'  ab'|   2|'    '         RPOS(0) SUCCESS(2,0)=\n"
                         + "'  ab'|   2|'    '         Σ(*2) SUCCESS(0,2)=ab\n"
                         + "'  ab'|   2|'    '         Σ(*2) SUCCESS(0,2)=ab\n";
            Assert.Equal(expected, Traced("ab", f_T1));
        }
    }
}

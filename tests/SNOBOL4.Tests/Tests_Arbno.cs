using System.Collections.Generic;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_Arbno : TestBase {
        static readonly List<string> _output = new();
        static int pos;
        static string tx = "", sequence = "";
        static bool print(params object[] a) { _output.Add(string.Join(" ", a)); return true; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN As              = POS(0) + ARBNO(σ("a")) * (v => sequence = v) + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN Alist           = POS(0)
                                                + (σ("a") | σ("b"))
                                                + ARBNO(σ(",") + (σ("a") | σ("b")))
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN Pairs           = POS(0) + ARBNO(σ("AA") | LEN(2) | σ("XX")) + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN PAIRS           = Θ(p => pos = p) + Λ(() => print("POS try", pos))
                                                + POS(0)
                                                + Λ(() => print("POS got"))
                                                + ARBNO( Θ(p => pos = p) + Λ(() => print("AA try", pos))     + σ("AA") * (v => tx = v) + Λ(() => print(tx, "got"))
                                                       | Θ(p => pos = p) + Λ(() => print("LEN(2) try", pos)) + LEN(2)  * (v => tx = v) + Λ(() => print(tx, "got"))
                                                       | Θ(p => pos = p) + Λ(() => print("XX try", pos))     + σ("XX") * (v => tx = v) + Λ(() => print(tx, "got"))
                                                       )
                                                + Θ(p => pos = p) + Λ(() => print("RPOS try", pos))
                                                + RPOS(0)
                                                + Λ(() => print("RPOS got"));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string Trace(string s, PATTERN p) { _output.Clear(); Engine.SEARCH(s, p); return string.Join(" | ", _output); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData("a")]
            [InlineData("aa")]
            [InlineData("aaa")]
            [InlineData("aaaa")]
            public void As_matches(string s) { sequence = "?"; AssertMatch(s, As); Assert.Equal(s, sequence); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("b")]
            [InlineData("ab")]
            [InlineData("ba")]
            [InlineData("aab")]
            [InlineData("aaab")]
            public void As_no_match(string s) => AssertNoMatch(s, As);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("a")]
            [InlineData("b")]
            [InlineData("a,a")]
            [InlineData("a,b")]
            [InlineData("b,a")]
            [InlineData("b,b")]
            [InlineData("a,a,a")]
            [InlineData("b,b,b")]
            [InlineData("a,a,a,a")]
            public void Alist_matches(string s) => AssertMatch(s, Alist);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData(",a")]
            [InlineData("a,")]
            [InlineData("a,,a")]
            [InlineData("a,c")]
            [InlineData("c")]
            public void Alist_no_match(string s) => AssertNoMatch(s, Alist);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData("AA")]
            [InlineData("XX")]
            [InlineData("AB")]
            [InlineData("AAXX")]
            [InlineData("AABB")]
            [InlineData("XXAA")]
            [InlineData("AABBCC")]
            public void Pairs_matches(string s) => AssertMatch(s, Pairs);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("CCXXAA$")]
            [InlineData("A")]
            [InlineData("AAA")]
            public void Pairs_no_match(string s) => AssertNoMatch(s, Pairs);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("", "POS try 0 | POS got | RPOS try 0 | RPOS got")]
            [InlineData("AB", "POS try 0 | POS got | RPOS try 0 | AA try 0 | LEN(2) try 0 | AB got | RPOS try 2 | RPOS got")]
            [InlineData("AAXX", "POS try 0 | POS got | RPOS try 0 | AA try 0 | AA got | RPOS try 2 | AA try 2 | LEN(2) try 2 | XX got | RPOS try 4 | RPOS got")]
            public void PAIRS_trace_matches(string s, string expected) => Assert.Equal(expected, Trace(s, PAIRS));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("AAA", "POS try 0 | POS got | RPOS try 0 | AA try 0 | AA got | RPOS try 2 | AA try 2 | LEN(2) try 2 | XX try 2 | LEN(2) try 0 | AA got | RPOS try 2 | AA try 2 | LEN(2) try 2"
                             + " | XX try 2 | XX try 0 | POS try 1 | POS try 2 | POS try 3")]
            [InlineData("CCXXAA$", "POS try 0 | POS got | RPOS try 0 | AA try 0 | LEN(2) try 0 | CC got | RPOS try 2 | AA try 2 | LEN(2) try 2 | XX got | RPOS try 4 | AA try 4 | AA got"
                                 + " | RPOS try 6 | AA try 6 | LEN(2) try 6 | XX try 6 | LEN(2) try 4 | AA got | RPOS try 6 | AA try 6 | LEN(2) try 6 | XX try 6 | XX try 4 | XX try 2"
                                 + " | XX got | RPOS try 4 | AA try 4 | AA got | RPOS try 6 | AA try 6 | LEN(2) try 6 | XX try 6 | LEN(2) try 4 | AA got | RPOS try 6 | AA try 6"
                                 + " | LEN(2) try 6 | XX try 6 | XX try 4 | XX try 0 | POS try 1 | POS try 2 | POS try 3 | POS try 4 | POS try 5 | POS try 6 | POS try 7")]
            public void PAIRS_trace_no_match(string s, string expected) => Assert.Equal(expected, Trace(s, PAIRS));
    }
}

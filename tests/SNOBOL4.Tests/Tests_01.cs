using System;
using System.Text;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_01 : TestBase {
        static readonly StringBuilder _output = new();
        static readonly Action<string> OUTPUT = v => _output.Append(v).Append('·');
        static string whole = "", fract = "", exp = "";
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN identifier      = POS(0) + ANY(UCASE + LCASE) + FENCE(SPAN("." + DIGITS + UCASE + "_" + LCASE) | ε()) + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN real_number     = POS(0)
                                                + ( SPAN(DIGITS) * (v => whole = v)
                                                    + (σ(".") + FENCE(SPAN(DIGITS) | ε()) * (v => fract = v) | ε())
                                                    + (σ("E") | σ("e"))
                                                    + (σ("+") | σ("-") | ε())
                                                    + SPAN(DIGITS) * (v => exp = v)
                                                  | SPAN(DIGITS) * (v => whole = v)
                                                    + σ(".")
                                                    + FENCE(SPAN(DIGITS) | ε()) * (v => fract = v)
                                                  )
                                                + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN test_one        = Σ( POS(0) * OUTPUT
                                                   , Π(σ("B"), σ("F"), σ("L"), σ("R")) * OUTPUT
                                                   , Π(σ("E"), σ("EA")) * OUTPUT
                                                   , Π(σ("D"), σ("DS")) * OUTPUT
                                                   , RPOS(0) * OUTPUT
                                                   );
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN Bal             = POS(0) + BAL() * OUTPUT + RPOS(0);
        static readonly PATTERN Arb             = POS(0) + ARB() * OUTPUT + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string Output(string subject, PATTERN p) { _output.Clear(); Engine.FULLMATCH(subject, p); return _output.ToString(); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("Id_99")]
            [InlineData("A")]
            [InlineData("Z")]
            [InlineData("abc")]
            [InlineData("X1")]
            [InlineData("a.b")]
            [InlineData("A_B_C")]
            public void identifier_matches(string s) => AssertMatch(s, identifier);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData("9abc")]
            [InlineData("_abc")]
            [InlineData("a b")]
            public void identifier_no_match(string s) => AssertNoMatch(s, identifier);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("12.99E+3")]
            [InlineData("1.0E0")]
            [InlineData("0.5E-10")]
            [InlineData("99.E+1")]
            [InlineData("3.14")]
            [InlineData("0.0")]
            [InlineData("100.001")]
            public void real_number_matches(string s) => AssertMatch(s, real_number);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData("abc")]
            [InlineData("1")]
            [InlineData(".5")]
            [InlineData("1.2.3")]
            public void real_number_no_match(string s) => AssertNoMatch(s, real_number);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("12.99E+3", "12", "99", "3")]
            [InlineData("1.0E0", "1", "0", "0")]
            [InlineData("0.5E-10", "0", "5", "10")]
            [InlineData("99.E+1", "99", "", "1")]
            [InlineData("3.14", "3", "14", "")]
            [InlineData("100.001", "100", "001", "")]
            public void real_number_captures(string s, string w, string f, string e) {
                whole = fract = exp = "";
                AssertMatch(s, real_number);
                Assert.Equal((w, f, e), (whole, fract, exp));
            }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("BED")]
            [InlineData("FED")]
            [InlineData("LED")]
            [InlineData("RED")]
            [InlineData("BEAD")]
            [InlineData("FEAD")]
            [InlineData("LEAD")]
            [InlineData("READ")]
            [InlineData("BEDS")]
            [InlineData("FEDS")]
            [InlineData("LEDS")]
            [InlineData("REDS")]
            [InlineData("BEADS")]
            [InlineData("FEADS")]
            [InlineData("LEADS")]
            [InlineData("READS")]
            public void test_one_matches(string word) => AssertMatch(word, test_one);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("BID")]
            [InlineData("BREAD")]
            [InlineData("ED")]
            [InlineData("BEDSS")]
            [InlineData("")]
            public void test_one_no_match(string word) => AssertNoMatch(word, test_one);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("BEADS", "·B·E·EA·D·DS··")]
            [InlineData("RED", "·R·E·D··")]
            [InlineData("BID", "·B·")]
            public void test_one_output(string word, string expected) => Assert.Equal(expected, Output(word, test_one));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("(A+B)")]
            [InlineData("A+B()")]
            [InlineData("A()+B")]
            [InlineData("X")]
            [InlineData("XYZ")]
            [InlineData("A(B*C) (E/F)G+H")]
            [InlineData("( (A+ ( B*C) ) +D)")]
            [InlineData("(0+(1*9))")]
            [InlineData("((A+(B*C))+D)")]
            public void bal_matches(string expr) => AssertMatch(expr, Bal);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData(")A+B(")]
            [InlineData("A+B)")]
            [InlineData("(A+B")]
            [InlineData("A+B())")]
            [InlineData("((A+B)")]
            public void bal_no_match(string expr) => AssertNoMatch(expr, Bal);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("(A+B)", "(A+B)·")]
            [InlineData("A()+B", "A·A()·A()+·A()+B·")]
            [InlineData("XYZ", "X·XY·XYZ·")]
            public void bal_output(string expr, string expected) => Assert.Equal(expected, Output(expr, Bal));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("")]
            [InlineData("$")]
            [InlineData("$$")]
            [InlineData("$$$")]
            [InlineData("hello")]
            [InlineData("1 2 3")]
            public void arb_matches(string s) => AssertMatch(s, Arb);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Theory]
            [InlineData("", "·")]
            [InlineData("$$$", "·$·$$·$$$·")]
            public void arb_output(string s, string expected) => Assert.Equal(expected, Output(s, Arb));
    }
}

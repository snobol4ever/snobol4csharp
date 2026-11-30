using System.Collections.Generic;
using System.IO;
using System.Text;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
using Xunit.Abstractions;
namespace SNOBOL4.Tests {
    public class Tests_Snobol4Parser : TestBase {
        readonly ITestOutputHelper _out;
        public Tests_Snobol4Parser(ITestOutputHelper output) => _out = output;
        const string nl = "\n", tab = "\t";
        static string _tx = "", _thx = "", _sf = "", _brackets = "";
        static List<object>? _tree = null;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string upr(string s) => s.ToUpperInvariant();
        static PATTERN match(string subject, PATTERN pattern) => Λ(() => Engine.SEARCH(subject, pattern) != null);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static PATTERN icase(string str) {
            PATTERN p = ε();
            foreach (char ch in str) p = p + (char.IsLetter(ch) ? σ(upr(ch.ToString())) | σ(ch.ToString().ToLowerInvariant()) : σ(ch.ToString()));
            return p;
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN sno_Integer     = SPAN(DIGITS);
        static readonly PATTERN sno_DQ          = σ("\"") + BREAK("\"" + nl) + σ("\"");
        static readonly PATTERN sno_SQ          = σ("'") + BREAK("'" + nl) + σ("'");
        static readonly PATTERN sno_String      = ζ(() => sno_SQ) | ζ(() => sno_DQ);
        static readonly PATTERN sno_Real        = ( SPAN(DIGITS)
                                                    + (σ(".") + FENCE(SPAN(DIGITS) | ε()) | ε())
                                                    + (σ("E") | σ("e"))
                                                    + (σ("+") | σ("-") | ε())
                                                    + SPAN(DIGITS)
                                                  | SPAN(DIGITS) + σ(".") + FENCE(SPAN(DIGITS) | ε())
                                                  );
        static readonly PATTERN sno_Id          = ANY(UCASE + LCASE) + FENCE(SPAN("." + DIGITS + UCASE + "_" + LCASE) | ε());
        static readonly PATTERN sno_Function    = SPAN("." + DIGITS + UCASE + "_" + LCASE) * (v => _tx = v) + match(sno_Functions, ζ(() => sno_TxInList));
        static readonly PATTERN sno_BuiltinVar  = SPAN("." + DIGITS + UCASE + "_" + LCASE) * (v => _tx = v) + match(sno_BuiltinVars, ζ(() => sno_TxInList));
        static readonly PATTERN sno_SpecialNm   = SPAN("." + DIGITS + UCASE + "_" + LCASE) * (v => _tx = v) + match(sno_SpecialNms, ζ(() => sno_TxInList));
        static readonly PATTERN sno_ProtKwd     = σ("&") + SPAN(UCASE + LCASE) * (v => _tx = v) + match(sno_ProtKwds, ζ(() => sno_TxInList));
        static readonly PATTERN sno_UnprotKwd   = σ("&") + SPAN(UCASE + LCASE) * (v => _tx = v) + match(sno_UnprotKwds, ζ(() => sno_TxInList));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN sno_Gray        = ζ(() => sno_White) | ε();
        static readonly PATTERN sno_White       = ( SPAN(" " + tab)
                                                    + FENCE(σ(nl) + (σ("+") | σ(".")) + FENCE(SPAN(" " + tab) | ε()) | ε())
                                                  | σ(nl) + (σ("+") | σ(".")) + FENCE(SPAN(" " + tab) | ε())
                                                  );
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN sno_TxInList    = (POS(0) | σ(" ")) + σ(() => upr(_tx)) + (σ(" ") | RPOS(0));
        const string sno_SpecialNms             = "ABORT CONTINUE END FRETURN NRETURN RETURN SCONTINUE START";
        const string sno_BuiltinVars            = "ABORT ARB BAL FAIL FENCE INPUT OUTPUT REM TERMINAL";
        const string sno_ProtKwds               = "ABORT ALPHABET ARB BAL FAIL FENCE FILE FNCLEVEL "
                                                + "LASTFILE LASTLINE LASTNO LCASE LINE REM RTNTYPE "
                                                + "STCOUNT STNO SUCCEED UCASE";
        const string sno_UnprotKwds             = "ABEND ANCHOR CASE CODE COMPARE DUMP ERRLIMIT "
                                                + "ERRTEXT ERRTYPE FTRACE INPUT MAXLNGTH OUTPUT "
                                                + "PROFILE STLIMIT TRACE TRIM FULLSCAN";
        const string sno_Functions              = "ANY APPLY ARBNO ARG ARRAY ATAN BACKSPACE BREAK BREAKX "
                                                + "CHAR CHOP CLEAR CODE COLLECT CONVERT COPY COS DATA "
                                                + "DATATYPE DATE DEFINE DETACH DIFFER DUMP DUPL EJECT "
                                                + "ENDFILE EQ EVAL EXIT EXP FENCE FIELD GE GT HOST "
                                                + "IDENT INPUT INTEGER ITEM LE LEN LEQ LGE LGT LLE "
                                                + "LLT LN LNE LOAD LOCAL LPAD LT NE NOTANY OPSYN OUTPUT "
                                                + "POS PROTOTYPE REMDR REPLACE REVERSE REWIND RPAD RPOS "
                                                + "RSORT RTAB SET SETEXIT SIN SIZE SORT SPAN SQRT STOPTR "
                                                + "SUBSTR TAB TABLE TAN TIME TRACE TRIM UNLOAD";
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly Dictionary<string, PATTERN> sno_Op = new() {
            ["="]                               = ζ(() => sno_White) + σ("=") + ζ(() => sno_White),
            ["?"]                               = ζ(() => sno_White) + σ("?") + ζ(() => sno_White),
            ["|"]                               = ζ(() => sno_White) + σ("|") + ζ(() => sno_White),
            ["+"]                               = ζ(() => sno_White) + σ("+") + ζ(() => sno_White),
            ["-"]                               = ζ(() => sno_White) + σ("-") + ζ(() => sno_White),
            ["/"]                               = ζ(() => sno_White) + σ("/") + ζ(() => sno_White),
            ["*"]                               = ζ(() => sno_White) + σ("*") + ζ(() => sno_White),
            ["^"]                               = ζ(() => sno_White) + σ("^") + ζ(() => sno_White),
            ["!"]                               = ζ(() => sno_White) + σ("!") + ζ(() => sno_White),
            ["**"]                              = ζ(() => sno_White) + σ("**") + ζ(() => sno_White),
            ["$"]                               = ζ(() => sno_White) + σ("$") + ζ(() => sno_White),
            ["."]                               = ζ(() => sno_White) + σ(".") + ζ(() => sno_White),
            ["&"]                               = ζ(() => sno_White) + σ("&") + ζ(() => sno_White),
            ["@"]                               = ζ(() => sno_White) + σ("@") + ζ(() => sno_White),
            ["#"]                               = ζ(() => sno_White) + σ("#") + ζ(() => sno_White),
            ["%"]                               = ζ(() => sno_White) + σ("%") + ζ(() => sno_White),
            ["~"]                               = ζ(() => sno_White) + σ("~") + ζ(() => sno_White),
            [","]                               = ζ(() => sno_Gray) + σ(",") + ζ(() => sno_Gray),
            ["("]                               = σ("(") + ζ(() => sno_Gray),
            ["["]                               = σ("[") + ζ(() => sno_Gray),
            ["<"]                               = σ("<") + ζ(() => sno_Gray),
            [")"]                               = ζ(() => sno_Gray) + σ(")"),
            ["]"]                               = ζ(() => sno_Gray) + σ("]"),
            [">"]                               = ζ(() => sno_Gray) + σ(">"),
        };
        static PATTERN τ(string op) => sno_Op[op];
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN sno_ExprList    = nPush()
                                                + ζ(() => sno_XList)
                                                + Reduce("ExprList", n => n > 1 ? n : null)
                                                + nPop();
        static readonly PATTERN sno_XList       = nInc()
                                                + (ζ(() => sno_Expr) | Shift())
                                                + FENCE(τ(",") + ζ(() => sno_XList) | ε());
        static readonly PATTERN sno_Expr        = ζ(() => sno_Expr0);
        static readonly PATTERN sno_Expr0       = ζ(() => sno_Expr1) + FENCE(τ("=") + ζ(() => sno_Expr0) + Reduce("=", 2) | ε());
        static readonly PATTERN sno_Expr1       = ζ(() => sno_Expr2) + FENCE(τ("?") + ζ(() => sno_Expr1) + Reduce("?", 2) | ε());
        static readonly PATTERN sno_Expr2       = ζ(() => sno_Expr3) + FENCE(τ("&") + ζ(() => sno_Expr2) + Reduce("&", 2) | ε());
        static readonly PATTERN sno_Expr3       = nPush() + ζ(() => sno_X3) + Reduce("|", n => n > 1 ? n : null) + nPop();
        static readonly PATTERN sno_X3          = nInc() + ζ(() => sno_Expr4) + FENCE(τ("|") + ζ(() => sno_X3) | ε());
        static readonly PATTERN sno_Expr4       = nPush() + ζ(() => sno_X4) + Reduce("..", n => n > 1 ? n : null) + nPop();
        static readonly PATTERN sno_X4          = nInc() + ζ(() => sno_Expr5) + FENCE(ζ(() => sno_White) + ζ(() => sno_X4) | ε());
        static readonly PATTERN sno_Expr5       = ζ(() => sno_Expr6) + FENCE(τ("@") + ζ(() => sno_Expr5) + Reduce("@", 2) | ε());
        static readonly PATTERN sno_Expr6       = ζ(() => sno_Expr7)
                                                + FENCE( τ("+") + ζ(() => sno_Expr6) + Reduce("+", 2)
                                                       | τ("-") + ζ(() => sno_Expr6) + Reduce("-", 2)
                                                       | ε()
                                                       );
        static readonly PATTERN sno_Expr7       = ζ(() => sno_Expr8) + FENCE(τ("#") + ζ(() => sno_Expr7) + Reduce("#", 2) | ε());
        static readonly PATTERN sno_Expr8       = ζ(() => sno_Expr9) + FENCE(τ("/") + ζ(() => sno_Expr8) + Reduce("/", 2) | ε());
        static readonly PATTERN sno_Expr9       = ζ(() => sno_Expr10) + FENCE(τ("*") + ζ(() => sno_Expr9) + Reduce("*", 2) | ε());
        static readonly PATTERN sno_Expr10      = ζ(() => sno_Expr11) + FENCE(τ("%") + ζ(() => sno_Expr10) + Reduce("%", 2) | ε());
        static readonly PATTERN sno_Expr11      = ζ(() => sno_Expr12)
                                                + FENCE( (τ("^") | τ("!") | τ("**")) + ζ(() => sno_Expr11) + Reduce("^", 2)
                                                       | ε()
                                                       );
        static readonly PATTERN sno_Expr12      = ζ(() => sno_Expr13)
                                                + FENCE( τ("$") + ζ(() => sno_Expr12) + Reduce("$", 2)
                                                       | τ(".") + ζ(() => sno_Expr12) + Reduce(".", 2)
                                                       | ε()
                                                       );
        static readonly PATTERN sno_Expr13      = ζ(() => sno_Expr14) + FENCE(τ("~") + ζ(() => sno_Expr13) + Reduce("~", 2) | ε());
        static readonly PATTERN sno_Expr14      = σ("@") + ζ(() => sno_Expr14) + Reduce("@", 1)
                                                | σ("~") + ζ(() => sno_Expr14) + Reduce("~", 1)
                                                | σ("?") + ζ(() => sno_Expr14) + Reduce("?", 1)
                                                | ζ(() => sno_ProtKwd) % (v => _thx = v) + Shift("ProtKwd", () => _thx)
                                                | ζ(() => sno_UnprotKwd) % (v => _thx = v) + Shift("UnprotKwd", () => _thx)
                                                | σ("&") + ζ(() => sno_Expr14) + Reduce("&", 1)
                                                | σ("+") + ζ(() => sno_Expr14) + Reduce("+", 1)
                                                | σ("-") + ζ(() => sno_Expr14) + Reduce("-", 1)
                                                | σ("*") + ζ(() => sno_Expr14) + Reduce("*", 1)
                                                | σ("$") + ζ(() => sno_Expr14) + Reduce("$", 1)
                                                | σ(".") + ζ(() => sno_Expr14) + Reduce(".", 1)
                                                | σ("!") + ζ(() => sno_Expr14) + Reduce("!", 1)
                                                | σ("%") + ζ(() => sno_Expr14) + Reduce("%", 1)
                                                | σ("/") + ζ(() => sno_Expr14) + Reduce("/", 1)
                                                | σ("#") + ζ(() => sno_Expr14) + Reduce("#", 1)
                                                | σ("=") + ζ(() => sno_Expr14) + Reduce("=", 1)
                                                | σ("|") + ζ(() => sno_Expr14) + Reduce("|", 1)
                                                | ζ(() => sno_Expr15);
        static readonly PATTERN sno_Expr15      = ζ(() => sno_Expr17)
                                                + FENCE( nPush() + ζ(() => sno_Expr16) + Reduce("[]", n => n + 1) + nPop()
                                                       | ε()
                                                       );
        static readonly PATTERN sno_Expr16      = nInc()
                                                + (τ("[") + ζ(() => sno_ExprList) + τ("]") | τ("<") + ζ(() => sno_ExprList) + τ(">"))
                                                + FENCE(ζ(() => sno_Expr16) | ε());
        static readonly PATTERN sno_Expr17      = FENCE( nPush()
                                                         + τ("(")
                                                         + ζ(() => sno_Expr)
                                                         + ( τ(",") + ζ(() => sno_XList) + Reduce(",", n => n + 1)
                                                           | ε() + Reduce("()", 1)
                                                           )
                                                         + τ(")")
                                                         + nPop()
                                                       | ζ(() => sno_Function) % (v => _thx = v) + Shift("Function", () => _thx)
                                                         + τ("(")
                                                         + ζ(() => sno_ExprList)
                                                         + τ(")")
                                                         + Reduce("Call", 2)
                                                       | ζ(() => sno_Id) % (v => _thx = v) + Shift("Id", () => _thx)
                                                         + τ("(")
                                                         + ζ(() => sno_ExprList)
                                                         + τ(")")
                                                         + Reduce("Call", 2)
                                                       | ζ(() => sno_BuiltinVar) % (v => _thx = v) + Shift("BuiltinVar", () => _thx)
                                                       | ζ(() => sno_SpecialNm) % (v => _thx = v) + Shift("SpecialNm", () => _thx)
                                                       | ζ(() => sno_Id) % (v => _thx = v) + Shift("Id", () => _thx)
                                                       | ζ(() => sno_String) % (v => _thx = v) + Shift("String", () => _thx)
                                                       | ζ(() => sno_Real) % (v => _thx = v) + Shift("Real", () => _thx)
                                                       | ζ(() => sno_Integer) % (v => _thx = v) + Shift("Integer", () => _thx)
                                                       );
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN sno_SGoto       = (σ("S") | σ("s")) % (_ => _sf = "S");
        static readonly PATTERN sno_FGoto       = (σ("F") | σ("f")) % (_ => _sf = "F");
        static readonly PATTERN sno_SorF        = ζ(() => sno_SGoto) | ζ(() => sno_FGoto);
        static readonly PATTERN sno_Target      = τ("(") % (_ => _brackets = "()") + ζ(() => sno_Expr) + τ(")")
                                                | τ("<") % (_ => _brackets = "<>") + ζ(() => sno_Expr) + τ(">");
        static readonly PATTERN sno_Goto        = ζ(() => sno_Gray)
                                                + σ(":")
                                                + ζ(() => sno_Gray)
                                                + FENCE( ζ(() => sno_Target)
                                                         + Reduce(() => ":" + _brackets, 1)
                                                         + Shift()
                                                       | ζ(() => sno_SorF)
                                                         + ζ(() => sno_Target)
                                                         + Reduce(() => ":" + _sf + _brackets, 1)
                                                         + FENCE( ζ(() => sno_Gray) + ζ(() => sno_SorF) + ζ(() => sno_Target) + Reduce(() => ":" + _sf + _brackets, 1)
                                                                | Shift()
                                                                )
                                                       );
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN sno_Control     = σ("-") + BREAK(nl + ";");
        static readonly PATTERN sno_Comment     = σ("*") + BREAK(nl);
        static readonly PATTERN sno_Label       = BREAK(" " + tab + nl + ";") % (v => _thx = v) + Shift("Label", () => _thx);
        static readonly PATTERN sno_Stmt        = ζ(() => sno_Label)
                                                + ( ζ(() => sno_White)
                                                    + ζ(() => sno_Expr14)
                                                    + FENCE( Shift()
                                                             + ζ(() => sno_White)
                                                             + ( σ("=") % (v => _thx = v) + Shift("=", () => _thx) + ζ(() => sno_White) + ζ(() => sno_Expr)
                                                               | σ("=") % (v => _thx = v) + Shift("=", () => _thx) + Shift()
                                                               )
                                                           | (τ("?") | ζ(() => sno_White))
                                                             + ζ(() => sno_Expr1)
                                                             + FENCE( ζ(() => sno_White)
                                                                      + ( σ("=") % (v => _thx = v) + Shift("=", () => _thx) + ζ(() => sno_White) + ζ(() => sno_Expr)
                                                                        | σ("=") % (v => _thx = v) + Shift("=", () => _thx) + Shift()
                                                                        )
                                                                    | Shift() + Shift()
                                                                    )
                                                           | Shift()
                                                             + Shift()
                                                             + Shift()
                                                           )
                                                  | Shift()
                                                    + Shift()
                                                    + Shift()
                                                    + Shift()
                                                  )
                                                + FENCE( ζ(() => sno_Goto)
                                                       | Shift() + Shift()
                                                       )
                                                + ζ(() => sno_Gray);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN sno_Commands    = ζ(() => sno_Command) + FENCE(ζ(() => sno_Commands) | ε());
        static readonly PATTERN sno_Command     = nInc()
                                                + FENCE( ζ(() => sno_Comment) % (v => _thx = v) + Shift("comment", () => _thx)
                                                         + Reduce("Comment", 1)
                                                         + σ(nl)
                                                       | ζ(() => sno_Control) % (v => _thx = v) + Shift("control", () => _thx)
                                                         + Reduce("Control", 1)
                                                         + (σ(nl) | σ(";"))
                                                       | ζ(() => sno_Stmt) + Reduce("Stmt", 7) + (σ(nl) | σ(";"))
                                                       );
        static readonly PATTERN sno_Parse       = nPush() + ARBNO(ζ(() => sno_Command)) + Reduce("Parse", n => n) + nPop();
        static readonly PATTERN sno_Compiland   = nPush()
                                                + ARBNO(ζ(() => sno_Command))
                                                + Reduce("Parse", n => n)
                                                + ( icase("END") + (σ(" ") + BREAK(nl) + σ(nl) | σ(nl)) + ARBNO(BREAK(nl) + σ(nl))
                                                  | ε()
                                                  )
                                                + nPop();
        static readonly PATTERN sno_Program     = POS(0) + ζ(() => sno_Compiland) + Pop(t => _tree = t) + RPOS(0);
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly string src              = File.ReadAllText("roman.inc");
        static readonly bool parseSucceeded     = Engine.FULLMATCH(src, sno_Program) != null;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static IEnumerable<List<object>> Commands() { if (_tree != null) for (int i = 1; i < _tree.Count; i++) if (_tree[i] is List<object> cmd) yield return cmd; }
        static bool HasCommand(string tag) { foreach (var cmd in Commands()) if (cmd.Count > 0 && cmd[0] is string t && t == tag) return true; return false; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string PrettyPrint(object? node, int indent = 0) {
            var sb = new StringBuilder();
            var pad = new string(' ', indent * 2);
            if (node is List<object> list) {
                if (list.Count == 0) { sb.Append(pad + "[]"); return sb.ToString(); }
                var tag = list[0]?.ToString() ?? "?";
                if (list.Count == 1) {
                    sb.Append($"{pad}[{tag}]");
                } else if (list.Count == 2 && list[1] is string) {
                    sb.Append($"{pad}[{tag}, \"{list[1]}\"]");
                } else {
                    sb.AppendLine($"{pad}[{tag}");
                    for (int i = 1; i < list.Count; i++) sb.AppendLine(PrettyPrint(list[i], indent + 1));
                    sb.Append($"{pad}]");
                }
            } else {
                sb.Append($"{pad}{node}");
            }
            return sb.ToString();
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void parse_roman_inc_succeeds() => Assert.True(parseSucceeded, "Compiland pattern did not match roman.inc");
        [Fact] public void parse_tree_root_is_Parse() => Assert.Equal("Parse", _tree![0]);
        [Fact] public void parse_tree_has_commands() => Assert.True(_tree!.Count > 1, "Parse tree has no commands");
        [Fact] public void parse_tree_has_Comment() => Assert.True(HasCommand("Comment"), "Expected at least one Comment node");
        [Fact] public void parse_tree_has_Stmt() => Assert.True(HasCommand("Stmt"), "Expected at least one Stmt node");
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void parse_every_Stmt_has_7_children() {
            foreach (var cmd in Commands()) if (cmd[0] is string t && t == "Stmt") Assert.Equal(8, cmd.Count);
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void parse_tree_prints() {
            _out.WriteLine("=== SNOBOL4 Parse Tree for roman.inc ===");
            _out.WriteLine(PrettyPrint(_tree));
            Assert.NotNull(_tree);
        }
    }
}

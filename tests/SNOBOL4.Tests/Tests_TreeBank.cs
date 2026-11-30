using System.Collections.Generic;
using System.IO;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_TreeBank : TestBase {
        static string _tag = "", _wrd = "";
        static List<object> bank = new();
        static readonly Dictionary<string, int> tags = new();
        static readonly Stack<List<object>> stack = new();
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static void init_list()         { bank = new(); tags.Clear(); stack.Clear(); }
        static void push_list(string v) { tags[v] = tags.GetValueOrDefault(v) + 1; stack.Push(new List<object> { v }); }
        static void push_item(string v) => stack.Peek().Add(v);
        static void pop_list()          { var x = stack.Pop(); stack.Peek().Add(x); }
        static void pop_final()         => bank = stack.Pop();
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN tb_Delim        = SPAN(" \n");
        static readonly PATTERN tb_Word         = NOTANY("( )\n") + BREAK("( )\n");
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN tb_Group        = σ("(")
                                                + tb_Word % (v => _tag = v) + λ(() => push_list(_tag))
                                                + ARBNO( tb_Delim
                                                       + FENCE( ζ(() => tb_Group)
                                                              | tb_Word % (v => _wrd = v) + λ(() => push_item(_wrd))
                                                              )
                                                       )
                                                + λ(pop_list)
                                                + σ(")")
                                                ;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN tb_TreeBank     = POS(0)
                                                + λ(init_list)
                                                + λ(() => push_list("BANK"))
                                                + ARBNO( λ(() => push_list("ROOT"))
                                                       + ARBNO(ζ(() => tb_Group) + FENCE())
                                                       + tb_Delim
                                                       + FENCE()
                                                       + λ(pop_list)
                                                       )
                                                + λ(pop_final)
                                                + RPOS(0)
                                                ;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly string src              = File.ReadAllText("VBGinTASA.dat");
        static readonly bool balanceOk          = Engine.FULLMATCH(src, POS(0) + BAL() + RPOS(0)) != null;
        static readonly bool parseSucceeded     = Engine.FULLMATCH(src, tb_TreeBank) != null;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static bool HasTag(List<object> node, string tag) {
            if (node.Count >= 1 && node[0] is string t && t == tag) return true;
            foreach (var child in node) if (child is List<object> c && HasTag(c, tag)) return true;
            return false;
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static int CountRootsWithTag(string tag) { int count = 0; for (int i = 1; i < bank.Count; i++) if (bank[i] is List<object> root && HasTag(root, tag)) count++; return count; }
        [Fact] public void treebank_file_is_balanced() => Assert.True(balanceOk);
        [Fact] public void treebank_parse_succeeds() => Assert.True(parseSucceeded);
        [Fact] public void treebank_bank_tag_is_BANK() => Assert.Equal("BANK", bank[0]);
        [Fact] public void treebank_contains_multiple_roots() => Assert.True(bank.Count > 2);
        [Fact] public void treebank_first_root_tagged_ROOT() => Assert.Equal("ROOT", ((List<object>)bank[1])[0]);
        [Fact] public void treebank_ROOT_count_matches_roots() => Assert.Equal(bank.Count - 1, tags["ROOT"]);
        [Fact] public void treebank_VBG_nodes_present() => Assert.True(CountRootsWithTag("VBG") > 0);
        [Fact] public void treebank_first_sentence_contains_VBG() => Assert.True(HasTag((List<object>)bank[1], "VBG"));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void treebank_most_roots_contain_VBG() {
            int rootCount = bank.Count - 1;
            int vbgRoots = CountRootsWithTag("VBG");
            Assert.True(vbgRoots > rootCount / 2, $"only {vbgRoots} of {rootCount} roots contain VBG");
        }
    }
}

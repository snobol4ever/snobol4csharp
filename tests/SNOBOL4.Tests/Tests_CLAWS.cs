using System.Collections.Generic;
using System.IO;
using SNOBOL4;
using static SNOBOL4.S4;
using Xunit;
namespace SNOBOL4.Tests {
    public class Tests_CLAWS : TestBase {
        static string _num = "", _wrd = "", _tag = "";
        static readonly Dictionary<int, Dictionary<string, Dictionary<string, int>>> mem = new();
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static void token() {
            int num = int.Parse(_num);
            if (!mem.ContainsKey(num)) mem[num] = new();
            if (!mem[num].ContainsKey(_wrd)) mem[num][_wrd] = new();
            if (!mem[num][_wrd].ContainsKey(_tag)) mem[num][_wrd][_tag] = 0;
            mem[num][_wrd][_tag]++;
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static readonly PATTERN cl_Claws        = POS(0)
                                                + ARBNO( FENCE( SPAN(DIGITS) % (v => _num = v) + σ("_CRD") + SPAN(" \n") + σ(":_PUN")
                                                              | (NOTANY("_") + BREAK("_")) % (v => _wrd = v)
                                                                + σ("_")
                                                                + (ANY(UCASE) + SPAN(DIGITS + UCASE)) % (v => _tag = v) + λ(token)
                                                              )
                                                       + SPAN(" \n")
                                                       )
                                                + RPOS(0)
                                                ;
        static readonly bool parseSucceeded     = Engine.FULLMATCH(File.ReadAllText("CLAWS5inTASA.dat"), cl_Claws) != null;
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void claws_parse_succeeds() => Assert.True(parseSucceeded);
        [Fact] public void claws_produces_244_sentences() => Assert.Equal(244, mem.Count);
        [Fact] public void claws_sentence_1_contains_taxing() => Assert.True(mem[1].ContainsKey("taxing"));
        [Fact] public void claws_taxing_tagged_VVG() => Assert.True(mem[1]["taxing"].ContainsKey("VVG"));
        [Fact] public void claws_taxing_VVG_count_is_1() => Assert.Equal(1, mem[1]["taxing"]["VVG"]);
        [Fact] public void claws_sentence_1_contains_power() => Assert.True(mem[1].ContainsKey("power"));
        [Fact] public void claws_power_tagged_NN1() => Assert.True(mem[1]["power"].ContainsKey("NN1"));
        [Fact] public void claws_sentence_1_that_tagged_CJT() => Assert.True(mem[1].ContainsKey("That") && mem[1]["That"].ContainsKey("CJT"));
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        [Fact] public void claws_VVG_tags_appear_across_corpus() {
            int count = 0;
            foreach (var sent in mem.Values) foreach (var wordTags in sent.Values) if (wordTags.ContainsKey("VVG")) count++;
            Assert.True(count > 0);
        }
    }
}

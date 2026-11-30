using System;
using System.Collections.Generic;
namespace SNOBOL4 {
    public sealed class _nPush : PATTERN {
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            Action a1 = () => { st.itop += 1; };
            Action a2 = () => { st.istack.Add(0); };
            st.cstack.Add(a1);
            st.cstack.Add(a2);
            yield return new Slice(st.pos, st.pos);
            st.cstack.RemoveAt(st.cstack.Count - 1);
            st.cstack.RemoveAt(st.cstack.Count - 1);
        }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _nInc : PATTERN {
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            Action act = () => { st.istack[st.itop] += 1; };
            st.cstack.Add(act);
            yield return new Slice(st.pos, st.pos);
            st.cstack.RemoveAt(st.cstack.Count - 1);
        }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _nPop : PATTERN {
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            Action a1 = () => { st.istack.RemoveAt(st.istack.Count - 1); };
            Action a2 = () => { st.itop -= 1; };
            st.cstack.Add(a1);
            st.cstack.Add(a2);
            yield return new Slice(st.pos, st.pos);
            st.cstack.RemoveAt(st.cstack.Count - 1);
            st.cstack.RemoveAt(st.cstack.Count - 1);
        }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _Shift : PATTERN {
        readonly string _tag;
        readonly Func<object>? _val;
        public _Shift() { _tag = ""; _val = null; }
        public _Shift(string tag) { _tag = tag; _val = null; }
        public _Shift(string tag, Func<object> val) { _tag = tag; _val = val; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            var tag = _tag;
            var val = _val;
            Action act = () => { var node = new List<object> { tag }; if (val != null) node.Add(val()); st.vstack.Add(node); };
            st.cstack.Add(act);
            yield return new Slice(st.pos, st.pos);
            st.cstack.RemoveAt(st.cstack.Count - 1);
        }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _Reduce : PATTERN {
        readonly string _tag;
        readonly Func<object>? _dynTag;
        readonly int _x;
        static readonly HashSet<string> _transparent = new() { "Σ", "Π", "snoExprList", "|", ".." };
        public _Reduce(string tag, int x = -1) { _tag = tag; _dynTag = null; _x = x; }
        public _Reduce(Func<object> dynTag, int x = -1) { _tag = ""; _dynTag = dynTag; _x = x; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            var tag = _tag;
            var dynTag = _dynTag;
            var x = _x;
            Action act = () => {
                string resolvedTag = dynTag != null ? (dynTag()?.ToString() ?? "") : tag;
                int n = (x == -1) ? (st.itop >= 0 ? st.istack[st.itop] : 0) : x;
                if (n == 0 && resolvedTag == "Σ") { st.vstack.Add(new List<object> { "ε" }); return; }
                if (n == 1 && _transparent.Contains(resolvedTag)) return;
                var node = new List<object> { resolvedTag };
                int start = Math.Max(0, st.vstack.Count - n);
                int actual = st.vstack.Count - start;
                for (int i = start; i < start + actual; i++) node.Add(st.vstack[i]);
                st.vstack.RemoveRange(start, actual);
                st.vstack.Add(node);
            };
            st.cstack.Add(act);
            yield return new Slice(st.pos, st.pos);
            st.cstack.RemoveAt(st.cstack.Count - 1);
        }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _Pop : PATTERN {
        readonly Action<List<object>> _set;
        public _Pop(Action<List<object>> set) { _set = set; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            var set = _set;
            Action act = () => { var top = st.vstack[st.vstack.Count - 1]; st.vstack.RemoveAt(st.vstack.Count - 1); set(top); };
            st.cstack.Add(act);
            yield return new Slice(st.pos, st.pos);
            st.cstack.RemoveAt(st.cstack.Count - 1);
        }
    }
}

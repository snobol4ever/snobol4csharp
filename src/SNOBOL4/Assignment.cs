using System;
using System.Collections.Generic;
namespace SNOBOL4 {
    public sealed class _Δ : PATTERN {
        readonly PATTERN _P;
        readonly Action<string> _set;
        public _Δ(PATTERN p, Action<string> set) { _P = p; _set = set; }
        public override IEnumerable<Slice> γ() { foreach (var sl in _P.γ()) { _set(Ϣ.Top.subject.Substring(sl.Start, sl.Stop - sl.Start)); yield return sl; } }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _δ : PATTERN {
        readonly PATTERN _P;
        readonly Action<string> _set;
        public _δ(PATTERN p, Action<string> set) { _P = p; _set = set; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            foreach (var sl in _P.γ()) {
                var cap = st.subject.Substring(sl.Start, sl.Stop - sl.Start);
                var set = _set;
                Action act = () => set(cap);
                st.cstack.Add(act);
                yield return sl;
                st.cstack.RemoveAt(st.cstack.Count - 1);
            }
        }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _Θ : PATTERN {
        readonly Action<int> _set;
        public _Θ(Action<int> set) { _set = set; }
        public override IEnumerable<Slice> γ() { var st = Ϣ.Top; _set(st.pos); yield return new Slice(st.pos, st.pos); }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _θ : PATTERN {
        readonly Action<int> _set;
        public _θ(Action<int> set) { _set = set; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        public override IEnumerable<Slice> γ() {
            var st = Ϣ.Top;
            var pos = st.pos;
            var set = _set;
            Action act = () => set(pos);
            st.cstack.Add(act);
            yield return new Slice(st.pos, st.pos);
            st.cstack.RemoveAt(st.cstack.Count - 1);
        }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _Λ : PATTERN {
        readonly Func<bool> _t;
        public _Λ(Func<bool> t) { _t = t; }
        public override IEnumerable<Slice> γ() { var st = Ϣ.Top; if (_t()) yield return new Slice(st.pos, st.pos); }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _λ : PATTERN {
        readonly Action _c;
        public _λ(Action c) { _c = c; }
        public override IEnumerable<Slice> γ() { var st = Ϣ.Top; st.cstack.Add(_c); yield return new Slice(st.pos, st.pos); st.cstack.RemoveAt(st.cstack.Count - 1); }
    }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public sealed class _ζ : PATTERN { readonly Func<PATTERN> _f; public _ζ(Func<PATTERN> f) { _f = f; } public override IEnumerable<Slice> γ() { foreach (var s in _f().γ()) yield return s; } }
}

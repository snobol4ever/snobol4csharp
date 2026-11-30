using System;
using System.IO;
namespace SNOBOL4 {
    public enum TraceLevel { Off = 0, Warning = 1, Info = 2, Debug = 3 }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
    public static class Tracer {
        static TraceLevel _level = TraceLevel.Off;
        static int _window = 12;
        static TextWriter _out = Console.Error;
        public static TraceLevel Level => _level;
        public static bool IsDebug => _level >= TraceLevel.Debug;
        public static bool IsInfo => _level >= TraceLevel.Info;
        public static bool IsWarning => _level >= TraceLevel.Warning;
        public static void TRACE(TraceLevel level = TraceLevel.Off, int window = 12, TextWriter? output = null) { _level = level; _window = window; if (output != null) _out = output; }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string Window(MatchState st) {
            int pos = st.pos;
            int size = _window;
            int len = st.subject.Length;
            var left = st.subject.Substring(Math.Max(0, pos - size), Math.Min(pos, size));
            var right = st.subject.Substring(pos, Math.Min(size, len - pos));
            var padLeft = new string(' ', Math.Max(0, size - left.Length));
            var padRight = new string(' ', Math.Max(0, size - right.Length));
            return $"'{Esc(padLeft + left)}'|{pos,4}|'{Esc(right + padRight)}'";
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        static string Esc(string s) => s.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
        static string Indent(MatchState st) => new string(' ', st.depth * 2);
        static void Emit(string win, string indent, string msg) => _out.WriteLine($"{win}   {indent}{msg}");
        public static void Debug(MatchState st, string patName) { if (!IsDebug) return; Emit(Window(st), Indent(st), $"{patName} trying({st.pos})..."); }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        public static void Info(MatchState st, string patName, int start, int stop) {
            if (!IsInfo) return;
            var matched = st.subject.Substring(start, stop - start);
            Emit(Window(st), Indent(st), $"{patName} SUCCESS({start},{stop - start})={Esc(matched)}");
        }
/*----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
        public static void InfoZ(MatchState st, string patName) { if (!IsInfo) return; Emit(Window(st), Indent(st), $"{patName} SUCCESS({st.pos},0)="); }
        public static void Warn(MatchState st, string patName) { if (!IsWarning) return; Emit(Window(st), Indent(st), $"{patName} backtracking({st.pos})..."); }
    }
}

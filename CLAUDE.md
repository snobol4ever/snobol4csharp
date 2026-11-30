# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

SNOBOL4csharp: a C# port of the SNOBOL4python pattern-matching engine (lazy, backtracking, first-class patterns). It ships as a library (`src/SNOBOL4`, NuGet id `SNOBOL4csharp`) and has an xUnit suite (`tests/SNOBOL4.Tests`). When behavior is in question, SNOBOL4python is the reference implementation. Several tests port SNOBOL4python programs directly.

## Commands

Both projects target **net10.0**. The `.csx` examples `#r` the Debug build (`src/SNOBOL4/bin/Debug/net10.0/SNOBOL4.dll`, script-relative), so build Debug before running them.

```bash
dotnet build SNOBOL4csharp.sln                 # build library + tests
dotnet test tests/SNOBOL4.Tests                # full suite (287 tests, ~2s)
dotnet test tests/SNOBOL4.Tests --filter "FullyQualifiedName~Tests_Arbno"          # one class
dotnet test tests/SNOBOL4.Tests --filter "FullyQualifiedName~Tests_Porter.<Method>" # one test
dotnet pack src/SNOBOL4 -c Release             # NuGet package (version in SNOBOL4.csproj)
dotnet-script examples/hello.csx               # examples need the dotnet-script global tool
bash snapshot.sh [label]                       # zip snapshot into the parent directory
```

There is no separate linter. `Nullable` is enabled and `ImplicitUsings` is disabled, so every file declares its own `using`s.

xUnit collection parallelization is turned off (`xunit.runner.json`). Corpus data files (`*.dat`, `porter_*.txt`, `roman.inc`) are copied to the test output directory. Tests open them by relative filename, so add any new data file as `<Content … CopyToOutputDirectory>` in the test csproj.

## Code style (all `.cs` under `src/` and `tests/`)

- **No comments and no blank lines.** The only comment allowed is the separator line: `/*`, then dashes, then `*/`, exactly 200 characters, at column 0.
- **200-column limit, measured in UTF-8 bytes.** The Greek identifiers take 2 bytes each.
- **An item that fits on one line goes on one line.** An item is a member, a statement, or a block with its else/catch chain.
- **An item that doesn't fit opens its block on its own line.** Each child then goes on its own line one level deeper, by the same rule.
- **Separators between members.** In namespace and type bodies, a separator goes between each multi-line member and its neighbours. Consecutive one-line members (fields, `=>` one-liners) form one group with no separators inside it.

## Architecture

**Generator-based matching.** Every pattern subclasses `PATTERN` (Core.cs) and implements one method, `IEnumerable<Slice> γ()`. Each yielded `Slice` is one alternative match at the current cursor. Backtracking happens when the consumer calls `MoveNext()` again. Every primitive follows this contract:
- set `st.pos` to the end of the match before yielding;
- restore `st.pos` after the yield resumes;
- yield nothing to fail.

`_Σ` (sequence) drives backtracking iteratively with an array of enumerators and a cursor index. `_Π` is alternation. `_π` is optional. The `+` and `|` operators flatten into these n-ary nodes.

**Match state is implicit, not passed.** `Ϣ` is a `[ThreadStatic]` stack of `MatchState`. `γ()` takes no arguments; patterns read `Ϣ.Top`. A `MatchState` holds:
- `pos` and `subject`;
- `cstack`, the deferred-action queue;
- `istack`/`itop`, the child counters for nPush/nInc/nPop;
- `vstack`, the parse-tree stack;
- `depth`, used only for trace indentation.

**Commit protocol (the key invariant).** `Engine.SEARCH` (S4.cs) tries each start position. It pushes a fresh `MatchState`, takes the *first* slice from `P.γ()`, and then runs every Action left on `cstack`, in order. Conditional patterns push their Action before yielding and pop it on backtrack, so only actions on the winning path survive. `MATCH` and `FULLMATCH` are `SEARCH` with `POS(0)` / `RPOS(0)` added. `F` is the exception that ABORT and `FENCE()` use to cut all backtracking.

**Naming convention (Greek pairs).** Uppercase means *immediate*: it fires during matching and is never rolled back. Lowercase means *conditional*: it goes through cstack and fires only on commit.
- `Δ/δ`: value capture, i.e. `P * setter` / `P % setter` (SNOBOL4 `$` / `.`)
- `Θ/θ`: cursor capture
- `Λ/λ`: predicate / action
- `Φ/φ`: regex with named-group callback

`ζ(() => p)` defers a pattern reference so recursive grammars can be built.

Pattern classes are named with an underscore (`_σ`, `_ARBNO`, …). Public construction goes through the static factory `S4`, which callers import with `using static SNOBOL4.S4;`.

**Shift/Reduce (ShiftReduce.cs)** builds `List<object>` parse trees on `vstack`. Its actions go through cstack, so they are backtrack-safe. `nPush/nInc/nPop` count the children that `Reduce(tag)` folds.

**Tracing (Trace.cs).** Calls like `Tracer.Debug/Info/Warn(st, …)` inside `γ()` are guarded and cost nothing when off. Enable tracing with `TRACE(TraceLevel.X, window, writer)`. The output format mirrors SNOBOL4python's.

## Gotchas

- **Immediate captures (`*`, `Δ`, `Θ`, `Φ`) fire on every SEARCH start-position attempt, including attempts that fail.** Capturing into static or shared fields gets polluted. Build patterns in factory methods that close over fresh per-call locals: see `Tests_Porter.cs`, and the `ParseContext` class in `Tests_Snobol4Parser.cs`.
- `%` and `*` bind tighter than `+`, so `A + B % f` means `A + (B % f)`.
- For recursive grammars, declare `PATTERN? x = null;` and refer to it through `ζ(() => x!)` before assigning it.

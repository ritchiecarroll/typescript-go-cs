<!-- typescript-go-cs:performance -->
# Performance

These times were measured with go2cs 1.26.12.1.

The converted compiler is slower than native Go. That is expected for a line-by-line translation running on a
different runtime, and it is improving. The table gives seconds. Each time is split into start-up (the time before any
TypeScript work begins) and work (everything after it), so the work columns can be compared directly.

<!-- Measured 2026-12-26 (the readings of 2026-11-20 with 1.26.11.1 are in this file's
     history). Method, as this section's draft states it: start-up = the median wall of the row's
     OWN binary on its minimal input (an empty .ts file; for mfdemo, a project holding only a tsconfig.json); work =
     the row's median wall minus that start-up; median of 5 timed runs after 1 warm-up, one process per run, after one
     verify run whose stdout SHA-256 equalled native's (11 of 11 cases). Harness: tsbench (the go2cs perf run's armab
     plus an argument column and CPU time). The compiler
     sources: TypeScript ba29a56299, built natively by go1.26.12; the C# is this repository's src/ at c8ac069ca8. Inputs:
     the 17,422-unit parser corpus from go/cmd/parsecorpus-extract; the
     101-unit slice is every 74th of the 7,404 single-file compiler tests (the same ids as the go2cs repository's
     docs/phase4/data/ts-perf/units-101.txt). -->
Measured 2026-12-26 on a laptop with an AMD Ryzen 5 PRO 6650U, 30.8 GB of RAM and Windows 11. The native column is Go 1.26.12
for windows/amd64; the converted columns are win-x64 on .NET 10 (SDK 10.0.400, runtime 10.0.11) against go.* 1.26.12.1.

Each cell reads start-up + work = total, in seconds.

| Case | What runs | Go | Converted, JIT |
|:--|:--|--:|--:|
| Parse | `parsedemo`, the 17,422-file parser corpus in one process | 0.03 + 2.85 = 2.88 | 1.45 + 19.51 = 20.96 |
| Type-check | `checkdemo`, 101 compiler-test files, each its own program, in one process | 0.07 + 3.13 = 3.20 | 3.57 + 31.19 = 34.76 |
| Emit | `emitdemo`, the same files, JavaScript and `.d.ts` | 0.08 + 2.93 = 3.01 | 3.77 + 30.00 = 33.77 |
| Multi-file | `mfdemo` on `shop` and `legacy` | 0.03 + 0.42 = 0.45 | 2.46 + 8.34 = 10.80 |

The same four cases measured with go2cs 1.26.11.1 on 2026-11-20 took 19.98, 51.39, 49.34 and 12.77 s in total. Those runs
were on another day, with Go 1.26.11, so small differences between the two sets mean little: type-check and emit are about
a third faster now, and parse reads 5% slower.

Every converted run printed exactly what the native build printed: each case's output was compared by SHA-256 before
any run was timed.

Native AOT measurements are a work in progress and are not reported yet. Publishing a program this large with Native
AOT currently takes hours and a lot of memory; go2cs's
[known issues](https://go2cs.net/KnownIssues.html#a-native-aot-publish-of-a-program-that-references-the-packages-is-slow-and-large)
page explains why.
<!-- 2026-11-28 (owner): AOT runs stopped as impractical (a full-trim publish took 7.2 h); the page reports none.
     Earlier wording: "There is no Native AOT column yet. A Native AOT publish of `checkdemo` for win-x64 on this
     machine did not finish in 2.5 hours: the AOT compiler was still working, at a 13 GB peak, when it was stopped. It
     did not run out of memory."
     The publish: dotnet publish checkdemo.csproj -c Release -r win-x64 -p:PublishAot=true
     -p:GoStdLibVersion=1.26.11.1; SDK 10.0.400, ILC 10.0.11; started 02:55, stopped at 05:30 local (9,295 s), ilc.exe
     at about 2.6 CPU-hours. One attempt, as ruled; not retried. -->

## Where the time goes

These are the largest differences we measured, and each is a target for future work in go2cs.

- **Start-up.** On win-x64, a converted demo spends 1.5 to 3.8 s before it does any work, where native Go on
  windows/amd64 needs 0.03 to 0.08 s: compiling methods on first call, running every package's initializers, and
  building Go-style method sets by reflection the first time a type is asserted to an interface. Native AOT removes
  the compiling; the rest remains.
- **Garbage collection.** The converted compiler allocates much more than the Go original: 7.5 GB over the 101-file
  type-check on win-x64, half of the 15.4 GB it allocated with go2cs 1.26.11.1. Collection pauses were about 8% of that
  type-check's time (2.9 s of 37 s in a traced run). The demo projects here turn on server garbage collection with dynamic
  adaptation off: with it the type-check takes 34.8 s, and 57.9 s with the default workstation collector. It costs memory, a
  peak working set of 7.8 GB against 0.6 GB. go2cs's [tuning guide](https://go2cs.net/Tuning.html) explains the setting.
- **Pointers into structs and slices.** Go takes the address of a field or an element for free; in .NET each such pointer is
  a small object. Pointers to fields were 32% of all bytes allocated in the win-x64 type-check, pointers to elements 17%,
  and the cached views that hold them 4%. With go2cs 1.26.11.1, field pointers and their views were 66%.
  <!-- Traced 2026-12-26, one run of check-101 under dotnet-trace's gc-verbose profile, read with TraceEvent (GC stats, and
       GCAllocationTick bytes by type): 6 collections, 2,883 ms of pauses in 37,051 ms, 7.52 GB allocated. By type family:
       FieldRefBox 32.2%, ElemRefBox 17.4%, ViewEntry 3.9%. -->
- **Struct hash keys.** Maps keyed by structs hash through .NET's general value-type hash, where Go hashes the
  fields directly. (From an earlier profile on linux/amd64; not re-measured here.)
- **Range-over-func iterators** run on coroutines, which cost a thread hand-off where Go makes a direct call. (From
  the same earlier linux/amd64 profile.)

Fixed in go2cs since the first measurement: a string conversion that copied the rest of the source text for each
non-ASCII character (the largest single source of allocation), nil checks on named maps that went through
reflection, and struct equality that boxed both operands.
<!-- /typescript-go-cs:performance -->

// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Segment))]
[assembly: GoFieldAccess(typeof(SpanMap))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/spanmap/spanmap.go", "spanmap.cs", "ADWsAYKqgqqCACmGAYKUpKSkpKQABBKigpSCgoKCgoKUgoKUgpSChKaCpqqCgoaoooKUrKKClIKCgoKmgoKUgoKCgoKClJaCpoKCrKKCgpSmgoKCgoKUgoKUgoKCgpSClKyigpSCgpSCgpSqooKClIKClIKCgqaqooKClIKClKqigpSCgpSCqoKGgpSCgpSqgoKUqoKClIKClKqCgpSCgpSugoKUgoKUgoKCgpSCgoKCgpSUgriCAAIsgoKUgoKCzoKCgoKClIKCgqaCgoKCpoKCgpSCgoKCgoKUyqqigpSClIKCgpSCgoKUggAGENwAAhyCgoKClIKUpgACIIKCgoKUgpSmqIKCgoKUgoKClKaoggAIHqKCgoKAgqSAgqSUgoKUgoKUgpSUqqaCgoKCqIKCgqqigpSCgpSCggAHJqKCgoKCgoKClIKCypSogqiCrIKCgpSCgoKUAAcQgqaqgoKC7oKm", "224-226:1;379-381:1;459-459:1;489-494:1;512-512:2;664-687:1;666-674:1.1;696-696:1;698-698:2;742-742:1", "", "428=NewTextRange/1/1/1;456=NewTextRange/1/1/1;463=NewTextRange/1/1/1")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("spanmap", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/spanmap")]
public static partial class spanmap_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct originalIndex {}
    internal partial struct segmentGroupAtOriginalPosition {}
    public partial struct Feature {}
    public partial struct Fidelity {}
    public partial struct Kind {}
    public partial struct MappedPosition {}
    public partial struct MappedSpan {}
    public partial struct MappingError {}
    public partial struct MappingErrorKind {}
    public partial struct Segment {}
    [GoBoxViews] public partial struct SpanMap {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(spanmap_package.Fidelity)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spanmapᴛFidelity;
[GoMethodHost(typeof(spanmap_package.MappingError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spanmapᴛMappingError;
[GoMethodHost(typeof(spanmap_package.SpanMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spanmapᴛSpanMap;
[GoMethodHost(typeof(spanmap_package.originalIndex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spanmapᴛoriginalIndex;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class spanmapᴛFidelity {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsExact(this Fidelity f) => spanmap_package.IsExact⁔(f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSingleSegment(this Fidelity f) => spanmap_package.IsSingleSegment⁔(f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNone(this Fidelity f) => spanmap_package.IsNone⁔(f);
}
partial class spanmapᴛMappingError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref MappingError p) => spanmap_package.Error⁔(ref p);
}
partial class spanmapᴛSpanMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MappingError> Validate(this ж<SpanMap> Ꮡm, @string @virtual, @string original) => spanmap_package.Validate⁔(Ꮡm, @virtual, original);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<Segment> Segments(this ж<SpanMap> Ꮡm) => spanmap_package.Segments⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (core.TextRange, Fidelity) VirtualToOriginalSpan(this ж<SpanMap> Ꮡm, core.TextRange r) => spanmap_package.VirtualToOriginalSpan⁔(Ꮡm, r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (core.TextRange, Fidelity) VirtualToOriginalSpanForFeature(this ж<SpanMap> Ꮡm, core.TextRange r, Feature feature) => spanmap_package.VirtualToOriginalSpanForFeature⁔(Ꮡm, r, feature);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool virtualSpanSupportsFeature(this ref SpanMap m, core.TextRange r, Feature feature) => spanmap_package.virtualSpanSupportsFeature⁔(ref m, r, feature);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (core.TextPos, Fidelity) VirtualToOriginalPosition(this ж<SpanMap> Ꮡm, core.TextPos pos) => spanmap_package.VirtualToOriginalPosition⁔(Ꮡm, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (core.TextPos, bool) VirtualToOriginalPositionExact(this ж<SpanMap> Ꮡm, core.TextPos pos) => spanmap_package.VirtualToOriginalPositionExact⁔(Ꮡm, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (core.TextPos, Fidelity) VirtualToOriginalPositionForFeature(this ж<SpanMap> Ꮡm, core.TextPos pos, Feature feature) => spanmap_package.VirtualToOriginalPositionForFeature⁔(Ꮡm, pos, feature);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Segment, bool) AliasForVirtualSpan(this ж<SpanMap> Ꮡm, core.TextRange r) => spanmap_package.AliasForVirtualSpan⁔(Ꮡm, r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, bool) segmentIndexAt(this ref SpanMap m, core.TextPos pos) => spanmap_package.segmentIndexAt⁔(ref m, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.TextPos insertionPoint(this ref SpanMap m, nint prev) => spanmap_package.insertionPoint⁔(ref m, prev);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.TextPos mapLow(this ref SpanMap m, core.TextPos pos, nint idx, bool @in) => spanmap_package.mapLow⁔(ref m, pos, idx, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.TextPos mapHigh(this ref SpanMap m, core.TextPos pos, nint idx, bool @in) => spanmap_package.mapHigh⁔(ref m, pos, idx, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<MappedPosition> OriginalToVirtualPositions(this ж<SpanMap> Ꮡm, core.TextPos pos, Feature feature) => spanmap_package.OriginalToVirtualPositions⁔(Ꮡm, pos, feature);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<MappedSpan> OriginalToVirtualSpans(this ж<SpanMap> Ꮡm, core.TextRange r, Feature feature) => spanmap_package.OriginalToVirtualSpans⁔(Ꮡm, r, feature);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<MappedSpan> OriginalToVirtualIntersectingSpans(this ж<SpanMap> Ꮡm, core.TextRange r, Feature feature) => spanmap_package.OriginalToVirtualIntersectingSpans⁔(Ꮡm, r, feature);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<originalIndex> origIndex(this ж<SpanMap> Ꮡm) => spanmap_package.origIndex⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Marshal(this ref SpanMap m) => spanmap_package.Marshal⁔(ref m);
}
partial class spanmapᴛoriginalIndex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<Segment>, bool) segmentsAtOriginalPosition(this ж<originalIndex> Ꮡi, core.TextPos pos) => spanmap_package.segmentsAtOriginalPosition⁔(Ꮡi, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<Segment> segmentsEndingAfterPosition(this ref originalIndex i, nint limit, core.TextPos pos) => spanmap_package.segmentsEndingAfterPosition⁔(ref i, limit, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void collectSegmentsEndingAtOrAfter(this ref originalIndex i, nint node, nint start, nint end, nint limit, core.TextPos pos, bool includeEnd, ж<slice<Segment>> Ꮡresults) => spanmap_package.collectSegmentsEndingAtOrAfter⁔(ref i, node, start, end, limit, pos, includeEnd, Ꮡresults);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<segmentGroupAtOriginalPosition> segmentGroupsAtOriginalPosition(this ж<originalIndex> Ꮡi, core.TextPos pos) => spanmap_package.segmentGroupsAtOriginalPosition⁔(Ꮡi, pos);
}
// </MethodForwarders>

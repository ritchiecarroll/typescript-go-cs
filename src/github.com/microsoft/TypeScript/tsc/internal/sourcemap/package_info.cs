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
using iter = go.iter_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.sourcemap_package;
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
[assembly: GoTypeAlias("SourceMappedPosition", "go.github.com.microsoft.TypeScript.tsc.@internal.sourcemap_package.MappedPosition")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<strings_package.Builder, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ECMALineInfo))]
[assembly: GoFieldAccess(typeof(Generator))]
[assembly: GoFieldAccess(typeof(MappedPosition))]
[assembly: GoFieldAccess(typeof(Mapping))]
[assembly: GoFieldAccess(typeof(RawSourceMap))]
[assembly: GoFieldAccess(typeof(SourceMappedPosition))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/sourcemap/decoder.go", "decoder.cs", "ABImsgACEIIAFTSCpoKmgqaCpoKmgoKCgtyCgoKEgoKCpoSCpoKCkoKUgqaClJKClIKUgqaSgpSClIKmkoKUgqaCgpKClIKmgsqmpoKCgoKCgoKCpoKCpoKmgoKmgqaCpoKCgoKCgoKogoKCqJaCqISWgqamgpSkpKSkpA==", "76-82:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/sourcemap/generator.go", "generator.cs", "AEGEAYIABxCWgt6CgoKCgoKUpqiigpSClIKogoKCgoKClJSmgqqCAAIQggACEoKmjIKUqIKCgoSUgoLKooKohIKCgoKolISWgrqClISCloKWgpSEgrimooSCgoKCgqaCgoKCgoKCzKKClIKUgoKCqKKClIKUgpSClIKUgpSCqKKClIKUgpSClIKUgpSClIKoooKCgpSCgpQADBaCgoKUqIKmgoKCgoKCgoKCpoKUpKSkpKQ=", "", "", "210=isBacktrackingSourcePosition/1/1/1;311=String/1/1/6,Clone/1/1/7")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/sourcemap/lineinfo.go", "lineinfo.cs", "AAwUgtyCpoKCgoKUlA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/sourcemap/source_mapper.go", "source_mapper.cs", "ACNEggALIoKCgoKUlIKGgoKCpoKCloKAgICghIKCggAHEoKCgoLeuNyQgoKogoKUgoLclIKCgpQAAhCChpwADh6ygpSCppiCpoKCqNyygpSSgpSClIKYgqaCgqjcgoKCgoKCqLiCgpSCgoKCpqaCgoSogqamgoKCgpSClKaCgqiCgoKUgpSCgpSUgpSCgqY=", "61-63:1;76-111:2;132-135:3;136-140:4;145-147:5;148-152:6;177-179:1;209-211:1;265-265:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/sourcemap/util.go", "util.cs", "AAkWooKCgoKCgpSClIK4")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.sourcemap_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using iter = go.iter_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("sourcemap", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/sourcemap")]
public static partial class sourcemap_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Host {}
    public partial interface Source {}
    public partial struct DocumentPosition {}
    public partial struct DocumentPositionMapper {}
    public partial struct ECMALineInfo {}
    [GoBoxViews] public partial struct Generator {}
    public partial struct MappedPosition {}
    public partial struct Mapping {}
    public partial struct MappingsDecoder {}
    public partial struct NameIndex {}
    public partial struct RawSourceMap {}
    public partial struct SourceIndex {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(sourcemap_package.DocumentPositionMapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sourcemapᴛDocumentPositionMapper;
[GoMethodHost(typeof(sourcemap_package.ECMALineInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sourcemapᴛECMALineInfo;
[GoMethodHost(typeof(sourcemap_package.Generator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sourcemapᴛGenerator;
[GoMethodHost(typeof(sourcemap_package.MappedPosition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sourcemapᴛMappedPosition;
[GoMethodHost(typeof(sourcemap_package.Mapping)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sourcemapᴛMapping;
[GoMethodHost(typeof(sourcemap_package.MappingsDecoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sourcemapᴛMappingsDecoder;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class sourcemapᴛDocumentPositionMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DocumentPosition> GetSourcePosition(this ж<DocumentPositionMapper> Ꮡd, ж<DocumentPosition> Ꮡloc) => sourcemap_package.GetSourcePosition⁔(Ꮡd, Ꮡloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DocumentPosition> GetGeneratedPosition(this ж<DocumentPositionMapper> Ꮡd, ж<DocumentPosition> Ꮡloc) => sourcemap_package.GetGeneratedPosition⁔(Ꮡd, Ꮡloc);
}
partial class sourcemapᴛECMALineInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint LineCount(this ref ECMALineInfo li) => sourcemap_package.LineCount⁔(ref li);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string LineText(this ref ECMALineInfo li, nint line) => sourcemap_package.LineText⁔(ref li, line);
}
partial class sourcemapᴛGenerator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> Sources(this ref Generator gen) => sourcemap_package.Sources⁔(ref gen);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SourceIndex AddSource(this ref Generator gen, @string fileName) => sourcemap_package.AddSource⁔(ref gen, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetSourceContent(this ref Generator gen, SourceIndex sourceIndex, @string contentʗp) => sourcemap_package.SetSourceContent⁔(ref gen, sourceIndex, contentʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NameIndex AddName(this ref Generator gen, @string name) => sourcemap_package.AddName⁔(ref gen, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isNewGeneratedPosition(this ref Generator gen, nint generatedLine, core.UTF16Offset generatedCharacter) => sourcemap_package.isNewGeneratedPosition⁔(ref gen, generatedLine, generatedCharacter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isBacktrackingSourcePosition(this ref Generator gen, SourceIndex sourceIndex, nint sourceLine, core.UTF16Offset sourceCharacter) => sourcemap_package.isBacktrackingSourcePosition⁔(ref gen, sourceIndex, sourceLine, sourceCharacter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldCommitMapping(this ref Generator gen) => sourcemap_package.shouldCommitMapping⁔(ref gen);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void appendMappingCharCode(this ж<Generator> Ꮡgen, rune charCode) => sourcemap_package.appendMappingCharCode⁔(Ꮡgen, charCode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void appendBase64VLQ(this ж<Generator> Ꮡgen, nint inValue) => sourcemap_package.appendBase64VLQ⁔(Ꮡgen, inValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void commitPendingMapping(this ж<Generator> Ꮡgen) => sourcemap_package.commitPendingMapping⁔(Ꮡgen);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addMapping(this ж<Generator> Ꮡgen, nint generatedLine, core.UTF16Offset generatedCharacter, SourceIndex sourceIndex, nint sourceLine, core.UTF16Offset sourceCharacter, NameIndex nameIndex) => sourcemap_package.addMapping⁔(Ꮡgen, generatedLine, generatedCharacter, sourceIndex, sourceLine, sourceCharacter, nameIndex);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AddGeneratedMapping(this ж<Generator> Ꮡgen, nint generatedLine, core.UTF16Offset generatedCharacter) => sourcemap_package.AddGeneratedMapping⁔(Ꮡgen, generatedLine, generatedCharacter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AddSourceMapping(this ж<Generator> Ꮡgen, nint generatedLine, core.UTF16Offset generatedCharacter, SourceIndex sourceIndex, nint sourceLine, core.UTF16Offset sourceCharacter) => sourcemap_package.AddSourceMapping⁔(Ꮡgen, generatedLine, generatedCharacter, sourceIndex, sourceLine, sourceCharacter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AddNamedSourceMapping(this ж<Generator> Ꮡgen, nint generatedLine, core.UTF16Offset generatedCharacter, SourceIndex sourceIndex, nint sourceLine, core.UTF16Offset sourceCharacter, NameIndex nameIndex) => sourcemap_package.AddNamedSourceMapping⁔(Ꮡgen, generatedLine, generatedCharacter, sourceIndex, sourceLine, sourceCharacter, nameIndex);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RawSourceMap> RawSourceMap(this ж<Generator> Ꮡgen) => sourcemap_package.RawSourceMap⁔(Ꮡgen);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<byte> bytes(this ж<Generator> Ꮡgen) => sourcemap_package.bytes⁔(Ꮡgen);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Generator> Ꮡgen) => sourcemap_package.String⁔(Ꮡgen);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Base64DataURL(this ж<Generator> Ꮡgen) => sourcemap_package.Base64DataURL⁔(Ꮡgen);
}
partial class sourcemapᴛMappedPosition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isSourceMappedPosition(this ref MappedPosition m) => sourcemap_package.isSourceMappedPosition⁔(ref m);
}
partial class sourcemapᴛMapping {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<Mapping> Ꮡm, ж<Mapping> Ꮡother) => sourcemap_package.ΔEquals⁔(Ꮡm, Ꮡother);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSourceMapping(this ref Mapping m) => sourcemap_package.IsSourceMapping⁔(ref m);
}
partial class sourcemapᴛMappingsDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string MappingsString(this ref MappingsDecoder d) => sourcemap_package.MappingsString⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Pos(this ref MappingsDecoder d) => sourcemap_package.Pos⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Error(this ref MappingsDecoder d) => sourcemap_package.Error⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Mapping> State(this ref MappingsDecoder d) => sourcemap_package.State⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<ж<Mapping>> Values(this ж<MappingsDecoder> Ꮡd) => sourcemap_package.Values⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Mapping> value, bool done) Next(this ref MappingsDecoder d) => sourcemap_package.Next⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Mapping> captureMapping(this ref MappingsDecoder d, bool hasSource, bool hasName) => sourcemap_package.captureMapping⁔(ref d, hasSource, hasName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Mapping>, bool) stopIterating(this ref MappingsDecoder d) => sourcemap_package.stopIterating⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setError(this ref MappingsDecoder d, @string err) => sourcemap_package.setError⁔(ref d, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Mapping>, bool) setErrorAndStopIterating(this ref MappingsDecoder d, @string err) => sourcemap_package.setErrorAndStopIterating⁔(ref d, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasReportedError(this ref MappingsDecoder d) => sourcemap_package.hasReportedError⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isSourceMappingSegmentEnd(this ref MappingsDecoder d) => sourcemap_package.isSourceMappingSegmentEnd⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint base64VLQFormatDecode(this ref MappingsDecoder d) => sourcemap_package.base64VLQFormatDecode⁔(ref d);
}
// </MethodForwarders>

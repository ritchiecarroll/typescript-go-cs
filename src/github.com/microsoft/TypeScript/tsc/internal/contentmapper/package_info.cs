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
global using jsonꓸMarshalerTo = go.github.com.go_json_experiment.json_package.MarshalerTo;
global using jsonꓸUnmarshalerFrom = go.github.com.go_json_experiment.json_package.UnmarshalerFrom;
global using jsonꓸValue = go.github.com.go_json_experiment.json.jsontext_package.Value;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using context = go.context_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using io = go.io_package;
using ipc = go.github.com.microsoft.TypeScript.tsc.@internal.ipc_package;
using jsonrpc = go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using time = go.time_package;
using xxh3 = go.github.com.zeebo.xxh3_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package;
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
[assembly: GoImplement<DiagnosticDirectiveError, error>(Pointer = true)]
[assembly: GoImplement<InitializeError, error>(Pointer = true)]
[assembly: GoImplement<InvalidVirtualExtensionError, error>(Pointer = true)]
[assembly: GoImplement<MappedDiagnosticDirective, go.github.com.go_json_experiment.json_package.MarshalerTo>]
[assembly: GoImplement<MappedDiagnosticDirective, go.github.com.go_json_experiment.json_package.UnmarshalerFrom>(Pointer = true)]
[assembly: GoImplement<ProjectError, error>(Pointer = true)]
[assembly: GoImplement<SupplementalFileCollisionError, error>(Pointer = true)]
[assembly: GoImplement<TransformError, error>(Pointer = true)]
[assembly: GoImplement<closeOnceReadWriteCloser, io_package.ReadWriteCloser>(Pointer = true)]
[assembly: GoImplement<go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package.MappingError, error>(Pointer = true)]
[assembly: GoImplement<host, Host>(Pointer = true)]
[assembly: GoImplement<io_package.ReadWriteCloser, io_package.ReadWriter>]
[assembly: GoImplement<loggedProcess, io_package.ReadWriteCloser>(Pointer = true)]
[assembly: GoImplement<loggingProtocol, go.github.com.microsoft.TypeScript.tsc.@internal.ipc_package.Protocol>(Pointer = true)]
[assembly: GoImplement<projectLease, Project>(Pointer = true)]
[assembly: GoImplement<rejectHandler, go.github.com.microsoft.TypeScript.tsc.@internal.ipc_package.Handler>]
[assembly: GoImplement<retainedProject, Project>(Pointer = true)]
[assembly: GoImplement<stderrLogger, io_package.Writer>(Pointer = true)]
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
[assembly: GoFieldAccess(typeof(DiagnosticDirectiveError))]
[assembly: GoFieldAccess(typeof(InitializeError))]
[assembly: GoFieldAccess(typeof(MappedDiagnosticDirective))]
[assembly: GoFieldAccess(typeof(Mapper))]
[assembly: GoFieldAccess(typeof(closeOnceReadWriteCloser))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package.Segment))]
[assembly: GoFieldAccess(typeof(host))]
[assembly: GoFieldAccess(typeof(mapperConn))]
[assembly: GoFieldAccess(typeof(mapperTimingCollector))]
[assembly: GoFieldAccess(typeof(positionNormalizer))]
[assembly: GoFieldAccess(typeof(projectEntry))]
[assembly: GoFieldAccess(typeof(projectLease))]
[assembly: GoFieldAccess(typeof(retainedProject))]
[assembly: GoFieldAccess(typeof(timingCollector))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/contentmapper/contentmapper.go", "contentmapper.cs", "ABE0ABZAqIKogpSkpMyCgqSmgpSkpAAEFIKCgoKCgoKCgqyCgoKUgoKCgoKUgoKUgoKUlKiCgoKCgoKm")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/contentmapper/host.go", "host.cs", "ABtAgqaCpgAQKoIABhCCAA4mgpSkpKSkpAAeRoKmgpSkpKSkpKSkpAA/qAGCuIKCAAcQpoI=", "", "", "228=operationTimingSince/1/5/1,operationTimingSince/2/5/2,operationTimingSince/3/5/3,operationTimingSince/4/5/4,operationTimingSince/5/5/5")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/contentmapper/hostimpl.go", "hostimpl.cs", "AHm4AoKWgoKClKaigoCCpIKUgoKCgqaCgoKCpgA8lgGigqaiABMoooKCgpSCgqaigoKClIKCgoKCAAcQpoKCgqSCgqaCgoKCgqSmAAsgggAOIoKCgoKUpoKCgpSmgoKCpoKCgqaCgoKmgoKCAAkUooKCgoKCgpSClKaigoKCgpSUggAPEIKCggAQEqKAkqaCgpSugqiCgoKigpSCgoKCgoKClIKCgqSClIKCgpSCooKUgoKCgoKCgoKCgpSCgoKUgpSClJS4goKCkJKmgqaigoKClJSCgoKClIKCgoKUgpSCgpSUooKUgoKCgpSClIKCgoKCgoKSgoKkgpSCpoKCgoKUpqKCgoKCgoKCgoKCpqKClIKClIKClJKC3IKClIKClIKUgpSClIKCgqaCgoKCgpSCgpS0goKUgrS2AAcQgqaikoKCgqaigoKCgoKCgpSCgoKCgpSmgpC4griCprKClIKClJKCyoKClIKClKqigoKCgoKCgoKmgoKCgoKCgqaqooKCpqKClIKCgoKUgpSCgoKCgoIAECKigqaigJKmooKCgoKClIKCgoKUkpSUpqKCgoKCgpSCgoKCgpSCgpSUgqamsoKCgoKClIKClIKClIKClJSCpqKCgoKCgpSCgoKClIKCppSCpqKCgoKCgpSCgoKClIKUlKaigoKCgoKClIKCgpSUgoKmgoKClKaigoKCgoKCgoKClIKClIKUgoKClIKSpoKUgpSmooKCgoKCgpSCgoKCyoKCuIK4gpSCgpSClIKUgpSCgqSUpoKCgpSCgpTcgoKCgpSUlIKClIKClIKClAAHEqaCgpS4goKUgoKagoKClIKCppSCgpT2woKUgoKy3oKUtIKCgoKUgpSCgoK0goKkgpSCgpSCgpSCgoKCgoKUpoKUlIqClIaCgqamsoKCgoKCgpSCgpSCgpSCgqYACRSCgpS0grSkpoKCpoKClIKUgqS0tIKU3oKmgg==", "472-472:1;495-552:1;522-525:1.1;558-558:1;757-757:1;873-873:1;1023-1025:1;1113-1115:1;1215-1221:1;1280-1282:2", "", "276=snapshot/1/5/1,snapshot/2/5/2,snapshot/3/5/3,snapshot/4/5/4,snapshot/5/5/5;1132=String/1/1/1;1199=NewTextRange/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/contentmapper/transform.go", "transform.cs", "ABI0jIKClLiClKiigpSAgqSCgpSCgoKClIKGgpSUgoKClIKUgoKUgoKCgqaUlIIACRSCggAKFqaCqIKCgqY=", "", "", "98=FileName/1/1/4")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using context = go.context_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using io = go.io_package;
using ipc = go.github.com.microsoft.TypeScript.tsc.@internal.ipc_package;
using jsonrpc = go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using time = go.time_package;
using xxh3 = go.github.com.zeebo.xxh3_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("contentmapper", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/contentmapper")]
public static partial class contentmapper_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface processExitState {}
    [GoBoxViews] internal partial struct closeOnceReadWriteCloser {}
    [GoBoxViews] internal partial struct host {}
    internal partial struct loggedProcess {}
    internal partial struct loggingProtocol {}
    internal partial struct mapperConn {}
    [GoBoxViews] internal partial struct mapperTimingCollector {}
    [GoLocalName("indexedDirective", Number = 1)] internal partial struct normalizeDiagnosticDirectives_indexedDirective {}
    internal partial struct operationTiming {}
    internal partial struct positionNormalizer {}
    internal partial struct projectEntry {}
    [GoBoxViews] internal partial struct projectLease {}
    internal partial struct rejectHandler {}
    [GoBoxViews] internal partial struct retainedProject {}
    internal partial struct stderrLogger {}
    [GoBoxViews] internal partial struct timingCollector {}
    public partial interface Host {}
    public partial interface Project {}
    public partial interface Spawner {}
    public partial struct CloseProjectParams {}
    public partial struct Definition {}
    public partial struct Diagnostic {}
    public partial struct DiagnosticDirectiveError {}
    public partial struct DiagnosticDirectiveErrorKind {}
    public partial struct DiagnosticDirectivePolicy {}
    public partial struct DiagnosticDirectives {}
    public partial struct HostOptions {}
    public partial struct InitializeError {}
    public partial struct InitializeErrorKind {}
    public partial struct InitializeParams {}
    public partial struct InitializeResult {}
    public partial struct InvalidVirtualExtensionError {}
    public partial struct Manifest {}
    [GoBoxViews] public partial struct MappedDiagnosticDirective {}
    public partial struct MappedOutput {}
    public partial struct MappedResult {}
    [GoBoxViews] public partial struct Mapper {}
    public partial struct MapperTimings {}
    public partial struct OpenProjectParams {}
    public partial struct OpenProjectResult {}
    public partial struct OperationTiming {}
    public partial struct OptionDiagnostic {}
    public partial struct OptionDiagnosticResult {}
    public partial struct OptionPathSegment {}
    public partial struct PositionEncoding {}
    public partial struct ProjectError {}
    public partial struct ProjectErrorKind {}
    public partial struct ProjectSpec {}
    public partial struct Request {}
    public partial struct Result {}
    public partial struct SourceFiles {}
    public partial struct SupplementalFileCollisionError {}
    public partial struct SupplementalOutput {}
    public partial struct Timings {}
    public partial struct TransformError {}
    public partial struct TransformErrorKind {}
    public partial struct TransformParams {}
    public partial struct TransformResult {}
    public partial struct UnusedExpectDirectiveDiagnostic {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸhex() => builtin.initPackage(typeof(encoding.hex_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸipc() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ipc_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjsonrpc() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸlocale() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.locale_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸparser() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.parser_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸspanmap() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸzeeboꓸxxh3() => builtin.initPackage(typeof(go.github.com.zeebo.xxh3_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(contentmapper_package.DiagnosticDirectiveError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛDiagnosticDirectiveError;
[GoMethodHost(typeof(contentmapper_package.InitializeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛInitializeError;
[GoMethodHost(typeof(contentmapper_package.InvalidVirtualExtensionError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛInvalidVirtualExtensionError;
[GoMethodHost(typeof(contentmapper_package.MappedDiagnosticDirective)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛMappedDiagnosticDirective;
[GoMethodHost(typeof(contentmapper_package.Mapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛMapper;
[GoMethodHost(typeof(contentmapper_package.ProjectError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛProjectError;
[GoMethodHost(typeof(contentmapper_package.SpawnerFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛSpawnerFunc;
[GoMethodHost(typeof(contentmapper_package.SupplementalFileCollisionError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛSupplementalFileCollisionError;
[GoMethodHost(typeof(contentmapper_package.Timings)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛTimings;
[GoMethodHost(typeof(contentmapper_package.TransformError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛTransformError;
[GoMethodHost(typeof(contentmapper_package.closeOnceReadWriteCloser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛcloseOnceReadWriteCloser;
[GoMethodHost(typeof(contentmapper_package.host)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛhost;
[GoMethodHost(typeof(contentmapper_package.loggedProcess)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛloggedProcess;
[GoMethodHost(typeof(contentmapper_package.loggingProtocol)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛloggingProtocol;
[GoMethodHost(typeof(contentmapper_package.mapperTimingCollector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛmapperTimingCollector;
[GoMethodHost(typeof(contentmapper_package.operationTiming)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛoperationTiming;
[GoMethodHost(typeof(contentmapper_package.positionNormalizer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛpositionNormalizer;
[GoMethodHost(typeof(contentmapper_package.projectLease)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛprojectLease;
[GoMethodHost(typeof(contentmapper_package.rejectHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛrejectHandler;
[GoMethodHost(typeof(contentmapper_package.retainedProject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛretainedProject;
[GoMethodHost(typeof(contentmapper_package.stderrLogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛstderrLogger;
[GoMethodHost(typeof(contentmapper_package.timingCollector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class contentmapperᴛtimingCollector;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class contentmapperᴛDiagnosticDirectiveError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref DiagnosticDirectiveError e) => contentmapper_package.Error⁔(ref e);
}
partial class contentmapperᴛInitializeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref InitializeError e) => contentmapper_package.Error⁔(ref e);
}
partial class contentmapperᴛInvalidVirtualExtensionError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref InvalidVirtualExtensionError e) => contentmapper_package.Error⁔(ref e);
}
partial class contentmapperᴛMappedDiagnosticDirective {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo(this MappedDiagnosticDirective d, ж<jsontext.Encoder> Ꮡenc) => contentmapper_package.MarshalJSONTo⁔(d, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<MappedDiagnosticDirective> Ꮡd, ж<jsontext.Decoder> Ꮡdec) => contentmapper_package.UnmarshalJSONFrom⁔(Ꮡd, Ꮡdec);
}
partial class contentmapperᴛMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string DiagnosticName(this ref Mapper m) => contentmapper_package.DiagnosticName⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Identity(this ref Mapper m) => contentmapper_package.Identity⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string manifestIdentity(this ref Mapper m) => contentmapper_package.manifestIdentity⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static xxh3.Uint128 TransformIdentity(this ref Mapper m, ж<core.CompilerOptions> Ꮡoptions) => contentmapper_package.TransformIdentity⁔(ref m, Ꮡoptions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<collections.OrderedMap<@string, jsontext.Value>>, error) MarshalDeclaredOptions(this ref Mapper m, ж<core.CompilerOptions> Ꮡoptions) => contentmapper_package.MarshalDeclaredOptions⁔(ref m, Ꮡoptions);
}
partial class contentmapperᴛProjectError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref ProjectError e) => contentmapper_package.Error⁔(ref e);
}
partial class contentmapperᴛSpawnerFunc {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (io.ReadWriteCloser, error) Spawn(this SpawnerFunc f, slice<@string> command, @string dir, io.Writer stderr) => contentmapper_package.Spawn⁔(f, command, dir, stderr);
}
partial class contentmapperᴛSupplementalFileCollisionError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref SupplementalFileCollisionError e) => contentmapper_package.Error⁔(ref e);
}
partial class contentmapperᴛTimings {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Timings Since(this Timings t, Timings previous) => contentmapper_package.Since⁔(t, previous);
}
partial class contentmapperᴛTransformError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref TransformError e) => contentmapper_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this ref TransformError e) => contentmapper_package.Unwrap⁔(ref e);
}
partial class contentmapperᴛcloseOnceReadWriteCloser {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this closeOnceReadWriteCloser recvᴛ, slice<byte> p) => contentmapper_package.Read⁔(recvᴛ, p);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this closeOnceReadWriteCloser recvᴛ, slice<byte> p) => contentmapper_package.Write⁔(recvᴛ, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ж<closeOnceReadWriteCloser> Ꮡc) => contentmapper_package.Close⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, bool) ExitCode(this ref closeOnceReadWriteCloser c) => contentmapper_package.ExitCode⁔(ref c);
}
partial class contentmapperᴛhost {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Timings Timings(this ref host h) => contentmapper_package.Timings⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetLocale(this ж<host> Ꮡh, locale.Locale diagnosticLocale) => contentmapper_package.SetLocale⁔(Ꮡh, diagnosticLocale);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Project Project(this ж<host> Ꮡh, ProjectSpec spec) => contentmapper_package.Project⁔(Ꮡh, spec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error openProjectLocked(this ref host h, context.Context ctx, ж<projectEntry> Ꮡentry) => contentmapper_package.openProjectLocked⁔(ref h, ctx, Ꮡentry);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error closeProject(this ref host h, ж<Mapper> Ꮡmapper, ipc.Conn conn, @string projectHandle) => contentmapper_package.closeProject⁔(ref h, Ꮡmapper, conn, projectHandle);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Action Acquire(this ж<host> Ꮡh, slice<ж<Mapper>> mappers) => contentmapper_package.Acquire⁔(Ꮡh, mappers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Result, error) Transform(this ж<host> Ꮡh, ж<Mapper> Ꮡmapper, Request request) => contentmapper_package.Transform⁔(Ꮡh, Ꮡmapper, request);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Result, error) transformLocked(this ж<host> Ꮡh, ж<Mapper> Ꮡmapper, Request request, @string projectHandle) => contentmapper_package.transformLocked⁔(Ꮡh, Ꮡmapper, request, projectHandle);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ж<host> Ꮡh) => contentmapper_package.Close⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ipc.Conn, PositionEncoding, @string, error) connFor(this ж<host> Ꮡh, ж<Mapper> Ꮡmapper) => contentmapper_package.connFor⁔(Ꮡh, Ꮡmapper);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ipc.Conn, PositionEncoding, @string, error) connForLocked(this ref host h, ж<Mapper> Ꮡmapper) => contentmapper_package.connForLocked⁔(ref h, Ꮡmapper);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void release(this ж<host> Ꮡh, slice<@string> identities) => contentmapper_package.release⁔(Ꮡh, identities);
}
partial class contentmapperᴛloggedProcess {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this loggedProcess recvᴛ, slice<byte> p) => contentmapper_package.Read⁔(recvᴛ, p);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this loggedProcess recvᴛ, slice<byte> p) => contentmapper_package.Write⁔(recvᴛ, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref loggedProcess p) => contentmapper_package.Close⁔(ref p);
}
partial class contentmapperᴛloggingProtocol {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void log(this ref loggingProtocol p, @string direction, any message) => contentmapper_package.log⁔(ref p, direction, message);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<jsonrpc.Message>, error) ReadMessage(this ref loggingProtocol p) => contentmapper_package.ReadMessage⁔(ref p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error WriteRequest(this ref loggingProtocol p, ж<jsonrpc.ID> Ꮡid, @string method, any @params) => contentmapper_package.WriteRequest⁔(ref p, Ꮡid, method, @params);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error WriteNotification(this ref loggingProtocol p, @string method, any @params) => contentmapper_package.WriteNotification⁔(ref p, method, @params);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error WriteResponse(this ref loggingProtocol p, ж<jsonrpc.ID> Ꮡid, any result) => contentmapper_package.WriteResponse⁔(ref p, Ꮡid, result);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error WriteError(this ref loggingProtocol p, ж<jsonrpc.ID> Ꮡid, ж<jsonrpc.ResponseError> ᏑresponseError) => contentmapper_package.WriteError⁔(ref p, Ꮡid, ᏑresponseError);
}
partial class contentmapperᴛmapperTimingCollector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Time startRequest(this ref mapperTimingCollector t) => contentmapper_package.startRequest⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishRequest(this ref mapperTimingCollector t, ж<operationTiming> Ꮡoperation, time.Time start) => contentmapper_package.finishRequest⁔(ref t, Ꮡoperation, start);
}
partial class contentmapperᴛoperationTiming {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void record(this ж<operationTiming> Ꮡt, time.Time start) => contentmapper_package.record⁔(Ꮡt, start);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static OperationTiming snapshot(this ж<operationTiming> Ꮡt) => contentmapper_package.snapshot⁔(Ꮡt);
}
partial class contentmapperᴛpositionNormalizer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (core.TextPos, error) normalizeTextPos(this ref positionNormalizer n, core.TextPos position) => contentmapper_package.normalizeTextPos⁔(ref n, position);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) normalize(this ref positionNormalizer n, nint position) => contentmapper_package.normalize⁔(ref n, position);
}
partial class contentmapperᴛprojectLease {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Project retainLocked(this ж<projectLease> Ꮡp) => contentmapper_package.retainLocked⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Refresh(this ж<projectLease> Ꮡp) => contentmapper_package.Refresh⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<@string>, error) Identities(this ж<projectLease> Ꮡp) => contentmapper_package.Identities⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) Identity(this ж<projectLease> Ꮡp, ж<Mapper> Ꮡmapper) => contentmapper_package.Identity⁔(Ꮡp, Ꮡmapper);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<@string>, error) WatchedFiles(this ж<projectLease> Ꮡp) => contentmapper_package.WatchedFiles⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<OptionDiagnostic> Diagnostics(this ж<projectLease> Ꮡp) => contentmapper_package.Diagnostics⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Result, error) Transform(this ж<projectLease> Ꮡp, ж<Mapper> Ꮡmapper, Request request) => contentmapper_package.Transform⁔(Ꮡp, Ꮡmapper, request);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ж<projectLease> Ꮡp) => contentmapper_package.Close⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error release(this ж<projectLease> Ꮡp) => contentmapper_package.release⁔(Ꮡp);
}
partial class contentmapperᴛrejectHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, error) HandleRequest(this rejectHandler _, context.Context ctx, @string method, jsontext.Value @params) => contentmapper_package.HandleRequest⁔(_, ctx, method, @params);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error HandleNotification(this rejectHandler _, context.Context ctx, @string method, jsontext.Value @params) => contentmapper_package.HandleNotification⁔(_, ctx, method, @params);
}
partial class contentmapperᴛretainedProject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Close(this ж<retainedProject> Ꮡp) => contentmapper_package.Close⁔(Ꮡp);
}
partial class contentmapperᴛstderrLogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this ж<stderrLogger> Ꮡw, slice<byte> data) => contentmapper_package.Write⁔(Ꮡw, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void flush(this ж<stderrLogger> Ꮡw) => contentmapper_package.flush⁔(Ꮡw);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void log(this ref stderrLogger w, @string message) => contentmapper_package.log⁔(ref w, message);
}
partial class contentmapperᴛtimingCollector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<mapperTimingCollector> mapper(this ж<timingCollector> Ꮡt, @string identity) => contentmapper_package.mapper⁔(Ꮡt, identity);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Timings snapshot(this ж<timingCollector> Ꮡt) => contentmapper_package.snapshot⁔(Ꮡt);
}
// </MethodForwarders>

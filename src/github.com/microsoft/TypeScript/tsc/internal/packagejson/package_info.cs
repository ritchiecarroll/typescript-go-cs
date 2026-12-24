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
global using jsonꓸUnmarshalerFrom = go.github.com.go_json_experiment.json_package.UnmarshalerFrom;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package;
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
[assembly: GoImplement<ExportsOrImports, go.github.com.go_json_experiment.json_package.UnmarshalerFrom>(Pointer = true)]
[assembly: GoImplement<JSONValue, go.github.com.go_json_experiment.json_package.UnmarshalerFrom>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ExportsOrImports))]
[assembly: GoFieldAccess(typeof(InfoCache))]
[assembly: GoFieldAccess(typeof(PackageJson))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/packagejson/cache.go", "cache.cs", "AA0aABMeooKCuJSCyKbKgICAgICCgoK4lIKCyICUuICUkICApNqCgqYACBKipqKClIKUgoCAgJCCgpSCgoKUlIKQgoIACBKipqKClKaigpQAAhyigpQADBqC3KKCgpSmooKCpoI=", "29-79:1;50-73:1.1;106-118:1", "", "46=String/1/1/2;75=String/1/1/2;83=AsObject/1/1/2;97=VersionMajorMinor/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/packagejson/expected.go", "expected.cs", "ABAgooKClIKUlLS0tLS0poKmgqaCpoKUpKSkpqTIgqai")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/packagejson/exportsorimports.go", "exportsorimports.cs", "ABculIKmgoKUpoKClKaigqaigqaigqaigoCCgoCAgICAgoKCgoKCgoCmkICAkoKClIKCtg==", "62-72:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/packagejson/jsonvalue.go", "jsonvalue.cs", "ABYsgpSkpKSkpKQACRKCpoKUpKSkpMiCgpSmgoKUpoKClKaUgqaigoKCgoKCgoKUgoKCgoKUgoKCgoKCgpSClKailICCpIKCpIKAgtaAgqSCgoKClJSAgqSCtIKAgqSCtIKAgtaCgILW")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/packagejson/packagejson.go", "packagejson.cs", "ACBEgoCCgraAgoK2gIKCtoCCgramgoCCgoLIgIKCgsiAgoKCyICCgoLsgoKCgoKCgoKCgpSClIKUABoogoyClII=")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("packagejson", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/packagejson")]
public static partial class packagejson_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct Parse_parsed {}
    internal partial struct diagnosticAndArgs {}
    internal partial struct objectKind {}
    internal partial struct typeScriptFields {}
    public partial interface TypeValidatedField {}
    public partial struct ContentMapperFields {}
    public partial struct DependencyFields {}
    [GoBoxViews] [GoValueClone("Value")] public partial struct Expected<T> {}
    [GoBoxViews] public partial struct ExportsOrImports {}
    public partial struct Fields {}
    public partial struct HeaderFields {}
    [GoBoxViews] public partial struct InfoCache {}
    public partial struct InfoCacheEntry {}
    [GoBoxViews] public partial struct JSONValue {}
    public partial struct JSONValueType {}
    [GoBoxViews] public partial struct PackageJson {}
    public partial struct PathFields {}
    public partial struct VersionPaths {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸsemver() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.semver_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(packagejson_package.DependencyFields)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛDependencyFields;
[GoMethodHost(typeof(packagejson_package.Expected<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛExpected;
[GoMethodHost(typeof(packagejson_package.ExportsOrImports)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛExportsOrImports;
[GoMethodHost(typeof(packagejson_package.InfoCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛInfoCache;
[GoMethodHost(typeof(packagejson_package.InfoCacheEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛInfoCacheEntry;
[GoMethodHost(typeof(packagejson_package.JSONValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛJSONValue;
[GoMethodHost(typeof(packagejson_package.JSONValueType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛJSONValueType;
[GoMethodHost(typeof(packagejson_package.PackageJson)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛPackageJson;
[GoMethodHost(typeof(packagejson_package.VersionPaths)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class packagejsonᴛVersionPaths;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class packagejsonᴛDependencyFields {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasDependency(this ref DependencyFields df, @string name) => packagejson_package.HasDependency⁔(ref df, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RangeDependencies(this ref DependencyFields df, Func<@string, @string, @string, bool> f) => packagejson_package.RangeDependencies⁔(ref df, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.Set<@string>> GetRuntimeDependencyNames(this ref DependencyFields df) => packagejson_package.GetRuntimeDependencyNames⁔(ref df);
}
partial class packagejsonᴛExpected {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON<T>(this ж<Expected<T>> Ꮡe, slice<byte> data) => packagejson_package.UnmarshalJSON⁔<T>(Ꮡe, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsPresent<T>(this ref Expected<T> e) => packagejson_package.IsPresent⁔<T>(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T value, bool ok) GetValue<T>(this ref Expected<T> e) => packagejson_package.GetValue⁔<T>(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid<T>(this ref Expected<T> e) => packagejson_package.IsValid⁔<T>(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ExpectedJSONType<T>(this ref Expected<T> e) => packagejson_package.ExpectedJSONType⁔<T>(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ActualJSONType<T>(this ref Expected<T> e) => packagejson_package.ActualJSONType⁔<T>(ref e);
}
partial class packagejsonᴛExportsOrImports {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<ExportsOrImports> Ꮡe, ж<jsontext.Decoder> Ꮡdec) => packagejson_package.UnmarshalJSONFrom⁔(Ꮡe, Ꮡdec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.OrderedMap<@string, ExportsOrImports>> AsObject(this ExportsOrImports e) => packagejson_package.AsObject⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ExportsOrImports> AsArray(this ExportsOrImports e) => packagejson_package.AsArray⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSubpaths(this ExportsOrImports eʗp) => packagejson_package.IsSubpaths⁔(eʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsImports(this ExportsOrImports eʗp) => packagejson_package.IsImports⁔(eʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsConditions(this ExportsOrImports eʗp) => packagejson_package.IsConditions⁔(eʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initObjectKind(this ж<ExportsOrImports> Ꮡe) => packagejson_package.initObjectKind⁔(Ꮡe);
}
partial class packagejsonᴛInfoCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InfoCacheEntry> Get(this ж<InfoCache> Ꮡp, @string packageJsonPath) => packagejson_package.Get⁔(Ꮡp, packageJsonPath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InfoCacheEntry> Set(this ж<InfoCache> Ꮡp, @string packageJsonPath, ж<InfoCacheEntry> Ꮡinfo) => packagejson_package.Set⁔(Ꮡp, packageJsonPath, Ꮡinfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Range(this ж<InfoCache> Ꮡp, Func<tspath.Path, ж<InfoCacheEntry>, bool> f) => packagejson_package.Range⁔(Ꮡp, f);
}
partial class packagejsonᴛInfoCacheEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Exists(this ж<InfoCacheEntry> Ꮡp) => packagejson_package.Exists⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PackageJson> GetContents(this ж<InfoCacheEntry> Ꮡp) => packagejson_package.GetContents⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetDirectory(this ж<InfoCacheEntry> Ꮡp) => packagejson_package.GetDirectory⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InfoCacheEntry> WithPackageDirectory(this ж<InfoCacheEntry> Ꮡp, @string packageDirectory) => packagejson_package.WithPackageDirectory⁔(Ꮡp, packageDirectory);
}
partial class packagejsonᴛJSONValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsPresent(this ref JSONValue v) => packagejson_package.IsPresent⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsFalsy(this ref JSONValue v) => packagejson_package.IsFalsy⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.OrderedMap<@string, JSONValue>> AsObject(this JSONValue v) => packagejson_package.AsObject⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<JSONValue> AsArray(this JSONValue v) => packagejson_package.AsArray⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string AsString(this JSONValue v) => packagejson_package.AsString⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom(this ж<JSONValue> Ꮡv, ж<jsontext.Decoder> Ꮡdec) => packagejson_package.UnmarshalJSONFrom⁔(Ꮡv, Ꮡdec);
}
partial class packagejsonᴛJSONValueType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this JSONValueType t) => packagejson_package.String⁔(t);
}
partial class packagejsonᴛPackageJson {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static VersionPaths GetVersionPaths(this ж<PackageJson> Ꮡp, Actionꓸꓸꓸ<ж<diagnostics.Message>, any> trace) => packagejson_package.GetVersionPaths⁔(Ꮡp, trace);
}
partial class packagejsonᴛVersionPaths {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Exists(this ж<VersionPaths> Ꮡv) => packagejson_package.Exists⁔(Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.OrderedMap<@string, slice<@string>>> GetPaths(this ж<VersionPaths> Ꮡv) => packagejson_package.GetPaths⁔(Ꮡv);
}
// </MethodForwarders>

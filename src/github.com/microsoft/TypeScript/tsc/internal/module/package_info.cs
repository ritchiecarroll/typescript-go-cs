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
global using coreꓸResolutionMode = go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ModuleKind;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using packagejson = go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.module_package;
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
[assembly: GoImplement(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package.Expected<>), typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package.TypeValidatedField), Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ParsedPatterns))]
[assembly: GoFieldAccess(typeof(ResolvedModule))]
[assembly: GoFieldAccess(typeof(Resolver))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.CompilerOptions))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package.InfoCacheEntry))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package.PackageJson))]
[assembly: GoFieldAccess(typeof(moduleResolutionCache))]
[assembly: GoFieldAccess(typeof(parsedPatternsCache))]
[assembly: GoFieldAccess(typeof(resolutionState))]
[assembly: GoFieldAccess(typeof(resolved))]
[assembly: GoFieldAccess(typeof(typeRefDirectiveResolutionCache))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/module/cache.go", "cache.cs", "ABYsgqaCAA4egqaC7oKCgpQACR6KyoKClA==", "", "", "71=NewInfoCache/1/1/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/module/resolver.go", "resolver.cs", "ACI4gqaipoKmggALHLKCuKKClAATOAACFAAHEIKCgpSmgqaUgoK0goK0grSmgoKUgpQADyKOAAkUjtyClJSmgoKUpqKmgqaCgsisgpSUAAcQgoK4lIKCkqaClIKmlKaigpTugoK4goKCpoKCgraCyIKUgrS2goKCpKa4gpSmooKCgoKClKayhqYACBSClIKClIKCpqKCgoKCpqKCgoIABxAABxKkgoKkgoKCgoKUlISCgoKkpoKmgqiCgoKUgpSClIKUpoKCgpSmgoKClKyigpSCgoKCgpSUgoKCpJSCpqaiuIKUlvaigoKClKaCAAASgpSCgoKClJSmooCCtoKCgqaCgqaCgqSUgqSAgqSCgriCgrqmopKChJSCgpSCgoKUgoKClAABHoKUgoKClKaigoKUlJKCgoKUlIaClKaSpoKUprSCpoKClLSCgoLGgpSCgriClKa+goK4goCAgICCgpSQgpSCgoKCgoKCgoKCgoKCuPawloKCgpSUgoKCgpSCgoKUkoKClIIABxCUgpSUgoKUlIKCgpSUhoKCgpSmgoKClJSkgoKUlIKClICCgqSmgpSAgICAkIKCgqSCgoKUgpSAgIKCpoKmkICAkoKUpIKClJSCgtqClKaClKaEAAYegoSChJQACBaCpoKCuoKClIKCgoKCgoKUgoKCggAIEqaGkoKClIKUpqKCggABEIKEgoKkgqiCgqSUpqKogoKUlqaigoKClKaCgriCgoKClJSmpgACEoKCgoKmgoKUpoSEgoKUgoKmgoLKgoKCgqaCgpSKgoKmpoKChKaCgoykgpKCgqSCgsqmooKIgoKCpqaigpSCgoKCgoKClKaigpSCgpSCgoKUgoKCgrimgoK4hpSmooKmhJS4gqaigoKmlJKCAAgYooKCgpSCgoKCloKCkgAFEIKClIKCgrimooKmgqaUgoKIgoKUloKmgoK4goKUloKUhoCCtoKWgoSUgoKUgqaCpqaigqSCgoKClJSCgoKCtqaCgpSagpSmhIKCqIKmpoKCgpSChIKClKaCgpSmgoKCppSCgqaCgqaCgqakgoKmgoKmgoKmpIKCpoKCpqqCgIKkgIK2goKmgoCCpICCtqSCgIKkgIK2goKmgoCCpICCtoKCpqSEgoKmgoKmyIKCktymgoKmgoKCgoKmpoKCgpSCgpSmooKCpqaymIKSooLKgoKqgoKogoKCgpSCgoKmgoKUpoKCgpSUgqSCgoSUuIKChJS6goKUlKyCgpKOgtymgpLupqKClIKUgoCCpICCtoKUpoKUgoKClJSClLiChIKSgpQABxCClIKUyqaigoKCgoKClAAIEqaigoKClIKUgoKClIKCgoKCgoKCgoKCgoKUgqamgoKClKaCgoKUgsaClKaigpSCgpSUgoKU1oKClIKUpoKClKaigoKUgoKUpoKUgpSCpqKUlLS0tIKCgpSCgoKUpoKCgoKUgoKUlAAHEKKmgpSCgoCAgIKCgpSmkJSCgoKUgqaAgICCgoKUppCC3KKCyoKUAAIQgoKCgoKUpoKClIKClKiCrIKCpqKCgpSogoKCgoKCgoKCgoaUgoKCAAYSgoKClKYAET6CgpSmsoKCgoKCpoLMggAHEoIACxSCgoKmAAgUgpSmgoKCgoKUAAkUioKUgoKCgpSSgoIADxaCgoKUggALEoKClJKSAAwSgoKUgoKAgICAgoKmgoKCgoKClIKCgpS4goKClJC4lILGgoCAgICCgpCUxramgoKmgoKCuA==", "498-503:1;510-510:1;713-717:1;763-765:1;835-857:2;1013-1020:1;1097-1119:1;1256-1258:1;1344-1346:1;1636-1659:1;2000-2008:1;2019-2027:2;2252-2337:1;2308-2335:1.1;2346-2348:2", "", "100=GetCompilerOptionsWithRedirect/1/1/3;166=GetCurrentDirectory/1/1/2,FS/1/1/2,UseCaseSensitiveFileNames/1/1/2,newCaches/1/1/2;223=getRedirectConfigName/1/1/4;264=getRedirectConfigName/1/1/4;344=IsExternalModuleNameRelative/1/1/1,ExtensionIsOneOf/1/1/2;385=String/1/1/4;531=IsExternalModuleNameRelative/1/1/4,IsResolved/1/1/5,extensionIsOk/1/1/7,Contains/1/1/8;590=Contains/1/1/2;927=Contains/1/1/2,GetDirectoryPath/1/1/4,FS/1/1/7,UseCaseSensitiveFileNames/1/1/7,GetCurrentDirectory/1/1/8,ContainsPath/1/1/3;940=IfElse/1/2/3,IfElse/2/2/8;955=FS/1/1/1,UseCaseSensitiveFileNames/1/1/1,GetCurrentDirectory/1/1/2;1138=Exists/1/1/1,IsFalsy/1/1/2;1164=IsExternalModuleNameRelative/1/1/3;1220=FS/1/1/1,UseCaseSensitiveFileNames/1/1/1,GetCurrentDirectory/1/1/2;1842=readPackageJsonPeerDependencies/1/1/4;2226=FS/1/1/1,GetCurrentDirectory/1/1/2,Array/1/1/4;2244=GetRelativePathFromDirectory/1/1/2,ResolvePath/1/1/2;2290=FS/1/1/1,GetCurrentDirectory/1/1/2,Array/1/1/4,AsString/1/1/7,Replace/1/1/7,ChangeFullExtension/1/1/7;2312=AsString/1/1/5,HasSuffix/1/1/5,IfElse/1/1/5;2332=ResolvePath/1/1/2,AsString/1/1/5,HasSuffix/1/1/5,IfElse/1/1/5", "", "784:101,785:21")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/module/types.go", "types.cs", "ADFsgqaCgpQADh6iAAsYggAKHIKCgpSClIKUgpSmgoKClIKUgpSClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/module/util.go", "util.cs", "AAwayIKClIKClKaCgoKCpoKCgpSmgoKCgoKCpoKUpoKCgoKUlKaCgoKUpoKmgoKClKaCgoKCgpSCgqaClIKUgpSClIKUgpSsooKClKaCgpSmgoKUpoKClKaCpqqkpIKUpKSkzKKClKSClKSkpKQ=", "126-131:1;133-138:2;140-145:3;147-152:4")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.module_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using packagejson = go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using ꓸꓸꓸany = variadic<any>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("module", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/module")]
public static partial class module_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct caches {}
    internal partial struct extensions {}
    [GoBoxViews] internal partial struct moduleResolutionCache {}
    internal partial struct moduleResolutionCacheKey {}
    [GoBoxViews] internal partial struct parsedPatternsCache {}
    internal partial struct resolutionState {}
    internal partial struct resolved {}
    internal partial struct tracer {}
    [GoBoxViews] internal partial struct typeRefDirectiveResolutionCache {}
    internal partial struct typeRefDirectiveResolutionCacheKey {}
    public partial interface ResolutionHost {}
    public partial interface ResolvedProjectReference {}
    public partial struct DiagAndArgs {}
    public partial struct Ending {}
    public partial struct ModeAwareCache<T> {}
    public partial struct ModeAwareCacheKey {}
    public partial struct NodeResolutionFeatures {}
    public partial struct PackageId {}
    [GoBoxViews] public partial struct ParsedPatterns {}
    public partial struct ResolvedEntrypoint {}
    [GoBoxViews] public partial struct ResolvedModule {}
    public partial struct ResolvedTypeReferenceDirective {}
    [GoBoxViews] public partial struct Resolver {}
    public partial struct ResolverOptions {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸpackagejson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸsemver() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.semver_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfs() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfsꓸvfsmatch() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs.vfsmatch_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(module_package.PackageId)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛPackageId;
[GoMethodHost(typeof(module_package.ResolvedEntrypoint)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛResolvedEntrypoint;
[GoMethodHost(typeof(module_package.ResolvedModule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛResolvedModule;
[GoMethodHost(typeof(module_package.ResolvedTypeReferenceDirective)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛResolvedTypeReferenceDirective;
[GoMethodHost(typeof(module_package.Resolver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛResolver;
[GoMethodHost(typeof(module_package.extensions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛextensions;
[GoMethodHost(typeof(module_package.moduleResolutionCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛmoduleResolutionCache;
[GoMethodHost(typeof(module_package.parsedPatternsCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛparsedPatternsCache;
[GoMethodHost(typeof(module_package.resolutionState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛresolutionState;
[GoMethodHost(typeof(module_package.resolved)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛresolved;
[GoMethodHost(typeof(module_package.tracer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛtracer;
[GoMethodHost(typeof(module_package.typeRefDirectiveResolutionCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduleᴛtypeRefDirectiveResolutionCache;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class moduleᴛPackageId {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref PackageId p) => module_package.String⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string PackageName(this ref PackageId p) => module_package.PackageName⁔(ref p);
}
partial class moduleᴛResolvedEntrypoint {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string SymlinkOrRealpath(this ref ResolvedEntrypoint e) => module_package.SymlinkOrRealpath⁔(ref e);
}
partial class moduleᴛResolvedModule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsResolved(this ж<ResolvedModule> Ꮡr) => module_package.IsResolved⁔(Ꮡr);
}
partial class moduleᴛResolvedTypeReferenceDirective {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsResolved(this ref ResolvedTypeReferenceDirective r) => module_package.IsResolved⁔(ref r);
}
partial class moduleᴛResolver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tracer> newTraceBuilder(this ref Resolver r) => module_package.newTraceBuilder⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<packagejson.InfoCacheEntry> GetPackageScopeForPath(this ж<Resolver> Ꮡr, @string directory) => module_package.GetPackageScopeForPath⁔(Ꮡr, directory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PackageJsonCacheEntries(this ref Resolver r, Func<tspath.Path, ж<packagejson.InfoCacheEntry>, bool> f) => module_package.PackageJsonCacheEntries⁔(ref r, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<ResolvedTypeReferenceDirective>, slice<DiagAndArgs>) ResolveTypeReferenceDirective(this ж<Resolver> Ꮡr, @string typeReferenceDirectiveName, @string containingFile, coreꓸResolutionMode resolutionMode, ResolvedProjectReference redirectedReference) => module_package.ResolveTypeReferenceDirective⁔(Ꮡr, typeReferenceDirectiveName, containingFile, resolutionMode, redirectedReference);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<ResolvedModule>, slice<DiagAndArgs>) ResolveModuleName(this ж<Resolver> Ꮡr, @string moduleName, @string containingFile, coreꓸResolutionMode resolutionMode, ResolvedProjectReference redirectedReference) => module_package.ResolveModuleName⁔(Ꮡr, moduleName, containingFile, resolutionMode, redirectedReference);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResolvedModule> ResolvePackageDirectory(this ж<Resolver> Ꮡr, @string moduleName, @string containingFile, coreꓸResolutionMode resolutionMode, ResolvedProjectReference redirectedReference) => module_package.ResolvePackageDirectory⁔(Ꮡr, moduleName, containingFile, resolutionMode, redirectedReference);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedModule> tryResolveFromTypingsLocation(this ж<Resolver> Ꮡr, @string moduleName, @string containingDirectory, ж<ResolvedModule> ᏑoriginalResult, ж<tracer> ᏑtraceBuilder) => module_package.tryResolveFromTypingsLocation⁔(Ꮡr, moduleName, containingDirectory, ᏑoriginalResult, ᏑtraceBuilder);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedModule> resolveConfig(this ж<Resolver> Ꮡr, @string moduleName, @string containingFile) => module_package.resolveConfig⁔(Ꮡr, moduleName, containingFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ParsedPatterns> getParsedPatternsForPaths(this ж<Resolver> Ꮡr, ж<core.CompilerOptions> ᏑcompilerOptions) => module_package.getParsedPatternsForPaths⁔(Ꮡr, ᏑcompilerOptions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ResolvedEntrypoint>> GetEntrypointsFromPackageJsonInfo(this ж<Resolver> Ꮡr, ж<packagejson.InfoCacheEntry> ᏑpackageJson, @string packageName, bool enableDirectorySearch) => module_package.GetEntrypointsFromPackageJsonInfo⁔(Ꮡr, ᏑpackageJson, packageName, enableDirectorySearch);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ResolvedEntrypoint> createResolvedEntrypointHandlingSymlink(this ref Resolver r, @string fileName, @string moduleSpecifier, ж<collections.Set<@string>> ᏑincludeConditions, ж<collections.Set<@string>> ᏑexcludeConditions, Ending ending) => module_package.createResolvedEntrypointHandlingSymlink⁔(ref r, fileName, moduleSpecifier, ᏑincludeConditions, ᏑexcludeConditions, ending);
}
partial class moduleᴛextensions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this extensions e) => module_package.String⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> Array(this extensions e) => module_package.Array⁔(e);
}
partial class moduleᴛmoduleResolutionCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ResolvedModule>, bool) Get(this ж<moduleResolutionCache> Ꮡc, moduleResolutionCacheKey key) => module_package.Get⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this ж<moduleResolutionCache> Ꮡc, moduleResolutionCacheKey key, ж<ResolvedModule> Ꮡvalue) => module_package.Set⁔(Ꮡc, key, Ꮡvalue);
}
partial class moduleᴛparsedPatternsCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ParsedPatterns> Get(this ж<parsedPatternsCache> Ꮡc, ж<collections.OrderedMap<@string, slice<@string>>> ᏑpathMappings) => module_package.Get⁔(Ꮡc, ᏑpathMappings);
}
partial class moduleᴛresolutionState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedTypeReferenceDirective> resolveTypeReferenceDirective(this ж<resolutionState> Ꮡr, slice<@string> typeRoots, bool fromConfig, bool fromInferredTypesContainingFile) => module_package.resolveTypeReferenceDirective⁔(Ꮡr, typeRoots, fromConfig, fromInferredTypesContainingFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getCandidateFromTypeRoot(this ref resolutionState r, @string typeRoot) => module_package.getCandidateFromTypeRoot⁔(ref r, typeRoot);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string mangleScopedPackageName(this ref resolutionState r, @string name) => module_package.mangleScopedPackageName⁔(ref r, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> resolveFromTypeRoot(this ж<resolutionState> Ꮡr) => module_package.resolveFromTypeRoot⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<packagejson.InfoCacheEntry> getPackageScopeForPath(this ж<resolutionState> Ꮡr, @string directory) => module_package.getPackageScopeForPath⁔(Ꮡr, directory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedModule> resolveNodeLike(this ж<resolutionState> Ꮡr) => module_package.resolveNodeLike⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedModule> resolveNodeLikeWorker(this ж<resolutionState> Ꮡr) => module_package.resolveNodeLikeWorker⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<resolved> loadModuleFromSelfNameReference(this ж<resolutionState> Ꮡr) => module_package.loadModuleFromSelfNameReference⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<resolved> loadModuleFromImports(this ж<resolutionState> Ꮡr) => module_package.loadModuleFromImports⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromExports(this ж<resolutionState> Ꮡr, ж<packagejson.InfoCacheEntry> ᏑpackageInfo, extensions ext, @string subpath) => module_package.loadModuleFromExports⁔(Ꮡr, ᏑpackageInfo, ext, subpath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromExportsOrImports(this ж<resolutionState> Ꮡr, extensions extensions, @string moduleName, ж<collections.OrderedMap<@string, packagejson.ExportsOrImports>> ᏑlookupTable, ж<packagejson.InfoCacheEntry> Ꮡscope, bool isImports) => module_package.loadModuleFromExportsOrImports⁔(Ꮡr, extensions, moduleName, ᏑlookupTable, Ꮡscope, isImports);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromTargetExportOrImport(this ж<resolutionState> Ꮡr, extensions extensions, @string moduleName, ж<packagejson.InfoCacheEntry> Ꮡscope, bool isImports, packagejson.ExportsOrImports target, @string subpath, bool isPattern, @string key) => module_package.loadModuleFromTargetExportOrImport⁔(Ꮡr, extensions, moduleName, Ꮡscope, isImports, target, subpath, isPattern, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> tryLoadInputFileForPath(this ref resolutionState r, @string finalPath, @string entry, @string packagePath, bool isImports) => module_package.tryLoadInputFileForPath⁔(ref r, finalPath, entry, packagePath, isImports);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<@string> getOutputDirectoriesForBaseDirectory(this ref resolutionState r, @string commonSourceDirGuess) => module_package.getOutputDirectoriesForBaseDirectory⁔(ref r, commonSourceDirGuess);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromNearestNodeModulesDirectory(this ж<resolutionState> Ꮡr, bool typesScopeOnly) => module_package.loadModuleFromNearestNodeModulesDirectory⁔(Ꮡr, typesScopeOnly);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromNearestNodeModulesDirectoryWorker(this ж<resolutionState> Ꮡr, extensions ext, coreꓸResolutionMode mode, bool typesScopeOnly) => module_package.loadModuleFromNearestNodeModulesDirectoryWorker⁔(Ꮡr, ext, mode, typesScopeOnly);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<resolved> loadModuleFromImmediateNodeModulesDirectory(this ж<resolutionState> Ꮡr, extensions extensions, @string directory, bool typesScopeOnly) => module_package.loadModuleFromImmediateNodeModulesDirectory⁔(Ꮡr, extensions, directory, typesScopeOnly);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromSpecificNodeModulesDirectory(this ж<resolutionState> Ꮡr, extensions ext, @string moduleName, @string nodeModulesDirectory) => module_package.loadModuleFromSpecificNodeModulesDirectory⁔(Ꮡr, ext, moduleName, nodeModulesDirectory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedModule> createResolvedModuleHandlingSymlink(this ref resolutionState r, ж<resolved> Ꮡresolved) => module_package.createResolvedModuleHandlingSymlink⁔(ref r, Ꮡresolved);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedModule> createResolvedModule(this ref resolutionState r, ж<resolved> Ꮡresolved, bool isExternalLibraryImport) => module_package.createResolvedModule⁔(ref r, Ꮡresolved, isExternalLibraryImport);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ResolvedTypeReferenceDirective> createResolvedTypeReferenceDirective(this ref resolutionState r, ж<resolved> Ꮡresolved, bool primary) => module_package.createResolvedTypeReferenceDirective⁔(ref r, Ꮡresolved, primary);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, @string) getOriginalAndResolvedFileName(this ref resolutionState r, @string fileName) => module_package.getOriginalAndResolvedFileName⁔(ref r, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> tryLoadModuleUsingOptionalResolutionSettings(this ж<resolutionState> Ꮡr) => module_package.tryLoadModuleUsingOptionalResolutionSettings⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ParsedPatterns> getParsedPatternsForPaths(this ref resolutionState r) => module_package.getParsedPatternsForPaths⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> tryLoadModuleUsingPathsIfEligible(this ж<resolutionState> Ꮡr) => module_package.tryLoadModuleUsingPathsIfEligible⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> tryLoadModuleUsingPaths(this ref resolutionState r, extensions extensions, @string moduleName, @string containingDirectory, ж<collections.OrderedMap<@string, slice<@string>>> Ꮡpaths, ж<ParsedPatterns> ᏑpathPatterns, resolutionKindSpecificLoader loader) => module_package.tryLoadModuleUsingPaths⁔(ref r, extensions, moduleName, containingDirectory, Ꮡpaths, ᏑpathPatterns, loader);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> tryLoadModuleUsingRootDirs(this ж<resolutionState> Ꮡr) => module_package.tryLoadModuleUsingRootDirs⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<resolved> nodeLoadModuleByRelativeName(this ж<resolutionState> Ꮡr, extensions extensions, @string candidate, bool considerPackageJson) => module_package.nodeLoadModuleByRelativeName⁔(Ꮡr, extensions, candidate, considerPackageJson);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromFile(this ref resolutionState r, extensions extensions, @string candidate) => module_package.loadModuleFromFile⁔(ref r, extensions, candidate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadModuleFromFileNoImplicitExtensions(this ref resolutionState r, extensions extensions, @string candidate) => module_package.loadModuleFromFileNoImplicitExtensions⁔(ref r, extensions, candidate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> tryAddingExtensions(this ref resolutionState r, @string extensionless, extensions extensions, @string originalExtension) => module_package.tryAddingExtensions⁔(ref r, extensionless, extensions, originalExtension);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> tryExtension(this ref resolutionState r, @string extension, @string extensionless, bool resolvedUsingTsExtension) => module_package.tryExtension⁔(ref r, extension, extensionless, resolvedUsingTsExtension);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) tryFile(this ref resolutionState r, @string fileName) => module_package.tryFile⁔(ref r, fileName);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool tryFileLookup(this ref resolutionState r, @string fileName) => module_package.tryFileLookup⁔(ref r, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadNodeModuleFromDirectory(this ж<resolutionState> Ꮡr, extensions extensions, @string candidate, bool considerPackageJson) => module_package.loadNodeModuleFromDirectory⁔(Ꮡr, extensions, candidate, considerPackageJson);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadNodeModuleFromDirectoryWorker(this ж<resolutionState> Ꮡr, extensions ext, @string candidate, ж<packagejson.InfoCacheEntry> ᏑpackageInfo) => module_package.loadNodeModuleFromDirectoryWorker⁔(Ꮡr, ext, candidate, ᏑpackageInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<resolved> loadFileNameFromPackageJSONField(this ref resolutionState r, extensions extensions, @string candidate, @string packageJSONValue) => module_package.loadFileNameFromPackageJSONField⁔(ref r, extensions, candidate, packageJSONValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) getPackageFile(this ref resolutionState r, extensions extensions, ж<packagejson.InfoCacheEntry> ᏑpackageInfo) => module_package.getPackageFile⁔(ref r, extensions, ᏑpackageInfo);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<packagejson.InfoCacheEntry> getPackageJsonInfo(this ref resolutionState r, @string packageDirectory) => module_package.getPackageJsonInfo⁔(ref r, packageDirectory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PackageId getPackageId(this ref resolutionState r, @string resolvedFileName, ж<packagejson.InfoCacheEntry> ᏑpackageInfo) => module_package.getPackageId⁔(ref r, resolvedFileName, ᏑpackageInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string readPackageJsonPeerDependencies(this ref resolutionState r, ж<packagejson.InfoCacheEntry> ᏑpackageJsonInfo) => module_package.readPackageJsonPeerDependencies⁔(ref r, ᏑpackageJsonInfo);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string realPath(this ref resolutionState r, @string path) => module_package.realPath⁔(ref r, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool validatePackageJSONField(this ref resolutionState r, @string fieldName, packagejson.TypeValidatedField field) => module_package.validatePackageJSONField⁔(ref r, fieldName, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) getPackageJSONPathField(this ref resolutionState r, @string fieldName, ж<packagejson.Expected<@string>> Ꮡfield, @string directory) => module_package.getPackageJSONPathField⁔(ref r, fieldName, Ꮡfield, directory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool conditionMatches(this ref resolutionState r, @string condition) => module_package.conditionMatches⁔(ref r, condition);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Actionꓸꓸꓸ<ж<diagnostics.Message>, any> getTraceFunc(this ref resolutionState r) => module_package.getTraceFunc⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ResolvedEntrypoint>> loadEntrypointsFromExportMap(this ж<resolutionState> Ꮡr, ж<packagejson.InfoCacheEntry> ᏑpackageJson, @string packageName, packagejson.ExportsOrImports exports) => module_package.loadEntrypointsFromExportMap⁔(Ꮡr, ᏑpackageJson, packageName, exports);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) getMatchedStarForPatternEntrypoint(this ref resolutionState r, @string @file, @string leadingSlice, @string trailingSlice, bool caseSensitive) => module_package.getMatchedStarForPatternEntrypoint⁔(ref r, @file, leadingSlice, trailingSlice, caseSensitive);
}
partial class moduleᴛresolved {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldContinueSearching(this ж<resolved> Ꮡr) => module_package.shouldContinueSearching⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isResolved(this ж<resolved> Ꮡr) => module_package.isResolved⁔(Ꮡr);
}
partial class moduleᴛtracer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void write(this ж<tracer> Ꮡt, ж<diagnostics.Message> Ꮡdiag, params ꓸꓸꓸany argsʗp) => module_package.write⁔(Ꮡt, Ꮡdiag, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<DiagAndArgs> getTraces(this ж<tracer> Ꮡt) => module_package.getTraces⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void traceResolutionUsingProjectReference(this ж<tracer> Ꮡr, ResolvedProjectReference redirectedReference) => module_package.traceResolutionUsingProjectReference⁔(Ꮡr, redirectedReference);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void traceTypeReferenceDirectiveResult(this ж<tracer> Ꮡr, @string typeReferenceDirectiveName, ж<ResolvedTypeReferenceDirective> Ꮡresult) => module_package.traceTypeReferenceDirectiveResult⁔(Ꮡr, typeReferenceDirectiveName, Ꮡresult);
}
partial class moduleᴛtypeRefDirectiveResolutionCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ResolvedTypeReferenceDirective>, bool) Get(this ж<typeRefDirectiveResolutionCache> Ꮡc, typeRefDirectiveResolutionCacheKey key) => module_package.Get⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this ж<typeRefDirectiveResolutionCache> Ꮡc, typeRefDirectiveResolutionCacheKey key, ж<ResolvedTypeReferenceDirective> Ꮡvalue) => module_package.Set⁔(Ꮡc, key, Ꮡvalue);
}
// </MethodForwarders>

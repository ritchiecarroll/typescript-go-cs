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
using context = go.context_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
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
[assembly: GoTypeAlias("ResolutionMode", "go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ModuleKind")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<LimitedSemaphore, Semaphore>(Pointer = true)]
[assembly: GoImplement<UnlimitedSemaphore, Semaphore>(Pointer = true)]
[assembly: GoImplement<UnlimitedSemaphore, Semaphore>]
[assembly: GoImplement<parallelWorkGroup, WorkGroup>(Pointer = true)]
[assembly: GoImplement<singleThreadedWorkGroup, WorkGroup>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(LimitedSemaphore))]
[assembly: GoFieldAccess(typeof(breadthFirstSearchJob<>))]
[assembly: GoFieldAccess(typeof(parallelWorkGroup))]
[assembly: GoFieldAccess(typeof(singleThreadedWorkGroup))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/arena.go", "arena.cs", "AAoagoKElIKCroKClIKCgpaUgoKCpqKCgqaCgpSCgqaEgoI=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/bfs.go", "bfs.cs", "ABsygqaCpoKAgICAgIKCgJSQgIAACB6KAAgMroKCloyIooKCgoKCgpSCgoKAgICggoKigoKomqaChoKClIK4iJaCgoKYgoKQgoKEgpSCgqaCgoKGuKaCgoKClKaCpoKCgoKClIKUqIKCgoKUgg==", "34-38:1;86-167:1;98-144:1.1;100-142:1.1.1;138-140:1.1.1.1;169-176:2", "", "169=Invoke/1/1/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/binarysearch.go", "binarysearch.cs", "AAQQooKClJKCgoKCgoKUpg==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/compileroptions.go", "compileroptions.cs", "AJcB1gKClJSWhJSClIKCuKaCgpSmgoKmgoKUgpSClIKUpoKUlKSk1siCgpSCgpSmgqaCpoKmgqaCgpSWpKaCpoKClKaCgqaCgpSmgoKUgoKUgoa4goKSlKiCpoKmgqaCpoKClKaCpoKmgpSkpoKClIKUABpOgqaCAA8+AAUYgpS0pKSkpKQACxiClKSkyIKUpAAhTIKUtKSkpKSk", "318-321:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/context.go", "context.cs", "AAscgqaCgpQACBaCpoKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/core.go", "core.cs", "ABkwgoKClIKClKaCsoKCgoKCpqamgpKigoLugrKCgoKCgqampoKClIKClKaCgpSCgoKClJSmgoKUgoKUpoKCgoKCpqaCgoKCgpSUpoKCgoKCpqaCooKCgoKCgpSmpoKigoKCgoKClKamgoKUpoKCgqamgoKCpqaiooKCpriCooKmpoKCgoKmpoKCgqamgoKCgqamgoKUpoKClKaCgpSmgIKCgICAgIKAgJKAgKSmgoKCgqamooKigqamgoKUgpSmooKUgpSClIKUgoKUpoKCgoKmpqKCgqaigqiCgqaClKKClIKCtNimooKUpoKCgoKClLyygpSqsoKUqqKClNyCgqaCgoKCgoKCgoKUgpSkgpS2goKCgpS4vqKWAAQQhoKEgoKUpqaCgoKUpqKClKiipoKCpoKCgqSkpKSktqaClKSkpKTOgoKUAAIggqaCpoCEgoKCgoKCgoCAgLCCgoKCgICUgoKCgoKYgpSCgpSCgoKCgoKCppCAgJKmggAHEMyCgoKUgpSCgpSCgoKCgoKClIKCgpSUgpSkgpSClISUlIKClKaipoKCgqamgoKClLiipoKClKaikoKClICAgICCgoCUkICA3IKCgoCAgICCgoCUgpCAgMiCroKugoKCgriClLKCgqbOsoKUgqiCgpSCopSigoKmpoKCsoKCgoKCprimgoKUgoKCgoKmgqaogoKCgpQ=", "53-61:1;209-216:1;280-282:1;391-397:1;436-468:1;475-477:1;601-633:1;738-749:1;743-747:1.1;754-762:1;756-761:1.1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/languagevariant_stringer_generated.go", "languagevariant_stringer_generated.cs", "7oaCgsqUgoKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/linkstore.go", "linkstore.cs", "AAsYooKClIKUgoKmgoKmggAMJIKCgoKElIKCgqaCgoKClKamgqaCgoKCgqaUgpQ=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/modulekind_stringer_generated.go", "modulekind_stringer_generated.cs", "7oaCgoKCgoKCgoKCgoKCggAGFIKCloKUpIKkgqQ=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/nodemodules.go", "nodemodules.cs", "AAcSADl0AAoQgoKCgpSCpoKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/pattern.go", "pattern.cs", "AAsUgoKClKaCpoKClKqCgpSClKaCgoKigoKCpg==", "", "", "28=HasPrefix/1/1/1,HasSuffix/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/projectreference.go", "projectreference.cs", "AA0coqaCgpQ=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/scriptkind_stringer_generated.go", "scriptkind_stringer_generated.cs", "7oaCgoKCgoIABRCUgpSkpA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/scripttarget_stringer_generated.go", "scripttarget_stringer_generated.cs", "7oaCgoKCgoKCgoKCgoKCgoKCggAFEoKWgpSkgqQ=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/semaphore.go", "semaphore.cs", "AAsUyIK2grbugoKUppCSpoKCpoK0pA==", "15-15:1;19-19:1;36-36:1;50-50:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/stack.go", "stack.cs", "AAgOgqaCgoKUgoKCgqaCgoKUpoI=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/text.go", "text.cs", "AAscgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgoKCqoKCgqaCgoKU")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/textchange.go", "textchange.cs", "AAsUgqaCgoKCgoKClJSUlA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/tristate.go", "tristate.cs", "AAoggqaCpoKmgqaCpoKClKaCpLS0tKaClKSkyIKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/tristate_stringer_generated.go", "tristate_stringer_generated.cs", "7oaCgoLKlIKCgpQ=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/typeacquisition.go", "typeacquisition.cs", "AA0YsoKUgqY=", "", "", "25=Equal/1/2/1,Equal/2/2/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/version.go", "version.cs", "AAgUgraCgoKCgpSUlIKUpoI=", "", "", "14=Invoke/1/1/15")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/watchoptions.go", "watchoptions.cs", "ACpeooKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/core/workgroup.go", "workgroup.cs", "ABAogoKUAAcQlKKCpoK4goKCAAcQlKKCpoKCgpSCgoKCgpS4ooKCgpSCgoKCAAcUgoIABRCihIKElLqC", "39-41:1;109-117:1;112-115:1.1", "", "", "", "112:61,113:13")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using context = go.context_package;
using time = go.time_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("core", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/core")]
public static partial class core_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("result")] internal partial struct BreadthFirstSearchParallelEx_result<K, N> {}
    [GoValueClone("node")] internal partial struct breadthFirstSearchJob<N> {}
    internal partial struct key {}
    internal partial struct levenshteinBuffers {}
    internal partial struct noCopy {}
    [GoBoxViews] internal partial struct parallelWorkGroup {}
    [GoBoxViews] internal partial struct singleThreadedWorkGroup {}
    public partial interface Semaphore {}
    public partial interface WorkGroup {}
    public partial struct Arena<T> {}
    public partial struct BreadthFirstSearchLevel<K, N> {}
    public partial struct BreadthFirstSearchOptions<K, N> {}
    public partial struct BreadthFirstSearchResult<N> {}
    public partial struct BuildOptions {}
    public partial struct CheckerLifetime {}
    public partial struct CompilerOptions {}
    public partial struct ECMALineStarts {}
    public partial struct JsxEmit {}
    public partial struct LanguageVariant {}
    public partial struct LimitedSemaphore {}
    public partial struct LinkStore<K, V> {}
    public partial struct ModuleDetectionKind {}
    public partial struct ModuleKind {}
    public partial struct ModuleResolutionKind {}
    public partial struct NewLineKind {}
    public partial struct PagedLinkStore<V> {}
    public partial struct Pattern {}
    public partial struct PollingKind {}
    public partial struct ProjectReference {}
    public partial struct ScriptKind {}
    public partial struct ScriptTarget {}
    public partial struct Stack<T> {}
    public partial struct TextChange {}
    public partial struct TextPos {}
    public partial struct TextRange {}
    public partial struct ThrottleGroup {}
    public partial struct Tristate {}
    public partial struct TypeAcquisition {}
    public partial struct UTF16Offset {}
    public partial struct UnlimitedSemaphore {}
    public partial struct WatchDirectoryKind {}
    public partial struct WatchFileKind {}
    public partial struct WatchOptions {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸsyncꓸerrgroup() => builtin.initPackage(typeof(golang.org.x.sync.errgroup_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntimeꓸdebug() => builtin.initPackage(typeof(runtime.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(core_package.Arena<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛArena;
[GoMethodHost(typeof(core_package.BreadthFirstSearchLevel<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛBreadthFirstSearchLevel;
[GoMethodHost(typeof(core_package.CompilerOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛCompilerOptions;
[GoMethodHost(typeof(core_package.JsxEmit)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛJsxEmit;
[GoMethodHost(typeof(core_package.LanguageVariant)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛLanguageVariant;
[GoMethodHost(typeof(core_package.LimitedSemaphore)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛLimitedSemaphore;
[GoMethodHost(typeof(core_package.LinkStore<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛLinkStore;
[GoMethodHost(typeof(core_package.ModuleKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛModuleKind;
[GoMethodHost(typeof(core_package.ModuleResolutionKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛModuleResolutionKind;
[GoMethodHost(typeof(core_package.NewLineKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛNewLineKind;
[GoMethodHost(typeof(core_package.PagedLinkStore<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛPagedLinkStore;
[GoMethodHost(typeof(core_package.Pattern)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛPattern;
[GoMethodHost(typeof(core_package.ScriptKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛScriptKind;
[GoMethodHost(typeof(core_package.ScriptTarget)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛScriptTarget;
[GoMethodHost(typeof(core_package.Stack<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛStack;
[GoMethodHost(typeof(core_package.TextChange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛTextChange;
[GoMethodHost(typeof(core_package.TextRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛTextRange;
[GoMethodHost(typeof(core_package.ThrottleGroup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛThrottleGroup;
[GoMethodHost(typeof(core_package.Tristate)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛTristate;
[GoMethodHost(typeof(core_package.TypeAcquisition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛTypeAcquisition;
[GoMethodHost(typeof(core_package.UnlimitedSemaphore)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛUnlimitedSemaphore;
[GoMethodHost(typeof(core_package.WatchOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛWatchOptions;
[GoMethodHost(typeof(core_package.noCopy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛnoCopy;
[GoMethodHost(typeof(core_package.parallelWorkGroup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛparallelWorkGroup;
[GoMethodHost(typeof(core_package.singleThreadedWorkGroup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class coreᴛsingleThreadedWorkGroup;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class coreᴛArena {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<T> New<T>(this ref Arena<T> a) => core_package.New⁔<T>(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> NewSlice<T>(this ref Arena<T> a, nint size) => core_package.NewSlice⁔<T>(ref a, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> NewSlice1<T>(this ref Arena<T> a, T t) => core_package.NewSlice1⁔<T>(ref a, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> Clone<T>(this ref Arena<T> a, slice<T> t) => core_package.Clone⁔<T>(ref a, t);
}
partial class coreᴛBreadthFirstSearchLevel {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<K, N>(this ref BreadthFirstSearchLevel<K, N> l, K key) => core_package.Has⁔<K, N>(ref l, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete<K, N>(this ref BreadthFirstSearchLevel<K, N> l, K key) => core_package.Delete⁔<K, N>(ref l, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Range<K, N>(this ref BreadthFirstSearchLevel<K, N> l, Func<N, bool> f) => core_package.Range⁔<K, N>(ref l, f);
}
partial class coreᴛCompilerOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompilerOptions> Clone(this ж<CompilerOptions> Ꮡoptions) => core_package.Clone⁔(Ꮡoptions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ScriptTarget GetEmitScriptTarget(this ref CompilerOptions options) => core_package.GetEmitScriptTarget⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ModuleKind GetEmitModuleKind(this ref CompilerOptions options) => core_package.GetEmitModuleKind⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ModuleResolutionKind GetModuleResolutionKind(this ref CompilerOptions options) => core_package.GetModuleResolutionKind⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ModuleDetectionKind GetEmitModuleDetectionKind(this ref CompilerOptions options) => core_package.GetEmitModuleDetectionKind⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetResolvePackageJsonExports(this ref CompilerOptions options) => core_package.GetResolvePackageJsonExports⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetResolvePackageJsonImports(this ref CompilerOptions options) => core_package.GetResolvePackageJsonImports⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetAllowImportingTsExtensions(this ref CompilerOptions options) => core_package.GetAllowImportingTsExtensions⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AllowImportingTsExtensionsFrom(this ref CompilerOptions options, @string fileName) => core_package.AllowImportingTsExtensionsFrom⁔(ref options, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetResolveJsonModule(this ref CompilerOptions options) => core_package.GetResolveJsonModule⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ShouldPreserveConstEnums(this ref CompilerOptions options) => core_package.ShouldPreserveConstEnums⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetAllowJS(this ref CompilerOptions options) => core_package.GetAllowJS⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetJSXTransformEnabled(this ref CompilerOptions options) => core_package.GetJSXTransformEnabled⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetStrictOptionValue(this ref CompilerOptions options, Tristate value) => core_package.GetStrictOptionValue⁔(ref options, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<@string> result, bool fromConfig) GetEffectiveTypeRoots(this ref CompilerOptions options, @string currentDirectory) => core_package.GetEffectiveTypeRoots⁔(ref options, currentDirectory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UsesWildcardTypes(this ref CompilerOptions options) => core_package.UsesWildcardTypes⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetIsolatedModules(this ref CompilerOptions options) => core_package.GetIsolatedModules⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsIncremental(this ref CompilerOptions options) => core_package.IsIncremental⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetEmitStandardClassFields(this ref CompilerOptions options) => core_package.GetEmitStandardClassFields⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetUseDefineForClassFields(this ref CompilerOptions options) => core_package.GetUseDefineForClassFields⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetEmitDeclarations(this ref CompilerOptions options) => core_package.GetEmitDeclarations⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool GetAreDeclarationMapsEnabled(this ref CompilerOptions options) => core_package.GetAreDeclarationMapsEnabled⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasJsonModuleEmitEnabled(this ref CompilerOptions options) => core_package.HasJsonModuleEmitEnabled⁔(ref options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPathsBasePath(this ref CompilerOptions options, @string currentDirectory) => core_package.GetPathsBasePath⁔(ref options, currentDirectory);
}
partial class coreᴛJsxEmit {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this JsxEmit j) => core_package.String⁔(j);
}
partial class coreᴛLanguageVariant {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this LanguageVariant i) => core_package.String⁔(i);
}
partial class coreᴛLimitedSemaphore {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action /*release*/ Acquire(this ref LimitedSemaphore s) => core_package.Acquire⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Action release, bool acquired) TryAcquire(this ref LimitedSemaphore s, context.Context ctx) => core_package.TryAcquire⁔(ref s, ctx);
}
partial class coreᴛLinkStore {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<V> Get<K, V>(this ref LinkStore<K, V> s, K key) => core_package.Get⁔<K, V>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<K, V>(this ref LinkStore<K, V> s, K key) => core_package.Has⁔<K, V>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<V> TryGet<K, V>(this ref LinkStore<K, V> s, K key) => core_package.TryGet⁔<K, V>(ref s, key);
}
partial class coreᴛModuleKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNonNodeESM(this ModuleKind moduleKind) => core_package.IsNonNodeESM⁔(moduleKind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool SupportsImportAttributes(this ModuleKind moduleKind) => core_package.SupportsImportAttributes⁔(moduleKind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ModuleKind i) => core_package.String⁔(i);
}
partial class coreᴛModuleResolutionKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ModuleResolutionKind m) => core_package.String⁔(m);
}
partial class coreᴛNewLineKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNewLineCharacter(this NewLineKind newLine) => core_package.GetNewLineCharacter⁔(newLine);
}
partial class coreᴛPagedLinkStore {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<V> Get<V>(this ref PagedLinkStore<V> s, uint64 key) => core_package.Get⁔<V>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<V>(this ref PagedLinkStore<V> s, uint64 key) => core_package.Has⁔<V>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<V> TryGet<V>(this ref PagedLinkStore<V> s, uint64 key) => core_package.TryGet⁔<V>(ref s, key);
}
partial class coreᴛPattern {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this ref Pattern p) => core_package.IsValid⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Matches(this ref Pattern p, @string candidate) => core_package.Matches⁔(ref p, candidate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string MatchedText(this ref Pattern p, @string candidate) => core_package.MatchedText⁔(ref p, candidate);
}
partial class coreᴛScriptKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ScriptKind i) => core_package.String⁔(i);
}
partial class coreᴛScriptTarget {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ScriptTarget i) => core_package.String⁔(i);
}
partial class coreᴛStack {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Push<T>(this ref Stack<T> s, T item) => core_package.Push⁔<T>(ref s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static T Pop<T>(this ref Stack<T> s) => core_package.Pop⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static T Peek<T>(this ref Stack<T> s) => core_package.Peek⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ref Stack<T> s) => core_package.Len⁔<T>(ref s);
}
partial class coreᴛTextChange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ApplyTo(this TextChange t, @string text) => core_package.ApplyTo⁔(t, text);
}
partial class coreᴛTextRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Pos(this TextRange t) => core_package.Pos⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint End(this TextRange t) => core_package.End⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this TextRange t) => core_package.Len⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this TextRange t) => core_package.IsValid⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Contains(this TextRange t, nint pos) => core_package.Contains⁔(t, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ContainsInclusive(this TextRange t, nint pos) => core_package.ContainsInclusive⁔(t, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ContainsExclusive(this TextRange t, nint pos) => core_package.ContainsExclusive⁔(t, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static TextRange WithPos(this TextRange t, nint pos) => core_package.WithPos⁔(t, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static TextRange WithEnd(this TextRange t, nint end) => core_package.WithEnd⁔(t, end);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ContainedBy(this TextRange t, TextRange t2) => core_package.ContainedBy⁔(t, t2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Overlaps(this TextRange t, TextRange t2) => core_package.Overlaps⁔(t, t2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Intersects(this TextRange t, TextRange t2) => core_package.Intersects⁔(t, t2);
}
partial class coreᴛThrottleGroup {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Go(this ж<ThrottleGroup> Ꮡtg, Func<error> fn) => core_package.Go⁔(Ꮡtg, fn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Wait(this ref ThrottleGroup tg) => core_package.Wait⁔(ref tg);
}
partial class coreᴛTristate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsTrue(this Tristate t) => core_package.IsTrue⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsTrueOrUnknown(this Tristate t) => core_package.IsTrueOrUnknown⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsFalse(this Tristate t) => core_package.IsFalse⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsFalseOrUnknown(this Tristate t) => core_package.IsFalseOrUnknown⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsUnknown(this Tristate t) => core_package.IsUnknown⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Tristate DefaultIfUnknown(this Tristate t, Tristate value) => core_package.DefaultIfUnknown⁔(t, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ref Tristate t, slice<byte> data) => core_package.UnmarshalJSON⁔(ref t, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Tristate t) => core_package.MarshalJSON⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Tristate i) => core_package.String⁔(i);
}
partial class coreᴛTypeAcquisition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<TypeAcquisition> Ꮡta, ж<TypeAcquisition> Ꮡother) => core_package.ΔEquals⁔(Ꮡta, Ꮡother);
}
partial class coreᴛUnlimitedSemaphore {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action /*release*/ Acquire(this UnlimitedSemaphore s) => core_package.Acquire⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Action release, bool acquired) TryAcquire(this UnlimitedSemaphore s, context.Context ctx) => core_package.TryAcquire⁔(s, ctx);
}
partial class coreᴛWatchOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration WatchInterval(this ж<WatchOptions> Ꮡw) => core_package.WatchInterval⁔(Ꮡw);
}
partial class coreᴛnoCopy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Lock(this ref noCopy _) => core_package.Lock⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Unlock(this ref noCopy _) => core_package.Unlock⁔(ref _);
}
partial class coreᴛparallelWorkGroup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Queue(this ж<parallelWorkGroup> Ꮡw, Action fn) => core_package.Queue⁔(Ꮡw, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RunAndWait(this ж<parallelWorkGroup> Ꮡw) => core_package.RunAndWait⁔(Ꮡw);
}
partial class coreᴛsingleThreadedWorkGroup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Queue(this ж<singleThreadedWorkGroup> Ꮡw, Action fn) => core_package.Queue⁔(Ꮡw, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RunAndWait(this ж<singleThreadedWorkGroup> Ꮡw) => core_package.RunAndWait⁔(Ꮡw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Action pop(this ж<singleThreadedWorkGroup> Ꮡw) => core_package.pop⁔(Ꮡw);
}
// </MethodForwarders>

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
global using stringutilꓸComparison = nint;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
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
[assembly: GoDynamicTypeLift("7374727563747b68656164205b5d737472696e673b207461696c73205b5d5b5d737472696e677d", "getCommonParentsWorker_type")]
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

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tspath/extension.go", "extension.cs", "ABUykpKCkpKSkpKSkpKmgqaUhIKCuKaCgpSClKaCgoKmpoKmgoKCpqaCgoKmpoKmgqaCpoKmgqaCpoKCgoKmgoKCpqaClKSkpIKClAAEEoKCgoKClIKUlKaCAAIQgoKCgoKUlKaCgpSCloKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tspath/ignoredpaths.go", "ignoredpaths.cs", "6tyCgoKm")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tspath/path.go", "path.cs", "ABQ2gqiCqoKogoKqggACIIKmggACJqaUgoKClJSYgoaCgqaigpSChJSClKamgoKmgoKCgpSmgqaCgpSCgpSCgoKmpoKCgpSWgoKmgoKCpqiCgpSCgrqCqIKCgoKCmoKCgoKChpSEuJSopoKCgpSmgpaCgqqCpoKmgoKmgoKmpoKmgoKUgoKCgpSClIKCgoKUgqaUAAIWooKClJSmgoKClKaCgqaChIKUhIKUgqaCgpSUgpSCgoKClIS4pqaCgoKmgoKClpSUgoKClIKUpoKGgoKCgoKChIKCgoKClKaEgoKUgpSWgoKUlIKEgoKUhIKCgpSmlIKClJSClIKClJSUgoKUgpSClJSClIKUgpSmhIKWgoKEgpSogoKCpoKogoKWgqiCgpSCvIKClIKChIKWgpSCgoKmgoKmlIKopoKCgpSCgpSmgoKUAAIagoKUgoKUqoKCgoKUgpQAAi6ClIKCgoKCgoKUgqaCgpSCgoKClAABGKaCgpS4goKClJSmgoKUpoKmgoKUpoKCpqaCqoKClIKCgoKCgoKCpoLKgqaClIKEgoKWgoKmpoKClIKmgqaCgqamgsyCgoKClJSmAAI6gpaCgqqCAAIchoKmgoKClKaCgoKCgoKCuKaCgoKCpqaCgpSCgoKmpoaCpoKmgqaqgoKUpogABxCCpoKmgoKUgpSClIKqgoKCgqqCgoKqgoKCgoKCpqaCpoKmgoKCgpSClIKCgqaCgoKClJSCuKyCgpSmgqqKgoKClJSmgoKCgqaCgoKmuIKqgqaCgpQAAhasgpSClIKClKaCgoKCgpS4goKCpvaCgpaCgoK4goKCgoKEgoiCgoKUAAQQgoKCgoKCppTKpoKCpoKCgpSogg==", "108-110:1;111-114:2;715-720:1;1106-1112:1;1134-1136:1", "", "1049=HasPrefix/2/2/1")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("tspath", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/tspath")]
public static partial class tspath_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct getCommonParentsWorker_type {}
    public partial struct ComparePathsOptions {}
    public partial struct Path {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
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
[GoMethodHost(typeof(tspath_package.ComparePathsOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tspathᴛComparePathsOptions;
[GoMethodHost(typeof(tspath_package.Path)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tspathᴛPath;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class tspathᴛComparePathsOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Func<@string, @string, nint> GetComparer(this ComparePathsOptions o) => tspath_package.GetComparer⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Func<@string, @string, bool> getEqualityComparer(this ComparePathsOptions o) => tspath_package.getEqualityComparer⁔(o);
}
partial class tspathᴛPath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Path GetDirectoryPath(this Path p) => tspath_package.GetDirectoryPath⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Path RemoveTrailingDirectorySeparator(this Path p) => tspath_package.RemoveTrailingDirectorySeparator⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Path EnsureTrailingDirectorySeparator(this Path p) => tspath_package.EnsureTrailingDirectorySeparator⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ContainsPath(this Path p, Path child) => tspath_package.ContainsPath⁔(p, child);
}
// </MethodForwarders>

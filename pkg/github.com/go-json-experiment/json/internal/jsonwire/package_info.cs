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
// </ImportedTypeAliases>

using go;
using static go.github.com.go_json_experiment.json.@internal.jsonwire_package;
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
[assembly: GoImplement<InvalidTextError, error>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/go-json-experiment/json")]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/internal/jsonwire/decode.go", "decode.cs", "ABY4goKWpIKUqoSCgpSqhIKClKqEgoKUqoKCgqaClAACGKSCgoKUgoKmAAIQgqq0lLSktKiEhoKUgqiCgqaqtoKCgpSogrS0goKUgpSCgoKYlraCloKC6pSCgoKClIKCgoKCgIKClOiC2IKUgoKUtoKkxq6iloKUpLSohIaClIKCqIKCgoKUpqq2loKUpIK0grSCtIK0grSCtIKClJSCgpSWgoKCgoKUgoKCgIKUyLSktoKCmIKCgraCpMaCqoKCpKSkpKS2AAIQhIKUgq6kgoKCgoKCppSCpgAMLLKCqqSCgpaClIKUtJS0tLTKgoKClJSkgrSCgpS0qIKCgoKUpLSkgpSogoKCgoKUlKS0pIKUpqyigpSCgpS0tLSklK6igoKClJSkpA==", "139-141:1;274-276:1")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/internal/jsonwire/encode.go", "encode.cs", "ABEqAAocgoKCgoKUlIKClKYAAhyCgoKCgoKEgoKWgoKCqIKCgpaUgoKCtIKC2IKCgpSmgpS0tLS0tLS0poKCgpSUpoKCrISCgoKshIKsgoKCgoKCgpSUgoKCgpSmroKCAAIcgoKmgoKChKaChIKCgqasgoKClIKCqIKCgoK6lLSCgsqCgoLKgpS0tLQ=", "", "", "151=IsCanonical/1/1/1,Get/2/2/1")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/internal/jsonwire/wire.go", "wire.cs", "ABEqhIKClKqEgpSClIKUqISohIKUqIKCgpSsiJiCgqiCgpSCqIKUgoKYuLSCqoKCprqUooKmooKUAAgSgoKGlLS0tKqCgpSCloCCpICCuIKUgqiClLS0tIKUgpSmgg==", "77-79:1;149-151:1")]
// </GoSourcePositionMaps>

namespace go.github.com.go_json_experiment.json.@internal;

using static go.github.com.go_json_experiment.json.@internal.jsonwire_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("jsonwire", ImportPath = "github.com/go-json-experiment/json/internal/jsonwire")]
public static partial class jsonwire_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ConsumeNumberState {}
    public partial struct InvalidTextError {}
    public partial struct ValueFlags {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_json_experimentꓸjsonꓸinternalꓸjsonflags() => builtin.initPackage(typeof(go.github.com.go_json_experiment.json.@internal.jsonflags_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(jsonwire_package.InvalidTextError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonwireᴛInvalidTextError;
[GoMethodHost(typeof(jsonwire_package.ValueFlags)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonwireᴛValueFlags;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonwireᴛInvalidTextError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref InvalidTextError e) => jsonwire_package.Error⁔(ref e);
}
partial class jsonwireᴛValueFlags {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Join(this ref ValueFlags f, ValueFlags f2) => jsonwire_package.Join⁔(ref f, f2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsVerbatim(this ValueFlags f) => jsonwire_package.IsVerbatim⁔(f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsCanonical(this ValueFlags f) => jsonwire_package.IsCanonical⁔(f);
}
// </MethodForwarders>

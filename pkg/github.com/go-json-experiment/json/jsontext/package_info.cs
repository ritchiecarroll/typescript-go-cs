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
using io = go.io_package;
using iter = go.iter_package;
using jsonflags = go.github.com.go_json_experiment.json.@internal.jsonflags_package;
using jsonopts = go.github.com.go_json_experiment.json.@internal.jsonopts_package;
using jsonwire = go.github.com.go_json_experiment.json.@internal.jsonwire_package;
using Δinternal = go.github.com.go_json_experiment.json.internal_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.go_json_experiment.json.jsontext_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b417070656e64537461636b506f696e7465722862205b5d627974652c20776865726520696e7429205b5d627974653b206f6666736574417428706f7320696e742920696e7436343b206f7074696f6e732829202a6769746875622e636f6d2f676f2d6a736f6e2d6578706572696d656e742f6a736f6e2f696e7465726e616c2f6a736f6e6f7074732e5374727563747d", "wrapSyntacticError_state")]
[assembly: GoTypeAlias("Options", "go.github.com.go_json_experiment.json.@internal.jsonopts_package.Options")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<SyntacticError, error>(Pointer = true)]
[assembly: GoImplement<decoderState, wrapSyntacticError_state>(Pointer = true)]
[assembly: GoImplement<encoderState, wrapSyntacticError_state>(Pointer = true)]
[assembly: GoImplement<go.github.com.go_json_experiment.json.@internal.jsonflags_package.Bools, go.github.com.go_json_experiment.json.@internal.jsonopts_package.Options>]
[assembly: GoImplement<ioError, error>(Pointer = true)]
[assembly: GoImplement<numError, error>(Pointer = true)]
[assembly: GoImplement<pointerSuffixError, error>(Pointer = true)]
[assembly: GoImplement<pointerSuffixError, error>(Promoted = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Decoder))]
[assembly: GoFieldAccess(typeof(Encoder))]
[assembly: GoFieldAccess(typeof(decodeBuffer))]
[assembly: GoFieldAccess(typeof(decoderState))]
[assembly: GoFieldAccess(typeof(encoderState))]
[assembly: GoFieldAccess(typeof(go.github.com.go_json_experiment.json.@internal.jsonopts_package.Struct))]
[assembly: GoFieldAccess(typeof(go.github.com.go_json_experiment.json.@internal.jsonwire_package.InvalidTextError))]
[assembly: GoFieldAccess(typeof(pointerSuffixError))]
[assembly: GoFieldAccess(typeof(state))]
[assembly: GoFieldAccess(typeof(stateMachine))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/decode.go", "decode.cs", "ACb0AaKCgq6ylLS0toKClKaigoKCggACFoKmlJiCgqiWgpSkggACFMqCqIKChIaKlIaCloKUgoKWgoKUgqSkpAAIFoaCgpSCgrqEpoKCgoKcgoSCmIKCgoK4AAIQgpSkgqaCgpaCgoKClIK6goKCgoKCgoKCuIKCgq6CqqyCgpSsgoKoooKUpLSClMaCgoKqgqaimIKCgpSC3IKAgqTMooKCgriqooKCpqyClKSCgoKEgoKClIKUgpaCgoKClLqCgoKCgoKCgriCgrqClIKCgqaUgpSCpoKCgqaUgpSCpoKCgqaUgpSCpoKCgoKCgoKmlIKCgpSCgqaUgpSCqoKCgoKCgqaUgpSCpoKUgoKUgoKCpoKUgoKUgoKmgpSCgoKmgpSCgqaCAAQcgoKUpIKCgoSCgoKUgpSCloKCgoKUuoKCgoKCgoKCuIKCuoKCgoKClJS0goKCgpSCgqaUtLSClILGgpSCxoKUgoKsooKSgoKmgoKCgpSogoKoopSipIKkpAAEKqKCgoKCgoKClJS8ooKCgqSCxoLGgsaCyoLGpKSClKSCgoKCgpSUvIKCgoKCgoKClJS8ooKCgoKCgoKClJS8ooKCgoaCgoKCgoKClJSUvLKCgoKCgqiCgoKUloKCgqaCgqaChIKCgqaCgoKCgoKCgqaUgoKogoKCpoKClJaCgoKmgoKogoKCppSCtIKk3rSCgoKUloKCgqaCgqaCgoSCgoKmgoKogoKCppSCgrSCpAAFEoIAAiSCAAI2hAACHoSkpKTKgqaCgg==", "264-267:1")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/encode.go", "encode.cs", "ACa2AaKCgq6ylLS0toKClKaigoKClIKCgoIAAxiCppaOqoKCqIKoloqCnoKmgqiCgoiClJSagoKEhoKCppSCgpiCmKimpNaqooKqloKCpLiClLS0xoKogoKCgoKCloKCgoKmgoKClKqCgqiCgoKWgoKCpoIAAhqClKKCloKClJaClIK0grSCtIKUgoKCgpSCgqaUtIKUtIKClIKClLSCgpSCgsaCgrSCtLSCqIKClAACGKKWgoKUlIKYgoKUmIKCgoKCgoK6goKClIKCppSCxoKUgsa4goKUAAIegpSilIKWgoKUloKCgoKUgoKCgqiUtIKCgoKUgoKmlLS0gpSClILGgpSClILGgqiCgpSsooKCgpSCgqaClIKCuKiCgoKmgpSCpqqCgpSCgoKUrKSClKSCgpSkgoKUpIKClKSAgoKkpICCgqSkpKTOpIKCgpSCloKClIKCgqaCgoKCgpSChIKogoKUgoKClIKCpoKClJaCgpSCgpSCgoKogoKUgoKUloKClJSCgpSCtIKUgoKkAAUQpIKCgpSCloKClIKCgqaCgoKEgqiCgpSCgoKUloKClJSCgpSCgrSClIKCpAAFEoIAAiSOgoKUAAI0hAACHoSkpKTKgqaCgg==")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/errors.go", "errors.cs", "ABc0gqSCAAgSgqSCABA+ioCCpIKCgoKUgIKCgpSCtILGpIiCnqamgoKCgoKCgoKCppSClIKUpoIAB06CgoKUgoKogoKClIKohoKCgpQ=")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/export.go", "export.cs", "ABNMgoKUAAUalpSilIKmopSCpqKUgqailIKmgoI=")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/options.go", "options.cs", "ABFsgoKUAAMUgoKUAAMSgoKUAAMSgoKUAAMagoKUAAMigoKUAAMigoKUAAMSgoKUAAMSgoKUAAMSgoKUAAMigoKUAAMehpSkpKSkpKiClAACFoKClA==")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/pools.go", "pools.cs", "AA8ujIgABhaigoiClIKUooIAAiKUtLS0goK0pqKCgoKUgoKmooKUgoKUgoKUvIyIlqKCgpSigqaigoKClIKCpqKCgpSCgpQ=")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/quote.go", "quote.cs", "AAwoooKClAACFKKCgpQ=")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/state.go", "state.cs", "ABJGnJaCgoQACTCCpoKCggAEKIKClKS2qoSCqoKqgoKoggACEIKCgoKCgpTKgoSClAACKKKCgoKCgpSkxpSCtMamgoSUtLTGAAcsgoKClKqCqqKClKqCqoKUpKSCzIKUpILMgqqClKSkpIKCgsyClKSkpIKCzIKUpKSkgoKCzIKUpKSCggAEEIKClKSkpKTKgpSkpM6ClKSkAAQWgoKCggARQoKogqiCqoKqgqqCrIKsgqqCqoKqgqiCqIIABzKCgoKClIK4gq6CgoKUAAUQgqyMrIKCgoKUgqqCqIKuhIKCqIKCgpSUrIKCqIKClIKUlLiCggAFEoKClKiigoKUuoKoggAILoKCgoKClIK6gqiCgpS6gqyCgpSUgpSCgoKUlJiCgoKCgoK4hoKCgpSqgpSmgoKogoKkgoKUkg==", "143-152:1")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/token.go", "token.cs", "ABY8AAiiAZKSlJKSkpSChIKCloKogoKUrIKClAACHoKClAACEoKUpKSkpKiCgpSogoKUroSEgpSkpKSkpKTKgpSClKqClKSk3IKEgoKClIKUhKaqioKClJSCgoKUgoSClpSCloKUpKSktqqChIKCgpSElKSkpMgAAi6CggACHoKCpoKEgpSCgoKClJSElKSCgpSkpMqCpKSkzAACHoKEgpSChKSkuKSkuIKClISUpIKUpIKClKSkpPqmgpSkpKQABCCOhIKUhKSkpoKClISUpIKUpIKClKSkpPqmgpSkpKTKgpSCgpSkpKQAEzaClKSkpKSkpKSkpKTIABUwhA==")]
[assembly: GoPositionMap("github.com/go-json-experiment/json@v0.0.0-20260820222146-c27c302e5fc3/jsontext/value.go", "value.cs", "ABNAgoKUAAISwoKCgoKUAAQigqiCgpQAAiSkgoKCggACOKSqooKCgoKClIKUAAIgogADLKIAA0aiAAMUhIKUqqSClIKqgoKUAAkcgoKYyqSCgoKUooKCvIaCloKCgoIAASCigKaCgoKUgoKCgoKCgpSCgpSClIKWgpSCggABFIaCgpiCuIK0xoKUloLGgpS0gtY=", "371-373:1", "", "89=AllowDuplicateNames/1/1/1,AllowInvalidUTF8/1/1/2,PreserveRawStrings/1/1/3;96=AllowDuplicateNames/1/1/1,AllowInvalidUTF8/1/1/2,PreserveRawStrings/1/1/3,Multiline/1/1/4;103=CanonicalizeRawInts/1/1/1,CanonicalizeRawFloats/1/1/2,ReorderRawObjects/1/1/3;142=TrimLeft/1/2/1,TrimLeft/2/2/2")]
// </GoSourcePositionMaps>

namespace go.github.com.go_json_experiment.json;

using static go.github.com.go_json_experiment.json.jsontext_package;
using io = go.io_package;
using iter = go.iter_package;
using jsonflags = go.github.com.go_json_experiment.json.@internal.jsonflags_package;
using jsonopts = go.github.com.go_json_experiment.json.@internal.jsonopts_package;
using jsonwire = go.github.com.go_json_experiment.json.@internal.jsonwire_package;
using Δinternal = go.github.com.go_json_experiment.json.internal_package;
using ꓸꓸꓸOptions = variadic<Options>;

[GoPackage("jsontext", ImportPath = "github.com/go-json-experiment/json/jsontext")]
public static partial class jsontext_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface wrapSyntacticError_state {}
    internal partial struct bufferStatistics {}
    internal partial struct decodeBuffer {}
    internal partial struct encodeBuffer {}
    internal partial struct ioError {}
    internal partial struct nonComparable {}
    internal partial struct numError {}
    internal partial struct objectMember {}
    internal partial struct pointerSuffixError {}
    internal partial struct requireKeyedLiterals {}
    [GoBoxViews] internal partial struct state {}
    [GoBoxViews] public partial struct Decoder {}
    [GoBoxViews] public partial struct Encoder {}
    public partial struct Kind {}
    public partial struct Pointer {}
    public partial struct SyntacticError {}
    public partial struct Token {}
    public partial struct Value {}
    [GoBoxViews] public partial struct decoderState {}
    [GoBoxViews] public partial struct encoderState {}
    public partial struct export {}
    public partial struct exporter {}
    public partial struct objectNameStack {}
    public partial struct objectNamespace {}
    public partial struct objectNamespaceStack {}
    public partial struct stateEntry {}
    [GoBoxViews] public partial struct stateMachine {}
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
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_json_experimentꓸjsonꓸinternal() => builtin.initPackage(typeof(go.github.com.go_json_experiment.json.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_json_experimentꓸjsonꓸinternalꓸjsonflags() => builtin.initPackage(typeof(go.github.com.go_json_experiment.json.@internal.jsonflags_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_json_experimentꓸjsonꓸinternalꓸjsonopts() => builtin.initPackage(typeof(go.github.com.go_json_experiment.json.@internal.jsonopts_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_json_experimentꓸjsonꓸinternalꓸjsonwire() => builtin.initPackage(typeof(go.github.com.go_json_experiment.json.@internal.jsonwire_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(jsontext_package.Decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛDecoder;
[GoMethodHost(typeof(jsontext_package.Encoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛEncoder;
[GoMethodHost(typeof(jsontext_package.Kind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛKind;
[GoMethodHost(typeof(jsontext_package.Pointer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛPointer;
[GoMethodHost(typeof(jsontext_package.SyntacticError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛSyntacticError;
[GoMethodHost(typeof(jsontext_package.Token)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛToken;
[GoMethodHost(typeof(jsontext_package.Value)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛValue;
[GoMethodHost(typeof(jsontext_package.decodeBuffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛdecodeBuffer;
[GoMethodHost(typeof(jsontext_package.decoderState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛdecoderState;
[GoMethodHost(typeof(jsontext_package.encodeBuffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛencodeBuffer;
[GoMethodHost(typeof(jsontext_package.encoderState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛencoderState;
[GoMethodHost(typeof(jsontext_package.export)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛexport;
[GoMethodHost(typeof(jsontext_package.exporter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛexporter;
[GoMethodHost(typeof(jsontext_package.ioError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛioError;
[GoMethodHost(typeof(jsontext_package.numError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛnumError;
[GoMethodHost(typeof(jsontext_package.objectMember)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛobjectMember;
[GoMethodHost(typeof(jsontext_package.objectNameStack)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛobjectNameStack;
[GoMethodHost(typeof(jsontext_package.objectNamespace)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛobjectNamespace;
[GoMethodHost(typeof(jsontext_package.objectNamespaceStack)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛobjectNamespaceStack;
[GoMethodHost(typeof(jsontext_package.pointerSuffixError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛpointerSuffixError;
[GoMethodHost(typeof(jsontext_package.state)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛstate;
[GoMethodHost(typeof(jsontext_package.stateEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛstateEntry;
[GoMethodHost(typeof(jsontext_package.stateMachine)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsontextᴛstateMachine;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsontextᴛDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<Decoder> Ꮡd, io.Reader r, params ꓸꓸꓸOptions optsʗp) => jsontext_package.Reset⁔(Ꮡd, r, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Options Options(this ж<Decoder> Ꮡd) => jsontext_package.Options⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Kind PeekKind(this ж<Decoder> Ꮡd) => jsontext_package.PeekKind⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SkipValue(this ж<Decoder> Ꮡd) => jsontext_package.SkipValue⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Token, error) ReadToken(this ж<Decoder> Ꮡd) => jsontext_package.ReadToken⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Value, error) ReadValue(this ж<Decoder> Ꮡd) => jsontext_package.ReadValue⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 InputOffset(this ref Decoder d) => jsontext_package.InputOffset⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> UnreadBuffer(this ref Decoder d) => jsontext_package.UnreadBuffer⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint StackDepth(this ref Decoder d) => jsontext_package.StackDepth⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Kind, int64) StackIndex(this ж<Decoder> Ꮡd, nint i) => jsontext_package.StackIndex⁔(Ꮡd, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Pointer StackPointer(this ref Decoder d) => jsontext_package.StackPointer⁔(ref d);
}
partial class jsontextᴛEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<Encoder> Ꮡe, io.Writer w, params ꓸꓸꓸOptions optsʗp) => jsontext_package.Reset⁔(Ꮡe, w, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Options Options(this ж<Encoder> Ꮡe) => jsontext_package.Options⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteToken(this ж<Encoder> Ꮡe, Token t) => jsontext_package.WriteToken⁔(Ꮡe, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteValue(this ж<Encoder> Ꮡe, Value v) => jsontext_package.WriteValue⁔(Ꮡe, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 OutputOffset(this ref Encoder e) => jsontext_package.OutputOffset⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> AvailableBuffer(this ref Encoder e) => jsontext_package.AvailableBuffer⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint StackDepth(this ref Encoder e) => jsontext_package.StackDepth⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Kind, int64) StackIndex(this ж<Encoder> Ꮡe, nint i) => jsontext_package.StackIndex⁔(Ꮡe, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Pointer StackPointer(this ref Encoder e) => jsontext_package.StackPointer⁔(ref e);
}
partial class jsontextᴛKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Kind k) => jsontext_package.String⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Kind normalize(this Kind k) => jsontext_package.normalize⁔(k);
}
partial class jsontextᴛPointer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this Pointer p) => jsontext_package.IsValid⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Contains(this Pointer p, Pointer pc) => jsontext_package.Contains⁔(p, pc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Pointer Parent(this Pointer p) => jsontext_package.Parent⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string LastToken(this Pointer p) => jsontext_package.LastToken⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Pointer AppendToken(this Pointer p, @string tok) => jsontext_package.AppendToken⁔(p, tok);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<@string> Tokens(this Pointer p) => jsontext_package.Tokens⁔(p);
}
partial class jsontextᴛSyntacticError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this ref SyntacticError e) => jsontext_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this ref SyntacticError e) => jsontext_package.Unwrap⁔(ref e);
}
partial class jsontextᴛToken {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Token Clone(this Token t) => jsontext_package.Clone⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Bool(this Token t) => jsontext_package.Bool⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) appendString(this Token t, slice<byte> dst, ж<jsonflags.Flags> Ꮡflags) => jsontext_package.appendString⁔(t, dst, Ꮡflags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Token t) => jsontext_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, slice<byte>) @string(this Token t) => jsontext_package.string⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) appendNumber(this Token t, slice<byte> dst, ж<jsonflags.Flags> Ꮡflags) => jsontext_package.appendNumber⁔(t, dst, Ꮡflags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (float32, error) Float32(this Token t) => jsontext_package.Float32⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (float64, error) Float(this Token t) => jsontext_package.Float⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (float64, error) @float(this Token t, nint bits) => jsontext_package.float⁔(t, bits);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, error) Int(this Token t) => jsontext_package.Int⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint64, error) Uint(this Token t) => jsontext_package.Uint⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Kind Kind(this Token t) => jsontext_package.Kind⁔(t);
}
partial class jsontextᴛValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Value Clone(this Value v) => jsontext_package.Clone⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Value v) => jsontext_package.String⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this Value v, params ꓸꓸꓸOptions optsʗp) => jsontext_package.IsValid⁔(v, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Format(this ж<Value> Ꮡv, params ꓸꓸꓸOptions optsʗp) => jsontext_package.Format⁔(Ꮡv, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error format(this ж<Value> Ꮡv, slice<Options> opts1, slice<Options> opts2) => jsontext_package.format⁔(Ꮡv, opts1, opts2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Compact(this ж<Value> Ꮡv, params ꓸꓸꓸOptions optsʗp) => jsontext_package.Compact⁔(Ꮡv, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Indent(this ж<Value> Ꮡv, params ꓸꓸꓸOptions optsʗp) => jsontext_package.Indent⁔(Ꮡv, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Canonicalize(this ж<Value> Ꮡv, params ꓸꓸꓸOptions optsʗp) => jsontext_package.Canonicalize⁔(Ꮡv, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Value v) => jsontext_package.MarshalJSON⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Value> Ꮡv, slice<byte> b) => jsontext_package.UnmarshalJSON⁔(Ꮡv, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Kind Kind(this Value v) => jsontext_package.Kind⁔(v);
}
partial class jsontextᴛdecodeBuffer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void invalidatePreviousRead(this ref decodeBuffer d) => jsontext_package.invalidatePreviousRead⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool needMore(this ref decodeBuffer d, nint pos) => jsontext_package.needMore⁔(ref d, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int64 offsetAt(this ref decodeBuffer d, nint pos) => jsontext_package.offsetAt⁔(ref d, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int64 previousOffsetStart(this ref decodeBuffer d) => jsontext_package.previousOffsetStart⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int64 previousOffsetEnd(this ref decodeBuffer d) => jsontext_package.previousOffsetEnd⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> previousBuffer(this ref decodeBuffer d) => jsontext_package.previousBuffer⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> unreadBuffer(this ref decodeBuffer d) => jsontext_package.unreadBuffer⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> PreviousTokenOrValue(this ref decodeBuffer d) => jsontext_package.PreviousTokenOrValue⁔(ref d);
}
partial class jsontextᴛdecoderState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref decoderState d, slice<byte> b, io.Reader r, params ꓸꓸꓸOptions optsʗp) => jsontext_package.reset⁔(ref d, b, r, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<jsonopts.Struct> options(this ж<decoderState> Ꮡd) => jsontext_package.options⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error fetch(this ref decoderState d) => jsontext_package.fetch⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Kind PeekKind(this ж<decoderState> Ꮡd) => jsontext_package.PeekKind⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkDelimBeforeIOError(this ж<decoderState> Ꮡd, byte delim, error err) => jsontext_package.checkDelimBeforeIOError⁔(Ꮡd, delim, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint CountNextDelimWhitespace(this ж<decoderState> Ꮡd) => jsontext_package.CountNextDelimWhitespace⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkDelim(this ж<decoderState> Ꮡd, byte delim, Kind next) => jsontext_package.checkDelim⁔(Ꮡd, delim, next);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SkipValue(this ж<decoderState> Ꮡd) => jsontext_package.SkipValue⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SkipValueRemainder(this ж<decoderState> Ꮡd) => jsontext_package.SkipValueRemainder⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SkipUntil(this ж<decoderState> Ꮡd, nint depth, int64 length) => jsontext_package.SkipUntil⁔(Ꮡd, depth, length);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Token, error) ReadToken(this ж<decoderState> Ꮡd) => jsontext_package.ReadToken⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Value, error) ReadValue(this ж<decoderState> Ꮡd, ж<jsonwire.ValueFlags> Ꮡflags) => jsontext_package.ReadValue⁔(Ꮡd, Ꮡflags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error CheckNextValue(this ж<decoderState> Ꮡd, bool last) => jsontext_package.CheckNextValue⁔(Ꮡd, last);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AtEOF(this ref decoderState d) => jsontext_package.AtEOF⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error CheckEOF(this ж<decoderState> Ꮡd) => jsontext_package.CheckEOF⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkEOF(this ж<decoderState> Ꮡd, nint pos) => jsontext_package.checkEOF⁔(Ꮡd, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint newPos, error err) consumeWhitespace(this ref decoderState d, nint pos) => jsontext_package.consumeWhitespace⁔(ref d, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint newPos, error err) consumeValue(this ж<decoderState> Ꮡd, ж<jsonwire.ValueFlags> Ꮡflags, nint pos, nint depth) => jsontext_package.consumeValue⁔(Ꮡd, Ꮡflags, pos, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint newPos, error err) consumeLiteral(this ref decoderState d, nint pos, @string lit) => jsontext_package.consumeLiteral⁔(ref d, pos, lit);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint newPos, error err) consumeString(this ref decoderState d, ж<jsonwire.ValueFlags> Ꮡflags, nint pos) => jsontext_package.consumeString⁔(ref d, Ꮡflags, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint newPos, error err) consumeNumber(this ref decoderState d, nint pos) => jsontext_package.consumeNumber⁔(ref d, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint newPos, error err) consumeObject(this ж<decoderState> Ꮡd, ж<jsonwire.ValueFlags> Ꮡflags, nint pos, nint depth) => jsontext_package.consumeObject⁔(Ꮡd, Ꮡflags, pos, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint newPos, error err) consumeArray(this ж<decoderState> Ꮡd, ж<jsonwire.ValueFlags> Ꮡflags, nint pos, nint depth) => jsontext_package.consumeArray⁔(Ꮡd, Ꮡflags, pos, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> AppendStackPointer(this ref decoderState d, slice<byte> b, nint where) => jsontext_package.AppendStackPointer⁔(ref d, b, where);
}
partial class jsontextᴛencodeBuffer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int64 offsetAt(this ref encodeBuffer e, nint pos) => jsontext_package.offsetAt⁔(ref e, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int64 previousOffsetEnd(this ref encodeBuffer e) => jsontext_package.previousOffsetEnd⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> unflushedBuffer(this ref encodeBuffer e) => jsontext_package.unflushedBuffer⁔(ref e);
}
partial class jsontextᴛencoderState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref encoderState e, slice<byte> b, io.Writer w, params ꓸꓸꓸOptions optsʗp) => jsontext_package.reset⁔(ref e, b, w, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<jsonopts.Struct> options(this ж<encoderState> Ꮡe) => jsontext_package.options⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool NeedFlush(this ref encoderState e) => jsontext_package.NeedFlush⁔(ref e);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Flush(this ref encoderState e) => jsontext_package.Flush⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool avoidFlush(this ref encoderState e) => jsontext_package.avoidFlush⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UnwriteEmptyObjectMember(this ref encoderState e, ж<@string> ᏑprevName) => jsontext_package.UnwriteEmptyObjectMember⁔(ref e, ᏑprevName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string UnwriteOnlyObjectMemberName(this ref encoderState e) => jsontext_package.UnwriteOnlyObjectMemberName⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteToken(this ж<encoderState> Ꮡe, Token t) => jsontext_package.WriteToken⁔(Ꮡe, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AppendRaw(this ж<encoderState> Ꮡe, Kind k, bool safeASCII, Func<slice<byte>, (slice<byte>, error)> appendFn) => jsontext_package.AppendRaw⁔(Ꮡe, k, safeASCII, appendFn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteValue(this ж<encoderState> Ꮡe, Value v) => jsontext_package.WriteValue⁔(Ꮡe, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ CountNextDelimWhitespace(this ref encoderState e) => jsontext_package.CountNextDelimWhitespace⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendWhitespace(this ref encoderState e, slice<byte> b, Kind next) => jsontext_package.appendWhitespace⁔(ref e, b, next);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> AppendIndent(this ref encoderState e, slice<byte> b, nint n) => jsontext_package.AppendIndent⁔(ref e, b, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, nint, error) reformatValue(this ж<encoderState> Ꮡe, slice<byte> dst, Value src, nint depth) => jsontext_package.reformatValue⁔(Ꮡe, dst, src, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, nint, error) reformatObject(this ж<encoderState> Ꮡe, slice<byte> dst, Value src, nint depth) => jsontext_package.reformatObject⁔(Ꮡe, dst, src, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, nint, error) reformatArray(this ж<encoderState> Ꮡe, slice<byte> dst, Value src, nint depth) => jsontext_package.reformatArray⁔(Ꮡe, dst, src, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> AppendStackPointer(this ref encoderState e, slice<byte> b, nint where) => jsontext_package.AppendStackPointer⁔(ref e, b, where);
}
partial class jsontextᴛexport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<encoderState> Encoder(this export _, ж<Encoder> Ꮡe) => jsontext_package.Encoder⁔(_, Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<decoderState> Decoder(this export _, ж<Decoder> Ꮡd) => jsontext_package.Decoder⁔(_, Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Encoder> GetBufferedEncoder(this export _, params ꓸꓸꓸOptions oʗp) => jsontext_package.GetBufferedEncoder⁔(_, oʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PutBufferedEncoder(this export _, ж<Encoder> Ꮡe) => jsontext_package.PutBufferedEncoder⁔(_, Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Encoder> GetStreamingEncoder(this export _, io.Writer w, params ꓸꓸꓸOptions oʗp) => jsontext_package.GetStreamingEncoder⁔(_, w, oʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PutStreamingEncoder(this export _, ж<Encoder> Ꮡe) => jsontext_package.PutStreamingEncoder⁔(_, Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Decoder> GetBufferedDecoder(this export _, slice<byte> b, params ꓸꓸꓸOptions oʗp) => jsontext_package.GetBufferedDecoder⁔(_, b, oʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PutBufferedDecoder(this export _, ж<Decoder> Ꮡd) => jsontext_package.PutBufferedDecoder⁔(_, Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Decoder> GetStreamingDecoder(this export _, io.Reader r, params ꓸꓸꓸOptions oʗp) => jsontext_package.GetStreamingDecoder⁔(_, r, oʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PutStreamingDecoder(this export _, ж<Decoder> Ꮡd) => jsontext_package.PutStreamingDecoder⁔(_, Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsIOError(this export _Δp0, error err) => jsontext_package.IsIOError⁔(_Δp0, err);
}
partial class jsontextᴛexporter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static export Export(this exporter _, ж<Δinternal.NotForPublicUse> Ꮡp) => jsontext_package.Export⁔(_, Ꮡp);
}
partial class jsontextᴛioError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string Error(this ref ioError e) => jsontext_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Unwrap(this ref ioError e) => jsontext_package.Unwrap⁔(ref e);
}
partial class jsontextᴛnumError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string Error(this ref numError e) => jsontext_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Unwrap(this ref numError e) => jsontext_package.Unwrap⁔(ref e);
}
partial class jsontextᴛobjectMember {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Compare(this objectMember x, objectMember y) => jsontext_package.Compare⁔(x, y);
}
partial class jsontextᴛobjectNameStack {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref objectNameStack ns) => jsontext_package.reset⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint length(this ref objectNameStack ns) => jsontext_package.length⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> getUnquoted(this ref objectNameStack ns, nint i) => jsontext_package.getUnquoted⁔(ref ns, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void push(this ref objectNameStack ns) => jsontext_package.push⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReplaceLastQuotedOffset(this ref objectNameStack ns, nint i) => jsontext_package.ReplaceLastQuotedOffset⁔(ref ns, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void replaceLastUnquotedName(this ref objectNameStack ns, @string s) => jsontext_package.replaceLastUnquotedName⁔(ref ns, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void clearLast(this ref objectNameStack ns) => jsontext_package.clearLast⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pop(this ref objectNameStack ns) => jsontext_package.pop⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void copyQuotedBuffer(this ref objectNameStack ns, slice<byte> b) => jsontext_package.copyQuotedBuffer⁔(ref ns, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureCopiedBuffer(this ref objectNameStack ns) => jsontext_package.ensureCopiedBuffer⁔(ref ns);
}
partial class jsontextᴛobjectNamespace {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref objectNamespace ns) => jsontext_package.reset⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint length(this ref objectNamespace ns) => jsontext_package.length⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> getUnquoted(this ref objectNamespace ns, nint i) => jsontext_package.getUnquoted⁔(ref ns, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> lastUnquoted(this ref objectNamespace ns) => jsontext_package.lastUnquoted⁔(ref ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool insertQuoted(this ref objectNamespace ns, slice<byte> name, bool isVerbatim) => jsontext_package.insertQuoted⁔(ref ns, name, isVerbatim);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool InsertUnquoted(this ref objectNamespace ns, slice<byte> name) => jsontext_package.InsertUnquoted⁔(ref ns, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool insert(this ref objectNamespace ns, slice<byte> name, bool quoted) => jsontext_package.insert⁔(ref ns, name, quoted);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void removeLast(this ref objectNamespace ns) => jsontext_package.removeLast⁔(ref ns);
}
partial class jsontextᴛobjectNamespaceStack {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref objectNamespaceStack nss) => jsontext_package.reset⁔(ref nss);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void push(this ж<objectNamespaceStack> Ꮡnss) => jsontext_package.push⁔(Ꮡnss);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<objectNamespace> Last(this objectNamespaceStack nss) => jsontext_package.Last⁔(nss);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pop(this ref objectNamespaceStack nss) => jsontext_package.pop⁔(ref nss);
}
partial class jsontextᴛpointerSuffixError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendPointer(this ref pointerSuffixError e, slice<byte> pointer) => jsontext_package.appendPointer⁔(ref e, pointer);
}
partial class jsontextᴛstate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool needObjectValue(this ref state s) => jsontext_package.needObjectValue⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref state s) => jsontext_package.reset⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> appendStackPointer(this state sʗp, slice<byte> b, nint where) => jsontext_package.appendStackPointer⁔(sʗp, b, where);
}
partial class jsontextᴛstateEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Length(this stateEntry e) => jsontext_package.Length⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isObject(this stateEntry e) => jsontext_package.isObject⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isArray(this stateEntry e) => jsontext_package.isArray⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool NeedObjectName(this stateEntry e) => jsontext_package.NeedObjectName⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool needImplicitColon(this stateEntry e) => jsontext_package.needImplicitColon⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool needObjectValue(this stateEntry e) => jsontext_package.needObjectValue⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool needImplicitComma(this stateEntry e, Kind next) => jsontext_package.needImplicitComma⁔(e, next);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Increment(this ref stateEntry e) => jsontext_package.Increment⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void decrement(this ref stateEntry e) => jsontext_package.decrement⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DisableNamespace(this ref stateEntry e) => jsontext_package.DisableNamespace⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isActiveNamespace(this stateEntry e) => jsontext_package.isActiveNamespace⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void invalidateNamespace(this ref stateEntry e) => jsontext_package.invalidateNamespace⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isValidNamespace(this stateEntry e) => jsontext_package.isValidNamespace⁔(e);
}
partial class jsontextᴛstateMachine {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref stateMachine m) => jsontext_package.reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Depth(this stateMachine m) => jsontext_package.Depth⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<stateEntry> index(this ж<stateMachine> Ꮡm, nint i) => jsontext_package.index⁔(Ꮡm, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, int64) DepthLength(this stateMachine m) => jsontext_package.DepthLength⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error appendLiteral(this ref stateMachine m) => jsontext_package.appendLiteral⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error appendString(this ref stateMachine m) => jsontext_package.appendString⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error appendNumber(this ref stateMachine m) => jsontext_package.appendNumber⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error pushObject(this ref stateMachine m) => jsontext_package.pushObject⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error popObject(this ref stateMachine m) => jsontext_package.popObject⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error pushArray(this ref stateMachine m) => jsontext_package.pushArray⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error popArray(this ref stateMachine m) => jsontext_package.popArray⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ NeedIndent(this stateMachine m, Kind next) => jsontext_package.NeedIndent⁔(m, next);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> MayAppendDelim(this stateMachine m, slice<byte> b, Kind next) => jsontext_package.MayAppendDelim⁔(m, b, next);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static byte /*delim*/ needDelim(this stateMachine m, Kind next) => jsontext_package.needDelim⁔(m, next);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void InvalidateDisabledNamespaces(this ж<stateMachine> Ꮡm) => jsontext_package.InvalidateDisabledNamespaces⁔(Ꮡm);
}
// </MethodForwarders>

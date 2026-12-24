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
using static go.golang.org.x.text.@internal.language_package;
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
[assembly: GoImplement<ValueError, error>]
[assembly: GoImplement<bytesSort, sort_package.Interface>]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<sortVariants, sort_package.Interface>]
[assembly: GoImplement<variantsSort, sort_package.Interface>]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<CompactCoreInfo, Language>(Inverted = true, ValueType = "uint32")]
[assembly: GoImplicitConv<CompactCoreInfo, Region>(Inverted = true, ValueType = "uint32")]
[assembly: GoImplicitConv<CompactCoreInfo, Script>(Inverted = true, ValueType = "uint32")]
[assembly: GoImplicitConv<Language, CompactCoreInfo>(Inverted = true, ValueType = "uint16")]
[assembly: GoImplicitConv<Region, CompactCoreInfo>(Inverted = true, ValueType = "uint16")]
[assembly: GoImplicitConv<Script, CompactCoreInfo>(Inverted = true, ValueType = "uint16")]
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("golang.org/x/text")]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/compact.go", "compact.cs", "AAoYooKUgoKCqII=")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/compose.go", "compose.cs", "ABMugpSCgpSClIKCgoKCgoKGgoKEgoKUqoKCgoSCgoKmgoK+goKClJSCgoKUpq6CgoKUgoKClJSmqKKCgs6CqoKCprKClKaigoKCgpTKgqaCpoI=")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/coverage.go", "coverage.cs", "AAgSgoKEgqaCooKClIKm")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/language.go", "language.cs", "ABp6goKsgqiCqIKClKqCrKKClIKClIKCgoKUgqKCgoKCgpSClKyCgoKClIKClKiCgpSClILIooKCgpSCtKiCgoKqgoKUqIKClKqCrIKEgoKCgoKmlIKCgoKCpoKCgoIACRaCgpSChoKClKaogoKCgriCgoKUgoKClKiCqIKsgoKCgoKmqIKCgoKClAACFoKCgoKUlKiCnoKClIKogoKEyLSCgpSmpoKmrIKCgqiCgoKCgoKCqIKClIKCgoKUlKYAAhDCgoKUloKCgpSCqJaWgoKUgoKClJSWpoKClIIABhCCgoKCuIKUgqyCgoKCuIKUgqqCrIKCgoK4gpSCqoKClKqCgpSqgoKUgoKUlIKagpSmAAEShoKUgpSsgoKUAAcWgoKCgriCgpSogg==", "254-259:1;472-477:1;490-495:1;514-519:1;610-615:1", "", "", "", "201:50,202:9,388:45,389:9,403:47,404:9,422:47,423:9,494:48,495:9")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/lookup.go", "lookup.cs", "ABAkgoKUgoKUpoIABRKCgpSsgqiChoKUqoKClIKUyoKCgoKUqoKCgryChIKIgoKUpoCCtIKCloKCppSqgoKCgoKUgoKUrIKCgoKCgoKUgoKUqIKClIKCgoKYqIKqgoKUzoKCgpSCpqqCgoKUqoKCgoKmgoKmlKaCgqqCgoKWgqaCgqyCgpaClAAGEoKqgoKClJSCrIKClIKClKSkqoKsgs6CgqqCgpSoggAFFgAfSKqygoKUgpQ=", "30-32:1;55-57:1;251-253:1;268-270:1")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/match.go", "match.cs", "ABAigoK4goK4goK8nIKSgoKClIKogoKCgpSUqIKmhIKUgoSCmIKAgqSEgoK4hIKCgoKCgoKCpoKCgoKKgoKCgqaCmILegoKCgoKqgoKCgoKCpoKClIKCgt6CgoKUgoKUgoKUlKaCgoKqooKClIKogoKUgoKUyoKCpg==")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/parse.go", "parse.cs", "AA8kgqiCgoKmrJgABRSCgoKmooKClKiiqKIADR6CgoKUlIKqgoKCpoKCgqaogoKCgsqCgr6CgoKCgoKClJSCgoK6goKqgoKCgpSClKiCgoKCgq6igoKCgoKCgpSClIKCgpSClIKClIKqooKCgpQAAhSEgpSCgoKCpoKCpIKCgpSUgqaCprKCgoKCgpSCgpSCgoKCgoKmgoKUgpSmlKzChIKCgoKChoKCgoKCgoKUlJSCgoKUlIKCgpSUlIKCgoKmmKKCgoKCgoKChoKGgpSCgoKClIaCgriUgoKSgoKElIKCgpSClIKCpgAHEIKmgoKmggAHEIKmgqaCgoKUlKyigoKCgoKCgoKCgoKCgoKCgoKClJSCgpSCgpKElKqikpSCgoKEgoKCgoKUgoKUgpiCgoKCgpaGgoKCgoKCgpSUgoKCgoKCgoKmlIKCgpSC2IKAgoKkgsa0tKiigpSClIKugoKCgpSUpg==", "235-241:1", "", "", "", "206:41,207:9")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/tables.go", "tables.cs", "AHqKBACXAoAFvADEAYoDAB1uALoBrgMAM7ABzAAWNAAvfM4ALGgAe4ICAJcBugIApQrQFABp4AEAywGcAwBlzgEAIkgACyQAL3QAFTgAFDA=")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/internal/language/tags.go", "tags.cs", "AAgSgoKClKqCgoKUqoKCgpSqgoKClA==")]
// </GoSourcePositionMaps>

namespace go.golang.org.x.text.@internal;

using static go.golang.org.x.text.@internal.language_package;
using ꓸꓸꓸstring = variadic<@string>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("language", ImportPath = "golang.org/x/text/internal/language")]
public static partial class language_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct bytesSort {}
    internal partial struct likelyLangRegion {}
    internal partial struct likelyLangScript {}
    internal partial struct likelyScriptRegion {}
    internal partial struct likelyTag {}
    internal partial struct parentRel {}
    [GoValueClone("bytes")] internal partial struct scanner {}
    internal partial struct scriptRegionFlags {}
    internal partial struct sortVariants {}
    internal partial struct variantsSort {}
    public partial struct AliasType {}
    public partial struct Builder {}
    public partial struct CompactCoreInfo {}
    public partial struct FromTo {}
    public partial struct Language {}
    public partial struct Region {}
    public partial struct Script {}
    public partial struct Tag {}
    [GoValueClone("v")] public partial struct ValueError {}
    public partial struct Variant {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸtextꓸinternalꓸtag() => builtin.initPackage(typeof(go.golang.org.x.text.@internal.tag_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(language_package.Builder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛBuilder;
[GoMethodHost(typeof(language_package.CompactCoreInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛCompactCoreInfo;
[GoMethodHost(typeof(language_package.Language)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛLanguage;
[GoMethodHost(typeof(language_package.Region)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛRegion;
[GoMethodHost(typeof(language_package.Script)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛScript;
[GoMethodHost(typeof(language_package.Tag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛTag;
[GoMethodHost(typeof(language_package.ValueError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛValueError;
[GoMethodHost(typeof(language_package.Variant)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛVariant;
[GoMethodHost(typeof(language_package.bytesSort)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛbytesSort;
[GoMethodHost(typeof(language_package.scanner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛscanner;
[GoMethodHost(typeof(language_package.sortVariants)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛsortVariants;
[GoMethodHost(typeof(language_package.variantsSort)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class languageᴛvariantsSort;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class languageᴛBuilder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Tag Make(this ref Builder b) => language_package.Make⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetTag(this ref Builder b, Tag t) => language_package.SetTag⁔(ref b, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddExt(this ref Builder b, @string e) => language_package.AddExt⁔(ref b, e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetExt(this ref Builder b, @string e) => language_package.SetExt⁔(ref b, e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddVariant(this ref Builder b, params ꓸꓸꓸstring vʗp) => language_package.AddVariant⁔(ref b, vʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ClearVariants(this ref Builder b) => language_package.ClearVariants⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ClearExtensions(this ref Builder b) => language_package.ClearExtensions⁔(ref b);
}
partial class languageᴛCompactCoreInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Tag Tag(this CompactCoreInfo c) => language_package.Tag⁔(c);
}
partial class languageᴛLanguage {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Language, AliasType) Canonicalize(this Language id) => language_package.Canonicalize⁔(id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint StringToBuf(this Language id, slice<byte> b) => language_package.StringToBuf⁔(id, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Language b) => language_package.String⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ISO3(this Language b) => language_package.ISO3⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsPrivateUse(this Language b) => language_package.IsPrivateUse⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Script SuppressScript(this Language b) => language_package.SuppressScript⁔(b);
}
partial class languageᴛRegion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsCountry(this Region r) => language_package.IsCountry⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsGroup(this Region r) => language_package.IsGroup⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Contains(this Region r, Region c) => language_package.Contains⁔(r, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Region, error) TLD(this Region r) => language_package.TLD⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Region Canonicalize(this Region r) => language_package.Canonicalize⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static byte typ(this Region r) => language_package.typ⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Region r) => language_package.String⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ISO3(this Region r) => language_package.ISO3⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint M49(this Region r) => language_package.M49⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsPrivateUse(this Region r) => language_package.IsPrivateUse⁔(r);
}
partial class languageᴛScript {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Script s) => language_package.String⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsPrivateUse(this Script s) => language_package.IsPrivateUse⁔(s);
}
partial class languageᴛTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Language b, Script s, Region r) Raw(this Tag t) => language_package.Raw⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool equalTags(this Tag t, Tag a) => language_package.equalTags⁔(t, a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsRoot(this Tag t) => language_package.IsRoot⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsPrivateUse(this Tag t) => language_package.IsPrivateUse⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RemakeString(this ж<Tag> Ꮡt) => language_package.RemakeString⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint genCoreBytes(this ref Tag t, slice<byte> buf) => language_package.genCoreBytes⁔(ref t, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Tag t) => language_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> text, error err) MarshalText(this Tag t) => language_package.MarshalText⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalText(this ref Tag t, slice<byte> text) => language_package.UnmarshalText⁔(ref t, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Variants(this Tag t) => language_package.Variants⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string VariantOrPrivateUseTags(this Tag t) => language_package.VariantOrPrivateUseTags⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasString(this Tag t) => language_package.HasString⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Tag Parent(this Tag t) => language_package.Parent⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasVariants(this Tag t) => language_package.HasVariants⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasExtensions(this Tag t) => language_package.HasExtensions⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string ext, bool ok) Extension(this Tag t, byte x) => language_package.Extension⁔(t, x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> Extensions(this Tag t) => language_package.Extensions⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string TypeForKey(this Tag t, @string key) => language_package.TypeForKey⁔(t, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Tag, error) SetTypeForKey(this Tag t, @string key, @string value) => language_package.SetTypeForKey⁔(t, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint start, nint sep, nint end, bool hasExt) findTypeForKey(this Tag t, @string key) => language_package.findTypeForKey⁔(t, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setUndefinedLang(this ref Tag t, Language id) => language_package.setUndefinedLang⁔(ref t, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setUndefinedScript(this ref Tag t, Script id) => language_package.setUndefinedScript⁔(ref t, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setUndefinedRegion(this ref Tag t, Region id) => language_package.setUndefinedRegion⁔(ref t, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Tag, error) addLikelySubtags(this Tag t) => language_package.addLikelySubtags⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Tag, error) Maximize(this Tag t) => language_package.Maximize⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setTagsFrom(this ref Tag t, Tag id) => language_package.setTagsFrom⁔(ref t, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Tag, error) minimize(this Tag tʗp) => language_package.minimize⁔(tʗp);
}
partial class languageᴛValueError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<byte> tag(this ValueError e) => language_package.tag⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ValueError e) => language_package.Error⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Subtag(this ValueError e) => language_package.Subtag⁔(e);
}
partial class languageᴛVariant {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Variant v) => language_package.String⁔(v);
}
partial class languageᴛbytesSort {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this bytesSort b) => language_package.Len⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this bytesSort b, nint i, nint j) => language_package.Swap⁔(b, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this bytesSort b, nint i, nint j) => language_package.Less⁔(b, i, j);
}
partial class languageᴛscanner {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void init(this ref scanner s) => language_package.init⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void toLower(this ref scanner s, nint start, nint end) => language_package.toLower⁔(ref s, start, end);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setError(this ref scanner s, error e) => language_package.setError⁔(ref s, e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resizeRange(this ref scanner s, nint oldStart, nint oldEnd, nint newSize) => language_package.resizeRange⁔(ref s, oldStart, oldEnd, newSize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void replace(this ref scanner s, @string repl) => language_package.replace⁔(ref s, repl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void gobble(this ref scanner s, error e) => language_package.gobble⁔(ref s, e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void deleteRange(this ref scanner s, nint start, nint end) => language_package.deleteRange⁔(ref s, start, end);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*end*/ scan(this ref scanner s) => language_package.scan⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*end*/ acceptMinSize(this ref scanner s, nint min) => language_package.acceptMinSize⁔(ref s, min);
}
partial class languageᴛsortVariants {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this sortVariants s) => language_package.Len⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this sortVariants s, nint i, nint j) => language_package.Swap⁔(s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this sortVariants s, nint i, nint j) => language_package.Less⁔(s, i, j);
}
partial class languageᴛvariantsSort {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this variantsSort s) => language_package.Len⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this variantsSort s, nint i, nint j) => language_package.Swap⁔(s, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this variantsSort s, nint i, nint j) => language_package.Less⁔(s, i, j);
}
// </MethodForwarders>

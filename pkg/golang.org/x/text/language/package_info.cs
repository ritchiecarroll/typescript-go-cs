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
using language = go.golang.org.x.text.@internal.language_package;
// </ImportedTypeAliases>

using go;
using static go.golang.org.x.text.language_package;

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
[assembly: GoImplement<allSubtags, Coverage>]
[assembly: GoImplement<bases, sort_package.Interface>]
[assembly: GoImplement<coverage, Coverage>(Pointer = true)]
[assembly: GoImplement<matcher, Matcher>(Pointer = true)]
[assembly: GoImplement<tagSort, sort_package.Interface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(coverage))]
[assembly: GoFieldAccess(typeof(haveTag))]
[assembly: GoFieldAccess(typeof(matchHeader))]
[assembly: GoFieldAccess(typeof(matcher))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/language/coverage.go", "coverage.cs", "ABVGAAQagoKClKyCgoKUqoKCgoKUqIIACR6CgpTMgqaCpoKqgoKCgpSCspSCgoKCgqaUpoKClKaCgpQAAhKigoKUtLS0tMTExNS2", "175-175:1;177-177:2;179-179:3;181-181:4")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/language/language.go", "language.cs", "ABAwgqaCpoKogoKYgqqCgqqigqiCABJogoKUgoKCgqaCgoKUgoKUgsYAABSCgtiCgpSChMaCgpSmgoKCpoKCgqaopIKCqoCSgqQACSSUgqiiqKKogoKCgqyigpSCgoKUgpQAAiKigIKkgpKAhoKUpIKCpoKCpqyigpSCgIKkgoCCpKqigpSCkoKClAACFoKogoKClIIABhSCqKKCqoKClKiCrLKClIKoooKUgoKUAAIWooKCpq6iggAEGKKCpgAFFoKCqIKogqiCAAYYgoKqgqiCAAYUgoKsgoKqgqyCqoKsgqqCqoKqggACFIKCrIIABhSCgqiC")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/language/match.go", "match.cs", "ABIogoAAAxjCgoKClIKmggAGHIKCAAIioqbCgoKCloKCgoKChpSCgoL+goKCgoCEzoKCgoKUlKoAGMACgoKCgoKUvIKEhKaqooSCgqqihoKUgqaqgoKUgoKmgoKUgpSsgriClIKCmLKCkoKUhrKCgoK+koKClIKCgoKUgoKUzoKCggADEoaCgoKUlJSqooKygoSCgoKWhoKYloKCgoK4hpSCgqaCsoKCqIKCgoKCgpS4goKUlAAQQqSCgpaCloKCgqaGlIKIgpSCgoQAAxCCgoKUqoKCgpSogoKClKaCgoKUpoKCgpSogoKClKiCgoKCgoKCgoKCuIKigqaqgpSCgoKCgoKCpoLKqIaqgoKCpsqGgoKCqKKCgoKUgg==", "21-21:1;402-420:1", "", "166=VariantOrPrivateUseTags/1/2/2,VariantOrPrivateUseTags/2/2/2")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/language/parse.go", "parse.cs", "ABdEggACFqKCgoK4koKUgoKUAAIaogACGqKCgoK4goKUgqaUwoKktLS0tIKClLSCgpS0goLGgoLIgsimggABEoKCgoKCuIKmgoKCppaCgoKClKiCgoKGgpaCuIKUgqqCgpSmgoKUqgAMGoKmgqaCgg==", "47-52:1;90-95:1;161-167:1", "", "", "", "31:51,32:9,59:53,60:9,144:55,145:9")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/language/tables.go", "tables.cs", "ACpkAC9sABk6AHPsAQAcOg==")]
[assembly: GoPositionMap("golang.org/x/text@v0.42.0/language/tags.go", "tags.cs", "AAsagoKClKqCgoKUqoKCgpSqgoKClKqCgoKUqISUkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKS")]
// </GoSourcePositionMaps>

namespace go.golang.org.x.text;

using static go.golang.org.x.text.language_package;
using language = go.golang.org.x.text.@internal.language_package;
using ꓸꓸꓸTag = variadic<language_package.Tag>;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("language", ImportPath = "golang.org/x/text/language")]
public static partial class language_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct allSubtags {}
    internal partial struct bases {}
    internal partial struct bestMatch {}
    internal partial struct coverage {}
    internal partial struct haveTag {}
    internal partial struct matchHeader {}
    internal partial struct mutualIntelligibility {}
    internal partial struct regionIntelligibility {}
    internal partial struct scriptIntelligibility {}
    internal partial struct tagSort {}
    public partial interface Coverage {}
    public partial interface Matcher {}
    public partial interface ValueError {}
    public partial struct Base {}
    public partial struct CanonType {}
    public partial struct Confidence {}
    public partial struct Extension {}
    public partial struct Region {}
    public partial struct Script {}
    public partial struct Tag {}
    public partial struct Variant {}
    public partial struct matcher {}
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
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸtextꓸinternalꓸlanguage() => builtin.initPackage(typeof(go.golang.org.x.text.@internal.language_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸtextꓸinternalꓸlanguageꓸcompact() => builtin.initPackage(typeof(go.golang.org.x.text.@internal.language.compact_package));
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
[GoMethodHost(typeof(language_package.Base)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛBase;
[GoMethodHost(typeof(language_package.CanonType)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛCanonType;
[GoMethodHost(typeof(language_package.Confidence)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛConfidence;
[GoMethodHost(typeof(language_package.Extension)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛExtension;
[GoMethodHost(typeof(language_package.Region)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛRegion;
[GoMethodHost(typeof(language_package.Script)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛScript;
[GoMethodHost(typeof(language_package.Tag)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛTag;
[GoMethodHost(typeof(language_package.Variant)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛVariant;
[GoMethodHost(typeof(language_package.allSubtags)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛallSubtags;
[GoMethodHost(typeof(language_package.bases)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛbases;
[GoMethodHost(typeof(language_package.bestMatch)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛbestMatch;
[GoMethodHost(typeof(language_package.coverage)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛcoverage;
[GoMethodHost(typeof(language_package.matchHeader)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛmatchHeader;
[GoMethodHost(typeof(language_package.matcher)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛmatcher;
[GoMethodHost(typeof(language_package.tagSort)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class languageᴛtagSort;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class languageᴛBase {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this Base b) => language_package.String⁔(b);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string ISO3(this Base b) => language_package.ISO3⁔(b);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool IsPrivateUse(this Base b) => language_package.IsPrivateUse⁔(b);
}
partial class languageᴛCanonType {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static Tag Make(this CanonType c, @string s) => language_package.Make⁔(c, s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Tag, error) Canonicalize(this CanonType c, Tag tʗp) => language_package.Canonicalize⁔(c, tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Tag t, error err) Parse(this CanonType c, @string s) => language_package.Parse⁔(c, s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Tag t, error err) Compose(this CanonType c, params ꓸꓸꓸany partʗp) => language_package.Compose⁔(c, partʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static Tag MustParse(this CanonType c, @string s) => language_package.MustParse⁔(c, s);
}
partial class languageᴛConfidence {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this Confidence c) => language_package.String⁔(c);
}
partial class languageᴛExtension {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this Extension e) => language_package.String⁔(e);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static byte Type(this Extension e) => language_package.Type⁔(e);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static slice<@string> Tokens(this Extension e) => language_package.Tokens⁔(e);
}
partial class languageᴛRegion {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this Region r) => language_package.String⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string ISO3(this Region r) => language_package.ISO3⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static nint M49(this Region r) => language_package.M49⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool IsPrivateUse(this Region r) => language_package.IsPrivateUse⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool IsCountry(this Region r) => language_package.IsCountry⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool IsGroup(this Region r) => language_package.IsGroup⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool Contains(this Region r, Region c) => language_package.Contains⁔(r, c);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Region, error) TLD(this Region r) => language_package.TLD⁔(r);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static Region Canonicalize(this Region r) => language_package.Canonicalize⁔(r);
}
partial class languageᴛScript {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this Script s) => language_package.String⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static bool IsPrivateUse(this Script s) => language_package.IsPrivateUse⁔(s);
}
partial class languageᴛTag {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static language.Tag tag(this ж<Tag> Ꮡt) => language_package.tag⁔(Ꮡt);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool isCompact(this ж<Tag> Ꮡt) => language_package.isCompact⁔(Ꮡt);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static language.Language lang(this ж<Tag> Ꮡt) => language_package.lang⁔(Ꮡt);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static language.Region region(this ж<Tag> Ꮡt) => language_package.region⁔(Ꮡt);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static language.Script script(this ж<Tag> Ꮡt) => language_package.script⁔(Ꮡt);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Base b, Script s, Region r) Raw(this Tag tʗp) => language_package.Raw⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsRoot(this Tag t) => language_package.IsRoot⁔(t);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this Tag tʗp) => language_package.String⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<byte> text, error err) MarshalText(this Tag tʗp) => language_package.MarshalText⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static error UnmarshalText(this ref Tag t, slice<byte> text) => language_package.UnmarshalText⁔(ref t, text);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Base, Confidence) Base(this Tag tʗp) => language_package.Base⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Script, Confidence) Script(this Tag tʗp) => language_package.Script⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Region, Confidence) Region(this Tag tʗp) => language_package.Region⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static slice<Variant> Variants(this Tag tʗp) => language_package.Variants⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static Tag Parent(this Tag t) => language_package.Parent⁔(t);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Extension ext, bool ok) Extension(this Tag tʗp, byte x) => language_package.Extension⁔(tʗp, x);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static slice<Extension> Extensions(this Tag tʗp) => language_package.Extensions⁔(tʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string TypeForKey(this Tag tʗp, @string key) => language_package.TypeForKey⁔(tʗp, key);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Tag, error) SetTypeForKey(this Tag tʗp, @string key, @string value) => language_package.SetTypeForKey⁔(tʗp, key, value);
}
partial class languageᴛVariant {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static @string String(this Variant v) => language_package.String⁔(v);
}
partial class languageᴛallSubtags {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<Region> Regions(this allSubtags s) => language_package.Regions⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<Script> Scripts(this allSubtags s) => language_package.Scripts⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<Base> BaseLanguages(this allSubtags s) => language_package.BaseLanguages⁔(s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<Tag> Tags(this allSubtags s) => language_package.Tags⁔(s);
}
partial class languageᴛbases {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static nint Len(this bases b) => language_package.Len⁔(b);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void Swap(this bases b, nint i, nint j) => language_package.Swap⁔(b, i, j);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool Less(this bases b, nint i, nint j) => language_package.Less⁔(b, i, j);
}
partial class languageᴛbestMatch {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void update(this ref bestMatch m, ж<haveTag> Ꮡhave, language.Tag tag, language.Script maxScript, language.Region maxRegion, bool pin) => language_package.update⁔(ref m, Ꮡhave, tag, maxScript, maxRegion, pin);
}
partial class languageᴛcoverage {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<Tag> Tags(this ref coverage s) => language_package.Tags⁔(ref s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static slice<Base> BaseLanguages(this ref coverage s) => language_package.BaseLanguages⁔(ref s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<Script> Scripts(this ref coverage s) => language_package.Scripts⁔(ref s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<Region> Regions(this ref coverage s) => language_package.Regions⁔(ref s);
}
partial class languageᴛmatchHeader {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void addIfNew(this ref matchHeader h, haveTag nʗp, bool exact) => language_package.addIfNew⁔(ref h, nʗp, exact);
}
partial class languageᴛmatcher {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (Tag t, nint index, Confidence c) Match(this ref matcher m, params ꓸꓸꓸTag wantʗp) => language_package.Match⁔(ref m, wantʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static ж<matchHeader> header(this ref matcher m, language.Language l) => language_package.header⁔(ref m, l);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<haveTag> got, language.Tag orig, Confidence c) getBest(this ref matcher m, params ꓸꓸꓸTag wantʗp) => language_package.getBest⁔(ref m, wantʗp);
}
partial class languageᴛtagSort {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static nint Len(this ref tagSort s) => language_package.Len⁔(ref s);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool Less(this ref tagSort s, nint i, nint j) => language_package.Less⁔(ref s, i, j);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static void Swap(this ref tagSort s, nint i, nint j) => language_package.Swap⁔(ref s, i, j);
}
// </MethodForwarders>

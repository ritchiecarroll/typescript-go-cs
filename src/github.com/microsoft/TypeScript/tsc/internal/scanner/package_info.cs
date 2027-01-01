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
global using astꓸTypeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package;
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
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Scanner))]
[assembly: GoFieldAccess(typeof(astꓸTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JSDoc))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.StringLiteral))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/scanner/regexp.go", "regexp.cs", "ACJEAAoW3IKCACpwgqaCpoKmgqaCtqKmgqaCgoKClIKUgoKUlKgAABCCgoKCgoKClIKUlIKCggAEVoKCgoKClIKkgpSCtILWgoKClIS0goKUgrSCgoKkguaCgoKCgoK4gsSCxoKUgqSCgoKCgoKUgoKCgoKClIKClIKCtoKClIKUgoKSlIKmpIKElIKkpIKkgoKUgpSCpIKUpIKkgqSkgtqCgoKClIKCkoKSgqiUlAACEoKCpIKCgoKCgsaCgpKUpITcgoKCgoKCgoKUkpQAAhqCgoKUkqSCgoKClIKSgoKUpIKkgoKClIKUgpTIgoKSgpKCkoKohsSClLiCgoKmpoKogoKCgpSCgoKUgoKCgoKClIKkgoKCkpSClIKCggAGKoKCgoKClIKCgpSCgoKClJSStLSUgoKkgoKCxoKCgqSCgsaCpLSCgpSCgoKClIKCkoKClIKkgoKCpIKCkoKCgoL6goKCkoKSlILGgpSCgoKUlJKCtIKCpMamgoKCgoKUlIKCgoK21oKCgoKkgpKm1pTE9oKCkpSCgqYAAhKCgqSCgoKkgoKCgoKCgoKClJKmgqTagoKCgoKUgpSkgpSCtIIABhKCgoKCgpSCpIKkpIKUkoK2lJKCpAACHIKCgoKUgqSCpIKUtgADEIKCgoKClIKkgqSCgoKCgoKCgpKCkoKCtoKCgoKSgoKCkoKC2oKSgoKSgqSUgpKCgsiCgqSCpIKUpKaCpoKCgpSmgt6CgoKCgpSUpoKClIKGgoKCgpSChIKUhoKClIKUgoKUhIKUgqaCgpTIgoKClMaGlJSCgoKCgoLKiIKClA==", "", "", "486=languageVersion/1/2/1,languageVersion/2/2/2;1019=Keys/1/6/1,Keys/2/6/1,Keys/3/6/2,Keys/4/6/2,Keys/5/6/3,Keys/6/6/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/scanner/scanner.go", "scanner.cs", "ACtYAFewAYIAPn6CABo4iKaCgqaCgoKCgoKCpqKCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKClIKCpoKCgoKmgoKUuIKmgqaCpoKmgqaCpoKmgqqCgoKClIKClIKUhM6igoKUgpSCgqamgoKCpoKmgqaCpoKClKaCpqKCvoKClKiCgpSmiIKCpqyCgoKCgoKUlKaigoKCgpSUgoKUgoKClJSkgoKChpSClJSkgoKClIKmgraCpKSCgpSCtoKCgoKUgpSCgpSCtoKkgqSCgoKCgoKClIKmgoaClLaCgoKCgoKUgraCpIKCgoKCgpSCtoKCgoKClIK4gpSChoKClKaUgpSCloKClIKCgoaCgqaCgoKmlIKCuIKCppSCpoKmgpSClIKClILGgoKCgoKClIKUgpSCgpSUlIKClIKCgoKClIKCgpSCgoKCgpSCgoKUtKSCpIKkgoKClIKmgoKClIKUgoKCgoKUgraCgoKUgqaCgoKUgpSCgpSCtoKCgpSCpoKkgoKCgoKClIKmgraCpIKkgoKUgraCpIKCgpSCpoKCgpSClIKClIK2gqSCpIKkgpTGgoKCgpSUgoKClIKClMSCgpSCgpSCgoKCgpSCmIKmgoKClJSClIKCgpS0yISChIKWgqiEgqiCloKUgoKUtLSktoKCgpSmgoKUpoKCgoKCgpSClIKClIKUgoK4goKCpoKClIKCprKChIKCggAAFIKChoKClIKUgri4tLS0urTGgoaCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKChLiWgoKClKaWgoKCgoKUgoKCgoKCgpSCppSCgoKCgoIACRSCgoKClLiCgpSmooKCgqaCgoKUpoKClIKCpoKmooKCgpS0goKUgsaCtoaCgoKUgoKCgpSUgoKCAAEQgoKGgoKUlIKCgsaogoySlKaihoKUgpSCgqbIooKCqIKCgoKClIKCgoKChIKCgoLKlIKUgoKsgoKUgqaCgoKCgqaCgoKUgpSCpIKkgpSkgoKkgqSCpIKkgqSCpIKkgqSCpIKkgqSCpIKkgqSCpoKCgpSCgqaCgoKChIKChoKCgpSUgoKCgpSCgoKCpoKCpJSCgoKmpoKCgoKClIKCgoKUgoKAhoKCgraUgqaCgoKUiIKChoKCpoKUpoKCgpSEgoKClIKChIKmgoKCgoKCgoKUgoKClIKCgoKUgoKCgpSUpoKCgoKCgoKGgoKCgpSClIKUgoKCgpSCgoKCmIKCgoKUgoKUlIKmgoKCgoKClIKogpamgpamgpaCgoKCpKSUpoKCgpSUlKSkpKSkpKSkpoKCgoKCgoKmgpqCgqaUgoKCiIKUioKCgpSqpoKCgoKUpoKCqIKUpKiCgoKCloKUgpTagoKCgoKCgpSClIKCgpSUgoKCgoKUlIKClIKClIKUlIKClJQAAhSCgpSCiIKClIKCqoKCgoKCgoKUpoKCgoKCgoKCgpSCgoKCgpSCgoKCgoKUgriUgoKCgoKClIKCgoKClIKCgpSCpoKCgpSCppSCgoKUgoKUgpSCgoKCgoKClIKCpoKUpoKCgoKCgoKGgoKUgoKCgoKClIKClKaCgpSUgoKUgpSCpoKCgoKClJSmgoKCgoKCgoKCgoKCgoKCgoKUppSUgpSClIKClIKUgoKUgoK4goKCgoKCgoKCgoKCgoKCgpSmlJSClKaCgoKClIKUgpSClIKClIKUpoKCgoKmgoKCgqamgoKUgoKmqIKmgqaCpoKqgoKClKaCpoKCgpSmgoKCgqamhKqmpAAKFIKmooKUgqaChIKClIKUgpSkgoKUgqSCtIKUgoKCgoKClJSClIKCgoKClIKUgtiCgoK2goKCtoKCgraCgrYABxaCgqyCqIKCgpSClIKCgri4poKClIKUgoKCpoKYgoKCprimgoKUgpSmgoKCgoKUlKaCgqaCpqKCgoKCgoKmgoKmgoKmtoKUhJSClKaygoKCgoKEpqaigoKUgoKUgoKCgoKUgpSCgtyUprKCpIKClLaCgpS6pKakgoKCgpSkgqSCgpSCtIKClIKCgpS0hpSCgpSmgoKCgoKCgoKClKamgqaCgqyygoKCrrKCgoKmooKCgoKUvoKCrIKqgoKUroKChIKCgqa4lISCgpSCgoKClIKClIKClIKUgpSolIKClJSCpoKmggACEoKCgoKCgoKCgoKCpoKCgpSClKSCgqaCgqakgqSCgpSCgoKClKaCgoKCgoKClKaClLiCgoK4goKCgqaUpIKClIKU6II=", "502-504:1;629-631:2;655-657:3;1492-1494:1;1545-1547:1;1644-1646:1;2050-2052:1;2814-2916:1", "", "132=Invoke/1/1/66;1614=IndexByte/1/3/1,IndexByte/2/3/1,IndexByte/3/3/1;2237=IsUnicodeIdentifierPart/1/1/1;2240=Invoke/1/1/6")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/scanner/unicodeproperties.go", "unicodeproperties.cs", "/gAJFgAiSt4ATJoB", "", "", "136=NewSetFromItems/1/1/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/scanner/utilities.go", "utilities.cs", "AA4cgqaipqKmooKUgpSCgqamgoKCpoKCgoKClIKClIKUpoKCgpSmooKUgoKUgoKUhIKClIKCmpSmgqaigpSCgpS0xqaigpSmgoKClIKCgpSUpoI=")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸbool = variadic<bool>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("scanner", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/scanner")]
public static partial class scanner_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct classSetExpressionType {}
    internal partial struct decimalEscapeValue {}
    internal partial struct groupNameReference {}
    internal partial struct identifierVariant {}
    internal partial struct regExpParser {}
    internal partial struct regularExpressionFlags {}
    public partial struct EscapeSequenceScanningFlags {}
    [GoBoxViews] public partial struct Scanner {}
    public partial struct ScannerState {}
    public partial struct SkipTriviaOptions {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjsnum() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.jsnum_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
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
[GoMethodHost(typeof(scanner_package.Scanner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class scannerᴛScanner;
[GoMethodHost(typeof(scanner_package.regExpParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class scannerᴛregExpParser;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class scannerᴛScanner {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkRegularExpressionFlagAvailability(this ref Scanner s, regularExpressionFlags flag, nint pos, nint size) => scanner_package.checkRegularExpressionFlagAvailability⁔(ref s, flag, pos, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Scanner s) => scanner_package.Reset⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Text(this ref Scanner s) => scanner_package.Text⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind Token(this ref Scanner s) => scanner_package.Token⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.TokenFlags TokenFlags(this ref Scanner s) => scanner_package.TokenFlags⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint TokenFullStart(this ref Scanner s) => scanner_package.TokenFullStart⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint TokenStart(this ref Scanner s) => scanner_package.TokenStart⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint TokenEnd(this ref Scanner s) => scanner_package.TokenEnd⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string TokenText(this ref Scanner s) => scanner_package.TokenText⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string TokenValue(this ref Scanner s) => scanner_package.TokenValue⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static core.TextRange TokenRange(this ref Scanner s) => scanner_package.TokenRange⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ast.CommentDirective> CommentDirectives(this ref Scanner s) => scanner_package.CommentDirectives⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ScannerState Mark(this ref Scanner s) => scanner_package.Mark⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Rewind(this ref Scanner s, ScannerState state) => scanner_package.Rewind⁔(ref s, state);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetPos(this ref Scanner s, nint pos) => scanner_package.ResetPos⁔(ref s, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetTokenState(this ref Scanner s, nint pos) => scanner_package.ResetTokenState⁔(ref s, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetSkipJSDocLeadingAsterisks(this ref Scanner scanner, bool skip) => scanner_package.SetSkipJSDocLeadingAsterisks⁔(ref scanner, skip);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetSkipTrivia(this ref Scanner scanner, bool skip) => scanner_package.SetSkipTrivia⁔(ref scanner, skip);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasUnicodeEscape(this ref Scanner s) => scanner_package.HasUnicodeEscape⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasExtendedUnicodeEscape(this ref Scanner s) => scanner_package.HasExtendedUnicodeEscape⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasPrecedingLineBreak(this ref Scanner s) => scanner_package.HasPrecedingLineBreak⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasPrecedingJSDocComment(this ref Scanner s) => scanner_package.HasPrecedingJSDocComment⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasPrecedingJSDocLeadingAsterisks(this ref Scanner s) => scanner_package.HasPrecedingJSDocLeadingAsterisks⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasPrecedingJSDocWithDeprecatedTag(this ref Scanner s) => scanner_package.HasPrecedingJSDocWithDeprecatedTag⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasPrecedingJSDocWithSeeOrLink(this ref Scanner s) => scanner_package.HasPrecedingJSDocWithSeeOrLink⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanJSDocCommentForTags(this ref Scanner s, @string commentText) => scanner_package.scanJSDocCommentForTags⁔(ref s, commentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetText(this ref Scanner s, @string text) => scanner_package.SetText⁔(ref s, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetOnError(this ref Scanner s, ErrorCallback errorCallback) => scanner_package.SetOnError⁔(ref s, errorCallback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetLanguageVariant(this ref Scanner s, core.LanguageVariant languageVariant) => scanner_package.SetLanguageVariant⁔(ref s, languageVariant);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetScriptTarget(this ref Scanner s, core.ScriptTarget scriptTarget) => scanner_package.SetScriptTarget⁔(ref s, scriptTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.ScriptTarget languageVersion(this ref Scanner s) => scanner_package.languageVersion⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void error(this ref Scanner s, ж<diagnostics.Message> Ꮡdiagnostic) => scanner_package.error⁔(ref s, Ꮡdiagnostic);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void errorAt(this ref Scanner s, ж<diagnostics.Message> Ꮡdiagnostic, nint pos, nint length, params ꓸꓸꓸany argsʗp) => scanner_package.errorAt⁔(ref s, Ꮡdiagnostic, pos, length, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune @char(this ref Scanner s) => scanner_package.char⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune charAt(this ref Scanner s, nint offset) => scanner_package.charAt⁔(ref s, offset);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (rune, nint) charAndSize(this ref Scanner s) => scanner_package.charAndSize⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanASCIIWhile(this ref Scanner s, Func<byte, bool> pred) => scanner_package.scanASCIIWhile⁔(ref s, pred);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind Scan(this ж<Scanner> Ꮡs) => scanner_package.Scan⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void processCommentDirective(this ref Scanner s, nint start, nint end, bool multiline) => scanner_package.processCommentDirective⁔(ref s, start, end, multiline);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanLessThanToken(this ref Scanner s) => scanner_package.ReScanLessThanToken⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanGreaterThanToken(this ref Scanner s) => scanner_package.ReScanGreaterThanToken⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reScanGreaterThanTokenInner(this ref Scanner s) => scanner_package.reScanGreaterThanTokenInner⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanTemplateToken(this ref Scanner s, bool isTaggedTemplate) => scanner_package.ReScanTemplateToken⁔(ref s, isTaggedTemplate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanAsteriskEqualsToken(this ref Scanner s) => scanner_package.ReScanAsteriskEqualsToken⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanSlashToken(this ж<Scanner> Ꮡs, params ꓸꓸꓸbool reportErrorsʗp) => scanner_package.ReScanSlashToken⁔(Ꮡs, reportErrorsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanJsxToken(this ж<Scanner> Ꮡs, bool allowMultilineJsxText) => scanner_package.ReScanJsxToken⁔(Ꮡs, allowMultilineJsxText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanHashToken(this ref Scanner s) => scanner_package.ReScanHashToken⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanQuestionToken(this ref Scanner s) => scanner_package.ReScanQuestionToken⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ScanJsxToken(this ж<Scanner> Ꮡs) => scanner_package.ScanJsxToken⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ScanJsxTokenEx(this ж<Scanner> Ꮡs, bool allowMultilineJsxText) => scanner_package.ScanJsxTokenEx⁔(Ꮡs, allowMultilineJsxText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ScanJsxIdentifier(this ref Scanner s) => scanner_package.ScanJsxIdentifier⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ScanJsxAttributeValue(this ж<Scanner> Ꮡs) => scanner_package.ScanJsxAttributeValue⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ReScanJsxAttributeValue(this ж<Scanner> Ꮡs) => scanner_package.ReScanJsxAttributeValue⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ScanJSDocCommentTextToken(this ref Scanner s, bool inBackticks) => scanner_package.ScanJSDocCommentTextToken⁔(ref s, inBackticks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool CanFollowJSDocAt(this ref Scanner s) => scanner_package.CanFollowJSDocAt⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.Kind ScanJSDocToken(this ref Scanner s) => scanner_package.ScanJSDocToken⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scanIdentifier(this ref Scanner s, nint prefixLength, identifierVariant variant) => scanner_package.scanIdentifier⁔(ref s, prefixLength, variant);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanIdentifierParts(this ref Scanner s, identifierVariant variant) => scanner_package.scanIdentifierParts⁔(ref s, variant);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (rune, bool) scanIdentifierEscape(this ref Scanner s, Func<rune, bool> isValid, bool allowSurrogatePairEscape) => scanner_package.scanIdentifierEscape⁔(ref s, isValid, allowSurrogatePairEscape);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanString(this ref Scanner s, bool jsxAttributeString) => scanner_package.scanString⁔(ref s, jsxAttributeString);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind scanTemplateAndSetTokenValue(this ref Scanner s, bool shouldEmitInvalidEscapeError) => scanner_package.scanTemplateAndSetTokenValue⁔(ref s, shouldEmitInvalidEscapeError);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanEscapeSequence(this ref Scanner s, EscapeSequenceScanningFlags flags) => scanner_package.scanEscapeSequence⁔(ref s, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune scanUnicodeEscape(this ref Scanner s, bool shouldEmitInvalidEscapeError) => scanner_package.scanUnicodeEscape⁔(ref s, shouldEmitInvalidEscapeError);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (rune, bool) scanLowSurrogateEscape(this ref Scanner s, rune high) => scanner_package.scanLowSurrogateEscape⁔(ref s, high);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune peekUnicodeEscape(this ref Scanner s) => scanner_package.peekUnicodeEscape⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind scanNumber(this ref Scanner s) => scanner_package.scanNumber⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanNumberFragment(this ref Scanner s) => scanner_package.scanNumberFragment⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) scanDigits(this ref Scanner s) => scanner_package.scanDigits⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanHexDigits(this ref Scanner s, nint minCount, bool scanAsManyAsPossible, bool canHaveSeparators) => scanner_package.scanHexDigits⁔(ref s, minCount, scanAsManyAsPossible, canHaveSeparators);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanBinaryOrOctalDigits(this ref Scanner s, int32 @base) => scanner_package.scanBinaryOrOctalDigits⁔(ref s, @base);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind scanBigIntSuffix(this ref Scanner s) => scanner_package.scanBigIntSuffix⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanInvalidCharacter(this ref Scanner s) => scanner_package.scanInvalidCharacter⁔(ref s);
}
partial class scannerᴛregExpParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint pos(this ref regExpParser p) => scanner_package.pos⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setPos(this ref regExpParser p, nint v) => scanner_package.setPos⁔(ref p, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void incPos(this ref regExpParser p, nint n) => scanner_package.incPos⁔(ref p, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune @char(this ref regExpParser p) => scanner_package.char⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune charAt(this ref regExpParser p, nint pos) => scanner_package.charAt⁔(ref p, pos);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void error(this ref regExpParser p, ж<diagnostics.Message> Ꮡmsg, nint pos, nint length, params ꓸꓸꓸany argsʗp) => scanner_package.error⁔(ref p, Ꮡmsg, pos, length, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string text(this ref regExpParser p) => scanner_package.text⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanDisjunction(this ref regExpParser p, bool isInGroup) => scanner_package.scanDisjunction⁔(ref p, isInGroup);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanAlternative(this ref regExpParser p, bool isInGroup) => scanner_package.scanAlternative⁔(ref p, isInGroup);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static regularExpressionFlags scanPatternModifiers(this ref regExpParser p, regularExpressionFlags currFlags) => scanner_package.scanPatternModifiers⁔(ref p, currFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanAtomEscape(this ref regExpParser p) => scanner_package.scanAtomEscape⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scanDecimalEscape(this ref regExpParser p) => scanner_package.scanDecimalEscape⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanCharacterEscape(this ref regExpParser p, bool atomEscape) => scanner_package.scanCharacterEscape⁔(ref p, atomEscape);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanGroupName(this ref regExpParser p, bool isReference) => scanner_package.scanGroupName⁔(ref p, isReference);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool namedCapturingGroupsContains(this ref regExpParser p, @string name) => scanner_package.namedCapturingGroupsContains⁔(ref p, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isClassContentExit(this ref regExpParser p, rune ch) => scanner_package.isClassContentExit⁔(ref p, ch);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanClassRanges(this ref regExpParser p) => scanner_package.scanClassRanges⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanClassSetExpression(this ref regExpParser p) => scanner_package.scanClassSetExpression⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanClassSetSubExpression(this ref regExpParser p, classSetExpressionType expressionType) => scanner_package.scanClassSetSubExpression⁔(ref p, expressionType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanClassSetOperand(this ref regExpParser p) => scanner_package.scanClassSetOperand⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanClassStringDisjunctionContents(this ref regExpParser p) => scanner_package.scanClassStringDisjunctionContents⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanClassSetCharacter(this ref regExpParser p) => scanner_package.scanClassSetCharacter⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanClassAtom(this ref regExpParser p) => scanner_package.scanClassAtom⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scanCharacterClassEscape(this ref regExpParser p) => scanner_package.scanCharacterClassEscape⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getSpellingSuggestionForUnicodePropertyName(this ref regExpParser p, @string name) => scanner_package.getSpellingSuggestionForUnicodePropertyName⁔(ref p, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getSpellingSuggestionForUnicodePropertyValue(this ref regExpParser p, @string propertyName, @string value) => scanner_package.getSpellingSuggestionForUnicodePropertyValue⁔(ref p, propertyName, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getSpellingSuggestionForUnicodePropertyNameOrValue(this ref regExpParser p, @string name) => scanner_package.getSpellingSuggestionForUnicodePropertyNameOrValue⁔(ref p, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanWordCharacters(this ref regExpParser p) => scanner_package.scanWordCharacters⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string scanSourceCharacter(this ref regExpParser p) => scanner_package.scanSourceCharacter⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanExpectedChar(this ref regExpParser p, rune ch) => scanner_package.scanExpectedChar⁔(ref p, ch);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanDigits(this ref regExpParser p) => scanner_package.scanDigits⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void run(this ref regExpParser p) => scanner_package.run⁔(ref p);
}
// </MethodForwarders>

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
global using astꓸBindingElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸBindingName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDotDotDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExclamationToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸIdentifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportPhaseModifierSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸImportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸJsxChild = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸKeywordExpressionSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸMemberName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleExportName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNamedImportBindings = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸObjectLiteralElement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸPropertyName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationListNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationNodeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using stringutilꓸComparison = nint;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.jsxtransforms_package;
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
[assembly: GoFieldAccess(typeof(JSXTransformer))]
[assembly: GoFieldAccess(typeof(astꓸJsxChild))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JsxElement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JsxExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JsxNamespacedName))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeVisitor))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.QualifiedName))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.StringLiteral))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.CompilerOptions))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/jsxtransforms/jsx.go", "jsx.cs", "AB9AooKCuKaCgpQADBCCpoKClIKUpoKCpoKmgoKClIKCgoKmgqamsoKCpoKmsoKUgpSUgqSkpKS0tIKkgqSCrKKCgoKUgoKCgqamgqaigpSEgoKmpoKmgqaygoKUpoKCgqaygqaCgoKUgoKCgoL4poKCgoKAgICAggAODIKUkIKClIKCgoCAgICCgoKC1AAcFoKCkIKC3oLWgoKClKaygoKUgqaigoKUgqaygoKUgqaCgoKU1qKCgoKmgoKCgoKUyIKCgoKUgpSClAAJBqKCgoKCgqKCAAgIprjCgoKClIKCgoKCgoKmgoKUgoKUxAAHEoKChNSmgoKUgoaCgoKCgpSUlIKClKaCppSI1oKUpoKClLKCpoKCgoKClKaClKaCgoKmpqKCgpTWooKCAAIQooKCgoKUlgAJCqKClIbChIKUgoKUlIKClKa+goKUgoKGgqaCgoSCloKUloIAGgy4wpSCpqaygoKCgqaCxAAHEoqClIKYmoKCpqaigoKylKaCgpQAChCCkqaCkqbCgoKCgpSmgoKUpoKCgoKCzIKCuIKCgpQACA6UgpSmsoKUgoKCgoLMgoK4goKClAAIDpSClKaigoKUpoaCgpQAAiSCgoSEiIKChoKCqoKCgoK4griElKaigoKUroKCgqaCgoKClIKCrIKCgpSCgqaCgoaUlJSCgqaCpoKCpoKCgqaCgoKmgqaCgpSCuIKClKaCpg==", "223-233:1;240-259:2", "", "48=Factory/2/3/1,NewUniqueNameEx/1/1/1,Factory/3/3/6,FileName/1/1/6,NewStringLiteral/1/1/6;241=Factory/3/3/1,NewNodeList/1/1/1;261=Factory/2/5/2,Factory/3/5/2,Factory/4/5/2,getSortedSpecifiers/1/1/2,NewNodeList/1/1/2,NewNamedImports/1/1/2,NewImportClause/1/1/2,Factory/5/5/3,NewStringLiteral/1/1/3;302=Factory/5/10/1,Factory/6/10/1,NewNodeList/1/3/1,NewBindingPattern/1/1/1,Factory/7/10/4,Factory/8/10/5,NewIdentifier/1/1/5,Factory/9/10/8,Factory/10/10/8,NewStringLiteral/1/1/8,NewNodeList/2/3/8,NewCallExpression/1/1/4;459=AsJsxNamespacedName/1/2/1,Text/1/2/1,AsJsxNamespacedName/2/2/1,Name/1/1/1,Text/2/2/1;640=AsJsxNamespacedName/1/2/1,Text/1/2/1,AsJsxNamespacedName/2/2/1,Name/1/1/1,Text/2/2/1;706=Factory/3/10/1,Factory/4/10/1,NewIdentifier/1/3/1,getCurrentFileNameExpression/1/1/1,NewPropertyAssignment/1/3/1,Factory/5/10/2,Factory/6/10/2,NewIdentifier/2/3/2,Factory/7/10/2,FormatInt/1/2/2,NewNumericLiteral/1/2/2,NewPropertyAssignment/2/3/2,Factory/8/10/3,Factory/9/10/3,NewIdentifier/3/3/3,Factory/10/10/3,FormatInt/2/2/3,NewNumericLiteral/2/2/3,NewPropertyAssignment/3/3/3;768=getImplicitJsxFragmentReference/1/1/1;811=createReactNamespace/1/1/1,Factory/2/2/3,NewIdentifier/1/1/3;876=Factory/2/2/4,NewNodeList/1/1/4;921=Factory/2/2/4,NewNodeList/1/1/4")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.jsxtransforms_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("jsxtransforms", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/transformers/jsxtransforms")]
public static partial class jsxtransforms_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct JSXTransformer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸprinter() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformers() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(jsxtransforms_package.JSXTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsxtransformsᴛJSXTransformer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsxtransformsᴛJSXTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getCurrentFileNameExpression(this ref JSXTransformer tx) => jsxtransforms_package.getCurrentFileNameExpression⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getJsxFactoryCalleePrimitive(this ref JSXTransformer tx, bool isStaticChildren) => jsxtransforms_package.getJsxFactoryCalleePrimitive⁔(ref tx, isStaticChildren);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getJsxFactoryCallee(this ref JSXTransformer tx, bool isStaticChildren) => jsxtransforms_package.getJsxFactoryCallee⁔(ref tx, isStaticChildren);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> getImplicitJsxFragmentReference(this ref JSXTransformer tx) => jsxtransforms_package.getImplicitJsxFragmentReference⁔(ref tx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> getImplicitImportForName(this ref JSXTransformer tx, @string name) => jsxtransforms_package.getImplicitImportForName⁔(ref tx, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setInChild(this ref JSXTransformer tx, bool v) => jsxtransforms_package.setInChild⁔(ref tx, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ж<JSXTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => jsxtransforms_package.visit⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldUseCreateElement(this ref JSXTransformer tx, ж<ast.Node> Ꮡnode) => jsxtransforms_package.shouldUseCreateElement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isAnyPrologueDirective(this ref JSXTransformer tx, ж<ast.Node> Ꮡnode) => jsxtransforms_package.isAnyPrologueDirective⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> insertStatementAfterCustomPrologue(this ж<JSXTransformer> Ꮡtx, slice<ж<ast.Node>> to, ж<ast.Node> Ꮡstatement) => jsxtransforms_package.insertStatementAfterCustomPrologue⁔(Ꮡtx, to, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitSourceFile(this ж<JSXTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡfile) => jsxtransforms_package.visitSourceFile⁔(Ꮡtx, Ꮡfile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitJsxElement(this ж<JSXTransformer> Ꮡtx, ж<ast.JsxElement> Ꮡelement) => jsxtransforms_package.visitJsxElement⁔(Ꮡtx, Ꮡelement);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitJsxSelfClosingElement(this ж<JSXTransformer> Ꮡtx, ж<ast.JsxSelfClosingElement> Ꮡelement) => jsxtransforms_package.visitJsxSelfClosingElement⁔(Ꮡtx, Ꮡelement);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitJsxFragment(this ж<JSXTransformer> Ꮡtx, ж<ast.JsxFragment> Ꮡfragment) => jsxtransforms_package.visitJsxFragment⁔(Ꮡtx, Ꮡfragment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> convertJsxChildrenToChildrenPropObject(this ж<JSXTransformer> Ꮡtx, slice<ж<astꓸJsxChild>> children) => jsxtransforms_package.convertJsxChildrenToChildrenPropObject⁔(Ꮡtx, children);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformJsxChildToExpression(this ж<JSXTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => jsxtransforms_package.transformJsxChildToExpression⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> convertJsxChildrenToChildrenPropAssignment(this ж<JSXTransformer> Ꮡtx, slice<ж<astꓸJsxChild>> children) => jsxtransforms_package.convertJsxChildrenToChildrenPropAssignment⁔(Ꮡtx, children);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getTagName(this ref JSXTransformer tx, ж<ast.Node> Ꮡnode) => jsxtransforms_package.getTagName⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitJsxOpeningLikeElementJSX(this ж<JSXTransformer> Ꮡtx, ж<ast.Node> Ꮡelement, ж<ast.NodeList> Ꮡchildren, core.TextRange location) => jsxtransforms_package.visitJsxOpeningLikeElementJSX⁔(Ꮡtx, Ꮡelement, Ꮡchildren, location);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformJsxAttributesToObjectProps(this ref JSXTransformer tx, slice<ж<ast.Node>> attrs, ж<ast.Node> ᏑchildrenProp) => jsxtransforms_package.transformJsxAttributesToObjectProps⁔(ref tx, attrs, ᏑchildrenProp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformJsxAttributesToExpression(this ref JSXTransformer tx, slice<ж<ast.Node>> attrs, ж<ast.Node> ᏑchildrenProp) => jsxtransforms_package.transformJsxAttributesToExpression⁔(ref tx, attrs, ᏑchildrenProp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<astꓸExpression>>, slice<ж<astꓸObjectLiteralElement>>) combinePropertiesIntoNewExpression(this ref JSXTransformer tx, slice<ж<astꓸExpression>> expressions, slice<ж<astꓸObjectLiteralElement>> props) => jsxtransforms_package.combinePropertiesIntoNewExpression⁔(ref tx, expressions, props);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> transformJsxAttributesToProps(this ref JSXTransformer tx, slice<ж<ast.Node>> attrs, ж<ast.Node> ᏑchildrenProp) => jsxtransforms_package.transformJsxAttributesToProps⁔(ref tx, attrs, ᏑchildrenProp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<ж<ast.Node>> transformJsxSpreadAttributesToProps(this ref JSXTransformer tx, ж<ast.JsxSpreadAttribute> Ꮡnode) => jsxtransforms_package.transformJsxSpreadAttributesToProps⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformJsxAttributeToObjectLiteralElement(this ref JSXTransformer tx, ж<ast.JsxAttribute> Ꮡnode) => jsxtransforms_package.transformJsxAttributeToObjectLiteralElement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getAttributeName(this ref JSXTransformer tx, ж<ast.JsxAttribute> Ꮡnode) => jsxtransforms_package.getAttributeName⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformJsxAttributeInitializer(this ref JSXTransformer tx, ж<ast.Node> Ꮡnode) => jsxtransforms_package.transformJsxAttributeInitializer⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitJsxOpeningLikeElementOrFragmentJSX(this ref JSXTransformer tx, ж<astꓸExpression> ᏑtagName, ж<astꓸExpression> Ꮡobject, ж<ast.Node> ᏑkeyAttr, ж<ast.NodeList> Ꮡchildren, core.TextRange location) => jsxtransforms_package.visitJsxOpeningLikeElementOrFragmentJSX⁔(ref tx, ᏑtagName, Ꮡobject, ᏑkeyAttr, Ꮡchildren, location);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitJsxOpeningFragmentJSX(this ж<JSXTransformer> Ꮡtx, ж<ast.JsxOpeningFragment> Ꮡfragment, ж<ast.NodeList> Ꮡchildren, core.TextRange location) => jsxtransforms_package.visitJsxOpeningFragmentJSX⁔(Ꮡtx, Ꮡfragment, Ꮡchildren, location);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> createReactNamespace(this ref JSXTransformer tx, @string reactNamespace, ж<ast.Node> Ꮡparent) => jsxtransforms_package.createReactNamespace⁔(ref tx, reactNamespace, Ꮡparent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createJsxFactoryExpressionFromEntityName(this ref JSXTransformer tx, ж<ast.Node> Ꮡe, ж<ast.Node> Ꮡparent) => jsxtransforms_package.createJsxFactoryExpressionFromEntityName⁔(ref tx, Ꮡe, Ꮡparent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createJsxPseudoFactoryExpression(this ref JSXTransformer tx, ж<ast.Node> Ꮡparent, ж<ast.Node> Ꮡe, @string target) => jsxtransforms_package.createJsxPseudoFactoryExpression⁔(ref tx, Ꮡparent, Ꮡe, target);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> createJsxFactoryExpression(this ref JSXTransformer tx, ж<ast.Node> Ꮡparent) => jsxtransforms_package.createJsxFactoryExpression⁔(ref tx, Ꮡparent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> createJsxFragmentFactoryExpression(this ref JSXTransformer tx, ж<ast.Node> Ꮡparent) => jsxtransforms_package.createJsxFragmentFactoryExpression⁔(ref tx, Ꮡparent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitJsxOpeningLikeElementCreateElement(this ж<JSXTransformer> Ꮡtx, ж<ast.Node> Ꮡelement, ж<ast.NodeList> Ꮡchildren, core.TextRange location) => jsxtransforms_package.visitJsxOpeningLikeElementCreateElement⁔(Ꮡtx, Ꮡelement, Ꮡchildren, location);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitJsxOpeningFragmentCreateElement(this ж<JSXTransformer> Ꮡtx, ж<ast.JsxOpeningFragment> Ꮡfragment, ж<ast.NodeList> Ꮡchildren, core.TextRange location) => jsxtransforms_package.visitJsxOpeningFragmentCreateElement⁔(Ꮡtx, Ꮡfragment, Ꮡchildren, location);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitJsxText(this ref JSXTransformer tx, ж<ast.JsxText> Ꮡtext) => jsxtransforms_package.visitJsxText⁔(ref tx, Ꮡtext);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitJsxExpression(this ref JSXTransformer tx, ж<ast.JsxExpression> Ꮡexpression) => jsxtransforms_package.visitJsxExpression⁔(ref tx, Ꮡexpression);
}
// </MethodForwarders>

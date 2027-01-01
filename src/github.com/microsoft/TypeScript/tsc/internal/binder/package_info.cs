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
global using astꓸBinaryOperatorToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸCaseClausesList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸClassLikeDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸFlowLabel = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FlowNode;
global using astꓸForInitializer = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸIdentifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.binder_package;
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
[assembly: GoImplement<referenceResolver, ReferenceResolver>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ActiveLabel))]
[assembly: GoFieldAccess(typeof(Binder))]
[assembly: GoFieldAccess(typeof(astꓸBinaryOperatorToken))]
[assembly: GoFieldAccess(typeof(astꓸCaseClausesList))]
[assembly: GoFieldAccess(typeof(astꓸDeclaration))]
[assembly: GoFieldAccess(typeof(astꓸElementList))]
[assembly: GoFieldAccess(typeof(astꓸExpression))]
[assembly: GoFieldAccess(typeof(astꓸFlowLabel))]
[assembly: GoFieldAccess(typeof(astꓸForInitializer))]
[assembly: GoFieldAccess(typeof(astꓸIdentifierNode))]
[assembly: GoFieldAccess(typeof(astꓸStatementList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BinaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BindingElement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BodyBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.CaseBlock))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.CaseOrDefaultClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.CatchClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ClassStaticBlockDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ConditionalExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ConditionalTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ConstructorDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.DeclarationBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ElementAccessExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportAssignment))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportableBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FlowList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FlowNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FlowNodeBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ForInOrOfStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ForStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.HeritageClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Identifier))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.IfStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.InferTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.KeywordExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.LocalsContainerBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.MetaProperty))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ParameterDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.PostfixUnaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.PrefixUnaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.QualifiedName))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.SourceFile))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.SwitchStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Symbol))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TryStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.CompilerOptions))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/binder/binder.go", "binder.cs", "AE24AYKUhoK4lIKSyIKmooKmooKCgoKCgoKCpoKCgoKCAAIWgqaigoSClLS0tIKCAAEygoKCgoKUhIKChoKCioKClJSCgoKUgoiCgoKcgoKCuIKClIKClJSExIKCgpSCgpSUgpSCgqaKgpS4goKCgpSqooKUgoKCgoKUgoKmlISChJSUgpSChIKUgoKUlJSUpKSkpKSkpqKCgpSCgpSmgqaigoKCgpQAASKCgpaCgpSCgoKUpoKClKaCgpSmgpSkpKSkqqSmgoKCpoKCgoKmgqaCpoKmsoKUgoKUlIKUgpSCpoKCgoKClKaCgqaCgoKmgoKCgqaigpS2gqaEgpS4soKWgoKClJSClJSmooKUgpSmsoIAAiyUgrSClLSCxrS0gsaUtLS0tLS0tLS0tLS0tLS0grS0tLS0tLS0tLS0tLS0tLSUtLSCxraCxrS0tLS0tLS0tL6CgoKCgoKUlIKUlIKClKaCgoKCpoKCgoKChIKiuIKmsoKCgpSClIKUgoKChJKCgoLKgoKEioKUgtyCgoKCpqKClJS0tLTYooK4ooKEgoSCgriigoSYgoKEyoKmgqamgpS4ooKUtIKCxqqigpSCgoKClKaGgriCgpSCgoKmpqKClLSCgpS0AAAUgoKCpIKmooKUgpSClLiOgoKCgoKmgoKCgoKUpqKCgoKCuILugoKCgr6igoKCgoLcgoKCgpSCgoKWgoLcopSkpKaigoKCuKKClIqUpoKCxoKCxqaigpSChJSCgoKUlIS4soKUyoKClMamgoKUuKKCgpS0AAMWtOqigoaUgoKUmIKCgriigpSCpoKCgpSClKaCgoKUpoKktIKClLTIooKCgpSmuKKClIKCgqaUgoK2pqKCgqaClKykhIKClIKCgoKSgqSC2qKEgtqGgpSClKiihqaCgoKCprimooS4hIKUgpSmooKGuKaCgrikgoa4qqakgoK4hKakgoK4ooKClKaihriEgpSClKy4goIAACSCgoKGlIKClIKUgoKCgoKCgoKCjIKCgoKqgpSUgoKCgoKChIKCgoKCgpSmgpSClIKCgoKmgpSCgoKCgoKClJSCgoKEgpSUlJSGgoKmgoKmgpSCgqaCgoKCgoKCgoKCgoKUuLKGlIKClIKUgoKmgoK4lLS0tLS0tLS0tLS0tLS0tLS0hoKClLS0tLS0tLSCgrS0tLSCtLSmoqaCgriigriigriigoKmgoLKooKCgoKUpqKCgoKCgoKmooKCgriigoKCgoKCpoKmopSCgpTYgpS0tPiC6qKClLiygoKCgoKCgoKCgqaygoKCgoKCgoKCgqaygoKMgoKClIKCgoKCgoKCgoKCgoKmsoKCjIKClIKCgoKClIKCgpSCgqaygoKCgoKCgoKCgoKmsoKClIKCprKCgqayprKmsoKCgoKCpriCgoKmpoKCgoK4voKCgoKCgoKUgoKCgoSIgoKCgpSCggAAHoKSgoKEmIKogqqClLi4soKCgoKCgoKCgoaClIKCprKCgoKCgoKCgpSClIKCgpSCgoKCgoKCyrKCgoKCgpSmsoKCpqaCgsqygoL+goKElIKCpqKCgoKCgoKClIKCyqKCgoK4soKCgoKCgoKUgoKCgoKUprKCgoKCgoKCgoKClJSUpoKCgpSCgoKUgoKCgoLusoKCgpSUgoKCgoKClLiigoKCuLKCgoKCgoKCgoKCgoKCgoKCgpSUpqKCgriigpS0tIKCpriigpS4ooKCgoKCgpSUlLgAAxiCgpSCgpSCgoK4ooKCgriilIK0grSCgrSmsoKCmoKCgoKUgoK4goKCyqKClLisgoKCgqaigoKCgoKCqKKClIKCgpSCgoKmooKCuKKUtLS02KKmgoKUprKCgoKUloKClIK4soKKAAMaoqakpKSkgpSkpKSkpKSClLakgpS2pqKUpKSkpKSkpqKClIKUtqailKSkgqaCpqaigoKCpoKCpqaClKSCgqikpKSmopSkgpSk1qaipqKmspKsoraCtqKCgpSmooKmgoKCgpSCgoK4pqKUpKSkpqKClKaCpoI=", "121-129:1;909-911:1;1228-1231:1;2106-2108:1", "", "844=Has/1/1/4;1572=HasSyntacticModifier/1/1/1,isGeneratorFunctionExpression/1/1/2,GetImmediatelyInvokedFunctionExpression/1/1/3;2310=Text/1/1/2;2747=isAssignmentDeclaration/1/2/1,isAssignmentDeclaration/2/2/1,isEffectiveModuleDeclaration/1/1/2;2865=IsEntityNameExpression/1/1/1,isNarrowableReference/1/1/1;2869=IsAssignmentOperator/1/1/1,IsLeftHandSideExpression/1/1/1;2900=isNarrowingTypeOfOperands/1/2/1,isNarrowingTypeOfOperands/2/2/1,IsBooleanLiteral/1/2/2,isNarrowingExpression/1/2/2,IsBooleanLiteral/2/2/2,isNarrowingExpression/2/2/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/binder/nameresolver.go", "nameresolver.cs", "AB4ysoKCgoKCgoKCgoKChpSGgpSGhIKCgoKCgo6GAAEQhIKCiqqGlIKUpoK0gpTEgpSCgpSChoKCgoKUAAEagoKmgoKClPqCgpSCgoKCpsaCgoKE6oKChIKUiIKUlJSCgoKC2IKCgoKCgpQABRiChIKCgpTIgoK2goKUgoKCggAEGIIAARqCtoKEgsiChILIgoKCgsiCgraClIq6goKmgpSCgoK4goKUgoKmgrimwoKCjIKCgpSCgoKmpqaigqaylKSkgpSkgpSClIKUyKKCuqKCqKaCgpaCgoKCuKaChJSmooKUgoKCpqaipqKGmIKWgpSmgoKCgoK4pqKUpqQ=", "", "", "53=AsModuleDeclaration/1/2/1,AsModuleDeclaration/2/2/2;63=Type/1/1/2;69=Type/1/1/2,FindAncestor/1/1/2;234=Name/1/1/1,IsBindingPattern/1/1/1;242=Name/1/1/1,IsBindingPattern/1/1/1;433=IsFunctionLikeDeclaration/1/1/1,IsStatic/1/1/1,Name/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/binder/referenceresolver.go", "referenceresolver.cs", "AB06AAcQgtyCgoKmpoKCgpSUpqKCgpSUpqKCgpSUpqKCgqaCgqaCtoLKtoKCgqaCgpSkgpSCtIK0pqaipqKCgpSClJSmuoKAgoiCgpSUgoKCgoSCgpSUlsimgoaCuKaCgpSmgoKCgoIAASbYpoKCgoK4pqSChJSClA==", "180-182:1")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.binder_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using ꓸꓸꓸany = variadic<any>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("binder", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/binder")]
public static partial class binder_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct referenceResolver {}
    public partial interface ReferenceResolver {}
    public partial struct ActiveLabel {}
    [GoBoxViews] public partial struct Binder {}
    public partial struct ContainerFlags {}
    public partial struct ExpandoAssignmentInfo {}
    public partial struct NameResolver {}
    public partial struct ReferenceResolverHooks {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(binder_package.ActiveLabel)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class binderᴛActiveLabel;
[GoMethodHost(typeof(binder_package.Binder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class binderᴛBinder;
[GoMethodHost(typeof(binder_package.NameResolver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class binderᴛNameResolver;
[GoMethodHost(typeof(binder_package.referenceResolver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class binderᴛreferenceResolver;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class binderᴛActiveLabel {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.FlowNode> BreakTarget(this ref ActiveLabel label) => binder_package.BreakTarget⁔(ref label);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.FlowNode> ContinueTarget(this ref ActiveLabel label) => binder_package.ContinueTarget⁔(ref label);
}
partial class binderᴛBinder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> newSymbol(this ref Binder b, ast.SymbolFlags flags, @string name) => binder_package.newSymbol⁔(ref b, flags, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> declareSymbol(this ref Binder b, ast.SymbolTable symbolTable, ж<ast.Symbol> Ꮡparent, ж<ast.Node> Ꮡnode, ast.SymbolFlags includes, ast.SymbolFlags excludes) => binder_package.declareSymbol⁔(ref b, symbolTable, Ꮡparent, Ꮡnode, includes, excludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> declareSymbolEx(this ref Binder b, ast.SymbolTable symbolTable, ж<ast.Symbol> Ꮡparent, ж<ast.Node> Ꮡnode, ast.SymbolFlags includes, ast.SymbolFlags excludes, bool isReplaceableByMethod, bool isComputedName) => binder_package.declareSymbolEx⁔(ref b, symbolTable, Ꮡparent, Ꮡnode, includes, excludes, isReplaceableByMethod, isComputedName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getDeclarationName(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.getDeclarationName⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getDisplayName(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.getDisplayName⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> declareModuleMember(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, ast.SymbolFlags symbolExcludes) => binder_package.declareModuleMember⁔(ref b, Ꮡnode, symbolFlags, symbolExcludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> declareClassMember(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, ast.SymbolFlags symbolExcludes) => binder_package.declareClassMember⁔(ref b, Ꮡnode, symbolFlags, symbolExcludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> declareSourceFileMember(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, ast.SymbolFlags symbolExcludes) => binder_package.declareSourceFileMember⁔(ref b, Ꮡnode, symbolFlags, symbolExcludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> declareSymbolAndAddToSymbolTable(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, ast.SymbolFlags symbolExcludes) => binder_package.declareSymbolAndAddToSymbolTable⁔(ref b, Ꮡnode, symbolFlags, symbolExcludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> newFlowNode(this ref Binder b, ast.FlowFlags flags) => binder_package.newFlowNode⁔(ref b, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> newFlowNodeEx(this ref Binder b, ast.FlowFlags flags, ж<ast.Node> Ꮡnode, ж<ast.FlowNode> Ꮡantecedent) => binder_package.newFlowNodeEx⁔(ref b, flags, Ꮡnode, Ꮡantecedent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸFlowLabel> createLoopLabel(this ref Binder b) => binder_package.createLoopLabel⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸFlowLabel> createBranchLabel(this ref Binder b) => binder_package.createBranchLabel⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> createReduceLabel(this ref Binder b, ж<astꓸFlowLabel> Ꮡtarget, ж<ast.FlowList> Ꮡantecedents, ж<ast.FlowNode> Ꮡantecedent) => binder_package.createReduceLabel⁔(ref b, Ꮡtarget, Ꮡantecedents, Ꮡantecedent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> createFlowCondition(this ref Binder b, ast.FlowFlags flags, ж<ast.FlowNode> Ꮡantecedent, ж<ast.Node> Ꮡexpression) => binder_package.createFlowCondition⁔(ref b, flags, Ꮡantecedent, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> createFlowMutation(this ref Binder b, ast.FlowFlags flags, ж<ast.FlowNode> Ꮡantecedent, ж<ast.Node> Ꮡnode) => binder_package.createFlowMutation⁔(ref b, flags, Ꮡantecedent, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> createFlowSwitchClause(this ref Binder b, ж<ast.FlowNode> Ꮡantecedent, ж<ast.Node> ᏑswitchStatement, nint clauseStart, nint clauseEnd) => binder_package.createFlowSwitchClause⁔(ref b, Ꮡantecedent, ᏑswitchStatement, clauseStart, clauseEnd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> createFlowCall(this ref Binder b, ж<ast.FlowNode> Ꮡantecedent, ж<ast.Node> Ꮡnode) => binder_package.createFlowCall⁔(ref b, Ꮡantecedent, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowList> newFlowList(this ref Binder b, ж<ast.FlowNode> Ꮡhead, ж<ast.FlowList> Ꮡtail) => binder_package.newFlowList⁔(ref b, Ꮡhead, Ꮡtail);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowList> combineFlowLists(this ref Binder b, ж<ast.FlowList> Ꮡhead, ж<ast.FlowList> Ꮡtail) => binder_package.combineFlowLists⁔(ref b, Ꮡhead, Ꮡtail);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> newSingleDeclaration(this ref Binder b, ж<ast.Node> Ꮡdeclaration) => binder_package.newSingleDeclaration⁔(ref b, Ꮡdeclaration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addAntecedent(this ref Binder b, ж<astꓸFlowLabel> Ꮡlabel, ж<ast.FlowNode> Ꮡantecedent) => binder_package.addAntecedent⁔(ref b, Ꮡlabel, Ꮡantecedent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.FlowNode> finishFlowLabel(this ref Binder b, ж<astꓸFlowLabel> Ꮡlabel) => binder_package.finishFlowLabel⁔(ref b, Ꮡlabel);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool bind(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bind⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindPropertyWorker(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindPropertyWorker⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindSourceFileIfExternalModule(this ref Binder b) => binder_package.bindSourceFileIfExternalModule⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindSourceFileAsExternalModule(this ref Binder b) => binder_package.bindSourceFileAsExternalModule⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindModuleDeclaration(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindModuleDeclaration⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.ModuleInstanceState declareModuleSymbol(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.declareModuleSymbol⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindNamespaceExportDeclaration(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindNamespaceExportDeclaration⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindImportClause(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindImportClause⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindExportDeclaration(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindExportDeclaration⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindExportAssignment(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindExportAssignment⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindJsxAttributes(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindJsxAttributes⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindJsxAttribute(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, ast.SymbolFlags symbolExcludes) => binder_package.bindJsxAttribute⁔(ref b, Ꮡnode, symbolFlags, symbolExcludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setExportContextFlag(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.setExportContextFlag⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasExportDeclarations(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.hasExportDeclarations⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindFunctionExpression(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindFunctionExpression⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindCallExpression(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindCallExpression⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool setCommonJSModuleIndicator(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.setCommonJSModuleIndicator⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindClassLikeDeclaration(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindClassLikeDeclaration⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindPropertyOrMethodOrAccessor(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, ast.SymbolFlags symbolExcludes) => binder_package.bindPropertyOrMethodOrAccessor⁔(ref b, Ꮡnode, symbolFlags, symbolExcludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindFunctionOrConstructorType(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindFunctionOrConstructorType⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addLateBoundAssignmentDeclarationToSymbol(this ref Binder b, ж<ast.Node> Ꮡnode, ж<ast.Symbol> Ꮡsymbol) => binder_package.addLateBoundAssignmentDeclarationToSymbol⁔(ref b, Ꮡnode, Ꮡsymbol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindModuleExportsAssignment(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindModuleExportsAssignment⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindExpandoPropertyAssignment(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindExpandoPropertyAssignment⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindDeferredExpandoAssignments(this ref Binder b) => binder_package.bindDeferredExpandoAssignments⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindCommonJSTypeExports(this ref Binder b, ж<ast.Symbol> ᏑmoduleSymbol) => binder_package.bindCommonJSTypeExports⁔(ref b, ᏑmoduleSymbol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindDeferredExpandoAssignment(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindDeferredExpandoAssignment⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindExportsOrObjectDefineProperty(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindExportsOrObjectDefineProperty⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindThisPropertyAssignment(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindThisPropertyAssignment⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ast.Symbol> classSymbol, ast.SymbolTable symbolTable) getThisClassAndSymbolTable(this ref Binder b) => binder_package.getThisClassAndSymbolTable⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindEnumDeclaration(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindEnumDeclaration⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindVariableDeclarationOrBindingElement(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindVariableDeclarationOrBindingElement⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindParameter(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindParameter⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindFunctionDeclaration(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindFunctionDeclaration⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getInferTypeContainer(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.getInferTypeContainer⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindAnonymousDeclaration(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, @string name) => binder_package.bindAnonymousDeclaration⁔(ref b, Ꮡnode, symbolFlags, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindBlockScopedDeclaration(this ref Binder b, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags, ast.SymbolFlags symbolExcludes) => binder_package.bindBlockScopedDeclaration⁔(ref b, Ꮡnode, symbolFlags, symbolExcludes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindTypeParameter(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindTypeParameter⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> lookupEntity(this ref Binder b, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => binder_package.lookupEntity⁔(ref b, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> lookupName(this ref Binder b, @string name, ж<ast.Node> Ꮡcontainer) => binder_package.lookupName⁔(ref b, name, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkContextualIdentifier(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkContextualIdentifier⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkPrivateIdentifier(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkPrivateIdentifier⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> getStrictModeIdentifierMessage(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.getStrictModeIdentifierMessage⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModeFunctionName(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModeFunctionName⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> getStrictModeBlockScopeFunctionDeclarationMessage(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.getStrictModeBlockScopeFunctionDeclarationMessage⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModeBinaryExpression(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModeBinaryExpression⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModeCatchClause(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModeCatchClause⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModeDeleteExpression(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModeDeleteExpression⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModePostfixUnaryExpression(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModePostfixUnaryExpression⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModePrefixUnaryExpression(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModePrefixUnaryExpression⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModeWithStatement(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModeWithStatement⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModeLabeledStatement(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.checkStrictModeLabeledStatement⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkStrictModeEvalOrArguments(this ref Binder b, ж<ast.Node> ᏑcontextNode, ж<ast.Node> Ꮡname) => binder_package.checkStrictModeEvalOrArguments⁔(ref b, ᏑcontextNode, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> getStrictModeEvalOrArgumentsMessage(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.getStrictModeEvalOrArgumentsMessage⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindContainer(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode, ContainerFlags containerFlags) => binder_package.bindContainer⁔(Ꮡb, Ꮡnode, containerFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void declareCommonJSVariable(this ref Binder b, @string name) => binder_package.declareCommonJSVariable⁔(ref b, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindChildren(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindChildren⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindEachChild(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindEachChild⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindEach(this ж<Binder> Ꮡb, slice<ж<ast.Node>> nodes) => binder_package.bindEach⁔(Ꮡb, nodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindNodeList(this ж<Binder> Ꮡb, ж<ast.NodeList> ᏑnodeList) => binder_package.bindNodeList⁔(Ꮡb, ᏑnodeList);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindModifiers(this ж<Binder> Ꮡb, ж<ast.ModifierList> Ꮡmodifiers) => binder_package.bindModifiers⁔(Ꮡb, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindEachStatementFunctionsFirst(this ж<Binder> Ꮡb, ж<ast.NodeList> Ꮡstatements) => binder_package.bindEachStatementFunctionsFirst⁔(Ꮡb, Ꮡstatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸFlowLabel> setContinueTarget(this ref Binder b, ж<ast.Node> Ꮡnode, ж<astꓸFlowLabel> Ꮡtarget) => binder_package.setContinueTarget⁔(ref b, Ꮡnode, Ꮡtarget);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void doWithConditionalBranches(this ж<Binder> Ꮡb, Func<ж<Binder>, ж<ast.Node>, bool> action, ж<ast.Node> Ꮡvalue, ж<astꓸFlowLabel> ᏑtrueTarget, ж<astꓸFlowLabel> ᏑfalseTarget) => binder_package.doWithConditionalBranches⁔(Ꮡb, action, Ꮡvalue, ᏑtrueTarget, ᏑfalseTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindCondition(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode, ж<astꓸFlowLabel> ᏑtrueTarget, ж<astꓸFlowLabel> ᏑfalseTarget) => binder_package.bindCondition⁔(Ꮡb, Ꮡnode, ᏑtrueTarget, ᏑfalseTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindIterativeStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode, ж<astꓸFlowLabel> ᏑbreakTarget, ж<astꓸFlowLabel> ᏑcontinueTarget) => binder_package.bindIterativeStatement⁔(Ꮡb, Ꮡnode, ᏑbreakTarget, ᏑcontinueTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindAssignmentTargetFlow(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindAssignmentTargetFlow⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindDestructuringTargetFlow(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindDestructuringTargetFlow⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindWhileStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindWhileStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindDoStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindDoStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindForStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindForStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindForInOrForOfStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindForInOrForOfStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindIfStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindIfStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindReturnStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindReturnStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindThrowStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindThrowStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void bindBreakStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindBreakStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void bindContinueStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindContinueStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void bindBreakOrContinueStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡlabel, ж<ast.FlowNode> ᏑcurrentTarget, Func<ж<ActiveLabel>, ж<ast.FlowNode>> getTarget) => binder_package.bindBreakOrContinueStatement⁔(Ꮡb, Ꮡlabel, ᏑcurrentTarget, getTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ActiveLabel> findActiveLabel(this ref Binder b, @string name) => binder_package.findActiveLabel⁔(ref b, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindBreakOrContinueFlow(this ref Binder b, ж<astꓸFlowLabel> ᏑflowLabel) => binder_package.bindBreakOrContinueFlow⁔(ref b, ᏑflowLabel);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindTryStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindTryStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindSwitchStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindSwitchStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindCaseBlock(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindCaseBlock⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindCaseOrDefaultClause(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindCaseOrDefaultClause⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindExpressionStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindExpressionStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void maybeBindExpressionFlowIfCall(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.maybeBindExpressionFlowIfCall⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindLabeledStatement(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindLabeledStatement⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindPrefixUnaryExpressionFlow(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindPrefixUnaryExpressionFlow⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindPostfixUnaryExpressionFlow(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindPostfixUnaryExpressionFlow⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindDestructuringAssignmentFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindDestructuringAssignmentFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindBinaryExpressionFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindBinaryExpressionFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindLogicalLikeExpression(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode, ж<astꓸFlowLabel> ᏑtrueTarget, ж<astꓸFlowLabel> ᏑfalseTarget) => binder_package.bindLogicalLikeExpression⁔(Ꮡb, Ꮡnode, ᏑtrueTarget, ᏑfalseTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindDeleteExpressionFlow(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindDeleteExpressionFlow⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindConditionalExpressionFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindConditionalExpressionFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindVariableDeclarationFlow(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindVariableDeclarationFlow⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindInitializedVariableFlow(this ref Binder b, ж<ast.Node> Ꮡnode) => binder_package.bindInitializedVariableFlow⁔(ref b, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindAccessExpressionFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindAccessExpressionFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindOptionalChainFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindOptionalChainFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindOptionalChain(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode, ж<astꓸFlowLabel> ᏑtrueTarget, ж<astꓸFlowLabel> ᏑfalseTarget) => binder_package.bindOptionalChain⁔(Ꮡb, Ꮡnode, ᏑtrueTarget, ᏑfalseTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindOptionalExpression(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode, ж<astꓸFlowLabel> ᏑtrueTarget, ж<astꓸFlowLabel> ᏑfalseTarget) => binder_package.bindOptionalExpression⁔(Ꮡb, Ꮡnode, ᏑtrueTarget, ᏑfalseTarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool bindOptionalChainRest(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindOptionalChainRest⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindCallExpressionFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindCallExpressionFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindNonNullExpressionFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindNonNullExpressionFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindBindingElementFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindBindingElementFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindParameterFlow(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindParameterFlow⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bindInitializer(this ж<Binder> Ꮡb, ж<ast.Node> Ꮡnode) => binder_package.bindInitializer⁔(Ꮡb, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addToContainerChain(this ref Binder b, ж<ast.Node> Ꮡnext) => binder_package.addToContainerChain⁔(ref b, Ꮡnext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addDeclarationToSymbol(this ref Binder b, ж<ast.Symbol> Ꮡsymbol, ж<ast.Node> Ꮡnode, ast.SymbolFlags symbolFlags) => binder_package.addDeclarationToSymbol⁔(ref b, Ꮡsymbol, Ꮡnode, symbolFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void errorOnNode(this ref Binder b, ж<ast.Node> Ꮡnode, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => binder_package.errorOnNode⁔(ref b, Ꮡnode, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void errorOnFirstToken(this ref Binder b, ж<ast.Node> Ꮡnode, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => binder_package.errorOnFirstToken⁔(ref b, Ꮡnode, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> createDiagnosticForNode(this ref Binder b, ж<ast.Node> Ꮡnode, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => binder_package.createDiagnosticForNode⁔(ref b, Ꮡnode, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addDiagnostic(this ref Binder b, ж<ast.Diagnostic> Ꮡdiagnostic) => binder_package.addDiagnostic⁔(ref b, Ꮡdiagnostic);
}
partial class binderᴛNameResolver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.Symbol> Resolve(this ж<NameResolver> Ꮡr, ж<ast.Node> Ꮡlocation, @string name, ast.SymbolFlags meaning, ж<diagnostics.Message> ᏑnameNotFoundMessage, bool isUse, bool excludeGlobals) => binder_package.Resolve⁔(Ꮡr, Ꮡlocation, name, meaning, ᏑnameNotFoundMessage, isUse, excludeGlobals);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool useOuterVariableScopeInParameter(this ж<NameResolver> Ꮡr, ж<ast.Symbol> Ꮡresult, ж<ast.Node> Ꮡlocation, ж<ast.Node> ᏑlastLocation) => binder_package.useOuterVariableScopeInParameter⁔(Ꮡr, Ꮡresult, Ꮡlocation, ᏑlastLocation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool requiresScopeChange(this ж<NameResolver> Ꮡr, ж<ast.Node> Ꮡnode) => binder_package.requiresScopeChange⁔(Ꮡr, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool requiresScopeChangeWorker(this ж<NameResolver> Ꮡr, ж<ast.Node> Ꮡnode) => binder_package.requiresScopeChangeWorker⁔(Ꮡr, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void error(this ref NameResolver r, ж<ast.Node> Ꮡlocation, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => binder_package.error⁔(ref r, Ꮡlocation, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> getSymbolOfDeclaration(this ref NameResolver r, ж<ast.Node> Ꮡnode) => binder_package.getSymbolOfDeclaration⁔(ref r, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> lookup(this ref NameResolver r, ast.SymbolTable symbols, @string name, ast.SymbolFlags meaning) => binder_package.lookup⁔(ref r, symbols, name, meaning);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Symbol> argumentsSymbol(this ref NameResolver r) => binder_package.argumentsSymbol⁔(ref r);
}
partial class binderᴛreferenceResolver {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> getResolvedSymbol(this ref referenceResolver r, ж<ast.Node> Ꮡnode) => binder_package.getResolvedSymbol⁔(ref r, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> getMergedSymbol(this ref referenceResolver r, ж<ast.Symbol> Ꮡsymbol) => binder_package.getMergedSymbol⁔(ref r, Ꮡsymbol);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> getParentOfSymbol(this ref referenceResolver r, ж<ast.Symbol> Ꮡsymbol) => binder_package.getParentOfSymbol⁔(ref r, Ꮡsymbol);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> getSymbolOfDeclaration(this ref referenceResolver r, ж<astꓸDeclaration> Ꮡdeclaration) => binder_package.getSymbolOfDeclaration⁔(ref r, Ꮡdeclaration);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> getReferencedValueSymbol(this ref referenceResolver r, ж<astꓸIdentifierNode> Ꮡreference, bool startInDeclarationContainer) => binder_package.getReferencedValueSymbol⁔(ref r, Ꮡreference, startInDeclarationContainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isTypeOnlyAliasDeclaration(this ref referenceResolver r, ж<ast.Symbol> Ꮡsymbol) => binder_package.isTypeOnlyAliasDeclaration⁔(ref r, Ꮡsymbol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸDeclaration> getDeclarationOfAliasSymbol(this ref referenceResolver r, ж<ast.Symbol> Ꮡsymbol) => binder_package.getDeclarationOfAliasSymbol⁔(ref r, Ꮡsymbol);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Symbol> getExportSymbolOfValueSymbolIfExported(this ref referenceResolver r, ж<ast.Symbol> Ꮡsymbol) => binder_package.getExportSymbolOfValueSymbolIfExported⁔(ref r, Ꮡsymbol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> GetReferencedExportContainer(this ж<referenceResolver> Ꮡr, ж<astꓸIdentifierNode> Ꮡnode, bool prefixLocals) => binder_package.GetReferencedExportContainer⁔(Ꮡr, Ꮡnode, prefixLocals);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸDeclaration> GetReferencedImportDeclaration(this ref referenceResolver r, ж<astꓸIdentifierNode> Ꮡnode) => binder_package.GetReferencedImportDeclaration⁔(ref r, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸDeclaration> GetReferencedValueDeclaration(this ref referenceResolver r, ж<astꓸIdentifierNode> Ꮡnode) => binder_package.GetReferencedValueDeclaration⁔(ref r, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸDeclaration>> GetReferencedValueDeclarations(this ref referenceResolver r, ж<astꓸIdentifierNode> Ꮡnode) => binder_package.GetReferencedValueDeclarations⁔(ref r, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string GetElementAccessExpressionName(this ref referenceResolver r, ж<ast.ElementAccessExpression> Ꮡexpression) => binder_package.GetElementAccessExpressionName⁔(ref r, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸDeclaration> GetReferencedMemberValueDeclaration(this ref referenceResolver r, ж<ast.Node> Ꮡnode) => binder_package.GetReferencedMemberValueDeclaration⁔(ref r, Ꮡnode);
}
// </MethodForwarders>

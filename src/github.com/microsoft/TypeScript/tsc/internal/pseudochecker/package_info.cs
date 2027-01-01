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
global using astꓸAccessorDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclarationName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.pseudochecker_package;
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
[assembly: GoImplement<PseudoGetAccessor, pseudoObjectElementData>(Pointer = true)]
[assembly: GoImplement<PseudoObjectMethod, pseudoObjectElementData>(Pointer = true)]
[assembly: GoImplement<PseudoPropertyAssignment, pseudoObjectElementData>(Pointer = true)]
[assembly: GoImplement<PseudoSetAccessor, pseudoObjectElementData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeBase, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeDirect, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeInferred, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeLiteral, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeMaybeConstLocation, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeNoResult, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeObjectLiteral, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeSingleCallSignature, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeTuple, pseudoTypeData>(Pointer = true)]
[assembly: GoImplement<PseudoTypeUnion, pseudoTypeData>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(PseudoObjectElement))]
[assembly: GoFieldAccess(typeof(PseudoType))]
[assembly: GoFieldAccess(typeof(PseudoTypeDefault))]
[assembly: GoFieldAccess(typeof(PseudoTypeDirect))]
[assembly: GoFieldAccess(typeof(PseudoTypeInferred))]
[assembly: GoFieldAccess(typeof(PseudoTypeMaybeConstLocation))]
[assembly: GoFieldAccess(typeof(PseudoTypeUnion))]
[assembly: GoFieldAccess(typeof(astꓸDeclarationName))]
[assembly: GoFieldAccess(typeof(astꓸElementList))]
[assembly: GoFieldAccess(typeof(astꓸExpression))]
[assembly: GoFieldAccess(typeof(astꓸParameterList))]
[assembly: GoFieldAccess(typeof(astꓸTokenNode))]
[assembly: GoFieldAccess(typeof(astꓸTypeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.DeclarationBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionLikeBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.IntersectionTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ParameterDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Symbol))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.UnionTypeNode))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/pseudochecker/checker.go", "checker.cs", "AAkmgg==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/pseudochecker/lookup.go", "lookup.cs", "AAoWopSqpILIgqaCpqKUpKSkpKSkpJbIyKSCyKKCgpSCgoKCgrqoooKCmKaigoKUgoKEgpSCgoSUuqaigoKUgoKEgpSCgrqmooKCgpSCgoKCgpS0lKaCgoKUgpSmooKWgpSCgpSCgpSmgqiigoSCgqaClKaigoKCgqaCgpKCgpSClIKUpqaCgoKCgoKUgqamqKKUpqiCxqSkxMSCxqSkpoKUpKSkpKSkpKaigpaClIKClIKC3gAKFP6CgtioopaIgt4ABxKGgoLerKKClIKCgoKUgoKUgoKUgoKUgoKCuKaigpSCloKClK6igpSCgqaogpikqqSupqKCgpSCgpSClIKmgoKUpqKClIKCggAGEKKClIKUgoKUpqKmooKUlqikpKSkpKTKooKUgoKUhIKUgpSmooKClAACEIKCgqamioKWpqKCgpaCgpSUgoKCpqKCgpSCgoKIgpSUgoKCtIKUgpacpqKClIKUgoKCgoKIlP6mgoSClIKUgpQ=", "226-238:1;486-489:1;716-728:1", "", "372=Name/1/1/2,FunctionLikeData/1/1/4,NewPseudoTypeDirect/1/1/4;378=Name/1/1/2,AsMethodDeclaration/1/1/4,cloneTypeParameters/1/1/4,ParameterList/1/1/5,cloneParameters/1/1/5,createReturnFromSignature/1/1/6;389=Name/1/1/2,AsPropertyAssignment/1/2/3,AsPropertyAssignment/2/2/3,Initializer/1/1/4,typeFromExpression/1/1/4;413=AsParameterDeclaration/1/1/1;415=typeFromAccessor/1/1/4;421=AsSetAccessorDeclaration/1/1/4,cloneParameters/1/1/4;736=Name/1/1/2,typeFromParameterWorker/1/1/4")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/pseudochecker/type.go", "type.cs", "ACNigoKCggAKFt6CgoKCgoKCggAGEoKmAAgcgqaCpgAGFIKmAAgmgqaCAAcSgqaCAAkUggAKGIIABxCCAAcSgsqCAAkUlIKUpKSkAA8igoKCgoKCAAoWggAHEIIACBKC3IIACBKC3IIACBKC3IIABxKCyoIABxKCyoLKgsqC")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.pseudochecker_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("pseudochecker", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/pseudochecker")]
public static partial class pseudochecker_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface pseudoObjectElementData {}
    internal partial interface pseudoTypeData {}
    public partial struct PseudoChecker {}
    public partial struct PseudoGetAccessor {}
    public partial struct PseudoObjectElement {}
    public partial struct PseudoObjectElementKind {}
    public partial struct PseudoObjectMethod {}
    public partial struct PseudoParameter {}
    public partial struct PseudoPropertyAssignment {}
    public partial struct PseudoSetAccessor {}
    public partial struct PseudoType {}
    public partial struct PseudoTypeBase {}
    [GoBoxViews] public partial struct PseudoTypeDefault {}
    public partial struct PseudoTypeDirect {}
    public partial struct PseudoTypeInferred {}
    public partial struct PseudoTypeKind {}
    public partial struct PseudoTypeLiteral {}
    public partial struct PseudoTypeMaybeConstLocation {}
    public partial struct PseudoTypeNoResult {}
    public partial struct PseudoTypeObjectLiteral {}
    public partial struct PseudoTypeSingleCallSignature {}
    public partial struct PseudoTypeTuple {}
    public partial struct PseudoTypeUnion {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(pseudochecker_package.PseudoChecker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class pseudocheckerᴛPseudoChecker;
[GoMethodHost(typeof(pseudochecker_package.PseudoObjectElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class pseudocheckerᴛPseudoObjectElement;
[GoMethodHost(typeof(pseudochecker_package.PseudoType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class pseudocheckerᴛPseudoType;
[GoMethodHost(typeof(pseudochecker_package.PseudoTypeDefault)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class pseudocheckerᴛPseudoTypeDefault;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class pseudocheckerᴛPseudoChecker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoType> GetReturnTypeOfSignature(this ref PseudoChecker ch, ж<ast.Node> ᏑsignatureNode) => pseudochecker_package.GetReturnTypeOfSignature⁔(ref ch, ᏑsignatureNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoType> GetTypeOfAccessor(this ref PseudoChecker ch, ж<ast.Node> Ꮡaccessor) => pseudochecker_package.GetTypeOfAccessor⁔(ref ch, Ꮡaccessor);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoType> GetTypeOfExpression(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.GetTypeOfExpression⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoType> GetTypeOfDeclaration(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.GetTypeOfDeclaration⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromPropertyAssignment(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.typeFromPropertyAssignment⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromExpandoProperty(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.typeFromExpandoProperty⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromProperty(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.typeFromProperty⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromVariable(this ref PseudoChecker ch, ж<ast.VariableDeclaration> Ꮡdeclaration) => pseudochecker_package.typeFromVariable⁔(ref ch, Ꮡdeclaration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromAccessor(this ref PseudoChecker ch, ж<ast.Node> Ꮡaccessor) => pseudochecker_package.typeFromAccessor⁔(ref ch, Ꮡaccessor);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getTypeAnnotationFromAllAccessorDeclarations(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode, ast.AllAccessorDeclarations accessors) => pseudochecker_package.getTypeAnnotationFromAllAccessorDeclarations⁔(ref ch, Ꮡnode, accessors);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getTypeAnnotationFromAccessor(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.getTypeAnnotationFromAccessor⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> createReturnFromSignature(this ref PseudoChecker ch, ж<ast.Node> Ꮡfn) => pseudochecker_package.createReturnFromSignature⁔(ref ch, Ꮡfn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromSingleReturnExpression(this ref PseudoChecker ch, ж<ast.Node> Ꮡfn) => pseudochecker_package.typeFromSingleReturnExpression⁔(ref ch, Ꮡfn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromExpression(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.typeFromExpression⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromObjectLiteral(this ref PseudoChecker ch, ж<ast.ObjectLiteralExpression> Ꮡnode) => pseudochecker_package.typeFromObjectLiteral⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoObjectElement> getAccessorMember(this ref PseudoChecker ch, ж<ast.Node> Ꮡaccessor, ж<ast.Node> Ꮡname) => pseudochecker_package.getAccessorMember⁔(ref ch, Ꮡaccessor, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> canGetTypeFromObjectLiteral(this ref PseudoChecker ch, ж<ast.ObjectLiteralExpression> Ꮡnode) => pseudochecker_package.canGetTypeFromObjectLiteral⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromArrayLiteral(this ref PseudoChecker ch, ж<ast.ArrayLiteralExpression> Ꮡnode) => pseudochecker_package.typeFromArrayLiteral⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> canGetTypeFromArrayLiteral(this ref PseudoChecker ch, ж<ast.ArrayLiteralExpression> Ꮡnode) => pseudochecker_package.canGetTypeFromArrayLiteral⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromPrimitiveLiteralPrefix(this ref PseudoChecker ch, ж<ast.PrefixUnaryExpression> Ꮡnode) => pseudochecker_package.typeFromPrimitiveLiteralPrefix⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<PseudoType> typeFromTypeAssertion(this ref PseudoChecker ch, ж<ast.Node> Ꮡexpression, ж<ast.Node> ᏑtypeNode) => pseudochecker_package.typeFromTypeAssertion⁔(ref ch, Ꮡexpression, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromFunctionLikeExpression(this ref PseudoChecker ch, ж<ast.Node> Ꮡnode) => pseudochecker_package.typeFromFunctionLikeExpression⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.TypeParameterDeclaration>> cloneTypeParameters(this ref PseudoChecker ch, ж<ast.NodeList> Ꮡnodes) => pseudochecker_package.cloneTypeParameters⁔(ref ch, Ꮡnodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromParameter(this ref PseudoChecker ch, ж<ast.ParameterDeclaration> Ꮡnode) => pseudochecker_package.typeFromParameter⁔(ref ch, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<PseudoType> typeFromParameterWorker(this ref PseudoChecker ch, ж<ast.ParameterDeclaration> Ꮡnode, nint selfIdx, nint lastRequired) => pseudochecker_package.typeFromParameterWorker⁔(ref ch, Ꮡnode, selfIdx, lastRequired);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<PseudoParameter>> cloneParameters(this ref PseudoChecker ch, ж<ast.NodeList> Ꮡnodes) => pseudochecker_package.cloneParameters⁔(ref ch, Ꮡnodes);
}
partial class pseudocheckerᴛPseudoObjectElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoObjectElement> AsPseudoObjectElement(this ж<PseudoObjectElement> Ꮡe) => pseudochecker_package.AsPseudoObjectElement⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.Node> Signature(this ref PseudoObjectElement e) => pseudochecker_package.Signature⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoObjectMethod> AsPseudoObjectMethod(this ref PseudoObjectElement e) => pseudochecker_package.AsPseudoObjectMethod⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoPropertyAssignment> AsPseudoPropertyAssignment(this ref PseudoObjectElement e) => pseudochecker_package.AsPseudoPropertyAssignment⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoSetAccessor> AsPseudoSetAccessor(this ref PseudoObjectElement e) => pseudochecker_package.AsPseudoSetAccessor⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoGetAccessor> AsPseudoGetAccessor(this ref PseudoObjectElement e) => pseudochecker_package.AsPseudoGetAccessor⁔(ref e);
}
partial class pseudocheckerᴛPseudoType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeDirect> AsPseudoTypeDirect(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeDirect⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeInferred> AsPseudoTypeInferred(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeInferred⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeNoResult> AsPseudoTypeNoResult(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeNoResult⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeMaybeConstLocation> AsPseudoTypeMaybeConstLocation(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeMaybeConstLocation⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeUnion> AsPseudoTypeUnion(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeUnion⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeSingleCallSignature> AsPseudoTypeSingleCallSignature(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeSingleCallSignature⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeTuple> AsPseudoTypeTuple(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeTuple⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeObjectLiteral> AsPseudoTypeObjectLiteral(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeObjectLiteral⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoTypeLiteral> AsPseudoTypeLiteral(this ref PseudoType t) => pseudochecker_package.AsPseudoTypeLiteral⁔(ref t);
}
partial class pseudocheckerᴛPseudoTypeDefault {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PseudoType> AsPseudoType(this ж<PseudoTypeDefault> Ꮡb) => pseudochecker_package.AsPseudoType⁔(Ꮡb);
}
// </MethodForwarders>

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
global using astꓸColonToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDotDotDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸEqualsToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExclamationToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸIdentifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸMemberName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸObjectLiteralElement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸPropertyName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸTypeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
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
[assembly: GoTypeAlias("TransformerFactory", "System.Func<go.ж<go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.TransformOptions>, go.ж<go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer>>")]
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
[assembly: GoFieldAccess(typeof(TransformOptions))]
[assembly: GoFieldAccess(typeof(astꓸBindingElementList))]
[assembly: GoFieldAccess(typeof(astꓸExpression))]
[assembly: GoFieldAccess(typeof(flattener))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BinaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ConditionalExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ElementAccessExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ForStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ImportEqualsDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ShorthandPropertyAssignment))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TaggedTemplateExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TryStatement))]
[assembly: GoFieldAccess(typeof(pendingDecl))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/chain.go", "chain.cs", "ABIeooKUgoKUAAoeooKClJSSgoSCppSkpII=", "45-61:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/destructuring.go", "destructuring.cs", "ABI2joKChIKCgoIACh4AABCChIKCgoIAEDCCAAUQgtaC1oKmooKClIKUgqqC1oLWgqaigoKUAAcUgqaigpSCgoKCgpSUprKCAA4SsoKCgoKClKK8soKCgoKCgoKClMqCgoKCgoKCuJSCgpSmgoKUprKCgoKC6JSCgoKCgpSCgqKCuIKCgoKUgoKClKaClIKUqrKCgpSCgoKCgoKmlIK4goKClLjCgoKCgpSCgoKCgoiUgoKUgoKUlIKCgpSCpoIACBKygoKCgpSCgoKCgoKCgpSClJSCgoLCgoKCpoKUgoIABBCCgoKUgoKClKaCgoKCpqiCgoKUgqaCgqiigpSClIKCgpSUgpSClIKUpqKmoqaCgoKUgoKUgoKUgpQ=", "", "", "161=Factory/2/4/1,NewTypeCheck/1/1/1,Factory/3/4/2,NewToken/1/2/2,Factory/4/4/4,NewToken/2/2/4;346=SubtreeFacts/1/2/1,GetTargetOfBindingOrAssignmentElement/1/1/2,SubtreeFacts/2/2/2,IsComputedPropertyName/1/1/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/modifiervisitor.go", "modifiervisitor.cs", "AA0aooKClKaCgpSCgg==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/transformer.go", "transformer.cs", "AA4csoKUgpSCgoKmgqaCpoKmgg==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/utilities.go", "utilities.cs", "AAsYoqaipqKmoqaiAAEwAAIgAAIUpKSqpqSkqKakpKTIsoKCgoKUgpKCgpSCgoKCgpSmsoKSgoKUgoKClIKCgpSCgpQABxCCgqailKSk2LKCgpSCgoKCgqaygoKUgoKCgoKmooKUprKClIKCgoKmgoKUgpQAAhSirKKClIKClIKClIKCAAIQgqiCgoKmgoKCgoKCgrioooKUgoKUqKKCpoKCpoKUqKKCgoKCuIKUqIKUpKSkpKSkpKSkpKSkpKSk", "", "", "53=AsForStatement/1/2/1,AsForStatement/2/2/2;56=Expression/1/1/1;65=AsConditionalExpression/2/3/1,AsConditionalExpression/3/3/2;68=Arguments/1/1/1,Contains/1/1/1;137=Name/1/1/2;235=IsNumericLiteral/1/1/1,IsKeywordKind/1/1/2,IsIdentifier/1/1/3")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("transformers", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/transformers")]
public static partial class transformers_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct chainedTransformer {}
    internal partial struct flattener {}
    [GoBoxViews] internal partial struct modifierVisitor {}
    internal partial struct pendingDecl {}
    internal partial struct restIdElemPair {}
    public partial struct FlattenLevel {}
    public partial struct TransformOptions {}
    public partial struct Transformer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸbinder() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.binder_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸprinter() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(transformers_package.Transformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transformersᴛTransformer;
[GoMethodHost(typeof(transformers_package.chainedTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transformersᴛchainedTransformer;
[GoMethodHost(typeof(transformers_package.flattener)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transformersᴛflattener;
[GoMethodHost(typeof(transformers_package.modifierVisitor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transformersᴛmodifierVisitor;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class transformersᴛTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Transformer> NewTransformer(this ж<Transformer> Ꮡtx, Func<ж<ast.Node>, ж<ast.Node>> visit, ж<printer.EmitContext> ᏑemitContext) => transformers_package.NewTransformer⁔(Ꮡtx, visit, ᏑemitContext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<printer.EmitContext> EmitContext(this ref Transformer tx) => transformers_package.EmitContext⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.NodeVisitor> Visitor(this ref Transformer tx) => transformers_package.Visitor⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<printer.NodeFactory> Factory(this ref Transformer tx) => transformers_package.Factory⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.SourceFile> TransformSourceFile(this ref Transformer tx, ж<ast.SourceFile> Ꮡfile) => transformers_package.TransformSourceFile⁔(ref tx, Ꮡfile);
}
partial class transformersᴛchainedTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ref chainedTransformer ch, ж<ast.Node> Ꮡnode) => transformers_package.visit⁔(ref ch, Ꮡnode);
}
partial class transformersᴛflattener {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createArrayAssignmentPattern(this ref flattener f, slice<ж<ast.Node>> elements) => transformers_package.createArrayAssignmentPattern⁔(ref f, elements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createObjectAssignmentPattern(this ref flattener f, slice<ж<ast.Node>> elements) => transformers_package.createObjectAssignmentPattern⁔(ref f, elements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createArrayAssignmentElement(this ref flattener f, ж<ast.Node> Ꮡexpr) => transformers_package.createArrayAssignmentElement⁔(ref f, Ꮡexpr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void emitAssignment(this ref flattener f, ж<ast.Node> Ꮡtarget, ж<ast.Node> Ꮡvalue, core.TextRange locationʗp, ж<ast.Node> Ꮡoriginal) => transformers_package.emitAssignment⁔(ref f, Ꮡtarget, Ꮡvalue, locationʗp, Ꮡoriginal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createArrayBindingPattern(this ref flattener f, slice<ж<ast.Node>> elements) => transformers_package.createArrayBindingPattern⁔(ref f, elements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createObjectBindingPattern(this ref flattener f, slice<ж<ast.Node>> elements) => transformers_package.createObjectBindingPattern⁔(ref f, elements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createArrayBindingElement(this ref flattener f, ж<ast.Node> Ꮡexpr) => transformers_package.createArrayBindingElement⁔(ref f, Ꮡexpr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void emitBinding(this ref flattener f, ж<ast.Node> Ꮡtarget, ж<ast.Node> Ꮡvalue, core.TextRange location, ж<ast.Node> Ꮡoriginal) => transformers_package.emitBinding⁔(ref f, Ꮡtarget, Ꮡvalue, location, Ꮡoriginal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void emitExpression(this ref flattener f, ж<ast.Node> Ꮡexpr) => transformers_package.emitExpression⁔(ref f, Ꮡexpr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> ensureIdentifier(this ж<flattener> Ꮡf, ж<ast.Node> Ꮡvalue, bool reuseIdentifierExpressions, core.TextRange location) => transformers_package.ensureIdentifier⁔(Ꮡf, Ꮡvalue, reuseIdentifierExpressions, location);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createDefaultValueCheck(this ж<flattener> Ꮡf, ж<astꓸExpression> Ꮡvalue, ж<astꓸExpression> ᏑdefaultValue, core.TextRange location) => transformers_package.createDefaultValueCheck⁔(Ꮡf, Ꮡvalue, ᏑdefaultValue, location);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createDestructuringPropertyAccess(this ж<flattener> Ꮡf, ж<ast.Node> Ꮡvalue, ж<ast.Node> ᏑpropertyName) => transformers_package.createDestructuringPropertyAccess⁔(Ꮡf, Ꮡvalue, ᏑpropertyName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> flattenDestructuringAssignment(this ж<flattener> Ꮡf, ж<ast.Node> Ꮡnode, bool needsValue) => transformers_package.flattenDestructuringAssignment⁔(Ꮡf, Ꮡnode, needsValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> flattenDestructuringBinding(this ж<flattener> Ꮡf, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡrval, bool skipInitializer) => transformers_package.flattenDestructuringBinding⁔(Ꮡf, Ꮡnode, Ꮡrval, skipInitializer);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void flattenBindingOrAssignmentElement(this ж<flattener> Ꮡf, ж<ast.Node> Ꮡelement, ж<ast.Node> Ꮡvalue, core.TextRange location, bool skipInitializer) => transformers_package.flattenBindingOrAssignmentElement⁔(Ꮡf, Ꮡelement, Ꮡvalue, location, skipInitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void flattenObjectBindingOrAssignmentPattern(this ж<flattener> Ꮡf, ж<ast.Node> Ꮡparent, ж<ast.Node> Ꮡpattern, ж<ast.Node> Ꮡvalue, core.TextRange location) => transformers_package.flattenObjectBindingOrAssignmentPattern⁔(Ꮡf, Ꮡparent, Ꮡpattern, Ꮡvalue, location);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void flattenArrayBindingOrAssignmentPattern(this ж<flattener> Ꮡf, ж<ast.Node> Ꮡparent, ж<ast.Node> Ꮡpattern, ж<ast.Node> Ꮡvalue, core.TextRange location) => transformers_package.flattenArrayBindingOrAssignmentPattern⁔(Ꮡf, Ꮡparent, Ꮡpattern, Ꮡvalue, location);
}
partial class transformersᴛmodifierVisitor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ref modifierVisitor v, ж<ast.Node> Ꮡnode) => transformers_package.visit⁔(ref v, Ꮡnode);
}
// </MethodForwarders>

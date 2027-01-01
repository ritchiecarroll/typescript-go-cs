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
global using coreꓸResolutionMode = go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ModuleKind;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using iter = go.iter_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using spanmap = go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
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
[assembly: GoTypeAlias("AbstractKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AccessExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AccessorDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AccessorKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AdditiveOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("AdditiveOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("AnyImportOrRequireStatement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AnyImportSyntax", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AnyValidImportOrReExport", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ArgumentList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("ArrayBindingElement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ArrayDestructuringAssignment", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ArrayLiteralExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ArrayTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ArrowFunctionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AsExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AssertKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AssertionExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AssertsKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AssignmentOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("AssignmentOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("AssignmentOperatorToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AsteriskToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AsyncKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AwaitExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("AwaitKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BigIntLiteralNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BinaryExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BinaryOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("BinaryOperatorToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BindingElementList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("BindingElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BindingName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BindingPatternNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BitwiseOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("BitwiseOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("BlockNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BlockOrExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BooleanLiteral", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BreakOrContinueStatement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("BreakStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CallExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CallLikeExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CallOrNewExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CallSignatureDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CaseBlockNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CaseClausesList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("CaseKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CaseOrDefaultClauseNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CatchClauseNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ClassDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ClassElement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ClassElementList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("ClassExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ClassLikeDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ClassStaticBlockDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ColonToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("CompoundAssignmentOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("ComputedPropertyNameNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ConciseBody", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ConditionalExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ConditionalTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ConstKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ConstructSignatureDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ConstructorDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ConstructorTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ContinueStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DebuggerStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("Declaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DeclarationName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DeclareKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DecoratorNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DefaultKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DeleteExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DestructuringAssignment", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DoStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DotDotDotToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("DotToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ElementAccessExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ElementList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("EmptyStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("EndOfFile", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("EntityName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("EnumDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("EnumMemberList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("EnumMemberNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("EqualityOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("EqualityOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("EqualsGreaterThanToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("EqualsToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExclamationToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExponentiationOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("ExportAssignmentNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExportDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExportKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExportSpecifierList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("ExportSpecifierNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("Expression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExpressionStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExpressionWithTypeArgumentsList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("ExpressionWithTypeArgumentsNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ExternalModuleReferenceNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("FalseLiteral", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("FlowLabel", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FlowNode")]
[assembly: GoTypeAlias("ForInOrOfStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ForInitializer", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ForStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("FunctionBody", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("FunctionDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("FunctionExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("FunctionLikeDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("FunctionTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("GetAccessorDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("HeritageClauseElement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("HeritageClauseElementList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("HeritageClauseList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("HeritageClauseNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("IdentifierNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("IfStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportAttributeList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("ImportAttributeName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportAttributeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportAttributesNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportClauseNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportClauseOrBindingPattern", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportEqualsDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportPhaseModifierSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("ImportSpecifierList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("ImportSpecifierNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ImportTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("InKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("IncrementExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("IndexSignatureDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("IndexedAccessTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("InferTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("InterfaceDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("IntersectionTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocAllTypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocAugmentsTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocCallbackTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocComment", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocDeprecatedTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocFullName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocImplementsTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocImportTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocLinkCodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocLinkNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocLinkPlainNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocNameReferenceNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocNodeSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("JSDocNonNullableTypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocNullableTypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocOptionalTypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocOverloadTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocOverrideTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocParameterOrPropertyTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocPrivateTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocProtectedTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocPublicTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocReadonlyTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocReturnTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocSatisfiesTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocSeeTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocSignatureNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocTag", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocTemplateTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocTextNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocThisTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocThrowsTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocTypeExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocTypeLiteralNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocTypeTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocTypedefTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocUnknownTagNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JSDocVariadicTypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxAttributeLike", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxAttributeList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("JsxAttributeName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxAttributeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxAttributeValue", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxAttributesNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxChild", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxChildList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("JsxClosingElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxClosingFragmentNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxFragmentNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxNamespacedNameNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxOpeningElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxOpeningFragmentNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxOpeningLikeElement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxSelfClosingElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxSpreadAttributeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxTagNameExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxTextNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("JsxTokenSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("KeywordExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("KeywordExpressionSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("KeywordSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("KeywordTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("KeywordTypeSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("LabeledStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("LeftHandSideExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("LiteralExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("LiteralLikeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("LiteralSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("LiteralToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("LiteralTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("LogicalOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("LogicalOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("LogicalOrCoalescingAssignmentOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("MappedTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("MemberName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("MetaPropertyNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("MethodDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("MethodSignatureDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("MinusToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("MissingDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("Modifier", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ModifierLike", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ModifierSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("ModuleBlockNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ModuleBody", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ModuleDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ModuleExportName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ModuleName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ModuleReference", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("MultiplicativeOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("MultiplicativeOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("NamedExportBindings", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamedExportsNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamedImportBindings", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamedImportsNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamedImportsOrExports", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamedMember", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamedTupleMemberNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamespaceExportDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamespaceExportNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NamespaceImportNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NewExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NoSubstitutionTemplateLiteralNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NodeBody", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NonNullExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NotEmittedStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NotEmittedTypeElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NullLiteral", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NumericLiteralNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("NumericOrStringLikeLiteral", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ObjectDestructuringAssignment", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ObjectLiteralElement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ObjectLiteralElementLike", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ObjectLiteralExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ObjectLiteralLike", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ObjectLiteralLikeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ObjectTypeDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("OmittedExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("OptionalTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("OutKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("OverrideKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ParameterDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ParameterList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("ParenthesizedExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ParenthesizedTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PartiallyEmittedExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PlusToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PostfixUnaryExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PostfixUnaryOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("PragmaKindFlags", "byte")]
[assembly: GoTypeAlias("PrefixUnaryExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PrefixUnaryOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("PrivateIdentifierNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PrivateKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PropertyAccessExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PropertyAssignmentNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PropertyDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PropertyDefinitionList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("PropertyName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PropertyNameLiteral", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PropertySignatureDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ProtectedKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PseudoLiteralSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("PseudoLiteralToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PublicKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("PunctuationSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("QualifiedNameNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("QuestionDotToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("QuestionToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ReadonlyKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("RegularExpressionLiteralNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("RelationalOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("RelationalOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("RestTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ReturnStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SatisfiesExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SemicolonClassElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SetAccessorDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ShiftOperator", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("ShiftOperatorOrHigher", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("ShorthandPropertyAssignmentNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SignatureDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SourceFileNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SpreadAssignmentNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SpreadElementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("Statement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("StatementList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("StaticKeyword", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("StringLiteralLike", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("StringLiteralLikeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("StringLiteralNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SuperExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SwitchStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SyntaxListNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SyntheticExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("SyntheticReferenceExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TaggedTemplateExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateHeadNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateLiteral", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateLiteralLikeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateLiteralToken", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateLiteralTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateLiteralTypeSpanList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("TemplateLiteralTypeSpanNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateMiddleNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateMiddleOrTail", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateSpanList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("TemplateSpanNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TemplateTailNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ThisExpression", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ThisTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ThrowStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TokenNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TokenSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("TriviaSyntaxKind", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind")]
[assembly: GoTypeAlias("TrueLiteral", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TryStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TupleTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeAliasDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeArgumentList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("TypeAssertionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeElement", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeElementList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("TypeList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("TypeLiteralNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeOfExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeOnlyImportDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeOperatorNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeParameterDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeParameterList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("TypePredicateNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypePredicateParameterName", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeQueryNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("TypeReferenceNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("UnionOrIntersectionTypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("UnionTypeNodeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("ValidImportTypeNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("VariableDeclarationListNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("VariableDeclarationNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("VariableDeclarationNodeList", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList")]
[assembly: GoTypeAlias("VariableOrParameterDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("VariableOrPropertyDeclaration", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("VariableStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("VoidExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("WhileStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("WithStatementNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
[assembly: GoTypeAlias("YieldExpressionNode", "go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<ArrayLiteralExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<ArrayTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<ArrowFunction, nodeData>(Pointer = true)]
[assembly: GoImplement<AsExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<AwaitExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<BigIntLiteral, nodeData>(Pointer = true)]
[assembly: GoImplement<BinaryExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<BindingElement, nodeData>(Pointer = true)]
[assembly: GoImplement<BindingPattern, nodeData>(Pointer = true)]
[assembly: GoImplement<Block, nodeData>(Pointer = true)]
[assembly: GoImplement<BreakStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<CallExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<CallSignatureDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<CaseBlock, nodeData>(Pointer = true)]
[assembly: GoImplement<CaseOrDefaultClause, nodeData>(Pointer = true)]
[assembly: GoImplement<CatchClause, nodeData>(Pointer = true)]
[assembly: GoImplement<ClassDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ClassExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<ClassStaticBlockDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ComputedPropertyName, nodeData>(Pointer = true)]
[assembly: GoImplement<ConditionalExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<ConditionalTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<ConstructSignatureDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ConstructorDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ConstructorTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<ContinueStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<DebuggerStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<Decorator, nodeData>(Pointer = true)]
[assembly: GoImplement<DeleteExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<DoStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<ElementAccessExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<EmptyStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<EnumDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<EnumMember, nodeData>(Pointer = true)]
[assembly: GoImplement<ExportAssignment, nodeData>(Pointer = true)]
[assembly: GoImplement<ExportDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ExportSpecifier, nodeData>(Pointer = true)]
[assembly: GoImplement<ExpressionStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<ExpressionWithTypeArguments, nodeData>(Pointer = true)]
[assembly: GoImplement<ExternalModuleReference, nodeData>(Pointer = true)]
[assembly: GoImplement<FlowReduceLabelData, nodeData>(Pointer = true)]
[assembly: GoImplement<FlowSwitchClauseData, nodeData>(Pointer = true)]
[assembly: GoImplement<ForInOrOfStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<ForStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<FunctionDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<FunctionExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<FunctionTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<GetAccessorDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<HeritageClause, nodeData>(Pointer = true)]
[assembly: GoImplement<Identifier, nodeData>(Pointer = true)]
[assembly: GoImplement<IfStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<ImportAttribute, nodeData>(Pointer = true)]
[assembly: GoImplement<ImportAttributes, nodeData>(Pointer = true)]
[assembly: GoImplement<ImportClause, nodeData>(Pointer = true)]
[assembly: GoImplement<ImportDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ImportEqualsDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ImportSpecifier, nodeData>(Pointer = true)]
[assembly: GoImplement<ImportTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<IndexSignatureDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<IndexedAccessTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<InferTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<InterfaceDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<IntersectionTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDoc, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocAllType, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocAugmentsTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocCallbackTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocDeprecatedTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocImplementsTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocImportTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocLink, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocLinkCode, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocLinkPlain, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocNameReference, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocNonNullableType, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocNullableType, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocOptionalType, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocOverloadTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocOverrideTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocParameterOrPropertyTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocPrivateTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocProtectedTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocPublicTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocReadonlyTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocReturnTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocSatisfiesTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocSeeTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocSignature, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocTemplateTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocText, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocThisTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocThrowsTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocTypeExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocTypeLiteral, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocTypeTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocTypedefTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocUnknownTag, nodeData>(Pointer = true)]
[assembly: GoImplement<JSDocVariadicType, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxAttribute, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxAttributes, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxClosingElement, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxClosingFragment, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxElement, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxFragment, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxNamespacedName, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxOpeningElement, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxOpeningFragment, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxSelfClosingElement, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxSpreadAttribute, nodeData>(Pointer = true)]
[assembly: GoImplement<JsxText, nodeData>(Pointer = true)]
[assembly: GoImplement<KeywordExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<KeywordTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<LabeledStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<LiteralTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<MappedTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<MetaProperty, nodeData>(Pointer = true)]
[assembly: GoImplement<MethodDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<MethodSignatureDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<MissingDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ModuleBlock, nodeData>(Pointer = true)]
[assembly: GoImplement<ModuleDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<NamedExports, nodeData>(Pointer = true)]
[assembly: GoImplement<NamedImports, nodeData>(Pointer = true)]
[assembly: GoImplement<NamedTupleMember, nodeData>(Pointer = true)]
[assembly: GoImplement<NamespaceExport, nodeData>(Pointer = true)]
[assembly: GoImplement<NamespaceExportDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<NamespaceImport, nodeData>(Pointer = true)]
[assembly: GoImplement<NewExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<NoSubstitutionTemplateLiteral, nodeData>(Pointer = true)]
[assembly: GoImplement<Node, go.github.com.microsoft.TypeScript.tsc.@internal.debug_package.FailBadSyntaxKind_node>(Pointer = true)]
[assembly: GoImplement<NodeFactory, NodeFactoryCoercible>(Pointer = true)]
[assembly: GoImplement<NonNullExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<NotEmittedStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<NotEmittedTypeElement, nodeData>(Pointer = true)]
[assembly: GoImplement<NumericLiteral, nodeData>(Pointer = true)]
[assembly: GoImplement<ObjectLiteralExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<OmittedExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<OptionalTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<ParameterDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ParenthesizedExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<ParenthesizedTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<PartiallyEmittedExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<PostfixUnaryExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<PrefixUnaryExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<PrivateIdentifier, nodeData>(Pointer = true)]
[assembly: GoImplement<PropertyAccessExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<PropertyAssignment, nodeData>(Pointer = true)]
[assembly: GoImplement<PropertyDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<PropertySignatureDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<QualifiedName, nodeData>(Pointer = true)]
[assembly: GoImplement<RegularExpressionLiteral, nodeData>(Pointer = true)]
[assembly: GoImplement<RestTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<ReturnStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<SatisfiesExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<SemicolonClassElement, nodeData>(Pointer = true)]
[assembly: GoImplement<SetAccessorDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<ShorthandPropertyAssignment, nodeData>(Pointer = true)]
[assembly: GoImplement<SourceFile, HasFileName>(Pointer = true)]
[assembly: GoImplement<SourceFile, SourceFileLike>(Pointer = true)]
[assembly: GoImplement<SourceFile, nodeData>(Pointer = true)]
[assembly: GoImplement<SpreadAssignment, nodeData>(Pointer = true)]
[assembly: GoImplement<SpreadElement, nodeData>(Pointer = true)]
[assembly: GoImplement<StringLiteral, nodeData>(Pointer = true)]
[assembly: GoImplement<SwitchStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<SyntaxList, nodeData>(Pointer = true)]
[assembly: GoImplement<SyntheticExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<SyntheticReferenceExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<TaggedTemplateExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<TemplateExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<TemplateHead, nodeData>(Pointer = true)]
[assembly: GoImplement<TemplateLiteralTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<TemplateLiteralTypeSpan, nodeData>(Pointer = true)]
[assembly: GoImplement<TemplateMiddle, nodeData>(Pointer = true)]
[assembly: GoImplement<TemplateSpan, nodeData>(Pointer = true)]
[assembly: GoImplement<TemplateTail, nodeData>(Pointer = true)]
[assembly: GoImplement<ThisTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<ThrowStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<Token, nodeData>(Pointer = true)]
[assembly: GoImplement<TryStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<TupleTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeAliasDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeAssertion, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeLiteralNode, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeOfExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeOperatorNode, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeParameterDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<TypePredicateNode, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeQueryNode, nodeData>(Pointer = true)]
[assembly: GoImplement<TypeReferenceNode, nodeData>(Pointer = true)]
[assembly: GoImplement<UnionTypeNode, nodeData>(Pointer = true)]
[assembly: GoImplement<VariableDeclaration, nodeData>(Pointer = true)]
[assembly: GoImplement<VariableDeclarationList, nodeData>(Pointer = true)]
[assembly: GoImplement<VariableStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<VoidExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<WhileStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<WithStatement, nodeData>(Pointer = true)]
[assembly: GoImplement<YieldExpression, nodeData>(Pointer = true)]
[assembly: GoImplement<hasFileNameImpl, HasFileName>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ArrayLiteralExpression))]
[assembly: GoFieldAccess(typeof(ArrayTypeNode))]
[assembly: GoFieldAccess(typeof(ArrowFunction))]
[assembly: GoFieldAccess(typeof(BigIntLiteral))]
[assembly: GoFieldAccess(typeof(BinaryExpression))]
[assembly: GoFieldAccess(typeof(BinaryOperatorToken))]
[assembly: GoFieldAccess(typeof(BindingElement))]
[assembly: GoFieldAccess(typeof(Block))]
[assembly: GoFieldAccess(typeof(BodyBase))]
[assembly: GoFieldAccess(typeof(CaseBlock))]
[assembly: GoFieldAccess(typeof(CatchClause))]
[assembly: GoFieldAccess(typeof(CheckJsDirective))]
[assembly: GoFieldAccess(typeof(ClassDeclaration))]
[assembly: GoFieldAccess(typeof(ClassExpression))]
[assembly: GoFieldAccess(typeof(ClassStaticBlockDeclaration))]
[assembly: GoFieldAccess(typeof(ConditionalExpression))]
[assembly: GoFieldAccess(typeof(ConditionalTypeNode))]
[assembly: GoFieldAccess(typeof(ConstructorDeclaration))]
[assembly: GoFieldAccess(typeof(ConstructorTypeNode))]
[assembly: GoFieldAccess(typeof(ContentMapperSourceFileInfo))]
[assembly: GoFieldAccess(typeof(DeclarationBase))]
[assembly: GoFieldAccess(typeof(DeclarationName))]
[assembly: GoFieldAccess(typeof(DiagnosticsCollection))]
[assembly: GoFieldAccess(typeof(ElementAccessExpression))]
[assembly: GoFieldAccess(typeof(ElementList))]
[assembly: GoFieldAccess(typeof(EnumDeclaration))]
[assembly: GoFieldAccess(typeof(EnumMember))]
[assembly: GoFieldAccess(typeof(ExportAssignment))]
[assembly: GoFieldAccess(typeof(ExportDeclaration))]
[assembly: GoFieldAccess(typeof(ExportSpecifier))]
[assembly: GoFieldAccess(typeof(ExportableBase))]
[assembly: GoFieldAccess(typeof(Expression))]
[assembly: GoFieldAccess(typeof(FlowReduceLabelData))]
[assembly: GoFieldAccess(typeof(FlowSwitchClauseData))]
[assembly: GoFieldAccess(typeof(ForInOrOfStatement))]
[assembly: GoFieldAccess(typeof(ForInitializer))]
[assembly: GoFieldAccess(typeof(ForStatement))]
[assembly: GoFieldAccess(typeof(FunctionDeclaration))]
[assembly: GoFieldAccess(typeof(FunctionExpression))]
[assembly: GoFieldAccess(typeof(FunctionLikeBase))]
[assembly: GoFieldAccess(typeof(FunctionLikeWithBodyBase))]
[assembly: GoFieldAccess(typeof(GetAccessorDeclaration))]
[assembly: GoFieldAccess(typeof(HeritageClause))]
[assembly: GoFieldAccess(typeof(HeritageClauseElementList))]
[assembly: GoFieldAccess(typeof(IfStatement))]
[assembly: GoFieldAccess(typeof(ImportAttribute))]
[assembly: GoFieldAccess(typeof(ImportAttributeList))]
[assembly: GoFieldAccess(typeof(ImportAttributes))]
[assembly: GoFieldAccess(typeof(ImportClause))]
[assembly: GoFieldAccess(typeof(ImportDeclaration))]
[assembly: GoFieldAccess(typeof(ImportEqualsDeclaration))]
[assembly: GoFieldAccess(typeof(ImportSpecifier))]
[assembly: GoFieldAccess(typeof(ImportTypeNode))]
[assembly: GoFieldAccess(typeof(IndexSignatureDeclaration))]
[assembly: GoFieldAccess(typeof(IndexedAccessTypeNode))]
[assembly: GoFieldAccess(typeof(InferTypeNode))]
[assembly: GoFieldAccess(typeof(InterfaceDeclaration))]
[assembly: GoFieldAccess(typeof(IntersectionTypeNode))]
[assembly: GoFieldAccess(typeof(JSDoc))]
[assembly: GoFieldAccess(typeof(JSDocAugmentsTag))]
[assembly: GoFieldAccess(typeof(JSDocCallbackTag))]
[assembly: GoFieldAccess(typeof(JSDocDeprecatedTag))]
[assembly: GoFieldAccess(typeof(JSDocImplementsTag))]
[assembly: GoFieldAccess(typeof(JSDocImportTag))]
[assembly: GoFieldAccess(typeof(JSDocLink))]
[assembly: GoFieldAccess(typeof(JSDocLinkCode))]
[assembly: GoFieldAccess(typeof(JSDocLinkPlain))]
[assembly: GoFieldAccess(typeof(JSDocNameReference))]
[assembly: GoFieldAccess(typeof(JSDocOverloadTag))]
[assembly: GoFieldAccess(typeof(JSDocOverrideTag))]
[assembly: GoFieldAccess(typeof(JSDocParameterOrPropertyTag))]
[assembly: GoFieldAccess(typeof(JSDocPrivateTag))]
[assembly: GoFieldAccess(typeof(JSDocProtectedTag))]
[assembly: GoFieldAccess(typeof(JSDocPublicTag))]
[assembly: GoFieldAccess(typeof(JSDocReadonlyTag))]
[assembly: GoFieldAccess(typeof(JSDocReturnTag))]
[assembly: GoFieldAccess(typeof(JSDocSatisfiesTag))]
[assembly: GoFieldAccess(typeof(JSDocSeeTag))]
[assembly: GoFieldAccess(typeof(JSDocTemplateTag))]
[assembly: GoFieldAccess(typeof(JSDocText))]
[assembly: GoFieldAccess(typeof(JSDocThisTag))]
[assembly: GoFieldAccess(typeof(JSDocThrowsTag))]
[assembly: GoFieldAccess(typeof(JSDocTypeLiteral))]
[assembly: GoFieldAccess(typeof(JSDocTypeTag))]
[assembly: GoFieldAccess(typeof(JSDocTypedefTag))]
[assembly: GoFieldAccess(typeof(JSDocUnknownTag))]
[assembly: GoFieldAccess(typeof(JsxAttribute))]
[assembly: GoFieldAccess(typeof(JsxChild))]
[assembly: GoFieldAccess(typeof(JsxElement))]
[assembly: GoFieldAccess(typeof(JsxExpression))]
[assembly: GoFieldAccess(typeof(JsxFragment))]
[assembly: GoFieldAccess(typeof(JsxNamespacedName))]
[assembly: GoFieldAccess(typeof(JsxText))]
[assembly: GoFieldAccess(typeof(LiteralLikeNodeBase))]
[assembly: GoFieldAccess(typeof(LiteralTypeNode))]
[assembly: GoFieldAccess(typeof(LocalsContainerBase))]
[assembly: GoFieldAccess(typeof(MappedTypeNode))]
[assembly: GoFieldAccess(typeof(MetaProperty))]
[assembly: GoFieldAccess(typeof(MethodDeclaration))]
[assembly: GoFieldAccess(typeof(MethodSignatureDeclaration))]
[assembly: GoFieldAccess(typeof(MissingDeclaration))]
[assembly: GoFieldAccess(typeof(ModifierList))]
[assembly: GoFieldAccess(typeof(ModuleDeclaration))]
[assembly: GoFieldAccess(typeof(ModuleReference))]
[assembly: GoFieldAccess(typeof(NamedExportBindings))]
[assembly: GoFieldAccess(typeof(NamedImportBindings))]
[assembly: GoFieldAccess(typeof(NamedTupleMember))]
[assembly: GoFieldAccess(typeof(NamespaceExport))]
[assembly: GoFieldAccess(typeof(NamespaceExportDeclaration))]
[assembly: GoFieldAccess(typeof(NamespaceImport))]
[assembly: GoFieldAccess(typeof(NoSubstitutionTemplateLiteral))]
[assembly: GoFieldAccess(typeof(Node))]
[assembly: GoFieldAccess(typeof(NodeDefault))]
[assembly: GoFieldAccess(typeof(NodeFactory))]
[assembly: GoFieldAccess(typeof(NodeList))]
[assembly: GoFieldAccess(typeof(NodeVisitor))]
[assembly: GoFieldAccess(typeof(NumericLiteral))]
[assembly: GoFieldAccess(typeof(ObjectLiteralExpression))]
[assembly: GoFieldAccess(typeof(ParameterDeclaration))]
[assembly: GoFieldAccess(typeof(ParameterList))]
[assembly: GoFieldAccess(typeof(PositionMap))]
[assembly: GoFieldAccess(typeof(PostfixUnaryExpression))]
[assembly: GoFieldAccess(typeof(PrefixUnaryExpression))]
[assembly: GoFieldAccess(typeof(PropertyAccessExpression))]
[assembly: GoFieldAccess(typeof(PropertyAssignment))]
[assembly: GoFieldAccess(typeof(PropertyDeclaration))]
[assembly: GoFieldAccess(typeof(PropertySignatureDeclaration))]
[assembly: GoFieldAccess(typeof(QualifiedName))]
[assembly: GoFieldAccess(typeof(RegularExpressionLiteral))]
[assembly: GoFieldAccess(typeof(SetAccessorDeclaration))]
[assembly: GoFieldAccess(typeof(ShorthandPropertyAssignment))]
[assembly: GoFieldAccess(typeof(SourceFile))]
[assembly: GoFieldAccess(typeof(StringLiteral))]
[assembly: GoFieldAccess(typeof(SwitchStatement))]
[assembly: GoFieldAccess(typeof(Symbol))]
[assembly: GoFieldAccess(typeof(SyntheticExpression))]
[assembly: GoFieldAccess(typeof(SyntheticReferenceExpression))]
[assembly: GoFieldAccess(typeof(TaggedTemplateExpression))]
[assembly: GoFieldAccess(typeof(TemplateExpression))]
[assembly: GoFieldAccess(typeof(TemplateHead))]
[assembly: GoFieldAccess(typeof(TemplateLiteralLikeNodeBase))]
[assembly: GoFieldAccess(typeof(TemplateLiteralTypeNode))]
[assembly: GoFieldAccess(typeof(TemplateLiteralTypeSpan))]
[assembly: GoFieldAccess(typeof(TemplateMiddle))]
[assembly: GoFieldAccess(typeof(TemplateSpan))]
[assembly: GoFieldAccess(typeof(TemplateTail))]
[assembly: GoFieldAccess(typeof(TryStatement))]
[assembly: GoFieldAccess(typeof(TypeAliasDeclaration))]
[assembly: GoFieldAccess(typeof(TypeList))]
[assembly: GoFieldAccess(typeof(TypeOperatorNode))]
[assembly: GoFieldAccess(typeof(TypeParameterDeclaration))]
[assembly: GoFieldAccess(typeof(TypePredicateNode))]
[assembly: GoFieldAccess(typeof(TypeQueryNode))]
[assembly: GoFieldAccess(typeof(TypeReferenceNode))]
[assembly: GoFieldAccess(typeof(UnionTypeNode))]
[assembly: GoFieldAccess(typeof(VariableDeclaration))]
[assembly: GoFieldAccess(typeof(VariableDeclarationList))]
[assembly: GoFieldAccess(typeof(VariableDeclarationNodeList))]
[assembly: GoFieldAccess(typeof(VariableStatement))]
[assembly: GoFieldAccess(typeof(YieldExpression))]
[assembly: GoFieldAccess(typeof(sourceFileDataCell<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/ast.go", "ast.cs", "AB4ugs6CgpSmgoKCpqaigpSmooKUAAwagqaCgoKCgoKUpoKCpoKmgqaCprKCgoKCpqaCgoKUAAcUgoKCgqaClIKClIKmgoKCAAcUgoKCgoKmooKCgoIACyiCgoKMgqqCgoKCgoKCgoKCgoKCgoKCgpSCgoKClMqClIKCgpSmgoKClKaCgoKUpoKCgpSmgpSkpKSkpKSkpKSkpKSkpKSkpoKUpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSmgpSkpKSmgoKUtLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLTYgpSkpKaCgoKUpoKUpKSkpKSkpKSkpoKCgpSmgpSkpKSkpIKCxqaCgoKUpoKUpKSkpKSkpoKCgpSmgpSkpKSkpoKCgpSmgpSkyIKCgpSmgoKClKaClKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSCxqaigpS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0gpTqgpSkpKSkpKSkpKSkpoKClLS0tLS0tLS0tLTYgpSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSmgpSkpKSmgoKClKaClKSkpKSkqIKUpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKaCgoKUpoKUpKSkpoKUpKSkpoKUpKSmgpSkpKSmgpSkpKaClKSkpKSkpKaClKSkpoKCgpSmgpSkpKSkpKaCgoKUpoKUpKSkpKSkpKSkpoKUpKSkpIKClKaClKSkpKSmgpSkpKSkpKSkpoKUpKSqooKClIKClJSqgqaCAB1EgpSCgoKCgoKCgoKCgoKCgoKmiqaCpoIABiqCpoKmooKmooKUgqSClKSCgpSUgoKClJSChIKClIKC2oK2pqKCloKmAAEyqKiUpKakpKSkqIKUtLSmqNiigpSGgpiCloKYpqKCgpSUpIKClKSCgpSkgoKCgpSmpIKUpISClKaClKSkgpSkyIKUpKSkAAgalKKqmJKgqJSiqoKUmJiCpoKUmJaygpSCgoKmgpSqsoKUgoKCpoKCgoKUqqSCgoKUpoSqlJSClAACLqSkpKSkpKSkpKaCpoKmgqqCrISmgoSClKaCpoKClLqCrIKogqaClKSkyIKmgoKUAAMQgqaCrIKClIKCAAMagqqUlIKClAADEIKmgqaClKSkyKKmgqqCgpS+goKUvoKmgoKUvKKmgoKUuoKClLqCpqKmgq6CgpS+kqCilIKClAADEoKmlIKClAADFIKogoKUgoIAAxyCqIIAAhCCqIKqgpSkpKqUgqaCpoKClKaCjIKCpqagpIKmggACEoKmgoKCAAIYgqaCpoKmgqaCpoKCgpSqgqaCpoKugqaCqoKmgqaCpoKmggACEIKmgqaCpoKqgqyEpoKmgqaCqKKCppSGgqaCgpSCgpSUgpS8gqaCpoKClKaCgpSmgoKUpoKsgqiCqoKsgqyCqIKmgqaCqoKmgqaCpoKuggAnYoKmgoKSlKaygqaClIKUgpSCggBNxAGCgpSCgoKCgoKmgqaCqIKClKiCgpSsgoKUqoKClKqCpoKClKaCgpQAHECCgpSoooKUpoKClKiCgpSogoKUqIKmgoKUpoKCgoKetIKUgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmooKWgoKClJaChIKUgoKUgqaCpoKmgqayxoKmpIKUgoKCgoKCgoKCgoKCgoKmooKCgqaCpqKCgoKUpqKCgoKCgoKCgoKmqqKClIKShoKClLiCgoKUlJSUpoKoooKUpoKCgry+goKCgoKClJSClIKUgoKCgqiCgpSClKSkpKSkpKSkpKSkyKKCgoKUpqKUkoKCuIKipIKCgoKCloSCpqamgqSCyIKUtIKCgpSClMiogoKCgqbIgoaCmoKCgpSC7JS0pKSUgqaCgoKCgpSClIKmAA0cggAqXoKsggACELLmgg==", "202-206:1;203-205:1.1;2224-2226:1;2406-2408:1;2675-2677:1;2684-2696:1;2853-2879:1;2857-2875:1.1;2889-2891:1;2896-2899:1;2980-2985:1;2988-3082:2", "", "2008=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2,IfElse/1/1/3;2016=propagateSubtreeFacts/2/2/1;2031=propagateSubtreeFacts/1/1/1;2036=propagateEraseableSyntaxSubtreeFacts/1/2/1,propagateEraseableSyntaxSubtreeFacts/2/2/2,propagateSubtreeFacts/2/2/3;2040=IfElse/1/1/1;2069=propagateSubtreeFacts/1/2/1,propagateEraseableSyntaxSubtreeFacts/1/2/2,propagateEraseableSyntaxSubtreeFacts/2/2/3,propagateSubtreeFacts/2/2/4;2078=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2,IfElse/1/1/3;2087=propagateSubtreeFacts/1/3/1,propagateSubtreeFacts/2/3/2,propagateEraseableSyntaxListSubtreeFacts/1/1/3,propagateNodeListSubtreeFacts/1/1/4,propagateEraseableSyntaxSubtreeFacts/1/2/5,propagateEraseableSyntaxSubtreeFacts/2/2/6,propagateSubtreeFacts/3/3/7,IfElse/1/2/8,IfElse/2/2/9;2103=propagateSubtreeFacts/1/1/1,propagateEraseableSyntaxListSubtreeFacts/1/1/2,propagateNodeListSubtreeFacts/1/2/3,propagateNodeListSubtreeFacts/2/2/4;2136=propagateSubtreeFacts/2/2/1;2143=propagateSubtreeFacts/1/1/1,propagateNodeListSubtreeFacts/1/1/2;2151=propagateSubtreeFacts/1/2/1,propagateSubtreeFacts/2/2/2;2163=propagateSubtreeFacts/1/2/1,propagateSubtreeFacts/2/2/2;2177=propagateSubtreeFacts/2/2/1;2185=propagateSubtreeFacts/2/2/1;2200=propagateSubtreeFacts/1/3/1,propagateSubtreeFacts/2/3/2,propagateSubtreeFacts/3/3/3,IfElse/1/1/4;2207=propagateSubtreeFacts/2/2/1;2225=propagateEraseableSyntaxListSubtreeFacts/1/1/1,propagateNodeListSubtreeFacts/1/1/2,propagateEraseableSyntaxSubtreeFacts/1/2/3,propagateEraseableSyntaxSubtreeFacts/2/2/4,propagateSubtreeFacts/1/1/5;2239=propagateSubtreeFacts/1/2/1,propagateEraseableSyntaxListSubtreeFacts/1/1/2,propagateNodeListSubtreeFacts/1/1/3,propagateEraseableSyntaxSubtreeFacts/1/2/4,propagateEraseableSyntaxSubtreeFacts/2/2/5,propagateSubtreeFacts/2/2/6;2244=propagateSubtreeFacts/1/1/1;2253=propagateSubtreeFacts/1/3/1,propagateSubtreeFacts/2/3/2,propagateEraseableSyntaxSubtreeFacts/1/3/3,propagateEraseableSyntaxListSubtreeFacts/1/1/4,propagateNodeListSubtreeFacts/1/1/5,propagateSubtreeFacts/3/3/6,propagateEraseableSyntaxSubtreeFacts/2/3/7,propagateEraseableSyntaxSubtreeFacts/3/3/8,IfElse/1/2/9,IfElse/2/2/10;2258=propagateSubtreeFacts/1/1/1;2262=propagateSubtreeFacts/1/2/1,propagateEraseableSyntaxSubtreeFacts/1/2/2,propagateEraseableSyntaxSubtreeFacts/2/2/3,propagateSubtreeFacts/2/2/4;2266=propagateSubtreeFacts/1/1/1;2270=propagateSubtreeFacts/1/1/1;2303=propagateSubtreeFacts/1/4/1,propagateSubtreeFacts/2/4/2,propagateSubtreeFacts/3/4/3,propagateSubtreeFacts/4/4/4,IsPrivateIdentifier/1/1/5,IfElse/1/1/5;2323=propagateEraseableSyntaxListSubtreeFacts/1/1/1,propagateNodeListSubtreeFacts/1/1/2,propagateEraseableSyntaxSubtreeFacts/1/2/3,propagateEraseableSyntaxSubtreeFacts/2/2/4,propagateSubtreeFacts/1/1/5,ModifierFlags/1/1/6,IfElse/1/1/6;2333=propagateSubtreeFacts/1/3/1,propagateSubtreeFacts/2/3/2,propagateEraseableSyntaxListSubtreeFacts/1/1/3,propagateNodeListSubtreeFacts/1/1/4,propagateEraseableSyntaxSubtreeFacts/1/2/5,propagateEraseableSyntaxSubtreeFacts/2/2/6,propagateSubtreeFacts/3/3/7,IfElse/1/2/8,IfElse/2/2/9;2361=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2;2373=propagateSubtreeFacts/2/2/1,propagateEraseableSyntaxListSubtreeFacts/1/1/2,propagateNodeListSubtreeFacts/1/1/3,IfElse/1/1/4;2381=propagateEraseableSyntaxListSubtreeFacts/1/1/1,propagateNodeListSubtreeFacts/1/1/2;2401=propagateSubtreeFacts/2/3/1,propagateEraseableSyntaxListSubtreeFacts/1/1/2,propagateSubtreeFacts/3/3/3;2417=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2;2421=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2;2437=propagateEraseableSyntaxListSubtreeFacts/1/1/1;2501=propagateNodeListSubtreeFacts/1/1/1,propagateSubtreeFacts/2/2/2;2509=propagateSubtreeFacts/2/2/1;2513=propagateEraseableSyntaxListSubtreeFacts/1/1/1,propagateSubtreeFacts/2/2/2;2517=propagateEraseableSyntaxListSubtreeFacts/1/1/1,propagateSubtreeFacts/2/2/2;2533=propagateSubtreeFacts/2/2/1;3030=IsStringOrNumericLiteralLike/1/1/1,literalIsName/1/1/1,IsPrivateIdentifier/1/1/2;3304=NewTextRange/1/1/1;3352=visit/2/5/2,visit/3/5/2,visit/4/5/4,visit/5/5/4,visitNodeList/1/1/5")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/ast_generated.go", "ast_generated.cs", "ANMCGADoAZgJgoKmoqailKQACBqCgoKCpqKmogAHGIKCgoKmoqaiAAoegoKCgqaigpSmgqayxqKmgqiiAAgagoKCpqKClKaCprK2oqaCpqIACBqCgoKmooKUpoKmsraipqIABhaCgqaCpqIACh6CgoKCgqaigpSmgqay1qKmgqqiAAgagoKCgqaigpSmgqayxqKmgqiiAAgagoKCgqaigpSmgqayxqKmgqiiAAsggoKCgoKCpqKClKaCrLLmoqaCrKIADCKCgoKCgoKmooKUpoKssuaipqKmogAHGIKCgqaigpSmgqaytqKmogAHGIKCgqaigpSmgqaytqKmogAIGoKCgqaigpSmgqaytqKmogAJHIKCgoKmooKUpoKmssaipoKoogAJHIKCgoKmooKUpoKmssaipoKoogAJHIKCgqaigpSmgqaytqKmgqaiAAoegoKCgqaigpSmgqayxqKmgqiipqIACBqCgoKmooKUpoKmsraipoKmogAKHoKCgoKCpqKClKaCprLWoqaCqqIACh6CgoKCpqKClKaCprLGoqaiAAYWgoKmgqaiAAgagoKCgqaigpSmgqayxqKmgqiiAAcYgoKCpqKClKaCprK2oqaCpqIACh6CgoKCpqKClKaCprK2oqaCpqIACRyigoKCprKClKaCprLGoqaiAA0kooKCgoKCprKClKaCrLLmoqaCpqIACBqCgoKCgqaigpSmgqaytqKmogAIGoKCgqaigpSmgqaytqKmoqaiAA4msoKCgoKCgoKmwoKUpoIAAhCyAAgGoqaCpqIADiaigoKCgoKmsoKUpoKssuaipoKmogAIGqKCgqaygpSmgqaytoKmogANJLKCgoKCgoKCgoKmwoKUpoIAAhSyAAoGoqaCpqIACBqygoKCgoKCpsKClKaCrrL2oqaCpqIACBqygoKCgoKCpsKClKaCrrL2oqaCpqIACRyCgoKCpqKClKaCprK2oqaiAA4msoKCgoKCgqbCgpSmgq6y9qKmgqaiAA4msoKCgoKCprKCgoKCgqbCgpSkpMamgqyy5qKUpKTYgqaipqIACh6igoKCprKClKaCprLGoqaCpqIADCKygoKCgqbCgpSmgqay1qKmgqaiAAgagoKCpqKClKaCprK2oqaCpqIABhaCgqaCpqIABxiCgqaCpqIADCKigoKCgoKmooKCgoKCprKClKSkxqaCrLLmopSkpNiCrKKmogAHGIKCgqaigpSmgqaytqKmgqaiAAkcooKCprKClKaCprK2oqaCpoKmogAIGoKCgqaigpSmgqaytqKmgqaiAAwiooKCgoKCprKClKaCprLWoqaiAAoesoKCgqbCgpSmgqayxqKmgqaiAAgaooKCprKClKaCprK2oqaCpoKmogAIGoKCgqaigpSmgqaytqKmgqaiAAwiooKCgoKmsoKUpoKmssaipoKmogAKHoKCgoKCpqKClKaCprLWoqaiAAoegoKCgoKmooKUpoKmstaipqIADCKigoKCgoKCgqaygpSmggACELIACAaipqIABhaygoKCgoKCgoKmwoKUpoIAAhKyAAkGoqaCpqIABhaygoKCgoKCgoKmwoKUpoIAAhKyAAkGoqaCpqIADCKigoKCgqaygpSmgqay1qKmogALILKCgoKCgoKCpsKClKaCAAIQsgAIBqKmgqaiAA0ksoKCgoKCgoKCgoKmwoKUpoIAAhayAAsGoqaCpqIADCKygoKCgoKCpsKClKaCrrL2oqaCpqIADCKygoKCgoKCpsKClKaCrrL2oqaCpqIACBqCgqaCpqIADSSigoKCprKClKaCprLGoqaiAAYWgoKmgqaiAAcYgoKmoqailKQABhaCgoKCgqaipqIABhaCgoKCgqaipqIABhaCgoKCgqaipqIABhaCgoKCgqaipqIACBqCgoKCgqaipqIADSSigoKCgoKCprKClKaCrrL2oqaiAAgagoKCgqaigpSmgqaytqKmgqaiAAgagoKCgqaigpSmgqaytqKmgqaiAAgagoKCgqaigpSmgqayxqKmogAMIqKCgoKCgoKCgqaygpSmggACErIACQaipqIADSSygoKCgoKCgoKCpsKClKaCAAIUsgAKBqKmgqaiAAgagoKCgqaigpSmgqayxqKmogAIGoKCgoKmooKUpoKmssaipqIADCKCgoKCgoKCpqKClKaCrrL2oqaCrqIACyCigoKCgoKCprKClKaCprLWoqaCpqIACyCCgoKCgoKCpqKClKaCprLWoqaCqqIADCKCgoKCgoKCgqaigpSmgqyy5qKmogAKHoKCgoKCpqKClKaCprLWoqaiAAoeooKCgqaygpSmgqaytqKmgqaiAAcYgoKCgoKmooKUpoKmsraipqIABxiCgoKmooKUpoKmsraipqIACRyCgoKCpqKClKaCprLGoqaCqKIACBqCgoKCpqKClKaCprLGoqaCqKIACyCCgoKCgoKCgqaigpSmgqyy5qKmogAHGIKCgqaigpSmgqaytqKmgqaiAAkcgoKCgqaigpSmgqaytqKmgqaiAAoegoKCgqaigpSmgqaytqKmgqaiAAkcgoKCpqKClKaCprK2oqaiAAwisoKCgoKCgqbCgpSmgq6y9qKmgqaiAA0ksoKCgoKCgoKmwoKUpoIAAhCyAAgGoqaCpqIABxiCgoKmooKUpoKmsraipoKmogAHGIKCgqaigpSmgqaytqKmgqaiAAcYgoKCpqKClKaCprK2oqaCpqIABxiCgoKmooKUpoKmsraipqIACBqCgoKCpqKClKaCprLGoqaiAAYWgoKmoqailKQABhaCgoKmooKUpoKmsraipqIABhaCgoKmooKUpoKmsraipqIACyCCgoKCgoKmooKUpoKssuaipqIACBqCgoKCpqKClKaCprK2oqaiAAcYgoKCpqKClKaCprK2oqaiAAcYgoKCpqKClKaCprK2oqaiAAgagoKCgqaigpSmgqayxqKmogAHGIKCgoKmooKUpoKmssaipqIACRyCgoKCpqKClKaCprLGoqaiAAcYgoKCpqKClKaCprK2oqaiAAYWgoKmgqaiAAkcgoKCgoKmooKUpoKmstaipqIACRyigoKCprKClKaCprLGoqaCqIKmogAKHoKCgoKCpqKClKaCprK2oqaCpqIABxiCgoKCpqKClKaCprLGoqaiAA4mgoKCgoKCgoKmooKUpoIAAhCyAAgGoqaiAAgagoKCpqKClKaCprK2oqaiAAcYgoKCpqKClKaCprK2oqaiAAsgooKCgoKCprKClKaCrLLmoqaCpqIABxiCgoKmooKUpoKmsraipqIABxiCgoKmooKUpoKmsraipqIABxiCgoKmooKUpoKmsraipqIABhaCgoKCgqaigpSmgqay1qKmogAGFqKCgoKCgqaygpSmgqyy5qKmogAHGIKCgoKCgqaipqIABxiCgoKCgoKmoqaiAAcYgoKCgoKCpqKmogAIGoKCgoKmooKUpoKmssaipqIACBqCgoKCpqKClKaCprLGoqaiAAkcgoKCgoKmooKUpoKmsraipqIABxiCgoKmooKUpoKmsraipoKmogAKHoKCgoKCpqKClKaCprLWoqaiAAkcgoKCpqKClKaCprK2oqaiAAkcooKCgqaygpSmgqayxqKmgqaiAAoegoKCgoKmooKUpoKmstaipqIACh6CgoKCgqaigpSmgqay1qKmogAKHoKCgoKCpqKClKaCprLWoqaiAAYWgoKmgqaiAAYWgoKmgqaiAAoeooKCgqaygpSmgqayxqKmgqaiAAgagoKCpqKClKaCprK2oqaiAAcYgoKCpqKClKaCprK2oqaiAAgagoKCgqaigpSmgqayxqKmogAIGoKCgoKCpqKmogAHGIKCgqaigpSmgqaygqaipqIACBqCgoKCpqKClKaCprLGoqaiAAcYgoKCpqKClKaCprK2oqaiAAcYgoKCpqKClKaCprK2oqaiAAcYgoKCpqKClKaCprK2oqaiAAYWgoKmgqaiAAcYgoKCpqKClKaCprK2oqaiAAcYgoKCpqKClKaCprK2oqaiAAcYgoKCgoKmooKUpoKmstaipqIABhaCgoKCpqKClKaCprLGoqaiAAgagoKCgoKCpqKClKaCrLLmoqaiAAcYgoKCgoKmooKUpoKmstaipqIABhaCgoKCpqKClKaCprLGoqaiAAYWgoKCgqaigpSmgqayxqKmogAGFoKCgoKmooKUpoKmssaipqIABhaCgoKCpqKClKaCprLGoqaiAAYWgoKCgqaigpSmgqayxqKmogAGFoKCgoKmooKUpoKmssaipqIABxiCgoKCgqaigpSmgqay1qKmogAHGIKCgoKCpqKClKaCprLWoqaiAAcYgoKCgoKmooKUpoKmstaipqIABxiCgoKCgqaigpSmgqay1qKmogAHGIKCgoKCpqKClKaCprLWoqaiAAcYgoKCgoKmooKUpoKmstaipqIACRyCgoKCgoKCpqKClKaCrrL2oqaiAAgaooKCgoKCprKClKaCrLLmoqaCpqIABxiCgoKCgqaigpSmgqay1qKmogAIGqKCgoKCgqaygpSmgqyy5qKmgqaiAAgagoKCgoKmooKUpoKmstaipqIABxiigoKmsoKUpoKmsraipoKmoq6iAA8qsoKCgoKCgqbCgpSmgqyy5qKmgqaiAA0ksoKCgoKCpsKClKaCprLWoqaCpqIADSSigoKCgoKCprKClKaCrLLmoqaiAAoegoKCgoKCgqaigpSmgqyy5qKmogAMIqKCgoKCprKClKaCprLGoqaCpqIADCKigoKCgqaygpSmgqayxqKmgqaiAAYWgoKCgqaipqIABxiigoKCgqaygpSmgqaytqKmgqaiAAcYooKCgoKmsoKUpoKmsraipoKmogAHGKKCgoKCprKClKaCprK2oqaCpqIADSSygoKCgoKCpsKClKaCrrL2oqaCpqIACBqCgoKCpqKClKaCprLGoqaCqKIACRyCgoKCpqKClKaCprKCpqKmogAKHqKCgoKCgoKCprKClKaCpoKmoqaCpqKmoq6ClKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkAAQQgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKugpSkpoKmgpSkpoKmgqaClKSmgpSkpoKUpKaCpoKUpKaCpoKUpKaClKSmgpSkpoKUpKaClKSmgpSkpoKUpKaClKSmgpSkpoKUpKaClKSmgpSkpoKUpKaClKSmgpSkpoKUpKaClKSmgpSkpoKUpKaClKSmgpSkpoKUpKaClKQ=", "6858-6858:1;8621-8621:1", "", "688=propagateSubtreeFacts/2/2/1;856=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2;907=propagateSubtreeFacts/2/2/1;958=propagateSubtreeFacts/2/2/1;995=visit/2/4/1,visit/3/4/2,visit/4/4/3;1016=propagateSubtreeFacts/2/4/1,propagateSubtreeFacts/3/4/2,propagateSubtreeFacts/4/4/3;1054=visit/2/4/1,visit/3/4/2,visit/4/4/3;1262=propagateSubtreeFacts/2/2/1;1314=propagateSubtreeFacts/2/2/1;1417=propagateNodeListSubtreeFacts/1/1/1;1527=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2;1646=propagateSubtreeFacts/2/2/1;1839=visit/2/4/1,visit/3/4/2,visit/4/4/3;2005=visit/1/5/1,visit/2/5/2,visit/3/5/3,visit/4/5/4,visit/5/5/5;2071=visit/2/4/1,visit/3/4/2,visit/4/4/3;2186=visit/1/5/1,visit/2/5/2,visitNodeList/1/2/3,visitNodeList/2/2/4,visit/3/5/5,visit/4/5/6,visit/5/5/7;2251=visit/1/1/1,visitNodeList/1/3/2,visitNodeList/2/3/3,visitNodeList/3/3/4;2313=visit/1/1/1,visitNodeList/1/3/2,visitNodeList/2/3/3,visitNodeList/3/3/4;2428=visit/1/1/1,visitNodeList/1/3/2,visitNodeList/2/3/3,visitNodeList/3/3/4;2518=visit/1/2/1,visitNodeList/1/1/2,visit/2/2/3;2825=visit/1/3/1,visit/2/3/2,visit/3/3/3;2857=propagateSubtreeFacts/1/3/1,propagateSubtreeFacts/2/3/2,propagateSubtreeFacts/3/3/3;3441=visitNodeList/1/2/1,visitNodeList/2/2/2,visit/1/3/3,visit/2/3/4,visit/3/3/5;3500=visit/1/4/1,visitNodeList/1/2/2,visitNodeList/2/2/3,visit/2/4/4,visit/3/4/5,visit/4/4/6;3564=visit/1/4/1,visitNodeList/1/2/2,visitNodeList/2/2/3,visit/2/4/4,visit/3/4/5,visit/4/4/6;3688=visit/1/3/1,visit/2/3/2,visitNodeList/1/2/3,visitNodeList/2/2/4,visit/3/3/5;3760=visit/1/6/1,visit/2/6/2,visit/3/6/3,visitNodeList/1/2/4,visitNodeList/2/2/5,visit/4/6/6,visit/5/6/7,visit/6/6/8;3830=visit/1/4/1,visit/2/4/2,visit/3/4/3,visit/4/4/4;3896=visit/1/4/1,visit/2/4/2,visit/3/4/3,visit/4/4/4;4205=visit/1/4/1,visit/2/4/2,visit/3/4/3,visit/4/4/4;4414=visitNodeList/1/2/1,visitNodeList/2/2/2,visit/1/4/3,visit/2/4/4,visit/3/4/5,visit/4/4/6;4482=visit/1/5/1,visit/2/5/2,visitNodeList/1/2/3,visitNodeList/2/2/4,visit/3/5/5,visit/4/5/6,visit/5/5/7;4640=visit/2/5/1,visit/3/5/2,visit/4/5/3,visit/5/5/4;4662=propagateSubtreeFacts/2/5/1,propagateSubtreeFacts/3/5/2,propagateSubtreeFacts/4/5/3,propagateSubtreeFacts/5/5/4;4781=propagateSubtreeFacts/2/3/1,propagateSubtreeFacts/3/3/2;4821=visit/2/2/1,visitNodeList/1/2/2,visitNodeList/2/2/3;5086=propagateNodeListSubtreeFacts/1/1/1;5137=propagateSubtreeFacts/2/2/1;5176=visit/2/3/1,visitNodeList/1/1/2,visit/3/3/3;5434=visit/1/4/1,visit/2/4/2,visit/3/4/3,visit/4/4/4;5502=visit/1/5/1,visit/2/5/2,visit/3/5/3,visit/4/5/4,visit/5/5/5;5909=visit/2/4/1,visit/3/4/2,visit/4/4/3;6369=propagateSubtreeFacts/2/2/1;6514=visit/2/5/1,visit/3/5/2,visit/4/5/3,visit/5/5/4,visitNodeList/1/1/5;6662=visit/2/4/1,visit/3/4/2,visit/4/4/3;6897=visitNodeList/1/2/1,visitNodeList/2/2/2,visit/1/1/3;8200=visit/2/2/1,visitNodeList/1/2/2,visitNodeList/2/2/3;8859=visit/2/4/1,visit/3/4/2,visit/4/4/3,visitNodeList/1/1/4;8914=visit/2/3/1,visit/3/3/2,visitNodeList/1/1/3;9020=visit/2/3/1,visit/3/3/2,visitNodeList/1/1/3;9194=visit/1/3/1,visit/2/3/2,visit/3/3/3;9322=visit/1/3/1,visit/2/3/2,visit/3/3/3;9376=visit/2/3/1,visit/3/3/2,visitNodeList/1/1/3;9738=visit/1/4/1,visit/2/4/2,visit/3/4/3,visit/4/4/4;9811=propagateSubtreeFacts/2/2/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/deepclone.go", "deepclone.cs", "/IKClIKCgpSUiIKUyoKUgoKClJSCgoLGpoKUgoKClJSCgoLGqKaCpqKCgoKUpoI=", "9-25:1;28-46:2;47-65:3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/diagnostic.go", "diagnostic.cs", "AC50goKCgoKCgoKCgoKCgoKCgpSgooKCgpSigoKmooKmsoKUpqKCprKClKaCgqaCgpS4goKUuoKClIKClIKChJSCgoKCgpSClJSClKYAABoADh4AABYADBqyAAwasoKUpqKuggAUKrKClIKCgpSCgriClIKUgpSmlIKCgpSClIKUAAgSooKClO6ygpSCgpSUgpSmooKUpoKCgpSmooKUprKCgoKUpqKClIKCgpSCpqKClKaygpSosoKUAAIUooKUgpSmsoKUqoKCgpSCgoKmpoKCgoKUgoKCuKaCgoKUgoKCpqaygpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpQ=", "", "", "187=NewAdHocMessage/1/1/5;204=Code/1/1/3,Category/1/1/4,Key/1/1/6,StringifyArgs/1/1/7,ReportsUnnecessary/1/1/8,ReportsDeprecated/1/1/9;314=Loc/1/1/2,Code/1/1/3;409=RelatedInformation/1/2/1,RelatedInformation/2/2/1,EqualFunc/1/1/1;419=Loc/1/2/1,Loc/2/2/1,Code/1/2/2,Code/2/2/2,Category/1/2/3,Category/2/2/3,Source/1/2/4,Source/2/2/4,getDiagnosticMessageIdentity/1/2/5,getDiagnosticMessageIdentity/2/2/5,MessageArgs/1/2/6,MessageArgs/2/2/6,Equal/1/1/6,MessageChain/1/2/7,MessageChain/2/2/7,EqualFunc/1/1/7;441=MessageArgs/1/2/1,MessageArgs/2/2/1,Equal/1/1/1,MessageChain/1/2/2,MessageChain/2/2/2,EqualFunc/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/flow.go", "flow.cs", "ACtkgoKCgoKmggAIFoKCgoI=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/functionflags.go", "functionflags.cs", "AAwaooKUgoKUgqSClKSCtoKU")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/kind_stringer_generated.go", "kind_stringer_generated.cs", "7oaCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCypSCgoKU")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/parseoptions.go", "parseoptions.cs", "ABMmooKmlqaq2siUqIKUpqKmooKmgIK2gqaCgriCpqaigoKmpqKqgoKUpoKCgoKCgpSUgqaCrIKUgoKClIKUgoKUlJQ=", "111-117:1;133-145:1", "", "35=isFileForcedToBeModuleByFormat/1/1/2;107=IsImportEqualsDeclaration/1/1/1,AsImportEqualsDeclaration/1/1/1,IsExternalModuleReference/1/1/1,IsImportDeclaration/1/1/2,IsExportAssignment/1/1/2,IsExportDeclaration/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/positionmap.go", "positionmap.cs", "ABNQgoKCgoKCgpSCgoKUgoKUgqqCqIKClpKCgoKUpoSUqIKCmJKCgoKClKaClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/precedence.go", "precedence.cs", "ACX6AqKUpKSkyqKCgoKCgpQACBiClKSmpKSUAAIkpgAFFKaogpSmgpSogpSoqAACMqimyoKUpKSkpKSkpqSkpKSoqKKCpIKkgqSCpIKkgpSugqQAEIAEopSkpKSkpKSGlKSqAAI+pA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/subtreefacts.go", "subtreefacts.cs", "AEOyAYKmgqaCgoKClKaCpqKClKaigpSCgpSmgoKU")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/symbol.go", "symbol.cs", "ABUugqaCgpSCqIKClAAbQKKClKiCpoKClK6CgpSClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/utilities.go", "utilities.cs", "ABYsgoKEgoKmpoKChIKCpqaigpSmgqaCpqKooqiCqKKmgqiCpoKCgpSClKaypqKmgqaCpqKCgpamooKUpqKCgpSmopqkpqIAARKkpqKmoq6CqqKCgpSClKSClKSClKSClKS0tIKUtIKUtNqCpoKmoqaipqKCgoKClMqipqKapKaipqKmopykqKKClqSkpKSkpqKCpqKmoqailKSmgqaigoKUqKKCmramoqiCAAIYooKsoqaipqKCpoIAARCkqIKmggABEKSogqaCAAEUpKiCpqKmgqainKSmqKKmggABEKSopKaCAAEQpKikpoKmgqaipqKmogABEqSmopSkpqKmooKoogABEqSmop6kpqKmgqaipqKcpKaCpoIAAR6krqKmggABKKSuoq6igqqigpSClKiipoKmgoKmggABJqSmoqaCpqKClIKmogASLqKUpKSkpKSklKTWqKKCgpSmqIKmooKUpoKoooKUqKKClKiigoKUlKYACQyGmoKClIKCgoKmpoKCgoKWoqiigoKUlKaygoKCgoKCgoKUppSoooKClJQACBaCgpSoooKUpKSUpqKCgpSUpoKUpKSkpKSkpKSkpKSkpKSkpKaCgoKUpqKmgqaCpoSmogABGqSmogABFKSmopykpqIAATakpqIAARCkpqKmgqqCgoKUqKSUpqKClKaigoKClIKClIKUpqKCgoKUgoKUgpSogqiCqIKCgoKCgsqsgqqCgpiCgqaogqiClKSogqaigpSmooKClKaipqKmooKUqKKoopSkyKKqoqaipqKmooKUpKaCpqKmoqaipqKmoqaiqqKsgoKCpqaipoKqopSClKSClKSmooKUpoKmgoKUgoKUpqKEpKaCgpSCgpSClKaklJSCgpSkpKSCgpSkpqKCgpSkpIKClKSkgoIACAqCgtgADDKilIKCgoKUhJSCpoTYgoKClMamooKKpgACFoKCpqKClLS0pKaCpqKqoqaipqKUpKSmsoKCgpamoqaCgqqCgqaCgoKUgoKUpqKmoqiypoKmhKaigoKUpqKmqJSkgqSmoqaipoKmgqaCgoKUqKKClKaigpSqgoKCgoK4pqKUpKSkpqKClAACFIKmpIKCgqaCpqKCgoKUlIKUtIaChsaCzNqigpS0gpSkpoaChtimooKCgoKClIKmpoKmgqaipoKmgqyCpqKmoqailKSClKSkpIKUpKailKSmopSkpKSmooKCgoKCuKaiAAISpqSkgpSkpIKUpKTYooKUqKSCpIKkpKSkyKKCgpSYpKSkpIKClIKUpKSmooKClIIAAhKClJSkqqSkpoKCqoKmoqaipqKClIKmoqaipqKUpIKUpKSkpKaCgqailqSCxqSmoqaipqKmgoKClLamoqqimKikAAoaopQAAiKupKaCgoKUAAQWqKamoqaCpqKClIKUpqKClIKUpoIAAhaCqoKClIIACRiCpqKCgqS4goKUgoKClJSCgoKmpJSkgsaCxoKCgoKCgoKClIKmxoKCooKUpIKkgqSUpKSmooKElIKCgoKCgoKClIKUiriCuqaCgqiygoKUgoKUpqKmopSkpqKmoqailKSmooKCpqaigoKmpqKUpKSkpqKUgoLGpIKCxrSmoqailIKkpoKCgoKCgoKmpqKCgpSmgoKUhpSGlKaCgp6k3qKClAACJqKWpKSkpJTWpqKogoKCgoKCgoK4goKCgpSmgpS4oqaygoKCgoKUlIKCgpSClIKUpqasgoKCgoKClIKClIKCqIKUrKKClIKClIKUpqKCgqamooKCgpSKgoKUgpSU5qKClKaigoKCgrimooKCpqyigpSmgqaigpSClIKClIKmqqKClIKCgqamooKCpqaiprKClKaipqKClKailKSkpKailKSCpKSmgqailKSAgtaAgtamoqailqSkpqKUpKaCpqKClKaCpqKClIKUqIKmgqiCpqKClKaimKSmoqailqSmopikyKKUpMiinKSCgpTIgqaCpoKCgpSmoqiigpSCgpSoooKUqqKmoq6igpSCgpSmooKUgpSClKaipqKWpIKClIKCgpSUpKaCpqKUpKSkpqKClJSkpqKClIKUtLS0goKUpqKmgqaipqKCpoKCgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUpqSCgoKmprKUAA0SAA8UAAcQAAgSAAgSAAkUABUaAA8UABEWABEW7gATGAARFgANEtwAExgADRIADRIABxDuAA0SAAcQAAcQAAsQAA0SpqIAARikyIKmooKClKaiqqKUpKSkyKKqoqaipqKClKaigpSmooKUpqKClKaigpSmgqaCpoKmgqaCpoKmjoKClJSEgqamooKUpKSkpqKCgpSmoqaCpqKUpKSkpMiCpoKCgpSmsqaiqqKogqaCAAcQgtyCpoKmgoKUpKTcgp6kyKKmopimpKailKTOogAAIqaCAAEYqKaopoymhAACEKainIKIgpTOgoiClM6mgoKUAAISooKUhoKCgoKUgoLcpqKmoqailKSkpKairKKsgoKClKqCgoKWgpSClKyigpakgtimgqainKSkgpSClKTIpAABHqbIgqaCpqKmsoKUgpSClKaipqKClIKmopSkpIKUpIKUgpSkpqKClIKYpqSEgpSGgoK4poKmooKCpqiigoKCgpSCmJSmgqaCpsSClJampqiogpaqpoKClIKmsoKCgoKCgoKUgpSClIKUgpSCgoKUgrimgqaCpqKUrKgACxaigoKCgpSWgoKCgriCgoKClIKmgoKCgoKmgoK4AAcQooSmgoKCgoKUgoKmpqKUgqQAAhaigpSClIKUprKClJSkpKampqKuoqyirqKCgoKClIKCgsqmooKClIKCgpSUgsqCqKKqopSkpKSkpKSU1qSuoqai", "885-894:1;1159-1169:1;2221-2223:1;2434-2447:1;2505-2505:1;2640-2652:1;2718-2724:1;3622-3624:1;3835-3844:1;4059-4061:1;4066-4068:1;4242-4242:1;4279-4281:1;4384-4386:1;4390-4392:2;4571-4577:1", "", "129=IsLeftHandSideExpression/1/1/1;419=IsOptionalChainRoot/1/1/1,Expression/1/1/2;744=Expression/1/1/1;1310=IsDeclaration/1/1/2;1380=Expression/1/2/1,Name/1/1/1,IsIdentifier/1/1/1,Expression/2/2/1,IsBindableStaticNameExpression/1/1/1,IsBindableStaticElementAccessExpression/1/1/2;1386=Expression/1/3/1,Expression/2/3/2,IsEntityNameExpression/1/1/2,Expression/3/3/3,IsBindableStaticAccessExpression/1/1/3;1455=IsHeritageClause/1/1/1,IsClassLike/1/1/1;1572=GetElementOrPropertyAccessName/1/1/1;1579=Expression/2/2/1,IsInJSFile/2/2/1,IsEntityNameExpressionEx/2/2/1;1642=IsPropertyAccessEntityNameExpression/1/1/1,isElementAccessEntityNameExpression/1/1/2;1678=Expression/1/2/1,Expression/2/2/1,HasSamePropertyAccessName/1/1/1;1812=AsTypeReferenceNode/1/1/1,IsHeritageClause/1/1/2;2208=IsJSDocImplementsTag/1/1/1,IsJSDocAugmentsTag/1/1/2;2759=FileExtensionIsOneOf/1/1/2;2762=FileExtensionIsOneOf/1/1/2;2949=GetPragmaArgument/1/1/4;3030=Type/1/1/1,IsRequireCall/1/1/2;3361=IsPartOfTypeQuery/1/1/1,isIdentifierInNonEmittingHeritageClause/1/1/2,isPartOfPossiblyValidTypeOrAbstractComputedPropertyName/1/1/3,IsExpressionNode/1/1/4,isShorthandPropertyNameUseSite/1/1/4;3577=AsTypeParameterDeclaration/1/4/1,Name/1/1/3,AsTypeParameterDeclaration/2/4/4,AsTypeParameterDeclaration/3/4/5,AsTypeParameterDeclaration/4/4/6;3591=AsParameterDeclaration/1/2/1,AsParameterDeclaration/2/2/3,Name/1/1/4,QuestionToken/1/1/5,Type/1/1/6,Initializer/1/1/7;3607=AsConstructorTypeNode/1/1/1,TypeParameterList/1/1/3,ParameterList/1/1/4,Type/1/1/5;3615=AsPropertySignatureDeclaration/1/1/1,Name/1/1/3,PostfixToken/1/1/4,Type/1/1/5,Initializer/1/1/6;3624=AsPropertyDeclaration/1/1/1,Name/1/1/3,PostfixToken/1/1/4,Type/1/1/5,Initializer/1/1/6;3633=AsMethodSignatureDeclaration/1/1/1,Name/1/1/3,PostfixToken/1/1/4,TypeParameterList/1/1/5,ParameterList/1/1/6,Type/1/1/7;3643=AsMethodDeclaration/1/3/1,AsMethodDeclaration/2/3/3,Name/1/1/4,PostfixToken/1/1/5,TypeParameterList/1/1/6,ParameterList/1/1/7,Type/1/1/8,AsMethodDeclaration/3/3/9,Body/1/1/10;3665=AsConstructorDeclaration/1/2/1,TypeParameterList/1/1/3,ParameterList/1/1/4,Type/1/1/5,AsConstructorDeclaration/2/2/6,Body/1/1/7;3681=AsGetAccessorDeclaration/1/2/1,Name/1/1/3,TypeParameterList/1/1/4,ParameterList/1/1/5,Type/1/1/6,AsGetAccessorDeclaration/2/2/7,Body/1/1/8;3699=AsSetAccessorDeclaration/1/2/1,Name/1/1/3,TypeParameterList/1/1/4,ParameterList/1/1/5,Type/1/1/6,AsSetAccessorDeclaration/2/2/7,Body/1/1/8;3717=AsIndexSignatureDeclaration/1/1/1,ParameterList/1/1/3,Type/1/1/4;3724=AsFunctionExpression/1/3/1,AsFunctionExpression/2/3/3,Name/1/1/4,TypeParameterList/1/1/5,ParameterList/1/1/6,Type/1/1/7,AsFunctionExpression/3/3/8,Body/1/1/9;3744=AsArrowFunction/1/3/1,TypeParameterList/1/1/3,ParameterList/1/1/4,Type/1/1/5,AsArrowFunction/2/3/6,AsArrowFunction/3/3/7,Body/1/1/8;3762=AsClassExpression/1/2/1,Name/1/1/3,TypeParameterList/1/1/4,AsClassExpression/2/2/5,MemberList/1/1/6;3776=AsVariableStatement/1/2/1,AsVariableStatement/2/2/3;3782=AsFunctionDeclaration/1/3/1,AsFunctionDeclaration/2/3/3,Name/1/1/4,TypeParameterList/1/1/5,ParameterList/1/1/6,Type/1/1/7,AsFunctionDeclaration/3/3/8,Body/1/1/9;3802=AsClassDeclaration/1/2/1,Name/1/1/3,TypeParameterList/1/1/4,AsClassDeclaration/2/2/5,MemberList/1/1/6;3816=AsInterfaceDeclaration/1/2/1,Name/1/1/3,TypeParameterList/1/1/4,AsInterfaceDeclaration/2/2/5,MemberList/1/1/6;3830=AsTypeAliasDeclaration/1/1/1,Name/1/1/3,TypeParameterList/1/1/4,Type/1/1/5;3838=AsEnumDeclaration/1/1/1,Name/1/1/3,MemberList/1/1/4;3845=AsModuleDeclaration/1/2/1,AsModuleDeclaration/2/2/3,Name/1/1/4,Attributes/1/1/5,Body/1/1/6;3859=AsImportEqualsDeclaration/1/2/1,IsTypeOnly/1/1/3,Name/1/1/4,AsImportEqualsDeclaration/2/2/5;3867=AsImportDeclaration/1/2/1,ImportClause/1/1/3,ModuleSpecifier/1/1/4,AsImportDeclaration/2/2/5;3875=AsExportAssignment/1/2/1,AsExportAssignment/2/2/3,Type/1/1/4,Expression/1/1/5;3887=AsExportDeclaration/1/3/1,IsTypeOnly/1/1/3,AsExportDeclaration/2/3/4,ModuleSpecifier/1/1/5,AsExportDeclaration/3/3/6;3959=IsTypeDeclaration/1/1/1,GetNameOfDeclaration/1/1/2;4140=IsTemplateLiteralKind/1/1/1,TemplateLiteralLikeData/1/1/1;4146=Initializer/1/1/1;4613=IsClassLike/1/1/1,HasAbstractModifier/1/1/1,HasAmbientModifier/1/1/1;4616=IsClassLike/1/1/1;4622=GetThisParameter/1/1/2;4820=AsJsxNamespacedName/3/4/1,Name/1/2/1,Text/3/4/1,AsJsxNamespacedName/4/4/1,Name/2/2/1,Text/4/4/1;4823=Expression/1/2/1,Expression/2/2/1,TagNamesAreEquivalent/1/1/1;4838=isArgumentOfElementAccessExpression/1/1/2,IsLiteralComputedPropertyDeclarationName/1/1/3;4844=AsElementAccessExpression/1/1/2;4894=Expression/1/1/1;4943=AsLiteralTypeNode/1/1/1,IsStringLiteralLike/1/1/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ast/visitor.go", "visitor.cs", "ABg4ooKUpoIAAhKCgqaCgoKCgpSCgqamAAISgoKmgoKUAAIWooKmgoKCpgACFqKCpoKCgqYAAhSCgqaCgoKmgoKUhMa0tpaCpoKClIK4uKiygqamooKUpqKClIKUpqKClKaigpSmooKUpqKClKaigpSmooKUpqKClKaigoKClKaClKSClA==")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using iter = go.iter_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using spanmap = go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("ast", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/ast")]
public static partial class ast_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface nodeData {}
    internal partial struct diagnosticLocationKey {}
    internal partial struct hasFileNameImpl {}
    internal partial struct newParentInChildrenSetter_state {}
    internal partial struct positionMapEntry {}
    [GoBoxViews] [GoValueClone("value")] internal partial struct sourceFileDataCell<T> {}
    internal partial struct sourceFileDataKey {}
    public partial interface HasFileName {}
    public partial interface NodeFactoryCoercible {}
    public partial interface SourceFileLike {}
    public partial struct AccessKind {}
    public partial struct AccessorDeclarationBase {}
    public partial struct AllAccessorDeclarations {}
    [GoBoxViews] public partial struct ArrayLiteralExpression {}
    [GoBoxViews] public partial struct ArrayTypeNode {}
    [GoBoxViews] public partial struct ArrowFunction {}
    [GoBoxViews] public partial struct AsExpression {}
    [GoBoxViews] public partial struct AwaitExpression {}
    [GoBoxViews] public partial struct BigIntLiteral {}
    [GoBoxViews] public partial struct BinaryExpression {}
    [GoBoxViews] public partial struct BindingElement {}
    [GoBoxViews] public partial struct BindingPattern {}
    [GoBoxViews] public partial struct Block {}
    public partial struct BodyBase {}
    [GoBoxViews] public partial struct BreakStatement {}
    [GoBoxViews] public partial struct CallExpression {}
    [GoBoxViews] public partial struct CallSignatureDeclaration {}
    [GoBoxViews] public partial struct CaseBlock {}
    [GoBoxViews] public partial struct CaseOrDefaultClause {}
    [GoBoxViews] public partial struct CatchClause {}
    public partial struct CheckFlags {}
    public partial struct CheckJsDirective {}
    [GoBoxViews] public partial struct ClassDeclaration {}
    public partial struct ClassElementBase {}
    [GoBoxViews] public partial struct ClassExpression {}
    public partial struct ClassLikeBase {}
    [GoBoxViews] public partial struct ClassStaticBlockDeclaration {}
    public partial struct CommentDirective {}
    public partial struct CommentDirectiveKind {}
    public partial struct CommentRange {}
    public partial struct CompositeBase {}
    [GoBoxViews] public partial struct ComputedPropertyName {}
    [GoBoxViews] public partial struct ConditionalExpression {}
    [GoBoxViews] public partial struct ConditionalTypeNode {}
    [GoBoxViews] public partial struct ConstructSignatureDeclaration {}
    [GoBoxViews] public partial struct ConstructorDeclaration {}
    [GoBoxViews] public partial struct ConstructorTypeNode {}
    public partial struct ContentMapperSourceFileInfo {}
    [GoBoxViews] public partial struct ContinueStatement {}
    [GoBoxViews] public partial struct DebuggerStatement {}
    public partial struct DeclarationBase {}
    [GoBoxViews] public partial struct Decorator {}
    [GoBoxViews] public partial struct DeleteExpression {}
    public partial struct Diagnostic {}
    [GoBoxViews] public partial struct DiagnosticsCollection {}
    [GoBoxViews] public partial struct DoStatement {}
    [GoBoxViews] public partial struct ElementAccessExpression {}
    [GoBoxViews] public partial struct EmptyStatement {}
    [GoBoxViews] public partial struct EnumDeclaration {}
    [GoBoxViews] public partial struct EnumMember {}
    [GoBoxViews] public partial struct ExportAssignment {}
    [GoBoxViews] public partial struct ExportDeclaration {}
    [GoBoxViews] public partial struct ExportSpecifier {}
    public partial struct ExportableBase {}
    public partial struct ExpressionBase {}
    [GoBoxViews] public partial struct ExpressionStatement {}
    [GoBoxViews] public partial struct ExpressionWithTypeArguments {}
    public partial struct ExternalModuleIndicatorOptions {}
    [GoBoxViews] public partial struct ExternalModuleReference {}
    public partial struct FileReference {}
    public partial struct FindAncestorResult {}
    public partial struct FlowFlags {}
    public partial struct FlowList {}
    public partial struct FlowNode {}
    public partial struct FlowNodeBase {}
    public partial struct FlowReduceLabelData {}
    public partial struct FlowSwitchClauseData {}
    [GoBoxViews] public partial struct ForInOrOfStatement {}
    [GoBoxViews] public partial struct ForStatement {}
    [GoBoxViews] public partial struct FunctionDeclaration {}
    [GoBoxViews] public partial struct FunctionExpression {}
    public partial struct FunctionFlags {}
    [GoBoxViews] public partial struct FunctionLikeBase {}
    [GoBoxViews] public partial struct FunctionLikeWithBodyBase {}
    public partial struct FunctionOrConstructorTypeNodeBase {}
    [GoBoxViews] public partial struct FunctionTypeNode {}
    [GoBoxViews] public partial struct GetAccessorDeclaration {}
    [GoBoxViews] public partial struct HeritageClause {}
    [GoBoxViews] public partial struct Identifier {}
    [GoBoxViews] public partial struct IfStatement {}
    [GoBoxViews] public partial struct ImportAttribute {}
    [GoBoxViews] public partial struct ImportAttributes {}
    [GoBoxViews] public partial struct ImportClause {}
    [GoBoxViews] public partial struct ImportDeclaration {}
    [GoBoxViews] public partial struct ImportEqualsDeclaration {}
    [GoBoxViews] public partial struct ImportSpecifier {}
    [GoBoxViews] public partial struct ImportTypeNode {}
    [GoBoxViews] public partial struct IndexSignatureDeclaration {}
    [GoBoxViews] public partial struct IndexedAccessTypeNode {}
    [GoBoxViews] public partial struct InferTypeNode {}
    [GoBoxViews] public partial struct InterfaceDeclaration {}
    [GoBoxViews] public partial struct IntersectionTypeNode {}
    public partial struct IterationStatementBase {}
    public partial struct JSDeclarationKind {}
    [GoBoxViews] public partial struct JSDoc {}
    [GoBoxViews] public partial struct JSDocAllType {}
    [GoBoxViews] public partial struct JSDocAugmentsTag {}
    [GoBoxViews] public partial struct JSDocCallbackTag {}
    public partial struct JSDocCommentBase {}
    [GoBoxViews] public partial struct JSDocDeprecatedTag {}
    [GoBoxViews] public partial struct JSDocImplementsTag {}
    [GoBoxViews] public partial struct JSDocImportTag {}
    [GoBoxViews] public partial struct JSDocLink {}
    [GoBoxViews] public partial struct JSDocLinkCode {}
    [GoBoxViews] public partial struct JSDocLinkPlain {}
    [GoBoxViews] public partial struct JSDocNameReference {}
    [GoBoxViews] public partial struct JSDocNonNullableType {}
    [GoBoxViews] public partial struct JSDocNullableType {}
    [GoBoxViews] public partial struct JSDocOptionalType {}
    [GoBoxViews] public partial struct JSDocOverloadTag {}
    [GoBoxViews] public partial struct JSDocOverrideTag {}
    [GoBoxViews] public partial struct JSDocParameterOrPropertyTag {}
    [GoBoxViews] public partial struct JSDocPrivateTag {}
    [GoBoxViews] public partial struct JSDocProtectedTag {}
    [GoBoxViews] public partial struct JSDocPublicTag {}
    [GoBoxViews] public partial struct JSDocReadonlyTag {}
    [GoBoxViews] public partial struct JSDocReturnTag {}
    [GoBoxViews] public partial struct JSDocSatisfiesTag {}
    [GoBoxViews] public partial struct JSDocSeeTag {}
    [GoBoxViews] public partial struct JSDocSignature {}
    public partial struct JSDocTagBase {}
    [GoBoxViews] public partial struct JSDocTemplateTag {}
    [GoBoxViews] public partial struct JSDocText {}
    [GoBoxViews] public partial struct JSDocThisTag {}
    [GoBoxViews] public partial struct JSDocThrowsTag {}
    public partial struct JSDocTypeBase {}
    [GoBoxViews] public partial struct JSDocTypeExpression {}
    [GoBoxViews] public partial struct JSDocTypeLiteral {}
    [GoBoxViews] public partial struct JSDocTypeTag {}
    [GoBoxViews] public partial struct JSDocTypedefTag {}
    [GoBoxViews] public partial struct JSDocUnknownTag {}
    [GoBoxViews] public partial struct JSDocVariadicType {}
    [GoBoxViews] public partial struct JsxAttribute {}
    [GoBoxViews] public partial struct JsxAttributes {}
    [GoBoxViews] public partial struct JsxClosingElement {}
    [GoBoxViews] public partial struct JsxClosingFragment {}
    [GoBoxViews] public partial struct JsxElement {}
    [GoBoxViews] public partial struct JsxExpression {}
    [GoBoxViews] public partial struct JsxFragment {}
    [GoBoxViews] public partial struct JsxNamespacedName {}
    [GoBoxViews] public partial struct JsxOpeningElement {}
    [GoBoxViews] public partial struct JsxOpeningFragment {}
    [GoBoxViews] public partial struct JsxSelfClosingElement {}
    [GoBoxViews] public partial struct JsxSpreadAttribute {}
    [GoBoxViews] public partial struct JsxText {}
    [GoBoxViews] public partial struct KeywordExpression {}
    [GoBoxViews] public partial struct KeywordTypeNode {}
    public partial struct Kind {}
    [GoBoxViews] public partial struct LabeledStatement {}
    public partial struct LeftHandSideExpressionBase {}
    public partial struct LiteralExpressionBase {}
    public partial struct LiteralLikeNodeBase {}
    [GoBoxViews] public partial struct LiteralTypeNode {}
    [GoBoxViews] public partial struct LocalsContainerBase {}
    public partial struct MappedDiagnosticDirective {}
    public partial struct MappedDiagnosticDirectivePolicy {}
    [GoBoxViews] public partial struct MappedTypeNode {}
    public partial struct MemberExpressionBase {}
    [GoBoxViews] public partial struct MetaProperty {}
    [GoBoxViews] public partial struct MethodDeclaration {}
    [GoBoxViews] public partial struct MethodSignatureDeclaration {}
    [GoBoxViews] public partial struct MissingDeclaration {}
    public partial struct ModifierFlags {}
    [GoBoxViews] public partial struct ModifierList {}
    public partial struct ModifiersBase {}
    [GoBoxViews] public partial struct ModuleBlock {}
    [GoBoxViews] public partial struct ModuleDeclaration {}
    public partial struct ModuleInstanceState {}
    public partial struct MutableNode {}
    [GoBoxViews] public partial struct NamedExports {}
    [GoBoxViews] public partial struct NamedImports {}
    public partial struct NamedMemberBase {}
    [GoBoxViews] public partial struct NamedTupleMember {}
    [GoBoxViews] public partial struct NamespaceExport {}
    [GoBoxViews] public partial struct NamespaceExportDeclaration {}
    [GoBoxViews] public partial struct NamespaceImport {}
    [GoBoxViews] public partial struct NewExpression {}
    [GoBoxViews] public partial struct NoSubstitutionTemplateLiteral {}
    public partial struct Node {}
    public partial struct NodeBase {}
    [GoBoxViews] public partial struct NodeDefault {}
    public partial struct NodeFactory {}
    public partial struct NodeFactoryHooks {}
    public partial struct NodeFlags {}
    public partial struct NodeId {}
    public partial struct NodeList {}
    public partial struct NodeVisitor {}
    public partial struct NodeVisitorHooks {}
    public partial struct NodeWithTypeArgumentsBase {}
    [GoBoxViews] public partial struct NonNullExpression {}
    [GoBoxViews] public partial struct NotEmittedStatement {}
    [GoBoxViews] public partial struct NotEmittedTypeElement {}
    [GoBoxViews] public partial struct NumericLiteral {}
    public partial struct ObjectLiteralElementBase {}
    [GoBoxViews] public partial struct ObjectLiteralExpression {}
    [GoBoxViews] public partial struct OmittedExpression {}
    public partial struct OperatorPrecedence {}
    public partial struct OperatorPrecedenceFlags {}
    [GoBoxViews] public partial struct OptionalTypeNode {}
    public partial struct OuterExpressionKinds {}
    [GoBoxViews] public partial struct ParameterDeclaration {}
    [GoBoxViews] public partial struct ParenthesizedExpression {}
    [GoBoxViews] public partial struct ParenthesizedTypeNode {}
    [GoBoxViews] public partial struct PartiallyEmittedExpression {}
    public partial struct PatternAmbientModule {}
    public partial struct PositionMap {}
    [GoBoxViews] public partial struct PostfixUnaryExpression {}
    public partial struct Pragma {}
    public partial struct PragmaArgument {}
    public partial struct PragmaArgumentSpecification {}
    public partial struct PragmaSpecification {}
    [GoBoxViews] public partial struct PrefixUnaryExpression {}
    public partial struct PrimaryExpressionBase {}
    [GoBoxViews] public partial struct PrivateIdentifier {}
    [GoBoxViews] public partial struct PropertyAccessExpression {}
    [GoBoxViews] public partial struct PropertyAssignment {}
    [GoBoxViews] public partial struct PropertyDeclaration {}
    [GoBoxViews] public partial struct PropertySignatureDeclaration {}
    [GoBoxViews] public partial struct QualifiedName {}
    [GoBoxViews] public partial struct RegularExpressionLiteral {}
    public partial struct RepopulateDiagnosticInfo {}
    public partial struct RepopulateDiagnosticKind {}
    [GoBoxViews] public partial struct RestTypeNode {}
    [GoBoxViews] public partial struct ReturnStatement {}
    [GoBoxViews] public partial struct SatisfiesExpression {}
    public partial struct SemanticMeaning {}
    [GoBoxViews] public partial struct SemicolonClassElement {}
    [GoBoxViews] public partial struct SetAccessorDeclaration {}
    [GoBoxViews] public partial struct ShorthandPropertyAssignment {}
    [GoBoxViews] public partial struct SourceFile {}
    public partial struct SourceFileDataKey<T> {}
    public partial struct SourceFileMetaData {}
    public partial struct SourceFileParseOptions {}
    [GoBoxViews] public partial struct SpreadAssignment {}
    [GoBoxViews] public partial struct SpreadElement {}
    public partial struct StatementBase {}
    [GoBoxViews] public partial struct StringLiteral {}
    public partial struct SubtreeFacts {}
    [GoBoxViews] public partial struct SwitchStatement {}
    [GoBoxViews] public partial struct Symbol {}
    public partial struct SymbolFlags {}
    public partial struct SymbolId {}
    public partial struct SymbolTable {}
    [GoBoxViews] public partial struct SyntaxList {}
    [GoBoxViews] public partial struct SyntheticExpression {}
    [GoBoxViews] public partial struct SyntheticReferenceExpression {}
    [GoBoxViews] public partial struct TaggedTemplateExpression {}
    [GoBoxViews] public partial struct TemplateExpression {}
    [GoBoxViews] public partial struct TemplateHead {}
    [GoBoxViews] public partial struct TemplateLiteralLikeNodeBase {}
    [GoBoxViews] public partial struct TemplateLiteralTypeNode {}
    [GoBoxViews] public partial struct TemplateLiteralTypeSpan {}
    [GoBoxViews] public partial struct TemplateMiddle {}
    [GoBoxViews] public partial struct TemplateSpan {}
    [GoBoxViews] public partial struct TemplateTail {}
    [GoBoxViews] public partial struct ThisTypeNode {}
    [GoBoxViews] public partial struct ThrowStatement {}
    [GoBoxViews] public partial struct Token {}
    public partial struct TokenCacheKey {}
    public partial struct TokenFlags {}
    [GoBoxViews] public partial struct TryStatement {}
    [GoBoxViews] public partial struct TupleTypeNode {}
    [GoBoxViews] public partial struct TypeAliasDeclaration {}
    [GoBoxViews] public partial struct TypeAssertion {}
    public partial struct TypeElementBase {}
    [GoBoxViews] public partial struct TypeLiteralNode {}
    public partial struct TypeNodeBase {}
    [GoBoxViews] public partial struct TypeOfExpression {}
    [GoBoxViews] public partial struct TypeOperatorNode {}
    [GoBoxViews] public partial struct TypeParameterDeclaration {}
    public partial struct TypePrecedence {}
    [GoBoxViews] public partial struct TypePredicateNode {}
    [GoBoxViews] public partial struct TypeQueryNode {}
    [GoBoxViews] public partial struct TypeReferenceNode {}
    public partial struct TypeSyntaxBase {}
    public partial struct UnaryExpressionBase {}
    public partial struct UnionOrIntersectionTypeNodeBase {}
    [GoBoxViews] public partial struct UnionTypeNode {}
    public partial struct UpdateExpressionBase {}
    [GoBoxViews] public partial struct VariableDeclaration {}
    [GoBoxViews] public partial struct VariableDeclarationList {}
    [GoBoxViews] public partial struct VariableStatement {}
    [GoBoxViews] public partial struct VoidExpression {}
    [GoBoxViews] public partial struct WhileStatement {}
    [GoBoxViews] public partial struct WithStatement {}
    [GoBoxViews] public partial struct YieldExpression {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸlocale() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.locale_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸspanmap() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸzeeboꓸxxh3() => builtin.initPackage(typeof(go.github.com.zeebo.xxh3_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(ast_package.AccessorDeclarationBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛAccessorDeclarationBase;
[GoMethodHost(typeof(ast_package.ArrayLiteralExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛArrayLiteralExpression;
[GoMethodHost(typeof(ast_package.ArrayTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛArrayTypeNode;
[GoMethodHost(typeof(ast_package.ArrowFunction)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛArrowFunction;
[GoMethodHost(typeof(ast_package.AsExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛAsExpression;
[GoMethodHost(typeof(ast_package.AwaitExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛAwaitExpression;
[GoMethodHost(typeof(ast_package.BigIntLiteral)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛBigIntLiteral;
[GoMethodHost(typeof(ast_package.BinaryExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛBinaryExpression;
[GoMethodHost(typeof(ast_package.BindingElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛBindingElement;
[GoMethodHost(typeof(ast_package.BindingPattern)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛBindingPattern;
[GoMethodHost(typeof(ast_package.Block)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛBlock;
[GoMethodHost(typeof(ast_package.BodyBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛBodyBase;
[GoMethodHost(typeof(ast_package.BreakStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛBreakStatement;
[GoMethodHost(typeof(ast_package.CallExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛCallExpression;
[GoMethodHost(typeof(ast_package.CallSignatureDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛCallSignatureDeclaration;
[GoMethodHost(typeof(ast_package.CaseBlock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛCaseBlock;
[GoMethodHost(typeof(ast_package.CaseOrDefaultClause)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛCaseOrDefaultClause;
[GoMethodHost(typeof(ast_package.CatchClause)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛCatchClause;
[GoMethodHost(typeof(ast_package.ClassDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛClassDeclaration;
[GoMethodHost(typeof(ast_package.ClassExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛClassExpression;
[GoMethodHost(typeof(ast_package.ClassLikeBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛClassLikeBase;
[GoMethodHost(typeof(ast_package.ClassStaticBlockDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛClassStaticBlockDeclaration;
[GoMethodHost(typeof(ast_package.CompositeBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛCompositeBase;
[GoMethodHost(typeof(ast_package.ComputedPropertyName)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛComputedPropertyName;
[GoMethodHost(typeof(ast_package.ConditionalExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛConditionalExpression;
[GoMethodHost(typeof(ast_package.ConditionalTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛConditionalTypeNode;
[GoMethodHost(typeof(ast_package.ConstructSignatureDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛConstructSignatureDeclaration;
[GoMethodHost(typeof(ast_package.ConstructorDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛConstructorDeclaration;
[GoMethodHost(typeof(ast_package.ConstructorTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛConstructorTypeNode;
[GoMethodHost(typeof(ast_package.ContinueStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛContinueStatement;
[GoMethodHost(typeof(ast_package.DebuggerStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛDebuggerStatement;
[GoMethodHost(typeof(ast_package.DeclarationBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛDeclarationBase;
[GoMethodHost(typeof(ast_package.Decorator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛDecorator;
[GoMethodHost(typeof(ast_package.DeleteExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛDeleteExpression;
[GoMethodHost(typeof(ast_package.Diagnostic)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛDiagnostic;
[GoMethodHost(typeof(ast_package.DiagnosticsCollection)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛDiagnosticsCollection;
[GoMethodHost(typeof(ast_package.DoStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛDoStatement;
[GoMethodHost(typeof(ast_package.ElementAccessExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛElementAccessExpression;
[GoMethodHost(typeof(ast_package.EmptyStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛEmptyStatement;
[GoMethodHost(typeof(ast_package.EnumDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛEnumDeclaration;
[GoMethodHost(typeof(ast_package.EnumMember)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛEnumMember;
[GoMethodHost(typeof(ast_package.ExportAssignment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛExportAssignment;
[GoMethodHost(typeof(ast_package.ExportDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛExportDeclaration;
[GoMethodHost(typeof(ast_package.ExportSpecifier)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛExportSpecifier;
[GoMethodHost(typeof(ast_package.ExportableBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛExportableBase;
[GoMethodHost(typeof(ast_package.ExpressionStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛExpressionStatement;
[GoMethodHost(typeof(ast_package.ExpressionWithTypeArguments)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛExpressionWithTypeArguments;
[GoMethodHost(typeof(ast_package.ExternalModuleReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛExternalModuleReference;
[GoMethodHost(typeof(ast_package.FlowNodeBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛFlowNodeBase;
[GoMethodHost(typeof(ast_package.FlowSwitchClauseData)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛFlowSwitchClauseData;
[GoMethodHost(typeof(ast_package.ForInOrOfStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛForInOrOfStatement;
[GoMethodHost(typeof(ast_package.ForStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛForStatement;
[GoMethodHost(typeof(ast_package.FunctionDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛFunctionDeclaration;
[GoMethodHost(typeof(ast_package.FunctionExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛFunctionExpression;
[GoMethodHost(typeof(ast_package.FunctionLikeBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛFunctionLikeBase;
[GoMethodHost(typeof(ast_package.FunctionLikeWithBodyBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛFunctionLikeWithBodyBase;
[GoMethodHost(typeof(ast_package.FunctionTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛFunctionTypeNode;
[GoMethodHost(typeof(ast_package.GetAccessorDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛGetAccessorDeclaration;
[GoMethodHost(typeof(ast_package.HeritageClause)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛHeritageClause;
[GoMethodHost(typeof(ast_package.Identifier)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛIdentifier;
[GoMethodHost(typeof(ast_package.IfStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛIfStatement;
[GoMethodHost(typeof(ast_package.ImportAttribute)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛImportAttribute;
[GoMethodHost(typeof(ast_package.ImportAttributes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛImportAttributes;
[GoMethodHost(typeof(ast_package.ImportClause)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛImportClause;
[GoMethodHost(typeof(ast_package.ImportDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛImportDeclaration;
[GoMethodHost(typeof(ast_package.ImportEqualsDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛImportEqualsDeclaration;
[GoMethodHost(typeof(ast_package.ImportSpecifier)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛImportSpecifier;
[GoMethodHost(typeof(ast_package.ImportTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛImportTypeNode;
[GoMethodHost(typeof(ast_package.IndexSignatureDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛIndexSignatureDeclaration;
[GoMethodHost(typeof(ast_package.IndexedAccessTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛIndexedAccessTypeNode;
[GoMethodHost(typeof(ast_package.InferTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛInferTypeNode;
[GoMethodHost(typeof(ast_package.InterfaceDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛInterfaceDeclaration;
[GoMethodHost(typeof(ast_package.IntersectionTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛIntersectionTypeNode;
[GoMethodHost(typeof(ast_package.JSDoc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDoc;
[GoMethodHost(typeof(ast_package.JSDocAllType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocAllType;
[GoMethodHost(typeof(ast_package.JSDocAugmentsTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocAugmentsTag;
[GoMethodHost(typeof(ast_package.JSDocCallbackTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocCallbackTag;
[GoMethodHost(typeof(ast_package.JSDocDeprecatedTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocDeprecatedTag;
[GoMethodHost(typeof(ast_package.JSDocImplementsTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocImplementsTag;
[GoMethodHost(typeof(ast_package.JSDocImportTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocImportTag;
[GoMethodHost(typeof(ast_package.JSDocLink)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocLink;
[GoMethodHost(typeof(ast_package.JSDocLinkCode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocLinkCode;
[GoMethodHost(typeof(ast_package.JSDocLinkPlain)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocLinkPlain;
[GoMethodHost(typeof(ast_package.JSDocNameReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocNameReference;
[GoMethodHost(typeof(ast_package.JSDocNonNullableType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocNonNullableType;
[GoMethodHost(typeof(ast_package.JSDocNullableType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocNullableType;
[GoMethodHost(typeof(ast_package.JSDocOptionalType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocOptionalType;
[GoMethodHost(typeof(ast_package.JSDocOverloadTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocOverloadTag;
[GoMethodHost(typeof(ast_package.JSDocOverrideTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocOverrideTag;
[GoMethodHost(typeof(ast_package.JSDocParameterOrPropertyTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocParameterOrPropertyTag;
[GoMethodHost(typeof(ast_package.JSDocPrivateTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocPrivateTag;
[GoMethodHost(typeof(ast_package.JSDocProtectedTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocProtectedTag;
[GoMethodHost(typeof(ast_package.JSDocPublicTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocPublicTag;
[GoMethodHost(typeof(ast_package.JSDocReadonlyTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocReadonlyTag;
[GoMethodHost(typeof(ast_package.JSDocReturnTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocReturnTag;
[GoMethodHost(typeof(ast_package.JSDocSatisfiesTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocSatisfiesTag;
[GoMethodHost(typeof(ast_package.JSDocSeeTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocSeeTag;
[GoMethodHost(typeof(ast_package.JSDocSignature)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocSignature;
[GoMethodHost(typeof(ast_package.JSDocTemplateTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocTemplateTag;
[GoMethodHost(typeof(ast_package.JSDocText)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocText;
[GoMethodHost(typeof(ast_package.JSDocThisTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocThisTag;
[GoMethodHost(typeof(ast_package.JSDocThrowsTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocThrowsTag;
[GoMethodHost(typeof(ast_package.JSDocTypeExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocTypeExpression;
[GoMethodHost(typeof(ast_package.JSDocTypeLiteral)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocTypeLiteral;
[GoMethodHost(typeof(ast_package.JSDocTypeTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocTypeTag;
[GoMethodHost(typeof(ast_package.JSDocTypedefTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocTypedefTag;
[GoMethodHost(typeof(ast_package.JSDocUnknownTag)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocUnknownTag;
[GoMethodHost(typeof(ast_package.JSDocVariadicType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJSDocVariadicType;
[GoMethodHost(typeof(ast_package.JsxAttribute)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxAttribute;
[GoMethodHost(typeof(ast_package.JsxAttributes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxAttributes;
[GoMethodHost(typeof(ast_package.JsxClosingElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxClosingElement;
[GoMethodHost(typeof(ast_package.JsxClosingFragment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxClosingFragment;
[GoMethodHost(typeof(ast_package.JsxElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxElement;
[GoMethodHost(typeof(ast_package.JsxExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxExpression;
[GoMethodHost(typeof(ast_package.JsxFragment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxFragment;
[GoMethodHost(typeof(ast_package.JsxNamespacedName)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxNamespacedName;
[GoMethodHost(typeof(ast_package.JsxOpeningElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxOpeningElement;
[GoMethodHost(typeof(ast_package.JsxOpeningFragment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxOpeningFragment;
[GoMethodHost(typeof(ast_package.JsxSelfClosingElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxSelfClosingElement;
[GoMethodHost(typeof(ast_package.JsxSpreadAttribute)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxSpreadAttribute;
[GoMethodHost(typeof(ast_package.JsxText)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛJsxText;
[GoMethodHost(typeof(ast_package.KeywordExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛKeywordExpression;
[GoMethodHost(typeof(ast_package.KeywordTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛKeywordTypeNode;
[GoMethodHost(typeof(ast_package.Kind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛKind;
[GoMethodHost(typeof(ast_package.LabeledStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛLabeledStatement;
[GoMethodHost(typeof(ast_package.LiteralLikeNodeBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛLiteralLikeNodeBase;
[GoMethodHost(typeof(ast_package.LiteralTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛLiteralTypeNode;
[GoMethodHost(typeof(ast_package.LocalsContainerBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛLocalsContainerBase;
[GoMethodHost(typeof(ast_package.MappedTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛMappedTypeNode;
[GoMethodHost(typeof(ast_package.MetaProperty)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛMetaProperty;
[GoMethodHost(typeof(ast_package.MethodDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛMethodDeclaration;
[GoMethodHost(typeof(ast_package.MethodSignatureDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛMethodSignatureDeclaration;
[GoMethodHost(typeof(ast_package.MissingDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛMissingDeclaration;
[GoMethodHost(typeof(ast_package.ModifierList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛModifierList;
[GoMethodHost(typeof(ast_package.ModifiersBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛModifiersBase;
[GoMethodHost(typeof(ast_package.ModuleBlock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛModuleBlock;
[GoMethodHost(typeof(ast_package.ModuleDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛModuleDeclaration;
[GoMethodHost(typeof(ast_package.MutableNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛMutableNode;
[GoMethodHost(typeof(ast_package.NamedExports)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNamedExports;
[GoMethodHost(typeof(ast_package.NamedImports)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNamedImports;
[GoMethodHost(typeof(ast_package.NamedMemberBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNamedMemberBase;
[GoMethodHost(typeof(ast_package.NamedTupleMember)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNamedTupleMember;
[GoMethodHost(typeof(ast_package.NamespaceExport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNamespaceExport;
[GoMethodHost(typeof(ast_package.NamespaceExportDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNamespaceExportDeclaration;
[GoMethodHost(typeof(ast_package.NamespaceImport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNamespaceImport;
[GoMethodHost(typeof(ast_package.NewExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNewExpression;
[GoMethodHost(typeof(ast_package.NoSubstitutionTemplateLiteral)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNoSubstitutionTemplateLiteral;
[GoMethodHost(typeof(ast_package.Node)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNode;
[GoMethodHost(typeof(ast_package.NodeDefault)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNodeDefault;
[GoMethodHost(typeof(ast_package.NodeFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNodeFactory;
[GoMethodHost(typeof(ast_package.NodeList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNodeList;
[GoMethodHost(typeof(ast_package.NodeVisitor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNodeVisitor;
[GoMethodHost(typeof(ast_package.NonNullExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNonNullExpression;
[GoMethodHost(typeof(ast_package.NotEmittedStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNotEmittedStatement;
[GoMethodHost(typeof(ast_package.NotEmittedTypeElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNotEmittedTypeElement;
[GoMethodHost(typeof(ast_package.NumericLiteral)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛNumericLiteral;
[GoMethodHost(typeof(ast_package.ObjectLiteralExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛObjectLiteralExpression;
[GoMethodHost(typeof(ast_package.OmittedExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛOmittedExpression;
[GoMethodHost(typeof(ast_package.OptionalTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛOptionalTypeNode;
[GoMethodHost(typeof(ast_package.ParameterDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛParameterDeclaration;
[GoMethodHost(typeof(ast_package.ParenthesizedExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛParenthesizedExpression;
[GoMethodHost(typeof(ast_package.ParenthesizedTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛParenthesizedTypeNode;
[GoMethodHost(typeof(ast_package.PartiallyEmittedExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPartiallyEmittedExpression;
[GoMethodHost(typeof(ast_package.PositionMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPositionMap;
[GoMethodHost(typeof(ast_package.PostfixUnaryExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPostfixUnaryExpression;
[GoMethodHost(typeof(ast_package.PragmaSpecification)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPragmaSpecification;
[GoMethodHost(typeof(ast_package.PrefixUnaryExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPrefixUnaryExpression;
[GoMethodHost(typeof(ast_package.PrivateIdentifier)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPrivateIdentifier;
[GoMethodHost(typeof(ast_package.PropertyAccessExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPropertyAccessExpression;
[GoMethodHost(typeof(ast_package.PropertyAssignment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPropertyAssignment;
[GoMethodHost(typeof(ast_package.PropertyDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPropertyDeclaration;
[GoMethodHost(typeof(ast_package.PropertySignatureDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛPropertySignatureDeclaration;
[GoMethodHost(typeof(ast_package.QualifiedName)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛQualifiedName;
[GoMethodHost(typeof(ast_package.RegularExpressionLiteral)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛRegularExpressionLiteral;
[GoMethodHost(typeof(ast_package.RestTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛRestTypeNode;
[GoMethodHost(typeof(ast_package.ReturnStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛReturnStatement;
[GoMethodHost(typeof(ast_package.SatisfiesExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSatisfiesExpression;
[GoMethodHost(typeof(ast_package.SemicolonClassElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSemicolonClassElement;
[GoMethodHost(typeof(ast_package.SetAccessorDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSetAccessorDeclaration;
[GoMethodHost(typeof(ast_package.ShorthandPropertyAssignment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛShorthandPropertyAssignment;
[GoMethodHost(typeof(ast_package.SourceFile)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSourceFile;
[GoMethodHost(typeof(ast_package.SpreadAssignment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSpreadAssignment;
[GoMethodHost(typeof(ast_package.SpreadElement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSpreadElement;
[GoMethodHost(typeof(ast_package.StringLiteral)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛStringLiteral;
[GoMethodHost(typeof(ast_package.SwitchStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSwitchStatement;
[GoMethodHost(typeof(ast_package.Symbol)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSymbol;
[GoMethodHost(typeof(ast_package.SyntaxList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSyntaxList;
[GoMethodHost(typeof(ast_package.SyntheticExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSyntheticExpression;
[GoMethodHost(typeof(ast_package.SyntheticReferenceExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛSyntheticReferenceExpression;
[GoMethodHost(typeof(ast_package.TaggedTemplateExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTaggedTemplateExpression;
[GoMethodHost(typeof(ast_package.TemplateExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateExpression;
[GoMethodHost(typeof(ast_package.TemplateHead)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateHead;
[GoMethodHost(typeof(ast_package.TemplateLiteralLikeNodeBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateLiteralLikeNodeBase;
[GoMethodHost(typeof(ast_package.TemplateLiteralTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateLiteralTypeNode;
[GoMethodHost(typeof(ast_package.TemplateLiteralTypeSpan)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateLiteralTypeSpan;
[GoMethodHost(typeof(ast_package.TemplateMiddle)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateMiddle;
[GoMethodHost(typeof(ast_package.TemplateSpan)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateSpan;
[GoMethodHost(typeof(ast_package.TemplateTail)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTemplateTail;
[GoMethodHost(typeof(ast_package.ThisTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛThisTypeNode;
[GoMethodHost(typeof(ast_package.ThrowStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛThrowStatement;
[GoMethodHost(typeof(ast_package.Token)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛToken;
[GoMethodHost(typeof(ast_package.TryStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTryStatement;
[GoMethodHost(typeof(ast_package.TupleTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTupleTypeNode;
[GoMethodHost(typeof(ast_package.TypeAliasDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeAliasDeclaration;
[GoMethodHost(typeof(ast_package.TypeAssertion)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeAssertion;
[GoMethodHost(typeof(ast_package.TypeLiteralNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeLiteralNode;
[GoMethodHost(typeof(ast_package.TypeOfExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeOfExpression;
[GoMethodHost(typeof(ast_package.TypeOperatorNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeOperatorNode;
[GoMethodHost(typeof(ast_package.TypeParameterDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeParameterDeclaration;
[GoMethodHost(typeof(ast_package.TypePredicateNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypePredicateNode;
[GoMethodHost(typeof(ast_package.TypeQueryNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeQueryNode;
[GoMethodHost(typeof(ast_package.TypeReferenceNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeReferenceNode;
[GoMethodHost(typeof(ast_package.TypeSyntaxBase)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛTypeSyntaxBase;
[GoMethodHost(typeof(ast_package.UnionTypeNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛUnionTypeNode;
[GoMethodHost(typeof(ast_package.VariableDeclaration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛVariableDeclaration;
[GoMethodHost(typeof(ast_package.VariableDeclarationList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛVariableDeclarationList;
[GoMethodHost(typeof(ast_package.VariableStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛVariableStatement;
[GoMethodHost(typeof(ast_package.VoidExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛVoidExpression;
[GoMethodHost(typeof(ast_package.WhileStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛWhileStatement;
[GoMethodHost(typeof(ast_package.WithStatement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛWithStatement;
[GoMethodHost(typeof(ast_package.YieldExpression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛYieldExpression;
[GoMethodHost(typeof(ast_package.hasFileNameImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class astᴛhasFileNameImpl;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class astᴛAccessorDeclarationBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsAccessorDeclaration(this ref AccessorDeclarationBase node) => ast_package.IsAccessorDeclaration⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref AccessorDeclarationBase node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref AccessorDeclarationBase node) => ast_package.propagateSubtreeFacts⁔(ref node);
}
partial class astᴛArrayLiteralExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ArrayLiteralExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ArrayLiteralExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ArrayLiteralExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ArrayLiteralExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ArrayLiteralExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛArrayTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ArrayTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ArrayTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ArrayTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛArrowFunction {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ArrowFunction node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ArrowFunction node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ArrowFunction node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ArrowFunction> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ArrowFunction> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛAsExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref AsExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref AsExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref AsExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<AsExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<AsExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛAwaitExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref AwaitExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref AwaitExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<AwaitExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<AwaitExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛBigIntLiteral {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref BigIntLiteral node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<BigIntLiteral> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛBinaryExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref BinaryExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setModifiers(this ref BinaryExpression node, ж<ModifierList> Ꮡmodifiers) => ast_package.setModifiers⁔(ref node, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref BinaryExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<BinaryExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<BinaryExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛBindingElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref BindingElement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref BindingElement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<BindingElement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<BindingElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref BindingElement node) => ast_package.Name⁔(ref node);
}
partial class astᴛBindingPattern {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref BindingPattern node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref BindingPattern node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref BindingPattern node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<BindingPattern> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<BindingPattern> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛBlock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref Block node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<Block> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<Block> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref Block node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛBodyBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BodyBase> BodyData(this ж<BodyBase> Ꮡnode) => ast_package.BodyData⁔(Ꮡnode);
}
partial class astᴛBreakStatement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref BreakStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<BreakStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<BreakStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛCallExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref CallExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref CallExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref CallExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<CallExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<CallExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛCallSignatureDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref CallSignatureDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<CallSignatureDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<CallSignatureDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛCaseBlock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref CaseBlock node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<CaseBlock> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<CaseBlock> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref CaseBlock node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛCaseOrDefaultClause {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref CaseOrDefaultClause node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<CaseOrDefaultClause> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<CaseOrDefaultClause> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref CaseOrDefaultClause node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛCatchClause {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref CatchClause node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref CatchClause node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref CatchClause node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<CatchClause> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<CatchClause> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛClassDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ClassDeclaration node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ClassDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ClassDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ClassDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ClassDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛClassExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ClassExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ClassExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ClassExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ClassExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ClassExpression node) => ast_package.Name⁔(ref node);
}
partial class astᴛClassLikeBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ClassLikeBase node) => ast_package.Name⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClassLikeBase> ClassLikeData(this ж<ClassLikeBase> Ꮡnode) => ast_package.ClassLikeData⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ClassLikeBase node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛClassStaticBlockDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ClassStaticBlockDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ClassStaticBlockDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ClassStaticBlockDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ClassStaticBlockDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛCompositeBase {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts subtreeFactsWorker(this ж<CompositeBase> Ꮡnode, nodeData self) => ast_package.subtreeFactsWorker⁔(Ꮡnode, self);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref CompositeBase node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛComputedPropertyName {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ComputedPropertyName node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ComputedPropertyName> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ComputedPropertyName> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref ComputedPropertyName node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛConditionalExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ConditionalExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ConditionalExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ConditionalExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ConditionalExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛConditionalTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ConditionalTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ConditionalTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ConditionalTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛConstructSignatureDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ConstructSignatureDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ConstructSignatureDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ConstructSignatureDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛConstructorDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ConstructorDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ConstructorDeclaration node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ConstructorDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ConstructorDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ConstructorDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛConstructorTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ConstructorTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ConstructorTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ConstructorTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛContinueStatement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ContinueStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ContinueStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ContinueStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛDebuggerStatement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<DebuggerStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛDeclarationBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationBase> DeclarationData(this ж<DeclarationBase> Ꮡnode) => ast_package.DeclarationData⁔(Ꮡnode);
}
partial class astᴛDecorator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref Decorator node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref Decorator node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<Decorator> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<Decorator> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛDeleteExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref DeleteExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<DeleteExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<DeleteExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref DeleteExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛDiagnostic {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SourceFile> File(this ref Diagnostic d) => ast_package.File⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Pos(this ref Diagnostic d) => ast_package.Pos⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint End(this ref Diagnostic d) => ast_package.End⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this ref Diagnostic d) => ast_package.Len⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static core.TextRange Loc(this ref Diagnostic d) => ast_package.Loc⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 Code(this ref Diagnostic d) => ast_package.Code⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static diagnostics.Category Category(this ref Diagnostic d) => ast_package.Category⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Source(this ref Diagnostic d) => ast_package.Source⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string MessageText(this ref Diagnostic d) => ast_package.MessageText⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static diagnostics.Key MessageKey(this ref Diagnostic d) => ast_package.MessageKey⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> MessageArgs(this ref Diagnostic d) => ast_package.MessageArgs⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> MessageChain(this ref Diagnostic d) => ast_package.MessageChain⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> RelatedInformation(this ref Diagnostic d) => ast_package.RelatedInformation⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ReportsUnnecessary(this ref Diagnostic d) => ast_package.ReportsUnnecessary⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ReportsDeprecated(this ref Diagnostic d) => ast_package.ReportsDeprecated⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool SkippedOnNoEmit(this ref Diagnostic d) => ast_package.SkippedOnNoEmit⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RepopulateDiagnosticInfo> RepopulateInfo(this ref Diagnostic d) => ast_package.RepopulateInfo⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetFile(this ref Diagnostic d, ж<SourceFile> Ꮡfile) => ast_package.SetFile⁔(ref d, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetLocation(this ref Diagnostic d, core.TextRange loc) => ast_package.SetLocation⁔(ref d, loc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCategory(this ref Diagnostic d, diagnostics.Category category) => ast_package.SetCategory⁔(ref d, category);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetSkippedOnNoEmit(this ref Diagnostic d) => ast_package.SetSkippedOnNoEmit⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetRepopulateInfo(this ref Diagnostic d, ж<RepopulateDiagnosticInfo> Ꮡinfo) => ast_package.SetRepopulateInfo⁔(ref d, Ꮡinfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> SetExternalData(this ж<Diagnostic> Ꮡd, @string source, @string messageText) => ast_package.SetExternalData⁔(Ꮡd, source, messageText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> SetMessageChain(this ж<Diagnostic> Ꮡd, slice<ж<Diagnostic>> messageChain) => ast_package.SetMessageChain⁔(Ꮡd, messageChain);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> AddMessageChain(this ж<Diagnostic> Ꮡd, ж<Diagnostic> ᏑmessageChain) => ast_package.AddMessageChain⁔(Ꮡd, ᏑmessageChain);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> SetRelatedInfo(this ж<Diagnostic> Ꮡd, slice<ж<Diagnostic>> relatedInformation) => ast_package.SetRelatedInfo⁔(Ꮡd, relatedInformation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> AddRelatedInfo(this ж<Diagnostic> Ꮡd, ж<Diagnostic> ᏑrelatedInformation) => ast_package.AddRelatedInfo⁔(Ꮡd, ᏑrelatedInformation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> Clone(this ref Diagnostic d) => ast_package.Clone⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Localize(this ref Diagnostic d, locale.Locale localeΔ1) => ast_package.Localize⁔(ref d, localeΔ1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Diagnostic d) => ast_package.String⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> displayMessageArgs(this ref Diagnostic d) => ast_package.displayMessageArgs⁔(ref d);
}
partial class astᴛDiagnosticsCollection {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> Add(this ж<DiagnosticsCollection> Ꮡc, ж<Diagnostic> Ꮡdiagnostic) => ast_package.Add⁔(Ꮡc, Ꮡdiagnostic);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Diagnostic> Lookup(this ж<DiagnosticsCollection> Ꮡc, ж<Diagnostic> Ꮡdiagnostic) => ast_package.Lookup⁔(Ꮡc, Ꮡdiagnostic);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> GetGlobalDiagnostics(this ж<DiagnosticsCollection> Ꮡc) => ast_package.GetGlobalDiagnostics⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<Diagnostic>> getGlobalDiagnosticsLocked(this ref DiagnosticsCollection c) => ast_package.getGlobalDiagnosticsLocked⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> GetDiagnosticsForFile(this ж<DiagnosticsCollection> Ꮡc, ж<SourceFile> Ꮡfile) => ast_package.GetDiagnosticsForFile⁔(Ꮡc, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<Diagnostic>> getDiagnosticsForFileLocked(this ж<DiagnosticsCollection> Ꮡc, ж<SourceFile> Ꮡfile) => ast_package.getDiagnosticsForFileLocked⁔(Ꮡc, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> GetDiagnostics(this ж<DiagnosticsCollection> Ꮡc) => ast_package.GetDiagnostics⁔(Ꮡc);
}
partial class astᴛDoStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref DoStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<DoStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<DoStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref DoStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛElementAccessExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ElementAccessExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ElementAccessExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ElementAccessExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ElementAccessExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ElementAccessExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛEmptyStatement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<EmptyStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛEnumDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref EnumDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref EnumDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<EnumDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<EnumDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref EnumDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛEnumMember {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref EnumMember node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref EnumMember node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<EnumMember> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<EnumMember> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref EnumMember node) => ast_package.Name⁔(ref node);
}
partial class astᴛExportAssignment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ExportAssignment node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ExportAssignment node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ExportAssignment> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ExportAssignment> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛExportDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ExportDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ExportDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ExportDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ExportDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛExportSpecifier {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ExportSpecifier node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ExportSpecifier node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ExportSpecifier> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ExportSpecifier> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ExportSpecifier node) => ast_package.Name⁔(ref node);
}
partial class astᴛExportableBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExportableBase> ExportableData(this ж<ExportableBase> Ꮡnode) => ast_package.ExportableData⁔(Ꮡnode);
}
partial class astᴛExpressionStatement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ExpressionStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ExpressionStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ExpressionStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref ExpressionStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛExpressionWithTypeArguments {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ExpressionWithTypeArguments node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ExpressionWithTypeArguments node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ExpressionWithTypeArguments> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ExpressionWithTypeArguments> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛExternalModuleReference {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ExternalModuleReference node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ExternalModuleReference> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ExternalModuleReference> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref ExternalModuleReference node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛFlowNodeBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowNodeBase> FlowNodeData(this ж<FlowNodeBase> Ꮡnode) => ast_package.FlowNodeData⁔(Ꮡnode);
}
partial class astᴛFlowSwitchClauseData {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsEmpty(this ref FlowSwitchClauseData node) => ast_package.IsEmpty⁔(ref node);
}
partial class astᴛForInOrOfStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ForInOrOfStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ForInOrOfStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ForInOrOfStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ForInOrOfStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛForStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ForStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ForStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ForStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ForStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛFunctionDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref FunctionDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref FunctionDeclaration node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref FunctionDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<FunctionDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<FunctionDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref FunctionDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛFunctionExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref FunctionExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref FunctionExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref FunctionExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<FunctionExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<FunctionExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref FunctionExpression node) => ast_package.Name⁔(ref node);
}
partial class astᴛFunctionLikeBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalsContainerBase> LocalsContainerData(this ж<FunctionLikeBase> Ꮡnode) => ast_package.LocalsContainerData⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FunctionLikeBase> FunctionLikeData(this ж<FunctionLikeBase> Ꮡnode) => ast_package.FunctionLikeData⁔(Ꮡnode);
}
partial class astᴛFunctionLikeWithBodyBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalsContainerBase> LocalsContainerData(this ж<FunctionLikeWithBodyBase> Ꮡnode) => ast_package.LocalsContainerData⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FunctionLikeBase> FunctionLikeData(this ж<FunctionLikeWithBodyBase> Ꮡnode) => ast_package.FunctionLikeData⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BodyBase> BodyData(this ж<FunctionLikeWithBodyBase> Ꮡnode) => ast_package.BodyData⁔(Ꮡnode);
}
partial class astᴛFunctionTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref FunctionTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<FunctionTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<FunctionTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛGetAccessorDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref GetAccessorDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<GetAccessorDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<GetAccessorDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref GetAccessorDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛHeritageClause {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref HeritageClause node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref HeritageClause node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<HeritageClause> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<HeritageClause> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛIdentifier {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref Identifier node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<Identifier> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛIfStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref IfStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<IfStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<IfStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref IfStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛImportAttribute {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ImportAttribute node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ImportAttribute> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ImportAttribute> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ImportAttribute node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ImportAttribute node) => ast_package.Name⁔(ref node);
}
partial class astᴛImportAttributes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ImportAttributes node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ImportAttributes> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ImportAttributes> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ImportAttributes node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛImportClause {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ImportClause node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ImportClause node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ImportClause> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ImportClause> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ImportClause node) => ast_package.Name⁔(ref node);
}
partial class astᴛImportDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ImportDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ImportDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Clone(this ж<ImportDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ImportDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛImportEqualsDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ImportEqualsDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ImportEqualsDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ImportEqualsDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ImportEqualsDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ImportEqualsDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛImportSpecifier {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ImportSpecifier node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ImportSpecifier node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ImportSpecifier> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ImportSpecifier> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ImportSpecifier node) => ast_package.Name⁔(ref node);
}
partial class astᴛImportTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ImportTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ImportTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ImportTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛIndexSignatureDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref IndexSignatureDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<IndexSignatureDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<IndexSignatureDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛIndexedAccessTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref IndexedAccessTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<IndexedAccessTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<IndexedAccessTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛInferTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref InferTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<InferTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<InferTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛInterfaceDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref InterfaceDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<InterfaceDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<InterfaceDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref InterfaceDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛIntersectionTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref IntersectionTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<IntersectionTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<IntersectionTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDoc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDoc node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDoc> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDoc> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocAllType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocAllType> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocAugmentsTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocAugmentsTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocAugmentsTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocAugmentsTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocCallbackTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocCallbackTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocCallbackTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocCallbackTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JSDocCallbackTag node) => ast_package.Name⁔(ref node);
}
partial class astᴛJSDocDeprecatedTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocDeprecatedTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocDeprecatedTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocDeprecatedTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocImplementsTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocImplementsTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocImplementsTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocImplementsTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocImportTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocImportTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocImportTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocImportTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocLink {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocLink node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocLink> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocLink> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JSDocLink node) => ast_package.Name⁔(ref node);
}
partial class astᴛJSDocLinkCode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocLinkCode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocLinkCode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocLinkCode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JSDocLinkCode node) => ast_package.Name⁔(ref node);
}
partial class astᴛJSDocLinkPlain {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocLinkPlain node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocLinkPlain> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocLinkPlain> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JSDocLinkPlain node) => ast_package.Name⁔(ref node);
}
partial class astᴛJSDocNameReference {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocNameReference node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocNameReference> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocNameReference> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JSDocNameReference node) => ast_package.Name⁔(ref node);
}
partial class astᴛJSDocNonNullableType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocNonNullableType node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocNonNullableType> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocNonNullableType> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocNullableType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocNullableType node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocNullableType> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocNullableType> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocOptionalType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocOptionalType node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocOptionalType> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocOptionalType> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocOverloadTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocOverloadTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocOverloadTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocOverloadTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocOverrideTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocOverrideTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocOverrideTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocOverrideTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocParameterOrPropertyTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ж<JSDocParameterOrPropertyTag> Ꮡnode, Visitor v) => ast_package.ForEachChild⁔(Ꮡnode, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocParameterOrPropertyTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocParameterOrPropertyTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JSDocParameterOrPropertyTag node) => ast_package.Name⁔(ref node);
}
partial class astᴛJSDocPrivateTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocPrivateTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocPrivateTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocPrivateTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocProtectedTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocProtectedTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocProtectedTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocProtectedTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocPublicTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocPublicTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocPublicTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocPublicTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocReadonlyTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocReadonlyTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocReadonlyTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocReadonlyTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocReturnTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocReturnTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocReturnTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocReturnTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocSatisfiesTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocSatisfiesTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocSatisfiesTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocSatisfiesTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocSeeTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocSeeTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocSeeTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocSeeTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocSignature {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocSignature node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocSignature> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocSignature> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocTemplateTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocTemplateTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocTemplateTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocTemplateTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocText {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocText> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocThisTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocThisTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocThisTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocThisTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocThrowsTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocThrowsTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocThrowsTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocThrowsTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocTypeExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocTypeExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocTypeExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocTypeExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocTypeLiteral {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocTypeLiteral node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocTypeLiteral> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocTypeLiteral> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocTypeTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocTypeTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocTypeTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocTypeTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocTypedefTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocTypedefTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocTypedefTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocTypedefTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JSDocTypedefTag node) => ast_package.Name⁔(ref node);
}
partial class astᴛJSDocUnknownTag {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JSDocUnknownTag node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocUnknownTag> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocUnknownTag> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJSDocVariadicType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JSDocVariadicType node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JSDocVariadicType> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JSDocVariadicType> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxAttribute {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxAttribute node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxAttribute node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxAttribute> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxAttribute> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JsxAttribute node) => ast_package.Name⁔(ref node);
}
partial class astᴛJsxAttributes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxAttributes node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxAttributes node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxAttributes> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxAttributes> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxClosingElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxClosingElement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JsxClosingElement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxClosingElement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxClosingElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxClosingFragment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxClosingFragment node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxClosingFragment> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxElement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxElement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxElement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxFragment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxFragment node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxFragment node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxFragment> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxFragment> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxNamespacedName {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxNamespacedName node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxNamespacedName node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxNamespacedName> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxNamespacedName> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref JsxNamespacedName node) => ast_package.Name⁔(ref node);
}
partial class astᴛJsxOpeningElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxOpeningElement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxOpeningElement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxOpeningElement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxOpeningElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxOpeningFragment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxOpeningFragment node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxOpeningFragment> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxSelfClosingElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxSelfClosingElement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref JsxSelfClosingElement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxSelfClosingElement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxSelfClosingElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxSpreadAttribute {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxSpreadAttribute node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref JsxSpreadAttribute node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<JsxSpreadAttribute> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxSpreadAttribute> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛJsxText {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref JsxText node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<JsxText> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛKeywordExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref KeywordExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<KeywordExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛKeywordTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<KeywordTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Kind i) => ast_package.String⁔(i);
}
partial class astᴛLabeledStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref LabeledStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<LabeledStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<LabeledStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref LabeledStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛLiteralLikeNodeBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LiteralLikeNodeBase> LiteralLikeData(this ж<LiteralLikeNodeBase> Ꮡnode) => ast_package.LiteralLikeData⁔(Ꮡnode);
}
partial class astᴛLiteralTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref LiteralTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<LiteralTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<LiteralTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛLocalsContainerBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalsContainerBase> LocalsContainerData(this ж<LocalsContainerBase> Ꮡnode) => ast_package.LocalsContainerData⁔(Ꮡnode);
}
partial class astᴛMappedTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref MappedTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<MappedTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<MappedTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛMetaProperty {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref MetaProperty node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref MetaProperty node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<MetaProperty> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<MetaProperty> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref MetaProperty node) => ast_package.Name⁔(ref node);
}
partial class astᴛMethodDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref MethodDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref MethodDeclaration node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref MethodDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<MethodDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<MethodDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref MethodDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛMethodSignatureDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref MethodSignatureDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<MethodSignatureDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<MethodSignatureDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref MethodSignatureDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛMissingDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref MissingDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<MissingDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<MissingDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛModifierList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifierList> Clone(this ref ModifierList list, ж<NodeFactory> Ꮡf) => ast_package.Clone⁔(ref list, Ꮡf);
}
partial class astᴛModifiersBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifierList> Modifiers(this ref ModifiersBase node) => ast_package.Modifiers⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setModifiers(this ref ModifiersBase node, ж<ModifierList> Ꮡmodifiers) => ast_package.setModifiers⁔(ref node, Ꮡmodifiers);
}
partial class astᴛModuleBlock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ModuleBlock node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ModuleBlock> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ModuleBlock> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ModuleBlock node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛModuleDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ModuleDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ModuleDeclaration node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ModuleDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ModuleDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ModuleDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ModuleDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛMutableNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void SetModifiers(this ref MutableNode n, ж<ModifierList> Ꮡmodifiers) => ast_package.SetModifiers⁔(ref n, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetExpression(this ж<MutableNode> Ꮡm, ж<Node> Ꮡexpr) => ast_package.SetExpression⁔(Ꮡm, Ꮡexpr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetType(this ж<MutableNode> Ꮡm, ж<Node> Ꮡt) => ast_package.SetType⁔(Ꮡm, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetInitializer(this ж<MutableNode> Ꮡm, ж<Node> Ꮡinitializer) => ast_package.SetInitializer⁔(Ꮡm, Ꮡinitializer);
}
partial class astᴛNamedExports {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref NamedExports node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NamedExports> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NamedExports> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref NamedExports node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛNamedImports {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref NamedImports node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NamedImports> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NamedImports> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref NamedImports node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛNamedMemberBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifierList> Modifiers(this ref NamedMemberBase node) => ast_package.Modifiers⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setModifiers(this ref NamedMemberBase node, ж<ModifierList> Ꮡmodifiers) => ast_package.setModifiers⁔(ref node, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref NamedMemberBase node) => ast_package.Name⁔(ref node);
}
partial class astᴛNamedTupleMember {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref NamedTupleMember node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NamedTupleMember> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NamedTupleMember> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref NamedTupleMember node) => ast_package.Name⁔(ref node);
}
partial class astᴛNamespaceExport {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref NamespaceExport node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NamespaceExport> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NamespaceExport> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref NamespaceExport node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref NamespaceExport node) => ast_package.Name⁔(ref node);
}
partial class astᴛNamespaceExportDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref NamespaceExportDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NamespaceExportDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NamespaceExportDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref NamespaceExportDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛNamespaceImport {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref NamespaceImport node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NamespaceImport> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NamespaceImport> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref NamespaceImport node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref NamespaceImport node) => ast_package.Name⁔(ref node);
}
partial class astᴛNewExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref NewExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref NewExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref NewExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NewExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NewExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛNoSubstitutionTemplateLiteral {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref NoSubstitutionTemplateLiteral node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NoSubstitutionTemplateLiteral> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> AsNode(this ж<Node> Ꮡn) => ast_package.AsNode⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Pos(this ref Node n) => ast_package.Pos⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint End(this ref Node n) => ast_package.End⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<ж<Node>> IterChildren(this ж<Node> Ꮡn) => ast_package.IterChildren⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ref Node n, NodeFactoryCoercible f) => ast_package.Clone⁔(ref n, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> VisitEachChild(this ref Node n, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(ref n, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<DeclarationName> Name(this ref Node n) => ast_package.Name⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<ModifierList> Modifiers(this ref Node n) => ast_package.Modifiers⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<FlowNodeBase> FlowNodeData(this ref Node n) => ast_package.FlowNodeData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<DeclarationBase> DeclarationData(this ref Node n) => ast_package.DeclarationData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<ExportableBase> ExportableData(this ref Node n) => ast_package.ExportableData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<LocalsContainerBase> LocalsContainerData(this ref Node n) => ast_package.LocalsContainerData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<FunctionLikeBase> FunctionLikeData(this ref Node n) => ast_package.FunctionLikeData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<ParameterList> ParameterList(this ref Node n) => ast_package.ParameterList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ParameterDeclarationNode>> Parameters(this ref Node n) => ast_package.Parameters⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<ClassLikeBase> ClassLikeData(this ref Node n) => ast_package.ClassLikeData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<BodyBase> BodyData(this ref Node n) => ast_package.BodyData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static SubtreeFacts SubtreeFacts(this ref Node n) => ast_package.SubtreeFacts⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts propagateSubtreeFacts(this ref Node n) => ast_package.propagateSubtreeFacts⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<LiteralLikeNodeBase> LiteralLikeData(this ref Node n) => ast_package.LiteralLikeData⁔(ref n);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<TemplateLiteralLikeNodeBase> TemplateLiteralLikeData(this ref Node n) => ast_package.TemplateLiteralLikeData⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string KindString(this ref Node n) => ast_package.KindString⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int16 KindValue(this ref Node n) => ast_package.KindValue⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> Decorators(this ref Node n) => ast_package.Decorators⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutableNode> AsMutable(this ж<Node> Ꮡn) => ast_package.AsMutable⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Symbol> Symbol(this ref Node n) => ast_package.Symbol⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Symbol> LocalSymbol(this ref Node n) => ast_package.LocalSymbol⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SymbolTable Locals(this ref Node n) => ast_package.Locals⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Body(this ref Node n) => ast_package.Body⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Text(this ref Node n) => ast_package.Text⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Expression(this ref Node n) => ast_package.Expression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string RawText(this ref Node n) => ast_package.RawText⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> ArgumentList(this ref Node n) => ast_package.ArgumentList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> Arguments(this ref Node n) => ast_package.Arguments⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> TypeArgumentList(this ref Node n) => ast_package.TypeArgumentList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> TypeArguments(this ref Node n) => ast_package.TypeArguments⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> TypeParameterList(this ref Node n) => ast_package.TypeParameterList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> TypeParameters(this ref Node n) => ast_package.TypeParameters⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> MemberList(this ref Node n) => ast_package.MemberList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> Members(this ref Node n) => ast_package.Members⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> StatementList(this ref Node n) => ast_package.StatementList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> Statements(this ref Node n) => ast_package.Statements⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool CanHaveStatements(this ref Node n) => ast_package.CanHaveStatements⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ModifierFlags ModifierFlags(this ref Node n) => ast_package.ModifierFlags⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> ModifierNodes(this ref Node n) => ast_package.ModifierNodes⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Type(this ref Node n) => ast_package.Type⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Initializer(this ref Node n) => ast_package.Initializer⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> TagName(this ref Node n) => ast_package.TagName⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> PropertyName(this ref Node n) => ast_package.PropertyName⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> PropertyNameOrName(this ref Node n) => ast_package.PropertyNameOrName⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsTypeOnly(this ref Node n) => ast_package.IsTypeOnly⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> CommentList(this ref Node n) => ast_package.CommentList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> Comments(this ref Node n) => ast_package.Comments⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Label(this ref Node n) => ast_package.Label⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Attributes(this ref Node n) => ast_package.Attributes⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> Children(this ref Node n) => ast_package.Children⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Expression> ModuleSpecifier(this ref Node n) => ast_package.ModuleSpecifier⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> ImportClause(this ref Node n) => ast_package.ImportClause⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Statement> Statement(this ref Node n) => ast_package.Statement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> PropertyList(this ref Node n) => ast_package.PropertyList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> Properties(this ref Node n) => ast_package.Properties⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> ElementList(this ref Node n) => ast_package.ElementList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> Elements(this ref Node n) => ast_package.Elements⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> PostfixToken(this ref Node n) => ast_package.PostfixToken⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TokenNode> QuestionToken(this ref Node n) => ast_package.QuestionToken⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> QuestionDotToken(this ref Node n) => ast_package.QuestionDotToken⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> TypeExpression(this ref Node n) => ast_package.TypeExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> ClassName(this ref Node n) => ast_package.ClassName⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Contains(this ж<Node> Ꮡn, ж<Node> Ꮡdescendant) => ast_package.Contains⁔(Ꮡn, Ꮡdescendant);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSwitchClauseData> AsFlowSwitchClauseData(this ref Node n) => ast_package.AsFlowSwitchClauseData⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowReduceLabelData> AsFlowReduceLabelData(this ref Node n) => ast_package.AsFlowReduceLabelData⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> JSDoc(this ж<Node> Ꮡnode, ж<SourceFile> Ꮡfile) => ast_package.JSDoc⁔(Ꮡnode, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Node>> EagerJSDoc(this ж<Node> Ꮡnode, ж<SourceFile> Ꮡfile) => ast_package.EagerJSDoc⁔(Ꮡnode, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (coreꓸResolutionMode, bool) GetResolutionModeOverride(this ж<ImportAttributesNode> Ꮡnode, Funcꓸꓸꓸ<ж<Node>, ж<diagnostics.Message>, any, bool> grammarErrorOnNode) => ast_package.GetResolutionModeOverride⁔(Ꮡnode, grammarErrorOnNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsJSDoc(this ref Node node) => ast_package.IsJSDoc⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref Node n, Visitor v) => ast_package.ForEachChild⁔(ref n, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Token> AsToken(this ref Node n) => ast_package.AsToken⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Identifier> AsIdentifier(this ref Node n) => ast_package.AsIdentifier⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PrivateIdentifier> AsPrivateIdentifier(this ref Node n) => ast_package.AsPrivateIdentifier⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QualifiedName> AsQualifiedName(this ref Node n) => ast_package.AsQualifiedName⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComputedPropertyName> AsComputedPropertyName(this ref Node n) => ast_package.AsComputedPropertyName⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Decorator> AsDecorator(this ref Node n) => ast_package.AsDecorator⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EmptyStatement> AsEmptyStatement(this ref Node n) => ast_package.AsEmptyStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IfStatement> AsIfStatement(this ref Node n) => ast_package.AsIfStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DoStatement> AsDoStatement(this ref Node n) => ast_package.AsDoStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WhileStatement> AsWhileStatement(this ref Node n) => ast_package.AsWhileStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ForStatement> AsForStatement(this ref Node n) => ast_package.AsForStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ForInOrOfStatement> AsForInOrOfStatement(this ref Node n) => ast_package.AsForInOrOfStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BreakStatement> AsBreakStatement(this ref Node n) => ast_package.AsBreakStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContinueStatement> AsContinueStatement(this ref Node n) => ast_package.AsContinueStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReturnStatement> AsReturnStatement(this ref Node n) => ast_package.AsReturnStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WithStatement> AsWithStatement(this ref Node n) => ast_package.AsWithStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SwitchStatement> AsSwitchStatement(this ref Node n) => ast_package.AsSwitchStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CaseBlock> AsCaseBlock(this ref Node n) => ast_package.AsCaseBlock⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CaseOrDefaultClause> AsCaseOrDefaultClause(this ref Node n) => ast_package.AsCaseOrDefaultClause⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ThrowStatement> AsThrowStatement(this ref Node n) => ast_package.AsThrowStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TryStatement> AsTryStatement(this ref Node n) => ast_package.AsTryStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CatchClause> AsCatchClause(this ref Node n) => ast_package.AsCatchClause⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DebuggerStatement> AsDebuggerStatement(this ref Node n) => ast_package.AsDebuggerStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabeledStatement> AsLabeledStatement(this ref Node n) => ast_package.AsLabeledStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExpressionStatement> AsExpressionStatement(this ref Node n) => ast_package.AsExpressionStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Block> AsBlock(this ref Node n) => ast_package.AsBlock⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VariableStatement> AsVariableStatement(this ref Node n) => ast_package.AsVariableStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VariableDeclaration> AsVariableDeclaration(this ref Node n) => ast_package.AsVariableDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VariableDeclarationList> AsVariableDeclarationList(this ref Node n) => ast_package.AsVariableDeclarationList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BindingPattern> AsBindingPattern(this ref Node n) => ast_package.AsBindingPattern⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParameterDeclaration> AsParameterDeclaration(this ref Node n) => ast_package.AsParameterDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BindingElement> AsBindingElement(this ref Node n) => ast_package.AsBindingElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MissingDeclaration> AsMissingDeclaration(this ref Node n) => ast_package.AsMissingDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FunctionDeclaration> AsFunctionDeclaration(this ref Node n) => ast_package.AsFunctionDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClassDeclaration> AsClassDeclaration(this ref Node n) => ast_package.AsClassDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClassExpression> AsClassExpression(this ref Node n) => ast_package.AsClassExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HeritageClause> AsHeritageClause(this ref Node n) => ast_package.AsHeritageClause⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InterfaceDeclaration> AsInterfaceDeclaration(this ref Node n) => ast_package.AsInterfaceDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeAliasDeclaration> AsTypeAliasDeclaration(this ref Node n) => ast_package.AsTypeAliasDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnumMember> AsEnumMember(this ref Node n) => ast_package.AsEnumMember⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnumDeclaration> AsEnumDeclaration(this ref Node n) => ast_package.AsEnumDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModuleBlock> AsModuleBlock(this ref Node n) => ast_package.AsModuleBlock⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NotEmittedStatement> AsNotEmittedStatement(this ref Node n) => ast_package.AsNotEmittedStatement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NotEmittedTypeElement> AsNotEmittedTypeElement(this ref Node n) => ast_package.AsNotEmittedTypeElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImportDeclaration> AsImportDeclaration(this ref Node n) => ast_package.AsImportDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalModuleReference> AsExternalModuleReference(this ref Node n) => ast_package.AsExternalModuleReference⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceImport> AsNamespaceImport(this ref Node n) => ast_package.AsNamespaceImport⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedImports> AsNamedImports(this ref Node n) => ast_package.AsNamedImports⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExportAssignment> AsExportAssignment(this ref Node n) => ast_package.AsExportAssignment⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceExportDeclaration> AsNamespaceExportDeclaration(this ref Node n) => ast_package.AsNamespaceExportDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceExport> AsNamespaceExport(this ref Node n) => ast_package.AsNamespaceExport⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedExports> AsNamedExports(this ref Node n) => ast_package.AsNamedExports⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExportSpecifier> AsExportSpecifier(this ref Node n) => ast_package.AsExportSpecifier⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CallSignatureDeclaration> AsCallSignatureDeclaration(this ref Node n) => ast_package.AsCallSignatureDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConstructSignatureDeclaration> AsConstructSignatureDeclaration(this ref Node n) => ast_package.AsConstructSignatureDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConstructorDeclaration> AsConstructorDeclaration(this ref Node n) => ast_package.AsConstructorDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GetAccessorDeclaration> AsGetAccessorDeclaration(this ref Node n) => ast_package.AsGetAccessorDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SetAccessorDeclaration> AsSetAccessorDeclaration(this ref Node n) => ast_package.AsSetAccessorDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IndexSignatureDeclaration> AsIndexSignatureDeclaration(this ref Node n) => ast_package.AsIndexSignatureDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MethodSignatureDeclaration> AsMethodSignatureDeclaration(this ref Node n) => ast_package.AsMethodSignatureDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MethodDeclaration> AsMethodDeclaration(this ref Node n) => ast_package.AsMethodDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PropertySignatureDeclaration> AsPropertySignatureDeclaration(this ref Node n) => ast_package.AsPropertySignatureDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PropertyDeclaration> AsPropertyDeclaration(this ref Node n) => ast_package.AsPropertyDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SemicolonClassElement> AsSemicolonClassElement(this ref Node n) => ast_package.AsSemicolonClassElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClassStaticBlockDeclaration> AsClassStaticBlockDeclaration(this ref Node n) => ast_package.AsClassStaticBlockDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OmittedExpression> AsOmittedExpression(this ref Node n) => ast_package.AsOmittedExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<KeywordExpression> AsKeywordExpression(this ref Node n) => ast_package.AsKeywordExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StringLiteral> AsStringLiteral(this ref Node n) => ast_package.AsStringLiteral⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NumericLiteral> AsNumericLiteral(this ref Node n) => ast_package.AsNumericLiteral⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BigIntLiteral> AsBigIntLiteral(this ref Node n) => ast_package.AsBigIntLiteral⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RegularExpressionLiteral> AsRegularExpressionLiteral(this ref Node n) => ast_package.AsRegularExpressionLiteral⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NoSubstitutionTemplateLiteral> AsNoSubstitutionTemplateLiteral(this ref Node n) => ast_package.AsNoSubstitutionTemplateLiteral⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BinaryExpression> AsBinaryExpression(this ref Node n) => ast_package.AsBinaryExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PrefixUnaryExpression> AsPrefixUnaryExpression(this ref Node n) => ast_package.AsPrefixUnaryExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PostfixUnaryExpression> AsPostfixUnaryExpression(this ref Node n) => ast_package.AsPostfixUnaryExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<YieldExpression> AsYieldExpression(this ref Node n) => ast_package.AsYieldExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ArrowFunction> AsArrowFunction(this ref Node n) => ast_package.AsArrowFunction⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FunctionExpression> AsFunctionExpression(this ref Node n) => ast_package.AsFunctionExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AsExpression> AsAsExpression(this ref Node n) => ast_package.AsAsExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SatisfiesExpression> AsSatisfiesExpression(this ref Node n) => ast_package.AsSatisfiesExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionalExpression> AsConditionalExpression(this ref Node n) => ast_package.AsConditionalExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PropertyAccessExpression> AsPropertyAccessExpression(this ref Node n) => ast_package.AsPropertyAccessExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ElementAccessExpression> AsElementAccessExpression(this ref Node n) => ast_package.AsElementAccessExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CallExpression> AsCallExpression(this ref Node n) => ast_package.AsCallExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NewExpression> AsNewExpression(this ref Node n) => ast_package.AsNewExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetaProperty> AsMetaProperty(this ref Node n) => ast_package.AsMetaProperty⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NonNullExpression> AsNonNullExpression(this ref Node n) => ast_package.AsNonNullExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SpreadElement> AsSpreadElement(this ref Node n) => ast_package.AsSpreadElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateExpression> AsTemplateExpression(this ref Node n) => ast_package.AsTemplateExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateSpan> AsTemplateSpan(this ref Node n) => ast_package.AsTemplateSpan⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TaggedTemplateExpression> AsTaggedTemplateExpression(this ref Node n) => ast_package.AsTaggedTemplateExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParenthesizedExpression> AsParenthesizedExpression(this ref Node n) => ast_package.AsParenthesizedExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ArrayLiteralExpression> AsArrayLiteralExpression(this ref Node n) => ast_package.AsArrayLiteralExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectLiteralExpression> AsObjectLiteralExpression(this ref Node n) => ast_package.AsObjectLiteralExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SpreadAssignment> AsSpreadAssignment(this ref Node n) => ast_package.AsSpreadAssignment⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PropertyAssignment> AsPropertyAssignment(this ref Node n) => ast_package.AsPropertyAssignment⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShorthandPropertyAssignment> AsShorthandPropertyAssignment(this ref Node n) => ast_package.AsShorthandPropertyAssignment⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteExpression> AsDeleteExpression(this ref Node n) => ast_package.AsDeleteExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeOfExpression> AsTypeOfExpression(this ref Node n) => ast_package.AsTypeOfExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VoidExpression> AsVoidExpression(this ref Node n) => ast_package.AsVoidExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AwaitExpression> AsAwaitExpression(this ref Node n) => ast_package.AsAwaitExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeAssertion> AsTypeAssertion(this ref Node n) => ast_package.AsTypeAssertion⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<KeywordTypeNode> AsKeywordTypeNode(this ref Node n) => ast_package.AsKeywordTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UnionTypeNode> AsUnionTypeNode(this ref Node n) => ast_package.AsUnionTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IntersectionTypeNode> AsIntersectionTypeNode(this ref Node n) => ast_package.AsIntersectionTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionalTypeNode> AsConditionalTypeNode(this ref Node n) => ast_package.AsConditionalTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeOperatorNode> AsTypeOperatorNode(this ref Node n) => ast_package.AsTypeOperatorNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InferTypeNode> AsInferTypeNode(this ref Node n) => ast_package.AsInferTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ArrayTypeNode> AsArrayTypeNode(this ref Node n) => ast_package.AsArrayTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IndexedAccessTypeNode> AsIndexedAccessTypeNode(this ref Node n) => ast_package.AsIndexedAccessTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeReferenceNode> AsTypeReferenceNode(this ref Node n) => ast_package.AsTypeReferenceNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExpressionWithTypeArguments> AsExpressionWithTypeArguments(this ref Node n) => ast_package.AsExpressionWithTypeArguments⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LiteralTypeNode> AsLiteralTypeNode(this ref Node n) => ast_package.AsLiteralTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ThisTypeNode> AsThisTypeNode(this ref Node n) => ast_package.AsThisTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypePredicateNode> AsTypePredicateNode(this ref Node n) => ast_package.AsTypePredicateNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImportAttribute> AsImportAttribute(this ref Node n) => ast_package.AsImportAttribute⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImportAttributes> AsImportAttributes(this ref Node n) => ast_package.AsImportAttributes⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeQueryNode> AsTypeQueryNode(this ref Node n) => ast_package.AsTypeQueryNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MappedTypeNode> AsMappedTypeNode(this ref Node n) => ast_package.AsMappedTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeLiteralNode> AsTypeLiteralNode(this ref Node n) => ast_package.AsTypeLiteralNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TupleTypeNode> AsTupleTypeNode(this ref Node n) => ast_package.AsTupleTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedTupleMember> AsNamedTupleMember(this ref Node n) => ast_package.AsNamedTupleMember⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OptionalTypeNode> AsOptionalTypeNode(this ref Node n) => ast_package.AsOptionalTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RestTypeNode> AsRestTypeNode(this ref Node n) => ast_package.AsRestTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParenthesizedTypeNode> AsParenthesizedTypeNode(this ref Node n) => ast_package.AsParenthesizedTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FunctionTypeNode> AsFunctionTypeNode(this ref Node n) => ast_package.AsFunctionTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConstructorTypeNode> AsConstructorTypeNode(this ref Node n) => ast_package.AsConstructorTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateHead> AsTemplateHead(this ref Node n) => ast_package.AsTemplateHead⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateMiddle> AsTemplateMiddle(this ref Node n) => ast_package.AsTemplateMiddle⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateTail> AsTemplateTail(this ref Node n) => ast_package.AsTemplateTail⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateLiteralTypeNode> AsTemplateLiteralTypeNode(this ref Node n) => ast_package.AsTemplateLiteralTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateLiteralTypeSpan> AsTemplateLiteralTypeSpan(this ref Node n) => ast_package.AsTemplateLiteralTypeSpan⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SyntheticExpression> AsSyntheticExpression(this ref Node n) => ast_package.AsSyntheticExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartiallyEmittedExpression> AsPartiallyEmittedExpression(this ref Node n) => ast_package.AsPartiallyEmittedExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxElement> AsJsxElement(this ref Node n) => ast_package.AsJsxElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxAttributes> AsJsxAttributes(this ref Node n) => ast_package.AsJsxAttributes⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxNamespacedName> AsJsxNamespacedName(this ref Node n) => ast_package.AsJsxNamespacedName⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxOpeningElement> AsJsxOpeningElement(this ref Node n) => ast_package.AsJsxOpeningElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxSelfClosingElement> AsJsxSelfClosingElement(this ref Node n) => ast_package.AsJsxSelfClosingElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxFragment> AsJsxFragment(this ref Node n) => ast_package.AsJsxFragment⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxOpeningFragment> AsJsxOpeningFragment(this ref Node n) => ast_package.AsJsxOpeningFragment⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxClosingFragment> AsJsxClosingFragment(this ref Node n) => ast_package.AsJsxClosingFragment⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxAttribute> AsJsxAttribute(this ref Node n) => ast_package.AsJsxAttribute⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxSpreadAttribute> AsJsxSpreadAttribute(this ref Node n) => ast_package.AsJsxSpreadAttribute⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxClosingElement> AsJsxClosingElement(this ref Node n) => ast_package.AsJsxClosingElement⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxExpression> AsJsxExpression(this ref Node n) => ast_package.AsJsxExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JsxText> AsJsxText(this ref Node n) => ast_package.AsJsxText⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SyntaxList> AsSyntaxList(this ref Node n) => ast_package.AsSyntaxList⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDoc> AsJSDoc(this ref Node n) => ast_package.AsJSDoc⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocTypeExpression> AsJSDocTypeExpression(this ref Node n) => ast_package.AsJSDocTypeExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocNonNullableType> AsJSDocNonNullableType(this ref Node n) => ast_package.AsJSDocNonNullableType⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocNullableType> AsJSDocNullableType(this ref Node n) => ast_package.AsJSDocNullableType⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocAllType> AsJSDocAllType(this ref Node n) => ast_package.AsJSDocAllType⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocVariadicType> AsJSDocVariadicType(this ref Node n) => ast_package.AsJSDocVariadicType⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocOptionalType> AsJSDocOptionalType(this ref Node n) => ast_package.AsJSDocOptionalType⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocTypeTag> AsJSDocTypeTag(this ref Node n) => ast_package.AsJSDocTypeTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocUnknownTag> AsJSDocUnknownTag(this ref Node n) => ast_package.AsJSDocUnknownTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocTemplateTag> AsJSDocTemplateTag(this ref Node n) => ast_package.AsJSDocTemplateTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocReturnTag> AsJSDocReturnTag(this ref Node n) => ast_package.AsJSDocReturnTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocPublicTag> AsJSDocPublicTag(this ref Node n) => ast_package.AsJSDocPublicTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocPrivateTag> AsJSDocPrivateTag(this ref Node n) => ast_package.AsJSDocPrivateTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocProtectedTag> AsJSDocProtectedTag(this ref Node n) => ast_package.AsJSDocProtectedTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocReadonlyTag> AsJSDocReadonlyTag(this ref Node n) => ast_package.AsJSDocReadonlyTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocOverrideTag> AsJSDocOverrideTag(this ref Node n) => ast_package.AsJSDocOverrideTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocDeprecatedTag> AsJSDocDeprecatedTag(this ref Node n) => ast_package.AsJSDocDeprecatedTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocSeeTag> AsJSDocSeeTag(this ref Node n) => ast_package.AsJSDocSeeTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocImplementsTag> AsJSDocImplementsTag(this ref Node n) => ast_package.AsJSDocImplementsTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocAugmentsTag> AsJSDocAugmentsTag(this ref Node n) => ast_package.AsJSDocAugmentsTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocSatisfiesTag> AsJSDocSatisfiesTag(this ref Node n) => ast_package.AsJSDocSatisfiesTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocThrowsTag> AsJSDocThrowsTag(this ref Node n) => ast_package.AsJSDocThrowsTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocThisTag> AsJSDocThisTag(this ref Node n) => ast_package.AsJSDocThisTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocImportTag> AsJSDocImportTag(this ref Node n) => ast_package.AsJSDocImportTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocCallbackTag> AsJSDocCallbackTag(this ref Node n) => ast_package.AsJSDocCallbackTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocOverloadTag> AsJSDocOverloadTag(this ref Node n) => ast_package.AsJSDocOverloadTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocTypedefTag> AsJSDocTypedefTag(this ref Node n) => ast_package.AsJSDocTypedefTag⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocSignature> AsJSDocSignature(this ref Node n) => ast_package.AsJSDocSignature⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocNameReference> AsJSDocNameReference(this ref Node n) => ast_package.AsJSDocNameReference⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SourceFile> AsSourceFile(this ref Node n) => ast_package.AsSourceFile⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModuleDeclaration> AsModuleDeclaration(this ref Node n) => ast_package.AsModuleDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImportEqualsDeclaration> AsImportEqualsDeclaration(this ref Node n) => ast_package.AsImportEqualsDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExportDeclaration> AsExportDeclaration(this ref Node n) => ast_package.AsExportDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImportTypeNode> AsImportTypeNode(this ref Node n) => ast_package.AsImportTypeNode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImportClause> AsImportClause(this ref Node n) => ast_package.AsImportClause⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImportSpecifier> AsImportSpecifier(this ref Node n) => ast_package.AsImportSpecifier⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocText> AsJSDocText(this ref Node n) => ast_package.AsJSDocText⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocLink> AsJSDocLink(this ref Node n) => ast_package.AsJSDocLink⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocLinkPlain> AsJSDocLinkPlain(this ref Node n) => ast_package.AsJSDocLinkPlain⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocLinkCode> AsJSDocLinkCode(this ref Node n) => ast_package.AsJSDocLinkCode⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeParameterDeclaration> AsTypeParameterDeclaration(this ref Node n) => ast_package.AsTypeParameterDeclaration⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SyntheticReferenceExpression> AsSyntheticReferenceExpression(this ref Node n) => ast_package.AsSyntheticReferenceExpression⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocTypeLiteral> AsJSDocTypeLiteral(this ref Node n) => ast_package.AsJSDocTypeLiteral⁔(ref n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSDocParameterOrPropertyTag> AsJSDocParameterOrPropertyTag(this ref Node n) => ast_package.AsJSDocParameterOrPropertyTag⁔(ref n);
}
partial class astᴛNodeDefault {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> AsNode(this ж<NodeDefault> Ꮡnode) => ast_package.AsNode⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref NodeDefault node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NodeDefault> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Clone(this ref NodeDefault node, NodeFactoryCoercible v) => ast_package.Clone⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref NodeDefault node) => ast_package.Name⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifierList> Modifiers(this ref NodeDefault node) => ast_package.Modifiers⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setModifiers(this ref NodeDefault node, ж<ModifierList> Ꮡmodifiers) => ast_package.setModifiers⁔(ref node, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowNodeBase> FlowNodeData(this ref NodeDefault node) => ast_package.FlowNodeData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationBase> DeclarationData(this ref NodeDefault node) => ast_package.DeclarationData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExportableBase> ExportableData(this ref NodeDefault node) => ast_package.ExportableData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalsContainerBase> LocalsContainerData(this ref NodeDefault node) => ast_package.LocalsContainerData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FunctionLikeBase> FunctionLikeData(this ref NodeDefault node) => ast_package.FunctionLikeData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClassLikeBase> ClassLikeData(this ref NodeDefault node) => ast_package.ClassLikeData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BodyBase> BodyData(this ref NodeDefault node) => ast_package.BodyData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LiteralLikeNodeBase> LiteralLikeData(this ref NodeDefault node) => ast_package.LiteralLikeData⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateLiteralLikeNodeBase> TemplateLiteralLikeData(this ref NodeDefault node) => ast_package.TemplateLiteralLikeData⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static SubtreeFacts SubtreeFacts(this ref NodeDefault node) => ast_package.SubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts subtreeFactsWorker(this ref NodeDefault node, nodeData self) => ast_package.subtreeFactsWorker⁔(ref node, self);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref NodeDefault node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts propagateSubtreeFacts(this ref NodeDefault node) => ast_package.propagateSubtreeFacts⁔(ref node);
}
partial class astᴛNodeFactory {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Node> newNode(this ref NodeFactory f, Kind kind, nodeData data) => ast_package.newNode⁔(ref f, kind, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NodeCount(this ref NodeFactory f) => ast_package.NodeCount⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint TextCount(this ref NodeFactory f) => ast_package.TextCount⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeFactory> AsNodeFactory(this ж<NodeFactory> Ꮡf) => ast_package.AsNodeFactory⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> NewNodeList(this ref NodeFactory f, slice<ж<Node>> nodes) => ast_package.NewNodeList⁔(ref f, nodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifierList> NewModifierList(this ref NodeFactory f, slice<ж<Node>> nodes) => ast_package.NewModifierList⁔(ref f, nodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewModifier(this ref NodeFactory f, Kind kind) => ast_package.NewModifier⁔(ref f, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSourceFile(this ref NodeFactory f, SourceFileParseOptions opts, @string text, ж<NodeList> Ꮡstatements, ж<TokenNode> ᏑendOfFileToken) => ast_package.NewSourceFile⁔(ref f, opts, text, Ꮡstatements, ᏑendOfFileToken);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSourceFile(this ref NodeFactory f, ж<SourceFile> Ꮡnode, ж<StatementList> Ꮡstatements, ж<TokenNode> ᏑendOfFileToken) => ast_package.UpdateSourceFile⁔(ref f, Ꮡnode, Ꮡstatements, ᏑendOfFileToken);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static CommentRange NewCommentRange(this ref NodeFactory f, Kind kind, nint pos, nint end, bool hasTrailingNewLine) => ast_package.NewCommentRange⁔(ref f, kind, pos, end, hasTrailingNewLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReleaseArenas(this ref NodeFactory f) => ast_package.ReleaseArenas⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewToken(this ref NodeFactory f, TokenSyntaxKind kind) => ast_package.NewToken⁔(ref f, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewIdentifier(this ref NodeFactory f, @string text) => ast_package.NewIdentifier⁔(ref f, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPrivateIdentifier(this ref NodeFactory f, @string text) => ast_package.NewPrivateIdentifier⁔(ref f, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewQualifiedName(this ref NodeFactory f, ж<EntityName> Ꮡleft, ж<MemberName> Ꮡright) => ast_package.NewQualifiedName⁔(ref f, Ꮡleft, Ꮡright);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateQualifiedName(this ref NodeFactory f, ж<QualifiedName> Ꮡnode, ж<EntityName> Ꮡleft, ж<MemberName> Ꮡright) => ast_package.UpdateQualifiedName⁔(ref f, Ꮡnode, Ꮡleft, Ꮡright);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewComputedPropertyName(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewComputedPropertyName⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateComputedPropertyName(this ref NodeFactory f, ж<ComputedPropertyName> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateComputedPropertyName⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewDecorator(this ref NodeFactory f, ж<LeftHandSideExpression> Ꮡexpression) => ast_package.NewDecorator⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateDecorator(this ref NodeFactory f, ж<Decorator> Ꮡnode, ж<LeftHandSideExpression> Ꮡexpression) => ast_package.UpdateDecorator⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewEmptyStatement(this ref NodeFactory f) => ast_package.NewEmptyStatement⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewIfStatement(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<Statement> ᏑthenStatement, ж<Statement> ᏑelseStatement) => ast_package.NewIfStatement⁔(ref f, Ꮡexpression, ᏑthenStatement, ᏑelseStatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateIfStatement(this ref NodeFactory f, ж<IfStatement> Ꮡnode, ж<Expression> Ꮡexpression, ж<Statement> ᏑthenStatement, ж<Statement> ᏑelseStatement) => ast_package.UpdateIfStatement⁔(ref f, Ꮡnode, Ꮡexpression, ᏑthenStatement, ᏑelseStatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewDoStatement(this ref NodeFactory f, ж<Statement> Ꮡstatement, ж<Expression> Ꮡexpression) => ast_package.NewDoStatement⁔(ref f, Ꮡstatement, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateDoStatement(this ref NodeFactory f, ж<DoStatement> Ꮡnode, ж<Statement> Ꮡstatement, ж<Expression> Ꮡexpression) => ast_package.UpdateDoStatement⁔(ref f, Ꮡnode, Ꮡstatement, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewWhileStatement(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<Statement> Ꮡstatement) => ast_package.NewWhileStatement⁔(ref f, Ꮡexpression, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateWhileStatement(this ref NodeFactory f, ж<WhileStatement> Ꮡnode, ж<Expression> Ꮡexpression, ж<Statement> Ꮡstatement) => ast_package.UpdateWhileStatement⁔(ref f, Ꮡnode, Ꮡexpression, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewForStatement(this ref NodeFactory f, ж<ForInitializer> Ꮡinitializer, ж<Expression> Ꮡcondition, ж<Expression> Ꮡincrementor, ж<Statement> Ꮡstatement) => ast_package.NewForStatement⁔(ref f, Ꮡinitializer, Ꮡcondition, Ꮡincrementor, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateForStatement(this ref NodeFactory f, ж<ForStatement> Ꮡnode, ж<ForInitializer> Ꮡinitializer, ж<Expression> Ꮡcondition, ж<Expression> Ꮡincrementor, ж<Statement> Ꮡstatement) => ast_package.UpdateForStatement⁔(ref f, Ꮡnode, Ꮡinitializer, Ꮡcondition, Ꮡincrementor, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewForInOrOfStatement(this ref NodeFactory f, Kind kind, ж<AwaitKeyword> ᏑawaitModifier, ж<ForInitializer> Ꮡinitializer, ж<Expression> Ꮡexpression, ж<Statement> Ꮡstatement) => ast_package.NewForInOrOfStatement⁔(ref f, kind, ᏑawaitModifier, Ꮡinitializer, Ꮡexpression, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateForInOrOfStatement(this ref NodeFactory f, ж<ForInOrOfStatement> Ꮡnode, ж<AwaitKeyword> ᏑawaitModifier, ж<ForInitializer> Ꮡinitializer, ж<Expression> Ꮡexpression, ж<Statement> Ꮡstatement) => ast_package.UpdateForInOrOfStatement⁔(ref f, Ꮡnode, ᏑawaitModifier, Ꮡinitializer, Ꮡexpression, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewBreakStatement(this ref NodeFactory f, ж<IdentifierNode> Ꮡlabel) => ast_package.NewBreakStatement⁔(ref f, Ꮡlabel);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateBreakStatement(this ref NodeFactory f, ж<BreakStatement> Ꮡnode, ж<IdentifierNode> Ꮡlabel) => ast_package.UpdateBreakStatement⁔(ref f, Ꮡnode, Ꮡlabel);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewContinueStatement(this ref NodeFactory f, ж<IdentifierNode> Ꮡlabel) => ast_package.NewContinueStatement⁔(ref f, Ꮡlabel);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateContinueStatement(this ref NodeFactory f, ж<ContinueStatement> Ꮡnode, ж<IdentifierNode> Ꮡlabel) => ast_package.UpdateContinueStatement⁔(ref f, Ꮡnode, Ꮡlabel);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewReturnStatement(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewReturnStatement⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateReturnStatement(this ref NodeFactory f, ж<ReturnStatement> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateReturnStatement⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewWithStatement(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<Statement> Ꮡstatement) => ast_package.NewWithStatement⁔(ref f, Ꮡexpression, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateWithStatement(this ref NodeFactory f, ж<WithStatement> Ꮡnode, ж<Expression> Ꮡexpression, ж<Statement> Ꮡstatement) => ast_package.UpdateWithStatement⁔(ref f, Ꮡnode, Ꮡexpression, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSwitchStatement(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<CaseBlockNode> ᏑcaseBlock) => ast_package.NewSwitchStatement⁔(ref f, Ꮡexpression, ᏑcaseBlock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSwitchStatement(this ref NodeFactory f, ж<SwitchStatement> Ꮡnode, ж<Expression> Ꮡexpression, ж<CaseBlockNode> ᏑcaseBlock) => ast_package.UpdateSwitchStatement⁔(ref f, Ꮡnode, Ꮡexpression, ᏑcaseBlock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewCaseBlock(this ref NodeFactory f, ж<CaseClausesList> Ꮡclauses) => ast_package.NewCaseBlock⁔(ref f, Ꮡclauses);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateCaseBlock(this ref NodeFactory f, ж<CaseBlock> Ꮡnode, ж<CaseClausesList> Ꮡclauses) => ast_package.UpdateCaseBlock⁔(ref f, Ꮡnode, Ꮡclauses);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewCaseOrDefaultClause(this ref NodeFactory f, Kind kind, ж<Expression> Ꮡexpression, ж<StatementList> Ꮡstatements) => ast_package.NewCaseOrDefaultClause⁔(ref f, kind, Ꮡexpression, Ꮡstatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateCaseOrDefaultClause(this ref NodeFactory f, ж<CaseOrDefaultClause> Ꮡnode, ж<Expression> Ꮡexpression, ж<StatementList> Ꮡstatements) => ast_package.UpdateCaseOrDefaultClause⁔(ref f, Ꮡnode, Ꮡexpression, Ꮡstatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewThrowStatement(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewThrowStatement⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateThrowStatement(this ref NodeFactory f, ж<ThrowStatement> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateThrowStatement⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTryStatement(this ref NodeFactory f, ж<BlockNode> ᏑtryBlock, ж<CatchClauseNode> ᏑcatchClause, ж<BlockNode> ᏑfinallyBlock) => ast_package.NewTryStatement⁔(ref f, ᏑtryBlock, ᏑcatchClause, ᏑfinallyBlock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTryStatement(this ref NodeFactory f, ж<TryStatement> Ꮡnode, ж<BlockNode> ᏑtryBlock, ж<CatchClauseNode> ᏑcatchClause, ж<BlockNode> ᏑfinallyBlock) => ast_package.UpdateTryStatement⁔(ref f, Ꮡnode, ᏑtryBlock, ᏑcatchClause, ᏑfinallyBlock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewCatchClause(this ref NodeFactory f, ж<VariableDeclarationNode> ᏑvariableDeclaration, ж<BlockNode> Ꮡblock) => ast_package.NewCatchClause⁔(ref f, ᏑvariableDeclaration, Ꮡblock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateCatchClause(this ref NodeFactory f, ж<CatchClause> Ꮡnode, ж<VariableDeclarationNode> ᏑvariableDeclaration, ж<BlockNode> Ꮡblock) => ast_package.UpdateCatchClause⁔(ref f, Ꮡnode, ᏑvariableDeclaration, Ꮡblock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewDebuggerStatement(this ref NodeFactory f) => ast_package.NewDebuggerStatement⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewLabeledStatement(this ref NodeFactory f, ж<IdentifierNode> Ꮡlabel, ж<Statement> Ꮡstatement) => ast_package.NewLabeledStatement⁔(ref f, Ꮡlabel, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateLabeledStatement(this ref NodeFactory f, ж<LabeledStatement> Ꮡnode, ж<IdentifierNode> Ꮡlabel, ж<Statement> Ꮡstatement) => ast_package.UpdateLabeledStatement⁔(ref f, Ꮡnode, Ꮡlabel, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewExpressionStatement(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewExpressionStatement⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateExpressionStatement(this ref NodeFactory f, ж<ExpressionStatement> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateExpressionStatement⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewBlock(this ref NodeFactory f, ж<StatementList> Ꮡstatements, bool multiLine) => ast_package.NewBlock⁔(ref f, Ꮡstatements, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateBlock(this ref NodeFactory f, ж<Block> Ꮡnode, ж<StatementList> Ꮡstatements, bool multiLine) => ast_package.UpdateBlock⁔(ref f, Ꮡnode, Ꮡstatements, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewVariableStatement(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<VariableDeclarationListNode> ᏑdeclarationList) => ast_package.NewVariableStatement⁔(ref f, Ꮡmodifiers, ᏑdeclarationList);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateVariableStatement(this ref NodeFactory f, ж<VariableStatement> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<VariableDeclarationListNode> ᏑdeclarationList) => ast_package.UpdateVariableStatement⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑdeclarationList);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewVariableDeclaration(this ref NodeFactory f, ж<BindingName> Ꮡname, ж<ExclamationToken> ᏑexclamationToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.NewVariableDeclaration⁔(ref f, Ꮡname, ᏑexclamationToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateVariableDeclaration(this ref NodeFactory f, ж<VariableDeclaration> Ꮡnode, ж<BindingName> Ꮡname, ж<ExclamationToken> ᏑexclamationToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.UpdateVariableDeclaration⁔(ref f, Ꮡnode, Ꮡname, ᏑexclamationToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewVariableDeclarationList(this ref NodeFactory f, ж<VariableDeclarationNodeList> Ꮡdeclarations, NodeFlags flags) => ast_package.NewVariableDeclarationList⁔(ref f, Ꮡdeclarations, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateVariableDeclarationList(this ref NodeFactory f, ж<VariableDeclarationList> Ꮡnode, ж<VariableDeclarationNodeList> Ꮡdeclarations, NodeFlags flags) => ast_package.UpdateVariableDeclarationList⁔(ref f, Ꮡnode, Ꮡdeclarations, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewBindingPattern(this ref NodeFactory f, Kind kind, ж<BindingElementList> Ꮡelements) => ast_package.NewBindingPattern⁔(ref f, kind, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateBindingPattern(this ref NodeFactory f, ж<BindingPattern> Ꮡnode, ж<BindingElementList> Ꮡelements) => ast_package.UpdateBindingPattern⁔(ref f, Ꮡnode, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewParameterDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<DotDotDotToken> ᏑdotDotDotToken, ж<BindingName> Ꮡname, ж<QuestionToken> ᏑquestionToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.NewParameterDeclaration⁔(ref f, Ꮡmodifiers, ᏑdotDotDotToken, Ꮡname, ᏑquestionToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateParameterDeclaration(this ref NodeFactory f, ж<ParameterDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<DotDotDotToken> ᏑdotDotDotToken, ж<BindingName> Ꮡname, ж<QuestionToken> ᏑquestionToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.UpdateParameterDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑdotDotDotToken, Ꮡname, ᏑquestionToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewBindingElement(this ref NodeFactory f, ж<DotDotDotToken> ᏑdotDotDotToken, ж<PropertyName> ᏑpropertyName, ж<BindingName> Ꮡname, ж<Expression> Ꮡinitializer) => ast_package.NewBindingElement⁔(ref f, ᏑdotDotDotToken, ᏑpropertyName, Ꮡname, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateBindingElement(this ref NodeFactory f, ж<BindingElement> Ꮡnode, ж<DotDotDotToken> ᏑdotDotDotToken, ж<PropertyName> ᏑpropertyName, ж<BindingName> Ꮡname, ж<Expression> Ꮡinitializer) => ast_package.UpdateBindingElement⁔(ref f, Ꮡnode, ᏑdotDotDotToken, ᏑpropertyName, Ꮡname, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewMissingDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers) => ast_package.NewMissingDeclaration⁔(ref f, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateMissingDeclaration(this ref NodeFactory f, ж<MissingDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers) => ast_package.UpdateMissingDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewFunctionDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<AsteriskToken> ᏑasteriskToken, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.NewFunctionDeclaration⁔(ref f, Ꮡmodifiers, ᏑasteriskToken, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateFunctionDeclaration(this ref NodeFactory f, ж<FunctionDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<AsteriskToken> ᏑasteriskToken, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.UpdateFunctionDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑasteriskToken, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewClassDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<HeritageClauseList> ᏑheritageClauses, ж<ClassElementList> Ꮡmembers) => ast_package.NewClassDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑheritageClauses, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateClassDeclaration(this ref NodeFactory f, ж<ClassDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<HeritageClauseList> ᏑheritageClauses, ж<ClassElementList> Ꮡmembers) => ast_package.UpdateClassDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑheritageClauses, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewClassExpression(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<HeritageClauseList> ᏑheritageClauses, ж<ClassElementList> Ꮡmembers) => ast_package.NewClassExpression⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑheritageClauses, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateClassExpression(this ref NodeFactory f, ж<ClassExpression> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<HeritageClauseList> ᏑheritageClauses, ж<ClassElementList> Ꮡmembers) => ast_package.UpdateClassExpression⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑheritageClauses, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewHeritageClause(this ref NodeFactory f, Kind token, ж<HeritageClauseElementList> Ꮡtypes) => ast_package.NewHeritageClause⁔(ref f, token, Ꮡtypes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateHeritageClause(this ref NodeFactory f, ж<HeritageClause> Ꮡnode, Kind token, ж<HeritageClauseElementList> Ꮡtypes) => ast_package.UpdateHeritageClause⁔(ref f, Ꮡnode, token, Ꮡtypes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewInterfaceDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<HeritageClauseList> ᏑheritageClauses, ж<TypeElementList> Ꮡmembers) => ast_package.NewInterfaceDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑheritageClauses, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateInterfaceDeclaration(this ref NodeFactory f, ж<InterfaceDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<HeritageClauseList> ᏑheritageClauses, ж<TypeElementList> Ꮡmembers) => ast_package.UpdateInterfaceDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑheritageClauses, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeAliasDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewTypeAliasDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSTypeAliasDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewJSTypeAliasDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeAliasDeclaration(this ref NodeFactory f, ж<TypeAliasDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateTypeAliasDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewEnumMember(this ref NodeFactory f, ж<PropertyName> Ꮡname, ж<Expression> Ꮡinitializer) => ast_package.NewEnumMember⁔(ref f, Ꮡname, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateEnumMember(this ref NodeFactory f, ж<EnumMember> Ꮡnode, ж<PropertyName> Ꮡname, ж<Expression> Ꮡinitializer) => ast_package.UpdateEnumMember⁔(ref f, Ꮡnode, Ꮡname, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewEnumDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<EnumMemberList> Ꮡmembers) => ast_package.NewEnumDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateEnumDeclaration(this ref NodeFactory f, ж<EnumDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<EnumMemberList> Ꮡmembers) => ast_package.UpdateEnumDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewModuleBlock(this ref NodeFactory f, ж<StatementList> Ꮡstatements) => ast_package.NewModuleBlock⁔(ref f, Ꮡstatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateModuleBlock(this ref NodeFactory f, ж<ModuleBlock> Ꮡnode, ж<StatementList> Ꮡstatements) => ast_package.UpdateModuleBlock⁔(ref f, Ꮡnode, Ꮡstatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNotEmittedStatement(this ref NodeFactory f) => ast_package.NewNotEmittedStatement⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNotEmittedTypeElement(this ref NodeFactory f) => ast_package.NewNotEmittedTypeElement⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewImportDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<ImportClauseNode> ᏑimportClause, ж<Expression> ᏑmoduleSpecifier, ж<ImportAttributesNode> Ꮡattributes) => ast_package.NewImportDeclaration⁔(ref f, Ꮡmodifiers, ᏑimportClause, ᏑmoduleSpecifier, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSImportDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<ImportClauseNode> ᏑimportClause, ж<Expression> ᏑmoduleSpecifier, ж<ImportAttributesNode> Ꮡattributes) => ast_package.NewJSImportDeclaration⁔(ref f, Ꮡmodifiers, ᏑimportClause, ᏑmoduleSpecifier, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateImportDeclaration(this ref NodeFactory f, ж<ImportDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<ImportClauseNode> ᏑimportClause, ж<Expression> ᏑmoduleSpecifier, ж<ImportAttributesNode> Ꮡattributes) => ast_package.UpdateImportDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑimportClause, ᏑmoduleSpecifier, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewExternalModuleReference(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewExternalModuleReference⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateExternalModuleReference(this ref NodeFactory f, ж<ExternalModuleReference> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateExternalModuleReference⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNamespaceImport(this ref NodeFactory f, ж<IdentifierNode> Ꮡname) => ast_package.NewNamespaceImport⁔(ref f, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNamespaceImport(this ref NodeFactory f, ж<NamespaceImport> Ꮡnode, ж<IdentifierNode> Ꮡname) => ast_package.UpdateNamespaceImport⁔(ref f, Ꮡnode, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNamedImports(this ref NodeFactory f, ж<ImportSpecifierList> Ꮡelements) => ast_package.NewNamedImports⁔(ref f, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNamedImports(this ref NodeFactory f, ж<NamedImports> Ꮡnode, ж<ImportSpecifierList> Ꮡelements) => ast_package.UpdateNamedImports⁔(ref f, Ꮡnode, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewExportAssignment(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, bool isExportEquals, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡexpression) => ast_package.NewExportAssignment⁔(ref f, Ꮡmodifiers, isExportEquals, ᏑtypeNode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateExportAssignment(this ref NodeFactory f, ж<ExportAssignment> Ꮡnode, ж<ModifierList> Ꮡmodifiers, bool isExportEquals, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡexpression) => ast_package.UpdateExportAssignment⁔(ref f, Ꮡnode, Ꮡmodifiers, isExportEquals, ᏑtypeNode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNamespaceExportDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname) => ast_package.NewNamespaceExportDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNamespaceExportDeclaration(this ref NodeFactory f, ж<NamespaceExportDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname) => ast_package.UpdateNamespaceExportDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNamespaceExport(this ref NodeFactory f, ж<ModuleExportName> Ꮡname) => ast_package.NewNamespaceExport⁔(ref f, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNamespaceExport(this ref NodeFactory f, ж<NamespaceExport> Ꮡnode, ж<ModuleExportName> Ꮡname) => ast_package.UpdateNamespaceExport⁔(ref f, Ꮡnode, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNamedExports(this ref NodeFactory f, ж<ExportSpecifierList> Ꮡelements) => ast_package.NewNamedExports⁔(ref f, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNamedExports(this ref NodeFactory f, ж<NamedExports> Ꮡnode, ж<ExportSpecifierList> Ꮡelements) => ast_package.UpdateNamedExports⁔(ref f, Ꮡnode, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewExportSpecifier(this ref NodeFactory f, bool isTypeOnly, ж<ModuleExportName> ᏑpropertyName, ж<ModuleExportName> Ꮡname) => ast_package.NewExportSpecifier⁔(ref f, isTypeOnly, ᏑpropertyName, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateExportSpecifier(this ref NodeFactory f, ж<ExportSpecifier> Ꮡnode, bool isTypeOnly, ж<ModuleExportName> ᏑpropertyName, ж<ModuleExportName> Ꮡname) => ast_package.UpdateExportSpecifier⁔(ref f, Ꮡnode, isTypeOnly, ᏑpropertyName, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewCallSignatureDeclaration(this ref NodeFactory f, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewCallSignatureDeclaration⁔(ref f, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateCallSignatureDeclaration(this ref NodeFactory f, ж<CallSignatureDeclaration> Ꮡnode, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateCallSignatureDeclaration⁔(ref f, Ꮡnode, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewConstructSignatureDeclaration(this ref NodeFactory f, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewConstructSignatureDeclaration⁔(ref f, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateConstructSignatureDeclaration(this ref NodeFactory f, ж<ConstructSignatureDeclaration> Ꮡnode, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateConstructSignatureDeclaration⁔(ref f, Ꮡnode, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewConstructorDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.NewConstructorDeclaration⁔(ref f, Ꮡmodifiers, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateConstructorDeclaration(this ref NodeFactory f, ж<ConstructorDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.UpdateConstructorDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewGetAccessorDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.NewGetAccessorDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateGetAccessorDeclaration(this ref NodeFactory f, ж<GetAccessorDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.UpdateGetAccessorDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSetAccessorDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.NewSetAccessorDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSetAccessorDeclaration(this ref NodeFactory f, ж<SetAccessorDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.UpdateSetAccessorDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewIndexSignatureDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewIndexSignatureDeclaration⁔(ref f, Ꮡmodifiers, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateIndexSignatureDeclaration(this ref NodeFactory f, ж<IndexSignatureDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateIndexSignatureDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewMethodSignatureDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewMethodSignatureDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateMethodSignatureDeclaration(this ref NodeFactory f, ж<MethodSignatureDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateMethodSignatureDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewMethodDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<AsteriskToken> ᏑasteriskToken, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.NewMethodDeclaration⁔(ref f, Ꮡmodifiers, ᏑasteriskToken, Ꮡname, ᏑpostfixToken, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateMethodDeclaration(this ref NodeFactory f, ж<MethodDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<AsteriskToken> ᏑasteriskToken, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.UpdateMethodDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑasteriskToken, Ꮡname, ᏑpostfixToken, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPropertySignatureDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.NewPropertySignatureDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdatePropertySignatureDeclaration(this ref NodeFactory f, ж<PropertySignatureDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.UpdatePropertySignatureDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPropertyDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.NewPropertyDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdatePropertyDeclaration(this ref NodeFactory f, ж<PropertyDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.UpdatePropertyDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSemicolonClassElement(this ref NodeFactory f) => ast_package.NewSemicolonClassElement⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewClassStaticBlockDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<BlockNode> Ꮡbody) => ast_package.NewClassStaticBlockDeclaration⁔(ref f, Ꮡmodifiers, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateClassStaticBlockDeclaration(this ref NodeFactory f, ж<ClassStaticBlockDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<BlockNode> Ꮡbody) => ast_package.UpdateClassStaticBlockDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewOmittedExpression(this ref NodeFactory f) => ast_package.NewOmittedExpression⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewKeywordExpression(this ref NodeFactory f, KeywordExpressionSyntaxKind kind) => ast_package.NewKeywordExpression⁔(ref f, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewStringLiteral(this ref NodeFactory f, @string text, TokenFlags tokenFlags) => ast_package.NewStringLiteral⁔(ref f, text, tokenFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNumericLiteral(this ref NodeFactory f, @string text, TokenFlags tokenFlags) => ast_package.NewNumericLiteral⁔(ref f, text, tokenFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewBigIntLiteral(this ref NodeFactory f, @string text, TokenFlags tokenFlags) => ast_package.NewBigIntLiteral⁔(ref f, text, tokenFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewRegularExpressionLiteral(this ref NodeFactory f, @string text, TokenFlags tokenFlags) => ast_package.NewRegularExpressionLiteral⁔(ref f, text, tokenFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNoSubstitutionTemplateLiteral(this ref NodeFactory f, @string text, TokenFlags templateFlags) => ast_package.NewNoSubstitutionTemplateLiteral⁔(ref f, text, templateFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewBinaryExpression(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<Expression> Ꮡleft, ж<TypeNode> ᏑtypeNode, ж<BinaryOperatorToken> ᏑoperatorToken, ж<Expression> Ꮡright) => ast_package.NewBinaryExpression⁔(ref f, Ꮡmodifiers, Ꮡleft, ᏑtypeNode, ᏑoperatorToken, Ꮡright);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateBinaryExpression(this ref NodeFactory f, ж<BinaryExpression> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<Expression> Ꮡleft, ж<TypeNode> ᏑtypeNode, ж<BinaryOperatorToken> ᏑoperatorToken, ж<Expression> Ꮡright) => ast_package.UpdateBinaryExpression⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡleft, ᏑtypeNode, ᏑoperatorToken, Ꮡright);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPrefixUnaryExpression(this ref NodeFactory f, Kind @operator, ж<Expression> Ꮡoperand) => ast_package.NewPrefixUnaryExpression⁔(ref f, @operator, Ꮡoperand);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdatePrefixUnaryExpression(this ref NodeFactory f, ж<PrefixUnaryExpression> Ꮡnode, Kind @operator, ж<Expression> Ꮡoperand) => ast_package.UpdatePrefixUnaryExpression⁔(ref f, Ꮡnode, @operator, Ꮡoperand);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPostfixUnaryExpression(this ref NodeFactory f, ж<Expression> Ꮡoperand, Kind @operator) => ast_package.NewPostfixUnaryExpression⁔(ref f, Ꮡoperand, @operator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdatePostfixUnaryExpression(this ref NodeFactory f, ж<PostfixUnaryExpression> Ꮡnode, ж<Expression> Ꮡoperand, Kind @operator) => ast_package.UpdatePostfixUnaryExpression⁔(ref f, Ꮡnode, Ꮡoperand, @operator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewYieldExpression(this ref NodeFactory f, ж<AsteriskToken> ᏑasteriskToken, ж<Expression> Ꮡexpression) => ast_package.NewYieldExpression⁔(ref f, ᏑasteriskToken, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateYieldExpression(this ref NodeFactory f, ж<YieldExpression> Ꮡnode, ж<AsteriskToken> ᏑasteriskToken, ж<Expression> Ꮡexpression) => ast_package.UpdateYieldExpression⁔(ref f, Ꮡnode, ᏑasteriskToken, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewArrowFunction(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<EqualsGreaterThanToken> ᏑequalsGreaterThanToken, ж<ConciseBody> Ꮡbody) => ast_package.NewArrowFunction⁔(ref f, Ꮡmodifiers, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, ᏑequalsGreaterThanToken, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateArrowFunction(this ref NodeFactory f, ж<ArrowFunction> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<EqualsGreaterThanToken> ᏑequalsGreaterThanToken, ж<ConciseBody> Ꮡbody) => ast_package.UpdateArrowFunction⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, ᏑequalsGreaterThanToken, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewFunctionExpression(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<AsteriskToken> ᏑasteriskToken, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.NewFunctionExpression⁔(ref f, Ꮡmodifiers, ᏑasteriskToken, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateFunctionExpression(this ref NodeFactory f, ж<FunctionExpression> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<AsteriskToken> ᏑasteriskToken, ж<IdentifierNode> Ꮡname, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode, ж<TypeNode> ᏑfullSignature, ж<FunctionBody> Ꮡbody) => ast_package.UpdateFunctionExpression⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑasteriskToken, Ꮡname, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode, ᏑfullSignature, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewAsExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<TypeNode> ᏑtypeNode) => ast_package.NewAsExpression⁔(ref f, Ꮡexpression, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateAsExpression(this ref NodeFactory f, ж<AsExpression> Ꮡnode, ж<Expression> Ꮡexpression, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateAsExpression⁔(ref f, Ꮡnode, Ꮡexpression, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSatisfiesExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<TypeNode> ᏑtypeNode) => ast_package.NewSatisfiesExpression⁔(ref f, Ꮡexpression, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSatisfiesExpression(this ref NodeFactory f, ж<SatisfiesExpression> Ꮡnode, ж<Expression> Ꮡexpression, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateSatisfiesExpression⁔(ref f, Ꮡnode, Ꮡexpression, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewConditionalExpression(this ref NodeFactory f, ж<Expression> Ꮡcondition, ж<QuestionToken> ᏑquestionToken, ж<Expression> ᏑwhenTrue, ж<ColonToken> ᏑcolonToken, ж<Expression> ᏑwhenFalse) => ast_package.NewConditionalExpression⁔(ref f, Ꮡcondition, ᏑquestionToken, ᏑwhenTrue, ᏑcolonToken, ᏑwhenFalse);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateConditionalExpression(this ref NodeFactory f, ж<ConditionalExpression> Ꮡnode, ж<Expression> Ꮡcondition, ж<QuestionToken> ᏑquestionToken, ж<Expression> ᏑwhenTrue, ж<ColonToken> ᏑcolonToken, ж<Expression> ᏑwhenFalse) => ast_package.UpdateConditionalExpression⁔(ref f, Ꮡnode, Ꮡcondition, ᏑquestionToken, ᏑwhenTrue, ᏑcolonToken, ᏑwhenFalse);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPropertyAccessExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<QuestionDotToken> ᏑquestionDotToken, ж<MemberName> Ꮡname, NodeFlags flags) => ast_package.NewPropertyAccessExpression⁔(ref f, Ꮡexpression, ᏑquestionDotToken, Ꮡname, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdatePropertyAccessExpression(this ref NodeFactory f, ж<PropertyAccessExpression> Ꮡnode, ж<Expression> Ꮡexpression, ж<QuestionDotToken> ᏑquestionDotToken, ж<MemberName> Ꮡname, NodeFlags flags) => ast_package.UpdatePropertyAccessExpression⁔(ref f, Ꮡnode, Ꮡexpression, ᏑquestionDotToken, Ꮡname, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewElementAccessExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<QuestionDotToken> ᏑquestionDotToken, ж<Expression> ᏑargumentExpression, NodeFlags flags) => ast_package.NewElementAccessExpression⁔(ref f, Ꮡexpression, ᏑquestionDotToken, ᏑargumentExpression, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateElementAccessExpression(this ref NodeFactory f, ж<ElementAccessExpression> Ꮡnode, ж<Expression> Ꮡexpression, ж<QuestionDotToken> ᏑquestionDotToken, ж<Expression> ᏑargumentExpression, NodeFlags flags) => ast_package.UpdateElementAccessExpression⁔(ref f, Ꮡnode, Ꮡexpression, ᏑquestionDotToken, ᏑargumentExpression, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewCallExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<QuestionDotToken> ᏑquestionDotToken, ж<TypeList> ᏑtypeArguments, ж<ElementList> Ꮡarguments, NodeFlags flags) => ast_package.NewCallExpression⁔(ref f, Ꮡexpression, ᏑquestionDotToken, ᏑtypeArguments, Ꮡarguments, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateCallExpression(this ref NodeFactory f, ж<CallExpression> Ꮡnode, ж<Expression> Ꮡexpression, ж<QuestionDotToken> ᏑquestionDotToken, ж<TypeList> ᏑtypeArguments, ж<ElementList> Ꮡarguments, NodeFlags flags) => ast_package.UpdateCallExpression⁔(ref f, Ꮡnode, Ꮡexpression, ᏑquestionDotToken, ᏑtypeArguments, Ꮡarguments, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNewExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<TypeList> ᏑtypeArguments, ж<ElementList> Ꮡarguments) => ast_package.NewNewExpression⁔(ref f, Ꮡexpression, ᏑtypeArguments, Ꮡarguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNewExpression(this ref NodeFactory f, ж<NewExpression> Ꮡnode, ж<Expression> Ꮡexpression, ж<TypeList> ᏑtypeArguments, ж<ElementList> Ꮡarguments) => ast_package.UpdateNewExpression⁔(ref f, Ꮡnode, Ꮡexpression, ᏑtypeArguments, Ꮡarguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewMetaProperty(this ref NodeFactory f, Kind keywordToken, ж<IdentifierNode> Ꮡname) => ast_package.NewMetaProperty⁔(ref f, keywordToken, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateMetaProperty(this ref NodeFactory f, ж<MetaProperty> Ꮡnode, Kind keywordToken, ж<IdentifierNode> Ꮡname) => ast_package.UpdateMetaProperty⁔(ref f, Ꮡnode, keywordToken, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNonNullExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, NodeFlags flags) => ast_package.NewNonNullExpression⁔(ref f, Ꮡexpression, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNonNullExpression(this ref NodeFactory f, ж<NonNullExpression> Ꮡnode, ж<Expression> Ꮡexpression, NodeFlags flags) => ast_package.UpdateNonNullExpression⁔(ref f, Ꮡnode, Ꮡexpression, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSpreadElement(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewSpreadElement⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSpreadElement(this ref NodeFactory f, ж<SpreadElement> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateSpreadElement⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTemplateExpression(this ref NodeFactory f, ж<TemplateHeadNode> Ꮡhead, ж<TemplateSpanList> ᏑtemplateSpans) => ast_package.NewTemplateExpression⁔(ref f, Ꮡhead, ᏑtemplateSpans);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTemplateExpression(this ref NodeFactory f, ж<TemplateExpression> Ꮡnode, ж<TemplateHeadNode> Ꮡhead, ж<TemplateSpanList> ᏑtemplateSpans) => ast_package.UpdateTemplateExpression⁔(ref f, Ꮡnode, Ꮡhead, ᏑtemplateSpans);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTemplateSpan(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<TemplateMiddleOrTail> Ꮡliteral) => ast_package.NewTemplateSpan⁔(ref f, Ꮡexpression, Ꮡliteral);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTemplateSpan(this ref NodeFactory f, ж<TemplateSpan> Ꮡnode, ж<Expression> Ꮡexpression, ж<TemplateMiddleOrTail> Ꮡliteral) => ast_package.UpdateTemplateSpan⁔(ref f, Ꮡnode, Ꮡexpression, Ꮡliteral);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTaggedTemplateExpression(this ref NodeFactory f, ж<Expression> Ꮡtag, ж<QuestionDotToken> ᏑquestionDotToken, ж<TypeList> ᏑtypeArguments, ж<TemplateLiteral> Ꮡtemplate, NodeFlags flags) => ast_package.NewTaggedTemplateExpression⁔(ref f, Ꮡtag, ᏑquestionDotToken, ᏑtypeArguments, Ꮡtemplate, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTaggedTemplateExpression(this ref NodeFactory f, ж<TaggedTemplateExpression> Ꮡnode, ж<Expression> Ꮡtag, ж<QuestionDotToken> ᏑquestionDotToken, ж<TypeList> ᏑtypeArguments, ж<TemplateLiteral> Ꮡtemplate, NodeFlags flags) => ast_package.UpdateTaggedTemplateExpression⁔(ref f, Ꮡnode, Ꮡtag, ᏑquestionDotToken, ᏑtypeArguments, Ꮡtemplate, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewParenthesizedExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewParenthesizedExpression⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateParenthesizedExpression(this ref NodeFactory f, ж<ParenthesizedExpression> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateParenthesizedExpression⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewArrayLiteralExpression(this ref NodeFactory f, ж<ElementList> Ꮡelements, bool multiLine) => ast_package.NewArrayLiteralExpression⁔(ref f, Ꮡelements, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateArrayLiteralExpression(this ref NodeFactory f, ж<ArrayLiteralExpression> Ꮡnode, ж<ElementList> Ꮡelements, bool multiLine) => ast_package.UpdateArrayLiteralExpression⁔(ref f, Ꮡnode, Ꮡelements, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewObjectLiteralExpression(this ref NodeFactory f, ж<NodeList> Ꮡproperties, bool multiLine) => ast_package.NewObjectLiteralExpression⁔(ref f, Ꮡproperties, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateObjectLiteralExpression(this ref NodeFactory f, ж<ObjectLiteralExpression> Ꮡnode, ж<NodeList> Ꮡproperties, bool multiLine) => ast_package.UpdateObjectLiteralExpression⁔(ref f, Ꮡnode, Ꮡproperties, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSpreadAssignment(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewSpreadAssignment⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSpreadAssignment(this ref NodeFactory f, ж<SpreadAssignment> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateSpreadAssignment⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPropertyAssignment(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.NewPropertyAssignment⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdatePropertyAssignment(this ref NodeFactory f, ж<PropertyAssignment> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡinitializer) => ast_package.UpdatePropertyAssignment⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewShorthandPropertyAssignment(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<EqualsToken> ᏑequalsToken, ж<Expression> ᏑobjectAssignmentInitializer) => ast_package.NewShorthandPropertyAssignment⁔(ref f, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, ᏑequalsToken, ᏑobjectAssignmentInitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateShorthandPropertyAssignment(this ref NodeFactory f, ж<ShorthandPropertyAssignment> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<PropertyName> Ꮡname, ж<TokenNode> ᏑpostfixToken, ж<TypeNode> ᏑtypeNode, ж<EqualsToken> ᏑequalsToken, ж<Expression> ᏑobjectAssignmentInitializer) => ast_package.UpdateShorthandPropertyAssignment⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, ᏑpostfixToken, ᏑtypeNode, ᏑequalsToken, ᏑobjectAssignmentInitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewDeleteExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewDeleteExpression⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateDeleteExpression(this ref NodeFactory f, ж<DeleteExpression> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateDeleteExpression⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeOfExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewTypeOfExpression⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeOfExpression(this ref NodeFactory f, ж<TypeOfExpression> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateTypeOfExpression⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewVoidExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewVoidExpression⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateVoidExpression(this ref NodeFactory f, ж<VoidExpression> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateVoidExpression⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewAwaitExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewAwaitExpression⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateAwaitExpression(this ref NodeFactory f, ж<AwaitExpression> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateAwaitExpression⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeAssertion(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡexpression) => ast_package.NewTypeAssertion⁔(ref f, ᏑtypeNode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeAssertion(this ref NodeFactory f, ж<TypeAssertion> Ꮡnode, ж<TypeNode> ᏑtypeNode, ж<Expression> Ꮡexpression) => ast_package.UpdateTypeAssertion⁔(ref f, Ꮡnode, ᏑtypeNode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewKeywordTypeNode(this ref NodeFactory f, KeywordTypeSyntaxKind kind) => ast_package.NewKeywordTypeNode⁔(ref f, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewUnionTypeNode(this ref NodeFactory f, ж<TypeList> Ꮡtypes) => ast_package.NewUnionTypeNode⁔(ref f, Ꮡtypes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateUnionTypeNode(this ref NodeFactory f, ж<UnionTypeNode> Ꮡnode, ж<TypeList> Ꮡtypes) => ast_package.UpdateUnionTypeNode⁔(ref f, Ꮡnode, Ꮡtypes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewIntersectionTypeNode(this ref NodeFactory f, ж<TypeList> Ꮡtypes) => ast_package.NewIntersectionTypeNode⁔(ref f, Ꮡtypes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateIntersectionTypeNode(this ref NodeFactory f, ж<IntersectionTypeNode> Ꮡnode, ж<TypeList> Ꮡtypes) => ast_package.UpdateIntersectionTypeNode⁔(ref f, Ꮡnode, Ꮡtypes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewConditionalTypeNode(this ref NodeFactory f, ж<TypeNode> ᏑcheckType, ж<TypeNode> ᏑextendsType, ж<TypeNode> ᏑtrueType, ж<TypeNode> ᏑfalseType) => ast_package.NewConditionalTypeNode⁔(ref f, ᏑcheckType, ᏑextendsType, ᏑtrueType, ᏑfalseType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateConditionalTypeNode(this ref NodeFactory f, ж<ConditionalTypeNode> Ꮡnode, ж<TypeNode> ᏑcheckType, ж<TypeNode> ᏑextendsType, ж<TypeNode> ᏑtrueType, ж<TypeNode> ᏑfalseType) => ast_package.UpdateConditionalTypeNode⁔(ref f, Ꮡnode, ᏑcheckType, ᏑextendsType, ᏑtrueType, ᏑfalseType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeOperatorNode(this ref NodeFactory f, Kind @operator, ж<TypeNode> ᏑtypeNode) => ast_package.NewTypeOperatorNode⁔(ref f, @operator, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeOperatorNode(this ref NodeFactory f, ж<TypeOperatorNode> Ꮡnode, Kind @operator, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateTypeOperatorNode⁔(ref f, Ꮡnode, @operator, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewInferTypeNode(this ref NodeFactory f, ж<TypeParameterDeclarationNode> ᏑtypeParameter) => ast_package.NewInferTypeNode⁔(ref f, ᏑtypeParameter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateInferTypeNode(this ref NodeFactory f, ж<InferTypeNode> Ꮡnode, ж<TypeParameterDeclarationNode> ᏑtypeParameter) => ast_package.UpdateInferTypeNode⁔(ref f, Ꮡnode, ᏑtypeParameter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewArrayTypeNode(this ref NodeFactory f, ж<TypeNode> ᏑelementType) => ast_package.NewArrayTypeNode⁔(ref f, ᏑelementType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateArrayTypeNode(this ref NodeFactory f, ж<ArrayTypeNode> Ꮡnode, ж<TypeNode> ᏑelementType) => ast_package.UpdateArrayTypeNode⁔(ref f, Ꮡnode, ᏑelementType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewIndexedAccessTypeNode(this ref NodeFactory f, ж<TypeNode> ᏑobjectType, ж<TypeNode> ᏑindexType) => ast_package.NewIndexedAccessTypeNode⁔(ref f, ᏑobjectType, ᏑindexType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateIndexedAccessTypeNode(this ref NodeFactory f, ж<IndexedAccessTypeNode> Ꮡnode, ж<TypeNode> ᏑobjectType, ж<TypeNode> ᏑindexType) => ast_package.UpdateIndexedAccessTypeNode⁔(ref f, Ꮡnode, ᏑobjectType, ᏑindexType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeReferenceNode(this ref NodeFactory f, ж<EntityName> ᏑtypeName, ж<TypeList> ᏑtypeArguments) => ast_package.NewTypeReferenceNode⁔(ref f, ᏑtypeName, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeReferenceNode(this ref NodeFactory f, ж<TypeReferenceNode> Ꮡnode, ж<EntityName> ᏑtypeName, ж<TypeList> ᏑtypeArguments) => ast_package.UpdateTypeReferenceNode⁔(ref f, Ꮡnode, ᏑtypeName, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewExpressionWithTypeArguments(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<TypeList> ᏑtypeArguments) => ast_package.NewExpressionWithTypeArguments⁔(ref f, Ꮡexpression, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateExpressionWithTypeArguments(this ref NodeFactory f, ж<ExpressionWithTypeArguments> Ꮡnode, ж<Expression> Ꮡexpression, ж<TypeList> ᏑtypeArguments) => ast_package.UpdateExpressionWithTypeArguments⁔(ref f, Ꮡnode, Ꮡexpression, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewLiteralTypeNode(this ref NodeFactory f, ж<Node> Ꮡliteral) => ast_package.NewLiteralTypeNode⁔(ref f, Ꮡliteral);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateLiteralTypeNode(this ref NodeFactory f, ж<LiteralTypeNode> Ꮡnode, ж<Node> Ꮡliteral) => ast_package.UpdateLiteralTypeNode⁔(ref f, Ꮡnode, Ꮡliteral);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewThisTypeNode(this ref NodeFactory f) => ast_package.NewThisTypeNode⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypePredicateNode(this ref NodeFactory f, ж<AssertsKeyword> ᏑassertsModifier, ж<TypePredicateParameterName> ᏑparameterName, ж<TypeNode> ᏑtypeNode) => ast_package.NewTypePredicateNode⁔(ref f, ᏑassertsModifier, ᏑparameterName, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypePredicateNode(this ref NodeFactory f, ж<TypePredicateNode> Ꮡnode, ж<AssertsKeyword> ᏑassertsModifier, ж<TypePredicateParameterName> ᏑparameterName, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateTypePredicateNode⁔(ref f, Ꮡnode, ᏑassertsModifier, ᏑparameterName, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewImportAttribute(this ref NodeFactory f, ж<ImportAttributeName> Ꮡname, ж<Expression> Ꮡvalue) => ast_package.NewImportAttribute⁔(ref f, Ꮡname, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateImportAttribute(this ref NodeFactory f, ж<ImportAttribute> Ꮡnode, ж<ImportAttributeName> Ꮡname, ж<Expression> Ꮡvalue) => ast_package.UpdateImportAttribute⁔(ref f, Ꮡnode, Ꮡname, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewImportAttributes(this ref NodeFactory f, Kind token, ж<ImportAttributeList> Ꮡattributes, bool multiLine) => ast_package.NewImportAttributes⁔(ref f, token, Ꮡattributes, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateImportAttributes(this ref NodeFactory f, ж<ImportAttributes> Ꮡnode, Kind token, ж<ImportAttributeList> Ꮡattributes, bool multiLine) => ast_package.UpdateImportAttributes⁔(ref f, Ꮡnode, token, Ꮡattributes, multiLine);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeQueryNode(this ref NodeFactory f, ж<EntityName> ᏑexprName, ж<TypeList> ᏑtypeArguments) => ast_package.NewTypeQueryNode⁔(ref f, ᏑexprName, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeQueryNode(this ref NodeFactory f, ж<TypeQueryNode> Ꮡnode, ж<EntityName> ᏑexprName, ж<TypeList> ᏑtypeArguments) => ast_package.UpdateTypeQueryNode⁔(ref f, Ꮡnode, ᏑexprName, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewMappedTypeNode(this ref NodeFactory f, ж<TokenNode> ᏑreadonlyToken, ж<TypeParameterDeclarationNode> ᏑtypeParameter, ж<TypeNode> ᏑnameType, ж<TokenNode> ᏑquestionToken, ж<TypeNode> ᏑtypeNode, ж<TypeElementList> Ꮡmembers) => ast_package.NewMappedTypeNode⁔(ref f, ᏑreadonlyToken, ᏑtypeParameter, ᏑnameType, ᏑquestionToken, ᏑtypeNode, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateMappedTypeNode(this ref NodeFactory f, ж<MappedTypeNode> Ꮡnode, ж<TokenNode> ᏑreadonlyToken, ж<TypeParameterDeclarationNode> ᏑtypeParameter, ж<TypeNode> ᏑnameType, ж<TokenNode> ᏑquestionToken, ж<TypeNode> ᏑtypeNode, ж<TypeElementList> Ꮡmembers) => ast_package.UpdateMappedTypeNode⁔(ref f, Ꮡnode, ᏑreadonlyToken, ᏑtypeParameter, ᏑnameType, ᏑquestionToken, ᏑtypeNode, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeLiteralNode(this ref NodeFactory f, ж<TypeElementList> Ꮡmembers) => ast_package.NewTypeLiteralNode⁔(ref f, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeLiteralNode(this ref NodeFactory f, ж<TypeLiteralNode> Ꮡnode, ж<TypeElementList> Ꮡmembers) => ast_package.UpdateTypeLiteralNode⁔(ref f, Ꮡnode, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTupleTypeNode(this ref NodeFactory f, ж<TypeList> Ꮡelements) => ast_package.NewTupleTypeNode⁔(ref f, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTupleTypeNode(this ref NodeFactory f, ж<TupleTypeNode> Ꮡnode, ж<TypeList> Ꮡelements) => ast_package.UpdateTupleTypeNode⁔(ref f, Ꮡnode, Ꮡelements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewNamedTupleMember(this ref NodeFactory f, ж<DotDotDotToken> ᏑdotDotDotToken, ж<IdentifierNode> Ꮡname, ж<QuestionToken> ᏑquestionToken, ж<TypeNode> ᏑtypeNode) => ast_package.NewNamedTupleMember⁔(ref f, ᏑdotDotDotToken, Ꮡname, ᏑquestionToken, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateNamedTupleMember(this ref NodeFactory f, ж<NamedTupleMember> Ꮡnode, ж<DotDotDotToken> ᏑdotDotDotToken, ж<IdentifierNode> Ꮡname, ж<QuestionToken> ᏑquestionToken, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateNamedTupleMember⁔(ref f, Ꮡnode, ᏑdotDotDotToken, Ꮡname, ᏑquestionToken, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewOptionalTypeNode(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewOptionalTypeNode⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateOptionalTypeNode(this ref NodeFactory f, ж<OptionalTypeNode> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateOptionalTypeNode⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewRestTypeNode(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewRestTypeNode⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateRestTypeNode(this ref NodeFactory f, ж<RestTypeNode> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateRestTypeNode⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewParenthesizedTypeNode(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewParenthesizedTypeNode⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateParenthesizedTypeNode(this ref NodeFactory f, ж<ParenthesizedTypeNode> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateParenthesizedTypeNode⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewFunctionTypeNode(this ref NodeFactory f, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewFunctionTypeNode⁔(ref f, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateFunctionTypeNode(this ref NodeFactory f, ж<FunctionTypeNode> Ꮡnode, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateFunctionTypeNode⁔(ref f, Ꮡnode, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewConstructorTypeNode(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewConstructorTypeNode⁔(ref f, Ꮡmodifiers, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateConstructorTypeNode(this ref NodeFactory f, ж<ConstructorTypeNode> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateConstructorTypeNode⁔(ref f, Ꮡnode, Ꮡmodifiers, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTemplateHead(this ref NodeFactory f, @string text, @string rawText, TokenFlags templateFlags) => ast_package.NewTemplateHead⁔(ref f, text, rawText, templateFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTemplateMiddle(this ref NodeFactory f, @string text, @string rawText, TokenFlags templateFlags) => ast_package.NewTemplateMiddle⁔(ref f, text, rawText, templateFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTemplateTail(this ref NodeFactory f, @string text, @string rawText, TokenFlags templateFlags) => ast_package.NewTemplateTail⁔(ref f, text, rawText, templateFlags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTemplateLiteralTypeNode(this ref NodeFactory f, ж<TemplateHeadNode> Ꮡhead, ж<TemplateLiteralTypeSpanList> ᏑtemplateSpans) => ast_package.NewTemplateLiteralTypeNode⁔(ref f, Ꮡhead, ᏑtemplateSpans);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTemplateLiteralTypeNode(this ref NodeFactory f, ж<TemplateLiteralTypeNode> Ꮡnode, ж<TemplateHeadNode> Ꮡhead, ж<TemplateLiteralTypeSpanList> ᏑtemplateSpans) => ast_package.UpdateTemplateLiteralTypeNode⁔(ref f, Ꮡnode, Ꮡhead, ᏑtemplateSpans);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTemplateLiteralTypeSpan(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode, ж<TemplateMiddleOrTail> Ꮡliteral) => ast_package.NewTemplateLiteralTypeSpan⁔(ref f, ᏑtypeNode, Ꮡliteral);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTemplateLiteralTypeSpan(this ref NodeFactory f, ж<TemplateLiteralTypeSpan> Ꮡnode, ж<TypeNode> ᏑtypeNode, ж<TemplateMiddleOrTail> Ꮡliteral) => ast_package.UpdateTemplateLiteralTypeSpan⁔(ref f, Ꮡnode, ᏑtypeNode, Ꮡliteral);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSyntheticExpression(this ref NodeFactory f, any typeNode, bool isSpread, ж<Node> ᏑtupleNameSource) => ast_package.NewSyntheticExpression⁔(ref f, typeNode, isSpread, ᏑtupleNameSource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSyntheticExpression(this ref NodeFactory f, ж<SyntheticExpression> Ꮡnode, any typeNode, bool isSpread, ж<Node> ᏑtupleNameSource) => ast_package.UpdateSyntheticExpression⁔(ref f, Ꮡnode, typeNode, isSpread, ᏑtupleNameSource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewPartiallyEmittedExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewPartiallyEmittedExpression⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdatePartiallyEmittedExpression(this ref NodeFactory f, ж<PartiallyEmittedExpression> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdatePartiallyEmittedExpression⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxElement(this ref NodeFactory f, ж<JsxOpeningElementNode> ᏑopeningElement, ж<JsxChildList> Ꮡchildren, ж<JsxClosingElementNode> ᏑclosingElement) => ast_package.NewJsxElement⁔(ref f, ᏑopeningElement, Ꮡchildren, ᏑclosingElement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxElement(this ref NodeFactory f, ж<JsxElement> Ꮡnode, ж<JsxOpeningElementNode> ᏑopeningElement, ж<JsxChildList> Ꮡchildren, ж<JsxClosingElementNode> ᏑclosingElement) => ast_package.UpdateJsxElement⁔(ref f, Ꮡnode, ᏑopeningElement, Ꮡchildren, ᏑclosingElement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxAttributes(this ref NodeFactory f, ж<JsxAttributeList> Ꮡproperties) => ast_package.NewJsxAttributes⁔(ref f, Ꮡproperties);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxAttributes(this ref NodeFactory f, ж<JsxAttributes> Ꮡnode, ж<JsxAttributeList> Ꮡproperties) => ast_package.UpdateJsxAttributes⁔(ref f, Ꮡnode, Ꮡproperties);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxNamespacedName(this ref NodeFactory f, ж<IdentifierNode> Ꮡnamespace, ж<IdentifierNode> Ꮡname) => ast_package.NewJsxNamespacedName⁔(ref f, Ꮡnamespace, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxNamespacedName(this ref NodeFactory f, ж<JsxNamespacedName> Ꮡnode, ж<IdentifierNode> Ꮡnamespace, ж<IdentifierNode> Ꮡname) => ast_package.UpdateJsxNamespacedName⁔(ref f, Ꮡnode, Ꮡnamespace, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxOpeningElement(this ref NodeFactory f, ж<JsxTagNameExpression> ᏑtagName, ж<TypeList> ᏑtypeArguments, ж<JsxAttributesNode> Ꮡattributes) => ast_package.NewJsxOpeningElement⁔(ref f, ᏑtagName, ᏑtypeArguments, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxOpeningElement(this ref NodeFactory f, ж<JsxOpeningElement> Ꮡnode, ж<JsxTagNameExpression> ᏑtagName, ж<TypeList> ᏑtypeArguments, ж<JsxAttributesNode> Ꮡattributes) => ast_package.UpdateJsxOpeningElement⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeArguments, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxSelfClosingElement(this ref NodeFactory f, ж<JsxTagNameExpression> ᏑtagName, ж<TypeList> ᏑtypeArguments, ж<JsxAttributesNode> Ꮡattributes) => ast_package.NewJsxSelfClosingElement⁔(ref f, ᏑtagName, ᏑtypeArguments, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxSelfClosingElement(this ref NodeFactory f, ж<JsxSelfClosingElement> Ꮡnode, ж<JsxTagNameExpression> ᏑtagName, ж<TypeList> ᏑtypeArguments, ж<JsxAttributesNode> Ꮡattributes) => ast_package.UpdateJsxSelfClosingElement⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeArguments, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxFragment(this ref NodeFactory f, ж<JsxOpeningFragmentNode> ᏑopeningFragment, ж<JsxChildList> Ꮡchildren, ж<JsxClosingFragmentNode> ᏑclosingFragment) => ast_package.NewJsxFragment⁔(ref f, ᏑopeningFragment, Ꮡchildren, ᏑclosingFragment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxFragment(this ref NodeFactory f, ж<JsxFragment> Ꮡnode, ж<JsxOpeningFragmentNode> ᏑopeningFragment, ж<JsxChildList> Ꮡchildren, ж<JsxClosingFragmentNode> ᏑclosingFragment) => ast_package.UpdateJsxFragment⁔(ref f, Ꮡnode, ᏑopeningFragment, Ꮡchildren, ᏑclosingFragment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxOpeningFragment(this ref NodeFactory f) => ast_package.NewJsxOpeningFragment⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxClosingFragment(this ref NodeFactory f) => ast_package.NewJsxClosingFragment⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxAttribute(this ref NodeFactory f, ж<JsxAttributeName> Ꮡname, ж<JsxAttributeValue> Ꮡinitializer) => ast_package.NewJsxAttribute⁔(ref f, Ꮡname, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxAttribute(this ref NodeFactory f, ж<JsxAttribute> Ꮡnode, ж<JsxAttributeName> Ꮡname, ж<JsxAttributeValue> Ꮡinitializer) => ast_package.UpdateJsxAttribute⁔(ref f, Ꮡnode, Ꮡname, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxSpreadAttribute(this ref NodeFactory f, ж<Expression> Ꮡexpression) => ast_package.NewJsxSpreadAttribute⁔(ref f, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxSpreadAttribute(this ref NodeFactory f, ж<JsxSpreadAttribute> Ꮡnode, ж<Expression> Ꮡexpression) => ast_package.UpdateJsxSpreadAttribute⁔(ref f, Ꮡnode, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxClosingElement(this ref NodeFactory f, ж<JsxTagNameExpression> ᏑtagName) => ast_package.NewJsxClosingElement⁔(ref f, ᏑtagName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxClosingElement(this ref NodeFactory f, ж<JsxClosingElement> Ꮡnode, ж<JsxTagNameExpression> ᏑtagName) => ast_package.UpdateJsxClosingElement⁔(ref f, Ꮡnode, ᏑtagName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxExpression(this ref NodeFactory f, ж<DotDotDotToken> ᏑdotDotDotToken, ж<Expression> Ꮡexpression) => ast_package.NewJsxExpression⁔(ref f, ᏑdotDotDotToken, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJsxExpression(this ref NodeFactory f, ж<JsxExpression> Ꮡnode, ж<DotDotDotToken> ᏑdotDotDotToken, ж<Expression> Ꮡexpression) => ast_package.UpdateJsxExpression⁔(ref f, Ꮡnode, ᏑdotDotDotToken, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJsxText(this ref NodeFactory f, @string text, bool containsOnlyTriviaWhiteSpaces) => ast_package.NewJsxText⁔(ref f, text, containsOnlyTriviaWhiteSpaces);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSyntaxList(this ref NodeFactory f, slice<ж<Node>> children) => ast_package.NewSyntaxList⁔(ref f, children);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSyntaxList(this ref NodeFactory f, ж<SyntaxList> Ꮡnode, slice<ж<Node>> children) => ast_package.UpdateSyntaxList⁔(ref f, Ꮡnode, children);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDoc(this ref NodeFactory f, ж<NodeList> Ꮡcomment, ж<NodeList> Ꮡtags) => ast_package.NewJSDoc⁔(ref f, Ꮡcomment, Ꮡtags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDoc(this ref NodeFactory f, ж<JSDoc> Ꮡnode, ж<NodeList> Ꮡcomment, ж<NodeList> Ꮡtags) => ast_package.UpdateJSDoc⁔(ref f, Ꮡnode, Ꮡcomment, Ꮡtags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocTypeExpression(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewJSDocTypeExpression⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocTypeExpression(this ref NodeFactory f, ж<JSDocTypeExpression> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateJSDocTypeExpression⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocNonNullableType(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewJSDocNonNullableType⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocNonNullableType(this ref NodeFactory f, ж<JSDocNonNullableType> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateJSDocNonNullableType⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocNullableType(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewJSDocNullableType⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocNullableType(this ref NodeFactory f, ж<JSDocNullableType> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateJSDocNullableType⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocAllType(this ref NodeFactory f) => ast_package.NewJSDocAllType⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocVariadicType(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewJSDocVariadicType⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocVariadicType(this ref NodeFactory f, ж<JSDocVariadicType> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateJSDocVariadicType⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocOptionalType(this ref NodeFactory f, ж<TypeNode> ᏑtypeNode) => ast_package.NewJSDocOptionalType⁔(ref f, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocOptionalType(this ref NodeFactory f, ж<JSDocOptionalType> Ꮡnode, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateJSDocOptionalType⁔(ref f, Ꮡnode, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocTypeTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<Node> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocTypeTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocTypeTag(this ref NodeFactory f, ж<JSDocTypeTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<Node> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocTypeTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocUnknownTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocUnknownTag⁔(ref f, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocUnknownTag(this ref NodeFactory f, ж<JSDocUnknownTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocUnknownTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocTemplateTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<Node> Ꮡconstraint, ж<TypeParameterList> ᏑtypeParameters, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocTemplateTag⁔(ref f, ᏑtagName, Ꮡconstraint, ᏑtypeParameters, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocTemplateTag(this ref NodeFactory f, ж<JSDocTemplateTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<Node> Ꮡconstraint, ж<TypeParameterList> ᏑtypeParameters, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocTemplateTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡconstraint, ᏑtypeParameters, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocReturnTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocReturnTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocReturnTag(this ref NodeFactory f, ж<JSDocReturnTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocReturnTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocPublicTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocPublicTag⁔(ref f, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocPublicTag(this ref NodeFactory f, ж<JSDocPublicTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocPublicTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocPrivateTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocPrivateTag⁔(ref f, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocPrivateTag(this ref NodeFactory f, ж<JSDocPrivateTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocPrivateTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocProtectedTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocProtectedTag⁔(ref f, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocProtectedTag(this ref NodeFactory f, ж<JSDocProtectedTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocProtectedTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocReadonlyTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocReadonlyTag⁔(ref f, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocReadonlyTag(this ref NodeFactory f, ж<JSDocReadonlyTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocReadonlyTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocOverrideTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocOverrideTag⁔(ref f, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocOverrideTag(this ref NodeFactory f, ж<JSDocOverrideTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocOverrideTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocDeprecatedTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocDeprecatedTag⁔(ref f, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocDeprecatedTag(this ref NodeFactory f, ж<JSDocDeprecatedTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocDeprecatedTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocSeeTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑnameExpression, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocSeeTag⁔(ref f, ᏑtagName, ᏑnameExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocSeeTag(this ref NodeFactory f, ж<JSDocSeeTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑnameExpression, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocSeeTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑnameExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocImplementsTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<ExpressionWithTypeArgumentsNode> ᏑclassName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocImplementsTag⁔(ref f, ᏑtagName, ᏑclassName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocImplementsTag(this ref NodeFactory f, ж<JSDocImplementsTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<ExpressionWithTypeArgumentsNode> ᏑclassName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocImplementsTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑclassName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocAugmentsTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<ExpressionWithTypeArgumentsNode> ᏑclassName, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocAugmentsTag⁔(ref f, ᏑtagName, ᏑclassName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocAugmentsTag(this ref NodeFactory f, ж<JSDocAugmentsTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<ExpressionWithTypeArgumentsNode> ᏑclassName, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocAugmentsTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑclassName, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocSatisfiesTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocSatisfiesTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocSatisfiesTag(this ref NodeFactory f, ж<JSDocSatisfiesTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocSatisfiesTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocThrowsTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocThrowsTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocThrowsTag(this ref NodeFactory f, ж<JSDocThrowsTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocThrowsTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocThisTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocThisTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocThisTag(this ref NodeFactory f, ж<JSDocThisTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocThisTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocImportTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<ImportClauseNode> ᏑimportClause, ж<Expression> ᏑmoduleSpecifier, ж<ImportAttributesNode> Ꮡattributes, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocImportTag⁔(ref f, ᏑtagName, ᏑimportClause, ᏑmoduleSpecifier, Ꮡattributes, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocImportTag(this ref NodeFactory f, ж<JSDocImportTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<ImportClauseNode> ᏑimportClause, ж<Expression> ᏑmoduleSpecifier, ж<ImportAttributesNode> Ꮡattributes, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocImportTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑimportClause, ᏑmoduleSpecifier, Ꮡattributes, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocCallbackTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<JSDocFullName> Ꮡname, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocCallbackTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡname, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocCallbackTag(this ref NodeFactory f, ж<JSDocCallbackTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<JSDocFullName> Ꮡname, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocCallbackTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡname, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocOverloadTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocOverloadTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocOverloadTag(this ref NodeFactory f, ж<JSDocOverloadTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<TypeNode> ᏑtypeExpression, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocOverloadTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocTypedefTag(this ref NodeFactory f, ж<IdentifierNode> ᏑtagName, ж<Node> ᏑtypeExpression, ж<JSDocFullName> Ꮡname, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocTypedefTag⁔(ref f, ᏑtagName, ᏑtypeExpression, Ꮡname, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocTypedefTag(this ref NodeFactory f, ж<JSDocTypedefTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<Node> ᏑtypeExpression, ж<JSDocFullName> Ꮡname, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocTypedefTag⁔(ref f, Ꮡnode, ᏑtagName, ᏑtypeExpression, Ꮡname, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocSignature(this ref NodeFactory f, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.NewJSDocSignature⁔(ref f, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocSignature(this ref NodeFactory f, ж<JSDocSignature> Ꮡnode, ж<TypeParameterList> ᏑtypeParameters, ж<ParameterList> Ꮡparameters, ж<TypeNode> ᏑtypeNode) => ast_package.UpdateJSDocSignature⁔(ref f, Ꮡnode, ᏑtypeParameters, Ꮡparameters, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocNameReference(this ref NodeFactory f, ж<EntityName> Ꮡname) => ast_package.NewJSDocNameReference⁔(ref f, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocNameReference(this ref NodeFactory f, ж<JSDocNameReference> Ꮡnode, ж<EntityName> Ꮡname) => ast_package.UpdateJSDocNameReference⁔(ref f, Ꮡnode, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewModuleDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, Kind keyword, ж<ModuleName> Ꮡname, ж<TypeLiteralNodeNode> Ꮡattributes, ж<ModuleBody> Ꮡbody) => ast_package.NewModuleDeclaration⁔(ref f, Ꮡmodifiers, keyword, Ꮡname, Ꮡattributes, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateModuleDeclaration(this ref NodeFactory f, ж<ModuleDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, Kind keyword, ж<ModuleName> Ꮡname, ж<TypeLiteralNodeNode> Ꮡattributes, ж<ModuleBody> Ꮡbody) => ast_package.UpdateModuleDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, keyword, Ꮡname, Ꮡattributes, Ꮡbody);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewImportEqualsDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, bool isTypeOnly, ж<IdentifierNode> Ꮡname, ж<ModuleReference> ᏑmoduleReference) => ast_package.NewImportEqualsDeclaration⁔(ref f, Ꮡmodifiers, isTypeOnly, Ꮡname, ᏑmoduleReference);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateImportEqualsDeclaration(this ref NodeFactory f, ж<ImportEqualsDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, bool isTypeOnly, ж<IdentifierNode> Ꮡname, ж<ModuleReference> ᏑmoduleReference) => ast_package.UpdateImportEqualsDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, isTypeOnly, Ꮡname, ᏑmoduleReference);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewExportDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, bool isTypeOnly, ж<NamedExportBindings> ᏑexportClause, ж<Expression> ᏑmoduleSpecifier, ж<ImportAttributesNode> Ꮡattributes) => ast_package.NewExportDeclaration⁔(ref f, Ꮡmodifiers, isTypeOnly, ᏑexportClause, ᏑmoduleSpecifier, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateExportDeclaration(this ref NodeFactory f, ж<ExportDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, bool isTypeOnly, ж<NamedExportBindings> ᏑexportClause, ж<Expression> ᏑmoduleSpecifier, ж<ImportAttributesNode> Ꮡattributes) => ast_package.UpdateExportDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, isTypeOnly, ᏑexportClause, ᏑmoduleSpecifier, Ꮡattributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewImportTypeNode(this ref NodeFactory f, bool isTypeOf, ж<TypeNode> Ꮡargument, ж<ImportAttributesNode> Ꮡattributes, ж<EntityName> Ꮡqualifier, ж<TypeList> ᏑtypeArguments) => ast_package.NewImportTypeNode⁔(ref f, isTypeOf, Ꮡargument, Ꮡattributes, Ꮡqualifier, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateImportTypeNode(this ref NodeFactory f, ж<ImportTypeNode> Ꮡnode, bool isTypeOf, ж<TypeNode> Ꮡargument, ж<ImportAttributesNode> Ꮡattributes, ж<EntityName> Ꮡqualifier, ж<TypeList> ᏑtypeArguments) => ast_package.UpdateImportTypeNode⁔(ref f, Ꮡnode, isTypeOf, Ꮡargument, Ꮡattributes, Ꮡqualifier, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewImportClause(this ref NodeFactory f, ImportPhaseModifierSyntaxKind phaseModifier, ж<IdentifierNode> Ꮡname, ж<NamedImportBindings> ᏑnamedBindings) => ast_package.NewImportClause⁔(ref f, phaseModifier, Ꮡname, ᏑnamedBindings);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateImportClause(this ref NodeFactory f, ж<ImportClause> Ꮡnode, ImportPhaseModifierSyntaxKind phaseModifier, ж<IdentifierNode> Ꮡname, ж<NamedImportBindings> ᏑnamedBindings) => ast_package.UpdateImportClause⁔(ref f, Ꮡnode, phaseModifier, Ꮡname, ᏑnamedBindings);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewImportSpecifier(this ref NodeFactory f, bool isTypeOnly, ж<ModuleExportName> ᏑpropertyName, ж<IdentifierNode> Ꮡname) => ast_package.NewImportSpecifier⁔(ref f, isTypeOnly, ᏑpropertyName, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateImportSpecifier(this ref NodeFactory f, ж<ImportSpecifier> Ꮡnode, bool isTypeOnly, ж<ModuleExportName> ᏑpropertyName, ж<IdentifierNode> Ꮡname) => ast_package.UpdateImportSpecifier⁔(ref f, Ꮡnode, isTypeOnly, ᏑpropertyName, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocText(this ref NodeFactory f, slice<@string> text) => ast_package.NewJSDocText⁔(ref f, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocLink(this ref NodeFactory f, ж<EntityName> Ꮡname, slice<@string> text) => ast_package.NewJSDocLink⁔(ref f, Ꮡname, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocLink(this ref NodeFactory f, ж<JSDocLink> Ꮡnode, ж<EntityName> Ꮡname, slice<@string> text) => ast_package.UpdateJSDocLink⁔(ref f, Ꮡnode, Ꮡname, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocLinkPlain(this ref NodeFactory f, ж<EntityName> Ꮡname, slice<@string> text) => ast_package.NewJSDocLinkPlain⁔(ref f, Ꮡname, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocLinkPlain(this ref NodeFactory f, ж<JSDocLinkPlain> Ꮡnode, ж<EntityName> Ꮡname, slice<@string> text) => ast_package.UpdateJSDocLinkPlain⁔(ref f, Ꮡnode, Ꮡname, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocLinkCode(this ref NodeFactory f, ж<EntityName> Ꮡname, slice<@string> text) => ast_package.NewJSDocLinkCode⁔(ref f, Ꮡname, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocLinkCode(this ref NodeFactory f, ж<JSDocLinkCode> Ꮡnode, ж<EntityName> Ꮡname, slice<@string> text) => ast_package.UpdateJSDocLinkCode⁔(ref f, Ꮡnode, Ꮡname, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewTypeParameterDeclaration(this ref NodeFactory f, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeNode> Ꮡconstraint, ж<Expression> Ꮡexpression, ж<TypeNode> ᏑdefaultType) => ast_package.NewTypeParameterDeclaration⁔(ref f, Ꮡmodifiers, Ꮡname, Ꮡconstraint, Ꮡexpression, ᏑdefaultType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateTypeParameterDeclaration(this ref NodeFactory f, ж<TypeParameterDeclaration> Ꮡnode, ж<ModifierList> Ꮡmodifiers, ж<IdentifierNode> Ꮡname, ж<TypeNode> Ꮡconstraint, ж<Expression> Ꮡexpression, ж<TypeNode> ᏑdefaultType) => ast_package.UpdateTypeParameterDeclaration⁔(ref f, Ꮡnode, Ꮡmodifiers, Ꮡname, Ꮡconstraint, Ꮡexpression, ᏑdefaultType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewSyntheticReferenceExpression(this ref NodeFactory f, ж<Expression> Ꮡexpression, ж<Expression> ᏑthisArg) => ast_package.NewSyntheticReferenceExpression⁔(ref f, Ꮡexpression, ᏑthisArg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateSyntheticReferenceExpression(this ref NodeFactory f, ж<SyntheticReferenceExpression> Ꮡnode, ж<Expression> Ꮡexpression, ж<Expression> ᏑthisArg) => ast_package.UpdateSyntheticReferenceExpression⁔(ref f, Ꮡnode, Ꮡexpression, ᏑthisArg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocTypeLiteral(this ref NodeFactory f, slice<ж<Node>> jsdocPropertyTags, bool isArrayType) => ast_package.NewJSDocTypeLiteral⁔(ref f, jsdocPropertyTags, isArrayType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocTypeLiteral(this ref NodeFactory f, ж<JSDocTypeLiteral> Ꮡnode, slice<ж<Node>> jsdocPropertyTags, bool isArrayType) => ast_package.UpdateJSDocTypeLiteral⁔(ref f, Ꮡnode, jsdocPropertyTags, isArrayType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> NewJSDocParameterOrPropertyTag(this ref NodeFactory f, Kind kind, ж<IdentifierNode> ᏑtagName, ж<EntityName> Ꮡname, bool isBracketed, ж<TypeNode> ᏑtypeExpression, bool isNameFirst, ж<NodeList> Ꮡcomment) => ast_package.NewJSDocParameterOrPropertyTag⁔(ref f, kind, ᏑtagName, Ꮡname, isBracketed, ᏑtypeExpression, isNameFirst, Ꮡcomment);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> UpdateJSDocParameterOrPropertyTag(this ref NodeFactory f, ж<JSDocParameterOrPropertyTag> Ꮡnode, ж<IdentifierNode> ᏑtagName, ж<EntityName> Ꮡname, bool isBracketed, ж<TypeNode> ᏑtypeExpression, bool isNameFirst, ж<NodeList> Ꮡcomment) => ast_package.UpdateJSDocParameterOrPropertyTag⁔(ref f, Ꮡnode, ᏑtagName, Ꮡname, isBracketed, ᏑtypeExpression, isNameFirst, Ꮡcomment);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> DeepCloneNode(this ж<NodeFactory> Ꮡf, ж<Node> Ꮡnode) => ast_package.DeepCloneNode⁔(Ꮡf, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> DeepCloneReparse(this ж<NodeFactory> Ꮡf, ж<Node> Ꮡnode) => ast_package.DeepCloneReparse⁔(Ꮡf, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifierList> DeepCloneReparseModifiers(this ж<NodeFactory> Ꮡf, ж<ModifierList> Ꮡmodifiers) => ast_package.DeepCloneReparseModifiers⁔(Ꮡf, Ꮡmodifiers);
}
partial class astᴛNodeList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Pos(this ref NodeList list) => ast_package.Pos⁔(ref list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint End(this ref NodeList list) => ast_package.End⁔(ref list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasTrailingComma(this ref NodeList list) => ast_package.HasTrailingComma⁔(ref list);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<NodeList> Clone(this ref NodeList list, NodeFactoryCoercible f) => ast_package.Clone⁔(ref list, f);
}
partial class astᴛNodeVisitor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SourceFile> VisitSourceFile(this ref NodeVisitor v, ж<SourceFile> Ꮡnode) => ast_package.VisitSourceFile⁔(ref v, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> VisitNode(this ref NodeVisitor v, ж<Node> Ꮡnode) => ast_package.VisitNode⁔(ref v, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Statement> VisitEmbeddedStatement(this ref NodeVisitor v, ж<Statement> Ꮡnode) => ast_package.VisitEmbeddedStatement⁔(ref v, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeList> VisitNodes(this ref NodeVisitor v, ж<NodeList> Ꮡnodes) => ast_package.VisitNodes⁔(ref v, Ꮡnodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifierList> VisitModifiers(this ref NodeVisitor v, ж<ModifierList> Ꮡnodes) => ast_package.VisitModifiers⁔(ref v, Ꮡnodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<Node>> result, bool changed) VisitSlice(this ref NodeVisitor v, slice<ж<Node>> nodes) => ast_package.VisitSlice⁔(ref v, nodes);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> VisitEachChild(this ж<NodeVisitor> Ꮡv, ж<Node> Ꮡnode) => ast_package.VisitEachChild⁔(Ꮡv, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<Node> visitNode(this ж<NodeVisitor> Ꮡv, ж<Node> Ꮡnode) => ast_package.visitNode⁔(Ꮡv, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<Node> visitEmbeddedStatement(this ж<NodeVisitor> Ꮡv, ж<Node> Ꮡnode) => ast_package.visitEmbeddedStatement⁔(Ꮡv, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<Statement> visitIterationBody(this ж<NodeVisitor> Ꮡv, ж<Statement> Ꮡnode) => ast_package.visitIterationBody⁔(Ꮡv, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<BlockOrExpression> visitFunctionBody(this ж<NodeVisitor> Ꮡv, ж<BlockOrExpression> Ꮡnode) => ast_package.visitFunctionBody⁔(Ꮡv, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<Node> visitToken(this ж<NodeVisitor> Ꮡv, ж<Node> Ꮡnode) => ast_package.visitToken⁔(Ꮡv, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<NodeList> visitNodes(this ж<NodeVisitor> Ꮡv, ж<NodeList> Ꮡnodes) => ast_package.visitNodes⁔(Ꮡv, Ꮡnodes);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ModifierList> visitModifiers(this ж<NodeVisitor> Ꮡv, ж<ModifierList> Ꮡnodes) => ast_package.visitModifiers⁔(Ꮡv, Ꮡnodes);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ParameterList> visitParameters(this ж<NodeVisitor> Ꮡv, ж<ParameterList> Ꮡnodes) => ast_package.visitParameters⁔(Ꮡv, Ꮡnodes);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<StatementList> visitTopLevelStatements(this ж<NodeVisitor> Ꮡv, ж<StatementList> Ꮡnodes) => ast_package.visitTopLevelStatements⁔(Ꮡv, Ꮡnodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Statement> liftToBlock(this ref NodeVisitor v, ж<Statement> Ꮡnode) => ast_package.liftToBlock⁔(ref v, Ꮡnode);
}
partial class astᴛNonNullExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref NonNullExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref NonNullExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<NonNullExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NonNullExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛNotEmittedStatement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NotEmittedStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛNotEmittedTypeElement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NotEmittedTypeElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛNumericLiteral {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<NumericLiteral> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛObjectLiteralExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ObjectLiteralExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ObjectLiteralExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ObjectLiteralExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ObjectLiteralExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ObjectLiteralExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛOmittedExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<OmittedExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛOptionalTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref OptionalTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<OptionalTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<OptionalTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛParameterDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ParameterDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref ParameterDeclaration node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ParameterDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ParameterDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ParameterDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ParameterDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛParenthesizedExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ParenthesizedExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ParenthesizedExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ParenthesizedExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref ParenthesizedExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛParenthesizedTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ParenthesizedTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ParenthesizedTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ParenthesizedTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛPartiallyEmittedExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref PartiallyEmittedExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<PartiallyEmittedExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PartiallyEmittedExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref PartiallyEmittedExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛPositionMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsAsciiOnly(this ref PositionMap pm) => ast_package.IsAsciiOnly⁔(ref pm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint UTF8ToUTF16(this ref PositionMap pm, nint utf8Offset) => ast_package.UTF8ToUTF16⁔(ref pm, utf8Offset);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint UTF16ToUTF8(this ref PositionMap pm, nint utf16Offset) => ast_package.UTF16ToUTF8⁔(ref pm, utf16Offset);
}
partial class astᴛPostfixUnaryExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref PostfixUnaryExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<PostfixUnaryExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PostfixUnaryExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref PostfixUnaryExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛPragmaSpecification {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsTripleSlash(this ref PragmaSpecification spec) => ast_package.IsTripleSlash⁔(ref spec);
}
partial class astᴛPrefixUnaryExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref PrefixUnaryExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<PrefixUnaryExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PrefixUnaryExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref PrefixUnaryExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛPrivateIdentifier {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref PrivateIdentifier node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PrivateIdentifier> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛPropertyAccessExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref PropertyAccessExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref PropertyAccessExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref PropertyAccessExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<PropertyAccessExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PropertyAccessExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref PropertyAccessExpression node) => ast_package.Name⁔(ref node);
}
partial class astᴛPropertyAssignment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref PropertyAssignment node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref PropertyAssignment node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<PropertyAssignment> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PropertyAssignment> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref PropertyAssignment node) => ast_package.Name⁔(ref node);
}
partial class astᴛPropertyDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref PropertyDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref PropertyDeclaration node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref PropertyDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<PropertyDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PropertyDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref PropertyDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛPropertySignatureDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref PropertySignatureDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<PropertySignatureDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<PropertySignatureDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref PropertySignatureDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛQualifiedName {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref QualifiedName node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<QualifiedName> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<QualifiedName> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref QualifiedName node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛRegularExpressionLiteral {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<RegularExpressionLiteral> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛRestTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref RestTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<RestTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<RestTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛReturnStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ReturnStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ReturnStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ReturnStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ReturnStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛSatisfiesExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref SatisfiesExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref SatisfiesExpression node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref SatisfiesExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SatisfiesExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SatisfiesExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛSemicolonClassElement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SemicolonClassElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛSetAccessorDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref SetAccessorDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SetAccessorDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SetAccessorDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref SetAccessorDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛShorthandPropertyAssignment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref ShorthandPropertyAssignment node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref ShorthandPropertyAssignment node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ShorthandPropertyAssignment> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ShorthandPropertyAssignment> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref ShorthandPropertyAssignment node) => ast_package.Name⁔(ref node);
}
partial class astᴛSourceFile {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SourceFileParseOptions ParseOptions(this ref SourceFile node) => ast_package.ParseOptions⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Text(this ref SourceFile node) => ast_package.Text⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OriginalText(this ref SourceFile node) => ast_package.OriginalText⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OriginalFileName(this ref SourceFile node) => ast_package.OriginalFileName⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<spanmap.SpanMap> SpanMap(this ref SourceFile node) => ast_package.SpanMap⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ContentMapper(this ref SourceFile node) => ast_package.ContentMapper⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsContentMapperFailureStub(this ref SourceFile node) => ast_package.IsContentMapperFailureStub⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ContentMapperTransformIdentity(this ref SourceFile node) => ast_package.ContentMapperTransformIdentity⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string VirtualFileName(this ref SourceFile node) => ast_package.VirtualFileName⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SourceFileParseOptions ContentMapperParseOptions(this ref SourceFile node) => ast_package.ContentMapperParseOptions⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetContentMapperInfo(this ref SourceFile node, ContentMapperSourceFileInfo infoʗp) => ast_package.SetContentMapperInfo⁔(ref node, infoʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<MappedDiagnosticDirective> DiagnosticDirectives(this ref SourceFile node) => ast_package.DiagnosticDirectives⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<SourceFile>> SupplementalSourceFiles(this ref SourceFile node) => ast_package.SupplementalSourceFiles⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SourceFile> CanonicalSourceFile(this ref SourceFile node) => ast_package.CanonicalSourceFile⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsContentMapperSupplemental(this ref SourceFile node) => ast_package.IsContentMapperSupplemental⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasIdentifier(this ж<SourceFile> Ꮡfile, @string name) => ast_package.HasIdentifier⁔(Ꮡfile, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string FileName(this ref SourceFile node) => ast_package.FileName⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static tspath.Path Path(this ref SourceFile node) => ast_package.Path⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<LiteralLikeNode>> Imports(this ref SourceFile node) => ast_package.Imports⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> Diagnostics(this ref SourceFile node) => ast_package.Diagnostics⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetDiagnostics(this ref SourceFile node, slice<ж<Diagnostic>> diags) => ast_package.SetDiagnostics⁔(ref node, diags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> JSDiagnostics(this ref SourceFile node) => ast_package.JSDiagnostics⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetJSDiagnostics(this ref SourceFile node, slice<ж<Diagnostic>> diags) => ast_package.SetJSDiagnostics⁔(ref node, diags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> JSDocDiagnostics(this ref SourceFile node) => ast_package.JSDocDiagnostics⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetJSDocDiagnostics(this ref SourceFile node, slice<ж<Diagnostic>> diags) => ast_package.SetJSDocDiagnostics⁔(ref node, diags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetJSDocCache(this ref SourceFile node, map<ж<Node>, slice<ж<Node>>> cache) => ast_package.SetJSDocCache⁔(ref node, cache);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetHasLazyJSDoc(this ref SourceFile node, bool lazy) => ast_package.SetHasLazyJSDoc⁔(ref node, lazy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<Node>> resolveJSDoc(this ж<SourceFile> Ꮡnode, ж<Node> Ꮡn) => ast_package.resolveJSDoc⁔(Ꮡnode, Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<Diagnostic>> BindDiagnostics(this ref SourceFile node) => ast_package.BindDiagnostics⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetBindDiagnostics(this ref SourceFile node, slice<ж<Diagnostic>> diags) => ast_package.SetBindDiagnostics⁔(ref node, diags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref SourceFile node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SourceFile> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsJS(this ж<SourceFile> Ꮡnode) => ast_package.IsJS⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void copyFrom(this ref SourceFile node, ж<SourceFile> Ꮡother) => ast_package.copyFrom⁔(ref node, Ꮡother);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SourceFile> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref SourceFile node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<core.TextPos> ECMALineMap(this ж<SourceFile> Ꮡnode) => ast_package.ECMALineMap⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, nint> GetNameTable(this ж<SourceFile> Ꮡfile) => ast_package.GetNameTable⁔(Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsBound(this ж<SourceFile> Ꮡnode) => ast_package.IsBound⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PositionMap> GetPositionMap(this ж<SourceFile> Ꮡfile) => ast_package.GetPositionMap⁔(Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void BindOnce(this ж<SourceFile> Ꮡnode, Action bind) => ast_package.BindOnce⁔(Ꮡnode, bind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TokenNode> GetOrCreateToken(this ж<SourceFile> Ꮡnode, Kind kind, nint pos, nint end, ж<Node> Ꮡparent, TokenFlags flags) => ast_package.GetOrCreateToken⁔(Ꮡnode, kind, pos, end, Ꮡparent, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, slice<ж<Node>>> GetDeclarationMap(this ж<SourceFile> Ꮡnode) => ast_package.GetDeclarationMap⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<@string, slice<ж<Node>>> computeDeclarationMap(this ж<SourceFile> Ꮡnode) => ast_package.computeDeclarationMap⁔(Ꮡnode);
}
partial class astᴛSpreadAssignment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref SpreadAssignment node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref SpreadAssignment node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SpreadAssignment> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SpreadAssignment> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛSpreadElement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref SpreadElement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref SpreadElement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SpreadElement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SpreadElement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛStringLiteral {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<StringLiteral> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛSwitchStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref SwitchStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SwitchStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SwitchStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref SwitchStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛSymbol {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsExternalModule(this ref Symbol s) => ast_package.IsExternalModule⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsStatic(this ref Symbol s) => ast_package.IsStatic⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SymbolFlags CombinedLocalAndExportSymbolFlags(this ref Symbol s) => ast_package.CombinedLocalAndExportSymbolFlags⁔(ref s);
}
partial class astᴛSyntaxList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref SyntaxList node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SyntaxList> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SyntaxList> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛSyntheticExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref SyntheticExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SyntheticExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SyntheticExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛSyntheticReferenceExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref SyntheticReferenceExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<SyntheticReferenceExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<SyntheticReferenceExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref SyntheticReferenceExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛTaggedTemplateExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TaggedTemplateExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TaggedTemplateExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TaggedTemplateExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TaggedTemplateExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTemplateExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TemplateExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TemplateExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TemplateExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TemplateExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛTemplateHead {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TemplateHead node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TemplateHead> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTemplateLiteralLikeNodeBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LiteralLikeNodeBase> LiteralLikeData(this ж<TemplateLiteralLikeNodeBase> Ꮡnode) => ast_package.LiteralLikeData⁔(Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TemplateLiteralLikeNodeBase> TemplateLiteralLikeData(this ж<TemplateLiteralLikeNodeBase> Ꮡnode) => ast_package.TemplateLiteralLikeData⁔(Ꮡnode);
}
partial class astᴛTemplateLiteralTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TemplateLiteralTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TemplateLiteralTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TemplateLiteralTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTemplateLiteralTypeSpan {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TemplateLiteralTypeSpan node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TemplateLiteralTypeSpan> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TemplateLiteralTypeSpan> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTemplateMiddle {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TemplateMiddle node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TemplateMiddle> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTemplateSpan {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TemplateSpan node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TemplateSpan> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TemplateSpan> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TemplateSpan node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛTemplateTail {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TemplateTail node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TemplateTail> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛThisTypeNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ThisTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛThrowStatement {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref ThrowStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<ThrowStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<ThrowStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref ThrowStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛToken {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref Token node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<Token> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTryStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TryStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TryStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TryStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TryStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛTupleTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TupleTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TupleTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TupleTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTypeAliasDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TypeAliasDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeAliasDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> Clone(this ж<TypeAliasDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref TypeAliasDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛTypeAssertion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TypeAssertion node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref TypeAssertion node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TypeAssertion node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeAssertion> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypeAssertion> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTypeLiteralNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TypeLiteralNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeLiteralNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypeLiteralNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTypeOfExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref TypeOfExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeOfExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypeOfExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref TypeOfExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛTypeOperatorNode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref TypeOperatorNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeOperatorNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypeOperatorNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTypeParameterDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TypeParameterDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeParameterDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypeParameterDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref TypeParameterDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛTypePredicateNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TypePredicateNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypePredicateNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypePredicateNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTypeQueryNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TypeQueryNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeQueryNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypeQueryNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTypeReferenceNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref TypeReferenceNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<TypeReferenceNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<TypeReferenceNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛTypeSyntaxBase {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref TypeSyntaxBase node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref TypeSyntaxBase node) => ast_package.propagateSubtreeFacts⁔(ref node);
}
partial class astᴛUnionTypeNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref UnionTypeNode node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<UnionTypeNode> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<UnionTypeNode> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛVariableDeclaration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref VariableDeclaration node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref VariableDeclaration node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<VariableDeclaration> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<VariableDeclaration> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeclarationName> Name(this ref VariableDeclaration node) => ast_package.Name⁔(ref node);
}
partial class astᴛVariableDeclarationList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref VariableDeclarationList node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts propagateSubtreeFacts(this ref VariableDeclarationList node) => ast_package.propagateSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref VariableDeclarationList node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<VariableDeclarationList> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<VariableDeclarationList> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛVariableStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref VariableStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref VariableStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<VariableStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<VariableStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛVoidExpression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool ForEachChild(this ref VoidExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<VoidExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<VoidExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SubtreeFacts computeSubtreeFacts(this ref VoidExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛWhileStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref WhileStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<WhileStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<WhileStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref WhileStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛWithStatement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref WithStatement node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<WithStatement> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<WithStatement> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref WithStatement node) => ast_package.computeSubtreeFacts⁔(ref node);
}
partial class astᴛYieldExpression {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SubtreeFacts computeSubtreeFacts(this ref YieldExpression node) => ast_package.computeSubtreeFacts⁔(ref node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ForEachChild(this ref YieldExpression node, Visitor v) => ast_package.ForEachChild⁔(ref node, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Node> VisitEachChild(this ж<YieldExpression> Ꮡnode, ж<NodeVisitor> Ꮡv) => ast_package.VisitEachChild⁔(Ꮡnode, Ꮡv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Node> Clone(this ж<YieldExpression> Ꮡnode, NodeFactoryCoercible f) => ast_package.Clone⁔(Ꮡnode, f);
}
partial class astᴛhasFileNameImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string FileName(this ref hasFileNameImpl h) => ast_package.FileName⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static tspath.Path Path(this ref hasFileNameImpl h) => ast_package.Path⁔(ref h);
}
// </MethodForwarders>

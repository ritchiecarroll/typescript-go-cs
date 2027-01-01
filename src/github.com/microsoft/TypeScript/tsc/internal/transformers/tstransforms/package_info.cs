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
global using astꓸAsteriskToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBinaryOperatorToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBindingName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBlockNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBlockOrExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸCatchClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸClassElement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸClassElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸColonToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸConciseBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclarationName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDotDotDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸEntityName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸEnumDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸEnumMemberList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸEqualsGreaterThanToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸEqualsToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExclamationToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸFunctionBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸHeritageClauseElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸHeritageClauseList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸIdentifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportPhaseModifierSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸImportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸJsxAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxTagNameExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸKeywordExpressionSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸLeftHandSideExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸMemberName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleReference = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNamedExportBindings = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNamedImportBindings = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNodeBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸPropertyName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTemplateLiteral = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸTypeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸVariableDeclarationListNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationNodeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.tstransforms_package;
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
[assembly: GoFieldAccess(typeof(RuntimeSyntaxTransformer))]
[assembly: GoFieldAccess(typeof(allDecorators))]
[assembly: GoFieldAccess(typeof(astꓸBinaryOperatorToken))]
[assembly: GoFieldAccess(typeof(astꓸClassElementList))]
[assembly: GoFieldAccess(typeof(astꓸDeclarationName))]
[assembly: GoFieldAccess(typeof(astꓸEntityName))]
[assembly: GoFieldAccess(typeof(astꓸEnumMemberList))]
[assembly: GoFieldAccess(typeof(astꓸExportSpecifierList))]
[assembly: GoFieldAccess(typeof(astꓸExpression))]
[assembly: GoFieldAccess(typeof(astꓸImportSpecifierList))]
[assembly: GoFieldAccess(typeof(astꓸModuleReference))]
[assembly: GoFieldAccess(typeof(astꓸNodeBody))]
[assembly: GoFieldAccess(typeof(astꓸParameterList))]
[assembly: GoFieldAccess(typeof(astꓸStatement))]
[assembly: GoFieldAccess(typeof(astꓸStatementList))]
[assembly: GoFieldAccess(typeof(astꓸTypeList))]
[assembly: GoFieldAccess(typeof(astꓸVariableDeclarationNodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ArrowFunction))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BinaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Block))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.CallExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ClassDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ClassExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ConditionalExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ConditionalTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.HeritageClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ImportClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ImportEqualsDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.IntersectionTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.LiteralTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.MethodDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ModifierList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ModuleBlock))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ParameterDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.PrefixUnaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.QualifiedName))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TaggedTemplateExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TryStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TypeOperatorNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TypePredicateNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.UnionTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableDeclarationList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.CompilerOptions))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package.EmitContext))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/tstransforms/importelision.go", "importelision.cs", "ABEiooKCgpSCpqKC1pSCgqaCpqSGgoKClNSkgoKChJSkhJSkgoKElKSElKSElKSCgoKChKb0goKElKSElKSCgoKCpKTIgqaIpqKCpqKCpqKC")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/tstransforms/legacydecorators.go", "legacydecorators.cs", "ABQyooKmtIKmlKSmpKSkpKSkpKSkgoKCgoKCpMiEgpK2pqiCgrSmooKUgpSCgqaigpSClIKCpqKGgpSmogAQEoaCgoKClKyigoKCgoKCgvamooKUgqYAEhqiABYeogAWHqIAGCKiABEWpAARFKKCgqaClAACEriCgoKUgqYABxKClKaCpoKuAAOuAYKCgoKCgoKUuIKCgoKsmoKUmIKCggAPDIKCgqaCgpQABhCCmIKClMyUsoKCgpSCgpSCgoKUlKaClKaigoKSgpiClJSCgqYAAhCygpSCgqaCgqQAAhCCgoKCgpQAAhCijIKClIKClIKmgoK8goKCgpSCgoKmgqaipqKmgqaCgpSCgpSCgpSClIKmAAcggoKCgpSClAACFqKUgpSkpKQABBSigpSCgoKCgqaCpoKCgqaCptyigoKUpqKClIKCgpSClAACEqKCgoKCgoKCgpSCgoKClLqmooKCgoKCgpQACwymAAIWgoKCgpQAAhKCAAIWooKUgoKCpgACFoKCgoKCgqYAAhKygoKCAAJEgoKChpim3oKCpqIAAhCygqiCgpSCgoKCpoKCgoKCuoK4AAIQgoKClKaCgpSmggAMEKKCgoKCgpSCgrQ=", "515-525:1", "", "149=Factory/2/2/2,Modifiers/1/1/2,elideModifiers/1/1/2,Visitor/1/2/4,Name/1/1/4,VisitNode/1/2/4,Visitor/2/2/7,VisitNode/2/2/7;207=Factory/1/1/1,Visitor/1/2/3,Modifiers/1/1/3,VisitModifiers/1/1/3,AsNode/1/2/4,visitPropertyNameOfClassElement/1/1/4,Visitor/2/2/7,VisitNode/1/1/7,UpdatePropertyDeclaration/1/1/1,AsNode/2/2/9;229=Factory/1/1/1,Visitor/1/3/3,Modifiers/1/1/3,VisitModifiers/1/1/3,AsNode/1/2/4,visitPropertyNameOfClassElement/1/1/4,Visitor/2/3/6,VisitNodes/1/1/6,Visitor/3/3/9,VisitNode/1/1/9,UpdateGetAccessorDeclaration/1/1/1,AsNode/2/2/11;255=Factory/1/1/1,Visitor/1/3/3,Modifiers/1/1/3,VisitModifiers/1/1/3,AsNode/1/2/4,visitPropertyNameOfClassElement/1/1/4,Visitor/2/3/6,VisitNodes/1/1/6,Visitor/3/3/9,VisitNode/1/1/9,UpdateSetAccessorDeclaration/1/1/1,AsNode/2/2/11;281=Factory/1/1/1,Visitor/1/3/3,Modifiers/1/1/3,VisitModifiers/1/1/3,AsNode/1/2/5,visitPropertyNameOfClassElement/1/1/5,Visitor/2/3/8,VisitNodes/1/1/8,Visitor/3/3/11,VisitNode/1/1/11,UpdateMethodDeclaration/1/1/1,AsNode/2/2/13;309=Visitor/1/3/2,Modifiers/1/1/2,VisitModifiers/1/1/2,Visitor/2/3/4,VisitNodes/1/1/4,Visitor/3/3/7,VisitNode/1/1/7;330=Visitor/1/3/2,Modifiers/1/1/2,VisitModifiers/1/1/2,Name/1/1/3,Visitor/2/3/5,VisitNodes/1/2/5,Visitor/3/3/6,VisitNodes/2/2/6;431=Factory/3/6/1,Factory/4/6/1,Factory/5/6/2,Factory/6/6/2,NewKeywordExpression/1/1/2,NewAssignmentExpression/1/1/2,NewExpressionStatement/1/1/1,NewNodeList/1/1/1;773=Factory/2/4/3,Factory/3/4/3,Factory/4/4/3,NewNodeList/1/2/3,NewBlock/1/1/3,NewClassStaticBlockDeclaration/1/1/3;891=Visitor/1/1/1,Expression/1/2/1,VisitNode/1/1/1,Expression/2/2/3;919=Factory/2/3/1,AsNode/1/1/1,GetDeclarationName/1/1/1,Factory/3/3/3,NewIdentifier/1/1/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/tstransforms/metadata.go", "metadata.cs", "ABcwogAIDKaygqaUpKSkpKSkgoKCgqKCgqSCgoKkyIKmgqaygoKUkpSCABIUsoKClJKUggASFKKCpoIAEhSigqaCAB4cooKmggAYGKKCpoIAGBiigoKCgpSCgoKUlIKCgoKmgoKCgoKCgoKUpqKClIKUgoKCgpSCgoKUlIKCgoKCgoKClAACEISClIKUpoKCgoKUgoKUgoKUpoKCggAXIIIAFyCCABcggsKUAAIUopSkAAIUogACFKKUpKQ=", "", "", "27=IsTrue/1/1/1,GetEmitScriptTarget/1/1/3,GetStrictOptionValue/1/1/4;111=Visitor/1/4/3,Name/1/1/3,VisitNode/1/1/3,Visitor/2/4/4,VisitNodes/1/3/4,Visitor/3/4/5,VisitNodes/2/3/5,Visitor/4/4/6,VisitNodes/3/3/6;143=Visitor/1/4/3,Name/1/1/3,VisitNode/1/1/3,Visitor/2/4/4,VisitNodes/1/3/4,Visitor/3/4/5,VisitNodes/2/3/5,Visitor/4/4/6,VisitNodes/3/3/6;170=Visitor/1/4/3,Name/1/1/3,VisitNode/1/4/3,Visitor/2/4/4,VisitNode/2/4/4,Visitor/3/4/5,VisitNode/3/4/5,Visitor/4/4/6,VisitNode/4/4/6;197=Visitor/1/8/3,VisitNode/1/6/3,Visitor/2/8/4,Name/1/1/4,VisitNode/2/6/4,Visitor/3/8/5,VisitNode/3/6/5,Visitor/4/8/6,VisitNodes/1/2/6,Visitor/5/8/7,VisitNodes/2/2/7,Visitor/6/8/8,VisitNode/4/6/8,Visitor/7/8/9,VisitNode/5/6/9,Visitor/8/8/10,VisitNode/6/6/10;236=Visitor/1/6/3,Name/1/1/3,VisitNode/1/4/3,Visitor/2/6/4,VisitNodes/1/2/4,Visitor/3/6/5,VisitNodes/2/2/5,Visitor/4/6/6,VisitNode/2/4/6,Visitor/5/6/7,VisitNode/3/4/7,Visitor/6/6/8,VisitNode/4/4/8;269=Visitor/1/6/3,Name/1/1/3,VisitNode/1/4/3,Visitor/2/6/4,VisitNodes/1/2/4,Visitor/3/6/5,VisitNodes/2/2/5,Visitor/4/6/6,VisitNode/2/4/6,Visitor/5/6/7,VisitNode/3/4/7,Visitor/6/6/8,VisitNode/4/4/8;395=Factory/2/5/2,NewIdentifier/1/1/2,Factory/3/5/5,Factory/4/5/8,NewNodeList/1/1/8,Factory/5/5/11,NewToken/1/1/11,SerializeTypeOfNode/1/1/12,NewArrowFunction/1/1/5;420=Factory/2/5/2,NewIdentifier/1/1/2,Factory/3/5/5,Factory/4/5/8,NewNodeList/1/1/8,Factory/5/5/11,NewToken/1/1/11,SerializeParameterTypesOfNode/1/1/12,NewArrowFunction/1/1/5;445=Factory/2/5/2,NewIdentifier/1/1/2,Factory/3/5/5,Factory/4/5/8,NewNodeList/1/1/8,Factory/5/5/11,NewToken/1/1/11,SerializeReturnTypeOfNode/1/1/12,NewArrowFunction/1/1/5")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/tstransforms/runtimesyntax.go", "runtimesyntax.cs", "ABw+ooKCgqiigoKCqIKCpsKCgpSCgrSCtLSmgoSmqLKClIKUgqaetLS0tLS0tLSElMaEgoSUxrS0tKiilIKkgpSkgpSkgoKCgpSCgpSCzKKCgoKCpqaiqKKClKSEpMTExMqCgoKogqiCqIKCgqiCgpSmooKCqIKCgrSCgpSClISWgpQAAiaCgpSmooKmmJiCgqoADhCElqiClIKCstKCgoKCqKKClpSChN6ClIKoqoKUgoKYlJSCgpSCtMSClLy6hgAMFoKCgpSCgqaigqaYmIKCqgAOEISWqIKUgoKy0oKCgoKmooKClIKUgpSCgoKEgoKCgpiCgriCgpSCgoKCAAEugpSmooKmgoKGooKygoKCgpaigriygoKCgoKUgv6CpoKCuIKUgoKCloKCgoKUqqKCgoKUpqKCABYWgoKUlKaigoKCgrimooKCgpSmgoKUgoKUgoKCggAJDoKmgoKCuIKCgoKmpqKCgoKClIKCgoIACQ6CpoKCgrimooKCgqaigoKmgpSCggABHoKCgoKClIKClAAOFoKCuJSClIK2goKUgoKCgoKmgoKClqaCgpaCgpbOgpSCggAMEJamqJKmooKCgoKCgoKUAAoSooKCgpQADBaCgpSmooKCgoKUgpSCgqamooKCgoKClJSCgoKmgoKCgoKmgqKCgqaCpoKChJSmooKU", "", "", "338=AsNode/1/2/1,getExportQualifiedReferenceToDeclaration/1/2/1,Factory/2/4/2,AsNode/2/2/3,getExportQualifiedReferenceToDeclaration/2/2/3,Factory/3/4/4,Factory/4/4/4,NewNodeList/1/1/4,NewObjectLiteralExpression/1/1/4,NewAssignmentExpression/1/1/2;439=getEnumQualifiedElement/1/1/1;444=Factory/2/2/1,AsNode/1/1/2,getNamespaceContainerName/1/1/2,NewElementAccessExpression/1/1/1,getExpressionForPropertyName/1/1/7;483=AsNode/1/2/1,getExportQualifiedReferenceToDeclaration/1/2/1,Factory/2/4/2,AsNode/2/2/3,getExportQualifiedReferenceToDeclaration/2/2/3,Factory/3/4/4,Factory/4/4/4,NewNodeList/1/1/4,NewObjectLiteralExpression/1/1/4,NewAssignmentExpression/1/1/2;615=Visitor/1/1/2,VisitNode/1/1/2;665=Visitor/1/4/2,EmitContext/1/1/2,Modifiers/1/1/2,ExtractModifiers/1/1/2,VisitModifiers/1/1/2,Visitor/2/4/4,Name/1/1/4,VisitNode/1/2/4,Visitor/3/4/6,VisitNodes/1/1/6,Visitor/4/4/9,VisitNode/2/2/9;734=Name/1/1/2,Factory/2/2/2,Clone/1/1/2;778=Name/1/1/2,Factory/2/2/2,Clone/1/1/2;837=Factory/2/4/1,Factory/3/4/2,Factory/4/4/3,NewThisExpression/1/1/3,NewPropertyAccessExpression/1/1/2,NewAssignmentExpression/1/1/1;906=Factory/2/2/2,UpdateBlock/1/1/2,Visitor/1/2/3,VisitNode/1/2/3,Visitor/2/2/4,VisitNode/2/2/4;944=Visitor/1/1/5,VisitNode/1/1/5;963=Visitor/1/1/7,VisitNode/1/1/7")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/tstransforms/typeeraser.go", "typeeraser.cs", "ABIkooKCgqiigoKCqIKCpoKmsoKmgqaClAABVK6ClKiqqKaIlKaC1oSCAAoEhJSCAAsGgoSU9oKElAANBoKElIKCxAALBoKElIKCxAALBoLigpSmgoSU1oIADQaCAA0GgoSUAA0GggANBoIACgaElISCgpaCgoKClMYACAaC9oL2gvbCgoKmgoKCgrKCgqamgvaC9oKElKaChpSCgpTGgoSUgoKElKaChJSChJSmgoSUpoKElIKCgoSm9oKEpoKElKaChJSmgpSm", "", "", "81=ShouldPreserveConstEnums/1/1/1,IsInstantiatedModule/1/1/1,AsModuleDeclaration/1/1/2,getInnermostModuleDeclarationFromDottedModule/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/tstransforms/typeserializer.go", "typeserializer.cs", "ABo0gqaCpqKCgoKmooKCgqaigoKCpqKCgpSUAAIQgoKClKaigoKUgpSuspSkpKQABBCygoKCgqaCtoKCgoKUgpSmtrKCgoKmrrKCgoKUAAIqsoKmlJSkpKSClKSkpKSkpKSkpKSkgoKAksSCyLi0pIKkpqSCooKCgpSmgoKUpoKmgqaChKqEgqi6gpSmopSkgpSk5qSkpKSCpK6igoKUopaCpoKCggAMEqampqampqampqakgsiCgpQADRqimIKCgoKkpK6ivqKEgpSEloKCggAOKIL8tIKWgpSCloKWgpaCloKWgpaClA==", "220-220:1", "", "372=NewAssignmentExpression/1/1/1,NewTypeCheck/1/1/1,NewToken/1/2/2,NewToken/2/2/4,NewIdentifier/1/1/5;428=NewIdentifier/1/3/1,NewTypeCheck/1/1/1,NewToken/1/2/2,NewIdentifier/2/3/3,NewToken/2/2/4,NewIdentifier/3/3/5;480=AsBinaryExpression/1/2/2,AsBinaryExpression/2/2/3,NewAssignmentExpression/1/1/3,NewVoidZeroExpression/1/1/3,NewStrictInequalityExpression/1/1/3,NewLogicalANDExpression/1/2/1,AsQualifiedName/1/1/5,NewPropertyAccessExpression/1/1/5;496=NewTypeOfExpression/1/1/1,NewStringLiteral/1/1/1,NewStrictInequalityExpression/1/1/1", "", "231:79,232:13")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/tstransforms/utilities.go", "utilities.cs", "AAkSgpSkgoKUpIKUgqSk")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.tstransforms_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("tstransforms", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/transformers/tstransforms")]
public static partial class tstransforms_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct allDecorators {}
    internal partial struct metadataSerializer {}
    internal partial struct metadataSerializerContext {}
    [GoBoxViews] public partial struct ImportElisionTransformer {}
    [GoBoxViews] public partial struct LegacyDecoratorsTransformer {}
    [GoBoxViews] public partial struct MetadataTransformer {}
    [GoBoxViews] public partial struct RuntimeSyntaxTransformer {}
    [GoBoxViews] public partial struct TypeEraserTransformer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸbinder() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.binder_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjsnum() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.jsnum_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸprinter() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformers() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(tstransforms_package.ImportElisionTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tstransformsᴛImportElisionTransformer;
[GoMethodHost(typeof(tstransforms_package.LegacyDecoratorsTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tstransformsᴛLegacyDecoratorsTransformer;
[GoMethodHost(typeof(tstransforms_package.MetadataTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tstransformsᴛMetadataTransformer;
[GoMethodHost(typeof(tstransforms_package.RuntimeSyntaxTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tstransformsᴛRuntimeSyntaxTransformer;
[GoMethodHost(typeof(tstransforms_package.TypeEraserTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tstransformsᴛTypeEraserTransformer;
[GoMethodHost(typeof(tstransforms_package.metadataSerializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tstransformsᴛmetadataSerializer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class tstransformsᴛImportElisionTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ref ImportElisionTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.visit⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldEmitAliasDeclaration(this ref ImportElisionTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.shouldEmitAliasDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldEmitImportEqualsDeclaration(this ref ImportElisionTransformer tx, ж<ast.ImportEqualsDeclaration> Ꮡnode) => tstransforms_package.shouldEmitImportEqualsDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isReferencedAliasDeclaration(this ref ImportElisionTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.isReferencedAliasDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isValueAliasDeclaration(this ref ImportElisionTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.isValueAliasDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isTopLevelValueImportEqualsWithEntityName(this ref ImportElisionTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.isTopLevelValueImportEqualsWithEntityName⁔(ref tx, Ꮡnode);
}
partial class tstransformsᴛLegacyDecoratorsTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => tstransforms_package.visit⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitIdentifier(this ref LegacyDecoratorsTransformer tx, ж<ast.Identifier> Ꮡnode) => tstransforms_package.visitIdentifier⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitPropertyAccessExpression(this ref LegacyDecoratorsTransformer tx, ж<ast.PropertyAccessExpression> Ꮡnode) => tstransforms_package.visitPropertyAccessExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> finishClassElement(this ref LegacyDecoratorsTransformer tx, ж<ast.Node> Ꮡupdated, ж<ast.Node> Ꮡoriginal) => tstransforms_package.finishClassElement⁔(ref tx, Ꮡupdated, Ꮡoriginal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitParamerDeclaration(this ref LegacyDecoratorsTransformer tx, ж<ast.ParameterDeclaration> Ꮡnode) => tstransforms_package.visitParamerDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitPropertyNameOfClassElement(this ref LegacyDecoratorsTransformer tx, ж<ast.Node> Ꮡmember) => tstransforms_package.visitPropertyNameOfClassElement⁔(ref tx, Ꮡmember);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitPropertyDeclaration(this ref LegacyDecoratorsTransformer tx, ж<ast.PropertyDeclaration> Ꮡnode) => tstransforms_package.visitPropertyDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitGetAccessorDeclaration(this ref LegacyDecoratorsTransformer tx, ж<ast.GetAccessorDeclaration> Ꮡnode) => tstransforms_package.visitGetAccessorDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitSetAccessorDeclaration(this ref LegacyDecoratorsTransformer tx, ж<ast.SetAccessorDeclaration> Ꮡnode) => tstransforms_package.visitSetAccessorDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitMethodDeclaration(this ref LegacyDecoratorsTransformer tx, ж<ast.MethodDeclaration> Ꮡnode) => tstransforms_package.visitMethodDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitConstructorDeclaration(this ref LegacyDecoratorsTransformer tx, ж<ast.ConstructorDeclaration> Ꮡnode) => tstransforms_package.visitConstructorDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitClassExpression(this ref LegacyDecoratorsTransformer tx, ж<ast.ClassExpression> Ꮡnode) => tstransforms_package.visitClassExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitClassDeclaration(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.visitClassDeclaration⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformClassDeclarationWithoutClassDecorators(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode, ж<astꓸDeclarationName> Ꮡname) => tstransforms_package.transformClassDeclarationWithoutClassDecorators⁔(Ꮡtx, Ꮡnode, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popEnclosingClass(this ref LegacyDecoratorsTransformer tx) => tstransforms_package.popEnclosingClass⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pushEnclosingClass(this ref LegacyDecoratorsTransformer tx, ж<ast.ClassDeclaration> Ꮡcls) => tstransforms_package.pushEnclosingClass⁔(ref tx, Ꮡcls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformClassDeclarationWithClassDecorators(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode, ж<astꓸDeclarationName> Ꮡname) => tstransforms_package.transformClassDeclarationWithClassDecorators⁔(Ꮡtx, Ꮡnode, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasInternalStaticReference(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.hasInternalStaticReference⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getClassAliasIfNeeded(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.getClassAliasIfNeeded⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getConstructorDecorationStatement(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.getConstructorDecorationStatement⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> generateConstructorDecorationExpression(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.generateConstructorDecorationExpression⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ast.NodeList>, slice<ж<ast.Node>>) transformDecoratorsOfClassElements(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode, ж<ast.NodeList> Ꮡmembers) => tstransforms_package.transformDecoratorsOfClassElements⁔(Ꮡtx, Ꮡnode, Ꮡmembers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> getClassElementDecorationStatements(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode, bool isStatic) => tstransforms_package.getClassElementDecorationStatements⁔(Ꮡtx, Ꮡnode, isStatic);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> generateClassElementDecorationExpressions(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode, bool isStatic) => tstransforms_package.generateClassElementDecorationExpressions⁔(Ꮡtx, Ꮡnode, isStatic);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> generateClassElementDecorationExpression(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode, ж<ast.Node> Ꮡmember) => tstransforms_package.generateClassElementDecorationExpression⁔(Ꮡtx, Ꮡnode, Ꮡmember);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isSyntheticMetadataDecorator(this ref LegacyDecoratorsTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.isSyntheticMetadataDecorator⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> transformAllDecoratorsOfDeclaration(this ж<LegacyDecoratorsTransformer> Ꮡtx, ж<allDecorators> ᏑallDecorators) => tstransforms_package.transformAllDecoratorsOfDeclaration⁔(Ꮡtx, ᏑallDecorators);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> transformDecoratorsOfParameters(this ref LegacyDecoratorsTransformer tx, slice<slice<ж<ast.Node>>> parameters) => tstransforms_package.transformDecoratorsOfParameters⁔(ref tx, parameters);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> transformDecorators(this ref LegacyDecoratorsTransformer tx, slice<ж<ast.Node>> decorators) => tstransforms_package.transformDecorators⁔(ref tx, decorators);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getClassMemberPrefix(this ref LegacyDecoratorsTransformer tx, ж<ast.ClassDeclaration> Ꮡnode, ж<ast.Node> Ꮡmember) => tstransforms_package.getClassMemberPrefix⁔(ref tx, Ꮡnode, Ꮡmember);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getClassPrototype(this ref LegacyDecoratorsTransformer tx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.getClassPrototype⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getExpressionForPropertyName(this ref LegacyDecoratorsTransformer tx, ж<ast.Node> Ꮡmember, bool generateNameForComputedPropertyName) => tstransforms_package.getExpressionForPropertyName⁔(ref tx, Ꮡmember, generateNameForComputedPropertyName);
}
partial class tstransformsᴛMetadataTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ж<MetadataTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => tstransforms_package.visit⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setParent(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.setParent⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setCurrentLexicalScope(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.setCurrentLexicalScope⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitClassExpression(this ж<MetadataTransformer> Ꮡtx, ж<ast.ClassExpression> Ꮡnode) => tstransforms_package.visitClassExpression⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitClassDeclaration(this ж<MetadataTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.visitClassDeclaration⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitPropertyDeclaration(this ref MetadataTransformer tx, ж<ast.PropertyDeclaration> Ꮡnode) => tstransforms_package.visitPropertyDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitMethodDeclaration(this ref MetadataTransformer tx, ж<ast.MethodDeclaration> Ꮡnode) => tstransforms_package.visitMethodDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitSetAccessor(this ref MetadataTransformer tx, ж<ast.SetAccessorDeclaration> Ꮡnode) => tstransforms_package.visitSetAccessor⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitGetAccessor(this ref MetadataTransformer tx, ж<ast.GetAccessorDeclaration> Ꮡnode) => tstransforms_package.visitGetAccessor⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> injectClassTypeMetadata(this ref MetadataTransformer tx, ж<ast.ModifierList> Ꮡlist, ж<ast.Node> Ꮡnode) => tstransforms_package.injectClassTypeMetadata⁔(ref tx, Ꮡlist, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> injectClassElementTypeMetadata(this ref MetadataTransformer tx, ж<ast.ModifierList> Ꮡlist, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.injectClassElementTypeMetadata⁔(ref tx, Ꮡlist, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> getTypeMetadata(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.getTypeMetadata⁔(ref tx, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> getOldTypeMetadata(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.getOldTypeMetadata⁔(ref tx, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> getNewTypeMetadata(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.getNewTypeMetadata⁔(ref tx, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldAddTypeMetadata(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.shouldAddTypeMetadata⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldAddReturnTypeMetadata(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.shouldAddReturnTypeMetadata⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldAddParamTypesMetadata(this ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.shouldAddParamTypesMetadata⁔(ref tx, Ꮡnode);
}
partial class tstransformsᴛRuntimeSyntaxTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> /*grandparentNode*/ pushNode(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.pushNode⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popNode(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> ᏑgrandparentNode) => tstransforms_package.popNode⁔(ref tx, ᏑgrandparentNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ast.Node> savedCurrentScope, map<@string, ж<ast.Node>> savedCurrentScopeFirstDeclarationsOfName) pushScope(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.pushScope⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popScope(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> ᏑsavedCurrentScope, map<@string, ж<ast.Node>> savedCurrentScopeFirstDeclarationsOfName) => tstransforms_package.popScope⁔(ref tx, ᏑsavedCurrentScope, savedCurrentScopeFirstDeclarationsOfName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ж<RuntimeSyntaxTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => tstransforms_package.visit⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void recordDeclarationInScope(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.recordDeclarationInScope⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isFirstDeclarationInScope(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.isFirstDeclarationInScope⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isExportOfNamespace(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.isExportOfNamespace⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> getExpressionForPropertyName(this ref RuntimeSyntaxTransformer tx, ж<ast.EnumMember> Ꮡmember) => tstransforms_package.getExpressionForPropertyName⁔(ref tx, Ꮡmember);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> getEnumQualifiedElement(this ref RuntimeSyntaxTransformer tx, ж<ast.EnumDeclaration> Ꮡenum, ж<ast.EnumMember> Ꮡmember) => tstransforms_package.getEnumQualifiedElement⁔(ref tx, Ꮡenum, Ꮡmember);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸIdentifierNode> getNamespaceContainerName(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.getNamespaceContainerName⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> getNamespaceQualifiedProperty(this ref RuntimeSyntaxTransformer tx, ж<astꓸIdentifierNode> Ꮡns, ж<astꓸIdentifierNode> Ꮡname) => tstransforms_package.getNamespaceQualifiedProperty⁔(ref tx, Ꮡns, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> getNamespaceQualifiedElement(this ref RuntimeSyntaxTransformer tx, ж<astꓸIdentifierNode> Ꮡns, ж<astꓸExpression> Ꮡexpression) => tstransforms_package.getNamespaceQualifiedElement⁔(ref tx, Ꮡns, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> getExportQualifiedReferenceToDeclaration(this ref RuntimeSyntaxTransformer tx, ж<astꓸDeclaration> Ꮡnode) => tstransforms_package.getExportQualifiedReferenceToDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<astꓸStatement>>, bool) addVarForDeclaration(this ref RuntimeSyntaxTransformer tx, slice<ж<astꓸStatement>> statements, ж<astꓸDeclaration> Ꮡnode) => tstransforms_package.addVarForDeclaration⁔(ref tx, statements, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitEnumDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.EnumDeclaration> Ꮡnode) => tstransforms_package.visitEnumDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸBlockNode> transformEnumBody(this ref RuntimeSyntaxTransformer tx, ж<ast.EnumDeclaration> Ꮡnode) => tstransforms_package.transformEnumBody⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> transformEnumMember(this ref RuntimeSyntaxTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.EnumDeclaration> Ꮡenum, nint index) => tstransforms_package.transformEnumMember⁔(ref tx, statements, Ꮡenum, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitModuleDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.ModuleDeclaration> Ꮡnode) => tstransforms_package.visitModuleDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸBlockNode> transformModuleBody(this ref RuntimeSyntaxTransformer tx, ж<ast.ModuleDeclaration> Ꮡnode, ж<astꓸIdentifierNode> ᏑnamespaceLocalName) => tstransforms_package.transformModuleBody⁔(ref tx, Ꮡnode, ᏑnamespaceLocalName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitImportEqualsDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.ImportEqualsDeclaration> Ꮡnode) => tstransforms_package.visitImportEqualsDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitVariableStatement(this ж<RuntimeSyntaxTransformer> Ꮡtx, ж<ast.VariableStatement> Ꮡnode) => tstransforms_package.visitVariableStatement⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> createNamespaceExportExpression(this ref RuntimeSyntaxTransformer tx, ж<astꓸIdentifierNode> ᏑexportName, ж<astꓸExpression> ᏑexportValue, ж<core.TextRange> Ꮡlocation) => tstransforms_package.createNamespaceExportExpression⁔(ref tx, ᏑexportName, ᏑexportValue, Ꮡlocation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitFunctionDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.FunctionDeclaration> Ꮡnode) => tstransforms_package.visitFunctionDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.ParameterDeclaration>> getParameterProperties(this ref RuntimeSyntaxTransformer tx, ж<ast.Node> Ꮡconstructor) => tstransforms_package.getParameterProperties⁔(ref tx, Ꮡconstructor);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitClassDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.ClassDeclaration> Ꮡnode) => tstransforms_package.visitClassDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitClassExpression(this ref RuntimeSyntaxTransformer tx, ж<ast.ClassExpression> Ꮡnode) => tstransforms_package.visitClassExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitConstructorDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.ConstructorDeclaration> Ꮡnode) => tstransforms_package.visitConstructorDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitConstructorBody(this ref RuntimeSyntaxTransformer tx, ж<ast.Block> Ꮡbody, ж<ast.Node> Ꮡconstructor) => tstransforms_package.visitConstructorBody⁔(ref tx, Ꮡbody, Ꮡconstructor);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> transformConstructorBodyWorker(this ref RuntimeSyntaxTransformer tx, slice<ж<astꓸStatement>> statementsIn, slice<nint> superPath, slice<ж<astꓸStatement>> initializerStatements) => tstransforms_package.transformConstructorBodyWorker⁔(ref tx, statementsIn, superPath, initializerStatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitShorthandPropertyAssignment(this ref RuntimeSyntaxTransformer tx, ж<ast.ShorthandPropertyAssignment> Ꮡnode) => tstransforms_package.visitShorthandPropertyAssignment⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitIdentifier(this ref RuntimeSyntaxTransformer tx, ж<astꓸIdentifierNode> Ꮡnode) => tstransforms_package.visitIdentifier⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitExpressionIdentifier(this ref RuntimeSyntaxTransformer tx, ж<astꓸIdentifierNode> Ꮡnode) => tstransforms_package.visitExpressionIdentifier⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> createExportStatementForDeclaration(this ref RuntimeSyntaxTransformer tx, ж<astꓸDeclaration> Ꮡnode) => tstransforms_package.createExportStatementForDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> createExportAssignment(this ref RuntimeSyntaxTransformer tx, ж<astꓸIdentifierNode> Ꮡname, ж<astꓸExpression> Ꮡexpression, core.TextRange exportAssignmentSourceMapRange, ж<ast.Node> Ꮡoriginal) => tstransforms_package.createExportAssignment⁔(ref tx, Ꮡname, Ꮡexpression, exportAssignmentSourceMapRange, Ꮡoriginal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> createExportStatement(this ref RuntimeSyntaxTransformer tx, ж<astꓸIdentifierNode> Ꮡname, ж<astꓸExpression> Ꮡexpression, core.TextRange exportAssignmentSourceMapRange, core.TextRange exportStatementSourceMapRange, ж<ast.Node> Ꮡoriginal) => tstransforms_package.createExportStatement⁔(ref tx, Ꮡname, Ꮡexpression, exportAssignmentSourceMapRange, exportStatementSourceMapRange, Ꮡoriginal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldEmitEnumDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.EnumDeclaration> Ꮡnode) => tstransforms_package.shouldEmitEnumDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldEmitModuleDeclaration(this ref RuntimeSyntaxTransformer tx, ж<ast.ModuleDeclaration> Ꮡnode) => tstransforms_package.shouldEmitModuleDeclaration⁔(ref tx, Ꮡnode);
}
partial class tstransformsᴛTypeEraserTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> /*grandparentNode*/ pushNode(this ref TypeEraserTransformer tx, ж<ast.Node> Ꮡnode) => tstransforms_package.pushNode⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popNode(this ref TypeEraserTransformer tx, ж<ast.Node> ᏑgrandparentNode) => tstransforms_package.popNode⁔(ref tx, ᏑgrandparentNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> elide(this ref TypeEraserTransformer tx, ж<astꓸStatement> Ꮡnode) => tstransforms_package.elide⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ж<TypeEraserTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => tstransforms_package.visit⁔(Ꮡtx, Ꮡnode);
}
partial class tstransformsᴛmetadataSerializer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setContext(this ref metadataSerializer s, metadataSerializerContext ctx) => tstransforms_package.setContext⁔(ref s, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> SerializeTypeOfNode(this ж<metadataSerializer> Ꮡs, metadataSerializerContext ctx, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.SerializeTypeOfNode⁔(Ꮡs, ctx, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> SerializeParameterTypesOfNode(this ж<metadataSerializer> Ꮡs, metadataSerializerContext ctx, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.SerializeParameterTypesOfNode⁔(Ꮡs, ctx, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> SerializeReturnTypeOfNode(this ж<metadataSerializer> Ꮡs, metadataSerializerContext ctx, ж<ast.Node> Ꮡnode) => tstransforms_package.SerializeReturnTypeOfNode⁔(Ꮡs, ctx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeTypeOfNode(this ж<metadataSerializer> Ꮡs, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.serializeTypeOfNode⁔(Ꮡs, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeParameterTypesOfNode(this ж<metadataSerializer> Ꮡs, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡcontainer) => tstransforms_package.serializeParameterTypesOfNode⁔(Ꮡs, Ꮡnode, Ꮡcontainer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeReturnTypeOfNode(this ж<metadataSerializer> Ꮡs, ж<ast.Node> Ꮡnode) => tstransforms_package.serializeReturnTypeOfNode⁔(Ꮡs, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeTypeNode(this ж<metadataSerializer> Ꮡs, ж<ast.Node> Ꮡnode) => tstransforms_package.serializeTypeNode⁔(Ꮡs, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeUnionOrIntersectionConstituents(this ж<metadataSerializer> Ꮡs, slice<ж<ast.Node>> types, bool isIntersection) => tstransforms_package.serializeUnionOrIntersectionConstituents⁔(Ꮡs, types, isIntersection);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeLiteralOfLiteralTypeNode(this ref metadataSerializer s, ж<ast.Node> Ꮡnode) => tstransforms_package.serializeLiteralOfLiteralTypeNode⁔(ref s, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeTypeReferenceNode(this ref metadataSerializer s, ж<ast.TypeReferenceNode> Ꮡnode) => tstransforms_package.serializeTypeReferenceNode⁔(ref s, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeBigIntConstructor(this ref metadataSerializer s) => tstransforms_package.serializeBigIntConstructor⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeEntityNameAsExpression(this ref metadataSerializer s, ж<astꓸEntityName> Ꮡnode) => tstransforms_package.serializeEntityNameAsExpression⁔(ref s, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeQualifiedNameAsExpression(this ref metadataSerializer s, ж<ast.QualifiedName> Ꮡnode) => tstransforms_package.serializeQualifiedNameAsExpression⁔(ref s, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> serializeEntityNameAsExpressionFallback(this ref metadataSerializer s, ж<astꓸEntityName> Ꮡnode) => tstransforms_package.serializeEntityNameAsExpressionFallback⁔(ref s, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createCheckedValue(this ref metadataSerializer s, ж<ast.Node> Ꮡleft, ж<ast.Node> Ꮡright) => tstransforms_package.createCheckedValue⁔(ref s, Ꮡleft, Ꮡright);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool equateSerializedTypeNodes(this ref metadataSerializer s, ж<ast.Node> Ꮡleft, ж<ast.Node> Ꮡright) => tstransforms_package.equateSerializedTypeNodes⁔(ref s, Ꮡleft, Ꮡright);
}
// </MethodForwarders>

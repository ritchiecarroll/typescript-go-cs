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
global using astꓸAsteriskToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸAwaitKeyword = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBinaryOperatorToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBindingName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBlockNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸCaseBlockNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸClassElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸConciseBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclarationName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDotDotDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸEqualsGreaterThanToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸEqualsToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExclamationToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸForInitializer = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸFunctionBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸFunctionDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸHeritageClauseList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸIdentifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportPhaseModifierSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸImportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸImportSpecifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸLiteralExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸMemberName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleExportName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleReference = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNamedExportBindings = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNamedImportBindings = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸPropertyName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸStringLiteralNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTemplateHeadNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTemplateLiteral = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTemplateMiddleOrTail = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTemplateSpanList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTemplateSpanNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸTypeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸVariableDeclarationListNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationNodeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.moduletransforms_package;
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
[assembly: GoFieldAccess(typeof(CommonJSModuleTransformer))]
[assembly: GoFieldAccess(typeof(astꓸBinaryOperatorToken))]
[assembly: GoFieldAccess(typeof(astꓸDeclaration))]
[assembly: GoFieldAccess(typeof(astꓸDeclarationName))]
[assembly: GoFieldAccess(typeof(astꓸElementList))]
[assembly: GoFieldAccess(typeof(astꓸForInitializer))]
[assembly: GoFieldAccess(typeof(astꓸImportSpecifierList))]
[assembly: GoFieldAccess(typeof(astꓸModuleExportName))]
[assembly: GoFieldAccess(typeof(astꓸNamedImportBindings))]
[assembly: GoFieldAccess(typeof(astꓸStatementList))]
[assembly: GoFieldAccess(typeof(astꓸVariableDeclarationListNode))]
[assembly: GoFieldAccess(typeof(astꓸVariableDeclarationNodeList))]
[assembly: GoFieldAccess(typeof(externalModuleInfo))]
[assembly: GoFieldAccess(typeof(externalModuleInfoCollector))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BinaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Block))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportAssignment))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ImportClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ImportEqualsDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.SourceFile))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.StringLiteral))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableDeclarationList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableStatement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.CompilerOptions))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package.AutoGenerateInfo))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package.EmitContext))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package.EmitHelper))]
[assembly: GoFieldAccess(typeof(importRequireStatements))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/moduletransforms/commonjsmodule.go", "commonjsmodule.cs", "ACBAooKCgoKCgoKCgqiigoKCqIKCqLKClJS0tLS0tLS0tKiigpSospS0tLS0tLS0tLS0tLS0tLSoooKUqLSCppS0tLS0tLS0tLS0tLS0tLaoooKUpqKClKaylri0uLi4goKmtKayhqaCkoKCgqaChpSClKaCADA6gqayloKWgraCuoKCgoKCgoKCAAoOgoIACA6UgoIAAxKCgICAgIKSkIKCqIKWlpSCgoKUooKCgoKCgoKCgqasooKCggARGIKCpqaygoKuooKmgoKmgoKmgoKUtoLqrqKuooKmgqauooKmgoKCpoSmrqKCpoKCgoKUpoKmgqausoKmgqaCgpKCgoLKAAIUsoKClJSCAAISoqKClIKClAACELKChgBOZIKGAAoSAAoOlIKUqIKCgoKUAAwSgoKUpoKClIKUpqKEsoKCpoKCgoQADhwADhSCABAYAAoQgoKCgqaihKaChAALEoKClgAWHIKCpoKmooamgoSCABMcgoKUgoKUgoKUpoKClKaCgpSUAAcQgoKmpoaCgpSUAAwWgoKoAAoGgoKmooKmAAcSooIAFRi4ooKCABQSlIKmsoKEgoKUgoKCAAoSgpSCuIKCsoKClIK4koKmkoKoopQAABCCpoIAERyChgAJDgAIDJSogoKClIaCgqqCgsqCgoKkprKClIKOgoKClPyCqoKCgoKqooKCAAASgoKCgpSCgoLepgAOFqKCggAAGIKCgoKCgoKClILEpgANFqIAChKiAAoSooKClKqiAAkSooKCgsSCqqIACRKCuqIACRKCuqIABxKCtqIADhKiAA0UgriCuKKSqKKSqqKCpoKmgqamroaChIKClLiosoIABxCqooKClILGgsaCxraCgoKClIKmgoKGlIKcgpSUqqKChoKGgoL8goKUlIKUmIKCgvyCgoKUrIKipqIADRSigoIACxSCgoKUAAkQ/oKCpqLsouyigoKCAA0WprKClJS0tKaihoKCAAAQppSCpoKCAAYQAA4SgoLEpqiigpKoAAIUhoIAABiygoKUpqgAAhSGggAAMoKygoKUgqailIKCpoKCpriqooKChKaClIKUAAASggAJEIKUlKaCxqKCpoKWgoKCgoKUppSmAAASlIKCABASABMagoKmgqYADRSCggANGAANFAAQGKaigoKCgoKCgoKUgqaCgoKCuAAIFqIAABSCAAkQgpSUqKKCgoaCgrqCgoKUAAwYgoKUqKKIwoIACQyCgqaigoIACQyCgpSCgoKCgoIACA6Cgt6CgrioooKigqqCgqKCgoKCgoK4lIKSgoKClKY=", "345-347:1;984-1002:1;1004-1014:2;1016-1019:3;1021-1024:4", "", "326=IsEffectiveExternalModule/1/1/1,SubtreeFacts/1/1/2;350=Factory/2/13/1,Factory/3/13/2,Factory/4/13/3,NewIdentifier/1/4/3,Factory/5/13/5,NewIdentifier/2/4/5,NewPropertyAccessExpression/1/1/2,Factory/6/13/10,Factory/7/13/11,NewIdentifier/3/4/11,Factory/8/13/12,NewStringLiteral/1/1/12,Factory/9/13/13,Factory/10/13/14,Factory/11/13/15,Factory/12/13/17,NewIdentifier/4/4/17,Factory/13/13/20,NewTrueExpression/1/1/20,NewPropertyAssignment/1/1/15,NewNodeList/1/2/14,NewObjectLiteralExpression/1/1/13,NewNodeList/2/2/10,NewCallExpression/1/1/1;430=Factory/2/3/1,NewIdentifier/1/1/1,Factory/3/3/3,NewStringLiteralFromNode/1/1/3;443=Factory/2/2/1,NewIdentifier/1/1/1;511=Factory/2/5/1,Factory/3/5/2,Factory/4/5/3,NewIdentifier/1/2/3,Factory/5/5/5,NewIdentifier/2/2/5,NewPropertyAccessExpression/1/1/2,NewAssignmentExpression/1/1/1;712=Factory/2/19/1,Factory/3/19/2,NewIdentifier/1/5/2,Factory/4/19/4,NewIdentifier/2/5/4,NewPropertyAccessExpression/1/1/1,Factory/5/19/9,Factory/6/19/10,NewIdentifier/3/5/10,Factory/7/19/11,NewStringLiteralFromNode/1/1/11,Factory/8/19/12,Factory/9/19/13,Factory/10/19/14,Factory/11/19/16,NewIdentifier/4/5/16,Factory/12/19/19,NewTrueExpression/1/1/19,NewPropertyAssignment/1/2/14,Factory/13/19/21,Factory/14/19/23,NewIdentifier/5/5/23,Factory/15/19/26,Factory/16/19/31,NewNodeList/1/4/31,Factory/17/19/34,Factory/18/19/35,Factory/19/19/36,NewReturnStatement/1/1/36,NewNodeList/2/4/35,NewBlock/1/1/34,NewFunctionExpression/1/1/26,NewPropertyAssignment/2/2/21,NewNodeList/3/4/13,NewObjectLiteralExpression/1/1/12,NewNodeList/4/4/9;793=Factory/2/3/1,NewIdentifier/1/1/1,Factory/3/3/3,NewStringLiteralFromNode/1/1/3;804=Factory/2/3/1,NewIdentifier/1/1/1,Factory/3/3/3,Clone/1/1/3;829=Factory/2/3/1,NewIdentifier/1/1/1,Factory/3/3/4,NewNodeList/1/1/4;876=Factory/1/2/2,Name/1/1/3,Factory/2/2/3,Clone/1/1/3,AsNode/1/1/6,createRequireCall/1/1/6,getHelperExpressionForImport/1/1/6,NewVariableDeclaration/1/1/2;891=Factory/1/2/2,Factory/2/2/3,AsNode/1/2/3,NewGeneratedNameForNode/1/1/3,AsNode/2/2/6,createRequireCall/1/1/6,getHelperExpressionForImport/1/1/6,NewVariableDeclaration/1/1/2;907=Factory/1/3/2,Name/1/1/3,Factory/2/3/3,Clone/1/1/3,Factory/3/3/6,AsNode/1/1/6,NewGeneratedNameForNode/1/1/6,NewVariableDeclaration/1/1/2;924=Factory/2/3/2,Factory/3/3/3,NewNodeList/1/1/3,NewVariableDeclarationList/1/1/2;951=Name/1/1/2,AsNode/1/1/3,createRequireCall/1/1/3,createExportExpression/1/1/1;967=Factory/2/5/2,Factory/3/5/3,Factory/4/5/4,Name/1/1/5,Factory/5/5/5,Clone/1/1/5,AsNode/1/1/8,createRequireCall/1/1/8,NewVariableDeclaration/1/1/4,NewNodeList/1/1/3,NewVariableDeclarationList/1/1/2;1009=Factory/2/4/2,Factory/3/4/3,Factory/4/4/4,AsNode/1/1/8,createRequireCall/1/1/8,NewVariableDeclaration/1/1/4,NewNodeList/1/1/3,NewVariableDeclarationList/1/1/2;1057=createExportExpression/1/1/1;1080=AsNode/1/1/5,createRequireCall/1/1/5,getHelperExpressionForExport/1/1/3,createExportExpression/1/1/1;1098=Visitor/1/1/1,Factory/2/3/1,AsNode/1/1/1,createRequireCall/1/1/1,Factory/3/3/1,NewIdentifier/1/1/1,NewExportStarHelper/1/1/1,VisitNode/1/1/1;1121=Factory/1/1/1,NewIdentifier/1/1/1,Visitor/1/1/2,VisitNode/1/1/2;1133=EmitContext/1/1/2,Modifiers/1/1/2,ExtractModifiers/1/1/2,Factory/2/2/4,AsNode/1/1/4,GetDeclarationName/1/1/4,Visitor/1/2/6,VisitNodes/1/1/6,Visitor/2/2/9,VisitNode/1/1/9;1164=Visitor/1/3/2,EmitContext/1/1/2,Modifiers/1/1/2,ExtractModifiers/1/1/2,VisitModifiers/1/1/2,Factory/2/2/3,AsNode/1/1/3,GetDeclarationName/1/1/3,Visitor/2/3/5,VisitNodes/1/2/5,Visitor/3/3/6,VisitNodes/2/2/6;1204=Factory/2/2/3,AsVariableDeclarationList/1/1/4,UpdateVariableDeclarationList/1/1/3;1261=Name/1/2/2,Name/2/2/6,Visitor/1/1/7,VisitNode/1/1/7,createExportExpression/1/1/5;1281=Name/1/1/1,Visitor/1/1/4,VisitNode/1/1/4;1291=Factory/2/2/1,NewIdentifier/1/1/1,Name/1/1/3;1302=Name/1/1/2,Factory/2/2/2,Clone/1/1/2;1346=Factory/2/2/1,NewIdentifier/1/1/1;1389=VisitNode/1/3/2,Visitor/1/1/3,VisitNode/2/3/3,VisitNode/3/3/4,EmitContext/1/1/5,VisitIterationBody/1/1/5;1429=VisitNode/1/2/3,Visitor/1/1/4,VisitNode/2/2/4,EmitContext/1/1/5,VisitIterationBody/1/1/5;1446=EmitContext/1/1/2,VisitIterationBody/1/1/2,Visitor/1/1/3,VisitNode/1/1/3;1460=Visitor/1/1/2,VisitNode/1/1/2,EmitContext/1/1/3,VisitIterationBody/1/1/3;1484=Visitor/1/1/2,VisitNode/1/1/2,VisitEmbeddedStatement/1/1/3;1512=Visitor/1/1/2,VisitNode/1/2/2,VisitNode/2/2/3;1530=Visitor/1/1/2,VisitNode/1/1/2,VisitNodes/1/1/3;1548=VisitNode/1/1/3;1564=VisitNode/1/3/2,Visitor/1/1/3,VisitNode/2/3/3,VisitNode/3/3/4,EmitContext/1/1/5,VisitIterationBody/1/1/5;1582=VisitNode/1/2/3,Visitor/1/1/4,VisitNode/2/2/4,EmitContext/1/1/5,VisitIterationBody/1/1/5;1643=EmitContext/1/3/1,IsGeneratedIdentifier/1/1/1,EmitContext/2/3/1,isFileLevelReservedGeneratedIdentifier/1/1/1,EmitContext/3/3/2,IsLocalName/1/1/2;1662=AsNode/1/1/2;1737=Factory/2/2/1,NewIdentifier/1/1/1;1759=Factory/2/2/1,NewIdentifier/1/1/1;1785=Visitor/1/1/3,Name/1/1/3,VisitNode/1/2/3,VisitNode/2/2/6;1804=Visitor/1/1/7,VisitNode/1/1/7;1821=Visitor/1/1/5,VisitNode/1/1/5;1831=Name/1/1/2;1847=visitDestructuringAssignmentTarget/1/1/2;1857=visitDestructuringAssignmentTarget/1/1/2;1870=visitDestructuringAssignmentTarget/1/1/3,Visitor/1/1/6,VisitNode/1/1/6;1910=EmitContext/1/3/1,IsGeneratedIdentifier/1/1/1,EmitContext/2/3/1,isFileLevelReservedGeneratedIdentifier/1/1/1,EmitContext/3/3/2,IsLocalName/1/1/2;1932=Factory/2/4/2,NewIdentifier/1/1/2,Factory/3/4/4,NewNodeList/1/1/4,Factory/4/4/7,NewBlock/1/1/7;1972=IsIdentifier/1/1/1,EmitContext/1/1/2,IsLocalName/1/1/2;1992=IsIdentifier/1/1/1,EmitContext/1/1/2,IsLocalName/1/1/2;2035=AsNode/2/3/1,IsInJSFile/1/1/1,AsNode/3/3/1,IsRequireCall/1/1/1;2047=Visitor/1/1/5,VisitNodes/1/1/5;2101=Factory/1/5/1,Factory/2/5/2,NewTemplateHead/1/1/2,Factory/3/5/3,Factory/4/5/4,Factory/5/5/4,NewTemplateTail/1/1/4,NewTemplateSpan/1/1/4,NewNodeList/1/1/3,NewTemplateExpression/1/1/1;2118=Factory/2/5/1,Factory/3/5/2,NewIdentifier/1/2/2,Factory/4/5/4,NewIdentifier/2/2/4,NewPropertyAccessExpression/1/1/1,Factory/5/5/9,NewNodeList/1/1/9;2140=Factory/1/1/1,NewIdentifier/1/1/1;2147=Factory/2/4/1,Factory/3/4/2,NewIdentifier/1/1/2,Factory/4/4/5,NewNodeList/1/1/5,NewCallExpression/1/1/1;2163=Factory/1/2/1,Factory/2/2/4,NewIdentifier/1/1/4,NewParameterDeclaration/1/1/1;2177=Factory/2/3/3,NewNodeList/1/1/3,Factory/3/3/6,NewToken/1/1/6;2191=Factory/2/4/1,Factory/3/4/4,NewIdentifier/1/1/4,NewPropertyAccessExpression/1/1/1,Factory/4/4/9,NewNodeList/1/1/9;2250=Visitor/1/1/5,VisitNode/1/1/5;2276=Visitor/1/1/2,VisitNode/1/1/2;2285=Visitor/1/1/7,VisitNode/1/1/7;2315=Factory/2/3/1,NewIdentifier/1/1/1,Factory/3/3/3,Clone/1/1/3;2335=Factory/2/3/1,NewGeneratedNameForNode/1/1/1,Factory/3/3/3,NewIdentifier/1/1/3;2355=Factory/2/2/3,NewStringLiteralFromNode/1/1/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/moduletransforms/esmodule.go", "esmodule.cs", "ABs4ooKCqKKUtLS0tLS0tKaihKaClIKUooKCgoKCiJSClIKCgqaGgoKCgqaCgqaigpSCAAwSqIKmgqYAFhyClIKCgqaiggAWIKaigpSElAASFoKmooKmgoQACxSCggAOFJSCgpQAEBiCpqKChKamooKmlIKClKaClJKUgoIACBSClIKCpoIADBKCggAaJJSCACo2gtw=", "", "", "75=IsExternalModule/1/1/1,GetIsolatedModules/1/1/1;105=GetEmitModuleKind/1/1/1,Some/1/1/2;125=Visitor/1/2/3,VisitNode/1/2/3,Visitor/2/2/5,VisitNode/2/2/5;149=Factory/2/5/2,Factory/3/5/3,Factory/4/5/4,Name/1/1/5,Factory/5/5/5,Clone/1/1/5,AsNode/1/1/8,createRequireCall/1/1/8,NewVariableDeclaration/1/1/4,NewNodeList/1/1/3,NewVariableDeclarationList/1/1/2;185=Factory/2/5/3,Factory/3/5/4,Factory/4/5/5,Name/1/1/8,Factory/5/5/8,Clone/1/1/8,NewExportSpecifier/1/1/5,NewNodeList/1/1/4,NewNamedExports/1/1/3;220=Factory/2/5/1,Factory/3/5/2,Factory/4/5/3,NewIdentifier/1/2/3,Factory/5/5/5,NewIdentifier/2/2/5,NewPropertyAccessExpression/1/1/2,Visitor/1/1/8,VisitNode/1/1/8,NewAssignmentExpression/1/1/1;252=Visitor/1/1/6,VisitNode/1/1/6;266=Factory/2/3/2,Factory/3/3/5,NewNamespaceImport/1/1/5,NewImportClause/1/1/2,Visitor/1/1/8,VisitNode/1/1/8;287=Factory/2/4/3,Factory/3/4/4,Factory/4/4/5,NewExportSpecifier/1/1/5,NewNodeList/1/1/4,NewNamedExports/1/1/3;312=AsNode/2/3/1,IsInJSFile/1/1/1,AsNode/3/3/1,IsRequireCall/1/1/1;362=Factory/2/3/1,NewIdentifier/1/1/1,Factory/3/3/4,NewNodeList/1/1/4;377=Factory/2/7/2,Factory/3/7/5,Factory/4/7/6,Factory/5/7/7,Factory/6/7/9,NewIdentifier/1/1/9,NewImportSpecifier/1/1/7,NewNodeList/1/1/6,NewNamedImports/1/1/5,NewImportClause/1/1/2,Factory/7/7/15,NewStringLiteral/1/1/15;407=Factory/2/11/2,Factory/3/11/3,Factory/4/11/4,Factory/5/11/8,Factory/6/11/9,Clone/1/1/9,Factory/7/11/12,Factory/8/11/13,Factory/9/11/14,Factory/10/11/14,NewIdentifier/1/2/14,NewMetaProperty/1/1/14,Factory/11/11/16,NewIdentifier/2/2/16,NewPropertyAccessExpression/1/1/13,NewNodeList/1/2/12,NewCallExpression/1/1/8,NewVariableDeclaration/1/1/4,NewNodeList/2/2/3,NewVariableDeclarationList/1/1/2;457=Factory/2/3/1,Clone/1/1/1,Factory/3/3/4,NewNodeList/1/1/4")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/moduletransforms/externalmoduleinfo.go", "externalmoduleinfo.cs", "ACJGgu6mooKChoKCgoKCppScgoKClILIgoTIgoiChIKEgoKogoKCgpaoyIKEyIKCgtqCgsiCgoSCgoKUgqiCgoKCAAkQpqKCgpSmgraCpoKmsoKCgoKCgsaSgqSCgoKClLjKwqKGgoKkgqqClIKCyrKCgoKCpqKCgoKSAAgQsoKCgoSCguyCqoKCgoKmgpiCgqTGkoKU/oK4pqKCgoKmpqKCgqaYgoKmpqKmoqaCpqKClIKUgoKUgpSCgoKCqKak", "294-300:1", "", "284=NewStringLiteral/1/1/4,NewExternalModuleReference/1/1/4;320=NewImportClause/1/1/2,NewStringLiteral/1/1/3;411=AsImportClause/1/2/1,IsNamedImports/1/1/1,AsImportClause/2/2/2,containsDefaultReference/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/moduletransforms/impliedmodule.go", "impliedmodule.cs", "ABQmooKmopS0pqKCppSCgoKUlIKUpg==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/moduletransforms/utilities.go", "utilities.cs", "AAwYooKUtqbCgpSCgpKCgpSmggAJIIKCgoKClIKklAACEoKCnKaCgpSohKqEpqKCAAISgg==", "", "", "46=NewNodeList/1/1/3,NewNamedExports/1/1/3;98=IsFileLevel/1/1/1,IsOptimistic/1/1/2,IsReservedInNestedScopes/1/1/3")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.moduletransforms_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("moduletransforms", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/transformers/moduletransforms")]
public static partial class moduletransforms_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct externalModuleInfo {}
    [GoBoxViews] internal partial struct externalModuleInfoCollector {}
    internal partial struct importRequireStatements {}
    [GoBoxViews] public partial struct CommonJSModuleTransformer {}
    [GoBoxViews] public partial struct ESModuleTransformer {}
    [GoBoxViews] public partial struct ImpliedModuleTransformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸoutputpaths() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸprinter() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformers() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(moduletransforms_package.CommonJSModuleTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduletransformsᴛCommonJSModuleTransformer;
[GoMethodHost(typeof(moduletransforms_package.ESModuleTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduletransformsᴛESModuleTransformer;
[GoMethodHost(typeof(moduletransforms_package.ImpliedModuleTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduletransformsᴛImpliedModuleTransformer;
[GoMethodHost(typeof(moduletransforms_package.externalModuleInfoCollector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class moduletransformsᴛexternalModuleInfoCollector;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class moduletransformsᴛCommonJSModuleTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> /*grandparentNode*/ pushNode(this ref CommonJSModuleTransformer tx, ж<ast.Node> Ꮡnode) => moduletransforms_package.pushNode⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popNode(this ref CommonJSModuleTransformer tx, ж<ast.Node> ᏑgrandparentNode) => moduletransforms_package.popNode⁔(ref tx, ᏑgrandparentNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevel(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitTopLevel⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNested(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitTopLevelNested⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedNoStack(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitTopLevelNestedNoStack⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visit⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitNoStack(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode, bool resultIsDiscarded) => moduletransforms_package.visitNoStack⁔(Ꮡtx, Ꮡnode, resultIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitDiscardedValue(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitDiscardedValue⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitAssignmentPattern(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitAssignmentPattern⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitAssignmentPatternNoStack(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitAssignmentPatternNoStack⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitSourceFile(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) => moduletransforms_package.visitSourceFile⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldEmitUnderscoreUnderscoreESModule(this ref CommonJSModuleTransformer tx) => moduletransforms_package.shouldEmitUnderscoreUnderscoreESModule⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> createUnderscoreUnderscoreESModule(this ref CommonJSModuleTransformer tx) => moduletransforms_package.createUnderscoreUnderscoreESModule⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformCommonJSModule(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) => moduletransforms_package.transformCommonJSModule⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportEqualsIfNeeded(this ж<CommonJSModuleTransformer> Ꮡtx, slice<ж<astꓸStatement>> statements) => moduletransforms_package.appendExportEqualsIfNeeded⁔(Ꮡtx, statements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> visitExportEquals(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.ExportAssignment> Ꮡnode) => moduletransforms_package.visitExportEquals⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportsOfImportDeclaration(this ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.ImportDeclaration> Ꮡdecl) => moduletransforms_package.appendExportsOfImportDeclaration⁔(ref tx, statements, Ꮡdecl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportsOfVariableStatement(this ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.VariableStatement> Ꮡnode) => moduletransforms_package.appendExportsOfVariableStatement⁔(ref tx, statements, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportsOfVariableDeclarationList(this ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.VariableDeclarationList> Ꮡnode, bool isForInOrOfInitializer) => moduletransforms_package.appendExportsOfVariableDeclarationList⁔(ref tx, statements, Ꮡnode, isForInOrOfInitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportsOfBindingElement(this ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.Node> Ꮡdecl, bool isForInOrOfInitializer) => moduletransforms_package.appendExportsOfBindingElement⁔(ref tx, statements, Ꮡdecl, isForInOrOfInitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportsOfClassOrFunctionDeclaration(this ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<astꓸDeclaration> Ꮡdecl) => moduletransforms_package.appendExportsOfClassOrFunctionDeclaration⁔(ref tx, statements, Ꮡdecl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportsOfDeclaration(this ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<astꓸDeclaration> Ꮡdecl, ж<collections.Set<@string>> Ꮡseen, bool liveBinding) => moduletransforms_package.appendExportsOfDeclaration⁔(ref tx, statements, Ꮡdecl, Ꮡseen, liveBinding);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportStatement(this ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<collections.Set<@string>> Ꮡseen, ж<astꓸModuleExportName> ᏑexportName, ж<astꓸExpression> Ꮡexpression, ж<core.TextRange> Ꮡlocation, bool allowComments, bool liveBinding) => moduletransforms_package.appendExportStatement⁔(ref tx, statements, Ꮡseen, ᏑexportName, Ꮡexpression, Ꮡlocation, allowComments, liveBinding);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> createExportStatement(this ref CommonJSModuleTransformer tx, ж<astꓸModuleExportName> Ꮡname, ж<astꓸExpression> Ꮡvalue, ж<core.TextRange> Ꮡlocation, bool allowComments, bool liveBinding) => moduletransforms_package.createExportStatement⁔(ref tx, Ꮡname, Ꮡvalue, Ꮡlocation, allowComments, liveBinding);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> createExportExpression(this ref CommonJSModuleTransformer tx, ж<astꓸModuleExportName> Ꮡname, ж<astꓸExpression> Ꮡvalue, ж<core.TextRange> Ꮡlocation, bool liveBinding) => moduletransforms_package.createExportExpression⁔(ref tx, Ꮡname, Ꮡvalue, Ꮡlocation, liveBinding);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createRequireCall(this ref CommonJSModuleTransformer tx, ж<ast.Node> Ꮡnode) => moduletransforms_package.createRequireCall⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> getHelperExpressionForExport(this ref CommonJSModuleTransformer tx, ж<ast.ExportDeclaration> Ꮡnode, ж<astꓸExpression> ᏑinnerExpr) => moduletransforms_package.getHelperExpressionForExport⁔(ref tx, Ꮡnode, ᏑinnerExpr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> getHelperExpressionForImport(this ref CommonJSModuleTransformer tx, ж<ast.ImportDeclaration> Ꮡnode, ж<astꓸExpression> ᏑinnerExpr) => moduletransforms_package.getHelperExpressionForImport⁔(ref tx, Ꮡnode, ᏑinnerExpr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelImportDeclaration(this ref CommonJSModuleTransformer tx, ж<ast.ImportDeclaration> Ꮡnode) => moduletransforms_package.visitTopLevelImportDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelImportEqualsDeclaration(this ref CommonJSModuleTransformer tx, ж<ast.ImportEqualsDeclaration> Ꮡnode) => moduletransforms_package.visitTopLevelImportEqualsDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelExportDeclaration(this ref CommonJSModuleTransformer tx, ж<ast.ExportDeclaration> Ꮡnode) => moduletransforms_package.visitTopLevelExportDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelExportAssignment(this ref CommonJSModuleTransformer tx, ж<ast.ExportAssignment> Ꮡnode) => moduletransforms_package.visitTopLevelExportAssignment⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelFunctionDeclaration(this ref CommonJSModuleTransformer tx, ж<ast.FunctionDeclaration> Ꮡnode) => moduletransforms_package.visitTopLevelFunctionDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelClassDeclaration(this ref CommonJSModuleTransformer tx, ж<ast.ClassDeclaration> Ꮡnode) => moduletransforms_package.visitTopLevelClassDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelVariableStatement(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.VariableStatement> Ꮡnode) => moduletransforms_package.visitTopLevelVariableStatement⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> transformInitializedVariable(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.VariableDeclaration> Ꮡnode) => moduletransforms_package.transformInitializedVariable⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedVariableStatement(this ref CommonJSModuleTransformer tx, ж<ast.VariableStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedVariableStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedForStatement(this ref CommonJSModuleTransformer tx, ж<ast.ForStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedForStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedForInOrOfStatement(this ref CommonJSModuleTransformer tx, ж<ast.ForInOrOfStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedForInOrOfStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedDoStatement(this ref CommonJSModuleTransformer tx, ж<ast.DoStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedDoStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedWhileStatement(this ref CommonJSModuleTransformer tx, ж<ast.WhileStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedWhileStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedLabeledStatement(this ref CommonJSModuleTransformer tx, ж<ast.LabeledStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedLabeledStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedWithStatement(this ref CommonJSModuleTransformer tx, ж<ast.WithStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedWithStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedIfStatement(this ref CommonJSModuleTransformer tx, ж<ast.IfStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedIfStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedSwitchStatement(this ref CommonJSModuleTransformer tx, ж<ast.SwitchStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedSwitchStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitTopLevelNestedCaseBlock(this ref CommonJSModuleTransformer tx, ж<ast.CaseBlock> Ꮡnode) => moduletransforms_package.visitTopLevelNestedCaseBlock⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedCaseOrDefaultClause(this ref CommonJSModuleTransformer tx, ж<ast.CaseOrDefaultClause> Ꮡnode) => moduletransforms_package.visitTopLevelNestedCaseOrDefaultClause⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitTopLevelNestedTryStatement(this ref CommonJSModuleTransformer tx, ж<ast.TryStatement> Ꮡnode) => moduletransforms_package.visitTopLevelNestedTryStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTopLevelNestedCatchClause(this ref CommonJSModuleTransformer tx, ж<ast.CatchClause> Ꮡnode) => moduletransforms_package.visitTopLevelNestedCatchClause⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitTopLevelNestedBlock(this ref CommonJSModuleTransformer tx, ж<ast.Block> Ꮡnode) => moduletransforms_package.visitTopLevelNestedBlock⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitForStatement(this ref CommonJSModuleTransformer tx, ж<ast.ForStatement> Ꮡnode) => moduletransforms_package.visitForStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitForInOrOfStatement(this ref CommonJSModuleTransformer tx, ж<ast.ForInOrOfStatement> Ꮡnode) => moduletransforms_package.visitForInOrOfStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitExpressionStatement(this ref CommonJSModuleTransformer tx, ж<ast.ExpressionStatement> Ꮡnode) => moduletransforms_package.visitExpressionStatement⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitVoidExpression(this ref CommonJSModuleTransformer tx, ж<ast.VoidExpression> Ꮡnode) => moduletransforms_package.visitVoidExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitParenthesizedExpression(this ref CommonJSModuleTransformer tx, ж<ast.ParenthesizedExpression> Ꮡnode, bool resultIsDiscarded) => moduletransforms_package.visitParenthesizedExpression⁔(ref tx, Ꮡnode, resultIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitPartiallyEmittedExpression(this ref CommonJSModuleTransformer tx, ж<ast.PartiallyEmittedExpression> Ꮡnode, bool resultIsDiscarded) => moduletransforms_package.visitPartiallyEmittedExpression⁔(ref tx, Ꮡnode, resultIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitBinaryExpression(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.BinaryExpression> Ꮡnode, bool resultIsDiscarded) => moduletransforms_package.visitBinaryExpression⁔(Ꮡtx, Ꮡnode, resultIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitAssignmentExpression(this ref CommonJSModuleTransformer tx, ж<ast.BinaryExpression> Ꮡnode) => moduletransforms_package.visitAssignmentExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitDestructuringAssignment(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.BinaryExpression> Ꮡnode, bool valueIsDiscarded) => moduletransforms_package.visitDestructuringAssignment⁔(Ꮡtx, Ꮡnode, valueIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool destructuringNeedsFlattening(this ref CommonJSModuleTransformer tx, ж<ast.Node> Ꮡnode) => moduletransforms_package.destructuringNeedsFlattening⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> createAllExportExpressions(this ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡname, ж<astꓸExpression> Ꮡvalue, ж<core.TextRange> Ꮡlocation) => moduletransforms_package.createAllExportExpressions⁔(ref tx, Ꮡname, Ꮡvalue, Ꮡlocation);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isDirectExport(this ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡname) => moduletransforms_package.isDirectExport⁔(ref tx, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitAssignmentProperty(this ref CommonJSModuleTransformer tx, ж<ast.PropertyAssignment> Ꮡnode) => moduletransforms_package.visitAssignmentProperty⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitShorthandAssignmentProperty(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.ShorthandPropertyAssignment> Ꮡnode) => moduletransforms_package.visitShorthandAssignmentProperty⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitAssignmentRestProperty(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SpreadAssignment> Ꮡnode) => moduletransforms_package.visitAssignmentRestProperty⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitAssignmentRestElement(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SpreadElement> Ꮡnode) => moduletransforms_package.visitAssignmentRestElement⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitAssignmentElement(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitAssignmentElement⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitDestructuringAssignmentTarget(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitDestructuringAssignmentTarget⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitDestructuringAssignmentTargetNoStack(this ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visitDestructuringAssignmentTargetNoStack⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitCommaExpression(this ref CommonJSModuleTransformer tx, ж<ast.BinaryExpression> Ꮡnode, bool resultIsDiscarded) => moduletransforms_package.visitCommaExpression⁔(ref tx, Ꮡnode, resultIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitPrefixUnaryExpression(this ref CommonJSModuleTransformer tx, ж<ast.PrefixUnaryExpression> Ꮡnode, bool resultIsDiscarded) => moduletransforms_package.visitPrefixUnaryExpression⁔(ref tx, Ꮡnode, resultIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitPostfixUnaryExpression(this ref CommonJSModuleTransformer tx, ж<ast.PostfixUnaryExpression> Ꮡnode, bool resultIsDiscarded) => moduletransforms_package.visitPostfixUnaryExpression⁔(ref tx, Ꮡnode, resultIsDiscarded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitCallExpression(this ref CommonJSModuleTransformer tx, ж<ast.CallExpression> Ꮡnode) => moduletransforms_package.visitCallExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool shouldTransformImportCall(this ref CommonJSModuleTransformer tx) => moduletransforms_package.shouldTransformImportCall⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitImportCallExpression(this ref CommonJSModuleTransformer tx, ж<ast.CallExpression> Ꮡnode, bool rewriteOrShim) => moduletransforms_package.visitImportCallExpression⁔(ref tx, Ꮡnode, rewriteOrShim);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> createImportCallExpressionCommonJS(this ref CommonJSModuleTransformer tx, ж<astꓸExpression> Ꮡarg) => moduletransforms_package.createImportCallExpressionCommonJS⁔(ref tx, Ꮡarg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> shimOrRewriteImportOrRequireCall(this ref CommonJSModuleTransformer tx, ж<ast.CallExpression> Ꮡnode) => moduletransforms_package.shimOrRewriteImportOrRequireCall⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitTaggedTemplateExpression(this ref CommonJSModuleTransformer tx, ж<ast.TaggedTemplateExpression> Ꮡnode) => moduletransforms_package.visitTaggedTemplateExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitShorthandPropertyAssignment(this ref CommonJSModuleTransformer tx, ж<ast.ShorthandPropertyAssignment> Ꮡnode) => moduletransforms_package.visitShorthandPropertyAssignment⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitIdentifier(this ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡnode) => moduletransforms_package.visitIdentifier⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitExpressionIdentifier(this ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡnode) => moduletransforms_package.visitExpressionIdentifier⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸModuleExportName>> getExports(this ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡname) => moduletransforms_package.getExports⁔(ref tx, Ꮡname);
}
partial class moduletransformsᴛESModuleTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ref ESModuleTransformer tx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visit⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitSourceFile(this ref ESModuleTransformer tx, ж<ast.SourceFile> Ꮡnode) => moduletransforms_package.visitSourceFile⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitImportDeclaration(this ref ESModuleTransformer tx, ж<ast.ImportDeclaration> Ꮡnode) => moduletransforms_package.visitImportDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitImportEqualsDeclaration(this ref ESModuleTransformer tx, ж<ast.ImportEqualsDeclaration> Ꮡnode) => moduletransforms_package.visitImportEqualsDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<astꓸStatement>> appendExportsOfImportEqualsDeclaration(this ref ESModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.ImportEqualsDeclaration> Ꮡnode) => moduletransforms_package.appendExportsOfImportEqualsDeclaration⁔(ref tx, statements, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitExportAssignment(this ref ESModuleTransformer tx, ж<ast.ExportAssignment> Ꮡnode) => moduletransforms_package.visitExportAssignment⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitExportDeclaration(this ref ESModuleTransformer tx, ж<ast.ExportDeclaration> Ꮡnode) => moduletransforms_package.visitExportDeclaration⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitCallExpression(this ref ESModuleTransformer tx, ж<ast.CallExpression> Ꮡnode) => moduletransforms_package.visitCallExpression⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitImportOrRequireCall(this ref ESModuleTransformer tx, ж<ast.CallExpression> Ꮡnode) => moduletransforms_package.visitImportOrRequireCall⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> createRequireCall(this ref ESModuleTransformer tx, ж<ast.Node> Ꮡnode) => moduletransforms_package.createRequireCall⁔(ref tx, Ꮡnode);
}
partial class moduletransformsᴛImpliedModuleTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ref ImpliedModuleTransformer tx, ж<ast.Node> Ꮡnode) => moduletransforms_package.visit⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitSourceFile(this ref ImpliedModuleTransformer tx, ж<ast.SourceFile> Ꮡnode) => moduletransforms_package.visitSourceFile⁔(ref tx, Ꮡnode);
}
partial class moduletransformsᴛexternalModuleInfoCollector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<externalModuleInfo> collect(this ж<externalModuleInfoCollector> Ꮡc) => moduletransforms_package.collect⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool addUniqueExport(this ж<externalModuleInfoCollector> Ꮡc, @string name) => moduletransforms_package.addUniqueExport⁔(Ꮡc, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addExportedBinding(this ref externalModuleInfoCollector c, ж<astꓸDeclaration> Ꮡdecl, ж<astꓸModuleExportName> Ꮡname) => moduletransforms_package.addExportedBinding⁔(ref c, Ꮡdecl, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addExternalImport(this ref externalModuleInfoCollector c, ж<ast.Node> Ꮡnode) => moduletransforms_package.addExternalImport⁔(ref c, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addExportedName(this ref externalModuleInfoCollector c, ж<astꓸModuleExportName> Ꮡname) => moduletransforms_package.addExportedName⁔(ref c, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addExportedNamesForExportDeclaration(this ж<externalModuleInfoCollector> Ꮡc, ж<ast.ExportDeclaration> Ꮡnode) => moduletransforms_package.addExportedNamesForExportDeclaration⁔(Ꮡc, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addExportedFunctionDeclaration(this ж<externalModuleInfoCollector> Ꮡc, ж<ast.FunctionDeclaration> Ꮡnode, ж<astꓸModuleExportName> Ꮡname, bool isDefault) => moduletransforms_package.addExportedFunctionDeclaration⁔(Ꮡc, Ꮡnode, Ꮡname, isDefault);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void collectExportedVariableInfo(this ж<externalModuleInfoCollector> Ꮡc, ж<ast.Node> Ꮡdecl) => moduletransforms_package.collectExportedVariableInfo⁔(Ꮡc, Ꮡdecl);
}
// </MethodForwarders>

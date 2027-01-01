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
global using astꓸAssertsKeyword = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸAsteriskToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸAwaitKeyword = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBinaryOperatorToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBindingElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸBindingName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸBlockNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸCaseBlockNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸCaseClausesList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸCatchClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸClassElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸColonToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸConciseBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclarationName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDotDotDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸEntityName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸEnumMemberList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸEqualsGreaterThanToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸEqualsToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExclamationToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExpressionWithTypeArgumentsNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸForInitializer = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸFunctionBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸHeritageClauseElement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸHeritageClauseElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸHeritageClauseList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸIdentifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportAttributeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸImportAttributeName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportPhaseModifierSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸImportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸJSDocFullName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxAttributeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸJsxAttributeName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxAttributeValue = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxChildList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸJsxClosingElementNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxClosingFragmentNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxOpeningElementNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxOpeningFragmentNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸJsxTagNameExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸKeywordExpressionSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸKeywordTypeSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸLeftHandSideExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸLiteralLikeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸMemberName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleExportName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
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
global using astꓸTemplateHeadNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTemplateLiteral = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTemplateLiteralTypeSpanList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTemplateMiddleOrTail = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTemplateSpanList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸTypeElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypeLiteralNodeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeParameterDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypePredicateParameterName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationListNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationNodeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using coreꓸResolutionMode = go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ModuleKind;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.parser_package;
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
[assembly: GoFieldAccess(typeof(Parser))]
[assembly: GoFieldAccess(typeof(astꓸBinaryOperatorToken))]
[assembly: GoFieldAccess(typeof(astꓸDeclarationName))]
[assembly: GoFieldAccess(typeof(astꓸExpression))]
[assembly: GoFieldAccess(typeof(astꓸExpressionWithTypeArgumentsNode))]
[assembly: GoFieldAccess(typeof(astꓸHeritageClauseElementList))]
[assembly: GoFieldAccess(typeof(astꓸHeritageClauseList))]
[assembly: GoFieldAccess(typeof(astꓸIdentifierNode))]
[assembly: GoFieldAccess(typeof(astꓸJsxOpeningElementNode))]
[assembly: GoFieldAccess(typeof(astꓸParameterDeclarationNode))]
[assembly: GoFieldAccess(typeof(astꓸParameterList))]
[assembly: GoFieldAccess(typeof(astꓸStatement))]
[assembly: GoFieldAccess(typeof(astꓸTemplateLiteral))]
[assembly: GoFieldAccess(typeof(astꓸTemplateMiddleOrTail))]
[assembly: GoFieldAccess(typeof(astꓸTokenNode))]
[assembly: GoFieldAccess(typeof(astꓸTypeList))]
[assembly: GoFieldAccess(typeof(astꓸTypeNode))]
[assembly: GoFieldAccess(typeof(astꓸVariableDeclarationNodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ArrayTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BinaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.CheckJsDirective))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ClassLikeBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportAssignment))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionLikeBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.HeritageClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ImportClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JSDoc))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JSDocParameterOrPropertyTag))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JSDocTemplateTag))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JSDocThisTag))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JSDocTypeLiteral))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JsxElement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ModifierList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ModuleDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.PrefixUnaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.QualifiedName))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ShorthandPropertyAssignment))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.SourceFile))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.StringLiteral))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TaggedTemplateExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TemplateLiteralTypeSpan))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TemplateSpan))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TypeParameterDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TypeReferenceNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableDeclarationList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableStatement))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/parser/jsdoc.go", "jsdoc.cs", "AA0agqqygoKCkoKUgoKCgoKCpgAPKLKCroKCgpSCuoKWgoKCgoKCgqaCgpSCgpSClIKUpqKCgoKUlIKCgoKCpqaCgoKCgpSSgqiigpaEpoKCgoKCgoKahIKEgoKUhIKUlIKCgoKCgoKUrqaCgoKCgoKCgoKCgoKClIKmgpSCgpSChoKClJS0goKUlIKUgoKUgoKUgoiCtJKCpIKEgpSCloK2gpaCgoKClIKUlKSkgoKUpqSCgpSUtIKCgpSCgoKCgoKUgoKCgpS6goKUpqSClNiCgqaCsoKmgqaCgqaopoKCgpSmgqaCgoKCgpSCpqaEgoKClILKooKCqIK4ooKCuoKCgoKCgoKCgoKUlIKUuKKClIKUgpSCpLS0uLi4uLiCuLS0tLS0tLS0tLS0tLSClKaEgpSCgpSmsoKCgoKCgoKCgoKUgoKClIKmhIKUlIKChoKClJSUhJKkgpKUgpSUpqSClISCgoKUprSCgoKUgoKCgoKCgpSUgoKCgpTGgoKUlKSCgpSotISCgpa0goKUqKSClNiUgoKCgoKUlIKmlIKUpqKCgoKClISCgoKCgpSClLS0tKaCgoKCgoKClJSUgoKClJSmooKCgoKmpoKmosaigoKUuMSCgpaCgoKUgoSCpqamopSkpIKClMiigoKUgpSAgJKmlIKCgpSCgoKmsoKCgoKCgoKClJS0xoKSpqaygtaCyLKC1oKCgpSmooSCgpSCpqKCxqKCxqKCgqaigoKmopSCgqaCgpSCpqKCgoKCgoKCgoKUpoKCgoKClKaipqKCgqKmgoKClIKCgt6ClJSClKaygoKCgpSClIKCgoKCgoKCgoKClIKUtIKUgoKC2MaCgoKCloKClJS6goKCgoKCgoKUuIKmgoKUpqKCgoKCgoKCgpSClKamooKCgoKCgqaClKaigoKUgoKCgpSCgpSUpqKCgoKClIKClJSmsoKCgpSmpoKmooKCgpSCgoaUlLSCtIKUtLTaooKUgpSCgoKkgsa0tKSkpIKUpqKCgoKmgoKCgoKCgoKCgqaClKaigoKCgoKUlKYAAhiCgpSCgqaCgoKUpoKCgpqCgoKUgpSmgoKCgoKklIKCgoI=", "207-213:1;477-479:1;481-483:2;485-487:3;489-491:4;493-495:5;498-500:6;560-566:1;841-841:1", "", "370=NewTextRange/1/1/1,newNodeList/1/1/1;996=lookAhead/1/1/1;1326=Name/1/2/2,IsIdentifier/1/1/2,Name/2/2/2,AsQualifiedName/1/1/2,textsEqual/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/parser/parser.go", "parser.cs", "AGHQAYKCgqaYlKKmzIKmooKmgoKCgoKClKaigoK4gqaigoKUgoKUlIKCpKSkhpTGgoKUtKiCgpSmgoLKgoCClKSCgpSCgoKUgqaigoKUpqKClJSkgrSkgpSkgqSClKTGoqiigoKilILEuIKCgoKCgqaigqaClJSCgoKClLS0tIKCpqKmoqaipqSCgoKUggANHIIACxiCgoKCgoKCgoKmooKCgqaEhJSCpoKCpoKCpoKCpoKmgqaCgpSCgpSClKaigoKUgoKCgoKCgpSCgpSigoKCgoKCpoKClKaygoKCgoKCgoKCgoKChIKUgoKmgoKUgoKUpqKCiIKCgpSmprKClIKClIKChIKClpaCgqiUgoKClJSmhIKSlIKCgoKCgpSCgoSUhIKClN6CqIKClpaCuKKClKaigoKCgoKCgoKChIKUppSClIKmgoKmooKCqKKCgoKCgoKCgoKElIKElIKYgpSegpSKlJSClIKmgqqigoKClKaCpoKCgqiigoKUgqimgoKCgrjWgpSClMa0tLS0tLS0gqTGtLS0tLS0gqTGtLS0tIKUxrS02KIAARCkpKyopJSkxqSkqIKUgpqkpKSmgpSkpKSkpKiClIKUpKSkpKaigpSWpKQAAhSmpqSmpqSkpKSmgoKClIKUkqaCgoKUkoKUgrK4goKClKaCpoKmgoKClJaClKSmgoKCgqaCgoKSlKaCgpSmgoKCgpSSlKaCgpSmopSkpKSCxoLGgsakpKSkpKSkpKSkpKSkpKqCxqaogoKCgoyClIKCgoKUuKKUpILGpKSkpKSkpIKUpKTWhoKUpqKmhqaCgqaigoKCgoKCgoKCgoKCgpSUgoKmooKCgoKCpqKCgoKCgoKCgoKClIKCpqKCgoKCgoKCgoqCgoKmooKCgoKCgoKCgoKmooKCgoKCgoKIlKaClIKCtIKCtIKCgpSCgoKUgrSCgqaigoKCgoKCgqaigoKCgoKCgqaCgpSmooKCgoKClIKCgqaigoKCgoKCgoKCgqaigoKCgoKCgoKmooKCgoKCgoKmooKUpqKCgoKCgoKCpqKCgoKCgoKCgoKmpoKCjIKClJSClIKCqKKCgoKCgoKYgoKClIKCpqKCgoKCgpSCgqaigoKCgoKCpqiCgoKUgoKCpoKUgoKUgqaigoKCgoKmooKClLS0tLSClIK0tAAAFIKClIKCgpSCpoKmgoKmgqaCpqKCgoKCgpSCgoKUgoKCpoKmooKUgpSmooKCgoKCgoKmooKCgoKEgoKUpqKCgoKCgoKCpqKCgoKCgoKClIKUgqaigpSmooKUprKChIKClIKCgoKUgoKCgoKCgqaCpqKmsoKChIKCiJSCgoaClJSCgoKUgpSUgoKCgoKCgoLcpqyCgoKClKaipqKmoqamgpimooKCgoKClIKmgqiigoKClIKmooKUrKKClILIpqKCgoKUgqaigoKCgoKClIKClIKUgpSCgoKmgpiCgoKClIKCgoKUpoSCgpamooKCgoKmooKCgoKCpqKCgoKCgoKCgoKClIKmgqaigoaCgpSmooKCgoKCgoKCpqKmooKClIKCgoKCgqaCgoKUgoKClIKCpJSUgpSCkpSmqIKCloKClIKSlJSUgqakgqSCpIKkgqaCgpSCgpaClqaCgoKmpoKClLiigoKCgoKCgoKmooKClIKCgoKClJSCgoKCpoKuooKCgoKCgqaigoKCgoKCgoKClJSCgoKCpqKChIKClIKCpqaigoKChIKWlIKClIKClJSCgoKmooKCgoKUlKaigoKClJSCgoKCgpKUlIKCgoKmooKEgoKClIKGgoKClIKCgpSUgoKCgriCgoKUgoKCgoKCgoKmgoKmgqaGpqKCgoKCgqaigpSmooKCgoKCgoKCpqKCmqaogoKClKYAAhKCgoKClIKUlIKmgoKmhoKCgoKmooqCpoKCgoKClIKClIKmAAQUgoKCggAAEISChIKGgoKCloKClIaCgpaClIaCpoKCgqaCpqaCpqKUgpSClKaigoKUlKaigoKCgoKUlIKCgoKCgoKmooKCgoKChIKCpqKCgoKCgoKCgoKClIKUiIKCpoKClJSCgoKCgoKmgoKmooqCpqKCgoKCgoKqooKCgoKUgoKEgoKCgoKCgqaCpoKmgqaigoKCgoKUlIKCgoKUgpSmgpSkpNiigpSkpKaigoK2ooKCtqKCgoKmooKCgoKmgqaigoKClIK2gpSCtIKCgoKUgsa2pqKCpqKmgoSClIKmgqSmgqSkpqSClKSkgoKUpIKUpIKUpKSkpIKUpKTYgoKCgqaCgoKmsoK2goKCpqKCgraihIK2ooKUgoKCgpSCgpSmgoKClIKClJSClKaigsaCpqKCgoKUlIKGlJSmAAIoiIKUgoKClIKUgoKUlIKCgqaCgoKClKaCpoKCgoKmgoKmgoKmgoKmgoKmooKUpqKClKaCgqaigoKCgoKCgoKCgoKCgpSUpIKCgoKCgoKCyoKCgpSCpqKCgoKCgpSClJSCpqKCgpSCgoKCgoKCgoKCgsqUpqKCgoSCgpSmgoKClIKUpqKCgoKCgoKmgoKCgpSCgoKCgqaCgoKCpqKCgoKCpqKClIKUgoKCgpSClIKUpoKCpqKCgoKUgoKCgoKClJSCgqaigpSmooKCgoKCioIAARKmgoKUgqYAAhyCgoKUpgACHIKCgoKCgoKUlIKmgqaigoiCgoKCggAGEIKUgpSCgpQABhCCpoimpoIAABKUpqKClKaCgoKCgoKEkoKUpqKCgoKCgoKUlKaGgpamooKCgoKChIKUlIKClKaigoKCpqKClIKUgpSmqIKIgoKmooKCgpSCgqamooKCgoaCgoKCpqKmAAAigoKUgoKClIKWmoKYgpiCpqKCgoKCgqaigoKChoKCgpSIgoKUlIKCpqKCkqaigoKClKaigraigoKCgoKCgoKCgpSmgoKUpoKmooKCpIKCkoKCgpSmooKCgoKmooKCgoKUlIKClKaigsaCgpSCsoKmgoKClKaigoKCgoKCpqaigsaCgoKUkqaCgoKClJSCpqiCgoKCuLiClKairKKCgoKCgoKCgoKClJSCgqaCgoKCgoKkpoKmooKGlIaKlISmpqKElIKCgpSEgoKUpoKmooKCgoqCgoKCgoKCpoKClIKUgoKUuIKUpqKCgoKmooaCgoKClKaigoKGgpSUgoKClIKmpqKCgpSCpqKCgpSCpqKWpIKClIKUpKSCpIKkyKKUpKSkpoKmgqaCpoKmgqaCpoKCpoKmgqaCpoKCgpSmgqasgoKCgoKCgpSUgqaCpoKmAAIYggABGoKClIKCAAEegoKIggABEIKWpqKGggACIpSmooqCgoK4lKaigoKCgpSIlqaigoKClIKmgoKCioKUpAABEIKYgpqChJSagpSYpISClqamlIaCloKCgoKCgpSkgoKUlIKUlriigoScgpSCgoKUpqKCgoKCAAAQgoKCgpSUgoKClJSUgqaCgoIAARiCgpSEmIKCgoKUAAEgjoKmgoKCpoKCgoKCpKiilKSkpKaigpQAAB6UgoKCgoKmpKaigoKUgoKUpqSCgoKCgpSmiIKGgpaClIKUprKCgoKCgoKCpqSCgpiCgoKCgoKClJSmooKCqoKClKaygoaCAAAsgpSClIyClIiCgpSClJaCgoK4gqamoqaipoKmroKCgoKUAAEWgoKCkoKClIK2poKUpKSmooKCgoKChJSCgoKClKaygoKClIKCgoyCgoLcgpSCgqaCgpSCgoTG6IK01rQAAxaCgoKUgoKCgpSmsoKCgoKCgoKClIKIpoKmspiCmIKS1qSkpKSkpoKCkoKmooKClIKCgoKalIKCgpSmgoKmgoKmgoKmsoKCgoSClKamooKChIKUgoKClIKCiIKUgoKClKaUpqKMgoKUgoKkpoKCgoKCgoKUgoKUpqKCtqKClIKmooKCgoKCpoKCgoKCgqSmooKClIKUgpSUpoKCgoSClKamoqSkpKSogpqkgpSk2KKCgoKmooKCtqKCgraigoK2ooKClpSmooKCtqKCgoKCgoKmAAJAgoKCjIKChIKCgoKCpqaUgpSapoKmooKCgoKCgoKCuIKYhKaCpqqClIKCgoSCioK4gqainKqopgACYIKCprKCgoKCgpSUgoKWgoKUhIKCgpSUlIKCgoKUgoKCpriipoKCprKCgpKClIKCgqKmpqKCloKCgpSEgoKUpqaigoKUlIKCprKCgoKCgoKCgqaEgoKUgoKCkoKUhIKClJSmooKCgqaCpqKUpKSmooKCgqaygoKClJSCpqKCxqKCgoKCgoKmpqKCgoKmoqSClKSkpKSkuoKUtKSkpKSCtqSkpqKCgoKCgoKCpqKCgoKCgoKmooKCgoKCgqaigoKCgoKClIKClIKUgoKEhIKUgp6CgoKCgoKUlIKClIKCpqyCgoKCgoKCgoKCgpS0tLS0goKCgoKCgoKCpoKClKaigoKCgpSCprSClIKCyqKCgoKClIKChIKClIKkgoKUgoKmgoKCgqaCgoKCgpS0tLS0tLSCpoKClKaCpoKCgoKmgqaCpoKmgqaCpoKCgoKUlIKClIKClJSWgoKCgpSUgoKCpLaCgpSmpoKCgqaCgoKmgqaigoKCgpSCpqKCgqaCpoSClISCgpaCloKCmIKUpoKCgpaCjoKUlIKYgoKWgpaEgpierpSmhqaCgpSElKaCpoKmogABEKSkqKqmyIKmooKWpKQAAi6kpoKEgpSGlLSCpIKkgoSUgoKUtIK0uKKClJ6sgpSmopqkpKaiAAESpKSopKaCgqaigqairoKmgqaClKSmgoKmgoKogoKcgpSmhKaCpoKClKaCpoIAABCClKaCpqKmooKmiKqCgqaigoKUpoKmgqaipoKmgoKUuKKCgoKCpoKmgqaCpoKmgqaCtoKmgoKCgqamooCAgICCgpKQgqaCgoKCgpSCgoKClIKCgoKClIKClIKClIKCgpTKlOyCgoKClOyCgoKCgoIAARCCgoKClIKCgoKCgoLK7pSUpoKmgoKUpoKClKaCgpSCgpSmgoKCgpSUpoKCgpSmgoKUgoKUgoKClIKUpqKCgoKEgqSCgoKCgoLIgoKUAAgO/PzoggAKEOqigoKUgoKUgqai9qKCgqaCgoKCpoKCgoKCgoaEgoSCgoKCpoLKygAQEqKClKSClKaCgoK2graCtoK2grakgraCtqTUpKSkpKaEpoCCpKSCgtiCuICCxg==", "147-150:1;176-178:1;184-184:2;534-536:1;539-541:2;598-600:3;647-647:1;1828-1830:1;3353-3359:1;4348-4362:1;6371-6373:1;6460-6463:1;6734-6736:1;6833-6833:1;6849-6849:2", "", "394=Mark/1/1/1;1442=lookAhead/1/2/1,lookAhead/2/2/3;1942=Some/1/1/3;2055=IsOptionalChain/1/1/1,Name/1/1/2,NodeIsPresent/1/1/2,Expression/1/1/3,isValidHeritageTypeReferenceExpression/1/1/3;2065=convertEntityNameExpressionToEntityName/1/1/1,Name/1/1/2;2508=isIdentifier/1/2/1,lookAhead/1/1/1,isIdentifier/2/2/2,tokenAfterImportDefinitelyProducesImportDeclaration/1/1/2;3599=createIdentifier/1/1/3,parseTypeAnnotation/1/1/5;3616=parseNameOfParameter/1/1/3,parseOptionalToken/1/1/4,parseTypeAnnotation/1/1/5,parseInitializer/1/1/6;4044=lookAhead/1/2/1,lookAhead/2/2/3;4868=AsJsxElement/1/3/1,TagName/1/4/1,AsJsxElement/2/3/1,TagName/2/4/1,TagNamesAreEquivalent/1/2/1,TagName/3/4/2,AsJsxElement/3/3/2,TagName/4/4/2,TagNamesAreEquivalent/2/2/2;4872=AsJsxElement/1/2/1,Children/1/1/1,NewJsxElement/1/1/1,AsJsxElement/2/2/2,Pos/1/1/2;4953=AsJsxElement/1/3/1,TagName/1/4/1,AsJsxElement/2/3/1,TagName/2/4/1,TagNamesAreEquivalent/1/2/1,TagName/3/4/2,AsJsxElement/3/3/2,TagName/4/4/2,TagNamesAreEquivalent/2/2/2;4973=TagName/1/1/1,GetTextOfNodeFromSourceText/1/1/1;6303=isBindingIdentifierOrPrivateIdentifierOrPattern/1/1/1,IsModifierKind/1/1/2,isStartOfType/1/1/4;6531=Pos/1/2/3,Pos/2/2/3,NewTextRange/1/1/3;6579=Pos/1/2/3,Pos/2/2/3,NewTextRange/1/1/3;6801=Pos/1/1/2,SkipTrivia/1/1/2,End/1/1/2,NewTextRange/1/1/2;6806=Pos/1/1/2,SkipTrivia/1/1/2,End/1/1/2,NewTextRange/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/parser/references.go", "references.cs", "AAoWooKmgoKCyrKCiIKCgoSChIKEypSCjIKigoyCgg==", "17-20:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/parser/reparser.go", "reparser.cs", "AAwasoKCpoKsooKClKaigoKCpqSClIKCgpSUqoKCgoKClIKCgtzClIKClIKCgoKUsoKClLS0tIKCgoKCtIKClIKCgoKUgqKCgoKCgrSCgpSCggAIDIK2ggAJCtKCgpS0tLS0toKUgoKCgoKCgoKCgpSChoKUgpSCgoKClIKUpoKEgoKCgpSUgoKUpoKClJSUlIKClJSClIKClIKmsoKUgoKCgoKClIKCgpSClJSCgpSCgpSCgoKUgpSmwoCCkoKCgoKCyLKCgoKChoKUgpSCgpSCgoKCgoIADg6UlIKUgqaClLjClJSCgoKCguyCgoLGgoKCxoKCgoKC2IK6gsaAgoKCguiUgoKCuoLqgrrGgoK6xoK6xoKCgroACAqAgoKClIKCgoKUgoKCguiAgoKCgpSCgqbogIKCggAHEIKUlIKCgqaC6ICCgoLogpSogpSkgpS0tLS0tIKCgoKCgoKClIKUgtaAgpSCgIaygra0gpSCkpSU1oCCgIaCgoKCgoKUggALEKKCgoKClKbCgoKCgoKCgriCgoSUgqamooKUpqKClILGtLS0goKUpqKCgpSUgqaigpS0tKaigoKCgqyigpSCgoKUlAACFrKCnIKigoKClIKCgg==", "394-394:1;572-574:2;595-597:3", "", "152=Modifiers/1/1/1,DeepCloneReparseModifiers/1/1/1,addDeepCloneReparse/1/2/3,addDeepCloneReparse/2/2/4;374=Modifiers/1/1/1,DeepCloneReparseModifiers/1/1/1,Name/1/1/2,checkNonIdentifierName/1/1/2,addDeepCloneReparse/1/3/2,Type/1/1/3,addDeepCloneReparse/2/3/3,AsTypeParameterDeclaration/1/1/5,addDeepCloneReparse/3/3/5;456=TypeExpression/1/1/1,Type/1/1/1,addDeepCloneReparse/1/1/1,Expression/1/1/2;483=TypeExpression/1/1/1,Type/1/1/1,addDeepCloneReparse/1/1/1,Initializer/1/1/2;496=TypeExpression/1/1/1,Type/1/1/1,addDeepCloneReparse/1/1/1,Initializer/1/1/2;507=AsJSDocSatisfiesTag/1/1/1,Type/1/1/1,addDeepCloneReparse/1/1/1;517=TypeExpression/1/1/1,Type/1/1/1,addDeepCloneReparse/1/1/1,Expression/1/1/2;529=TypeExpression/1/1/1,Type/1/1/1,addDeepCloneReparse/1/1/1;588=NewIdentifier/1/1/3;772=Name/2/4/1,Text/1/3/1,Name/3/4/1,Text/2/3/1,Name/4/4/1,Text/3/3/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/parser/utilities.go", "utilities.cs", "AAsWgpakpoKmgqailICAgICCgpCCgICAgIKCkLSAgICAgoKQtoKCgriCpoI=", "31-33:1;34-36:2;38-40:3;43-47:4")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.parser_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using ꓸꓸꓸany = variadic<any>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("parser", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/parser")]
public static partial class parser_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct jsdocScannerInfo {}
    internal partial struct jsdocState {}
    internal partial struct propertyLikeParse {}
    public partial struct JSDocInfo {}
    public partial struct ParseFlags {}
    [GoBoxViews] public partial struct Parser {}
    public partial struct ParserState {}
    public partial struct ParsingContext {}
    public partial struct ParsingContexts {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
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
[GoMethodHost(typeof(parser_package.Parser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class parserᴛParser;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class parserᴛParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> withJSDoc(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡnode, jsdocScannerInfo info) => parser_package.withJSDoc⁔(Ꮡp, Ꮡnode, info);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocTypeExpression(this ж<Parser> Ꮡp, bool mayOmitBraces) => parser_package.parseJSDocTypeExpression⁔(Ꮡp, mayOmitBraces);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocNameReference(this ref Parser p) => parser_package.parseJSDocNameReference⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocComment(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡparent, nint start, nint end, nint fullStart) => parser_package.parseJSDocComment⁔(Ꮡp, Ꮡparent, start, end, fullStart);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocCommentWorker(this ж<Parser> Ꮡp, nint start, nint end, nint fullStart, nint indent) => parser_package.parseJSDocCommentWorker⁔(Ꮡp, start, end, fullStart, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isNextNonwhitespaceTokenEndOfFile(this ref Parser p) => parser_package.isNextNonwhitespaceTokenEndOfFile⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void skipWhitespace(this ж<Parser> Ꮡp) => parser_package.skipWhitespace⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string skipWhitespaceOrAsterisk(this ж<Parser> Ꮡp) => parser_package.skipWhitespaceOrAsterisk⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTag(this ж<Parser> Ꮡp, slice<ж<ast.Node>> tags, nint margin) => parser_package.parseTag⁔(Ꮡp, tags, margin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseTrailingTagComments(this ж<Parser> Ꮡp, nint pos, nint end, nint margin, @string indentText) => parser_package.parseTrailingTagComments⁔(Ꮡp, pos, end, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseTagComments(this ж<Parser> Ꮡp, nint indent, ж<@string> ᏑinitialMargin) => parser_package.parseTagComments⁔(Ꮡp, indent, ᏑinitialMargin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocLink(this ж<Parser> Ꮡp, nint start) => parser_package.parseJSDocLink⁔(Ꮡp, start);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocLinkName(this ref Parser p) => parser_package.parseJSDocLinkName⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) parseJSDocLinkPrefix(this ж<Parser> Ꮡp) => parser_package.parseJSDocLinkPrefix⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseUnknownTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseUnknownTag⁔(Ꮡp, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseTypeExpression(this ж<Parser> Ꮡp) => parser_package.tryParseTypeExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<astꓸEntityName> name, bool isBracketed) parseBracketNameInPropertyAndParamTag(this ж<Parser> Ꮡp, propertyLikeParse target) => parser_package.parseBracketNameInPropertyAndParamTag⁔(Ꮡp, target);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseParameterOrPropertyTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, propertyLikeParse target, nint indent) => parser_package.parseParameterOrPropertyTag⁔(Ꮡp, start, ᏑtagName, target, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNestedTypeLiteral(this ж<Parser> Ꮡp, ж<ast.Node> ᏑtypeExpression, ж<astꓸEntityName> Ꮡname, propertyLikeParse target, nint indent) => parser_package.parseNestedTypeLiteral⁔(Ꮡp, ᏑtypeExpression, Ꮡname, target, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseReturnTag(this ж<Parser> Ꮡp, slice<ж<ast.Node>> previousTags, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseReturnTag⁔(Ꮡp, previousTags, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeTag(this ж<Parser> Ꮡp, slice<ж<ast.Node>> previousTags, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseTypeTag⁔(Ꮡp, previousTags, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseSeeTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseSeeTag⁔(Ꮡp, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImplementsTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint margin, @string indentText) => parser_package.parseImplementsTag⁔(Ꮡp, start, ᏑtagName, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseAugmentsTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint margin, @string indentText) => parser_package.parseAugmentsTag⁔(Ꮡp, start, ᏑtagName, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseSatisfiesTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint margin, @string indentText) => parser_package.parseSatisfiesTag⁔(Ꮡp, start, ᏑtagName, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseThrowsTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint margin, @string indentText) => parser_package.parseThrowsTag⁔(Ꮡp, start, ᏑtagName, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImportTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint margin, @string indentText) => parser_package.parseImportTag⁔(Ꮡp, start, ᏑtagName, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExpressionWithTypeArgumentsForAugments(this ж<Parser> Ꮡp) => parser_package.parseExpressionWithTypeArgumentsForAugments⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePropertyAccessEntityNameExpression(this ref Parser p) => parser_package.parsePropertyAccessEntityNameExpression⁔(ref p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> parseSimpleTag(this ж<Parser> Ꮡp, nint start, Func<ж<astꓸIdentifierNode>, ж<ast.NodeList>, ж<ast.Node>> createTag, ж<astꓸIdentifierNode> ᏑtagName, nint margin, @string indentText) => parser_package.parseSimpleTag⁔(Ꮡp, start, createTag, ᏑtagName, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseThisTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint margin, @string indentText) => parser_package.parseThisTag⁔(Ꮡp, start, ᏑtagName, margin, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocTypeNameWithNamespace(this ref Parser p, bool nested) => parser_package.parseJSDocTypeNameWithNamespace⁔(ref p, nested);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypedefTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseTypedefTag⁔(Ꮡp, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseCallbackTagParameters(this ж<Parser> Ꮡp, nint indent) => parser_package.parseCallbackTagParameters⁔(Ꮡp, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocSignature(this ж<Parser> Ꮡp, nint start, nint indent) => parser_package.parseJSDocSignature⁔(Ꮡp, start, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseCallbackTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseCallbackTag⁔(Ꮡp, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseOverloadTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseOverloadTag⁔(Ꮡp, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseChildPropertyTag(this ж<Parser> Ꮡp, nint indent) => parser_package.parseChildPropertyTag⁔(Ꮡp, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseChildParameterOrPropertyTag(this ж<Parser> Ꮡp, propertyLikeParse target, nint indent, ж<astꓸEntityName> Ꮡname) => parser_package.parseChildParameterOrPropertyTag⁔(Ꮡp, target, indent, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseChildTag(this ж<Parser> Ꮡp, propertyLikeParse target, nint indent) => parser_package.tryParseChildTag⁔(Ꮡp, target, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTemplateTagTypeParameter(this ж<Parser> Ꮡp) => parser_package.parseTemplateTagTypeParameter⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeParameterList> parseTemplateTagTypeParameters(this ж<Parser> Ꮡp) => parser_package.parseTemplateTagTypeParameters⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTemplateTag(this ж<Parser> Ꮡp, nint start, ж<astꓸIdentifierNode> ᏑtagName, nint indent, @string indentText) => parser_package.parseTemplateTag⁔(Ꮡp, start, ᏑtagName, indent, indentText);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseOptionalJsdoc(this ref Parser p, ast.Kind t) => parser_package.parseOptionalJsdoc⁔(ref p, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸEntityName> parseJSDocEntityName(this ref Parser p, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseJSDocEntityName⁔(ref p, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸIdentifierNode> parseJSDocIdentifierName(this ref Parser p, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseJSDocIdentifierName⁔(ref p, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initializeClosures(this ж<Parser> Ꮡp) => parser_package.initializeClosures⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isJavaScript(this ref Parser p) => parser_package.isJavaScript⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.SourceFile> parseJSONText(this ж<Parser> Ꮡp) => parser_package.parseJSONText⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void validateJsonValue(this ref Parser p, ж<ast.SourceFile> ᏑsourceFile, ж<astꓸExpression> ᏑvalueExpression) => parser_package.validateJsonValue⁔(ref p, ᏑsourceFile, ᏑvalueExpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void validateJsonObjectLiteral(this ref Parser p, ж<ast.SourceFile> ᏑsourceFile, ж<ast.ObjectLiteralExpression> Ꮡnode) => parser_package.validateJsonObjectLiteral⁔(ref p, ᏑsourceFile, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initializeState(this ж<Parser> Ꮡp, ast.SourceFileParseOptions opts, @string sourceText, core.ScriptKind scriptKind) => parser_package.initializeState⁔(Ꮡp, opts, sourceText, scriptKind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanError(this ref Parser p, ж<diagnostics.Message> Ꮡmessage, nint pos, nint length, params ꓸꓸꓸany argsʗp) => parser_package.scanError⁔(ref p, Ꮡmessage, pos, length, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> parseErrorAt(this ref Parser p, nint pos, nint end, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => parser_package.parseErrorAt⁔(ref p, pos, end, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> parseErrorAtCurrentToken(this ref Parser p, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => parser_package.parseErrorAtCurrentToken⁔(ref p, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> parseErrorAtRange(this ref Parser p, core.TextRange loc, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => parser_package.parseErrorAtRange⁔(ref p, loc, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ParserState mark(this ref Parser p) => parser_package.mark⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void rewind(this ref Parser p, ParserState state) => parser_package.rewind⁔(ref p, state);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool lookAhead(this ж<Parser> Ꮡp, Func<ж<Parser>, bool> callback) => parser_package.lookAhead⁔(Ꮡp, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind nextToken(this ref Parser p) => parser_package.nextToken⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind nextTokenWithoutCheck(this ref Parser p) => parser_package.nextTokenWithoutCheck⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind nextTokenJSDoc(this ref Parser p) => parser_package.nextTokenJSDoc⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind nextJSDocCommentTextToken(this ref Parser p, bool inBackticks) => parser_package.nextJSDocCommentTextToken⁔(ref p, inBackticks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint nodePos(this ref Parser p) => parser_package.nodePos⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasPrecedingLineBreak(this ref Parser p) => parser_package.hasPrecedingLineBreak⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static jsdocScannerInfo jsdocScannerInfo(this ref Parser p) => parser_package.jsdocScannerInfo⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.SourceFile> parseSourceFileWorker(this ж<Parser> Ꮡp) => parser_package.parseSourceFileWorker⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishSourceFile(this ж<Parser> Ꮡp, ж<ast.SourceFile> Ꮡresult, bool isDeclarationFile) => parser_package.finishSourceFile⁔(Ꮡp, Ꮡresult, isDeclarationFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<ж<ast.Node>, slice<ж<ast.Node>>> createJSDocCache(this ref Parser p) => parser_package.createJSDocCache⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseToplevelStatement(this ж<Parser> Ꮡp, nint i) => parser_package.parseToplevelStatement⁔(Ꮡp, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> reparseTopLevelAwait(this ж<Parser> Ꮡp, ж<ast.SourceFile> ᏑsourceFile) => parser_package.reparseTopLevelAwait⁔(Ꮡp, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> parseListIndex(this ж<Parser> Ꮡp, ParsingContext kind, Func<ж<Parser>, nint, ж<ast.Node>> parseElement) => parser_package.parseListIndex⁔(Ꮡp, kind, parseElement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseList(this ж<Parser> Ꮡp, ParsingContext kind, Func<ж<Parser>, ж<ast.Node>> parseElement) => parser_package.parseList⁔(Ꮡp, kind, parseElement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseDelimitedList(this ж<Parser> Ꮡp, ParsingContext kind, Func<ж<Parser>, ж<ast.Node>> parseElement) => parser_package.parseDelimitedList⁔(Ꮡp, kind, parseElement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseBracketedList(this ж<Parser> Ꮡp, ParsingContext kind, Func<ж<Parser>, ж<ast.Node>> parseElement, ast.Kind opening, ast.Kind closing) => parser_package.parseBracketedList⁔(Ꮡp, kind, parseElement, opening, closing);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseEmptyNodeList(this ref Parser p) => parser_package.parseEmptyNodeList⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> createMissingList(this ref Parser p) => parser_package.createMissingList⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool abortParsingListOrMoveToNextToken(this ж<Parser> Ꮡp, ParsingContext kind) => parser_package.abortParsingListOrMoveToNextToken⁔(Ꮡp, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isInSomeParsingContext(this ж<Parser> Ꮡp) => parser_package.isInSomeParsingContext⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parsingContextErrors(this ref Parser p, ParsingContext context) => parser_package.parsingContextErrors⁔(ref p, context);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isListElement(this ж<Parser> Ꮡp, ParsingContext parsingContext, bool inErrorRecovery) => parser_package.isListElement⁔(Ꮡp, parsingContext, inErrorRecovery);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isListTerminator(this ж<Parser> Ꮡp, ParsingContext kind) => parser_package.isListTerminator⁔(Ꮡp, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseExpectedJSDoc(this ref Parser p, ast.Kind kind) => parser_package.parseExpectedJSDoc⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseExpectedMatchingBrackets(this ref Parser p, ast.Kind openKind, ast.Kind closeKind, bool openParsed, nint openPosition) => parser_package.parseExpectedMatchingBrackets⁔(ref p, openKind, closeKind, openParsed, openPosition);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseOptional(this ref Parser p, ast.Kind token) => parser_package.parseOptional⁔(ref p, token);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseExpected(this ref Parser p, ast.Kind kind) => parser_package.parseExpected⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseExpectedWithoutAdvancing(this ref Parser p, ast.Kind kind) => parser_package.parseExpectedWithoutAdvancing⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseExpectedWithDiagnostic(this ref Parser p, ast.Kind kind, ж<diagnostics.Message> Ꮡmessage, bool shouldAdvance) => parser_package.parseExpectedWithDiagnostic⁔(ref p, kind, Ꮡmessage, shouldAdvance);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTokenNode(this ref Parser p) => parser_package.parseTokenNode⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExpectedToken(this ref Parser p, ast.Kind kind) => parser_package.parseExpectedToken⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseOptionalToken(this ref Parser p, ast.Kind kind) => parser_package.parseOptionalToken⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExpectedTokenJSDoc(this ref Parser p, ast.Kind kind) => parser_package.parseExpectedTokenJSDoc⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseOptionalTokenJSDoc(this ref Parser p, ast.Kind kind) => parser_package.parseOptionalTokenJSDoc⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> parseStatement(this ж<Parser> Ꮡp) => parser_package.parseStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> parseDeclaration(this ж<Parser> Ꮡp) => parser_package.parseDeclaration⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> parseDeclarationWorker(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseDeclarationWorker⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isLetDeclaration(this ж<Parser> Ꮡp) => parser_package.isLetDeclaration⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsBindingIdentifierOrStartOfDestructuring(this ref Parser p) => parser_package.nextTokenIsBindingIdentifierOrStartOfDestructuring⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseBlock(this ж<Parser> Ꮡp, bool ignoreMissingOpenBrace, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseBlock⁔(Ꮡp, ignoreMissingOpenBrace, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseEmptyStatement(this ж<Parser> Ꮡp) => parser_package.parseEmptyStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIfStatement(this ж<Parser> Ꮡp) => parser_package.parseIfStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseDoStatement(this ж<Parser> Ꮡp) => parser_package.parseDoStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseWhileStatement(this ж<Parser> Ꮡp) => parser_package.parseWhileStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseForOrForInOrForOfStatement(this ж<Parser> Ꮡp) => parser_package.parseForOrForInOrForOfStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseBreakStatement(this ж<Parser> Ꮡp) => parser_package.parseBreakStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseContinueStatement(this ж<Parser> Ꮡp) => parser_package.parseContinueStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifierUnlessAtSemicolon(this ref Parser p) => parser_package.parseIdentifierUnlessAtSemicolon⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseReturnStatement(this ж<Parser> Ꮡp) => parser_package.parseReturnStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseWithStatement(this ж<Parser> Ꮡp) => parser_package.parseWithStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseCaseClause(this ж<Parser> Ꮡp) => parser_package.parseCaseClause⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseDefaultClause(this ж<Parser> Ꮡp) => parser_package.parseDefaultClause⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseCaseOrDefaultClause(this ж<Parser> Ꮡp) => parser_package.parseCaseOrDefaultClause⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseCaseBlock(this ж<Parser> Ꮡp) => parser_package.parseCaseBlock⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseSwitchStatement(this ж<Parser> Ꮡp) => parser_package.parseSwitchStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseThrowStatement(this ж<Parser> Ꮡp) => parser_package.parseThrowStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTryStatement(this ж<Parser> Ꮡp) => parser_package.parseTryStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseCatchClause(this ж<Parser> Ꮡp) => parser_package.parseCatchClause⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseDebuggerStatement(this ж<Parser> Ꮡp) => parser_package.parseDebuggerStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> parseExpressionOrLabeledStatement(this ж<Parser> Ꮡp) => parser_package.parseExpressionOrLabeledStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseVariableStatement(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseVariableStatement⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseVariableDeclarationList(this ж<Parser> Ꮡp, bool inForStatementInitializer) => parser_package.parseVariableDeclarationList⁔(Ꮡp, inForStatementInitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsIdentifierAndCloseParen(this ref Parser p) => parser_package.nextIsIdentifierAndCloseParen⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifier(this ref Parser p) => parser_package.nextTokenIsIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseVariableDeclaration(this ж<Parser> Ꮡp) => parser_package.parseVariableDeclaration⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseVariableDeclarationAllowExclamation(this ж<Parser> Ꮡp) => parser_package.parseVariableDeclarationAllowExclamation⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseVariableDeclarationWorker(this ж<Parser> Ꮡp, bool allowExclamation) => parser_package.parseVariableDeclarationWorker⁔(Ꮡp, allowExclamation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifierOrPattern(this ж<Parser> Ꮡp) => parser_package.parseIdentifierOrPattern⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifierOrPatternWithDiagnostic(this ж<Parser> Ꮡp, ж<diagnostics.Message> ᏑprivateIdentifierDiagnosticMessage) => parser_package.parseIdentifierOrPatternWithDiagnostic⁔(Ꮡp, ᏑprivateIdentifierDiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseArrayBindingPattern(this ж<Parser> Ꮡp) => parser_package.parseArrayBindingPattern⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseArrayBindingElement(this ж<Parser> Ꮡp) => parser_package.parseArrayBindingElement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseObjectBindingPattern(this ж<Parser> Ꮡp) => parser_package.parseObjectBindingPattern⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseObjectBindingElement(this ж<Parser> Ꮡp) => parser_package.parseObjectBindingElement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseInitializer(this ж<Parser> Ꮡp) => parser_package.parseInitializer⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseTypeAnnotation(this ж<Parser> Ꮡp) => parser_package.parseTypeAnnotation⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseFunctionDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseFunctionDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseClassDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseClassDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseClassExpression(this ж<Parser> Ꮡp) => parser_package.parseClassExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseClassDeclarationOrExpression(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers, ast.Kind kind) => parser_package.parseClassDeclarationOrExpression⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNameOfClassDeclarationOrExpression(this ж<Parser> Ꮡp) => parser_package.parseNameOfClassDeclarationOrExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isImplementsClause(this ж<Parser> Ꮡp) => parser_package.isImplementsClause⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseHeritageClauses(this ж<Parser> Ꮡp, bool isInterface) => parser_package.parseHeritageClauses⁔(Ꮡp, isInterface);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseHeritageClause(this ж<Parser> Ꮡp, bool isInterface) => parser_package.parseHeritageClause⁔(Ꮡp, isInterface);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸHeritageClauseElement> parseTypeHeritageClauseElement(this ж<Parser> Ꮡp) => parser_package.parseTypeHeritageClauseElement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> convertEntityNameExpressionToEntityName(this ref Parser p, ж<ast.Node> Ꮡnode) => parser_package.convertEntityNameExpressionToEntityName⁔(ref p, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExpressionWithTypeArguments(this ж<Parser> Ꮡp) => parser_package.parseExpressionWithTypeArguments⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseClassElement(this ж<Parser> Ꮡp) => parser_package.parseClassElement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseClassStaticBlockDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseClassStaticBlockDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseClassStaticBlockBody(this ж<Parser> Ꮡp) => parser_package.parseClassStaticBlockBody⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseConstructorDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.tryParseConstructorDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsOpenParen(this ref Parser p) => parser_package.nextTokenIsOpenParen⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePropertyOrMethodDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parsePropertyOrMethodDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseMethodDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers, ж<ast.Node> ᏑasteriskToken, ж<ast.Node> Ꮡname, ж<ast.Node> ᏑquestionToken, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseMethodDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers, ᏑasteriskToken, Ꮡname, ᏑquestionToken, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePropertyDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers, ж<ast.Node> Ꮡname, ж<ast.Node> ᏑquestionToken) => parser_package.parsePropertyDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers, Ꮡname, ᏑquestionToken);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseSemicolonAfterPropertyName(this ref Parser p, ж<ast.Node> Ꮡname, ж<astꓸTypeNode> ᏑtypeNode, ж<astꓸExpression> Ꮡinitializer) => parser_package.parseSemicolonAfterPropertyName⁔(ref p, Ꮡname, ᏑtypeNode, Ꮡinitializer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseErrorForMissingSemicolonAfter(this ref Parser p, ж<ast.Node> Ꮡnode) => parser_package.parseErrorForMissingSemicolonAfter⁔(ref p, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseErrorForInvalidName(this ref Parser p, ж<diagnostics.Message> ᏑnameDiagnostic, ж<diagnostics.Message> ᏑblankDiagnostic, ast.Kind tokenIfBlankName) => parser_package.parseErrorForInvalidName⁔(ref p, ᏑnameDiagnostic, ᏑblankDiagnostic, tokenIfBlankName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseInterfaceDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseInterfaceDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeAliasDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseTypeAliasDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsNotDot(this ref Parser p) => parser_package.nextIsNotDot⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseEnumMember(this ж<Parser> Ꮡp) => parser_package.parseEnumMember⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseEnumDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseEnumDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> parseModuleDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseModuleDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseAmbientExternalModuleDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseAmbientExternalModuleDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseModuleBlock(this ж<Parser> Ꮡp) => parser_package.parseModuleBlock⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseModuleOrNamespaceDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers, bool nested, ast.Kind keyword) => parser_package.parseModuleOrNamespaceDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers, nested, keyword);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatement> parseImportDeclarationOrImportEqualsDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseImportDeclarationOrImportEqualsDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsFromKeywordOrEqualsToken(this ref Parser p) => parser_package.nextTokenIsFromKeywordOrEqualsToken⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tokenAfterImportDefinitelyProducesImportDeclaration(this ref Parser p) => parser_package.tokenAfterImportDefinitelyProducesImportDeclaration⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tokenAfterImportedIdentifierDefinitelyProducesImportDeclaration(this ref Parser p) => parser_package.tokenAfterImportedIdentifierDefinitelyProducesImportDeclaration⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImportEqualsDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers, ж<ast.Node> Ꮡidentifier, bool isTypeOnly) => parser_package.parseImportEqualsDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers, Ꮡidentifier, isTypeOnly);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseModuleReference(this ж<Parser> Ꮡp) => parser_package.parseModuleReference⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExternalModuleReference(this ж<Parser> Ꮡp) => parser_package.parseExternalModuleReference⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseModuleSpecifier(this ж<Parser> Ꮡp) => parser_package.parseModuleSpecifier⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseImportClause(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡidentifier, nint pos, ast.Kind phaseModifier, bool skipJSDocLeadingAsterisks) => parser_package.tryParseImportClause⁔(Ꮡp, Ꮡidentifier, pos, phaseModifier, skipJSDocLeadingAsterisks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImportClause(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡidentifier, nint pos, ast.Kind phaseModifier, bool skipJSDocLeadingAsterisks) => parser_package.parseImportClause⁔(Ꮡp, Ꮡidentifier, pos, phaseModifier, skipJSDocLeadingAsterisks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNamespaceImport(this ref Parser p) => parser_package.parseNamespaceImport⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNamedImports(this ж<Parser> Ꮡp) => parser_package.parseNamedImports⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImportSpecifier(this ref Parser p) => parser_package.parseImportSpecifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool isTypeOnly, ж<ast.Node> propertyName, ж<ast.Node> name) parseImportOrExportSpecifier(this ref Parser p, ast.Kind kind) => parser_package.parseImportOrExportSpecifier⁔(ref p, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canParseModuleExportName(this ref Parser p) => parser_package.canParseModuleExportName⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ast.Node> node, bool nameOk) parseModuleExportName(this ref Parser p, bool disallowKeywords) => parser_package.parseModuleExportName⁔(ref p, disallowKeywords);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseImportAttributes(this ж<Parser> Ꮡp) => parser_package.tryParseImportAttributes⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExportAssignment(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseExportAssignment⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNamespaceExportDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseNamespaceExportDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExportDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseExportDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNamespaceExport(this ref Parser p, nint pos) => parser_package.parseNamespaceExport⁔(ref p, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNamedExports(this ж<Parser> Ꮡp) => parser_package.parseNamedExports⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseExportSpecifier(this ж<Parser> Ꮡp) => parser_package.parseExportSpecifier⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseType(this ж<Parser> Ꮡp) => parser_package.parseType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseUnionTypeOrHigher(this ж<Parser> Ꮡp) => parser_package.parseUnionTypeOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseIntersectionTypeOrHigher(this ж<Parser> Ꮡp) => parser_package.parseIntersectionTypeOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseUnionOrIntersectionType(this ж<Parser> Ꮡp, ast.Kind @operator, Func<ж<Parser>, ж<astꓸTypeNode>> parseConstituentType) => parser_package.parseUnionOrIntersectionType⁔(Ꮡp, @operator, parseConstituentType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createUnionOrIntersectionTypeNode(this ref Parser p, ast.Kind @operator, ж<ast.NodeList> Ꮡtypes) => parser_package.createUnionOrIntersectionTypeNode⁔(ref p, @operator, Ꮡtypes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseTypeOperatorOrHigher(this ж<Parser> Ꮡp) => parser_package.parseTypeOperatorOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeOperator(this ж<Parser> Ꮡp, ast.Kind @operator) => parser_package.parseTypeOperator⁔(Ꮡp, @operator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseInferType(this ж<Parser> Ꮡp) => parser_package.parseInferType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeParameterOfInferType(this ж<Parser> Ꮡp) => parser_package.parseTypeParameterOfInferType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseConstraintOfInferType(this ж<Parser> Ꮡp) => parser_package.tryParseConstraintOfInferType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePostfixTypeOrHigher(this ж<Parser> Ꮡp) => parser_package.parsePostfixTypeOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsStartOfType(this ж<Parser> Ꮡp) => parser_package.nextIsStartOfType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNonArrayType(this ж<Parser> Ꮡp) => parser_package.parseNonArrayType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseKeywordTypeNode(this ref Parser p) => parser_package.parseKeywordTypeNode⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseThisTypeNode(this ref Parser p) => parser_package.parseThisTypeNode⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseThisTypePredicate(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡlhs) => parser_package.parseThisTypePredicate⁔(Ꮡp, Ꮡlhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocAllType(this ref Parser p) => parser_package.parseJSDocAllType⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseJSDocNonNullableType(this ж<Parser> Ꮡp) => parser_package.parseJSDocNonNullableType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJSDocNullableType(this ж<Parser> Ꮡp) => parser_package.parseJSDocNullableType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseJSDocType(this ж<Parser> Ꮡp) => parser_package.parseJSDocType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseLiteralTypeNode(this ref Parser p, bool negative) => parser_package.parseLiteralTypeNode⁔(ref p, negative);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeReference(this ж<Parser> Ꮡp) => parser_package.parseTypeReference⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseEntityNameOfTypeReference(this ж<Parser> Ꮡp) => parser_package.parseEntityNameOfTypeReference⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseEntityName(this ж<Parser> Ꮡp, bool allowReservedWords, bool allowPrivateName, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseEntityName⁔(Ꮡp, allowReservedWords, allowPrivateName, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseRightSideOfDot(this ж<Parser> Ꮡp, bool allowIdentifierNames, bool allowPrivateIdentifiers, bool allowUnicodeEscapeSequenceInIdentifierName) => parser_package.parseRightSideOfDot⁔(Ꮡp, allowIdentifierNames, allowPrivateIdentifiers, allowUnicodeEscapeSequenceInIdentifierName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> newIdentifier(this ref Parser p, @string text) => parser_package.newIdentifier⁔(ref p, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createMissingIdentifier(this ref Parser p) => parser_package.createMissingIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePrivateIdentifier(this ref Parser p) => parser_package.parsePrivateIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind reScanLessThanToken(this ref Parser p) => parser_package.reScanLessThanToken⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind reScanGreaterThanToken(this ref Parser p) => parser_package.reScanGreaterThanToken⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind reScanSlashToken(this ref Parser p) => parser_package.reScanSlashToken⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind reScanTemplateToken(this ref Parser p, bool isTaggedTemplate) => parser_package.reScanTemplateToken⁔(ref p, isTaggedTemplate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseTypeArgumentsOfTypeReference(this ж<Parser> Ꮡp) => parser_package.parseTypeArgumentsOfTypeReference⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseTypeArguments(this ж<Parser> Ꮡp) => parser_package.parseTypeArguments⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsStartOfTypeOfImportType(this ref Parser p) => parser_package.nextIsStartOfTypeOfImportType⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImportType(this ж<Parser> Ꮡp) => parser_package.parseImportType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImportAttribute(this ж<Parser> Ꮡp) => parser_package.parseImportAttribute⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseImportAttributes(this ж<Parser> Ꮡp, ast.Kind token, bool skipKeyword) => parser_package.parseImportAttributes⁔(Ꮡp, token, skipKeyword);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeQuery(this ж<Parser> Ꮡp) => parser_package.parseTypeQuery⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsStartOfMappedType(this ref Parser p) => parser_package.nextIsStartOfMappedType⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseMappedType(this ж<Parser> Ꮡp) => parser_package.parseMappedType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseMappedTypeParameter(this ж<Parser> Ꮡp) => parser_package.parseMappedTypeParameter⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeMember(this ж<Parser> Ꮡp) => parser_package.parseTypeMember⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsOpenParenOrLessThan(this ref Parser p) => parser_package.nextTokenIsOpenParenOrLessThan⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseSignatureMember(this ж<Parser> Ꮡp, ast.Kind kind) => parser_package.parseSignatureMember⁔(Ꮡp, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseTypeParameters(this ж<Parser> Ꮡp) => parser_package.parseTypeParameters⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeParameter(this ж<Parser> Ꮡp) => parser_package.parseTypeParameter⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseParameters(this ж<Parser> Ꮡp, ParseFlags flags) => parser_package.parseParameters⁔(Ꮡp, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseParametersWorker(this ж<Parser> Ꮡp, ParseFlags flags, bool allowAmbiguity) => parser_package.parseParametersWorker⁔(Ꮡp, flags, allowAmbiguity);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseParameter(this ж<Parser> Ꮡp) => parser_package.parseParameter⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseParameterEx(this ж<Parser> Ꮡp, bool inOuterAwaitContext, bool allowAmbiguity) => parser_package.parseParameterEx⁔(Ꮡp, inOuterAwaitContext, allowAmbiguity);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isParameterNameStart(this ref Parser p) => parser_package.isParameterNameStart⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNameOfParameter(this ж<Parser> Ꮡp, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseNameOfParameter⁔(Ꮡp, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseReturnType(this ж<Parser> Ꮡp, ast.Kind returnToken, bool isType) => parser_package.parseReturnType⁔(Ꮡp, returnToken, isType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldParseReturnType(this ref Parser p, ast.Kind returnToken, bool isType) => parser_package.shouldParseReturnType⁔(ref p, returnToken, isType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseTypeOrTypePredicate(this ж<Parser> Ꮡp) => parser_package.parseTypeOrTypePredicate⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseTypeMemberSemicolon(this ref Parser p) => parser_package.parseTypeMemberSemicolon⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseAccessorDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers, ast.Kind kind, ParseFlags flags) => parser_package.parseAccessorDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers, kind, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePropertyName(this ж<Parser> Ꮡp) => parser_package.parsePropertyName⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePropertyNameWorker(this ж<Parser> Ꮡp, bool allowComputedPropertyNames) => parser_package.parsePropertyNameWorker⁔(Ꮡp, allowComputedPropertyNames);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseComputedPropertyName(this ж<Parser> Ꮡp) => parser_package.parseComputedPropertyName⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseFunctionBlockOrSemicolon(this ж<Parser> Ꮡp, ParseFlags flags, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseFunctionBlockOrSemicolon⁔(Ꮡp, flags, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseFunctionBlock(this ж<Parser> Ꮡp, ParseFlags flags, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseFunctionBlock⁔(Ꮡp, flags, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isIndexSignature(this ж<Parser> Ꮡp) => parser_package.isIndexSignature⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsUnambiguouslyIndexSignature(this ref Parser p) => parser_package.nextIsUnambiguouslyIndexSignature⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIndexSignatureDeclaration(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parseIndexSignatureDeclaration⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePropertyOrMethodSignature(this ж<Parser> Ꮡp, nint pos, jsdocScannerInfo jsdoc, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.parsePropertyOrMethodSignature⁔(Ꮡp, pos, jsdoc, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeLiteral(this ж<Parser> Ꮡp) => parser_package.parseTypeLiteral⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseObjectTypeMembers(this ж<Parser> Ꮡp) => parser_package.parseObjectTypeMembers⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTupleType(this ж<Parser> Ꮡp) => parser_package.parseTupleType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTupleElementNameOrTupleElementType(this ж<Parser> Ꮡp) => parser_package.parseTupleElementNameOrTupleElementType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scanStartOfNamedTupleElement(this ref Parser p) => parser_package.scanStartOfNamedTupleElement⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsColonOrQuestionColon(this ref Parser p) => parser_package.nextTokenIsColonOrQuestionColon⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseTupleElementType(this ж<Parser> Ꮡp) => parser_package.parseTupleElementType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseParenthesizedType(this ж<Parser> Ꮡp) => parser_package.parseParenthesizedType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseAssertsTypePredicate(this ж<Parser> Ꮡp) => parser_package.parseAssertsTypePredicate⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTemplateType(this ж<Parser> Ꮡp) => parser_package.parseTemplateType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTemplateHead(this ref Parser p, bool isTaggedTemplate) => parser_package.parseTemplateHead⁔(ref p, isTaggedTemplate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getTemplateLiteralRawText(this ref Parser p, nint endLength) => parser_package.getTemplateLiteralRawText⁔(ref p, endLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseTemplateTypeSpans(this ж<Parser> Ꮡp) => parser_package.parseTemplateTypeSpans⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTemplateTypeSpan(this ж<Parser> Ꮡp) => parser_package.parseTemplateTypeSpan⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseLiteralOfTemplateSpan(this ref Parser p, bool isTaggedTemplate) => parser_package.parseLiteralOfTemplateSpan⁔(ref p, isTaggedTemplate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTemplateMiddleOrTail(this ref Parser p) => parser_package.parseTemplateMiddleOrTail⁔(ref p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<astꓸTypeNode> parseFunctionOrConstructorTypeToError(this ж<Parser> Ꮡp, bool isInUnionType, Func<ж<Parser>, ж<astꓸTypeNode>> parseConstituentType) => parser_package.parseFunctionOrConstructorTypeToError⁔(Ꮡp, isInUnionType, parseConstituentType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfFunctionTypeOrConstructorType(this ж<Parser> Ꮡp) => parser_package.isStartOfFunctionTypeOrConstructorType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸTypeNode> parseFunctionOrConstructorType(this ж<Parser> Ꮡp) => parser_package.parseFunctionOrConstructorType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> parseModifiersForConstructorType(this ref Parser p) => parser_package.parseModifiersForConstructorType⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsNewKeyword(this ref Parser p) => parser_package.nextTokenIsNewKeyword⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsUnambiguouslyStartOfFunctionType(this ж<Parser> Ꮡp) => parser_package.nextIsUnambiguouslyStartOfFunctionType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool skipParameterStart(this ж<Parser> Ꮡp) => parser_package.skipParameterStart⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> parseModifiers(this ж<Parser> Ꮡp) => parser_package.parseModifiers⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> parseModifiersEx(this ж<Parser> Ꮡp, bool allowDecorators, bool permitConstAsModifier, bool stopOnStartOfClassStaticBlock) => parser_package.parseModifiersEx⁔(Ꮡp, allowDecorators, permitConstAsModifier, stopOnStartOfClassStaticBlock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseDecorator(this ж<Parser> Ꮡp) => parser_package.parseDecorator⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseDecoratorExpression(this ж<Parser> Ꮡp) => parser_package.parseDecoratorExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseModifier(this ж<Parser> Ꮡp, bool hasSeenStaticModifier, bool permitConstAsModifier, bool stopOnStartOfClassStaticBlock) => parser_package.tryParseModifier⁔(Ꮡp, hasSeenStaticModifier, permitConstAsModifier, stopOnStartOfClassStaticBlock);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseContextualModifier(this ж<Parser> Ꮡp, ast.Kind t) => parser_package.parseContextualModifier⁔(Ꮡp, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseAnyContextualModifier(this ж<Parser> Ꮡp) => parser_package.parseAnyContextualModifier⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenCanFollowModifier(this ж<Parser> Ꮡp) => parser_package.nextTokenCanFollowModifier⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenCanFollowDefaultKeyword(this ж<Parser> Ꮡp) => parser_package.nextTokenCanFollowDefaultKeyword⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifierOrKeyword(this ref Parser p) => parser_package.nextTokenIsIdentifierOrKeyword⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifierOrKeywordOrGreaterThan(this ref Parser p) => parser_package.nextTokenIsIdentifierOrKeywordOrGreaterThan⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifierOrKeywordOnSameLine(this ref Parser p) => parser_package.nextTokenIsIdentifierOrKeywordOnSameLine⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifierOrKeywordOrLiteralOnSameLine(this ref Parser p) => parser_package.nextTokenIsIdentifierOrKeywordOrLiteralOnSameLine⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsClassKeywordOnSameLine(this ref Parser p) => parser_package.nextTokenIsClassKeywordOnSameLine⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsFunctionKeywordOnSameLine(this ref Parser p) => parser_package.nextTokenIsFunctionKeywordOnSameLine⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenCanFollowExportModifier(this ref Parser p) => parser_package.nextTokenCanFollowExportModifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canFollowExportModifier(this ref Parser p) => parser_package.canFollowExportModifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canFollowModifier(this ref Parser p) => parser_package.canFollowModifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canFollowGetOrSetKeyword(this ref Parser p) => parser_package.canFollowGetOrSetKeyword⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsOnSameLineAndCanFollowModifier(this ref Parser p) => parser_package.nextTokenIsOnSameLineAndCanFollowModifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsOpenBrace(this ref Parser p) => parser_package.nextTokenIsOpenBrace⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseExpression(this ж<Parser> Ꮡp) => parser_package.parseExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<astꓸExpression> parseExpressionAllowIn(this ж<Parser> Ꮡp) => parser_package.parseExpressionAllowIn⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseAssignmentExpressionOrHigher(this ж<Parser> Ꮡp) => parser_package.parseAssignmentExpressionOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseAssignmentExpressionOrHigherWorker(this ж<Parser> Ꮡp, bool allowReturnTypeInArrowFunction) => parser_package.parseAssignmentExpressionOrHigherWorker⁔(Ꮡp, allowReturnTypeInArrowFunction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isYieldExpression(this ж<Parser> Ꮡp) => parser_package.isYieldExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseYieldExpression(this ж<Parser> Ꮡp) => parser_package.parseYieldExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.Tristate isParenthesizedArrowFunctionExpression(this ж<Parser> Ꮡp) => parser_package.isParenthesizedArrowFunctionExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.Tristate nextIsParenthesizedArrowFunctionExpression(this ж<Parser> Ꮡp) => parser_package.nextIsParenthesizedArrowFunctionExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseParenthesizedArrowFunctionExpression(this ж<Parser> Ꮡp, bool allowReturnTypeInArrowFunction) => parser_package.tryParseParenthesizedArrowFunctionExpression⁔(Ꮡp, allowReturnTypeInArrowFunction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseParenthesizedArrowFunctionExpression(this ж<Parser> Ꮡp, bool allowAmbiguity, bool allowReturnTypeInArrowFunction) => parser_package.parseParenthesizedArrowFunctionExpression⁔(Ꮡp, allowAmbiguity, allowReturnTypeInArrowFunction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> parseModifiersForArrowFunction(this ref Parser p) => parser_package.parseModifiersForArrowFunction⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseArrowFunctionExpressionBody(this ж<Parser> Ꮡp, bool isAsync, bool allowReturnTypeInArrowFunction) => parser_package.parseArrowFunctionExpressionBody⁔(Ꮡp, isAsync, allowReturnTypeInArrowFunction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfExpressionStatement(this ж<Parser> Ꮡp) => parser_package.isStartOfExpressionStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePossibleParenthesizedArrowFunctionExpression(this ж<Parser> Ꮡp, bool allowReturnTypeInArrowFunction) => parser_package.parsePossibleParenthesizedArrowFunctionExpression⁔(Ꮡp, allowReturnTypeInArrowFunction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> tryParseAsyncSimpleArrowFunctionExpression(this ж<Parser> Ꮡp, bool allowReturnTypeInArrowFunction) => parser_package.tryParseAsyncSimpleArrowFunctionExpression⁔(Ꮡp, allowReturnTypeInArrowFunction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsUnParenthesizedAsyncArrowFunction(this ref Parser p) => parser_package.nextIsUnParenthesizedAsyncArrowFunction⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseSimpleArrowFunctionExpression(this ж<Parser> Ꮡp, nint pos, ж<ast.Node> Ꮡidentifier, bool allowReturnTypeInArrowFunction, jsdocScannerInfo jsdoc, ж<ast.ModifierList> ᏑasyncModifier) => parser_package.parseSimpleArrowFunctionExpression⁔(Ꮡp, pos, Ꮡidentifier, allowReturnTypeInArrowFunction, jsdoc, ᏑasyncModifier);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseConditionalExpressionRest(this ж<Parser> Ꮡp, ж<astꓸExpression> ᏑleftOperand, nint pos, bool allowReturnTypeInArrowFunction) => parser_package.parseConditionalExpressionRest⁔(Ꮡp, ᏑleftOperand, pos, allowReturnTypeInArrowFunction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseBinaryExpressionOrHigher(this ж<Parser> Ꮡp, ast.OperatorPrecedence precedence) => parser_package.parseBinaryExpressionOrHigher⁔(Ꮡp, precedence);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseBinaryExpressionRest(this ж<Parser> Ꮡp, ast.OperatorPrecedence precedence, ж<astꓸExpression> ᏑleftOperand, nint pos) => parser_package.parseBinaryExpressionRest⁔(Ꮡp, precedence, ᏑleftOperand, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> makeSatisfiesExpression(this ref Parser p, ж<astꓸExpression> Ꮡexpression, ж<astꓸTypeNode> ᏑtypeNode) => parser_package.makeSatisfiesExpression⁔(ref p, Ꮡexpression, ᏑtypeNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> makeAsExpression(this ref Parser p, ж<astꓸExpression> Ꮡleft, ж<astꓸTypeNode> Ꮡright) => parser_package.makeAsExpression⁔(ref p, Ꮡleft, Ꮡright);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> makeBinaryExpression(this ref Parser p, ж<astꓸExpression> Ꮡleft, ж<ast.Node> ᏑoperatorToken, ж<astꓸExpression> Ꮡright, nint pos) => parser_package.makeBinaryExpression⁔(ref p, Ꮡleft, ᏑoperatorToken, Ꮡright, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseUnaryExpressionOrHigher(this ж<Parser> Ꮡp) => parser_package.parseUnaryExpressionOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isUpdateExpression(this ref Parser p) => parser_package.isUpdateExpression⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseUpdateExpression(this ж<Parser> Ꮡp) => parser_package.parseUpdateExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseJsxElementOrSelfClosingElementOrFragment(this ж<Parser> Ꮡp, bool inExpressionContext, nint topInvalidNodePosition, ж<ast.Node> ᏑopeningTag, bool mustBeUnary) => parser_package.parseJsxElementOrSelfClosingElementOrFragment⁔(Ꮡp, inExpressionContext, topInvalidNodePosition, ᏑopeningTag, mustBeUnary);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseJsxChildren(this ж<Parser> Ꮡp, ж<astꓸExpression> ᏑopeningTag) => parser_package.parseJsxChildren⁔(Ꮡp, ᏑopeningTag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseJsxChild(this ж<Parser> Ꮡp, ж<ast.Node> ᏑopeningTag, ast.Kind token) => parser_package.parseJsxChild⁔(Ꮡp, ᏑopeningTag, token);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxText(this ref Parser p) => parser_package.parseJsxText⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxExpression(this ж<Parser> Ꮡp, bool inExpressionContext) => parser_package.parseJsxExpression⁔(Ꮡp, inExpressionContext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind scanJsxText(this ref Parser p) => parser_package.scanJsxText⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind scanJsxIdentifier(this ref Parser p) => parser_package.scanJsxIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.Kind scanJsxAttributeValue(this ref Parser p) => parser_package.scanJsxAttributeValue⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxClosingElement(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡopen, bool inExpressionContext) => parser_package.parseJsxClosingElement⁔(Ꮡp, Ꮡopen, inExpressionContext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseJsxOpeningOrSelfClosingElementOrOpeningFragment(this ж<Parser> Ꮡp, bool inExpressionContext) => parser_package.parseJsxOpeningOrSelfClosingElementOrOpeningFragment⁔(Ꮡp, inExpressionContext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseJsxElementName(this ж<Parser> Ꮡp) => parser_package.parseJsxElementName⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseJsxTagName(this ref Parser p) => parser_package.parseJsxTagName⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxAttributes(this ж<Parser> Ꮡp) => parser_package.parseJsxAttributes⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxAttribute(this ж<Parser> Ꮡp) => parser_package.parseJsxAttribute⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxSpreadAttribute(this ж<Parser> Ꮡp) => parser_package.parseJsxSpreadAttribute⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxAttributeName(this ref Parser p) => parser_package.parseJsxAttributeName⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseJsxAttributeValue(this ж<Parser> Ꮡp) => parser_package.parseJsxAttributeValue⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseJsxClosingFragment(this ref Parser p, bool inExpressionContext) => parser_package.parseJsxClosingFragment⁔(ref p, inExpressionContext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseSimpleUnaryExpression(this ж<Parser> Ꮡp) => parser_package.parseSimpleUnaryExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePrefixUnaryExpression(this ж<Parser> Ꮡp) => parser_package.parsePrefixUnaryExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseDeleteExpression(this ж<Parser> Ꮡp) => parser_package.parseDeleteExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeOfExpression(this ж<Parser> Ꮡp) => parser_package.parseTypeOfExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseVoidExpression(this ж<Parser> Ꮡp) => parser_package.parseVoidExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isAwaitExpression(this ж<Parser> Ꮡp) => parser_package.isAwaitExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseAwaitExpression(this ж<Parser> Ꮡp) => parser_package.parseAwaitExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTypeAssertion(this ж<Parser> Ꮡp) => parser_package.parseTypeAssertion⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseLeftHandSideExpressionOrHigher(this ж<Parser> Ꮡp) => parser_package.parseLeftHandSideExpressionOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsDot(this ref Parser p) => parser_package.nextTokenIsDot⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseSuperExpression(this ж<Parser> Ꮡp) => parser_package.parseSuperExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isTemplateStartOfTaggedTemplate(this ref Parser p) => parser_package.isTemplateStartOfTaggedTemplate⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> tryParseTypeArgumentsInExpression(this ж<Parser> Ꮡp) => parser_package.tryParseTypeArgumentsInExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canFollowTypeArgumentsInExpression(this ж<Parser> Ꮡp) => parser_package.canFollowTypeArgumentsInExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseMemberExpressionOrHigher(this ж<Parser> Ꮡp) => parser_package.parseMemberExpressionOrHigher⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseMemberExpressionRest(this ж<Parser> Ꮡp, nint pos, ж<astꓸExpression> Ꮡexpression, bool allowOptionalChain) => parser_package.parseMemberExpressionRest⁔(Ꮡp, pos, Ꮡexpression, allowOptionalChain);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfOptionalPropertyOrElementAccessChain(this ж<Parser> Ꮡp) => parser_package.isStartOfOptionalPropertyOrElementAccessChain⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifierOrKeywordOrOpenBracketOrTemplate(this ref Parser p) => parser_package.nextTokenIsIdentifierOrKeywordOrOpenBracketOrTemplate⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parsePropertyAccessExpressionRest(this ж<Parser> Ꮡp, nint pos, ж<astꓸExpression> Ꮡexpression, ж<ast.Node> ᏑquestionDotToken) => parser_package.parsePropertyAccessExpressionRest⁔(Ꮡp, pos, Ꮡexpression, ᏑquestionDotToken);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tryReparseOptionalChain(this ref Parser p, ж<astꓸExpression> Ꮡnode) => parser_package.tryReparseOptionalChain⁔(ref p, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseElementAccessExpressionRest(this ж<Parser> Ꮡp, nint pos, ж<astꓸExpression> Ꮡexpression, ж<ast.Node> ᏑquestionDotToken) => parser_package.parseElementAccessExpressionRest⁔(Ꮡp, pos, Ꮡexpression, ᏑquestionDotToken);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseCallExpressionRest(this ж<Parser> Ꮡp, nint pos, ж<astꓸExpression> Ꮡexpression) => parser_package.parseCallExpressionRest⁔(Ꮡp, pos, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseArgumentList(this ж<Parser> Ꮡp) => parser_package.parseArgumentList⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<astꓸExpression> parseArgumentExpression(this ж<Parser> Ꮡp) => parser_package.parseArgumentExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseArgumentOrArrayLiteralElement(this ж<Parser> Ꮡp) => parser_package.parseArgumentOrArrayLiteralElement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseSpreadElement(this ж<Parser> Ꮡp) => parser_package.parseSpreadElement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTaggedTemplateRest(this ж<Parser> Ꮡp, nint pos, ж<astꓸExpression> Ꮡtag, ж<ast.Node> ᏑquestionDotToken, ж<ast.NodeList> ᏑtypeArguments) => parser_package.parseTaggedTemplateRest⁔(Ꮡp, pos, Ꮡtag, ᏑquestionDotToken, ᏑtypeArguments);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseTemplateExpression(this ж<Parser> Ꮡp, bool isTaggedTemplate) => parser_package.parseTemplateExpression⁔(Ꮡp, isTaggedTemplate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> parseTemplateSpans(this ж<Parser> Ꮡp, bool isTaggedTemplate) => parser_package.parseTemplateSpans⁔(Ꮡp, isTaggedTemplate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseTemplateSpan(this ж<Parser> Ꮡp, bool isTaggedTemplate) => parser_package.parseTemplateSpan⁔(Ꮡp, isTaggedTemplate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parsePrimaryExpression(this ж<Parser> Ꮡp) => parser_package.parsePrimaryExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseParenthesizedExpression(this ж<Parser> Ꮡp) => parser_package.parseParenthesizedExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseArrayLiteralExpression(this ж<Parser> Ꮡp) => parser_package.parseArrayLiteralExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseObjectLiteralExpression(this ж<Parser> Ꮡp) => parser_package.parseObjectLiteralExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseObjectLiteralElement(this ж<Parser> Ꮡp) => parser_package.parseObjectLiteralElement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseFunctionExpression(this ж<Parser> Ꮡp) => parser_package.parseFunctionExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseOptionalBindingIdentifier(this ref Parser p) => parser_package.parseOptionalBindingIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸExpression> parseDecoratedExpression(this ж<Parser> Ꮡp) => parser_package.parseDecoratedExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void unparseExpressionWithTypeArguments(this ref Parser p, ж<ast.Node> Ꮡexpression, ж<ast.NodeList> ᏑtypeArguments, ж<ast.Node> Ꮡresult) => parser_package.unparseExpressionWithTypeArguments⁔(ref p, Ꮡexpression, ᏑtypeArguments, Ꮡresult);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseNewExpressionOrNewDotTarget(this ж<Parser> Ꮡp) => parser_package.parseNewExpressionOrNewDotTarget⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseKeywordExpression(this ref Parser p) => parser_package.parseKeywordExpression⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseLiteralExpression(this ref Parser p) => parser_package.parseLiteralExpression⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifierNameErrorOnUnicodeEscapeSequence(this ref Parser p) => parser_package.parseIdentifierNameErrorOnUnicodeEscapeSequence⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseBindingIdentifier(this ref Parser p) => parser_package.parseBindingIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseBindingIdentifierWithDiagnostic(this ref Parser p, ж<diagnostics.Message> ᏑprivateIdentifierDiagnosticMessage) => parser_package.parseBindingIdentifierWithDiagnostic⁔(ref p, ᏑprivateIdentifierDiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifierName(this ref Parser p) => parser_package.parseIdentifierName⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifierNameWithDiagnostic(this ref Parser p, ж<diagnostics.Message> ᏑdiagnosticMessage) => parser_package.parseIdentifierNameWithDiagnostic⁔(ref p, ᏑdiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifier(this ref Parser p) => parser_package.parseIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> parseIdentifierWithDiagnostic(this ref Parser p, ж<diagnostics.Message> ᏑdiagnosticMessage, ж<diagnostics.Message> ᏑprivateIdentifierDiagnosticMessage) => parser_package.parseIdentifierWithDiagnostic⁔(ref p, ᏑdiagnosticMessage, ᏑprivateIdentifierDiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createIdentifier(this ref Parser p, bool isIdentifier) => parser_package.createIdentifier⁔(ref p, isIdentifier);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createIdentifierWithDiagnostic(this ref Parser p, bool isIdentifier, ж<diagnostics.Message> ᏑdiagnosticMessage, ж<diagnostics.Message> ᏑprivateIdentifierDiagnosticMessage) => parser_package.createIdentifierWithDiagnostic⁔(ref p, isIdentifier, ᏑdiagnosticMessage, ᏑprivateIdentifierDiagnosticMessage);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> newNodeList(this ref Parser p, core.TextRange loc, slice<ж<ast.Node>> nodes) => parser_package.newNodeList⁔(ref p, loc, nodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> newModifierList(this ref Parser p, core.TextRange loc, slice<ж<ast.Node>> nodes) => parser_package.newModifierList⁔(ref p, loc, nodes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> finishNode(this ref Parser p, ж<ast.Node> Ꮡnode, nint pos) => parser_package.finishNode⁔(ref p, Ꮡnode, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> finishNodeWithEnd(this ref Parser p, ж<ast.Node> Ꮡnode, nint pos, nint end) => parser_package.finishNodeWithEnd⁔(ref p, Ꮡnode, pos, end);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void overrideParentInImmediateChildren(this ref Parser p, ж<ast.Node> Ꮡnode) => parser_package.overrideParentInImmediateChildren⁔(ref p, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsSlash(this ref Parser p) => parser_package.nextTokenIsSlash⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scanTypeMemberStart(this ref Parser p) => parser_package.scanTypeMemberStart⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scanClassMemberStart(this ref Parser p) => parser_package.scanClassMemberStart⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canParseSemicolon(this ref Parser p) => parser_package.canParseSemicolon⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tryParseSemicolon(this ref Parser p) => parser_package.tryParseSemicolon⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool parseSemicolon(this ref Parser p) => parser_package.parseSemicolon⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isLiteralPropertyName(this ref Parser p) => parser_package.isLiteralPropertyName⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfStatement(this ж<Parser> Ꮡp) => parser_package.isStartOfStatement⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isStartOfDeclaration(this ж<Parser> Ꮡp) => parser_package.isStartOfDeclaration⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool scanStartOfDeclaration(this ж<Parser> Ꮡp) => parser_package.scanStartOfDeclaration⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfExpression(this ж<Parser> Ꮡp) => parser_package.isStartOfExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfLeftHandSideExpression(this ж<Parser> Ꮡp) => parser_package.isStartOfLeftHandSideExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfType(this ж<Parser> Ꮡp, bool inStartOfParameter) => parser_package.isStartOfType⁔(Ꮡp, inStartOfParameter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsNumericOrBigIntLiteral(this ref Parser p) => parser_package.nextTokenIsNumericOrBigIntLiteral⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsParenthesizedOrFunctionType(this ж<Parser> Ꮡp) => parser_package.nextIsParenthesizedOrFunctionType⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStartOfParameter(this ж<Parser> Ꮡp, bool isJSDocParameter) => parser_package.isStartOfParameter⁔(Ꮡp, isJSDocParameter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isBindingIdentifierOrPrivateIdentifierOrPattern(this ref Parser p) => parser_package.isBindingIdentifierOrPrivateIdentifierOrPattern⁔(ref p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isNextTokenOpenParenOrLessThanOrDot(this ж<Parser> Ꮡp) => parser_package.isNextTokenOpenParenOrLessThanOrDot⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsOpenParenOrLessThanOrDot(this ref Parser p) => parser_package.nextTokenIsOpenParenOrLessThanOrDot⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifierOnSameLine(this ref Parser p) => parser_package.nextTokenIsIdentifierOnSameLine⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsIdentifierOrStringLiteralOnSameLine(this ref Parser p) => parser_package.nextTokenIsIdentifierOrStringLiteralOnSameLine⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isIdentifier(this ref Parser p) => parser_package.isIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isBindingIdentifier(this ref Parser p) => parser_package.isBindingIdentifier⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isImportAttributeName(this ref Parser p) => parser_package.isImportAttributeName⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isBinaryOperator(this ref Parser p) => parser_package.isBinaryOperator⁔(ref p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isValidHeritageClauseObjectLiteral(this ж<Parser> Ꮡp) => parser_package.isValidHeritageClauseObjectLiteral⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsValidHeritageClauseObjectLiteral(this ref Parser p) => parser_package.nextIsValidHeritageClauseObjectLiteral⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isHeritageClause(this ref Parser p) => parser_package.isHeritageClause⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isHeritageClauseExtendsOrImplementsKeyword(this ж<Parser> Ꮡp) => parser_package.isHeritageClauseExtendsOrImplementsKeyword⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsStartOfExpression(this ж<Parser> Ꮡp) => parser_package.nextIsStartOfExpression⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isUsingDeclaration(this ж<Parser> Ꮡp) => parser_package.isUsingDeclaration⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsEqualsOrSemicolonOrColonToken(this ref Parser p) => parser_package.nextTokenIsEqualsOrSemicolonOrColonToken⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsBindingIdentifierOrStartOfDestructuringOnSameLine(this ж<Parser> Ꮡp, bool disallowOf) => parser_package.nextTokenIsBindingIdentifierOrStartOfDestructuringOnSameLine⁔(Ꮡp, disallowOf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsBindingIdentifierOrStartOfDestructuringOnSameLineDisallowOf(this ж<Parser> Ꮡp) => parser_package.nextTokenIsBindingIdentifierOrStartOfDestructuringOnSameLineDisallowOf⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isAwaitUsingDeclaration(this ж<Parser> Ꮡp) => parser_package.isAwaitUsingDeclaration⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextIsUsingKeywordThenBindingIdentifierOrStartOfObjectDestructuringOnSameLine(this ж<Parser> Ꮡp) => parser_package.nextIsUsingKeywordThenBindingIdentifierOrStartOfObjectDestructuringOnSameLine⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool nextTokenIsTokenStringLiteral(this ref Parser p) => parser_package.nextTokenIsTokenStringLiteral⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setContextFlags(this ref Parser p, ast.NodeFlags flags, bool value) => parser_package.setContextFlags⁔(ref p, flags, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool inYieldContext(this ref Parser p) => parser_package.inYieldContext⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool inDisallowInContext(this ref Parser p) => parser_package.inDisallowInContext⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool inDisallowConditionalTypesContext(this ref Parser p) => parser_package.inDisallowConditionalTypesContext⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool inDecoratorContext(this ref Parser p) => parser_package.inDecoratorContext⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool inAwaitContext(this ref Parser p) => parser_package.inAwaitContext⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.TextRange skipRangeTrivia(this ref Parser p, core.TextRange textRange) => parser_package.skipRangeTrivia⁔(ref p, textRange);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void processPragmasIntoFields(this ref Parser p, ж<ast.SourceFile> Ꮡcontext) => parser_package.processPragmasIntoFields⁔(ref p, Ꮡcontext);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static coreꓸResolutionMode /*resolutionKind*/ parseResolutionMode(this ref Parser p, @string mode, nint pos, nint end) => parser_package.parseResolutionMode⁔(ref p, mode, pos, end);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void jsErrorAtRange(this ref Parser p, core.TextRange loc, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => parser_package.jsErrorAtRange⁔(ref p, loc, Ꮡmessage, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkJSDecoratorSyntax(this ref Parser p, ж<ast.Node> Ꮡnode) => parser_package.checkJSDecoratorSyntax⁔(ref p, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> checkJSSyntax(this ref Parser p, ж<ast.Node> Ꮡnode) => parser_package.checkJSSyntax⁔(ref p, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishReparsedNode(this ref Parser p, ж<ast.Node> Ꮡnode, ж<ast.Node> ᏑlocationNode) => parser_package.finishReparsedNode⁔(ref p, Ꮡnode, ᏑlocationNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishMutatedNode(this ref Parser p, ж<ast.Node> Ꮡnode) => parser_package.finishMutatedNode⁔(ref p, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> addDeepCloneReparse(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡnode) => parser_package.addDeepCloneReparse⁔(Ꮡp, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> addTransformedReparse(this ref Parser p, ж<ast.Node> ᏑnewNode, ж<ast.Node> Ꮡold) => parser_package.addTransformedReparse⁔(ref p, ᏑnewNode, Ꮡold);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> checkNonIdentifierName(this ref Parser p, ж<ast.Node> Ꮡname) => parser_package.checkNonIdentifierName⁔(ref p, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reparseTags(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡparent, slice<ж<ast.Node>> jsDoc) => parser_package.reparseTags⁔(Ꮡp, Ꮡparent, jsDoc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reparseUnhosted(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡtag, ж<ast.Node> Ꮡparent, ж<ast.Node> ᏑjsDoc) => parser_package.reparseUnhosted⁔(Ꮡp, Ꮡtag, Ꮡparent, ᏑjsDoc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> reparseJSDocSignature(this ж<Parser> Ꮡp, ж<ast.Node> ᏑjsSignature, ж<ast.Node> Ꮡfun, ж<ast.Node> ᏑjsDoc, ж<ast.Node> Ꮡtag, ж<ast.ModifierList> Ꮡmodifiers) => parser_package.reparseJSDocSignature⁔(Ꮡp, ᏑjsSignature, Ꮡfun, ᏑjsDoc, Ꮡtag, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> reparseJSDocTypeLiteral(this ж<Parser> Ꮡp, ж<astꓸTypeNode> Ꮡt) => parser_package.reparseJSDocTypeLiteral⁔(Ꮡp, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reparseJSDocComment(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡnode, ж<ast.Node> Ꮡtag) => parser_package.reparseJSDocComment⁔(Ꮡp, Ꮡnode, Ꮡtag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> gatherTypeParameters(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡj, bool typedefOrCallback) => parser_package.gatherTypeParameters⁔(Ꮡp, Ꮡj, typedefOrCallback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reparseHosted(this ж<Parser> Ꮡp, ж<ast.Node> Ꮡtag, ж<ast.Node> Ꮡparent, ж<ast.Node> ᏑjsDoc) => parser_package.reparseHosted⁔(Ꮡp, Ꮡtag, Ꮡparent, ᏑjsDoc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> makeQuestionIfOptional(this ref Parser p, ж<ast.JSDocParameterOrPropertyTag> Ꮡparameter) => parser_package.makeQuestionIfOptional⁔(ref p, Ꮡparameter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> makeNewCast(this ref Parser p, ж<astꓸTypeNode> Ꮡt, ж<ast.Node> Ꮡe, bool isAssertion) => parser_package.makeNewCast⁔(ref p, Ꮡt, Ꮡe, isAssertion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> createExportModifier(this ref Parser p, ж<ast.Node> ᏑlocationNode) => parser_package.createExportModifier⁔(ref p, ᏑlocationNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getInnermostNameOfJSDocNamespace(this ref Parser p, ж<ast.Node> ᏑfullName) => parser_package.getInnermostNameOfJSDocNamespace⁔(ref p, ᏑfullName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> wrapInJSDocNamespace(this ж<Parser> Ꮡp, ж<ast.Node> ᏑfullName, ж<ast.Node> Ꮡstatement, bool nested) => parser_package.wrapInJSDocNamespace⁔(Ꮡp, ᏑfullName, Ꮡstatement, nested);
}
// </MethodForwarders>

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
global using astꓸBindingElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸBindingName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸClassElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDeclarationName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸDotDotDotToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸEntityName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸEnumMemberList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExclamationToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸFunctionBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸHeritageClauseElement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸHeritageClauseElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸHeritageClauseList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸIdentifierNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportPhaseModifierSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸImportSpecifierList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸKeywordExpressionSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸKeywordTypeSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸMemberName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModifier = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleExportName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleReference = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNamedExportBindings = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNamedImportBindings = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸNodeBody = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸPropertyName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸQuestionToken = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸSignatureDeclaration = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatement = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStatementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using astꓸTypeElementList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸTypeLiteralNodeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeParameterDeclarationNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTypeParameterList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
global using astꓸVariableDeclarationListNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸVariableDeclarationNodeList = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using iter = go.iter_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package;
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
[assembly: GoTypeAlias("GetSymbolAccessibilityDiagnostic", "System.Func<go.github.com.microsoft.TypeScript.tsc.@internal.printer_package.SymbolAccessibilityResult, go.ж<go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package.SymbolAccessibilityDiagnostic>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<SymbolTrackerImpl, go.github.com.microsoft.TypeScript.tsc.@internal.nodebuilder_package.SymbolTracker>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(DeclarationTransformer))]
[assembly: GoFieldAccess(typeof(SymbolAccessibilityDiagnostic))]
[assembly: GoFieldAccess(typeof(SymbolTrackerImpl))]
[assembly: GoFieldAccess(typeof(SymbolTrackerSharedState))]
[assembly: GoFieldAccess(typeof(astꓸBindingElementList))]
[assembly: GoFieldAccess(typeof(astꓸClassElementList))]
[assembly: GoFieldAccess(typeof(astꓸDeclarationName))]
[assembly: GoFieldAccess(typeof(astꓸElementList))]
[assembly: GoFieldAccess(typeof(astꓸEnumMemberList))]
[assembly: GoFieldAccess(typeof(astꓸExpression))]
[assembly: GoFieldAccess(typeof(astꓸHeritageClauseElementList))]
[assembly: GoFieldAccess(typeof(astꓸHeritageClauseList))]
[assembly: GoFieldAccess(typeof(astꓸMemberName))]
[assembly: GoFieldAccess(typeof(astꓸModuleReference))]
[assembly: GoFieldAccess(typeof(astꓸNamedImportBindings))]
[assembly: GoFieldAccess(typeof(astꓸNodeBody))]
[assembly: GoFieldAccess(typeof(astꓸParameterList))]
[assembly: GoFieldAccess(typeof(astꓸStatementList))]
[assembly: GoFieldAccess(typeof(astꓸTokenNode))]
[assembly: GoFieldAccess(typeof(astꓸVariableDeclarationListNode))]
[assembly: GoFieldAccess(typeof(astꓸVariableDeclarationNodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ArrowFunction))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BinaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.BindingElement))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ClassDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ClassExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ClassLikeBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.DeclarationBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportAssignment))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ExportDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FileReference))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FunctionLikeBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.GetAccessorDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.HeritageClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ImportClause))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.JSDoc))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.LiteralTypeNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.LocalsContainerBase))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.ModifierList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeVisitor))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.QualifiedName))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.SetAccessorDeclaration))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.SourceFile))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Symbol))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.TypeQueryNode))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.VariableDeclarationList))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/declarations/diagnostics.go", "diagnostics.cs", "ABIkgoKCgpQABxCCgoKClIIABxCCgoKClIKClO6CgoKUlKaCgpSmgoKCgpS4ooLMgt4ABhCigsyC3gAGEKKCgoKCgoKCgpSCgoKEgoSEgpSClLqm3IKGhIK6goLchoLMgoLuuKKCAAQShoLMggAFEN6mooaCzN6C3gAIFKKW3t7egsyCAAUQ/u7YopQABhIABRAABRDegsyCAAUQAAcQ7gAGENiklKSkpKSkgoKClMampqbYgpSkpKSkpKSkpKSkpKTIgpSkpKSkpKSkpKSkpKSkpKSkpMiCpoKmgoKClIKUgpSClKaCkoKmgoKClIKClKaigoKCgoKUgoKUgpSmooKCpqKCgqaigoKCpoKmooKCpoKmgqaCgpSClKaygoKClKaCgpSUgoKUgoKUgpSCgoKmgoKClIKClIKClIKCgqaSgoKUgpSClJSkpKSkpKSkpKQ=", "19-29:1;33-44:1;48-61:1;155-179:1;181-183:2;186-199:3;203-217:4;684-700:1;702-735:2", "", "25=GetNameOfDeclaration/1/1/3;171=GetNameOfDeclaration/1/1/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/declarations/supplementalreferences.go", "supplementalreferences.cs", "ABAmogAHEKKCgpSCgpQADhimgg==", "", "", "20=SupplementalSourceFiles/1/1/2;39=NewTextRange/1/1/1,GetCurrentDirectory/1/1/6,UseCaseSensitiveFileNames/1/1/7,GetRelativePathFromFile/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/declarations/tracker.go", "tracker.cs", "ABc2gqiCqIKCgtqCgoLagoKC2KKClKKClKaCgoKUuqKClIKUgpSCyoKCgoK07IKCgsqygoKCgoKCgsyCgoKCgpKUuoKCgsiCgpSmgoKClKaCgpSClIKClJSoooKagoKUgqaChIKCvISCgoKCgpSCtKSmpqIADh6CpoKC", "72-77:1;118-118:1;119-119:2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/declarations/transform.go", "transform.cs", "ADVqgoKCgqYAJ1aigoKEAAgSooKUgoKCgoKUyIKCgoKCgoKmgqaCprCCgpSCgpSCgpaCgqaClIiCgICAgIKCkIKAgICAgoKQlIKAgICAgoKQpoKUpoCAgICAgoKAgJSQgICSprKClKaiggAMHKKClJQAAh4AAiymyIKmsoKCpoKCgoKCgoKCgoKCgoKCgoKCgsKCgqaikoKmooKUpoKmooKClIKCgoKUprKCgoKCgoKUkpKCgoKCgoKCgoLIgoKCgoKmgoKCgoKCpqKmAAMegoKmgpSClJSCgoKqgoKCgpSCgoKCgpSClIKCgoKUgriUgpSClLimpIKClIKmgoKmgoKUhIKClIKqgqYACBTupqSCgpTupqSCgpTuprKCgpSCgqSUgqaigoK4soKUgoKUgoaigpKChJKmstyCpoKmgqaCgqaCpJSUtLS0tLS0tLS0tLS0tLS0tLS0tLSCtILEtIKCgti0tLS0tLS0tLaCpoKmooKCpJKCgoKClKakgoKUlAAOFqKCgpaClIKUAAoOooKUABMaogAQEqIADRCigoKCgoKClAAHEqKCpqKClKaiggAKEqaigpSCloIADhKCgoKUgoKUgqamooKEwoSYgoKCgpTEABEaooKCgoKUgpSmgpSClKaigpSSlIKUAAoQooKClAALEKIADRCigpQADhCCpqKCloKClAAQFKKCpgAUGKKClAAWGKKCgoKCpoKCgoKCgqaEgoKUAAoSlKakAA4WogANEKKClIKCAAkQAAkQgqaisoKClAAUGKKygoKUABcesoKUlIKUhAAQEqSChKTIooKCgoKClIKElqamgoKEhJSmgqbCgpSCgoKCqIKCgoKClIKEgoKChIKClIKChIKCqLyCgoKCxIKUgoKCgsSU0oSCpqKCgoKUggAPGAAODrKWpIKmAA4SooKClKbCgoKUgpSCgoSGqIKAgoKClIaSgoKCqqKCgpqClIKCgoKUAA0QgoKUgoKUgtKUqoKCgpQADxCUgoKClIKClIKChPKClMiChIK8goKCgoKCxJTkpIKCgoaCgoKCgoLkxPiCvIKCgoKCgsSU5PSCgqaigpaCgoKUlIKClIIADhKigoKmrLKCgoKCkoKmgoKUgoKUAAcSooKUgqaEpqKClIKClIKClIKmgqyihKaEqoKGgoKUooKouIKSgoKCgraUgoKUgpKCpKaCgpSClKaipoKCqLKEpIKUgpSCgoKCgpSUgq6ClIKCgoKCpoKCpoKCgoKklIKUtLS0tLS0traCgoKCpqKCAA8SogASFKKSpAAVGriCgoKCgoKUlIKCgoKCgoKCnIKC1LiigoKUAAkShISCgoKCAAkSAAoUgoKUgoamgoKUgoKssoKCgoKCgpSSggALDoKWpqqChtYACBKCgpSCgoKCgpSmsoKCkKSSkpSCloKCppSUgpKCgpSCkv4ACQyCgsT4ABMWgqaClJQADxoADBSygoKCgoKUgpSClIKUgoKCgpSahIKCuoKCxIKClIKUgpSClP6ClMSmgoKUgoKUgoKUgqqygoSCgoKmgoKCgqaClKaigoKClIKClAAKEKaigoKCgqaCpoKCgoKCgoKUpoKmgoKClJSUlIKCgoKClLSCgpSmstqCqJSGtoKUgoKUxIKCgrQACgzGpLKCAAkKooKChIKClILGgoKUpqKCgoKUgoKClIKUpqKilIKClIKSgoKCgsiCku6CgpSmoqKUgoKUpqKCgrSCkoKUpgAOEoKmooKCgpTEpqKUpKSClAAIBMiikpSEggAOEIKigoK4soQAChCCgpaCgpSEgpQAERqEgpKUgpQAERysgoKCAAgKABEcgoK0AAoSpqKmooKygqaiAAoOgqaCgoKmogAMCIKmoqaisoKmogAKCIKmooS0gqKEhIKEpqaipqKClIKCgoKCpqaygoKSlIKSgoKC2JSmsoKCkpS0goKC2IKCgtiUprKUgoKmgoKmgoKmgqaCpoKmgqaCgqaigoKmlIiCpoKmlIKChJSEpoKkhIKCpoKUgtbSgoKCgoKkgoKSpgASGIIACAqmhIKC5oKUooKCpsKClIKmgpSClJSCgoKmgqSylIKC4oKCggAIBJKmlIKClIKoooKklKiCgoKmgoCCgoKChICAgICCgoKClJSQgoKCgoKUlIIACg6CtqailIKkgqSCyKKCpIKU", "117-131:1;160-162:1;176-178:2;179-181:3;184-186:4;195-199:5;311-311:1;345-349:1;566-570:1;743-747:1;1268-1273:1;1381-1384:1;1470-1475:2;1511-1516:3;1579-1582:1;1714-1714:1;1961-1963:1;1993-1993:1;2019-2025:2;2184-2186:1;2275-2317:1;2542-2544:1;2826-2828:1;2941-2949:1", "", "514=GetCurrentDirectory/1/1/5,UseCaseSensitiveFileNames/1/1/6;523=NewTextRange/1/1/1;540=NewTextRange/1/1/1;557=NewTextRange/1/1/1;832=Visitor/1/2/3,Invoke/1/2/3,Visitor/2/2/4,Invoke/2/2/4;852=IsExpressionWithTypeArguments/1/1/1,Expression/1/1/1;860=Visitor/1/1/3,Factory/2/2/3,NewNodeList/1/1/3,VisitNodes/1/1/3;877=Factory/2/2/3,AsLiteralTypeNode/1/2/4,AsNode/1/1/5,AsLiteralTypeNode/2/2/5,rewriteModuleSpecifier/1/1/5,UpdateLiteralTypeNode/1/1/3,Visitor/1/1/9,VisitNodes/1/1/9;900=AsNode/1/2/2,ensureModifiers/1/1/2,Visitor/1/2/3,VisitNodes/1/1/3,AsNode/2/2/4,updateParamList/1/1/4,Visitor/2/2/5,Invoke/1/1/5;920=Visitor/1/2/2,VisitNodes/1/1/2,AsNode/1/1/3,updateParamList/1/1/3,Visitor/2/2/4,Invoke/1/1/4;973=Modifiers/1/1/2,Name/1/1/3;997=Name/1/1/2,VisitNode/1/1/2,AsNode/1/2/4,ensureType/1/1/4,AsNode/2/2/5,ensureNoInitializer/1/1/5;1052=Factory/2/4/2,Factory/3/4/5,Factory/4/4/5,NewNodeList/1/1/5,NewNamedImports/1/1/5,NewImportClause/1/1/2;1107=Name/1/1/1,AsNode/1/1/3,ensureType/1/1/3;1125=AsNode/1/2/2,ensureModifiers/1/1/2,AsNode/2/2/3,updateParamList/1/1/3;1140=AsNode/1/3/2,ensureTypeParams/1/1/2,AsNode/2/3/3,updateParamList/1/1/3,AsNode/3/3/4,ensureType/1/1/4;1160=AsNode/1/3/2,ensureModifiers/1/1/2,Name/1/1/3,AsNode/2/3/5,ensureType/1/1/5,AsNode/3/3/6,ensureNoInitializer/1/1/6;1189=AsNode/1/3/2,ensureModifiers/1/1/2,Name/1/1/3,AsNode/2/3/5,ensureType/1/1/5,AsNode/3/3/6,ensureNoInitializer/1/1/6;1213=AsNode/1/3/2,ensureModifiers/1/1/2,Name/1/1/3,AsNode/2/3/5,EmitContext/1/1/5,AsNode/3/3/5,ParseNode/1/1/5,GetEffectiveDeclarationFlags/1/1/5,updateAccessorParamList/1/1/5;1240=AsNode/1/4/2,ensureModifiers/1/1/2,Name/1/1/3,AsNode/2/4/5,EmitContext/1/1/5,AsNode/3/4/5,ParseNode/1/1/5,GetEffectiveDeclarationFlags/1/1/5,updateAccessorParamList/1/1/5,AsNode/4/4/6,ensureType/1/1/6;1287=Factory/2/2/3,NewIdentifier/1/1/3;1306=AsNode/1/2/2,ensureModifiers/1/1/2,AsNode/2/2/4,updateParamList/1/1/4;1324=AsNode/1/3/2,ensureTypeParams/1/1/2,AsNode/2/3/3,updateParamList/1/1/3,AsNode/3/3/4,ensureType/1/1/4;1346=ensureModifiers/1/1/1,Name/1/1/2;1356=ensureModifiers/1/1/1,Name/1/1/2;1381=AsNode/1/4/2,ensureModifiers/1/1/2,Name/1/1/3,AsNode/2/4/5,ensureTypeParams/1/1/5,AsNode/3/4/6,updateParamList/1/1/6,AsNode/4/4/7,ensureType/1/1/7;1413=AsNode/1/4/2,ensureModifiers/1/1/2,Name/1/1/4,AsNode/2/4/6,ensureTypeParams/1/1/6,AsNode/3/4/7,updateParamList/1/1/7,AsNode/4/4/8,ensureType/1/1/8;1450=AsExportDeclaration/1/3/1,Modifiers/1/1/2,IsTypeOnly/1/1/3,AsExportDeclaration/2/3/4,ModuleSpecifier/1/1/5,rewriteModuleSpecifier/1/1/5,AsExportDeclaration/3/3/6;1600=ensureTypeParams/1/1/4,updateParamList/1/1/5,ensureType/1/1/6,Visitor/1/1/7,VisitNode/1/1/7;1616=Factory/2/4/2,Factory/3/4/2,Factory/4/4/2,Visitor/1/1/2,VisitNode/1/1/2,NewVariableDeclaration/1/1/2,NewNodeList/1/1/2,NewVariableDeclarationList/1/1/2;1644=Factory/2/4/3,Factory/3/4/3,Factory/4/4/3,NewExportSpecifier/1/1/3,NewNodeList/1/1/3,NewNamedExports/1/1/3;1720=Factory/2/4/1,NewModifierList/1/1/1,Factory/3/4/5,Factory/4/4/5,NewNodeList/1/1/5,NewModuleBlock/1/1/5;1759=AsClassDeclaration/1/5/1,Factory/2/2/2,NewModifierList/1/1/2,AsClassDeclaration/2/5/3,Name/1/1/3,AsClassDeclaration/3/5/4,AsClassDeclaration/4/5/5,AsClassDeclaration/5/5/6;1921=Factory/2/4/1,NewModifierList/1/1/1,Factory/3/4/5,Factory/4/4/5,NewNodeList/1/1/5,NewModuleBlock/1/1/5;2187=AsNode/1/1/2,ensureModifiers/1/1/2,Name/1/1/3,Visitor/1/2/4,VisitNodes/1/1/4,Visitor/2/2/5,Invoke/1/1/5;2206=AsNode/1/1/2,ensureModifiers/1/1/2,Name/1/1/3,Visitor/1/3/4,VisitNodes/1/3/4,Visitor/2/3/5,VisitNodes/2/3/5,Visitor/3/3/6,VisitNodes/3/3/6;2233=AsNode/1/4/2,ensureModifiers/1/1/2,Name/1/1/4,AsNode/2/4/5,ensureTypeParams/1/1/5,AsNode/3/4/6,updateParamList/1/1/6,AsNode/4/4/7,ensureType/1/1/7;2298=Name/1/1/4;2314=Name/1/1/4;2324=Name/1/1/4;2368=ensureModifiers/1/1/1,Name/1/1/2,QuestionToken/1/1/3,ensureType/1/1/4,ensureNoInitializer/1/1/5;2397=EmitContext/1/1/1;2459=Name/1/1/3;2467=EmitContext/1/1/3,Expression/1/1/3,AsNode/1/1/3,CreateTypeOfExpression/1/1/3;2484=Factory/2/3/2,Factory/3/3/2,NewNodeList/1/1/2,NewVariableDeclarationList/1/1/2;2492=AsHeritageClause/1/2/1,AsHeritageClause/2/2/2,Factory/2/3/3,Factory/3/3/4,AsExpressionWithTypeArguments/1/2/5,Visitor/1/1/7,AsExpressionWithTypeArguments/2/2/7,VisitNodes/1/1/7,UpdateExpressionWithTypeArguments/1/1/4,NewNodeList/1/1/3;2521=Factory/2/2/2,Name/1/1/5,UpdateClassDeclaration/1/1/2;2537=Name/1/1/3,Visitor/1/1/5,VisitNodes/1/1/5;2605=ensureType/1/1/4;2677=ensureModifiers/1/1/1,Name/1/1/2,ensureType/1/1/4;2754=AsNode/1/1/2,ensureModifiers/1/1/2,Name/1/1/3,Factory/2/2/4,MapNonNil/1/1/4,NewNodeList/1/1/4;2766=Name/1/1/2,IsComputedPropertyName/1/1/2;2790=Factory/2/2/2,String/1/1/2,NewNumericLiteral/1/1/2;2940=Name/1/1/4,VisitNode/1/1/4,AsNode/1/2/6,ensureType/1/1/6,AsNode/2/2/7,ensureNoInitializer/1/1/7;3012=Modifiers/1/1/2,Name/1/1/4,Factory/2/2/5,AsExternalModuleReference/1/1/5,AsNode/1/1/5,rewriteModuleSpecifier/1/1/5,UpdateExternalModuleReference/1/1/5;3042=Modifiers/1/1/2,AsNode/1/1/4,rewriteModuleSpecifier/1/1/4;3065=Modifiers/1/1/2,Factory/2/2/3,AsImportClause/1/1/4,UpdateImportClause/1/1/3,AsNode/1/1/9,rewriteModuleSpecifier/1/1/9;3092=Modifiers/1/1/2,Factory/2/2/3,AsImportClause/1/1/4,UpdateImportClause/1/1/3,AsNode/1/1/9,rewriteModuleSpecifier/1/1/9;3110=AsImportClause/1/1/1,Elements/1/1/1;3116=AsImportClause/1/1/1,AsNamedImports/1/1/1,Factory/2/2/2,NewNodeList/1/1/2;3125=Modifiers/1/1/2,Factory/2/2/3,AsImportClause/1/1/4,UpdateImportClause/1/1/3,AsNode/1/1/9,rewriteModuleSpecifier/1/1/9;3149=Modifiers/1/1/2,AsNode/1/1/4,rewriteModuleSpecifier/1/1/4;3184=Visitor/1/2/2,Invoke/1/2/2,Visitor/2/2/4,Invoke/2/2/4;3208=Visitor/1/1/1,Invoke/1/1/1,Factory/3/4/2,Factory/4/4/2,NewKeywordExpression/1/1/2,NewLiteralTypeNode/1/1/2;3245=Visitor/1/1/1,Invoke/1/1/1,Factory/3/3/2,NewKeywordTypeNode/1/1/2;3482=Factory/1/4/1,Factory/2/4/3,Factory/3/4/4,Factory/4/4/5,AsNode/1/1/5,ensureType/1/1/5,NewVariableDeclaration/1/1/5,NewNodeList/1/1/4,NewVariableDeclarationList/1/1/3,NewVariableStatement/1/1/1;3502=Factory/3/3/2,NewExportSpecifier/1/1/2;3656=Factory/2/3/5,Factory/3/3/5,NewNodeList/1/1/5,NewModuleBlock/1/1/5", "", "370:81,371:9,1699:107,1700:25,1956:99,1957:9,2427:87,2428:9,2655:92,2656:9,3478:88,3479:9")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/transformers/declarations/util.go", "util.cs", "AAkSgqailqakpoIAAjSCgoKmprKCAAEQpqykpKaigpiClISCgqaUuIIAAhiCgpSmgoKGlIKUpqKClKaCqoKClKqCAAASpoKmooKU", "159-161:1", "", "29=IsPropertyDeclaration/1/1/1,IsPropertySignatureDeclaration/1/1/2,IsBindingElement/1/1/3,IsSetAccessorDeclaration/1/1/4,IsGetAccessorDeclaration/1/1/5,IsConstructSignatureDeclaration/1/1/6,IsCallSignatureDeclaration/1/1/7,IsMethodDeclaration/1/1/8,IsMethodSignatureDeclaration/1/1/9,IsFunctionDeclaration/1/1/10,IsParameterDeclaration/1/1/11,IsTypeParameterDeclaration/1/1/12,IsExpressionWithTypeArguments/1/1/13,IsImportEqualsDeclaration/1/1/14,IsTypeAliasDeclaration/1/1/15,IsJSTypeAliasDeclaration/1/1/16,IsConstructorDeclaration/1/1/17,IsIndexSignatureDeclaration/1/1/18,IsPropertyAccessExpression/1/1/19,IsElementAccessExpression/1/1/20,IsBinaryExpression/1/1/21,IsCallExpression/1/1/22;85=IsTypeAliasDeclaration/1/1/1,IsJSTypeAliasDeclaration/1/1/2,IsModuleDeclaration/1/1/3,IsClassDeclaration/1/1/4,IsInterfaceDeclaration/1/1/5,IsFunctionLike/1/1/6,IsIndexSignatureDeclaration/1/1/7,IsMappedTypeNode/1/1/8,IsVariableDeclaration/1/1/9")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using static go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using iter = go.iter_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using ꓸꓸꓸжastꓸNode = variadic<ж<go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node>>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("declarations", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/transformers/declarations")]
public static partial class declarations_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct thisPropertyAssignmentKey {}
    public partial interface DeclarationEmitHost {}
    public partial interface OutputPaths {}
    [GoBoxViews] public partial struct DeclarationTransformer {}
    public partial struct ReferencedFilePair {}
    public partial struct SupplementalReferencesTransformer {}
    public partial struct SymbolAccessibilityDiagnostic {}
    public partial struct SymbolTrackerImpl {}
    public partial struct SymbolTrackerSharedState {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸchecker() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.checker_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjsnum() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.jsnum_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸmodulespecifiers() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.modulespecifiers_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸnodebuilder() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.nodebuilder_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸprinter() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformers() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(declarations_package.DeclarationTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class declarationsᴛDeclarationTransformer;
[GoMethodHost(typeof(declarations_package.SupplementalReferencesTransformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class declarationsᴛSupplementalReferencesTransformer;
[GoMethodHost(typeof(declarations_package.SymbolTrackerImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class declarationsᴛSymbolTrackerImpl;
[GoMethodHost(typeof(declarations_package.SymbolTrackerSharedState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class declarationsᴛSymbolTrackerSharedState;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class declarationsᴛDeclarationTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetDiagnostics(this ref DeclarationTransformer tx) => declarations_package.GetDiagnostics⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldStripInternal(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.shouldStripInternal⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isInternalDeclaration(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, ж<ast.SourceFile> ᏑsourceFile) => declarations_package.isInternalDeclaration⁔(ref tx, Ꮡnode, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static iter.Seq<ast.CommentRange> getLeadingCommentRangesOfNode(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, ж<ast.SourceFile> ᏑsourceFile) => declarations_package.getLeadingCommentRangesOfNode⁔(ref tx, Ꮡnode, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visit(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => declarations_package.visit⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> visitSourceFile(this ж<DeclarationTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) => declarations_package.visitSourceFile⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void collectFileReferences(this ref DeclarationTransformer tx, ж<ast.SourceFile> ᏑsourceFile) => declarations_package.collectFileReferences⁔(ref tx, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatementList> appendCjsExports(this ref DeclarationTransformer tx, ж<astꓸStatementList> ᏑcombinedStatements) => declarations_package.appendCjsExports⁔(ref tx, ᏑcombinedStatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformSourceFile(this ж<DeclarationTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) => declarations_package.transformSourceFile⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStatementList> transformAndReplaceLatePaintedStatements(this ж<DeclarationTransformer> Ꮡtx, ж<astꓸStatementList> Ꮡstatements) => declarations_package.transformAndReplaceLatePaintedStatements⁔(Ꮡtx, Ꮡstatements);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.FileReference>> /*results*/ getReferencedFiles(this ref DeclarationTransformer tx, @string outputFilePath) => declarations_package.getReferencedFiles⁔(ref tx, outputFilePath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.FileReference>> /*result*/ getLibReferences(this ref DeclarationTransformer tx) => declarations_package.getLibReferences⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.FileReference>> /*result*/ getTypeReferences(this ref DeclarationTransformer tx) => declarations_package.getTypeReferences⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool, Action) setupDiagnosticContext(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) => declarations_package.setupDiagnosticContext⁔(Ꮡtx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitDeclarationSubtree(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) => declarations_package.visitDeclarationSubtree⁔(Ꮡtx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkName(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.checkName⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformMappedTypeNode(this ref DeclarationTransformer tx, ж<ast.MappedTypeNode> Ꮡinput) => declarations_package.transformMappedTypeNode⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformHeritageClause(this ref DeclarationTransformer tx, ж<ast.HeritageClause> Ꮡclause) => declarations_package.transformHeritageClause⁔(ref tx, Ꮡclause);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformImportTypeNode(this ref DeclarationTransformer tx, ж<ast.ImportTypeNode> Ꮡinput) => declarations_package.transformImportTypeNode⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformConstructorTypeNode(this ref DeclarationTransformer tx, ж<ast.ConstructorTypeNode> Ꮡinput) => declarations_package.transformConstructorTypeNode⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformFunctionTypeNode(this ref DeclarationTransformer tx, ж<ast.FunctionTypeNode> Ꮡinput) => declarations_package.transformFunctionTypeNode⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformConditionalTypeNode(this ref DeclarationTransformer tx, ж<ast.ConditionalTypeNode> Ꮡinput) => declarations_package.transformConditionalTypeNode⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformTypeReference(this ref DeclarationTransformer tx, ж<ast.TypeReferenceNode> Ꮡinput) => declarations_package.transformTypeReference⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformExpressionWithTypeArguments(this ref DeclarationTransformer tx, ж<ast.ExpressionWithTypeArguments> Ꮡinput) => declarations_package.transformExpressionWithTypeArguments⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformTypeParameterDeclaration(this ref DeclarationTransformer tx, ж<ast.TypeParameterDeclaration> Ꮡinput) => declarations_package.transformTypeParameterDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformVariableDeclaration(this ref DeclarationTransformer tx, ж<ast.VariableDeclaration> Ꮡinput) => declarations_package.transformVariableDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformCjsRequireVariableDeclaration(this ref DeclarationTransformer tx, ж<ast.VariableDeclaration> Ꮡinput) => declarations_package.transformCjsRequireVariableDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> recreateBindingPattern(this ref DeclarationTransformer tx, ж<ast.BindingPattern> Ꮡinput) => declarations_package.recreateBindingPattern⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> recreateBindingElement(this ref DeclarationTransformer tx, ж<ast.BindingElement> Ꮡe) => declarations_package.recreateBindingElement⁔(ref tx, Ꮡe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformIndexSignatureDeclaration(this ref DeclarationTransformer tx, ж<ast.IndexSignatureDeclaration> Ꮡinput) => declarations_package.transformIndexSignatureDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformCallSignatureDeclaration(this ref DeclarationTransformer tx, ж<ast.CallSignatureDeclaration> Ꮡinput) => declarations_package.transformCallSignatureDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformPropertySignatureDeclaration(this ref DeclarationTransformer tx, ж<ast.PropertySignatureDeclaration> Ꮡinput) => declarations_package.transformPropertySignatureDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformPropertyDeclaration(this ref DeclarationTransformer tx, ж<ast.PropertyDeclaration> Ꮡinput) => declarations_package.transformPropertyDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformSetAccessorDeclaration(this ref DeclarationTransformer tx, ж<ast.SetAccessorDeclaration> Ꮡinput) => declarations_package.transformSetAccessorDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformGetAccesorDeclaration(this ref DeclarationTransformer tx, ж<ast.GetAccessorDeclaration> Ꮡinput) => declarations_package.transformGetAccesorDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸParameterList> updateAccessorParamList(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡinput, bool isPrivate) => declarations_package.updateAccessorParamList⁔(ref tx, Ꮡinput, isPrivate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformConstructorDeclaration(this ref DeclarationTransformer tx, ж<ast.ConstructorDeclaration> Ꮡinput) => declarations_package.transformConstructorDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformConstructSignatureDeclaration(this ref DeclarationTransformer tx, ж<ast.ConstructSignatureDeclaration> Ꮡinput) => declarations_package.transformConstructSignatureDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> omitPrivateMethodType(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡinput) => declarations_package.omitPrivateMethodType⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformMethodSignatureDeclaration(this ref DeclarationTransformer tx, ж<ast.MethodSignatureDeclaration> Ꮡinput) => declarations_package.transformMethodSignatureDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformMethodDeclaration(this ref DeclarationTransformer tx, ж<ast.MethodDeclaration> Ꮡinput) => declarations_package.transformMethodDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitDeclarationStatements(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) => declarations_package.visitDeclarationStatements⁔(Ꮡtx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> tryGetNameOfAssignedExpression(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡunwrapped) => declarations_package.tryGetNameOfAssignedExpression⁔(ref tx, Ꮡunwrapped);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getNameOfExportedAssignedExpression(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡunwrapped, bool isExportEquals) => declarations_package.getNameOfExportedAssignedExpression⁔(ref tx, Ꮡunwrapped, isExportEquals);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformExportAssignment(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput, ж<ast.Node> Ꮡassignment, ж<ast.Node> Ꮡexpression, bool isExportEquals) => declarations_package.transformExportAssignment⁔(Ꮡtx, Ꮡinput, Ꮡassignment, Ꮡexpression, isExportEquals);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformFunctionLikeToDeclaration(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡunwrapped, ж<ast.Node> ᏑfuncName, ж<ast.ModifierList> Ꮡmods, ж<ast.Node> ᏑfullSignatureType) => declarations_package.transformFunctionLikeToDeclaration⁔(ref tx, Ꮡunwrapped, ᏑfuncName, Ꮡmods, ᏑfullSignatureType);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformBinaryExpressionToExportDeclaration(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡinput, ж<ast.Node> Ꮡname) => declarations_package.transformBinaryExpressionToExportDeclaration⁔(ref tx, Ꮡinput, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformCommonJSExport(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput, ж<ast.Node> Ꮡname) => declarations_package.transformCommonJSExport⁔(Ꮡtx, Ꮡinput, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformCommonJSExportWorker(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput, ж<ast.Node> Ꮡname) => declarations_package.transformCommonJSExportWorker⁔(Ꮡtx, Ꮡinput, Ꮡname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> wrapInCJSExportNamespace(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡcontent) => declarations_package.wrapInCJSExportNamespace⁔(ref tx, Ꮡcontent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformClassExpressionToDeclaration(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> ᏑclassExpr, ж<ast.Node> ᏑclassName, ж<ast.ModifierList> Ꮡmodifiers) => declarations_package.transformClassExpressionToDeclaration⁔(Ꮡtx, ᏑclassExpr, ᏑclassName, Ꮡmodifiers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> rewriteModuleSpecifier(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡparent, ж<ast.Node> Ꮡinput) => declarations_package.rewriteModuleSpecifier⁔(ref tx, Ꮡparent, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void preserveJsDoc(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡupdated, ж<ast.Node> Ꮡoriginal) => declarations_package.preserveJsDoc⁔(ref tx, Ꮡupdated, Ꮡoriginal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void preservePartialJsDoc(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡupdated, ж<ast.Node> Ꮡoriginal) => declarations_package.preservePartialJsDoc⁔(ref tx, Ꮡupdated, Ꮡoriginal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void removeAllComments(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.removeAllComments⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> ensureType(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, bool ignorePrivate) => declarations_package.ensureType⁔(ref tx, Ꮡnode, ignorePrivate);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool shouldPrintWithInitializer(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.shouldPrintWithInitializer⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void checkEntityNameVisibility(this ref DeclarationTransformer tx, ж<ast.Node> ᏑentityName, ж<ast.Node> ᏑenclosingDeclaration) => declarations_package.checkEntityNameVisibility⁔(ref tx, ᏑentityName, ᏑenclosingDeclaration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformTopLevelDeclaration(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) => declarations_package.transformTopLevelDeclaration⁔(Ꮡtx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformTypeAliasDeclaration(this ref DeclarationTransformer tx, ж<ast.TypeAliasDeclaration> Ꮡinput) => declarations_package.transformTypeAliasDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformInterfaceDeclaration(this ref DeclarationTransformer tx, ж<ast.InterfaceDeclaration> Ꮡinput) => declarations_package.transformInterfaceDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformFunctionDeclaration(this ref DeclarationTransformer tx, ж<ast.FunctionDeclaration> Ꮡinput) => declarations_package.transformFunctionDeclaration⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformModuleDeclaration(this ж<DeclarationTransformer> Ꮡtx, ж<ast.ModuleDeclaration> Ꮡinput) => declarations_package.transformModuleDeclaration⁔(Ꮡtx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> stripExportModifiers(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡstatement) => declarations_package.stripExportModifiers⁔(ref tx, Ꮡstatement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.NodeList> buildClassMembers(this ref DeclarationTransformer tx, ж<ast.Node> ᏑclassNode, params ꓸꓸꓸжastꓸNode extraMembersʗp) => declarations_package.buildClassMembers⁔(ref tx, ᏑclassNode, extraMembersʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformClassDeclaration(this ж<DeclarationTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡinput) => declarations_package.transformClassDeclaration⁔(Ꮡtx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitThisPropertyAssignments(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) => declarations_package.visitThisPropertyAssignments⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> collectThisPropertyAssignments(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> ᏑclassNode) => declarations_package.collectThisPropertyAssignments⁔(Ꮡtx, ᏑclassNode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Node>> walkBindingPattern(this ref DeclarationTransformer tx, ж<ast.BindingPattern> Ꮡpattern, ж<ast.Node> Ꮡparam) => declarations_package.walkBindingPattern⁔(ref tx, Ꮡpattern, Ꮡparam);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformVariableStatement(this ref DeclarationTransformer tx, ж<ast.VariableStatement> Ꮡinput) => declarations_package.transformVariableStatement⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformEnumDeclaration(this ж<DeclarationTransformer> Ꮡtx, ж<ast.EnumDeclaration> Ꮡinput) => declarations_package.transformEnumDeclaration⁔(Ꮡtx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ModifierList> ensureModifiers(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.ensureModifiers⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.ModifierFlags ensureModifierFlags(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.ensureModifierFlags⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<astꓸTypeParameterList> ensureTypeParams(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, ж<astꓸTypeParameterList> Ꮡparams) => declarations_package.ensureTypeParams⁔(ref tx, Ꮡnode, Ꮡparams);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸParameterList> updateParamList(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, ж<astꓸParameterList> Ꮡparams) => declarations_package.updateParamList⁔(ref tx, Ꮡnode, Ꮡparams);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> ensureParameter(this ref DeclarationTransformer tx, ж<ast.ParameterDeclaration> Ꮡp) => declarations_package.ensureParameter⁔(ref tx, Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> ensureNoInitializer(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.ensureNoInitializer⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitBindingName(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.visitBindingName⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformImportEqualsDeclaration(this ref DeclarationTransformer tx, ж<ast.ImportEqualsDeclaration> Ꮡdecl) => declarations_package.transformImportEqualsDeclaration⁔(ref tx, Ꮡdecl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformImportDeclaration(this ж<DeclarationTransformer> Ꮡtx, ж<ast.ImportDeclaration> Ꮡdecl) => declarations_package.transformImportDeclaration⁔(Ꮡtx, Ꮡdecl);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformJSDocTypeExpression(this ref DeclarationTransformer tx, ж<ast.JSDocTypeExpression> Ꮡinput) => declarations_package.transformJSDocTypeExpression⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformJSDocTypeLiteral(this ref DeclarationTransformer tx, ж<ast.JSDocTypeLiteral> Ꮡinput) => declarations_package.transformJSDocTypeLiteral⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformJSDocPropertyTag(this ref DeclarationTransformer tx, ж<ast.JSDocParameterOrPropertyTag> Ꮡinput) => declarations_package.transformJSDocPropertyTag⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> transformJSDocAllType(this ref DeclarationTransformer tx, ж<ast.JSDocAllType> Ꮡinput) => declarations_package.transformJSDocAllType⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformJSDocNullableType(this ref DeclarationTransformer tx, ж<ast.JSDocNullableType> Ꮡinput) => declarations_package.transformJSDocNullableType⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformJSDocNonNullableType(this ref DeclarationTransformer tx, ж<ast.JSDocNonNullableType> Ꮡinput) => declarations_package.transformJSDocNonNullableType⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformJSDocVariadicType(this ref DeclarationTransformer tx, ж<ast.JSDocVariadicType> Ꮡinput) => declarations_package.transformJSDocVariadicType⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.Node> transformJSDocOptionalType(this ref DeclarationTransformer tx, ж<ast.JSDocOptionalType> Ꮡinput) => declarations_package.transformJSDocOptionalType⁔(ref tx, Ꮡinput);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> getNameExpressionPreferringIdentifier(this ref DeclarationTransformer tx, ж<ast.Node> ᏑnameExpr) => declarations_package.getNameExpressionPreferringIdentifier⁔(ref tx, ᏑnameExpr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> stripDeclareModifiers(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.stripDeclareModifiers⁔(ref tx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitCJSExportAssignments(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡexpression) => declarations_package.visitCJSExportAssignments⁔(Ꮡtx, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> visitNestedExpression(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡexpression) => declarations_package.visitNestedExpression⁔(Ꮡtx, Ꮡexpression);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void transformExpandoAssignment(this ж<DeclarationTransformer> Ꮡtx, ж<ast.BinaryExpression> Ꮡnode) => declarations_package.transformExpandoAssignment⁔(Ꮡtx, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.NodeId getExpandoHostId(this ref DeclarationTransformer tx, ж<astꓸDeclaration> Ꮡdeclaration) => declarations_package.getExpandoHostId⁔(ref tx, Ꮡdeclaration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void transformExpandoHost(this ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡname, ж<astꓸDeclaration> Ꮡdeclaration) => declarations_package.transformExpandoHost⁔(Ꮡtx, Ꮡname, Ꮡdeclaration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> createFullExpandoBlock(this ж<DeclarationTransformer> Ꮡtx, ast.NodeId id) => declarations_package.createFullExpandoBlock⁔(Ꮡtx, id);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string tryGetPropertyName(this ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) => declarations_package.tryGetPropertyName⁔(ref tx, Ꮡnode);
}
partial class declarationsᴛSupplementalReferencesTransformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.SourceFile> TransformSourceFile(this ref SupplementalReferencesTransformer t, ж<ast.SourceFile> ᏑsourceFile) => declarations_package.TransformSourceFile⁔(ref t, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetDiagnostics(this ref SupplementalReferencesTransformer t) => declarations_package.GetDiagnostics⁔(ref t);
}
partial class declarationsᴛSymbolTrackerImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PopErrorFallbackNode(this ref SymbolTrackerImpl s) => declarations_package.PopErrorFallbackNode⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PushErrorFallbackNode(this ref SymbolTrackerImpl s, ж<ast.Node> Ꮡnode) => declarations_package.PushErrorFallbackNode⁔(ref s, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportCyclicStructureError(this ref SymbolTrackerImpl s) => declarations_package.ReportCyclicStructureError⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportInaccessibleThisError(this ref SymbolTrackerImpl s) => declarations_package.ReportInaccessibleThisError⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportInaccessibleUniqueSymbolError(this ref SymbolTrackerImpl s) => declarations_package.ReportInaccessibleUniqueSymbolError⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool isBoundExpando(this ref SymbolTrackerImpl s, ж<ast.Node> Ꮡnode) => declarations_package.isBoundExpando⁔(ref s, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isChildOfBoundExpando(this ж<SymbolTrackerImpl> Ꮡs, ж<ast.Node> Ꮡnode) => declarations_package.isChildOfBoundExpando⁔(Ꮡs, Ꮡnode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void ReportInferenceFallback(this ж<SymbolTrackerImpl> Ꮡs, ж<ast.Node> Ꮡnode) => declarations_package.ReportInferenceFallback⁔(Ꮡs, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportLikelyUnsafeImportRequiredError(this ref SymbolTrackerImpl s, @string specifier, @string symbolName) => declarations_package.ReportLikelyUnsafeImportRequiredError⁔(ref s, specifier, symbolName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportNonSerializableProperty(this ref SymbolTrackerImpl s, @string propertyName) => declarations_package.ReportNonSerializableProperty⁔(ref s, propertyName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportNonlocalAugmentation(this ref SymbolTrackerImpl s, ж<ast.SourceFile> ᏑcontainingFile, ж<ast.Symbol> ᏑparentSymbol, ж<ast.Symbol> ᏑaugmentingSymbol) => declarations_package.ReportNonlocalAugmentation⁔(ref s, ᏑcontainingFile, ᏑparentSymbol, ᏑaugmentingSymbol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportPrivateInBaseOfClassExpression(this ref SymbolTrackerImpl s, @string propertyName) => declarations_package.ReportPrivateInBaseOfClassExpression⁔(ref s, propertyName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ReportTruncationError(this ref SymbolTrackerImpl s) => declarations_package.ReportTruncationError⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> errorFallbackNode(this ref SymbolTrackerImpl s) => declarations_package.errorFallbackNode⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Node> errorLocation(this ref SymbolTrackerImpl s) => declarations_package.errorLocation⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string errorDeclarationNameWithFallback(this ref SymbolTrackerImpl s) => declarations_package.errorDeclarationNameWithFallback⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool TrackSymbol(this ref SymbolTrackerImpl s, ж<ast.Symbol> Ꮡsymbol, ж<ast.Node> ᏑenclosingDeclaration, ast.SymbolFlags meaning) => declarations_package.TrackSymbol⁔(ref s, Ꮡsymbol, ᏑenclosingDeclaration, meaning);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool handleSymbolAccessibilityError(this ref SymbolTrackerImpl s, printer.SymbolAccessibilityResult symbolAccessibilityResult) => declarations_package.handleSymbolAccessibilityError⁔(ref s, symbolAccessibilityResult);
}
partial class declarationsᴛSymbolTrackerSharedState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addDiagnostic(this ref SymbolTrackerSharedState s, ж<ast.Diagnostic> Ꮡdiag) => declarations_package.addDiagnostic⁔(ref s, Ꮡdiag);
}
// </MethodForwarders>

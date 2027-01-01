namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using fmt = fmt_package;
using iter = iter_package;
using slices = slices_package;
using strings = strings_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using debug = go.github.com.microsoft.TypeScript.tsc.@internal.debug_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using jsnum = go.github.com.microsoft.TypeScript.tsc.@internal.jsnum_package;
using modulespecifiers = go.github.com.microsoft.TypeScript.tsc.@internal.modulespecifiers_package;
using nodebuilder = go.github.com.microsoft.TypeScript.tsc.@internal.nodebuilder_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using scanner = go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using evaluator = go.github.com.microsoft.TypeScript.tsc.@internal.evaluator_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using ꓸꓸꓸжastꓸNode = variadic<ж<go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node>>;

partial class declarations_package {

partial struct ReferencedFilePair {
    internal ж<ast.SourceFile> @file;
    internal ж<ast.FileReference> @ref;
}

partial interface OutputPaths {
    @string DeclarationFilePath();
    @string JsFilePath();
}

partial interface DeclarationEmitHost :
    modulespecifiers.ModuleSpecifierGenerationHost
{
    new @string GetCurrentDirectory();
    new bool UseCaseSensitiveFileNames();
    ж<ast.SourceFile> GetSourceFileFromReference(ж<ast.SourceFile> origin, ж<ast.FileReference> @ref);
    OutputPaths GetOutputPathsFor(ж<ast.SourceFile> @file, bool forceDtsPaths);
    bool SourceFileMayBeEmitted(ж<ast.SourceFile> @file, bool forceDtsEmit);
    ast.ModifierFlags GetEffectiveDeclarationFlags(ж<ast.Node> node, ast.ModifierFlags flags);
    printer.EmitResolver GetEmitResolver();
}

partial struct thisPropertyAssignmentKey {
    internal @string name;
    internal ж<ast.Node> node;
    internal bool isStatic;
    internal bool isPrivate;
}

internal static thisPropertyAssignmentKey getThisPropertyAssignmentKey(ж<ast.Node> name, ж<ast.Node> node, bool isStatic) {
    var isPrivate = ast.IsPrivateIdentifier(name);
    if (name != nil && !ast.IsDynamicName(name)) {
        var (nameText, ok) = ast.TryGetTextOfPropertyName(name); if (ok) {
            return new thisPropertyAssignmentKey(name: nameText, isStatic: isStatic, isPrivate: isPrivate);
        }
    }
    return new thisPropertyAssignmentKey(node: node, isStatic: isStatic, isPrivate: isPrivate);
}

partial struct DeclarationTransformer {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer Transformer;
    internal DeclarationEmitHost host;
    internal ж<core.CompilerOptions> compilerOptions;
    internal ж<SymbolTrackerImpl> tracker;
    internal ж<SymbolTrackerSharedState> state;
    internal printer.EmitResolver resolver;
    internal @string declarationFilePath;
    internal @string declarationMapPath;
    internal bool needsDeclare;
    internal bool needsScopeFixMarker;
    internal bool resultHasScopeMarker;
    internal ж<ast.Node> enclosingDeclaration;
    internal bool resultHasExternalModuleIndicator;
    internal bool suppressNewDiagnosticContexts;
    internal collections.Set<@string> witnessedCjsExports;
    internal map<ast.NodeId, ж<ast.Node>> lateStatementReplacementMap;
    internal map<ast.NodeId, ж<ast.Node>> expandoHosts;
    internal map<ast.NodeId, slice<ж<ast.Node>>> expandoMembers;
    internal map<ast.NodeId, slice<ж<ast.BinaryExpression>>> deferredExpandoAssignments;
    internal collections.Set<thisPropertyAssignmentKey> seenProperties;
    internal slice<ж<ast.Node>> thisPropertyAssignmentsCollected;
    internal slice<ReferencedFilePair> rawReferencedFiles;
    internal slice<ж<ast.FileReference>> rawTypeReferenceDirectives;
    internal slice<ж<ast.FileReference>> rawLibReferenceDirectives;
    internal ж<ast.NodeVisitor> bindingNameVisitor;
    internal ж<ast.NodeVisitor> expressionVisitor;
    internal ж<ast.NodeVisitor> cjsExportAssignmentVisitor;
    internal ж<ast.NodeVisitor> exportStrippingVisitor;
    internal ж<ast.NodeVisitor> thisPropertyVisitor;
    internal ж<ast.Node> cjsExportAssignment;
    internal slice<ж<ast.Node>> cjsExportMembers;
    internal ж<ast.Node> cjsExportAssignmentName;
    internal ж<ast.NodeVisitor> declareStrippingVisitor;
    internal bool inClassExpressionDeclaration;
}

public static ж<DeclarationTransformer> NewDeclarationTransformer(DeclarationEmitHost host, ж<printer.EmitContext> context, ж<core.CompilerOptions> ᏑcompilerOptions, @string declarationFilePath, @string declarationMapPath) {
    ref var compilerOptions = ref ᏑcompilerOptions.DerefOrNull();

    var resolver = host.GetEmitResolver();
    var state = Ꮡ(new SymbolTrackerSharedState(isolatedDeclarations: compilerOptions.IsolatedDeclarations.IsTrue(), stripInternal: compilerOptions.StripInternal.IsTrue(), resolver: resolver));
    var tracker = NewSymbolTracker(host, resolver, state);
    var tx = Ꮡ(new DeclarationTransformer(
        host: host,
        compilerOptions: ᏑcompilerOptions,
        tracker: tracker,
        state: state,
        resolver: resolver,
        declarationFilePath: declarationFilePath,
        declarationMapPath: declarationMapPath
    ));
    var resolverʗ1 = resolver;
    var txʗ1 = tx;
    tx.state.reportExpandoFunctionErrors = [GoFunc("NewDeclarationTransformer.func1")] (ж<ast.Node> node) => {
        if (!txʗ1.state.isolatedDeclarations) {
            return;
        }
        var props = resolverʗ1.GetPropertiesOfContainerFunction(node);
        foreach (var (_, p) in range(props)) {
            if (ast.IsExpandoPropertyDeclaration(p.ValueDeclaration)) {
                var errorTarget = p.ValueDeclaration;
                if (ast.IsBinaryExpression(errorTarget)) {
                    errorTarget = errorTarget.AsBinaryExpression().Left;
                }
                var evalᴛ1 = createDiagnosticForNode(errorTarget, diagnostics.Assigning_properties_to_functions_without_declaring_them_is_not_supported_with_isolatedDeclarations_Add_an_explicit_declaration_for_the_properties_assigned_to_this_function);
                txʗ1.state.addDiagnostic(evalᴛ1);
            }
        }
    };
    tx.of(DeclarationTransformer.ᏑTransformer).NewTransformer(tx.visit, context);
    tx.bindingNameVisitor = tx.of(DeclarationTransformer.ᏑTransformer).EmitContext().NewNodeVisitor(tx.visitBindingName);
    tx.expressionVisitor = tx.of(DeclarationTransformer.ᏑTransformer).EmitContext().NewNodeVisitor(tx.visitNestedExpression);
    tx.exportStrippingVisitor = tx.of(DeclarationTransformer.ᏑTransformer).EmitContext().NewNodeVisitor(tx.stripExportModifiers);
    tx.thisPropertyVisitor = tx.of(DeclarationTransformer.ᏑTransformer).EmitContext().NewNodeVisitor(tx.visitThisPropertyAssignments);
    tx.cjsExportAssignmentVisitor = tx.of(DeclarationTransformer.ᏑTransformer).EmitContext().NewNodeVisitor(tx.visitCJSExportAssignments);
    tx.declareStrippingVisitor = tx.of(DeclarationTransformer.ᏑTransformer).EmitContext().NewNodeVisitor(tx.stripDeclareModifiers);
    return tx;
}

internal static slice<ж<ast.Diagnostic>> GetDiagnostics⁔(/*this*/ ref DeclarationTransformer tx) {
    return tx.state.diagnostics;
}

internal static bool shouldStripInternal⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> node) {
    return tx.state.stripInternal && node != nil && tx.isInternalDeclaration(node, tx.state.currentSourceFile);
}

internal static bool isInternalDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, ж<ast.SourceFile> ᏑsourceFile) {
    ref var node = ref Ꮡnode.DerefOrNull();
    ref var sourceFile = ref ᏑsourceFile.DerefOrNull();

    bool retᴛ1 = default;
    if (Ꮡnode == nil) {
        return false;
    }
    var parseTreeNode = tx.Transformer.EmitContext().MostOriginal(Ꮡnode);
    if (!ast.IsParseTreeNode(parseTreeNode)) {
        return false;
    }
    if (parseTreeNode.Kind == ast.KindParameter) {
        var @params = parseTreeNode.Parent.Parameters();
        var parseTreeNodeʗ1 = parseTreeNode;
        nint paramIdx = slices.IndexFunc(@params, [GoFunc("(*DeclarationTransformer).isInternalDeclaration.func1")] (ж<astꓸParameterDeclarationNode> p) => p.AsNode() == parseTreeNodeʗ1);
        ж<ast.Node> previousSibling = default;
        if (paramIdx > 0) {
            previousSibling = @params[paramIdx - 1].AsNode();
        }

        @string text = sourceFile.Text();
        ref var commentRanges = ref heap<slice<ast.CommentRange>>(out var ᏑcommentRanges);

        if (previousSibling != nil) {
            nint trailingPos = scanner.SkipTriviaEx(text, previousSibling.End() + 1, Ꮡ(new scanner.SkipTriviaOptions(StopAtComments: true)));
            // for comment := range scanner.GetTrailingCommentRanges(tx.Factory().AsNodeFactory(), text, trailingPos)
            var seqᴛ1 = scanner.GetTrailingCommentRanges(tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory(), text, trailingPos);
            var rangeᴛ1 = new golib.RangeFuncState();
            seqᴛ1([GoFunc("(*DeclarationTransformer).isInternalDeclaration-range1")] (ast.CommentRange comment) => {
                rangeᴛ1.Enter();
                ᏑcommentRanges.ValueSlot = append(ᏑcommentRanges.ValueSlot, comment);
                return rangeᴛ1.Continue();
            });
            rangeᴛ1.Exit();
            // for comment := range scanner.GetLeadingCommentRanges(tx.Factory().AsNodeFactory(), text, node.Pos())
            var seqᴛ2 = scanner.GetLeadingCommentRanges(tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory(), text, node.Pos());
            var rangeᴛ2 = new golib.RangeFuncState();
            seqᴛ2([GoFunc("(*DeclarationTransformer).isInternalDeclaration-range2")] (ast.CommentRange comment) => {
                rangeᴛ2.Enter();
                ᏑcommentRanges.ValueSlot = append(ᏑcommentRanges.ValueSlot, comment);
                return rangeᴛ2.Continue();
            });
            rangeᴛ2.Exit();
        } else {
            nint trailingPos = scanner.SkipTriviaEx(text, node.Pos(), Ꮡ(new scanner.SkipTriviaOptions(StopAtComments: true)));
            // for comment := range scanner.GetTrailingCommentRanges(tx.Factory().AsNodeFactory(), text, trailingPos)
            var seqᴛ3 = scanner.GetTrailingCommentRanges(tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory(), text, trailingPos);
            var rangeᴛ3 = new golib.RangeFuncState();
            seqᴛ3([GoFunc("(*DeclarationTransformer).isInternalDeclaration-range3")] (ast.CommentRange comment) => {
                rangeᴛ3.Enter();
                ᏑcommentRanges.ValueSlot = append(ᏑcommentRanges.ValueSlot, comment);
                return rangeᴛ3.Continue();
            });
            rangeᴛ3.Exit();
        }

        if (len(commentRanges) > 0) {
            return hasInternalAnnotation(commentRanges[len(commentRanges) - 1], ᏑsourceFile);
        }
        return false;
    }

    // for commentRange := range tx.getLeadingCommentRangesOfNode(parseTreeNode, sourceFile)
    var seqᴛ4 = tx.getLeadingCommentRangesOfNode(parseTreeNode, ᏑsourceFile);
    var rangeᴛ4 = new golib.RangeFuncState();
    nint nextᴛ1 = default;
    seqᴛ4([GoFunc("(*DeclarationTransformer).isInternalDeclaration-range4")] (ast.CommentRange commentRange) => {
        rangeᴛ4.Enter();
        if (hasInternalAnnotation(commentRange, ᏑsourceFile)) {
            retᴛ1 = true;
            nextᴛ1 = -1;
            return rangeᴛ4.Break();
        }
        return rangeᴛ4.Continue();
    });
    rangeᴛ4.Exit();
    if (nextᴛ1 == -1) {
        return retᴛ1;
    }
    return false;
}

internal static iter.Seq<ast.CommentRange> getLeadingCommentRangesOfNode⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, ж<ast.SourceFile> ᏑsourceFile) {
    ref var node = ref Ꮡnode.DerefOrNull();
    ref var sourceFile = ref ᏑsourceFile.DerefOrNull();

    if (Ꮡnode == nil || node.Kind == ast.KindJsxText) {
        return default;
    }
    return scanner.GetLeadingCommentRanges(tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory(), sourceFile.Text(), node.Pos());
}

internal static bool hasInternalAnnotation(ast.CommentRange commentRange, ж<ast.SourceFile> ᏑsourceFile) {
    ref var sourceFile = ref ᏑsourceFile.DerefOrNull();

    @string comment = sourceFile.Text().slice(commentRange.TextRange.Pos(), commentRange.TextRange.End());
    return strings.Contains(comment, "@internal");
}

internal static nodebuilder.Flags declarationEmitNodeBuilderFlags => /* nodebuilder.FlagsMultilineObjectLiterals |
	nodebuilder.FlagsWriteClassExpressionAsTypeLiteral |
	nodebuilder.FlagsUseTypeOfFunction |
	nodebuilder.FlagsUseStructuralFallback |
	nodebuilder.FlagsAllowEmptyTuple |
	nodebuilder.FlagsGenerateNamesForShadowedTypeParams |
	nodebuilder.FlagsNoTruncation */ 531469;

internal static nodebuilder.InternalFlags declarationEmitInternalNodeBuilderFlags => /* nodebuilder.InternalFlagsAllowUnresolvedNames */ 8;

internal static ж<ast.Node> visit⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (Ꮡnode == nil) {
        return default;
    }
    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindSourceFile: {
        return Ꮡtx.visitSourceFile(node.AsSourceFile());
    }
    case var ᴛ when ᴛ == ast.KindFunctionDeclaration || ᴛ == ast.KindModuleDeclaration || ᴛ == ast.KindImportEqualsDeclaration || ᴛ == ast.KindInterfaceDeclaration || ᴛ == ast.KindClassDeclaration || ᴛ == ast.KindJSTypeAliasDeclaration || ᴛ == ast.KindTypeAliasDeclaration || ᴛ == ast.KindEnumDeclaration || ᴛ == ast.KindVariableStatement || ᴛ == ast.KindImportDeclaration || ᴛ == ast.KindJSImportDeclaration || ᴛ == ast.KindExportDeclaration || ᴛ == ast.KindExportAssignment: {
        return Ꮡtx.visitDeclarationStatements(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindBreakStatement || ᴛ == ast.KindContinueStatement || ᴛ == ast.KindDebuggerStatement || ᴛ == ast.KindDoStatement || ᴛ == ast.KindEmptyStatement || ᴛ == ast.KindForInStatement || ᴛ == ast.KindForOfStatement || ᴛ == ast.KindForStatement || ᴛ == ast.KindIfStatement || ᴛ == ast.KindLabeledStatement || ᴛ == ast.KindReturnStatement || ᴛ == ast.KindSwitchStatement || ᴛ == ast.KindThrowStatement || ᴛ == ast.KindTryStatement || ᴛ == ast.KindWhileStatement || ᴛ == ast.KindWithStatement || ᴛ == ast.KindNotEmittedStatement || ᴛ == ast.KindBlock || ᴛ == ast.KindMissingDeclaration || ᴛ == ast.KindExpressionStatement: {
        return default;
    }
    default: {
        return Ꮡtx.visitDeclarationSubtree(Ꮡnode);
    }}

}

internal static ж<SymbolAccessibilityDiagnostic> throwDiagnostic(printer.SymbolAccessibilityResult result) {
    throw panic("Diagnostic emitted without context");
}

internal static partial ж<ast.Node> visitSourceFile⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    tx.cjsExportAssignmentName = default;
    if (node.IsDeclarationFile) {
        return Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }

    tx.needsDeclare = true;
    tx.needsScopeFixMarker = false;
    tx.resultHasScopeMarker = false;
    tx.enclosingDeclaration = Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    tx.state.getSymbolAccessibilityDiagnostic = throwDiagnostic;
    tx.resultHasExternalModuleIndicator = false;
    tx.suppressNewDiagnosticContexts = false;
    tx.state.lateMarkedStatements = new slice<ж<ast.Node>>(0);
    tx.lateStatementReplacementMap = new map<ast.NodeId, ж<ast.Node>>();
    tx.expandoHosts = new map<ast.NodeId, ж<ast.Node>>();
    tx.expandoMembers = new map<ast.NodeId, slice<ж<ast.Node>>>();
    tx.deferredExpandoAssignments = new map<ast.NodeId, slice<ж<ast.BinaryExpression>>>();
    tx.rawReferencedFiles = new slice<ReferencedFilePair>(0);
    tx.rawTypeReferenceDirectives = new slice<ж<ast.FileReference>>(0);
    tx.rawLibReferenceDirectives = new slice<ж<ast.FileReference>>(0);
    Ꮡtx.ᏑwitnessedCjsExports.Clear();
    tx.state.currentSourceFile = Ꮡnode;
    tx.collectFileReferences(Ꮡnode);
    var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext();
    var evalᴛ2 = Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = evalᴛ1.MostOriginal(evalᴛ2);
    var evalᴛ4 = evalᴛ3.AsSourceFile();
    tx.resolver.PrecalculateDeclarationEmitVisibility(evalᴛ4);
    var updated = Ꮡtx.transformSourceFile(Ꮡnode);
    tx.state.currentSourceFile = default;
    return updated;
}

internal static void collectFileReferences⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.SourceFile> ᏑsourceFile) {
    ref var sourceFile = ref ᏑsourceFile.DerefOrNull();

    var evalᴛ1 = core.Map(sourceFile.ReferencedFiles, [GoFunc("(*DeclarationTransformer).collectFileReferences.func1")] ReferencedFilePair (ж<ast.FileReference> @ref) => new ReferencedFilePair(@file: ᏑsourceFile, @ref: @ref));
    tx.rawReferencedFiles = appendꓸꓸꓸ(tx.rawReferencedFiles, evalᴛ1);
    tx.rawTypeReferenceDirectives = appendꓸꓸꓸ(tx.rawTypeReferenceDirectives, sourceFile.TypeReferenceDirectives);
    tx.rawLibReferenceDirectives = appendꓸꓸꓸ(tx.rawLibReferenceDirectives, sourceFile.LibReferenceDirectives);
}

internal static slice<ж<ast.Node>> nodeOrSyntaxListChildren(ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsSyntaxList(Ꮡnode)) {
        return (~node.AsSyntaxList()).Children;
    }
    return [Ꮡnode];
}

internal static slice<ж<ast.Node>> flattenSyntaxLists(slice<ж<ast.Node>> nodes) {
    return core.FlatMap<ж<ast.Node>, ж<ast.Node>>(nodes, nodeOrSyntaxListChildren);
}

internal static ж<astꓸStatementList> appendCjsExports⁔(/*this*/ ref DeclarationTransformer tx, ж<astꓸStatementList> ᏑcombinedStatements) {
    ref var combinedStatements = ref ᏑcombinedStatements.DerefOrNull();

    var result = slice<ж<ast.Node>>([]);
    if (tx.cjsExportAssignment != nil) {
        result = append(result, tx.cjsExportAssignment);
    }
    result = appendꓸꓸꓸ(result, tx.cjsExportMembers);
    result = appendꓸꓸꓸ(result, combinedStatements.Nodes);
    var statementNodes = flattenSyntaxLists(result);
    if (len(statementNodes) != len(combinedStatements.Nodes)) {
        ᏑcombinedStatements = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(statementNodes); combinedStatements = ref ᏑcombinedStatements.DerefOrNull();
    }
    return ᏑcombinedStatements;
}

internal static ж<ast.Node> transformSourceFile⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    tx.cjsExportAssignment = default;
    tx.cjsExportAssignmentName = default;
    tx.cjsExportMembers = default;
    defer([GoFunc("(*DeclarationTransformer).transformSourceFile.func1")] () => {
        Ꮡtx.Value.cjsExportAssignment = default;
        Ꮡtx.Value.cjsExportAssignmentName = default;
        Ꮡtx.Value.cjsExportMembers = default;
    }, ref ᒐ);
    var evalᴛ1 = Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    tx.cjsExportAssignmentVisitor.VisitNode(evalᴛ1);
    var evalᴛ2 = Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    tx.expressionVisitor.VisitNode(evalᴛ2);
    ж<astꓸStatementList> combinedStatements = default;
    var statements = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitNodes(node.Statements);
    combinedStatements = Ꮡtx.transformAndReplaceLatePaintedStatements(statements);
    combinedStatements = tx.appendCjsExports(combinedStatements);
    combinedStatements.Loc = statements.Loc;
    if (ast.IsExternalOrCommonJSModule(Ꮡnode)) {
        if (ast.IsInJSFile(Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
            var exportEquals = node.Symbol.Exports[ast.InternalSymbolNameExportEquals]; if (exportEquals != nil && len(exportEquals.Declarations) > 1) {
                foreach (var (_, nodeΔ1) in range(exportEquals.Declarations)) {
                    var evalᴛ3 = createDiagnosticForNode(nodeΔ1, diagnostics.Multiple_module_exports_assignments_cannot_be_serialized_for_declaration_emit);
                    tx.state.addDiagnostic(evalᴛ3);
                }
            }
        }
        if (!tx.resultHasExternalModuleIndicator || (tx.needsScopeFixMarker && !tx.resultHasScopeMarker)) {
            var marker = createEmptyExports(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory());
            var newList = append(combinedStatements.Nodes, marker);
            var withMarker = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(newList);
            withMarker.Loc = combinedStatements.Loc;
            combinedStatements = withMarker;
        }
    }
    @string outputFilePath = tspath.GetDirectoryPath(tspath.NormalizeSlashes(tx.declarationFilePath));
    var result = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSourceFile(Ꮡnode, combinedStatements, node.EndOfFileToken);
    result.AsSourceFile().LibReferenceDirectives = tx.getLibReferences();
    result.AsSourceFile().TypeReferenceDirectives = tx.getTypeReferences();
    result.AsSourceFile().IsDeclarationFile = true;
    result.AsSourceFile().ReferencedFiles = tx.getReferencedFiles(outputFilePath);
    return result.AsNode();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> createEmptyExports(ж<ast.NodeFactory> Ꮡfactory) {
    ref var factory = ref Ꮡfactory.DerefOrNull();

    return factory.NewExportDeclaration(nil, false, factory.NewNamedExports(factory.NewNodeList([])), nil, nil);
}

internal static ж<astꓸStatementList> transformAndReplaceLatePaintedStatements⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<astꓸStatementList> Ꮡstatements) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var statements = ref Ꮡstatements.DerefOrNull();

    while (true) {
        if (len(tx.state.lateMarkedStatements) == 0) {
            break;
        }

        var next = tx.state.lateMarkedStatements[0];
        tx.state.lateMarkedStatements = tx.state.lateMarkedStatements[1..];

        var saveNeedsDeclare = tx.needsDeclare;
        tx.needsDeclare = next.Parent != nil && ast.IsSourceFile(next.Parent);

        var result = Ꮡtx.transformTopLevelDeclaration(next);

        tx.needsDeclare = saveNeedsDeclare;
        var original = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext().MostOriginal(next);
        var id = ast.GetNodeId(original);
        tx.lateStatementReplacementMap[id] = result;
    }

    var results = new slice<ж<ast.Node>>(0, len(statements.Nodes));
    foreach (var (_, statement) in range(statements.Nodes)) {
        if (!ast.IsLateVisibilityPaintedStatement(statement)) {
            results = append(results, statement);
            continue;
        }
        var original = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext().MostOriginal(statement);
        var id = ast.GetNodeId(original);
        var (replacement, ok) = tx.lateStatementReplacementMap[id, ꟷ];
        if (!ok) {
            results = append(results, statement);
            continue;
        }
        if (replacement == nil) {
            continue;
        }
        if (replacement.Kind == ast.KindSyntaxList) {
            if (!tx.needsScopeFixMarker || !tx.resultHasExternalModuleIndicator) {
                foreach (var (_, elem) in range((~replacement.AsSyntaxList()).Children)) {
                    if (needsScopeMarker(elem)) {
                        tx.needsScopeFixMarker = true;
                    }
                    if (ast.IsSourceFile(statement.Parent) && ast.IsExternalModuleIndicator(elem)) {
                        tx.resultHasExternalModuleIndicator = true;
                    }
                }
            }
            results = appendꓸꓸꓸ(results, (~replacement.AsSyntaxList()).Children);
        } else {
            if (needsScopeMarker(replacement)) {
                tx.needsScopeFixMarker = true;
            }
            if (ast.IsSourceFile(statement.Parent) && ast.IsExternalModuleIndicator(replacement)) {
                tx.resultHasExternalModuleIndicator = true;
            }
            results = append(results, replacement);
        }
    }

    return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(results);
}

internal static slice<ж<ast.FileReference>> /*results*/ getReferencedFiles⁔(/*this*/ ref DeclarationTransformer tx, @string outputFilePath) {
    slice<ж<ast.FileReference>> results = default;

    foreach (var (_, pair) in range(tx.rawReferencedFiles)) {
        var sourceFile = pair.@file;
        var @ref = pair.@ref;

        if (!@ref.Preserve) {
            continue;
        }

        var @file = tx.host.GetSourceFileFromReference(sourceFile, @ref);
        if (@file == nil) {
            continue;
        }

        @string declFileName = default;
        if (@file.IsDeclarationFile) {
            declFileName = @file.FileName();
        } else {
            var paths = tx.host.GetOutputPathsFor(@file, true);
            declFileName = paths.DeclarationFilePath();
            if (len(declFileName) == 0) {
                declFileName = paths.JsFilePath();
            }
            if (len(declFileName) == 0) {
                declFileName = @file.FileName();
            }
        }
        if (len(declFileName) == 0) {
            continue;
        }

        ref var fileName = ref heap<@string>(tspath.GetRelativePathToDirectoryOrUrl(
            outputFilePath,
            declFileName,
            false,
            new tspath.ComparePathsOptions(
                CurrentDirectory: tx.host.GetCurrentDirectory(),
                UseCaseSensitiveFileNames: tx.host.UseCaseSensitiveFileNames()
            )), out var ᏑfileName);

        results = append(results, Ꮡ(new ast.FileReference(
            TextRange: core.NewTextRange(-1, -1),
            FileName: fileName,
            ResolutionMode: @ref.ResolutionMode,
            Preserve: @ref.Preserve
        )));
    }
    return results;
}

internal static slice<ж<ast.FileReference>> /*result*/ getLibReferences⁔(/*this*/ ref DeclarationTransformer tx) {
    slice<ж<ast.FileReference>> result = default;

    foreach (var (_, @ref) in range(tx.rawLibReferenceDirectives)) {
        if (!@ref.Preserve) {
            continue;
        }
        result = append(result, Ꮡ(new ast.FileReference(
            TextRange: core.NewTextRange(-1, -1),
            FileName: @ref.FileName,
            ResolutionMode: @ref.ResolutionMode,
            Preserve: @ref.Preserve
        )));
    }
    return result;
}

internal static slice<ж<ast.FileReference>> /*result*/ getTypeReferences⁔(/*this*/ ref DeclarationTransformer tx) {
    slice<ж<ast.FileReference>> result = default;

    foreach (var (_, @ref) in range(tx.rawTypeReferenceDirectives)) {
        if (!@ref.Preserve) {
            continue;
        }
        result = append(result, Ꮡ(new ast.FileReference(
            TextRange: core.NewTextRange(-1, -1),
            FileName: @ref.FileName,
            ResolutionMode: @ref.ResolutionMode,
            Preserve: @ref.Preserve
        )));
    }
    return result;
}

internal static (bool, Action) setupDiagnosticContext⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();

    var canProduceDiagnostic = canProduceDiagnostics(Ꮡinput);
    var oldWithinObjectLiteralType = tx.suppressNewDiagnosticContexts;
    var shouldEnterSuppressNewDiagnosticsContextContext = (input.Kind == ast.KindTypeLiteral || input.Kind == ast.KindMappedType) && !(input.Parent.Kind == ast.KindTypeAliasDeclaration || input.Parent.Kind == ast.KindJSTypeAliasDeclaration);

    var oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
    if (canProduceDiagnostic && !tx.suppressNewDiagnosticContexts) {
        var evalᴛ1 = createGetSymbolAccessibilityDiagnosticForNode(Ꮡinput);
        tx.state.getSymbolAccessibilityDiagnostic = evalᴛ1;
    }
    var oldName = tx.state.errorNameNode;

    if (shouldEnterSuppressNewDiagnosticsContextContext) {
        tx.suppressNewDiagnosticContexts = true;
    }

    var oldDiagʗ1 = oldDiag;
    var oldNameʗ1 = oldName;
    return (canProduceDiagnostic, [GoFunc("(*DeclarationTransformer).setupDiagnosticContext.func1")] () => {
        Ꮡtx.Value.state.getSymbolAccessibilityDiagnostic = oldDiagʗ1;
        Ꮡtx.Value.state.errorNameNode = oldNameʗ1;
        Ꮡtx.Value.suppressNewDiagnosticContexts = oldWithinObjectLiteralType;
    });
}

internal static ж<ast.Node> visitDeclarationSubtree⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();

    if (tx.shouldStripInternal(Ꮡinput)) {
        return default;
    }
    if (ast.IsDeclaration(Ꮡinput)) {
        if (isDeclarationAndNotVisible(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext(), tx.resolver, Ꮡinput)) {
            return default;
        }
        if (ast.HasDynamicName(Ꮡinput)) {
            if (tx.state.isolatedDeclarations) {
                var evalᴛ1 = input.Name();
                var evalᴛ2 = evalᴛ1.Expression();
                if (!tx.resolver.IsDefinitelyReferenceToGlobalSymbolObject(evalᴛ2)) {
                    if (ast.IsClassDeclaration(input.Parent) || ast.IsObjectLiteralExpression(input.Parent)) {
                        var evalᴛ3 = createDiagnosticForNode(Ꮡinput, diagnostics.Computed_property_names_on_class_or_object_literals_cannot_be_inferred_with_isolatedDeclarations);
                        tx.state.addDiagnostic(evalᴛ3);
                        return default;
                    } else if ((ast.IsInterfaceDeclaration(input.Parent) || ast.IsTypeLiteralNode(input.Parent)) && !ast.IsEntityNameExpression(input.Name().Expression())) {
                        var evalᴛ4 = createDiagnosticForNode(Ꮡinput, diagnostics.Computed_properties_must_be_number_or_string_literals_variables_or_dotted_expressions_with_isolatedDeclarations);
                        tx.state.addDiagnostic(evalᴛ4);
                        return default;
                    }
                }
            } else {
                var evalᴛ5 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext();
                var evalᴛ6 = evalᴛ5.ParseNode(Ꮡinput);
                if (!tx.resolver.IsLateBound(evalᴛ6) || !ast.IsEntityNameExpression(input.Name().Expression())) {
                    return default;
                }
            }
        }
    }

    if (ast.IsFunctionLike(Ꮡinput) && tx.resolver.IsImplementationOfOverload(Ꮡinput)) {
        return default;
    }

    if (input.Kind == ast.KindSemicolonClassElement) {
        return default;
    }

    if (ast.IsHeritageClause(Ꮡinput) && (len(input.AsHeritageClause().Types.Nodes) == 0 || (len(input.AsHeritageClause().Types.Nodes) == 1 && ast.NodeIsMissing(input.AsHeritageClause().Types.Nodes[0])))) {
        return default;
    }

    var previousEnclosingDeclaration = tx.enclosingDeclaration;
    if (isEnclosingDeclaration(Ꮡinput)) {
        tx.enclosingDeclaration = Ꮡinput;
    }

    var (canProduceDiagnostic, cleanupDiagnosticContext) = Ꮡtx.setupDiagnosticContext(Ꮡinput);
    var cleanupDiagnosticContextʗ1 = cleanupDiagnosticContext;
    defer(cleanupDiagnosticContextʗ1, ref ᒐ);

    ж<ast.Node> result = default;

    switch (input.Kind) {
    case var ᴛ when ᴛ == ast.KindMappedType: {
        result = tx.transformMappedTypeNode(input.AsMappedTypeNode());
        break;
    }
    case var ᴛ when ᴛ == ast.KindHeritageClause: {
        result = tx.transformHeritageClause(input.AsHeritageClause());
        break;
    }
    case var ᴛ when ᴛ == ast.KindMethodSignature: {
        result = tx.transformMethodSignatureDeclaration(input.AsMethodSignatureDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindMethodDeclaration: {
        result = tx.transformMethodDeclaration(input.AsMethodDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindConstructSignature: {
        result = tx.transformConstructSignatureDeclaration(input.AsConstructSignatureDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindConstructor: {
        result = tx.transformConstructorDeclaration(input.AsConstructorDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindGetAccessor: {
        result = tx.transformGetAccesorDeclaration(input.AsGetAccessorDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindSetAccessor: {
        result = tx.transformSetAccessorDeclaration(input.AsSetAccessorDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindPropertyDeclaration: {
        result = tx.transformPropertyDeclaration(input.AsPropertyDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindPropertySignature: {
        result = tx.transformPropertySignatureDeclaration(input.AsPropertySignatureDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindCallSignature: {
        result = tx.transformCallSignatureDeclaration(input.AsCallSignatureDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindIndexSignature: {
        result = tx.transformIndexSignatureDeclaration(input.AsIndexSignatureDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindVariableDeclaration: {
        result = tx.transformVariableDeclaration(input.AsVariableDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindTypeParameter: {
        result = tx.transformTypeParameterDeclaration(input.AsTypeParameterDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindExpressionWithTypeArguments: {
        result = tx.transformExpressionWithTypeArguments(input.AsExpressionWithTypeArguments());
        break;
    }
    case var ᴛ when ᴛ == ast.KindTypeReference: {
        result = tx.transformTypeReference(input.AsTypeReferenceNode());
        break;
    }
    case var ᴛ when ᴛ == ast.KindConditionalType: {
        result = tx.transformConditionalTypeNode(input.AsConditionalTypeNode());
        break;
    }
    case var ᴛ when ᴛ == ast.KindFunctionType: {
        result = tx.transformFunctionTypeNode(input.AsFunctionTypeNode());
        break;
    }
    case var ᴛ when ᴛ == ast.KindConstructorType: {
        result = tx.transformConstructorTypeNode(input.AsConstructorTypeNode());
        break;
    }
    case var ᴛ when ᴛ == ast.KindImportType: {
        result = tx.transformImportTypeNode(input.AsImportTypeNode());
        break;
    }
    case var ᴛ when ᴛ == ast.KindTypeQuery: {
        tx.checkEntityNameVisibility(input.AsTypeQueryNode().ExprName, tx.enclosingDeclaration);
        result = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡinput);
        break;
    }
    case var ᴛ when ᴛ == ast.KindQualifiedName: {
        if (input.AsQualifiedName().Right.Kind == ast.KindPrivateIdentifier) {
            var evalᴛ7 = input.AsQualifiedName();
            var evalᴛ8 = evalᴛ7.Right.Text();
            var evalᴛ9 = createDiagnosticForNode(Ꮡinput, diagnostics.Declaration_emit_elides_private_members_but_0_refers_to_a_private_member_Write_an_explicit_type_here, evalᴛ8);
            tx.state.addDiagnostic(evalᴛ9);
        }
        result = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡinput);
        break;
    }
    case var ᴛ when ᴛ == ast.KindTupleType: {
        result = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡinput);
        if (result != nil) {
            if (transformers.IsOriginalNodeSingleLine(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext(), Ꮡinput)) {
                Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext().AddEmitFlags(result, printer.EFSingleLine);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocTypeExpression: {
        result = tx.transformJSDocTypeExpression(input.AsJSDocTypeExpression());
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocTypeLiteral: {
        result = tx.transformJSDocTypeLiteral(input.AsJSDocTypeLiteral());
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocPropertyTag: {
        result = tx.transformJSDocPropertyTag(input.AsJSDocParameterOrPropertyTag());
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocAllType: {
        result = tx.transformJSDocAllType(input.AsJSDocAllType());
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocNullableType: {
        result = tx.transformJSDocNullableType(input.AsJSDocNullableType());
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocNonNullableType: {
        result = tx.transformJSDocNonNullableType(input.AsJSDocNonNullableType());
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocOptionalType: {
        result = tx.transformJSDocOptionalType(input.AsJSDocOptionalType());
        break;
    }
    case var ᴛ when ᴛ == ast.KindJSDocVariadicType: {
        result = tx.transformJSDocVariadicType(input.AsJSDocVariadicType());
        break;
    }
    default: {
        result = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡinput);
        break;
    }}

    if (result != nil && canProduceDiagnostic && ast.HasDynamicName(Ꮡinput)) {
        tx.checkName(Ꮡinput);
    }

    tx.enclosingDeclaration = previousEnclosingDeclaration;
    return result;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void checkName⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
    if (!tx.suppressNewDiagnosticContexts) {
        var evalᴛ1 = createGetSymbolAccessibilityDiagnosticForNodeName(Ꮡnode);
        tx.state.getSymbolAccessibilityDiagnostic = evalᴛ1;
    }
    var evalᴛ2 = node.Name();
    tx.state.errorNameNode = evalᴛ2;
    debug.Assert(ast.HasDynamicName(Ꮡnode));
    var entityName = node.Name().Expression();
    tx.checkEntityNameVisibility(entityName, tx.enclosingDeclaration);
    if (!tx.suppressNewDiagnosticContexts) {
        tx.state.getSymbolAccessibilityDiagnostic = oldDiag;
    }
    tx.state.errorNameNode = default;
}

internal static partial ж<ast.Node> transformMappedTypeNode⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.MappedTypeNode> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    ж<ast.Node> typeNode = default;
    if (input.Type == nil) {
        typeNode = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordTypeNode(ast.KindAnyKeyword);
    } else {
        typeNode = tx.Transformer.Visitor().Visit(input.Type);
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.Visit(input.TypeParameter);
    var evalᴛ4 = tx.Transformer.Visitor();
    var evalᴛ5 = evalᴛ4.Visit(input.NameType);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateMappedTypeNode(
        Ꮡinput,
        input.ReadonlyToken,
        evalᴛ3,
        evalᴛ5,
        input.QuestionToken,
        typeNode,
        nil);
}

internal static ж<ast.Node> transformHeritageClause⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.HeritageClause> Ꮡclause) {
    ref var clause = ref Ꮡclause.DerefOrNull();

    var retainedClauses = core.Filter(clause.Types.Nodes, [GoFunc("(*DeclarationTransformer).transformHeritageClause.func1")] (ж<astꓸHeritageClauseElement> t) => {
        var name = ast.GetHeritageClauseElementName(t);
        return ast.IsEntityName(name) || ast.IsEntityNameExpression(name) || (Ꮡclause.Value.Token == ast.KindExtendsKeyword && ast.IsExpressionWithTypeArguments(t) && t.Expression().Kind == ast.KindNullKeyword);
    });
    if (len(retainedClauses) == 0) {
        return default;
    }
    if (len(retainedClauses) == len(clause.Types.Nodes)) {
        return tx.Transformer.Visitor().VisitEachChild(Ꮡclause.of(ast.HeritageClause.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = tx.Transformer.Factory();
    var evalᴛ4 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(retainedClauses);
    var evalᴛ5 = evalᴛ2.VisitNodes(evalᴛ4);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateHeritageClause(
        Ꮡclause,
        clause.Token,
        evalᴛ5);
}

internal static ж<ast.Node> transformImportTypeNode⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ImportTypeNode> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (!ast.IsLiteralImportTypeNode(Ꮡinput.of(ast.ImportTypeNode.ᏑNodeWithTypeArgumentsBase).of(ast.NodeWithTypeArgumentsBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        return Ꮡinput.of(ast.ImportTypeNode.ᏑNodeWithTypeArgumentsBase).of(ast.NodeWithTypeArgumentsBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = input.Argument.AsLiteralTypeNode();
    var evalᴛ4 = Ꮡinput.of(ast.ImportTypeNode.ᏑNodeWithTypeArgumentsBase).of(ast.NodeWithTypeArgumentsBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = input.Argument.AsLiteralTypeNode();
    var evalᴛ6 = tx.rewriteModuleSpecifier(evalᴛ4, evalᴛ5.Literal);
    var evalᴛ7 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateLiteralTypeNode(
        evalᴛ3,
        evalᴛ6);
    var evalᴛ8 = tx.Transformer.Visitor();
    var evalᴛ9 = evalᴛ8.VisitNodes(input.TypeArguments);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportTypeNode(
        Ꮡinput,
        input.IsTypeOf,
        evalᴛ7,
        input.Attributes,
        input.Qualifier,
        evalᴛ9);
}

internal static partial ж<ast.Node> transformConstructorTypeNode⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ConstructorTypeNode> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.ConstructorTypeNode.ᏑFunctionOrConstructorTypeNodeBase).of(ast.FunctionOrConstructorTypeNodeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = tx.Transformer.Visitor();
    var evalᴛ5 = evalᴛ4.VisitNodes(input.TypeParameters);
    var evalᴛ6 = Ꮡinput.of(ast.ConstructorTypeNode.ᏑFunctionOrConstructorTypeNodeBase).of(ast.FunctionOrConstructorTypeNodeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ7 = tx.updateParamList(evalᴛ6, input.Parameters);
    var evalᴛ8 = tx.Transformer.Visitor();
    var evalᴛ9 = evalᴛ8.Visit(input.Type);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateConstructorTypeNode(
        Ꮡinput,
        evalᴛ3,
        evalᴛ5,
        evalᴛ7,
        evalᴛ9);
}

internal static partial ж<ast.Node> transformFunctionTypeNode⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.FunctionTypeNode> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.VisitNodes(input.TypeParameters);
    var evalᴛ4 = Ꮡinput.of(ast.FunctionTypeNode.ᏑFunctionOrConstructorTypeNodeBase).of(ast.FunctionOrConstructorTypeNodeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.updateParamList(evalᴛ4, input.Parameters);
    var evalᴛ6 = tx.Transformer.Visitor();
    var evalᴛ7 = evalᴛ6.Visit(input.Type);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionTypeNode(
        Ꮡinput,
        evalᴛ3,
        evalᴛ5,
        evalᴛ7);
}

internal static partial ж<ast.Node> transformConditionalTypeNode⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ConditionalTypeNode> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var checkType = tx.Transformer.Visitor().Visit(input.CheckType);
    var extendsType = tx.Transformer.Visitor().Visit(input.ExtendsType);
    var oldEnclosingDecl = tx.enclosingDeclaration;
    tx.enclosingDeclaration = input.TrueType;
    var trueType = tx.Transformer.Visitor().Visit(input.TrueType);
    tx.enclosingDeclaration = oldEnclosingDecl;
    var falseType = tx.Transformer.Visitor().Visit(input.FalseType);

    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateConditionalTypeNode(
        Ꮡinput,
        checkType,
        extendsType,
        trueType,
        falseType);
}

internal static ж<ast.Node> transformTypeReference⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.TypeReferenceNode> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    tx.checkEntityNameVisibility(input.TypeName, tx.enclosingDeclaration);
    return tx.Transformer.Visitor().VisitEachChild(Ꮡinput.of(ast.TypeReferenceNode.ᏑNodeWithTypeArgumentsBase).of(ast.NodeWithTypeArgumentsBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> transformExpressionWithTypeArguments⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ExpressionWithTypeArguments> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (ast.IsEntityName(input.Expression) || ast.IsEntityNameExpression(input.Expression)) {
        tx.checkEntityNameVisibility(input.Expression, tx.enclosingDeclaration);
    }
    return tx.Transformer.Visitor().VisitEachChild(Ꮡinput.of(ast.ExpressionWithTypeArguments.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static partial ж<ast.Node> transformTypeParameterDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.TypeParameterDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (isPrivateMethodTypeParameter(tx.host, Ꮡinput) && (input.DefaultType != nil || input.Constraint != nil)) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = Ꮡinput.of(ast.TypeParameterDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ3 = input.Name();
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateTypeParameterDeclaration(
            Ꮡinput,
            evalᴛ2,
            evalᴛ3,
            nil,
            input.Expression,
            nil);
    }
    return tx.Transformer.Visitor().VisitEachChild(Ꮡinput.of(ast.TypeParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> transformVariableDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.VariableDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (tx.state.currentSourceFile.CommonJSModuleIndicator != nil && ast.IsVariableDeclarationInitializedToRequire(Ꮡinput.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        return tx.transformCjsRequireVariableDeclaration(Ꮡinput);
    }
    if (ast.IsBindingPattern(input.Name()) && hasAnyBindingInitializers(ref (input.Name().AsBindingPattern()).DerefOrNull())) {
        return tx.recreateBindingPattern(input.Name().AsBindingPattern());
    }
    tx.suppressNewDiagnosticContexts = true;
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = input.Name();
    var evalᴛ3 = tx.bindingNameVisitor.VisitNode(evalᴛ2);
    var evalᴛ4 = Ꮡinput.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.ensureType(evalᴛ4, false);
    var evalᴛ6 = Ꮡinput.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ7 = tx.ensureNoInitializer(evalᴛ6);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclaration(
        Ꮡinput,
        evalᴛ3,
        nil,
        evalᴛ5,
        evalᴛ7);
}

internal static bool hasAnyBindingInitializers(ref ast.BindingPattern bindingPattern) {
    foreach (var (_, elem) in range(bindingPattern.Elements.Nodes)) {
        if (!ast.IsBindingElement(elem)) {
            continue;
        }
        var e = elem.AsBindingElement();
        if ((~e).Initializer != nil) {
            return true;
        }
        if (e.Name() != nil && ast.IsBindingPattern(e.Name()) && hasAnyBindingInitializers(ref (e.Name().AsBindingPattern()).DerefOrNull())) {
            return true;
        }
    }
    return false;
}

internal static ж<ast.Node> transformCjsRequireVariableDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.VariableDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var specifier = tx.rewriteModuleSpecifier(Ꮡinput.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), (~input.Initializer.AsCallExpression()).Arguments.Nodes[0]);
    if (ast.IsIdentifier(input.Name())) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = input.Name();
        var evalᴛ3 = tx.Transformer.Factory();
        var evalᴛ4 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewExternalModuleReference(specifier);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewImportEqualsDeclaration(nil, false, evalᴛ2, evalᴛ4);
    } else if (ast.IsArrayBindingPattern(input.Name())) {
        return default;
    } else {
        var b = input.Name().AsBindingPattern();
        slice<ж<ast.Node>> importSpecifiers = default;
        foreach (var (_, elem) in range((~b).Elements.Nodes)) {
            if (!ast.IsIdentifier(elem.Name())) {
                continue;
            }
            var evalᴛ5 = tx.Transformer.Factory();
            var evalᴛ6 = elem.PropertyName();
            var evalᴛ7 = elem.Name();
            importSpecifiers = append(importSpecifiers, evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewImportSpecifier(false, evalᴛ6, evalᴛ7));
        }
        var evalᴛ8 = tx.Transformer.Factory();
        var evalᴛ9 = tx.Transformer.Factory();
        var evalᴛ10 = tx.Transformer.Factory();
        var evalᴛ11 = tx.Transformer.Factory();
        var evalᴛ12 = evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(importSpecifiers);
        var evalᴛ13 = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewNamedImports(evalᴛ12);
        var evalᴛ14 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewImportClause(
            ast.KindUnknown,
            nil,
            evalᴛ13);
        return evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewImportDeclaration(
            nil,
            evalᴛ14,
            specifier,
            nil);
    }
}

internal static ж<ast.Node> recreateBindingPattern⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.BindingPattern> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    slice<ж<ast.Node>> results = default;
    foreach (var (_, elem) in range(input.Elements.Nodes)) {
        var result = tx.recreateBindingElement(elem.AsBindingElement());
        if (result == nil) {
            continue;
        }
        if (result.Kind == ast.KindSyntaxList) {
            results = appendꓸꓸꓸ(results, (~result.AsSyntaxList()).Children);
        } else {
            results = append(results, result);
        }
    }
    if (len(results) == 0) {
        return default;
    }
    if (len(results) == 1) {
        return results[0];
    }
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList(results);
}

internal static ж<ast.Node> recreateBindingElement⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.BindingElement> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (e.Name() == nil) {
        return default;
    }
    var evalᴛ1 = Ꮡe.of(ast.BindingElement.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    if (!getBindingNameVisible(tx.resolver, evalᴛ1)) {
        return default;
    }
    if (ast.IsBindingPattern(e.Name())) {
        return tx.recreateBindingPattern(e.Name().AsBindingPattern());
    }
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = e.Name();
    var evalᴛ4 = Ꮡe.of(ast.BindingElement.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.ensureType(evalᴛ4, false);
    return evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
        evalᴛ3,
        nil,
        evalᴛ5,
        nil);
}

internal static partial ж<ast.Node> transformIndexSignatureDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.IndexSignatureDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var t = tx.Transformer.Visitor().Visit(input.Type);
    if (t == nil) {
        t = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordTypeNode(ast.KindAnyKeyword);
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.IndexSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = Ꮡinput.of(ast.IndexSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.updateParamList(evalᴛ4, input.Parameters);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateIndexSignatureDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ5,
        t);
}

internal static ж<ast.Node> transformCallSignatureDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.CallSignatureDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.CallSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureTypeParams(evalᴛ2, input.TypeParameters);
    var evalᴛ4 = Ꮡinput.of(ast.CallSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.updateParamList(evalᴛ4, input.Parameters);
    var evalᴛ6 = Ꮡinput.of(ast.CallSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ7 = tx.ensureType(evalᴛ6, false);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateCallSignatureDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ5,
        evalᴛ7);
}

internal static ж<ast.Node> transformPropertySignatureDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.PropertySignatureDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (ast.IsPrivateIdentifier(input.Name())) {
        return default;
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.PropertySignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = input.Name();
    var evalᴛ5 = Ꮡinput.of(ast.PropertySignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ6 = tx.ensureType(evalᴛ5, false);
    var evalᴛ7 = Ꮡinput.of(ast.PropertySignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ8 = tx.ensureNoInitializer(evalᴛ7);
    var result = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePropertySignatureDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ4,
        input.PostfixToken,
        evalᴛ6,
        evalᴛ8);
    tx.preservePartialJsDoc(result, Ꮡinput.of(ast.PropertySignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return result;
}

internal static ж<ast.Node> transformPropertyDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.PropertyDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (ast.IsPrivateIdentifier(input.Name())) {
        return default;
    }
    var postfixToken = input.PostfixToken;
    if (postfixToken != nil && postfixToken.Kind == ast.KindExclamationToken) {
        postfixToken = default;
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.PropertyDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = input.Name();
    var evalᴛ5 = Ꮡinput.of(ast.PropertyDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ6 = tx.ensureType(evalᴛ5, false);
    var evalᴛ7 = Ꮡinput.of(ast.PropertyDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ8 = tx.ensureNoInitializer(evalᴛ7);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePropertyDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ4,
        postfixToken,
        evalᴛ6,
        evalᴛ8);
}

internal static partial ж<ast.Node> transformSetAccessorDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.SetAccessorDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (ast.IsPrivateIdentifier(input.Name())) {
        return default;
    }

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = input.Name();
    var evalᴛ5 = Ꮡinput.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ6 = tx.Transformer.EmitContext();
    var evalᴛ7 = Ꮡinput.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ8 = evalᴛ6.ParseNode(evalᴛ7);
    var evalᴛ9 = tx.host.GetEffectiveDeclarationFlags(evalᴛ8, ast.ModifierFlagsPrivate);
    var evalᴛ10 = tx.updateAccessorParamList(evalᴛ5, evalᴛ9 != 0);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSetAccessorDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ4,
        nil,
        evalᴛ10,
        nil,
        nil,
        nil);
}

internal static partial ж<ast.Node> transformGetAccesorDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.GetAccessorDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (ast.IsPrivateIdentifier(input.Name())) {
        return default;
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = input.Name();
    var evalᴛ5 = Ꮡinput.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ6 = tx.Transformer.EmitContext();
    var evalᴛ7 = Ꮡinput.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ8 = evalᴛ6.ParseNode(evalᴛ7);
    var evalᴛ9 = tx.host.GetEffectiveDeclarationFlags(evalᴛ8, ast.ModifierFlagsPrivate);
    var evalᴛ10 = tx.updateAccessorParamList(evalᴛ5, evalᴛ9 != 0);
    var evalᴛ11 = Ꮡinput.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ12 = tx.ensureType(evalᴛ11, false);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateGetAccessorDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ4,
        nil,
        evalᴛ10,
        evalᴛ12,
        nil,
        nil);
}

internal static ж<astꓸParameterList> updateAccessorParamList⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡinput, bool isPrivate) {
    ref var input = ref Ꮡinput.DerefOrNull();

    slice<ж<ast.Node>> newParams = default;
    if (!isPrivate) {
        var thisParam = ast.GetThisParameter(Ꮡinput);
        if (thisParam != nil) {
            newParams = append(newParams, tx.ensureParameter(thisParam.AsParameterDeclaration()));
        }
    }
    if (ast.IsSetAccessorDeclaration(Ꮡinput)) {
        ж<ast.Node> valueParam = default;
        if (!isPrivate) {
            if (len(newParams) == 1 && len((~input.AsSetAccessorDeclaration()).Parameters.Nodes) >= 2) {
                valueParam = tx.ensureParameter((~input.AsSetAccessorDeclaration()).Parameters.Nodes[1].AsParameterDeclaration());
            } else if (len(newParams) == 0 && len((~input.AsSetAccessorDeclaration()).Parameters.Nodes) >= 1) {
                valueParam = tx.ensureParameter((~input.AsSetAccessorDeclaration()).Parameters.Nodes[0].AsParameterDeclaration());
            }
        }
        if (valueParam == nil) {
            ж<ast.Node> t = default;
            if (!isPrivate) {
                t = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordTypeNode(ast.KindAnyKeyword);
            }
            var evalᴛ1 = tx.Transformer.Factory();
            var evalᴛ2 = tx.Transformer.Factory();
            var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("value");
            valueParam = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewParameterDeclaration(
                nil,
                nil,
                evalᴛ3,
                nil,
                t,
                nil);
        }
        newParams = append(newParams, valueParam);
    }
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(newParams);
}

internal static ж<ast.Node> transformConstructorDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ConstructorDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.ConstructorDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = Ꮡinput.of(ast.ConstructorDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.updateParamList(evalᴛ4, input.Parameters);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateConstructorDeclaration(
        Ꮡinput,
        evalᴛ3,
        nil,
        evalᴛ5,
        nil,
        nil,
        nil);
}

internal static ж<ast.Node> transformConstructSignatureDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ConstructSignatureDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.ConstructSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureTypeParams(evalᴛ2, input.TypeParameters);
    var evalᴛ4 = Ꮡinput.of(ast.ConstructSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.updateParamList(evalᴛ4, input.Parameters);
    var evalᴛ6 = Ꮡinput.of(ast.ConstructSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ7 = tx.ensureType(evalᴛ6, false);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateConstructSignatureDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ5,
        evalᴛ7);
}

internal static ж<ast.Node> omitPrivateMethodType⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    if (input.Symbol() != nil && len(input.Symbol().Declarations) > 0 && input.Symbol().Declarations[0] != Ꮡinput) {
        return default;
    }
    ж<ast.Node> result = default;
    if (ast.IsMethodSignatureDeclaration(Ꮡinput)) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.ensureModifiers(Ꮡinput);
        var evalᴛ3 = input.Name();
        result = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertySignatureDeclaration(
            evalᴛ2,
            evalᴛ3,
            nil,
            nil,
            nil);
    } else {
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = tx.ensureModifiers(Ꮡinput);
        var evalᴛ6 = input.Name();
        result = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyDeclaration(
            evalᴛ5,
            evalᴛ6,
            nil,
            nil,
            nil);
    }
    tx.preserveJsDoc(result, Ꮡinput);
    return result;
}

internal static partial ж<ast.Node> transformMethodSignatureDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.MethodSignatureDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.EmitContext();
    var evalᴛ2 = Ꮡinput.of(ast.MethodSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = evalᴛ1.ParseNode(evalᴛ2);
    if (tx.host.GetEffectiveDeclarationFlags(evalᴛ3, ast.ModifierFlagsPrivate) != 0) {
        return tx.omitPrivateMethodType(Ꮡinput.of(ast.MethodSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    } else if (ast.IsPrivateIdentifier(input.Name())) {
        return default;
    } else {
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = Ꮡinput.of(ast.MethodSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ6 = tx.ensureModifiers(evalᴛ5);
        var evalᴛ7 = input.Name();
        var evalᴛ8 = Ꮡinput.of(ast.MethodSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ9 = tx.ensureTypeParams(evalᴛ8, input.TypeParameters);
        var evalᴛ10 = Ꮡinput.of(ast.MethodSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ11 = tx.updateParamList(evalᴛ10, input.Parameters);
        var evalᴛ12 = Ꮡinput.of(ast.MethodSignatureDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ13 = tx.ensureType(evalᴛ12, false);
        return evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateMethodSignatureDeclaration(
            Ꮡinput,
            evalᴛ6,
            evalᴛ7,
            input.PostfixToken,
            evalᴛ9,
            evalᴛ11,
            evalᴛ13);
    }
}

internal static partial ж<ast.Node> transformMethodDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.MethodDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.EmitContext();
    var evalᴛ2 = Ꮡinput.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = evalᴛ1.ParseNode(evalᴛ2);
    if (tx.host.GetEffectiveDeclarationFlags(evalᴛ3, ast.ModifierFlagsPrivate) != 0) {
        return tx.omitPrivateMethodType(Ꮡinput.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    } else if (ast.IsPrivateIdentifier(input.Name())) {
        return default;
    } else {
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = Ꮡinput.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ6 = tx.ensureModifiers(evalᴛ5);
        var evalᴛ7 = input.Name();
        var evalᴛ8 = Ꮡinput.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ9 = tx.ensureTypeParams(evalᴛ8, input.TypeParameters);
        var evalᴛ10 = Ꮡinput.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ11 = tx.updateParamList(evalᴛ10, input.Parameters);
        var evalᴛ12 = Ꮡinput.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ13 = tx.ensureType(evalᴛ12, false);
        return evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateMethodDeclaration(
            Ꮡinput,
            evalᴛ6,
            nil,
            evalᴛ7,
            input.PostfixToken,
            evalᴛ9,
            evalᴛ11,
            evalᴛ13,
            nil,
            nil);
    }
}

internal static ж<ast.Node> visitDeclarationStatements⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();

    if (tx.shouldStripInternal(Ꮡinput)) {
        return default;
    }
    switch (input.Kind) {
    case var ᴛ when ᴛ == ast.KindExportDeclaration: {
        if (ast.IsSourceFile(input.Parent)) {
            tx.resultHasExternalModuleIndicator = true;
        }
        tx.resultHasScopeMarker = true;
        var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ2 = input.AsExportDeclaration();
        var evalᴛ3 = input.Modifiers();
        var evalᴛ4 = input.IsTypeOnly();
        var evalᴛ5 = input.AsExportDeclaration();
        var evalᴛ6 = input.ModuleSpecifier();
        var evalᴛ7 = tx.rewriteModuleSpecifier(Ꮡinput, evalᴛ6);
        var evalᴛ8 = input.AsExportDeclaration();
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateExportDeclaration(
            evalᴛ2,
            evalᴛ3,
            evalᴛ4,
            evalᴛ5.ExportClause,
            evalᴛ7,
            (~evalᴛ8).Attributes);
    }
    case var ᴛ when ᴛ == ast.KindExportAssignment: {
        return Ꮡtx.transformExportAssignment(Ꮡinput, Ꮡinput, input.Expression(), input.AsExportAssignment().IsExportEquals);
    }
    default: {
        var id = ast.GetNodeId(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext().MostOriginal(Ꮡinput));
        if (tx.lateStatementReplacementMap[id] == nil) {
            var evalᴛ9 = Ꮡtx.transformTopLevelDeclaration(Ꮡinput);
            tx.lateStatementReplacementMap[id] = evalᴛ9;
        }
        return Ꮡinput;
    }}

}

internal static partial ж<ast.Node> tryGetNameOfAssignedExpression⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡunwrapped) {
    ref var unwrapped = ref Ꮡunwrapped.DerefOrNull();

    ж<ast.Node> nameNode = default;
    @string nameText = default;
    if (!ast.IsPropertyAccessExpression(Ꮡunwrapped) && unwrapped.Name() != nil) {
        nameText = unwrapped.Name().Text();
    } else if (ast.IsIdentifier(Ꮡunwrapped)) {
        nameText = unwrapped.Text();
    }
    if (nameText != ""u8 && nameText != "default"u8) {
        if (tx.resolver.IsNameResolvable(tx.enclosingDeclaration, nameText)) {
            nameNode = tx.Transformer.Factory().NewUniqueNameEx(nameText, new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
        } else {
            nameNode = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(nameText);
        }
    }
    return nameNode;
}

internal static ж<ast.Node> getNameOfExportedAssignedExpression⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> unwrapped, bool isExportEquals) {
    var nameNode = tx.tryGetNameOfAssignedExpression(unwrapped);
    if (nameNode == nil) {
        if (isExportEquals && ast.IsSourceFileJS(tx.state.currentSourceFile)) {
            nameNode = tx.Transformer.Factory().NewUniqueNameEx("_exports", new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
        } else {
            nameNode = tx.Transformer.Factory().NewUniqueNameEx("_default", new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
        }
    }
    tx.cjsExportAssignmentName = nameNode;
    return nameNode;
}

internal static ж<ast.Node> transformExportAssignment⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput, ж<ast.Node> Ꮡassignment, ж<ast.Node> expression, bool isExportEquals) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();
    ref var assignment = ref Ꮡassignment.DerefOrNull();

    if (ast.IsSourceFile(input.Parent)) {
        tx.resultHasExternalModuleIndicator = true;
    }
    tx.resultHasScopeMarker = true;
    if (ast.IsIdentifier(expression) && (ast.IsSourceFile(input.Parent) || ast.IsModuleBlock(input.Parent))) {
        var exportAssignmentΔ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportAssignment(nil, isExportEquals, nil, expression);
        tx.preserveJsDoc(exportAssignmentΔ1, Ꮡinput);
        return exportAssignmentΔ1;
    }

    var unwrapped = ast.SkipOuterExpressions(expression, ast.OEKExpressionTypePassthrough);
    var newId = tx.getNameOfExportedAssignedExpression(unwrapped, isExportEquals);
    if (ast.IsClassExpression(unwrapped)) {
        slice<ж<ast.Node>> mods = default;
        if (tx.needsDeclare) {
            mods = append(mods, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword));
        }
        var classDecl = Ꮡtx.transformClassExpressionToDeclaration(unwrapped, newId, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(mods));
        tx.preserveJsDoc(classDecl, Ꮡinput);
        var exportAssignmentΔ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportAssignment(nil, isExportEquals, nil, newId);
        tx.removeAllComments(exportAssignmentΔ2);
        return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList([exportAssignmentΔ2, classDecl]);
    } else if (ast.IsFunctionLike(unwrapped)) {
        slice<ж<ast.Node>> mods = default;
        if (tx.needsDeclare) {
            mods = append(mods, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword));
        }
        var fullSignatureType = assignment.Type();
        var funcDecl = tx.transformFunctionLikeToDeclaration(unwrapped, newId, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(mods), fullSignatureType);
        tx.preserveJsDoc(funcDecl, Ꮡinput);
        var exportAssignmentΔ3 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportAssignment(nil, isExportEquals, nil, newId);
        tx.removeAllComments(exportAssignmentΔ3);
        return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList([exportAssignmentΔ3, funcDecl]);
    }

    tx.state.getSymbolAccessibilityDiagnostic = [GoFunc("(*DeclarationTransformer).transformExportAssignment.func1")] (printer.SymbolAccessibilityResult _) => Ꮡ(new SymbolAccessibilityDiagnostic(
            diagnosticMessage: diagnostics.Default_export_of_the_module_has_or_is_using_private_name_0,
            errorNode: Ꮡinput
        ));
    tx.cjsExportAssignmentName = newId;
    tx.tracker.PushErrorFallbackNode(Ꮡassignment);
    ж<ast.Node> type_ = default, initializer = default;
    if (ast.IsPrimitiveLiteralValue(unwrapParenthesizedExpression(expression), true)) {
        var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext();
        var evalᴛ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext();
        var evalᴛ3 = evalᴛ2.ParseNode(Ꮡassignment);
        initializer = tx.resolver.CreateLiteralConstValue(evalᴛ1, evalᴛ3, new SymbolTrackerImplжSymbolTracker(tx.tracker));
    }
    if (initializer == nil) {
        type_ = tx.ensureType(Ꮡassignment, false);
    }
    var varDecl = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(newId, nil, type_, initializer);
    tx.tracker.PopErrorFallbackNode();
    ж<ast.ModifierList> modList = default;
    if (tx.needsDeclare) {
        var evalᴛ4 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ5 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword);
        modList = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([evalᴛ6]));
    } else {
        modList = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList([]);
    }
    var evalᴛ7 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ8 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ9 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ10 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([varDecl]);
    var evalᴛ11 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ10, ast.NodeFlagsConst);
    var statement = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(modList, evalᴛ11);
    var exportAssignment = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportAssignment(nil, isExportEquals, nil, newId);
    tx.preserveJsDoc(statement, Ꮡinput);
    return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList([statement, exportAssignment]);
}

internal static ж<ast.Node> transformFunctionLikeToDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡunwrapped, ж<ast.Node> funcName, ж<ast.ModifierList> mods, ж<ast.Node> fullSignatureType) {
    ref var unwrapped = ref Ꮡunwrapped.DerefOrNull();

    var d = unwrapped.FunctionLikeData();
    var sig = d.FullSignature;
    if (sig == nil) {
        sig = fullSignatureType;
    }
    if (sig == nil) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.ensureTypeParams(Ꮡunwrapped, d.TypeParameters);
        var evalᴛ3 = tx.updateParamList(Ꮡunwrapped, d.Parameters);
        var evalᴛ4 = tx.ensureType(Ꮡunwrapped, false);
        var evalᴛ5 = tx.Transformer.Visitor();
        var evalᴛ6 = evalᴛ5.VisitNode(sig);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewFunctionDeclaration(
            mods,
            nil,
            funcName,
            evalᴛ2,
            evalᴛ3,
            evalᴛ4,
            evalᴛ6,
            nil);
    } else {
        var evalᴛ7 = tx.Transformer.Factory();
        var evalᴛ8 = tx.Transformer.Factory();
        var evalᴛ9 = tx.Transformer.Factory();
        var evalᴛ10 = tx.Transformer.Factory();
        var evalᴛ11 = tx.Transformer.Visitor();
        var evalᴛ12 = evalᴛ11.VisitNode(sig);
        var evalᴛ13 = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(funcName, nil, evalᴛ12, nil);
        var evalᴛ14 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([evalᴛ13]));
        var evalᴛ15 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ14, ast.NodeFlagsConst);
        return evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
            mods,
            evalᴛ15);
    }
}

internal static partial ж<ast.Node> transformBinaryExpressionToExportDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡinput, ж<ast.Node> Ꮡname) {
    ref var input = ref Ꮡinput.DerefOrNull();
    ref var name = ref Ꮡname.DerefOrNull();

    var propertyName = input.AsBinaryExpression().Right;

    var evalᴛ1 = tx.resolver.IsEntityNameVisible(propertyName, tx.enclosingDeclaration);
    tx.tracker.handleSymbolAccessibilityError(evalᴛ1);

    if (ast.IsIdentifier(Ꮡname) && propertyName.Text() == name.Text()) {
        propertyName = default;
    }

    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = tx.Transformer.Factory();
    var evalᴛ4 = tx.Transformer.Factory();
    var evalᴛ5 = tx.Transformer.Factory();
    var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportSpecifier(false, propertyName, Ꮡname);
    var evalᴛ7 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([evalᴛ6]));
    var evalᴛ8 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewNamedExports(evalᴛ7);
    return evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportDeclaration(
        nil,
        false,
        evalᴛ8,
        nil,
        nil);
}

internal static ж<ast.Node> transformCommonJSExport⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> input, ж<ast.Node> name) {
    ref var tx = ref Ꮡtx.DerefOrNull();

    var res = Ꮡtx.transformCommonJSExportWorker(input, name);
    if (res == nil) {
        return res;
    }
    return tx.wrapInCJSExportNamespace(res);
}

internal static ж<ast.Node> transformCommonJSExportWorker⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput, ж<ast.Node> Ꮡname) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();
    ref var name = ref Ꮡname.DerefOrNull();

    @string nameText = default;
    if (ast.IsIdentifier(Ꮡname) || ast.IsStringLiteral(Ꮡname)) {
        nameText = name.Text();
    }
    if (Ꮡtx.ᏑwitnessedCjsExports.Has(nameText) && nameText != ""u8) {
        return default;
    }
    tx.witnessedCjsExports.Add(nameText);
    tx.resultHasExternalModuleIndicator = true;
    tx.resultHasScopeMarker = true;
    if (isCommonJSAliasExport(Ꮡinput) && ast.IsExpressionStatement(input.Parent) && ast.IsSourceFile(input.Parent.Parent)) {
        return tx.transformBinaryExpressionToExportDeclaration(Ꮡinput, Ꮡname);
    }

    if (ast.IsBinaryExpression(Ꮡinput)) {
        {
            var rhs = unwrapParenthesizedExpression(input.AsBinaryExpression().Right); if (ast.IsClassExpression(rhs)) {
                var ce = rhs.AsClassExpression();
                var classExprName = ce.Name();
                var hasExprName = classExprName != nil && len(classExprName.Text()) > 0;

                if (hasExprName) {
                    var evalᴛ1 = rhs.Symbol();
                    tx.tracker.watchedClassSymbol = evalᴛ1;
                    tx.tracker.classSymbolTracked = false;
                    defer([GoFunc("(*DeclarationTransformer).transformCommonJSExportWorker.func1")] () => {
                        Ꮡtx.Value.tracker.watchedClassSymbol = default;
                        Ꮡtx.Value.tracker.classSymbolTracked = false;
                    }, ref ᒐ);

                    var evalᴛ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ3 = classExprName.Text();
                    var classNameΔ1 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(evalᴛ3);
                    var classMods = slice<ж<ast.Node>>([Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindExportKeyword)]);
                    var classDeclΔ1 = Ꮡtx.transformClassExpressionToDeclaration(rhs, classNameΔ1, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(classMods));
                    tx.preserveJsDoc(classDeclΔ1, Ꮡinput);

                    var namesDiffer = !ast.IsIdentifier(Ꮡname) || classExprName.Text() != name.Text();
                    var needsIsolation = namesDiffer || tx.tracker.classSymbolTracked;

                    if (needsIsolation) {
                        var nsName = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewUniqueNameEx("_ns", new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
                        slice<ж<ast.Node>> nsMods = default;
                        if (tx.needsDeclare) {
                            nsMods = append(nsMods, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword));
                        }
                        var evalᴛ4 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                        var evalᴛ5 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                        var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(nsMods);
                        var evalᴛ7 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                        var evalᴛ8 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                        var evalᴛ9 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([classDeclΔ1]);
                        var evalᴛ10 = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleBlock(evalᴛ9);
                        var nsDecl = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleDeclaration(
                            evalᴛ6,
                            ast.KindNamespaceKeyword,
                            nsName,
                            nil,
                            evalᴛ10);

                        @string aliasBase = "_exported";
                        @string nameTextΔ1 = name.Text(); if (ast.IsIdentifier(Ꮡname) && scanner.IsIdentifierText("_"u8 + nameTextΔ1, core.LanguageVariantStandard)) {
                            aliasBase = "_"u8 + nameTextΔ1;
                        }
                        var importAlias = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewUniqueNameEx(aliasBase, new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
                        var qualifiedName = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewQualifiedName(nsName, classNameΔ1);
                        var importDecl = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewImportEqualsDeclaration(nil, false, importAlias, qualifiedName);

                        var exportSpecifier = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportSpecifier(false, importAlias, Ꮡname);
                        var evalᴛ11 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                        var evalᴛ12 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                        var evalᴛ13 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                        var evalᴛ14 = evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([exportSpecifier]);
                        var evalᴛ15 = evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewNamedExports(evalᴛ14);
                        var exportDecl = evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportDeclaration(nil, false, evalᴛ15, nil, nil);
                        tx.removeAllComments(exportDecl);

                        return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList(append(slice<ж<ast.Node>>([nsDecl, importDecl]), exportDecl));
                    }

                    slice<ж<ast.Node>> modsΔ1 = default;
                    modsΔ1 = append(modsΔ1, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindExportKeyword));
                    if (tx.needsDeclare) {
                        modsΔ1 = append(modsΔ1, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword));
                    }
                    var evalᴛ16 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ17 = classDeclΔ1.AsClassDeclaration();
                    var evalᴛ18 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ19 = evalᴛ18.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(modsΔ1);
                    var evalᴛ20 = classDeclΔ1.AsClassDeclaration();
                    var evalᴛ21 = evalᴛ20.Name();
                    var evalᴛ22 = classDeclΔ1.AsClassDeclaration();
                    var evalᴛ23 = classDeclΔ1.AsClassDeclaration();
                    var evalᴛ24 = classDeclΔ1.AsClassDeclaration();
                    classDeclΔ1 = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassDeclaration(
                        evalᴛ17,
                        evalᴛ19,
                        evalᴛ21,
                        (~evalᴛ22).TypeParameters,
                        evalᴛ23.HeritageClauses,
                        (~evalᴛ24).Members);
                    return classDeclΔ1;
                }
                slice<ж<ast.Node>> mods = default;
                mods = append(mods, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindExportKeyword));
                if (tx.needsDeclare) {
                    mods = append(mods, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword));
                }
                var className = Ꮡname;
                if (!ast.IsIdentifier(className)) {
                    className = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewUniqueNameEx("_class", new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
                }
                var classDecl = Ꮡtx.transformClassExpressionToDeclaration(rhs, className, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(mods));
                tx.preserveJsDoc(classDecl, Ꮡinput);
                if (!ast.IsIdentifier(Ꮡname)) {
                    var evalᴛ25 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ26 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ27 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ28 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ29 = evalᴛ28.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportSpecifier(false, className, Ꮡname);
                    var evalᴛ30 = evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([evalᴛ29]));
                    var evalᴛ31 = evalᴛ26.of(printer.NodeFactory.ᏑΔNodeFactory).NewNamedExports(evalᴛ30);
                    var exportDecl = evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportDeclaration(nil, false, evalᴛ31, nil, nil);
                    tx.removeAllComments(exportDecl);
                    return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList([classDecl, exportDecl]);
                }
                return classDecl;
            }
        }
    }

    if (ast.IsIdentifier(Ꮡname)) {
        if (name.Text() == "default"u8) {
            var newIdΔ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewUniqueNameEx("_default", new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
            tx.state.getSymbolAccessibilityDiagnostic = [GoFunc("(*DeclarationTransformer).transformCommonJSExportWorker.func2")] (printer.SymbolAccessibilityResult _) => Ꮡ(new SymbolAccessibilityDiagnostic(
                    diagnosticMessage: diagnostics.Default_export_of_the_module_has_or_is_using_private_name_0,
                    errorNode: Ꮡinput
                ));
            tx.tracker.PushErrorFallbackNode(Ꮡinput);
            var type_Δ1 = tx.ensureType(Ꮡinput, false);
            var varDeclΔ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(newIdΔ1, nil, type_Δ1, nil);
            tx.tracker.PopErrorFallbackNode();
            ж<ast.ModifierList> modListΔ1 = default;
            if (tx.needsDeclare) {
                var evalᴛ32 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ33 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ34 = evalᴛ33.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword);
                modListΔ1 = evalᴛ32.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([evalᴛ34]));
            } else {
                modListΔ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList([]);
            }
            var evalᴛ35 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ36 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ37 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ38 = evalᴛ37.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([varDeclΔ1]);
            var evalᴛ39 = evalᴛ36.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ38, ast.NodeFlagsConst);
            var statementΔ1 = evalᴛ35.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(modListΔ1, evalᴛ39);

            var evalᴛ40 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ41 = input.Modifiers();
            var assignmentΔ1 = evalᴛ40.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportAssignment(evalᴛ41, false, nil, newIdΔ1);
            tx.preserveJsDoc(statementΔ1, Ꮡinput);
            tx.removeAllComments(assignmentΔ1);
            return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList([statementΔ1, assignmentΔ1]);
        } else if (tx.host.GetEmitResolver().GetReferencedValueDeclaration(Ꮡname) == Ꮡinput || tx.host.GetEmitResolver().GetReferencedValueDeclaration(Ꮡname) == nil) {
            tx.tracker.PushErrorFallbackNode(Ꮡinput);
            var type_Δ2 = tx.ensureType(Ꮡinput, false);
            var varDeclΔ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(Ꮡname, nil, type_Δ2, nil);
            tx.tracker.PopErrorFallbackNode();
            ж<ast.ModifierList> modListΔ2 = default;
            if (tx.needsDeclare) {
                var evalᴛ42 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ43 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ44 = evalᴛ43.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindExportKeyword);
                var evalᴛ45 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ46 = evalᴛ45.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword);
                modListΔ2 = evalᴛ42.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([evalᴛ44, evalᴛ46]));
            } else {
                var evalᴛ47 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ48 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ49 = evalᴛ48.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindExportKeyword);
                modListΔ2 = evalᴛ47.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([evalᴛ49]));
            }
            var evalᴛ50 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ51 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ52 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ53 = evalᴛ52.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([varDeclΔ2]);
            var evalᴛ54 = evalᴛ51.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ53, ast.NodeFlagsNone);
            return evalᴛ50.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(modListΔ2, evalᴛ54);
        }
    }
    var newId = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewUniqueNameEx("_exported", new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
    tx.state.getSymbolAccessibilityDiagnostic = [GoFunc("(*DeclarationTransformer).transformCommonJSExportWorker.func3")] (printer.SymbolAccessibilityResult _) => Ꮡ(new SymbolAccessibilityDiagnostic(
            diagnosticMessage: diagnostics.Default_export_of_the_module_has_or_is_using_private_name_0,
            errorNode: Ꮡinput
        ));
    tx.tracker.PushErrorFallbackNode(Ꮡinput);
    var type_ = tx.ensureType(Ꮡinput, false);
    var varDecl = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(newId, nil, type_, nil);
    tx.tracker.PopErrorFallbackNode();
    ж<ast.ModifierList> modList = default;
    if (tx.needsDeclare) {
        var evalᴛ55 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ56 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ57 = evalᴛ56.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword);
        modList = evalᴛ55.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([evalᴛ57]));
    } else {
        modList = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList([]);
    }
    var evalᴛ58 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ59 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ60 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ61 = evalᴛ60.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([varDecl]);
    var evalᴛ62 = evalᴛ59.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ61, ast.NodeFlagsConst);
    var statement = evalᴛ58.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(modList, evalᴛ62);

    var evalᴛ63 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ64 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ65 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ66 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ67 = evalᴛ66.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportSpecifier(false, newId, Ꮡname);
    var evalᴛ68 = evalᴛ65.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([evalᴛ67]));
    var evalᴛ69 = evalᴛ64.of(printer.NodeFactory.ᏑΔNodeFactory).NewNamedExports(evalᴛ68);
    var assignment = evalᴛ63.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportDeclaration(nil, false, evalᴛ69, nil, nil);
    tx.preserveJsDoc(statement, Ꮡinput);
    tx.removeAllComments(assignment);
    return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList([statement, assignment]);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> wrapInCJSExportNamespace⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡcontent) {
    ref var content = ref Ꮡcontent.DerefOrNull();

    if (tx.cjsExportAssignmentName == nil) {
        return Ꮡcontent;
    }
    var nsName = tx.cjsExportAssignmentName;
    slice<ж<ast.Node>> members = default;
    if (content.Kind == ast.KindSyntaxList) {
        members = content.AsSyntaxList().Value.Children;
    } else {
        members = [Ꮡcontent];
    }
    slice<ж<ast.Node>> nsMods = default;
    if (tx.needsDeclare) {
        nsMods = append(nsMods, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword));
    }
    (members, _) = tx.declareStrippingVisitor.VisitSlice(members);
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(nsMods);
    var evalᴛ4 = tx.Transformer.Factory();
    var evalᴛ5 = tx.Transformer.Factory();
    var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(members);
    var evalᴛ7 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleBlock(evalᴛ6);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleDeclaration(
        evalᴛ3,
        ast.KindNamespaceKeyword,
        nsName,
        nil,
        evalᴛ7);
}

internal static bool isCommonJSAliasExport(ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsBinaryExpression(Ꮡnode) && ast.IsIdentifier(node.AsBinaryExpression().Right)) {
        var symbol = node.Symbol(); if (symbol != nil && len(symbol.Declarations) == 1) {
            return true;
        }
    }
    return false;
}

internal static ж<ast.Node> transformClassExpressionToDeclaration⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> ᏑclassExpr, ж<ast.Node> className, ж<ast.ModifierList> modifiers) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var classExpr = ref ᏑclassExpr.DerefOrNull();

    var previousEnclosingDeclaration = tx.enclosingDeclaration;
    tx.enclosingDeclaration = ᏑclassExpr;
    var previousInClassExpressionDeclaration = tx.inClassExpressionDeclaration;
    tx.inClassExpressionDeclaration = true;
    var previousEnclosingDeclarationʗ1 = previousEnclosingDeclaration;
    defer([GoFunc("(*DeclarationTransformer).transformClassExpressionToDeclaration.func1")] () => {
        Ꮡtx.Value.enclosingDeclaration = previousEnclosingDeclarationʗ1;
        Ꮡtx.Value.inClassExpressionDeclaration = previousInClassExpressionDeclaration;
    }, ref ᒐ);

    slice<ж<ast.Node>> extraMembers = default;
    if (ast.IsInJSFile(ᏑclassExpr)) {
        extraMembers = Ꮡtx.collectThisPropertyAssignments(ᏑclassExpr);
    }
    var members = tx.buildClassMembers(ᏑclassExpr, extraMembers.ꓸꓸꓸ);
    var typeParameters = tx.ensureTypeParams(ᏑclassExpr, (~classExpr.AsClassExpression()).TypeParameters);
    var heritageClauses = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitNodes(classExpr.AsClassExpression().HeritageClauses);

    return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewClassDeclaration(
        modifiers,
        className,
        typeParameters,
        heritageClauses,
        members);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> rewriteModuleSpecifier⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡparent, ж<ast.Node> input) {
    ref var parent = ref Ꮡparent.DerefOrNull();

    if (input == nil) {
        return default;
    }
    tx.resultHasExternalModuleIndicator = tx.resultHasExternalModuleIndicator || (parent.Kind != ast.KindModuleDeclaration && parent.Kind != ast.KindImportType);
    return input;
}

internal static void preserveJsDoc⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> updated, ж<ast.Node> original) {
    tx.Transformer.EmitContext().AssignCommentRange(updated, original);
}

internal static void preservePartialJsDoc⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> updated, ж<ast.Node> Ꮡoriginal) {
    ref var original = ref Ꮡoriginal.DerefOrNull();

    if ((ast.NodeFlags)(original.Flags & ast.NodeFlagsReparsed) == 0) {
        return;
    }
    var jsdoc = core.FirstOrNil(Ꮡoriginal.EagerJSDoc(ast.GetSourceFileOfNode(Ꮡoriginal)));
    if (jsdoc == nil) {
        return;
    }
    @string description = scanner.GetTextOfJSDocComment(jsdoc.AsJSDoc().Comment);
    if (description == ""u8) {
        return;
    }
    @string comment = "*\n * "u8 + strings.ReplaceAll(description, "\n", "\n * ") + "\n "u8;
    tx.Transformer.EmitContext().AddSyntheticLeadingComment(updated, ast.KindMultiLineCommentTrivia, comment, true);
}

internal static void removeAllComments⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> node) {
    tx.Transformer.EmitContext().AddEmitFlags(node, printer.EFNoComments);
}

internal static partial ж<ast.Node> ensureType⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, bool ignorePrivate) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (!ignorePrivate && ((tx.Transformer.EmitContext()) is var evalᴛ1 && (evalᴛ1.ParseNode(Ꮡnode)) is var evalᴛ2 && tx.host.GetEffectiveDeclarationFlags(evalᴛ2, ast.ModifierFlagsPrivate) != 0)) {
        return default;
    }

    if (tx.shouldPrintWithInitializer(Ꮡnode)) {
        return default;
    }

    if (!ast.IsExportAssignment(Ꮡnode) && !ast.IsBindingElement(Ꮡnode) && node.Type() != nil && (!ast.IsParameterDeclaration(Ꮡnode) || !tx.resolver.RequiresAddingImplicitUndefined(Ꮡnode, nil, tx.enclosingDeclaration))) {
        if (tx.state.currentSourceFile.IsJS()) {
            var jsFlags = declarationEmitNodeBuilderFlags;
            if (tx.inClassExpressionDeclaration) {
                jsFlags &= unchecked((nodebuilder.Flags)~(nodebuilder.Flags)(nodebuilder.FlagsWriteClassExpressionAsTypeLiteral));
            }
            var evalᴛ3 = tx.Transformer.EmitContext();
            var evalᴛ4 = node.Type();
            var res = tx.resolver.TryJSTypeNodeToTypeNode(evalᴛ3, evalᴛ4, tx.enclosingDeclaration, jsFlags, declarationEmitInternalNodeBuilderFlags, new SymbolTrackerImplжSymbolTracker(tx.tracker));
            if (res != nil) {
                return res;
            }
        } else {
            return tx.Transformer.Visitor().Visit(node.Type());
        }
    }

    var oldErrorNameNode = tx.state.errorNameNode;
    var evalᴛ5 = node.Name();
    tx.state.errorNameNode = evalᴛ5;
    GetSymbolAccessibilityDiagnostic oldDiag = default;
    if (!tx.suppressNewDiagnosticContexts) {
        oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
        if (canProduceDiagnostics(Ꮡnode)) {
            var evalᴛ6 = createGetSymbolAccessibilityDiagnosticForNode(Ꮡnode);
            tx.state.getSymbolAccessibilityDiagnostic = evalᴛ6;
        }
    }
    ж<ast.Node> typeNode = default;

    var flags = declarationEmitNodeBuilderFlags;
    if (tx.inClassExpressionDeclaration) {
        flags &= unchecked((nodebuilder.Flags)~(nodebuilder.Flags)(nodebuilder.FlagsWriteClassExpressionAsTypeLiteral));
    }
    if (ast.HasInferredType(Ꮡnode)) {
        var evalᴛ7 = tx.Transformer.EmitContext();
        typeNode = tx.resolver.CreateTypeOfDeclaration(evalᴛ7, Ꮡnode, tx.enclosingDeclaration, flags, declarationEmitInternalNodeBuilderFlags, new SymbolTrackerImplжSymbolTracker(tx.tracker));
    } else if (ast.IsFunctionLike(Ꮡnode)) {
        var evalᴛ8 = tx.Transformer.EmitContext();
        typeNode = tx.resolver.CreateReturnTypeOfSignatureDeclaration(evalᴛ8, Ꮡnode, tx.enclosingDeclaration, flags, declarationEmitInternalNodeBuilderFlags, new SymbolTrackerImplжSymbolTracker(tx.tracker));
    } else {
        debug.AssertNever(Ꮡnode.OrTypedNil());
    }

    tx.state.errorNameNode = oldErrorNameNode;
    if (!tx.suppressNewDiagnosticContexts) {
        tx.state.getSymbolAccessibilityDiagnostic = oldDiag;
    }
    if (typeNode == nil) {
        return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordTypeNode(ast.KindAnyKeyword);
    }
    return typeNode;
}

internal static partial bool shouldPrintWithInitializer⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    return canHaveLiteralInitializer(tx.host, Ꮡnode) && node.Initializer() != nil && ((tx.Transformer.EmitContext()) is var evalᴛ1 && (evalᴛ1.MostOriginal(Ꮡnode)) is var evalᴛ2 && tx.resolver.IsLiteralConstDeclaration(evalᴛ2));
}

internal static partial void checkEntityNameVisibility⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> entityName, ж<ast.Node> enclosingDeclaration) {
    var visibilityResult = tx.resolver.IsEntityNameVisible(entityName, enclosingDeclaration);
    tx.tracker.handleSymbolAccessibilityError(visibilityResult);
}

internal static ж<ast.Node> transformTopLevelDeclaration⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡinput) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();

    if (len(tx.state.lateMarkedStatements) > 0) {
        var evalᴛ1 = core.Filter(tx.state.lateMarkedStatements, [GoFunc("(*DeclarationTransformer).transformTopLevelDeclaration.func1")] (ж<ast.Node> node) => node != Ꮡinput);
        tx.state.lateMarkedStatements = evalᴛ1;
    }
    if (tx.shouldStripInternal(Ꮡinput)) {
        return default;
    }
    if (input.Kind == ast.KindImportEqualsDeclaration) {
        return tx.transformImportEqualsDeclaration(input.AsImportEqualsDeclaration());
    }
    if (input.Kind == ast.KindImportDeclaration || input.Kind == ast.KindJSImportDeclaration) {
        var res = Ꮡtx.transformImportDeclaration(input.AsImportDeclaration());
        if (res != nil && res.Kind != ast.KindImportDeclaration) {
            var resΔ1 = res.Clone(new printer.NodeFactoryжNodeFactoryCoercible(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory()));
            resΔ1.Kind = ast.KindImportDeclaration;
            return resΔ1;
        }
        return res;
    }
    if (ast.IsDeclaration(Ꮡinput) && isDeclarationAndNotVisible(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext(), tx.resolver, Ꮡinput)) {
        return default;
    }

    if (ast.IsFunctionLike(Ꮡinput) && tx.resolver.IsImplementationOfOverload(Ꮡinput)) {
        return default;
    }
    var original = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext().MostOriginal(Ꮡinput);
    var id = ast.GetNodeId(original);
    var (_, isExpandoHost) = tx.expandoHosts[id, ꟷ];
    var (_, hasDeferredExpandoAssignments) = tx.deferredExpandoAssignments[id, ꟷ];
    if (isExpandoHost || hasDeferredExpandoAssignments) {
        return Ꮡtx.createFullExpandoBlock(id);
    }

    var previousEnclosingDeclaration = tx.enclosingDeclaration;
    if (isEnclosingDeclaration(Ꮡinput)) {
        tx.enclosingDeclaration = Ꮡinput;
    }

    var canProduceDiagnostic = canProduceDiagnostics(Ꮡinput);
    var oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
    var oldName = tx.state.errorNameNode;
    if (canProduceDiagnostic) {
        var evalᴛ2 = createGetSymbolAccessibilityDiagnosticForNode(Ꮡinput);
        tx.state.getSymbolAccessibilityDiagnostic = evalᴛ2;
    }
    var saveNeedsDeclare = tx.needsDeclare;

    ж<ast.Node> result = default;
    switch (input.Kind) {
    case var ᴛ when ᴛ == ast.KindTypeAliasDeclaration || ᴛ == ast.KindJSTypeAliasDeclaration: {
        result = tx.transformTypeAliasDeclaration(input.AsTypeAliasDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindInterfaceDeclaration: {
        result = tx.transformInterfaceDeclaration(input.AsInterfaceDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindFunctionDeclaration: {
        result = tx.transformFunctionDeclaration(input.AsFunctionDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindModuleDeclaration: {
        result = Ꮡtx.transformModuleDeclaration(input.AsModuleDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindClassDeclaration: {
        result = Ꮡtx.transformClassDeclaration(input.AsClassDeclaration());
        break;
    }
    case var ᴛ when ᴛ == ast.KindVariableStatement: {
        result = tx.transformVariableStatement(input.AsVariableStatement());
        break;
    }
    case var ᴛ when ᴛ == ast.KindEnumDeclaration: {
        result = Ꮡtx.transformEnumDeclaration(input.AsEnumDeclaration());
        break;
    }
    default: {
        throw panic(fmt.Sprintf("Unhandled top-level node in declaration emit: %q"u8, input.Kind));
        break;
    }}

    tx.enclosingDeclaration = previousEnclosingDeclaration;
    tx.state.getSymbolAccessibilityDiagnostic = oldDiag;
    tx.needsDeclare = saveNeedsDeclare;
    tx.state.errorNameNode = oldName;
    return result;
}

internal static partial ж<ast.Node> transformTypeAliasDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.TypeAliasDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    tx.needsDeclare = false;
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.TypeAliasDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = input.Name();
    var evalᴛ5 = tx.Transformer.Visitor();
    var evalᴛ6 = evalᴛ5.VisitNodes(input.TypeParameters);
    var evalᴛ7 = tx.Transformer.Visitor();
    var evalᴛ8 = evalᴛ7.Visit(input.Type);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateTypeAliasDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ4,
        evalᴛ6,
        evalᴛ8);
}

internal static ж<ast.Node> transformInterfaceDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.InterfaceDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = Ꮡinput.of(ast.InterfaceDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = input.Name();
    var evalᴛ5 = tx.Transformer.Visitor();
    var evalᴛ6 = evalᴛ5.VisitNodes(input.TypeParameters);
    var evalᴛ7 = tx.Transformer.Visitor();
    var evalᴛ8 = evalᴛ7.VisitNodes(input.HeritageClauses);
    var evalᴛ9 = tx.Transformer.Visitor();
    var evalᴛ10 = evalᴛ9.VisitNodes(input.Members);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateInterfaceDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ4,
        evalᴛ6,
        evalᴛ8,
        evalᴛ10);
}

internal static partial ж<ast.Node> transformFunctionDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.FunctionDeclaration> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = Ꮡinput.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    if (tx.resolver.IsExpandoFunctionDeclaration(evalᴛ1)) {
        var evalᴛ2 = Ꮡinput.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        tx.state.reportExpandoFunctionErrors(evalᴛ2);
    }
    var evalᴛ3 = tx.Transformer.Factory();
    var evalᴛ4 = Ꮡinput.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ5 = tx.ensureModifiers(evalᴛ4);
    var evalᴛ6 = input.Name();
    var evalᴛ7 = Ꮡinput.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ8 = tx.ensureTypeParams(evalᴛ7, input.TypeParameters);
    var evalᴛ9 = Ꮡinput.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ10 = tx.updateParamList(evalᴛ9, input.Parameters);
    var evalᴛ11 = Ꮡinput.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ12 = tx.ensureType(evalᴛ11, false);
    return evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionDeclaration(
        Ꮡinput,
        evalᴛ5,
        nil,
        evalᴛ6,
        evalᴛ8,
        evalᴛ10,
        evalᴛ12,
        nil,
        nil);
}

internal static partial ж<ast.Node> transformModuleDeclaration⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.ModuleDeclaration> Ꮡinput) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();

    var mods = tx.ensureModifiers(Ꮡinput.of(ast.ModuleDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    var saveNeedsDeclare = tx.needsDeclare;
    tx.needsDeclare = false;
    var inner = input.Body;
    var keyword = input.Keyword;
    if (keyword != ast.KindGlobalKeyword && (input.Name() == nil || !ast.IsStringLiteral(input.Name()))) {
        keyword = ast.KindNamespaceKeyword;
    }
    var attributes = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().Visit(input.Attributes);

    if (inner != nil && inner.Kind == ast.KindModuleBlock) {
        var oldNeedsScopeFix = tx.needsScopeFixMarker;
        var oldHasScopeFix = tx.resultHasScopeMarker;
        tx.resultHasScopeMarker = false;
        tx.needsScopeFixMarker = false;
        var statements = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitNodes(inner.StatementList());
        var lateStatements = Ꮡtx.transformAndReplaceLatePaintedStatements(statements);
        if ((ast.NodeFlags)(input.Flags & ast.NodeFlagsAmbient) != 0) {
            tx.needsScopeFixMarker = false;
        }
        if (!ast.IsGlobalScopeAugmentation(Ꮡinput.of(ast.ModuleDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()) && !tx.resultHasScopeMarker && !hasScopeMarker(lateStatements)) {
            if (tx.needsScopeFixMarker) {
                var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory();
                var evalᴛ4 = createEmptyExports(evalᴛ3);
                lateStatements = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(append(lateStatements.Nodes, evalᴛ4));
            } else {
                lateStatements = tx.exportStrippingVisitor.VisitNodes(lateStatements);
            }
        }

        var evalᴛ5 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ6 = inner.AsModuleBlock();
        var body = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateModuleBlock(evalᴛ6, lateStatements);
        tx.needsDeclare = saveNeedsDeclare;
        tx.needsScopeFixMarker = oldNeedsScopeFix;
        tx.resultHasScopeMarker = oldHasScopeFix;

        var evalᴛ7 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ8 = input.Name();
        return evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateModuleDeclaration(
            Ꮡinput,
            mods,
            keyword,
            evalᴛ8,
            attributes,
            body);
    }
    if (inner != nil) {
        Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().Visit(inner);
        var original = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext().MostOriginal(inner);
        var id = ast.GetNodeId(original);
        var (body, _) = tx.lateStatementReplacementMap[id, ꟷ];
        delete(tx.lateStatementReplacementMap, id);
        var evalᴛ9 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ10 = input.Name();
        return evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateModuleDeclaration(
            Ꮡinput,
            mods,
            keyword,
            evalᴛ10,
            attributes,
            body);
    }
    var evalᴛ11 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ12 = input.Name();
    return evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateModuleDeclaration(
        Ꮡinput,
        mods,
        keyword,
        evalᴛ12,
        attributes,
        nil);
}

internal static partial ж<ast.Node> stripExportModifiers⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> statement) {
    if (statement == nil) {
        return default;
    }
    var parseNode = tx.Transformer.EmitContext().ParseNode(statement);
    if (ast.IsImportEqualsDeclaration(statement) || (parseNode != nil && tx.host.GetEffectiveDeclarationFlags(parseNode, ast.ModifierFlagsDefault) != 0) || !ast.CanHaveModifiers(statement)) {
        return statement;
    }

    var oldFlags = ast.GetCombinedModifierFlags(statement);
    if ((ast.ModifierFlags)(oldFlags & ast.ModifierFlagsExport) == 0) {
        return statement;
    }
    var newFlags = (ast.ModifierFlags)(oldFlags & ((ast.ModifierFlags)(ast.ModifierFlagsAll ^ ast.ModifierFlagsExport)));
    var modifiers = ast.CreateModifiersFromModifierFlags(newFlags, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier);
    return ast.ReplaceModifiers(tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory(), statement, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(modifiers));
}

internal static ж<ast.NodeList> buildClassMembers⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> ᏑclassNode, params ꓸꓸꓸжastꓸNode extraMembersʗp) {
    var extraMembers = extraMembersʗp.sslice();
    ref var classNode = ref ᏑclassNode.DerefOrNull();

    var ctor = ast.GetFirstConstructorWithBody(ᏑclassNode);
    slice<ж<ast.Node>> parameterProperties = default;
    if (ctor != nil) {
        var oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
        foreach (var (_, param) in range((~ctor.AsConstructorDeclaration()).Parameters.Nodes)) {
            if (!ast.HasSyntacticModifier(param, ast.ModifierFlagsParameterPropertyModifier) || tx.shouldStripInternal(param)) {
                continue;
            }
            var evalᴛ1 = createGetSymbolAccessibilityDiagnosticForNode(param);
            tx.state.getSymbolAccessibilityDiagnostic = evalᴛ1;
            if (param.Name().Kind == ast.KindIdentifier) {
                var evalᴛ2 = tx.Transformer.Factory();
                var evalᴛ3 = tx.ensureModifiers(param);
                var evalᴛ4 = param.Name();
                var evalᴛ5 = param.QuestionToken();
                var evalᴛ6 = tx.ensureType(param, false);
                var evalᴛ7 = tx.ensureNoInitializer(param);
                var updated = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyDeclaration(
                    evalᴛ3,
                    evalᴛ4,
                    evalᴛ5,
                    evalᴛ6,
                    evalᴛ7);
                tx.preserveJsDoc(updated, param);
                parameterProperties = append(parameterProperties, updated);
            } else {
                parameterProperties = appendꓸꓸꓸ(parameterProperties, tx.walkBindingPattern(param.Name().AsBindingPattern(), param));
            }
        }
        tx.state.getSymbolAccessibilityDiagnostic = oldDiag;
    }

    ж<ast.Node> privateIdentifier = default;
    if (core.Some(classNode.ClassLikeData().Members.Nodes, [GoFunc("(*DeclarationTransformer).buildClassMembers.func1")] (ж<ast.Node> member) => member.Name() != nil && ast.IsPrivateIdentifier(member.Name()))) {
        var evalᴛ8 = tx.Transformer.Factory();
        var evalᴛ9 = tx.Transformer.Factory();
        var evalᴛ10 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewPrivateIdentifier("#private");
        privateIdentifier = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyDeclaration(nil, evalᴛ10, nil, nil, nil);
    }

    var evalᴛ11 = tx.Transformer.EmitContext();
    var lateIndexes = tx.resolver.CreateLateBoundIndexSignatures(
        evalᴛ11,
        ᏑclassNode,
        tx.enclosingDeclaration,
        declarationEmitNodeBuilderFlags,
        declarationEmitInternalNodeBuilderFlags,
        new SymbolTrackerImplжSymbolTracker(tx.tracker));

    var memberNodes = new slice<ж<ast.Node>>(0, len(classNode.ClassLikeData().Members.Nodes));
    if (privateIdentifier != nil) {
        memberNodes = append(memberNodes, privateIdentifier);
    }
    memberNodes = appendꓸꓸꓸ(memberNodes, lateIndexes);
    memberNodes = appendꓸꓸꓸ(memberNodes, parameterProperties);
    memberNodes = appendꓸꓸꓸ(memberNodes, extraMembers);
    var visitResult = tx.Transformer.Visitor().VisitNodes(classNode.ClassLikeData().Members);
    if (visitResult != nil && len(visitResult.Nodes) > 0) {
        memberNodes = appendꓸꓸꓸ(memberNodes, visitResult.Nodes);
    }
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(memberNodes);
}

internal static ж<ast.Node> transformClassDeclaration⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡinput) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();

    var previousEnclosingDeclaration = tx.enclosingDeclaration;
    tx.enclosingDeclaration = Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var previousEnclosingDeclarationʗ1 = previousEnclosingDeclaration;
    defer([GoFunc("(*DeclarationTransformer).transformClassDeclaration.func1")] () => {
        Ꮡtx.Value.enclosingDeclaration = previousEnclosingDeclarationʗ1;
    }, ref ᒐ);

    var evalᴛ1 = input.Name();
    tx.state.errorNameNode = evalᴛ1;
    var evalᴛ2 = Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    tx.tracker.PushErrorFallbackNode(evalᴛ2);
    defer(Ꮡtx.Value.tracker.PopErrorFallbackNode, ref ᒐ);

    var modifiers = tx.ensureModifiers(Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    var typeParameters = tx.ensureTypeParams(Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), input.TypeParameters);

    slice<ж<ast.Node>> extraMembers = default;
    if (ast.IsInJSFile(Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        extraMembers = Ꮡtx.collectThisPropertyAssignments(Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var members = tx.buildClassMembers(Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), extraMembers.ꓸꓸꓸ);

    var extendsClause = getEffectiveBaseTypeNode(Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());

    if (extendsClause != nil && !ast.IsEntityNameExpression((~extendsClause.AsExpressionWithTypeArguments()).Expression) && (~extendsClause.AsExpressionWithTypeArguments()).Expression.Kind != ast.KindNullKeyword) {
        var evalᴛ3 = extendsClause.AsExpressionWithTypeArguments();
        tx.tracker.ReportInferenceFallback((~evalᴛ3).Expression);
        @string oldId = "default";
        if (ast.NodeIsPresent(input.Name()) && ast.IsIdentifier(input.Name()) && len(input.Name().Text()) > 0) {
            oldId = input.Name().Text();
        }
        var newId = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewUniqueNameEx(oldId + "_base"u8, new printer.AutoGenerateOptions(Flags: printer.GeneratedIdentifierFlagsOptimistic));
        var extendsClauseʗ1 = extendsClause;
        tx.state.getSymbolAccessibilityDiagnostic = [GoFunc("(*DeclarationTransformer).transformClassDeclaration.func2")] (printer.SymbolAccessibilityResult _) => {
            var evalᴛ4 = Ꮡinput.Name();
            return Ꮡ(new SymbolAccessibilityDiagnostic(
                diagnosticMessage: diagnostics.X_extends_clause_of_exported_class_0_has_or_is_using_private_name_1,
                errorNode: extendsClauseʗ1,
                typeName: evalᴛ4
            ));
        };

        var evalᴛ5 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ6 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext();
        var evalᴛ7 = extendsClause.Expression();
        var evalᴛ8 = Ꮡinput.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ9 = tx.resolver.CreateTypeOfExpression(evalᴛ6, evalᴛ7, evalᴛ8, declarationEmitNodeBuilderFlags, declarationEmitInternalNodeBuilderFlags, new SymbolTrackerImplжSymbolTracker(tx.tracker));
        var varDecl = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
            newId,
            nil,
            evalᴛ9,
            nil);
        ж<ast.ModifierList> mods = default;
        if (tx.needsDeclare) {
            var evalᴛ10 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ11 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ12 = evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindDeclareKeyword);
            mods = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([evalᴛ12]));
        }
        var evalᴛ13 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ14 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ15 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ16 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([varDecl]);
        var evalᴛ17 = evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ16, ast.NodeFlagsConst);
        var statement = evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
            mods,
            evalᴛ17);
        var evalᴛ18 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ19 = extendsClause.Parent.AsHeritageClause();
        var evalᴛ20 = extendsClause.Parent.AsHeritageClause();
        var evalᴛ21 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ22 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ23 = extendsClause.AsExpressionWithTypeArguments();
        var evalᴛ24 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor();
        var evalᴛ25 = extendsClause.AsExpressionWithTypeArguments();
        var evalᴛ26 = evalᴛ24.VisitNodes((~evalᴛ25).TypeArguments);
        var evalᴛ27 = evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateExpressionWithTypeArguments(
            evalᴛ23,
            newId,
            evalᴛ26);
        var evalᴛ28 = evalᴛ21.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
            evalᴛ27
        ]));
        var newHeritageClause = evalᴛ18.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateHeritageClause(
            evalᴛ19,
            evalᴛ20.Token,
            evalᴛ28);
        var retainedHeritageClauses = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor().VisitNodes(input.HeritageClauses);
        var heritageList = slice<ж<ast.Node>>([
            newHeritageClause
        ]);
        if (retainedHeritageClauses != nil && len(retainedHeritageClauses.Nodes) > 0) {
            heritageList = appendꓸꓸꓸ(heritageList, retainedHeritageClauses.Nodes);
        }
        var heritageClauses = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(heritageList);

        var evalᴛ29 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ30 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ31 = input.Name();
        var evalᴛ32 = evalᴛ30.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassDeclaration(
            Ꮡinput,
            modifiers,
            evalᴛ31,
            typeParameters,
            heritageClauses,
            members);
        return evalᴛ29.of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList(slice<ж<ast.Node>>([
            statement,
            evalᴛ32
        ]));
    }

    var evalᴛ33 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ34 = input.Name();
    var evalᴛ35 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Visitor();
    var evalᴛ36 = evalᴛ35.VisitNodes(input.HeritageClauses);
    return evalᴛ33.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassDeclaration(
        Ꮡinput,
        modifiers,
        evalᴛ34,
        typeParameters,
        evalᴛ36,
        members);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitThisPropertyAssignments⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    ж<ast.Node> thisTarget = default;
    var isStatic = false;
    var thisContainer = ast.GetThisContainer(Ꮡnode, false, false);
    thisTarget = thisContainer.Parent;
    if (thisTarget == nil) {
        return default;
    }
    if (ast.HasStaticModifier(thisContainer) || ast.IsClassStaticBlockDeclaration(thisContainer)) {
        isStatic = true;
    }
    if (thisTarget != tx.enclosingDeclaration) {
        return default;
    }
caseBlock:
    switch (ast.GetAssignmentDeclarationKind(Ꮡnode)) {
    case var ᴛ when ᴛ == ast.JSDeclarationKindThisProperty: {
        var name = ast.GetNameOfDeclaration(Ꮡnode);
        var @base = tx.resolver.GetReferencedMemberValueDeclaration(Ꮡnode);
        var key = getThisPropertyAssignmentKey(name, Ꮡnode, isStatic);
        if (@base == nil || Ꮡtx.ᏑseenProperties.Has(key)) {
            break;
        }
        tx.seenProperties.Add(key);

        if (thisTarget.ClassLikeData().HeritageClauses != nil && len(thisTarget.ClassLikeData().HeritageClauses.Nodes) > 0 && !isClassExtendingNull(thisTarget)) {
            tx.tracker.ReportInferenceFallback(thisTarget);
            if (tx.resolver.IsThisPropertyAssignmentDeclarationRedundant(Ꮡnode)) {
                goto break_caseBlock;
            }
        }

        ж<ast.ModifierList> mods = default;
        if (isStatic) {
            var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindStaticKeyword);
            mods = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([evalᴛ3]));
        }
        if (ast.HasDynamicName(Ꮡnode)) {
            if (!transformers.IsSimpleInlineableExpression(name)) {
                break;
            }
            tx.checkName(Ꮡnode);
            name = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewComputedPropertyName(name);
        }
        if (ast.GetTextOfPropertyName(name) == "constructor"u8) {
            break;
        }
        if (ast.IsIdentifier(name) && !scanner.IsIdentifierText(name.Text(), core.LanguageVariantStandard)) {
            name = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewStringLiteralFromNode(name);
        }
        var evalᴛ4 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ5 = tx.ensureType(Ꮡnode, false);
        var prop = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyDeclaration(
            mods,
            name,
            nil,
            evalᴛ5,
            nil);
        if (ast.IsExpressionStatement(node.Parent)) {
            tx.preserveJsDoc(prop, node.Parent);
        }
        tx.thisPropertyAssignmentsCollected = append(tx.thisPropertyAssignmentsCollected, prop);
        break;
    }}

    break_caseBlock:;
    return tx.thisPropertyVisitor.VisitEachChild(Ꮡnode);
}

internal static bool isClassExtendingNull(ж<ast.Node> node) {
    if (node == nil) {
        return false;
    }
    var extendsClause = ast.GetHeritageClause(node, ast.KindExtendsKeyword);
    if (extendsClause == nil) {
        return false;
    }
    var types = extendsClause.AsHeritageClause().Types;
    if (types == nil || len(types.Nodes) != 1) {
        return false;
    }
    var expr = types.Nodes[0].AsExpressionWithTypeArguments().Value.Expression;
    return expr != nil && expr.Kind == ast.KindNullKeyword;
}

internal static slice<ж<ast.Node>> collectThisPropertyAssignments⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> ᏑclassNode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var classNode = ref ᏑclassNode.DerefOrNull();

    var members = classNode.ClassLikeData().Members;
    var seen = new collections.Set<thisPropertyAssignmentKey>();
    foreach (var (_, member) in range(members.Nodes)) {
        if (member.Name() != nil) {
            var isStatic = ast.IsStatic(member);
            seen.Add(getThisPropertyAssignmentKey(member.Name(), member, isStatic));
        }
    }
    tx.seenProperties = seen;
    defer(Ꮡtx.ᏑseenProperties.Clear, ref ᒐ);
    tx.thisPropertyAssignmentsCollected = [];
    defer([GoFunc("(*DeclarationTransformer).collectThisPropertyAssignments.func1")] () => {
        Ꮡtx.Value.thisPropertyAssignmentsCollected = default;
    }, ref ᒐ);

    foreach (var (_, n) in range(members.Nodes)) {
        tx.thisPropertyVisitor.VisitEachChild(n);
    }
    return tx.thisPropertyAssignmentsCollected;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<ж<ast.Node>> walkBindingPattern⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.BindingPattern> Ꮡpattern, ж<ast.Node> param) {
    ref var pattern = ref Ꮡpattern.DerefOrNull();

    slice<ж<ast.Node>> elems = default;
    foreach (var (_, elem) in range(pattern.Elements.Nodes)) {
        if (ast.IsOmittedExpression(elem)) {
            continue;
        }
        if (ast.IsBindingPattern(elem.Name())) {
            elems = appendꓸꓸꓸ(elems, tx.walkBindingPattern(elem.Name().AsBindingPattern(), param));
            continue;
        }
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.ensureModifiers(param);
        var evalᴛ3 = elem.Name();
        var evalᴛ4 = tx.ensureType(elem, false);
        elems = append(elems, evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyDeclaration(
            evalᴛ2,
            evalᴛ3,
            nil,
            evalᴛ4,
            nil));
    }
    return elems;
}

internal static ж<ast.Node> transformVariableStatement⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.VariableStatement> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var visible = false;
    foreach (var (_, decl) in range(input.DeclarationList.AsVariableDeclarationList().Declarations.Nodes)) {
        visible = getBindingNameVisible(tx.resolver, decl);
        if (visible) {
            break;
        }
    }
    if (!visible) {
        return default;
    }

    var inputNodes = input.DeclarationList.AsVariableDeclarationList().Declarations.Nodes;
    slice<ж<ast.Node>> extraImports = default;
    if (tx.state.currentSourceFile.CommonJSModuleIndicator != nil) {
        slice<ж<ast.Node>> normalDeclarations = default;
        slice<ж<ast.Node>> imports = default;
        foreach (var (_, n) in range(inputNodes)) {
            if (ast.IsVariableDeclarationInitializedToRequire(n)) {
                imports = append(imports, n);
            } else {
                normalDeclarations = append(normalDeclarations, n);
            }
        }
        inputNodes = normalDeclarations;
        (extraImports, _) = tx.Transformer.Visitor().VisitSlice(imports);
    }

    var (nodes, _) = tx.Transformer.Visitor().VisitSlice(inputNodes);
    if (len(nodes) == 0) {
        if (len(extraImports) > 0) {
            return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList(extraImports);
        }
        return default;
    }
    var nodeList = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(nodes);

    var modifiers = tx.ensureModifiers(Ꮡinput.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());

    ж<ast.Node> declList = default;
    if (ast.IsVarUsing(input.DeclarationList) || ast.IsVarAwaitUsing(input.DeclarationList)) {
        declList = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(nodeList, ast.NodeFlagsConst);
        tx.Transformer.EmitContext().SetOriginal(declList, input.DeclarationList);
        tx.Transformer.EmitContext().SetCommentRange(declList, input.DeclarationList.Loc);
        declList.Loc = input.DeclarationList.Loc;
    } else {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = input.DeclarationList.AsVariableDeclarationList();
        declList = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclarationList(evalᴛ2, nodeList, input.DeclarationList.Flags);
    }
    var res = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableStatement(Ꮡinput, modifiers, declList);
    if (len(extraImports) > 0) {
        return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList(append(extraImports, res));
    }
    return res;
}

internal static ж<ast.Node> transformEnumDeclaration⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.EnumDeclaration> Ꮡinput) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡinput.of(ast.EnumDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ3 = tx.ensureModifiers(evalᴛ2);
    var evalᴛ4 = input.Name();
    var evalᴛ5 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ19 = core.MapNonNil(input.Members.Nodes, [GoFunc("(*DeclarationTransformer).transformEnumDeclaration.func1")] ж<ast.Node> (ж<ast.Node> m) => {
        if (Ꮡtx.shouldStripInternal(m)) {
            return default;
        }

        var enumValue = Ꮡtx.Value.resolver.GetEnumMemberValue(m);

        if (Ꮡtx.Value.state.isolatedDeclarations && m.Initializer() != nil && enumValue.HasExternalReferences && !ast.IsComputedPropertyName(m.Name())) {
            var evalᴛ6 = createDiagnosticForNode(m, diagnostics.Enum_member_initializers_must_be_computable_without_references_to_external_symbols_with_isolatedDeclarations);
            Ꮡtx.Value.state.addDiagnostic(evalᴛ6);
        }

        ж<ast.Node> newInitializer = default;
        switch (enumValue.Value.type()) {
        case jsnum.Number value: {
            if (value.IsInf()) {
                if (value > 0D) {
                    newInitializer = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("Infinity");
                } else {
                    var evalᴛ7 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ8 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                    var evalᴛ9 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("Infinity");
                    newInitializer = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewPrefixUnaryExpression(ast.KindMinusToken, evalᴛ9);
                }
            } else if (value.IsNaN()) {
                newInitializer = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("NaN");
            } else if (value >= 0D) {
                var evalᴛ10 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ11 = value.String();
                newInitializer = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewNumericLiteral(evalᴛ11, ast.TokenFlagsNone);
            } else {
                var evalᴛ12 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ13 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ14 = (-value).String();
                var evalᴛ15 = evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).NewNumericLiteral(evalᴛ14, ast.TokenFlagsNone);
                newInitializer = evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewPrefixUnaryExpression(
                    ast.KindMinusToken,
                    evalᴛ15);
            }
            break;
        }
        case @string value: {
            newInitializer = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewStringLiteral(value, ast.TokenFlagsNone);
            break;
        }
        default: {
            var value = enumValue.Value;
            newInitializer = default;
            break;
        }}
        var evalᴛ16 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ17 = m.AsEnumMember();
        var evalᴛ18 = m.Name();
        var result = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateEnumMember(evalᴛ17, evalᴛ18, newInitializer);
        Ꮡtx.preserveJsDoc(result, m);
        return result;
    });
    var evalᴛ20 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(evalᴛ19);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateEnumDeclaration(
        Ꮡinput,
        evalᴛ3,
        evalᴛ4,
        evalᴛ20);
}

internal static ж<ast.ModifierList> ensureModifiers⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var currentFlags = (ast.ModifierFlags)(ast.GetCombinedModifierFlags(tx.Transformer.EmitContext().ParseNode(Ꮡnode)) & ast.ModifierFlagsAll);
    var newFlags = tx.ensureModifierFlags(Ꮡnode);
    if (currentFlags == newFlags) {
        var mods = node.Modifiers();
        if (mods == nil) {
            return mods;
        }
        if (canReuseModifierNodes(mods.Nodes)) {
            var evalᴛ1 = tx.Transformer.Factory();
            var evalᴛ2 = core.Filter<ж<ast.Node>>(mods.Nodes, ast.IsModifier);
            return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(evalᴛ2);
        }
    }
    var result = ast.CreateModifiersFromModifierFlags(newFlags, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier);
    if (len(result) == 0) {
        return default;
    }
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(result);
}

internal static ast.ModifierFlags ensureModifierFlags⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var mask = (ast.ModifierFlags)(ast.ModifierFlagsAll ^ ((ast.ModifierFlags)((ast.ModifierFlags)(ast.ModifierFlagsPublic | ast.ModifierFlagsAsync) | ast.ModifierFlagsOverride)));
    var additions = ast.ModifierFlagsNone;
    if (tx.needsDeclare && !isAlwaysType(ref (Ꮡnode).DerefOrNull())) {
        additions = ast.ModifierFlagsAmbient;
    }
    var parentIsFile = node.Parent.Kind == ast.KindSourceFile;
    if (!parentIsFile) {
        mask ^= (ast.ModifierFlags)(ast.ModifierFlagsAmbient);
        additions = ast.ModifierFlagsNone;
    }
    if (ast.IsImplicitlyExportedJSDocDeclaration(Ꮡnode)) {
        additions |= (ast.ModifierFlags)(ast.ModifierFlagsExport);
    }
    return maskModifierFlags(Ꮡnode, mask, additions);
}

internal static partial ж<astꓸTypeParameterList> ensureTypeParams⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode, ж<astꓸTypeParameterList> @params) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.EmitContext();
    var evalᴛ2 = evalᴛ1.ParseNode(Ꮡnode);
    if (tx.host.GetEffectiveDeclarationFlags(evalᴛ2, ast.ModifierFlagsPrivate) != 0) {
        return default;
    }
    ж<astꓸTypeParameterList> typeParameters = default;
    typeParameters = tx.Transformer.Visitor().VisitNodes(@params); if (typeParameters != nil) {
        return typeParameters;
    }
    var oldErrorNameNode = tx.state.errorNameNode;
    var evalᴛ3 = node.Name();
    tx.state.errorNameNode = evalᴛ3;
    GetSymbolAccessibilityDiagnostic oldDiag = default;
    if (!tx.suppressNewDiagnosticContexts) {
        oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
        if (canProduceDiagnostics(Ꮡnode)) {
            var evalᴛ4 = createGetSymbolAccessibilityDiagnosticForNode(Ꮡnode);
            tx.state.getSymbolAccessibilityDiagnostic = evalᴛ4;
        }
    }

    var data = node.FunctionLikeData(); if (data != nil && data.FullSignature != nil) {
        var evalᴛ5 = tx.Transformer.EmitContext();
        var nodes = tx.resolver.CreateTypeParametersOfSignatureDeclaration(evalᴛ5, Ꮡnode, tx.enclosingDeclaration, declarationEmitNodeBuilderFlags, declarationEmitInternalNodeBuilderFlags, new SymbolTrackerImplжSymbolTracker(tx.tracker)); if (nodes != nil) {
            typeParameters = Ꮡ(new astꓸTypeParameterList(
                Loc: node.Loc,
                Nodes: nodes
            ));
        }
    }

    tx.state.errorNameNode = oldErrorNameNode;
    if (!tx.suppressNewDiagnosticContexts) {
        tx.state.getSymbolAccessibilityDiagnostic = oldDiag;
    }
    return typeParameters;
}

internal static ж<astꓸParameterList> updateParamList⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> node, ж<astꓸParameterList> Ꮡparams) {
    ref var @params = ref Ꮡparams.DerefOrNull();

    var evalᴛ1 = tx.Transformer.EmitContext();
    var evalᴛ2 = evalᴛ1.ParseNode(node);
    if (tx.host.GetEffectiveDeclarationFlags(evalᴛ2, ast.ModifierFlagsPrivate) != 0 || len(@params.Nodes) == 0) {
        return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
    }
    var results = new slice<ж<ast.Node>>(len(@params.Nodes));
    foreach (var (i, p) in range(@params.Nodes)) {
        results[i] = tx.ensureParameter(p.AsParameterDeclaration());
    }
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(results);
}

internal static partial ж<ast.Node> ensureParameter⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ParameterDeclaration> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
    if (!tx.suppressNewDiagnosticContexts) {
        var evalᴛ1 = Ꮡp.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ2 = createGetSymbolAccessibilityDiagnosticForNode(evalᴛ1);
        tx.state.getSymbolAccessibilityDiagnostic = evalᴛ2;
    }
    ж<astꓸTokenNode> questionToken = default;
    var evalᴛ3 = Ꮡp.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    if (tx.resolver.IsOptionalParameter(evalᴛ3)) {
        if (p.QuestionToken != nil) {
            questionToken = p.QuestionToken;
        } else {
            questionToken = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindQuestionToken);
        }
    }
    var evalᴛ4 = tx.Transformer.Factory();
    var evalᴛ5 = p.Name();
    var evalᴛ6 = tx.bindingNameVisitor.VisitNode(evalᴛ5);
    var evalᴛ7 = Ꮡp.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ8 = tx.ensureType(evalᴛ7, true);
    var evalᴛ9 = Ꮡp.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ10 = tx.ensureNoInitializer(evalᴛ9);
    var result = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateParameterDeclaration(
        Ꮡp,
        nil,
        p.DotDotDotToken,
        evalᴛ6,
        questionToken,
        evalᴛ8,
        evalᴛ10);
    tx.state.getSymbolAccessibilityDiagnostic = oldDiag;
    return result;
}

internal static partial ж<ast.Node> ensureNoInitializer⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (tx.shouldPrintWithInitializer(Ꮡnode)) {
        var unwrappedInitializer = unwrapParenthesizedExpression(node.Initializer());
        if (!ast.IsPrimitiveLiteralValue(unwrappedInitializer, true)) {
            tx.tracker.ReportInferenceFallback(Ꮡnode);
        }
        var evalᴛ1 = tx.Transformer.EmitContext();
        var evalᴛ2 = tx.Transformer.EmitContext();
        var evalᴛ3 = evalᴛ2.ParseNode(Ꮡnode);
        return tx.resolver.CreateLiteralConstValue(evalᴛ1, evalᴛ3, new SymbolTrackerImplжSymbolTracker(tx.tracker));
    }
    return default;
}

internal static ж<ast.Node> visitBindingName⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindIdentifier || ᴛ == ast.KindOmittedExpression: {
        return Ꮡnode;
    }
    case var ᴛ when ᴛ == ast.KindArrayBindingPattern || ᴛ == ast.KindObjectBindingPattern: {
        return node.VisitEachChild(tx.bindingNameVisitor);
    }
    case var ᴛ when ᴛ == ast.KindBindingElement: {
        if (node.PropertyName() != nil && ast.IsComputedPropertyName(node.PropertyName()) && ast.IsEntityNameExpression(node.PropertyName().Expression())) {
            tx.checkEntityNameVisibility(node.PropertyName().Expression(), tx.enclosingDeclaration);
        }
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = node.AsBindingElement();
        var evalᴛ3 = node.AsBindingElement();
        var evalᴛ4 = node.PropertyName();
        var evalᴛ5 = node.Name();
        var evalᴛ6 = tx.bindingNameVisitor.VisitNode(evalᴛ5);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBindingElement(evalᴛ2, evalᴛ3.DotDotDotToken, evalᴛ4, evalᴛ6, nil);
    }
    default: {
        return Ꮡnode;
    }}

}

internal static partial ж<ast.Node> transformImportEqualsDeclaration⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.ImportEqualsDeclaration> Ꮡdecl) {
    ref var decl = ref Ꮡdecl.DerefOrNull();

    var evalᴛ1 = Ꮡdecl.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    if (!tx.resolver.IsDeclarationVisible(evalᴛ1)) {
        return default;
    }
    if (decl.ModuleReference.Kind == ast.KindExternalModuleReference) {
        var specifier = ast.GetExternalModuleImportEqualsDeclarationExpression(Ꮡdecl.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = Ꮡdecl.of(ast.ImportEqualsDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ4 = decl.Name();
        var evalᴛ5 = tx.Transformer.Factory();
        var evalᴛ6 = decl.ModuleReference.AsExternalModuleReference();
        var evalᴛ7 = Ꮡdecl.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ8 = tx.rewriteModuleSpecifier(evalᴛ7, specifier);
        var evalᴛ9 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateExternalModuleReference(evalᴛ6, evalᴛ8);
        return evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportEqualsDeclaration(
            Ꮡdecl,
            evalᴛ3,
            decl.IsTypeOnly,
            evalᴛ4,
            evalᴛ9);
    } else {
        var oldDiag = tx.state.getSymbolAccessibilityDiagnostic;
        var evalᴛ10 = Ꮡdecl.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ11 = createGetSymbolAccessibilityDiagnosticForNode(evalᴛ10);
        tx.state.getSymbolAccessibilityDiagnostic = evalᴛ11;
        tx.checkEntityNameVisibility(decl.ModuleReference, tx.enclosingDeclaration);
        tx.state.getSymbolAccessibilityDiagnostic = oldDiag;
        return Ꮡdecl.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }
}

internal static ж<ast.Node> transformImportDeclaration⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.ImportDeclaration> Ꮡdecl) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var decl = ref Ꮡdecl.DerefOrNull();

    if (decl.ImportClause == nil) {
        var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ2 = Ꮡdecl.of(ast.ImportDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ3 = Ꮡdecl.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ4 = tx.rewriteModuleSpecifier(evalᴛ3, decl.ModuleSpecifier);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportDeclaration(
            Ꮡdecl,
            evalᴛ2,
            decl.ImportClause,
            evalᴛ4,
            decl.Attributes);
    }
    var phaseModifier = decl.ImportClause.AsImportClause().PhaseModifier;
    if (phaseModifier == ast.KindDeferKeyword) {
        phaseModifier = ast.KindUnknown;
    }
    ж<ast.Node> visibleDefaultBinding = default;
    if (decl.ImportClause != nil && decl.ImportClause.Name() != nil && tx.resolver.IsDeclarationVisible(decl.ImportClause)) {
        visibleDefaultBinding = decl.ImportClause.Name();
    }
    if (decl.ImportClause.AsImportClause().NamedBindings == nil) {
        if (visibleDefaultBinding == nil) {
            return default;
        }
        var evalᴛ5 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ6 = Ꮡdecl.of(ast.ImportDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ7 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ8 = decl.ImportClause.AsImportClause();
        var evalᴛ9 = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportClause(
            evalᴛ8,
            phaseModifier,
            visibleDefaultBinding,
            nil);
        var evalᴛ10 = Ꮡdecl.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ11 = tx.rewriteModuleSpecifier(evalᴛ10, decl.ModuleSpecifier);
        return evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportDeclaration(
            Ꮡdecl,
            evalᴛ6,
            evalᴛ9,
            evalᴛ11,
            decl.Attributes);
    }
    if (decl.ImportClause.AsImportClause().NamedBindings.Kind == ast.KindNamespaceImport) {
        ж<ast.Node> namedBindings = default;
        var evalᴛ12 = decl.ImportClause.AsImportClause();
        if (tx.resolver.IsDeclarationVisible(evalᴛ12.NamedBindings)) {
            namedBindings = decl.ImportClause.AsImportClause().NamedBindings;
        }
        if (visibleDefaultBinding == nil && namedBindings == nil) {
            return default;
        }
        var evalᴛ13 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ14 = Ꮡdecl.of(ast.ImportDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ15 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ16 = decl.ImportClause.AsImportClause();
        var evalᴛ17 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportClause(
            evalᴛ16,
            phaseModifier,
            visibleDefaultBinding,
            namedBindings);
        var evalᴛ18 = Ꮡdecl.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ19 = tx.rewriteModuleSpecifier(evalᴛ18, decl.ModuleSpecifier);
        return evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportDeclaration(
            Ꮡdecl,
            evalᴛ14,
            evalᴛ17,
            evalᴛ19,
            decl.Attributes);
    }
    var bindingList = core.Filter(
        decl.ImportClause.AsImportClause().NamedBindings.Elements(),
        [GoFunc("(*DeclarationTransformer).transformImportDeclaration.func1")] (ж<ast.Node> b) => Ꮡtx.Value.resolver.IsDeclarationVisible(b));
    if (len(bindingList) > 0 || visibleDefaultBinding != nil) {
        ж<ast.Node> namedImports = default;
        if (len(bindingList) > 0) {
            var evalᴛ20 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ21 = decl.ImportClause.AsImportClause();
            var evalᴛ22 = evalᴛ21.NamedBindings.AsNamedImports();
            var evalᴛ23 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ24 = evalᴛ23.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(bindingList);
            namedImports = evalᴛ20.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateNamedImports(
                evalᴛ22,
                evalᴛ24);
        }
        var evalᴛ25 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ26 = Ꮡdecl.of(ast.ImportDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ27 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ28 = decl.ImportClause.AsImportClause();
        var evalᴛ29 = evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportClause(
            evalᴛ28,
            phaseModifier,
            visibleDefaultBinding,
            namedImports);
        var evalᴛ30 = Ꮡdecl.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ31 = tx.rewriteModuleSpecifier(evalᴛ30, decl.ModuleSpecifier);
        return evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportDeclaration(
            Ꮡdecl,
            evalᴛ26,
            evalᴛ29,
            evalᴛ31,
            decl.Attributes);
    }
    if (tx.resolver.IsImportRequiredByAugmentation(Ꮡdecl)) {
        if (tx.state.isolatedDeclarations) {
            var evalᴛ32 = Ꮡdecl.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
            var evalᴛ33 = createDiagnosticForNode(evalᴛ32, diagnostics.Declaration_emit_for_this_file_requires_preserving_this_import_for_augmentations_This_is_not_supported_with_isolatedDeclarations);
            tx.state.addDiagnostic(evalᴛ33);
        }
        var evalᴛ34 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ35 = Ꮡdecl.of(ast.ImportDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ36 = Ꮡdecl.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ37 = tx.rewriteModuleSpecifier(evalᴛ36, decl.ModuleSpecifier);
        return evalᴛ34.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportDeclaration(
            Ꮡdecl,
            evalᴛ35,
            nil,
            evalᴛ37,
            decl.Attributes);
    }
    return default;
}

internal static partial ж<ast.Node> transformJSDocTypeExpression⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocTypeExpression> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    return tx.Transformer.Visitor().Visit(input.Type);
}

internal static ж<ast.Node> transformJSDocTypeLiteral⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocTypeLiteral> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var (members, _) = tx.Transformer.Visitor().VisitSlice(input.JSDocPropertyTags);
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(members);
    var replacement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewTypeLiteralNode(evalᴛ3);
    tx.Transformer.EmitContext().SetOriginal(replacement, Ꮡinput.of(ast.JSDocTypeLiteral.ᏑJSDocTypeBase).of(ast.JSDocTypeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return replacement;
}

internal static partial ж<ast.Node> transformJSDocPropertyTag⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocParameterOrPropertyTag> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.Visit(input.TagName);
    var evalᴛ4 = tx.Transformer.Visitor();
    var evalᴛ5 = evalᴛ4.Visit(input.TypeExpression);
    var replacement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertySignatureDeclaration(
        nil,
        evalᴛ3,
        nil,
        evalᴛ5,
        nil);
    tx.Transformer.EmitContext().SetOriginal(replacement, Ꮡinput.of(ast.JSDocParameterOrPropertyTag.ᏑJSDocTagBase).of(ast.JSDocTagBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return replacement;
}

internal static ж<ast.Node> transformJSDocAllType⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocAllType> input) {
    var replacement = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordTypeNode(ast.KindAnyKeyword);
    tx.Transformer.EmitContext().SetOriginal(replacement, input.of(ast.JSDocAllType.ᏑJSDocTypeBase).of(ast.JSDocTypeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return replacement;
}

internal static partial ж<ast.Node> transformJSDocNullableType⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocNullableType> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = tx.Transformer.Visitor();
    var evalᴛ4 = evalᴛ3.Visit(input.Type);
    var evalᴛ5 = tx.Transformer.Factory();
    var evalᴛ6 = tx.Transformer.Factory();
    var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordExpression(ast.KindNullKeyword);
    var evalᴛ8 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewLiteralTypeNode(evalᴛ7);
    var evalᴛ9 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
        evalᴛ4,
        evalᴛ8
    ]));
    var replacement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewUnionTypeNode(evalᴛ9);
    tx.Transformer.EmitContext().SetOriginal(replacement, Ꮡinput.of(ast.JSDocNullableType.ᏑJSDocTypeBase).of(ast.JSDocTypeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return replacement;
}

internal static partial ж<ast.Node> transformJSDocNonNullableType⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocNonNullableType> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    return tx.Transformer.Visitor().Visit(input.Type);
}

internal static partial ж<ast.Node> transformJSDocVariadicType⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocVariadicType> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.Visit(input.Type);
    var replacement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrayTypeNode(evalᴛ3);
    tx.Transformer.EmitContext().SetOriginal(replacement, Ꮡinput.of(ast.JSDocVariadicType.ᏑJSDocTypeBase).of(ast.JSDocTypeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return replacement;
}

internal static partial ж<ast.Node> transformJSDocOptionalType⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.JSDocOptionalType> Ꮡinput) {
    ref var input = ref Ꮡinput.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = tx.Transformer.Visitor();
    var evalᴛ4 = evalᴛ3.Visit(input.Type);
    var evalᴛ5 = tx.Transformer.Factory();
    var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordTypeNode(ast.KindUndefinedKeyword);
    var evalᴛ7 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
        evalᴛ4,
        evalᴛ6
    ]));
    var replacement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewUnionTypeNode(evalᴛ7);
    tx.Transformer.EmitContext().SetOriginal(replacement, Ꮡinput.of(ast.JSDocOptionalType.ᏑJSDocTypeBase).of(ast.JSDocTypeBase.ᏑTypeNodeBase).of(ast.TypeNodeBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return replacement;
}

internal static ж<ast.Node> getNameExpressionPreferringIdentifier⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> ᏑnameExpr) {
    ref var nameExpr = ref ᏑnameExpr.DerefOrNull();

    if (ast.IsNumericLiteral(ᏑnameExpr)) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = nameExpr.Text();
        ᏑnameExpr = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewStringLiteral(evalᴛ2, ast.TokenFlagsNone); nameExpr = ref ᏑnameExpr.DerefOrNull();
    }
    if (ast.IsStringLiteralLike(ᏑnameExpr) && scanner.IsIdentifierText(nameExpr.Text(), core.LanguageVariantStandard)) {
        var evalᴛ3 = tx.Transformer.Factory();
        var evalᴛ4 = nameExpr.Text();
        var result = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(evalᴛ4);
        var kwKind = scanner.IdentifierToKeywordKind(result.AsIdentifier());
        if (kwKind == ast.KindUnknown || kwKind == ast.KindDefaultKeyword) {
            result.Parent = nameExpr.Parent;
            result.Flags &= unchecked((ast.NodeFlags)~(ast.NodeFlags)(ast.NodeFlagsSynthesized));
            return result;
        }
    }
    return ᏑnameExpr;
}

internal static bool isNotDeclareModifier(ж<astꓸModifier> Ꮡmod) {
    ref var mod = ref Ꮡmod.DerefOrNull();

    return mod.Kind != ast.KindDeclareKeyword;
}

internal static ж<ast.Node> stripDeclareModifiers⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (Ꮡnode == nil) {
        return default;
    }
    var mods = node.Modifiers();
    if (mods != nil) {
        var flags = node.ModifierFlags();
        if ((ast.ModifierFlags)(flags & ast.ModifierFlagsAmbient) != 0) {
            var filtered = core.Filter<ж<ast.Node>>(mods.Nodes, isNotDeclareModifier);
            Ꮡnode.AsMutable().SetModifiers(tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(filtered));
        }
    }
    return Ꮡnode;
}

internal static ж<ast.Node> visitCJSExportAssignments⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡexpression) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var expression = ref Ꮡexpression.DerefOrNull();

    if (Ꮡexpression != nil) {
        var (_, cleanupDiagnosticContext) = Ꮡtx.setupDiagnosticContext(Ꮡexpression);
        var cleanupDiagnosticContextʗ1 = cleanupDiagnosticContext;
        defer(cleanupDiagnosticContextʗ1, ref ᒐ);
        switch (ast.GetAssignmentDeclarationKind(Ꮡexpression)) {
        case var ᴛ when ᴛ == ast.JSDeclarationKindModuleExports: {
            if (tx.state.currentSourceFile.CommonJSModuleIndicator != nil) {
                var evalᴛ1 = expression.AsBinaryExpression();
                var result = Ꮡtx.transformExportAssignment(expression.Parent, Ꮡexpression, evalᴛ1.Right, true);
                if (result != nil) {
                    tx.cjsExportAssignment = result;
                    tx.resultHasScopeMarker = true;
                    tx.resultHasExternalModuleIndicator = true;
                }
            }
            break;
        }}

        return tx.cjsExportAssignmentVisitor.VisitEachChild(Ꮡexpression);
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitNestedExpression⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡexpression) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var expression = ref Ꮡexpression.DerefOrNull();

    if (Ꮡexpression != nil) {
        var (_, cleanupDiagnosticContext) = Ꮡtx.setupDiagnosticContext(Ꮡexpression);
        var cleanupDiagnosticContextʗ1 = cleanupDiagnosticContext;
        defer(cleanupDiagnosticContextʗ1, ref ᒐ);
        switch (ast.GetAssignmentDeclarationKind(Ꮡexpression)) {
        case var ᴛ when ᴛ == ast.JSDeclarationKindProperty: {
            Ꮡtx.transformExpandoAssignment(expression.AsBinaryExpression());
            break;
        }
        case var ᴛ when ᴛ == ast.JSDeclarationKindExportsProperty: {
            if (tx.state.currentSourceFile.CommonJSModuleIndicator != nil) {
                var result = Ꮡtx.transformCommonJSExport(Ꮡexpression, tx.getNameExpressionPreferringIdentifier(ast.GetElementOrPropertyAccessName(expression.AsBinaryExpression().Left)));
                if (result != nil) {
                    tx.cjsExportMembers = append(tx.cjsExportMembers, result);
                }
            }
            break;
        }
        case var ᴛ when ᴛ == ast.JSDeclarationKindObjectDefinePropertyExports: {
            if (tx.state.currentSourceFile.CommonJSModuleIndicator != nil) {
                var result = Ꮡtx.transformCommonJSExport(Ꮡexpression, tx.getNameExpressionPreferringIdentifier(expression.Arguments()[1]));
                if (result != nil) {
                    tx.cjsExportMembers = append(tx.cjsExportMembers, result);
                }
            }
            break;
        }}

        return tx.expressionVisitor.VisitEachChild(Ꮡexpression);
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void transformExpandoAssignment⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.BinaryExpression> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var left = node.Left;

    var symbol = node.Symbol;
    if (symbol == nil || (ast.SymbolFlags)(symbol.Flags & ast.SymbolFlagsAssignment) == 0) {
        return;
    }

    var ns = ast.GetLeftmostAccessExpression(left);
    if (ns == nil || ns.Kind != ast.KindIdentifier) {
        return;
    }

    var declaration = tx.resolver.GetReferencedValueDeclaration(ns);
    if (declaration == nil) {
        return;
    }

    if (tx.shouldStripInternal(declaration)) {
        return;
    }

    if (ast.IsVariableDeclaration(declaration) && declaration.Type() != nil) {
        return;
    }

    if (ast.IsFunctionDeclaration(declaration) && declaration.FunctionLikeData().FullSignature != nil) {
        return;
    }

    if (ast.IsVariableDeclaration(declaration) && !ast.IsFunctionLike(declaration.Initializer())) {
        return;
    }

    var host = declaration.Symbol();
    if (host == nil) {
        return;
    }

    var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = ns.Text();
    var name = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(evalᴛ2);
    @string property = tx.tryGetPropertyName(left);
    if (property == ""u8 || !scanner.IsIdentifierText(property, core.LanguageVariantStandard)) {
        return;
    }

    var hostId = tx.getExpandoHostId(declaration);

    if (ast.IsDeclaration(declaration) && isDeclarationAndNotVisible(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).EmitContext(), tx.resolver, declaration)) {
        tx.deferredExpandoAssignments[hostId] = append(tx.deferredExpandoAssignments[hostId], Ꮡnode);
        return;
    }

    if (ast.IsFunctionDeclaration(declaration) && !shouldEmitFunctionProperties(ref (declaration.AsFunctionDeclaration()).DerefOrNull())) {
        return;
    }

    Ꮡtx.transformExpandoHost(name, declaration);

    var exportName = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(property);
    var localName = tx.tryGetNameOfAssignedExpression(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    if (localName == nil && !tx.resolver.IsNameResolvable(tx.enclosingDeclaration, property) && !ast.IsNonContextualKeyword(scanner.StringToToken(exportName.Text()))) {
        localName = exportName;
    }
    if (localName == nil || ast.IsNonContextualKeyword(scanner.StringToToken(localName.Text()))) {
        localName = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().NewGeneratedNameForNode(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var (_, cleanupDiagnosticContext) = Ꮡtx.setupDiagnosticContext(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    var cleanupDiagnosticContextʗ1 = cleanupDiagnosticContext;
    defer(cleanupDiagnosticContextʗ1, ref ᒐ);

    if (ast.IsIdentifier(node.Right)) {
        var result = tx.transformBinaryExpressionToExportDeclaration(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), exportName);
        tx.expandoMembers[hostId] = append(tx.expandoMembers[hostId], result);
        return;
    }

    var preexistingExpandoHasExport = core.Some<ж<ast.Node>>(tx.expandoMembers[hostId], ast.IsExportDeclaration);
    ж<ast.ModifierList> varModifiers = default;

    if (preexistingExpandoHasExport) {
        var evalᴛ3 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ4 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ5 = ast.CreateModifiersFromModifierFlags(ast.ModifierFlagsExport, evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier);
        varModifiers = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(evalᴛ5);
    }

    var evalᴛ6 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ7 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ8 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ9 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
    var evalᴛ10 = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleBlock(evalᴛ9);
    var synthesizedNamespace = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleDeclaration(nil, ast.KindNamespaceKeyword, name, nil, evalᴛ10);
    synthesizedNamespace.Parent = tx.enclosingDeclaration;
    var declarationData = synthesizedNamespace.DeclarationData();
    declarationData.Symbol = host;
    var containerData = synthesizedNamespace.LocalsContainerData();
    containerData.Locals = new ast.SymbolTable(0);
    var evalᴛ11 = localName.Text();
    containerData.Locals[evalᴛ11] = symbol;

    var oldEnclosing = tx.enclosingDeclaration;
    tx.enclosingDeclaration = synthesizedNamespace;
    var oldEnclosingʗ1 = oldEnclosing;
    defer([GoFunc("(*DeclarationTransformer).transformExpandoAssignment.func1")] () => {
        Ꮡtx.Value.enclosingDeclaration = oldEnclosingʗ1;
    }, ref ᒐ);

    var evalᴛ12 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ13 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ14 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ15 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ16 = Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ17 = tx.ensureType(evalᴛ16, false);
    var evalᴛ18 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(localName, nil, evalᴛ17, nil);
    var evalᴛ19 = evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
        evalᴛ18
    ]));
    var evalᴛ20 = evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
        evalᴛ19,
        ast.NodeFlagsNone);
    var statements = slice<ж<astꓸStatement>>([
        evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
            varModifiers,
            evalᴛ20)
    ]);

    if (localName.Text() != exportName.Text()) {
        var evalᴛ21 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ22 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ23 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ24 = evalᴛ23.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportSpecifier(false, localName, exportName);
        var evalᴛ25 = evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(
            slice<ж<ast.Node>>([
                evalᴛ24
            ]));
        var namedExports = evalᴛ21.of(printer.NodeFactory.ᏑΔNodeFactory).NewNamedExports(evalᴛ25);
        statements = append(statements, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportDeclaration(nil, false, namedExports, nil, nil));
    }

    if (len(statements) > 1 && !preexistingExpandoHasExport) {
        foreach (var (_, decl) in range(tx.expandoMembers[hostId])) {
            var modifierFlags = (ast.ModifierFlags)(ast.ModifierFlagsExport | ast.GetCombinedModifierFlags(decl));
            var evalᴛ26 = decl.AsMutable();
            var evalᴛ27 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ28 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ29 = ast.CreateModifiersFromModifierFlags(modifierFlags, evalᴛ28.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier);
            evalᴛ26.SetModifiers(evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(evalᴛ29));
        }
    }
    tx.expandoMembers[hostId] = appendꓸꓸꓸ(tx.expandoMembers[hostId], statements);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static ast.NodeId getExpandoHostId⁔(/*this*/ ref DeclarationTransformer tx, ж<astꓸDeclaration> Ꮡdeclaration) {
    ref var declaration = ref Ꮡdeclaration.DerefOrNull();

    var root = core.IfElse(ast.IsVariableDeclaration(Ꮡdeclaration), declaration.Parent.Parent, Ꮡdeclaration);
    var id = ast.GetNodeId(tx.Transformer.EmitContext().MostOriginal(root));
    return id;
}

internal static void transformExpandoHost⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡname, ж<astꓸDeclaration> Ꮡdeclaration) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var name = ref Ꮡname.DerefOrNull();
    ref var declaration = ref Ꮡdeclaration.DerefOrNull();

    var root = core.IfElse(ast.IsVariableDeclaration(Ꮡdeclaration), declaration.Parent.Parent, Ꮡdeclaration);
    var id = tx.getExpandoHostId(Ꮡdeclaration);

    if (tx.expandoHosts[id, ꟷ] is (_, true)) {
        return;
    }

    var saveNeedsDeclare = tx.needsDeclare;
    tx.needsDeclare = true;

    var modifierFlags = tx.ensureModifierFlags(root);
    var defaultExport = (ast.ModifierFlags)(modifierFlags & ast.ModifierFlagsExport) != 0 && (ast.ModifierFlags)(modifierFlags & ast.ModifierFlagsDefault) != 0;

    tx.needsDeclare = saveNeedsDeclare;

    if (defaultExport) {
        modifierFlags |= (ast.ModifierFlags)(ast.ModifierFlagsAmbient);
        modifierFlags ^= (ast.ModifierFlags)(ast.ModifierFlagsDefault);
        modifierFlags ^= (ast.ModifierFlags)(ast.ModifierFlagsExport);
    }

    var (_, cleanupDiagnosticContext) = Ꮡtx.setupDiagnosticContext(Ꮡdeclaration);
    var cleanupDiagnosticContextʗ1 = cleanupDiagnosticContext;
    defer(cleanupDiagnosticContextʗ1, ref ᒐ);

    var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ3 = ast.CreateModifiersFromModifierFlags(modifierFlags, evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier);
    var modifiers = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(evalᴛ3);
    var replacement = new slice<ж<ast.Node>>(0);

    if (ast.IsFunctionDeclaration(Ꮡdeclaration)) {
        var (typeParameters, parameters, asteriskToken) = extractExpandoHostParams(Ꮡdeclaration);
        var evalᴛ4 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ5 = declaration.AsFunctionDeclaration();
        var evalᴛ6 = declaration.Name();
        var evalᴛ7 = tx.ensureTypeParams(Ꮡdeclaration, typeParameters);
        var evalᴛ8 = tx.updateParamList(Ꮡdeclaration, parameters);
        var evalᴛ9 = tx.ensureType(Ꮡdeclaration, false);
        replacement = append(replacement, evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionDeclaration(evalᴛ5, modifiers, asteriskToken, evalᴛ6, evalᴛ7, evalᴛ8, evalᴛ9, nil, nil));
    } else if (ast.IsVariableDeclaration(Ꮡdeclaration) && ast.IsFunctionExpressionOrArrowFunction(declaration.Initializer())) {
        var fn = declaration.Initializer();
        var (typeParameters, parameters, asteriskToken) = extractExpandoHostParams(fn);
        var evalᴛ10 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ11 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ12 = name.Text();
        var evalᴛ13 = evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(evalᴛ12);
        var evalᴛ14 = tx.ensureTypeParams(fn, typeParameters);
        var evalᴛ15 = tx.updateParamList(fn, parameters);
        var evalᴛ16 = tx.ensureType(fn, false);
        replacement = append(replacement, evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewFunctionDeclaration(modifiers, asteriskToken, evalᴛ13, evalᴛ14, evalᴛ15, evalᴛ16, nil, nil));
    } else {
        var evalᴛ17 = Ꮡtx.transformTopLevelDeclaration(Ꮡdeclaration);
        tx.expandoHosts[id] = evalᴛ17;
        return;
    }

    tx.state.reportExpandoFunctionErrors(Ꮡdeclaration);

    if (defaultExport) {
        if (ast.IsSourceFile(declaration.Parent)) {
            tx.resultHasExternalModuleIndicator = true;
        }
        tx.resultHasScopeMarker = true;
        replacement = append(replacement, Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportAssignment(nil, false, nil, Ꮡname));
    }

    var evalᴛ18 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
    var evalᴛ19 = evalᴛ18.of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList(replacement);
    tx.expandoHosts[id] = evalᴛ19;
    if (tx.lateStatementReplacementMap[id, ꟷ] is (_, true)) {
        var evalᴛ20 = Ꮡtx.createFullExpandoBlock(id);
        tx.lateStatementReplacementMap[id] = evalᴛ20;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static ж<ast.Node> createFullExpandoBlock⁔(/*this*/ ж<DeclarationTransformer> Ꮡtx, ast.NodeId id) {
    ref var tx = ref Ꮡtx.DerefOrNull();

    if (tx.deferredExpandoAssignments[id, ꟷ] is (var deferred, true)) {
        delete(tx.deferredExpandoAssignments, id);
        foreach (var (_, assignment) in range(deferred)) {
            Ꮡtx.transformExpandoAssignment(assignment);
        }
    }
    var n = tx.expandoHosts[id];
    {
        var (addOns, ok) = tx.expandoMembers[id, ꟷ]; if (ok) {
            ref var modifiers = ref heap<ж<ast.ModifierList>>(out var Ꮡmodifiers);
            ref var name = ref heap<ж<ast.Node>>(out var Ꮡname);
            slice<ж<ast.Node>> host = default;
            if (n != nil && n.Kind == ast.KindSyntaxList) {
                // for c := range n.AsSyntaxList().IterChildren()
                var seqᴛ1 = n.AsSyntaxList().of(ast.SyntaxList.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).of(ast.NodeDefault.ᏑNode).IterChildren();
                var rangeᴛ1 = new golib.RangeFuncState();
                seqᴛ1([GoFunc("(*DeclarationTransformer).createFullExpandoBlock-range1")] (ж<ast.Node> c) => {
                    rangeᴛ1.Enter();
                    if (c.Name() != nil) {
                        Ꮡname.ValueSlot = c.Name().Clone(new printer.NodeFactoryжNodeFactoryCoercible(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory()));
                        if (c.Modifiers() != nil) {
                            Ꮡmodifiers.ValueSlot = c.Modifiers().Clone(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory());
                        }
                        return rangeᴛ1.Break();
                    }
                    return rangeᴛ1.Continue();
                });
                rangeᴛ1.Exit();
                host = n.AsSyntaxList().Value.Children;
            } else if (n != nil) {
                name = n.Name().Clone(new printer.NodeFactoryжNodeFactoryCoercible(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory()));
                if (n.Modifiers() != nil) {
                    modifiers = n.Modifiers().Clone(Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).AsNodeFactory());
                }
                host = [n];
            }
            if (name != nil) {
                var evalᴛ1 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ2 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ3 = Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ4 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(addOns);
                var evalᴛ5 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleBlock(evalᴛ4);
                var moduleDecl = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewModuleDeclaration(
                    modifiers,
                    ast.KindNamespaceKeyword,
                    name,
                    nil,
                    evalᴛ5);
                var members = append(host, moduleDecl);
                return Ꮡtx.of(DeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewSyntaxList(members);
            }
        }
    }
    return n;
}

internal static (ж<astꓸTypeParameterList> typeParameters, ж<astꓸParameterList> parameters, ж<astꓸTokenNode> asteriskToken) extractExpandoHostParams(ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindFunctionExpression: {
        var fn = node.AsFunctionExpression();
        return ((~fn).TypeParameters, (~fn).Parameters, fn.AsteriskToken);
    }
    case var ᴛ when ᴛ == ast.KindArrowFunction: {
        var fn = node.AsArrowFunction();
        return ((~fn).TypeParameters, (~fn).Parameters, fn.AsteriskToken);
    }
    default: {
        var fn = node.AsFunctionDeclaration();
        return ((~fn).TypeParameters, (~fn).Parameters, fn.AsteriskToken);
    }}

}

internal static partial @string tryGetPropertyName⁔(/*this*/ ref DeclarationTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsElementAccessExpression(Ꮡnode)) {
        var evalᴛ1 = node.AsElementAccessExpression();
        return tx.resolver.GetElementAccessExpressionName(evalᴛ1);
    }
    if (ast.IsPropertyAccessExpression(Ꮡnode)) {
        return node.Name().Text();
    }
    return "";
}

} // end declarations_package

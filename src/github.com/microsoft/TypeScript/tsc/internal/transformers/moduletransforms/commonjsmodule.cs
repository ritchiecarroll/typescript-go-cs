namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using slices = slices_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using binder = go.github.com.microsoft.TypeScript.tsc.@internal.binder_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using iter = iter_package;

partial class moduletransforms_package {

partial struct CommonJSModuleTransformer {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer Transformer;
    internal ж<ast.NodeVisitor> topLevelVisitor;
    internal ж<ast.NodeVisitor> topLevelNestedVisitor;
    internal ж<ast.NodeVisitor> discardedValueVisitor;
    internal ж<ast.NodeVisitor> assignmentPatternVisitor;
    internal ж<core.CompilerOptions> compilerOptions;
    internal binder.ReferenceResolver resolver;
    internal Func<ast.HasFileName, core.ModuleKind> getEmitModuleFormatOfFile;
    internal core.ModuleKind moduleKind;
    internal core.ScriptTarget languageVersion;
    internal ж<ast.SourceFile> currentSourceFile;
    internal ж<externalModuleInfo> currentModuleInfo;
    internal ж<ast.Node> parentNode;
    internal ж<ast.Node> currentNode;
}

public static ж<transformers.Transformer> NewCommonJSModuleTransformer(ж<transformers.TransformOptions> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    var compilerOptions = opts.CompilerOptions;
    var emitContext = opts.Context;
    var tx = Ꮡ(new CommonJSModuleTransformer(compilerOptions: compilerOptions, resolver: opts.Resolver, getEmitModuleFormatOfFile: opts.GetEmitModuleFormatOfFile));
    tx.topLevelVisitor = emitContext.NewNodeVisitor(tx.visitTopLevel);
    tx.topLevelNestedVisitor = emitContext.NewNodeVisitor(tx.visitTopLevelNested);
    tx.discardedValueVisitor = emitContext.NewNodeVisitor(tx.visitDiscardedValue);
    tx.assignmentPatternVisitor = emitContext.NewNodeVisitor(tx.visitAssignmentPattern);
    tx.languageVersion = compilerOptions.GetEmitScriptTarget();
    tx.moduleKind = compilerOptions.GetEmitModuleKind();
    return tx.of(CommonJSModuleTransformer.ᏑTransformer).NewTransformer(tx.visit, emitContext);
}

internal static ж<ast.Node> /*grandparentNode*/ pushNode⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.Node> node) {
    ж<ast.Node> grandparentNode = default;

    grandparentNode = tx.parentNode;
    tx.parentNode = tx.currentNode;
    tx.currentNode = node;
    return grandparentNode;
}

internal static void popNode⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.Node> grandparentNode) {
    tx.currentNode = tx.parentNode;
    tx.parentNode = grandparentNode;
}

internal static ж<ast.Node> visitTopLevel⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var grandparentNode = tx.pushNode(Ꮡnode);
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindImportDeclaration: {
        Ꮡnode = tx.visitTopLevelImportDeclaration(node.AsImportDeclaration()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindImportEqualsDeclaration: {
        Ꮡnode = tx.visitTopLevelImportEqualsDeclaration(node.AsImportEqualsDeclaration()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindExportDeclaration: {
        Ꮡnode = tx.visitTopLevelExportDeclaration(node.AsExportDeclaration()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindExportAssignment: {
        Ꮡnode = tx.visitTopLevelExportAssignment(node.AsExportAssignment()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindFunctionDeclaration: {
        Ꮡnode = tx.visitTopLevelFunctionDeclaration(node.AsFunctionDeclaration()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindClassDeclaration: {
        Ꮡnode = tx.visitTopLevelClassDeclaration(node.AsClassDeclaration()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindVariableStatement: {
        Ꮡnode = Ꮡtx.visitTopLevelVariableStatement(node.AsVariableStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    default: {
        Ꮡnode = Ꮡtx.visitTopLevelNestedNoStack(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        break;
    }}

    return Ꮡnode;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitTopLevelNested⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> node) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();

    var grandparentNode = tx.pushNode(node);
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);

    return Ꮡtx.visitTopLevelNestedNoStack(node);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitTopLevelNestedNoStack⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindVariableStatement: {
        Ꮡnode = Ꮡtx.visitTopLevelVariableStatement(node.AsVariableStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindForStatement: {
        Ꮡnode = tx.visitTopLevelNestedForStatement(node.AsForStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindForInStatement || ᴛ == ast.KindForOfStatement: {
        Ꮡnode = tx.visitTopLevelNestedForInOrOfStatement(node.AsForInOrOfStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindDoStatement: {
        Ꮡnode = tx.visitTopLevelNestedDoStatement(node.AsDoStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindWhileStatement: {
        Ꮡnode = tx.visitTopLevelNestedWhileStatement(node.AsWhileStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindLabeledStatement: {
        Ꮡnode = tx.visitTopLevelNestedLabeledStatement(node.AsLabeledStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindWithStatement: {
        Ꮡnode = tx.visitTopLevelNestedWithStatement(node.AsWithStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindIfStatement: {
        Ꮡnode = tx.visitTopLevelNestedIfStatement(node.AsIfStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindSwitchStatement: {
        Ꮡnode = tx.visitTopLevelNestedSwitchStatement(node.AsSwitchStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindCaseBlock: {
        Ꮡnode = tx.visitTopLevelNestedCaseBlock(node.AsCaseBlock()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindCaseClause || ᴛ == ast.KindDefaultClause: {
        Ꮡnode = tx.visitTopLevelNestedCaseOrDefaultClause(node.AsCaseOrDefaultClause()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindTryStatement: {
        Ꮡnode = tx.visitTopLevelNestedTryStatement(node.AsTryStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindCatchClause: {
        Ꮡnode = tx.visitTopLevelNestedCatchClause(node.AsCatchClause()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindBlock: {
        Ꮡnode = tx.visitTopLevelNestedBlock(node.AsBlock()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    default: {
        Ꮡnode = Ꮡtx.visitNoStack(Ꮡnode, false); node = ref Ꮡnode.DerefOrNull();
        break;
    }}

    return Ꮡnode;
}

internal static ж<ast.Node> visit⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> node) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();

    var grandparentNode = tx.pushNode(node);
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);

    return Ꮡtx.visitNoStack(node, false);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitNoStack⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode, bool resultIsDiscarded) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (!ast.IsSourceFile(Ꮡnode) && (ast.SubtreeFacts)(node.SubtreeFacts() & ((ast.SubtreeFacts)(ast.SubtreeContainsDynamicImport | ast.SubtreeContainsIdentifier))) == 0) {
        return Ꮡnode;
    }

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindSourceFile: {
        Ꮡnode = Ꮡtx.visitSourceFile(node.AsSourceFile()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindForStatement: {
        Ꮡnode = tx.visitForStatement(node.AsForStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindForInStatement || ᴛ == ast.KindForOfStatement: {
        Ꮡnode = tx.visitForInOrOfStatement(node.AsForInOrOfStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindExpressionStatement: {
        Ꮡnode = tx.visitExpressionStatement(node.AsExpressionStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindVoidExpression: {
        Ꮡnode = tx.visitVoidExpression(node.AsVoidExpression()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindParenthesizedExpression: {
        Ꮡnode = tx.visitParenthesizedExpression(node.AsParenthesizedExpression(), resultIsDiscarded); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindPartiallyEmittedExpression: {
        Ꮡnode = tx.visitPartiallyEmittedExpression(node.AsPartiallyEmittedExpression(), resultIsDiscarded); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindCallExpression: {
        Ꮡnode = tx.visitCallExpression(node.AsCallExpression()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindTaggedTemplateExpression: {
        Ꮡnode = tx.visitTaggedTemplateExpression(node.AsTaggedTemplateExpression()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindBinaryExpression: {
        Ꮡnode = Ꮡtx.visitBinaryExpression(node.AsBinaryExpression(), resultIsDiscarded); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindPrefixUnaryExpression: {
        Ꮡnode = tx.visitPrefixUnaryExpression(node.AsPrefixUnaryExpression(), resultIsDiscarded); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindPostfixUnaryExpression: {
        Ꮡnode = tx.visitPostfixUnaryExpression(node.AsPostfixUnaryExpression(), resultIsDiscarded); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindShorthandPropertyAssignment: {
        Ꮡnode = tx.visitShorthandPropertyAssignment(node.AsShorthandPropertyAssignment()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindIdentifier: {
        Ꮡnode = tx.visitIdentifier(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    default: {
        Ꮡnode = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        break;
    }}

    return Ꮡnode;
}

internal static ж<ast.Node> visitDiscardedValue⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> node) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();

    var grandparentNode = tx.pushNode(node);
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);

    return Ꮡtx.visitNoStack(node, true);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitAssignmentPattern⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> node) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();

    var grandparentNode = tx.pushNode(node);
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);

    return Ꮡtx.visitAssignmentPatternNoStack(node);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitAssignmentPatternNoStack⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindObjectLiteralExpression || ᴛ == ast.KindArrayLiteralExpression: {
        Ꮡnode = tx.assignmentPatternVisitor.VisitEachChild(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindPropertyAssignment: {
        Ꮡnode = tx.visitAssignmentProperty(node.AsPropertyAssignment()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindShorthandPropertyAssignment: {
        Ꮡnode = Ꮡtx.visitShorthandAssignmentProperty(node.AsShorthandPropertyAssignment()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindSpreadAssignment: {
        Ꮡnode = Ꮡtx.visitAssignmentRestProperty(node.AsSpreadAssignment()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindSpreadElement: {
        Ꮡnode = Ꮡtx.visitAssignmentRestElement(node.AsSpreadElement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    default: {
        if (ast.IsExpression(Ꮡnode)) {
            Ꮡnode = Ꮡtx.visitAssignmentElement(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
            break;
        }

        Ꮡnode = Ꮡtx.visitNoStack(Ꮡnode, false); node = ref Ꮡnode.DerefOrNull();
        break;
    }}

    return Ꮡnode;
}

internal static ж<ast.Node> visitSourceFile⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.IsDeclarationFile || !(ast.IsEffectiveExternalModule(Ꮡnode, tx.compilerOptions) || (ast.SubtreeFacts)(Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).SubtreeFacts() & ast.SubtreeContainsDynamicImport) != 0)) {
        return Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }

    tx.currentSourceFile = Ꮡnode;
    var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext();
    tx.currentModuleInfo = collectExternalModuleInfo(Ꮡnode, tx.compilerOptions, evalᴛ1, tx.resolver);
    var updated = Ꮡtx.transformCommonJSModule(Ꮡnode);
    tx.currentSourceFile = default;
    tx.currentModuleInfo = default;
    return updated;
}

internal static bool shouldEmitUnderscoreUnderscoreESModule⁔(/*this*/ ref CommonJSModuleTransformer tx) {
    if (tspath.FileExtensionIsOneOf(tx.currentSourceFile.FileName(), tspath.SupportedJSExtensionsFlat) && tx.currentSourceFile.CommonJSModuleIndicator != nil && (tx.currentSourceFile.ExternalModuleIndicator == nil || tx.currentSourceFile.ExternalModuleIndicator.Kind == ast.KindSourceFile)) {
        return false;
    }
    if (tx.currentModuleInfo.exportEquals == nil && ast.IsExternalModule(tx.currentSourceFile)) {
        return true;
    }
    return false;
}

internal static ж<astꓸStatement> createUnderscoreUnderscoreESModule⁔(/*this*/ ref CommonJSModuleTransformer tx) {
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = tx.Transformer.Factory();
    var evalᴛ4 = tx.Transformer.Factory();
    var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("Object");
    var evalᴛ6 = tx.Transformer.Factory();
    var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("defineProperty");
    var evalᴛ8 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
        evalᴛ5,
        nil,
        evalᴛ7,
        ast.NodeFlagsNone);
    var evalᴛ9 = tx.Transformer.Factory();
    var evalᴛ10 = tx.Transformer.Factory();
    var evalᴛ11 = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
    var evalᴛ12 = tx.Transformer.Factory();
    var evalᴛ13 = evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewStringLiteral("__esModule", ast.TokenFlagsNone);
    var evalᴛ14 = tx.Transformer.Factory();
    var evalᴛ15 = tx.Transformer.Factory();
    var evalᴛ16 = tx.Transformer.Factory();
    var evalᴛ17 = tx.Transformer.Factory();
    var evalᴛ18 = evalᴛ17.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("value");
    var evalᴛ19 = tx.Transformer.Factory();
    var evalᴛ20 = evalᴛ19.NewTrueExpression();
    var evalᴛ21 = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(
        nil,
        evalᴛ18,
        nil,
        nil,
        evalᴛ20);
    var evalᴛ22 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
        evalᴛ21
    ]));
    var evalᴛ23 = evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(
        evalᴛ22,
        false);
    var evalᴛ24 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
        evalᴛ11,
        evalᴛ13,
        evalᴛ23
    ]));
    var evalᴛ25 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
        evalᴛ8,
        nil,
        nil,
        evalᴛ24,
        ast.NodeFlagsNone);
    var statement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
        evalᴛ25);
    tx.Transformer.EmitContext().SetEmitFlags(statement, printer.EFCustomPrologue);
    return statement;
}

internal static ж<ast.Node> transformCommonJSModule⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().StartVariableEnvironment();

    var (prologue, rest) = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().SplitStandardPrologue(node.Statements.Nodes);
    ref var statements = ref heap<slice<ж<astꓸStatement>>>(slices.Clone<slice<ж<astꓸStatement>>, ж<astꓸStatement>>(prologue), out var Ꮡstatements);

    (var custom, rest) = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().SplitCustomPrologue(rest);
    var (ᴛ1, ᴛ2) = tx.topLevelVisitor.VisitSlice(custom);
    var evalᴛ1 = core.FirstResult(ᴛ1, ᴛ2);
    statements = appendꓸꓸꓸ(statements, evalᴛ1);

    if (tx.shouldEmitUnderscoreUnderscoreESModule()) {
        var evalᴛ2 = tx.createUnderscoreUnderscoreESModule();
        statements = append(statements, evalᴛ2);
    }

    if (len(tx.currentModuleInfo.exportedNames) > 0) {
        const nint chunkSize = 50;
        nint l = len(tx.currentModuleInfo.exportedNames);
        for (nint i = 0; i < l; i += chunkSize) {
            var right = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().NewVoidZeroExpression();
            foreach (var (_, nextId) in range(tx.currentModuleInfo.exportedNames.slice(i, min(i + chunkSize, l)))) {
                ж<astꓸExpression> left = default;
                if (nextId.Kind == ast.KindStringLiteral) {
                    var evalᴛ3 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                    var evalᴛ4 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                    var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
                    var evalᴛ6 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                    var evalᴛ7 = evalᴛ6.NewStringLiteralFromNode(nextId);
                    left = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewElementAccessExpression(
                        evalᴛ5,
                        nil,
                        evalᴛ7,
                        ast.NodeFlagsNone);
                } else {
                    var name = nextId.Clone(new printer.NodeFactoryжNodeFactoryCoercible(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory()));
                    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().SetEmitFlags(name, (printer.EmitFlags)(printer.EFNoSourceMap | printer.EFNoComments));
                    var evalᴛ8 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                    var evalᴛ9 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                    var evalᴛ10 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
                    left = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                        evalᴛ10,
                        nil,
                        name,
                        ast.NodeFlagsNone);
                }
                right = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().NewAssignmentExpression(left, right);
            }
            var statement = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(right);
            Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, printer.EFCustomPrologue);
            statements = append(statements, statement);
        }
    }

    nint exportedFunctionsStart = len(statements);
    // for f := range tx.currentModuleInfo.exportedFunctions.Values()
    var seqᴛ1 = tx.currentModuleInfo.ᏑexportedFunctions.Values();
    var rangeᴛ1 = new golib.RangeFuncState();
    seqᴛ1([GoFunc("(*CommonJSModuleTransformer).transformCommonJSModule-range1")] (ж<astꓸFunctionDeclarationNode> f) => {
        rangeᴛ1.Enter();
        var evalᴛ11 = f.AsNode();
        Ꮡstatements.ValueSlot = Ꮡtx.appendExportsOfClassOrFunctionDeclaration(Ꮡstatements.ValueSlot, evalᴛ11);
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();
    foreach (var (_, s) in range(statements.slice(exportedFunctionsStart))) {
        Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AddEmitFlags(s, printer.EFCustomPrologue);
    }

    (rest, _) = tx.topLevelVisitor.VisitSlice(rest);
    statements = appendꓸꓸꓸ(statements, rest);

    statements = Ꮡtx.appendExportEqualsIfNeeded(statements);

    statements = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().EndAndMergeVariableEnvironment(statements);

    var statementList = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(statements);
    statementList.Loc = node.Statements.Loc;
    var result = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSourceFile(Ꮡnode, statementList, node.EndOfFileToken).AsSourceFile();
    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AddEmitHelper(result.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().ReadEmitHelpers().ꓸꓸꓸ);

    var evalᴛ12 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext();
    var evalᴛ13 = tx.getEmitModuleFormatOfFile(new ast.SourceFileжHasFileName(Ꮡnode));
    var externalHelpersImportDeclaration = createExternalHelpersImportDeclarationIfNeeded(evalᴛ12, result, tx.compilerOptions, evalᴛ13, false, false, false);
    if (externalHelpersImportDeclaration != nil) {
        var (prologueΔ1, restΔ1) = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().SplitStandardPrologue((~result).Statements.Nodes);
        (var customΔ1, restΔ1) = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().SplitCustomPrologue(restΔ1);
        var statementsΔ1 = slices.Clone<slice<ж<astꓸStatement>>, ж<astꓸStatement>>(prologueΔ1);
        statementsΔ1 = appendꓸꓸꓸ(statementsΔ1, customΔ1);
        statementsΔ1 = append(statementsΔ1, tx.topLevelVisitor.VisitNode(externalHelpersImportDeclaration));
        statementsΔ1 = appendꓸꓸꓸ(statementsΔ1, restΔ1);
        var statementListΔ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(statementsΔ1);
        statementListΔ1.Loc = result.Value.Statements.Loc;
        result = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSourceFile(result, statementListΔ1, node.EndOfFileToken).AsSourceFile();
    }

    return result.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
}

internal static slice<ж<astꓸStatement>> appendExportEqualsIfNeeded⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, slice<ж<astꓸStatement>> statements) {
    ref var tx = ref Ꮡtx.DerefOrNull();

    if (tx.currentModuleInfo.exportEquals != nil) {
        var expressionResult = Ꮡtx.visitExportEquals(tx.currentModuleInfo.exportEquals);
        if (expressionResult != nil) {
            var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ2 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ3 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ4 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("module");
            var evalᴛ6 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
            var evalᴛ8 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                evalᴛ5,
                nil,
                evalᴛ7,
                ast.NodeFlagsNone);
            var evalᴛ9 = evalᴛ2.NewAssignmentExpression(
                evalᴛ8,
                expressionResult);
            var statement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
                evalᴛ9);

            Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AssignCommentAndSourceMapRanges(statement, tx.currentModuleInfo.exportEquals.of(ast.ExportAssignment.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
            Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, printer.EFNoComments);
            statements = append(statements, statement);
        }
    }
    return statements;
}

internal static ж<astꓸExpression> visitExportEquals⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.ExportAssignment> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var grandparentNode = tx.pushNode(Ꮡnode.of(ast.ExportAssignment.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);
    return Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor().VisitNode(node.Expression);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<ж<astꓸStatement>> appendExportsOfImportDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.ImportDeclaration> Ꮡdecl) {
    ref var decl = ref Ꮡdecl.DerefOrNull();

    if (tx.currentModuleInfo.exportEquals != nil) {
        return statements;
    }

    var importClause = decl.ImportClause;
    if (importClause == nil) {
        return statements;
    }

    var seen = Ꮡ(new collections.Set<@string>());
    if (importClause.Name() != nil) {
        statements = tx.appendExportsOfDeclaration(statements, importClause, seen, false);
    }

    var namedBindings = importClause.AsImportClause().NamedBindings;
    if (namedBindings != nil) {
        switch (namedBindings.Kind) {
        case var ᴛ when ᴛ == ast.KindNamespaceImport: {
            statements = tx.appendExportsOfDeclaration(statements, namedBindings, seen, false);
            break;
        }
        case var ᴛ when ᴛ == ast.KindNamedImports: {
            foreach (var (_, importBinding) in range(namedBindings.Elements())) {
                statements = tx.appendExportsOfDeclaration(statements, importBinding, seen, true);
            }
            break;
        }}

    }

    return statements;
}

internal static slice<ж<astꓸStatement>> appendExportsOfVariableStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.VariableStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    return tx.appendExportsOfVariableDeclarationList(statements, node.DeclarationList.AsVariableDeclarationList(), false);
}

internal static slice<ж<astꓸStatement>> appendExportsOfVariableDeclarationList⁔(/*this*/ ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.VariableDeclarationList> Ꮡnode, bool isForInOrOfInitializer) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (tx.currentModuleInfo.exportEquals != nil) {
        return statements;
    }

    foreach (var (_, decl) in range(node.Declarations.Nodes)) {
        statements = tx.appendExportsOfBindingElement(statements, decl, isForInOrOfInitializer);
    }

    return statements;
}

internal static slice<ж<astꓸStatement>> appendExportsOfBindingElement⁔(/*this*/ ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<ast.Node> Ꮡdecl, bool isForInOrOfInitializer) {
    ref var decl = ref Ꮡdecl.DerefOrNull();

    if (tx.currentModuleInfo.exportEquals != nil || decl.Name() == nil) {
        return statements;
    }

    if (ast.IsBindingPattern(decl.Name())) {
        foreach (var (_, element) in range(decl.Name().Elements())) {
            if (!ast.IsOmittedExpression(element)) {
                statements = tx.appendExportsOfBindingElement(statements, element, isForInOrOfInitializer);
            }
        }
    } else if (!transformers.IsGeneratedIdentifier(tx.Transformer.EmitContext(), decl.Name()) && (!ast.IsVariableDeclaration(Ꮡdecl) || decl.Initializer() != nil || isForInOrOfInitializer)) {
        statements = tx.appendExportsOfDeclaration(statements, Ꮡdecl, nil, false);
    }

    return statements;
}

internal static slice<ж<astꓸStatement>> appendExportsOfClassOrFunctionDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<astꓸDeclaration> Ꮡdecl) {
    ref var decl = ref Ꮡdecl.DerefOrNull();

    if (tx.currentModuleInfo.exportEquals != nil) {
        return statements;
    }

    var seen = Ꮡ(new collections.Set<@string>());
    if (ast.HasSyntacticModifier(Ꮡdecl, ast.ModifierFlagsExport)) {
        ж<astꓸIdentifierNode> exportName = default;
        if (ast.HasSyntacticModifier(Ꮡdecl, ast.ModifierFlagsDefault)) {
            exportName = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("default");
        } else {
            exportName = tx.Transformer.Factory().GetDeclarationName(Ꮡdecl);
        }

        var exportValue = tx.Transformer.Factory().GetLocalName(Ꮡdecl);
        statements = tx.appendExportStatement(statements, seen, exportName, exportValue, Ꮡdecl.ᏑLoc, false, false);
    }

    if (decl.Name() != nil) {
        return tx.appendExportsOfDeclaration(statements, Ꮡdecl, seen, false);
    }

    return statements;
}

internal static slice<ж<astꓸStatement>> appendExportsOfDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<astꓸDeclaration> Ꮡdecl, ж<collections.Set<@string>> Ꮡseen, bool liveBinding) {
    ref var decl = ref Ꮡdecl.DerefOrNull();
    ref var seen = ref Ꮡseen.DerefOrNull();

    if (tx.currentModuleInfo.exportEquals != nil) {
        return statements;
    }

    if (Ꮡseen == nil) {
        Ꮡseen = Ꮡ(new collections.Set<@string>()); seen = ref Ꮡseen.DerefOrNull();
    }

    var name = decl.Name(); if (tx.currentModuleInfo.ᏑexportSpecifiers.Len() > 0 && name != nil && ast.IsIdentifier(name)) {
        name = tx.Transformer.Factory().GetDeclarationName(Ꮡdecl);
        var evalᴛ1 = name.Text();
        var exportSpecifiers = tx.currentModuleInfo.ᏑexportSpecifiers.Get(evalᴛ1);
        if (len(exportSpecifiers) > 0) {
            var exportValue = tx.visitExpressionIdentifier(name);
            foreach (var (_, exportSpecifier) in range(exportSpecifiers)) {
                statements = tx.appendExportStatement(statements, Ꮡseen, exportSpecifier.Name(), exportValue, exportSpecifier.Name().ᏑLoc, false, liveBinding);
            }
        }
    }

    return statements;
}

internal static slice<ж<astꓸStatement>> appendExportStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, slice<ж<astꓸStatement>> statements, ж<collections.Set<@string>> Ꮡseen, ж<astꓸModuleExportName> ᏑexportName, ж<astꓸExpression> expression, ж<core.TextRange> location, bool allowComments, bool liveBinding) {
    ref var seen = ref Ꮡseen.DerefOrNull();
    ref var exportName = ref ᏑexportName.DerefOrNull();

    if (exportName.Kind != ast.KindStringLiteral) {
        if (Ꮡseen.Has(exportName.Text())) {
            return statements;
        }
        seen.Add(exportName.Text());
    }
    statements = append(statements, tx.createExportStatement(ᏑexportName, expression, location, allowComments, liveBinding));
    return statements;
}

internal static ж<astꓸStatement> createExportStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸModuleExportName> name, ж<astꓸExpression> value, ж<core.TextRange> Ꮡlocation, bool allowComments, bool liveBinding) {
    ref var location = ref Ꮡlocation.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.createExportExpression(name, value, nil, liveBinding);
    var statement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(evalᴛ2);
    if (Ꮡlocation != nil) {
        tx.Transformer.EmitContext().SetCommentRange(statement, location);
    }
    tx.Transformer.EmitContext().AddEmitFlags(statement, printer.EFStartOnNewLine);
    if (!allowComments) {
        tx.Transformer.EmitContext().AddEmitFlags(statement, printer.EFNoComments);
    }
    return statement;
}

internal static ж<astꓸExpression> createExportExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸModuleExportName> Ꮡname, ж<astꓸExpression> value, ж<core.TextRange> Ꮡlocation, bool liveBinding) {
    ref var name = ref Ꮡname.DerefOrNull();
    ref var location = ref Ꮡlocation.DerefOrNull();

    ж<astꓸExpression> expression = default;
    if (liveBinding) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = tx.Transformer.Factory();
        var evalᴛ4 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("Object");
        var evalᴛ5 = tx.Transformer.Factory();
        var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("defineProperty");
        var evalᴛ7 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
            evalᴛ4,
            nil,
            evalᴛ6,
            ast.NodeFlagsNone);
        var evalᴛ8 = tx.Transformer.Factory();
        var evalᴛ9 = tx.Transformer.Factory();
        var evalᴛ10 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
        var evalᴛ11 = tx.Transformer.Factory();
        var evalᴛ12 = evalᴛ11.NewStringLiteralFromNode(Ꮡname);
        var evalᴛ13 = tx.Transformer.Factory();
        var evalᴛ14 = tx.Transformer.Factory();
        var evalᴛ15 = tx.Transformer.Factory();
        var evalᴛ16 = tx.Transformer.Factory();
        var evalᴛ17 = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("enumerable");
        var evalᴛ18 = tx.Transformer.Factory();
        var evalᴛ19 = evalᴛ18.NewTrueExpression();
        var evalᴛ20 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(
            nil,
            evalᴛ17,
            nil,
            nil,
            evalᴛ19);
        var evalᴛ21 = tx.Transformer.Factory();
        var evalᴛ22 = tx.Transformer.Factory();
        var evalᴛ23 = evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("get");
        var evalᴛ24 = tx.Transformer.Factory();
        var evalᴛ25 = tx.Transformer.Factory();
        var evalᴛ26 = evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
        var evalᴛ27 = tx.Transformer.Factory();
        var evalᴛ28 = tx.Transformer.Factory();
        var evalᴛ29 = tx.Transformer.Factory();
        var evalᴛ30 = evalᴛ29.of(printer.NodeFactory.ᏑΔNodeFactory).NewReturnStatement(value);
        var evalᴛ31 = evalᴛ28.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
            evalᴛ30
        ]));
        var evalᴛ32 = evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(
            evalᴛ31,
            false);
        var evalᴛ33 = evalᴛ24.of(printer.NodeFactory.ᏑΔNodeFactory).NewFunctionExpression(
            nil,
            nil,
            nil,
            nil,
            evalᴛ26,
            nil,
            nil,
            evalᴛ32);
        var evalᴛ34 = evalᴛ21.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(
            nil,
            evalᴛ23,
            nil,
            nil,
            evalᴛ33);
        var evalᴛ35 = evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
            evalᴛ20,
            evalᴛ34
        ]));
        var evalᴛ36 = evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(
            evalᴛ35,
            false);
        var evalᴛ37 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
            evalᴛ10,
            evalᴛ12,
            evalᴛ36
        ]));
        expression = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
            evalᴛ7,
            nil,
            nil,
            evalᴛ37,
            ast.NodeFlagsNone);
    } else {
        ж<astꓸExpression> left = default;
        if (name.Kind == ast.KindStringLiteral) {
            var evalᴛ38 = tx.Transformer.Factory();
            var evalᴛ39 = tx.Transformer.Factory();
            var evalᴛ40 = evalᴛ39.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
            var evalᴛ41 = tx.Transformer.Factory();
            var evalᴛ42 = evalᴛ41.NewStringLiteralFromNode(Ꮡname);
            left = evalᴛ38.of(printer.NodeFactory.ᏑΔNodeFactory).NewElementAccessExpression(
                evalᴛ40,
                nil,
                evalᴛ42,
                ast.NodeFlagsNone);
        } else {
            var evalᴛ43 = tx.Transformer.Factory();
            var evalᴛ44 = tx.Transformer.Factory();
            var evalᴛ45 = evalᴛ44.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
            var evalᴛ46 = tx.Transformer.Factory();
            var evalᴛ47 = name.Clone(new printer.NodeFactoryжNodeFactoryCoercible(evalᴛ46));
            left = evalᴛ43.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                evalᴛ45,
                nil,
                evalᴛ47,
                ast.NodeFlagsNone);
        }
        expression = tx.Transformer.Factory().NewAssignmentExpression(left, value);
    }
    if (Ꮡlocation != nil) {
        tx.Transformer.EmitContext().SetCommentRange(expression, location);
    }
    return expression;
}

internal static ж<ast.Node> createRequireCall⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.Node> node) {
    slice<ж<astꓸExpression>> args = default;
    var moduleName = getExternalModuleNameLiteral(tx.Transformer.Factory(), node, ref (tx.currentSourceFile).DerefOrNull(), default, default, ref (tx.compilerOptions).DerefOrNull());
    if (moduleName != nil) {
        args = append(args, rewriteModuleSpecifier(tx.Transformer.EmitContext(), moduleName, tx.compilerOptions));
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("require");
    var evalᴛ4 = tx.Transformer.Factory();
    var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(args);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
        evalᴛ3,
        nil,
        nil,
        evalᴛ5,
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> getHelperExpressionForExport⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ExportDeclaration> node, ж<astꓸExpression> innerExpr) {
    if (getExportNeedsImportStarHelper(node)) {
        return tx.Transformer.Visitor().VisitNode(tx.Transformer.Factory().NewImportStarHelper(innerExpr));
    }
    return innerExpr;
}

internal static ж<astꓸExpression> getHelperExpressionForImport⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ImportDeclaration> node, ж<astꓸExpression> innerExpr) {
    if (getImportNeedsImportStarHelper(node)) {
        return tx.Transformer.Visitor().VisitNode(tx.Transformer.Factory().NewImportStarHelper(innerExpr));
    }
    if (getImportNeedsImportDefaultHelper(node)) {
        return tx.Transformer.Visitor().VisitNode(tx.Transformer.Factory().NewImportDefaultHelper(innerExpr));
    }
    return innerExpr;
}

internal static ж<ast.Node> visitTopLevelImportDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ImportDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.ImportClause == nil) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ3 = tx.createRequireCall(evalᴛ2);
        var statement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(evalᴛ3);
        tx.Transformer.EmitContext().SetOriginal(statement, Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(statement, Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        return statement;
    }

    slice<ж<astꓸStatement>> statements = default;
    slice<ж<astꓸVariableDeclarationNode>> variables = default;
    var namespaceDeclaration = ast.GetNamespaceDeclarationNode(Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    if (namespaceDeclaration != nil && !ast.IsDefaultImport(Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = namespaceDeclaration.Name();
        var evalᴛ6 = tx.Transformer.Factory();
        var evalᴛ7 = evalᴛ5.Clone(new printer.NodeFactoryжNodeFactoryCoercible(evalᴛ6));
        var evalᴛ8 = Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ9 = tx.createRequireCall(evalᴛ8);
        var evalᴛ10 = tx.getHelperExpressionForImport(Ꮡnode, evalᴛ9);
        variables = append(
            variables,
            evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
                evalᴛ7,
                nil,
                nil,
                evalᴛ10));
    } else {
        var evalᴛ11 = tx.Transformer.Factory();
        var evalᴛ12 = tx.Transformer.Factory();
        var evalᴛ13 = Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ14 = evalᴛ12.NewGeneratedNameForNode(evalᴛ13);
        var evalᴛ15 = Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ16 = tx.createRequireCall(evalᴛ15);
        var evalᴛ17 = tx.getHelperExpressionForImport(Ꮡnode, evalᴛ16);
        variables = append(
            variables,
            evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
                evalᴛ14,
                nil,
                nil,
                evalᴛ17));

        if (namespaceDeclaration != nil && ast.IsDefaultImport(Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
            var evalᴛ18 = tx.Transformer.Factory();
            var evalᴛ19 = namespaceDeclaration.Name();
            var evalᴛ20 = tx.Transformer.Factory();
            var evalᴛ21 = evalᴛ19.Clone(new printer.NodeFactoryжNodeFactoryCoercible(evalᴛ20));
            var evalᴛ22 = tx.Transformer.Factory();
            var evalᴛ23 = Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
            var evalᴛ24 = evalᴛ22.NewGeneratedNameForNode(evalᴛ23);
            variables = append(
                variables,
                evalᴛ18.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
                    evalᴛ21,
                    nil,
                    nil,
                    evalᴛ24));
        }
    }

    var evalᴛ25 = tx.Transformer.Factory();
    var evalᴛ26 = tx.Transformer.Factory();
    var evalᴛ27 = tx.Transformer.Factory();
    var evalᴛ28 = evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(variables);
    var evalᴛ29 = evalᴛ26.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
        evalᴛ28,
        ast.NodeFlagsConst);
    var varStatement = evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
        nil,
        evalᴛ29);

    tx.Transformer.EmitContext().SetOriginal(varStatement, Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(varStatement, Ꮡnode.of(ast.ImportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    statements = append(statements, varStatement);
    statements = tx.appendExportsOfImportDeclaration(statements, Ꮡnode);
    return transformers.SingleOrMany(statements, tx.Transformer.Factory());
}

internal static ж<ast.Node> visitTopLevelImportEqualsDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ImportEqualsDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (!ast.IsExternalModuleImportEqualsDeclaration(Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        throw panic("import= for internal module references should be handled in an earlier transformer.");
    }

    slice<ж<astꓸStatement>> statements = default;
    if (ast.HasSyntacticModifier(Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsExport)) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = node.Name();
        var evalᴛ3 = Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ4 = tx.createRequireCall(evalᴛ3);
        var evalᴛ5 = tx.createExportExpression(
            evalᴛ2,
            evalᴛ4,
            Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑLoc),
            false);
        var statement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
            evalᴛ5);

        tx.Transformer.EmitContext().SetOriginal(statement, Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(statement, Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        statements = append(statements, statement);
    } else {
        var evalᴛ6 = tx.Transformer.Factory();
        var evalᴛ7 = tx.Transformer.Factory();
        var evalᴛ8 = tx.Transformer.Factory();
        var evalᴛ9 = tx.Transformer.Factory();
        var evalᴛ10 = node.Name();
        var evalᴛ11 = tx.Transformer.Factory();
        var evalᴛ12 = evalᴛ10.Clone(new printer.NodeFactoryжNodeFactoryCoercible(evalᴛ11));
        var evalᴛ13 = Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ14 = tx.createRequireCall(evalᴛ13);
        var evalᴛ15 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
            evalᴛ12,
            nil,
            nil,
            evalᴛ14);
        var evalᴛ16 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸVariableDeclarationNode>>([
            evalᴛ15
        ]));
        var evalᴛ17 = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
            evalᴛ16,
            ast.NodeFlagsConst);
        var statement = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
            nil,
            evalᴛ17);
        tx.Transformer.EmitContext().SetOriginal(statement, Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(statement, Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        statements = append(statements, statement);
    }

    statements = tx.appendExportsOfDeclaration(statements, Ꮡnode.of(ast.ImportEqualsDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), nil, false);
    return transformers.SingleOrMany(statements, tx.Transformer.Factory());
}

internal static ж<ast.Node> visitTopLevelExportDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ExportDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.ModuleSpecifier == nil) {
        return default;
    }

    var generatedName = tx.Transformer.Factory().NewGeneratedNameForNode(Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    if (node.ExportClause != nil && ast.IsNamedExports(node.ExportClause)) {
        slice<ж<astꓸStatement>> statements = default;
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = tx.Transformer.Factory();
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ6 = tx.createRequireCall(evalᴛ5);
        var evalᴛ7 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
            generatedName,
            nil,
            nil,
            evalᴛ6);
        var evalᴛ8 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸVariableDeclarationNode>>([
            evalᴛ7
        ]));
        var evalᴛ9 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
            evalᴛ8,
            ast.NodeFlagsNone);
        var varStatement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
            nil,
            evalᴛ9);
        tx.Transformer.EmitContext().SetOriginal(varStatement, Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(varStatement, Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        statements = append(statements, varStatement);

        foreach (var (_, specifier) in range(node.ExportClause.Elements())) {
            var specifierName = specifier.PropertyNameOrName();
            var exportNeedsImportDefault = ast.ModuleExportNameIsDefault(specifierName);

            ж<ast.Node> target = default;
            if (exportNeedsImportDefault) {
                target = tx.Transformer.Factory().NewImportDefaultHelper(generatedName);
            } else {
                target = generatedName;
            }

            ж<ast.Node> exportName = default;
            if (ast.IsStringLiteral(specifier.Name())) {
                exportName = tx.Transformer.Factory().NewStringLiteralFromNode(specifier.Name());
            } else {
                exportName = tx.Transformer.Factory().GetExportName(specifier.AsNode());
            }

            ж<ast.Node> exportedValue = default;
            if (ast.IsStringLiteral(specifierName)) {
                exportedValue = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewElementAccessExpression(target, nil, specifierName, ast.NodeFlagsNone);
            } else {
                exportedValue = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(target, nil, specifierName, ast.NodeFlagsNone);
            }
            var evalᴛ10 = tx.Transformer.Factory();
            var evalᴛ11 = tx.createExportExpression(
                exportName,
                exportedValue,
                nil,
                true);
            var statementΔ1 = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
                evalᴛ11);
            tx.Transformer.EmitContext().SetOriginal(statementΔ1, specifier.AsNode());
            tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(statementΔ1, specifier.AsNode());
            statements = append(statements, statementΔ1);
        }

        return transformers.SingleOrMany(statements, tx.Transformer.Factory());
    }

    if (node.ExportClause != nil) {
        ж<ast.Node> exportName = default;
        if (ast.IsStringLiteral(node.ExportClause.Name())) {
            exportName = tx.Transformer.Factory().NewStringLiteralFromNode(node.ExportClause.Name());
        } else {
            exportName = node.ExportClause.Name().Clone(new printer.NodeFactoryжNodeFactoryCoercible(tx.Transformer.Factory()));
        }
        var evalᴛ12 = tx.Transformer.Factory();
        var evalᴛ13 = Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ14 = tx.createRequireCall(evalᴛ13);
        var evalᴛ15 = tx.getHelperExpressionForExport(
            Ꮡnode,
            evalᴛ14);
        var evalᴛ16 = tx.createExportExpression(
            exportName,
            evalᴛ15,
            nil,
            false);
        var statementΔ2 = evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
            evalᴛ16);
        tx.Transformer.EmitContext().SetOriginal(statementΔ2, Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(statementΔ2, Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        return statementΔ2;
    }

    var evalᴛ17 = tx.Transformer.Factory();
    var evalᴛ18 = tx.Transformer.Visitor();
    var evalᴛ19 = tx.Transformer.Factory();
    var evalᴛ20 = Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ21 = tx.createRequireCall(evalᴛ20);
    var evalᴛ22 = tx.Transformer.Factory();
    var evalᴛ23 = evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
    var evalᴛ24 = evalᴛ19.NewExportStarHelper(evalᴛ21, evalᴛ23);
    var evalᴛ25 = evalᴛ18.VisitNode(evalᴛ24);
    var statement = evalᴛ17.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
        evalᴛ25);
    tx.Transformer.EmitContext().SetOriginal(statement, Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(statement, Ꮡnode.of(ast.ExportDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return statement;
}

internal static ж<ast.Node> visitTopLevelExportAssignment⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ExportAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.IsExportEquals) {
        return default;
    }

    return tx.createExportStatement(
        tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("default"),
        tx.Transformer.Visitor().VisitNode(node.Expression),
        Ꮡnode.of(ast.ExportAssignment.ᏑLoc),
        true,
        false);
}

internal static ж<ast.Node> visitTopLevelFunctionDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.FunctionDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.HasSyntacticModifier(Ꮡnode.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsExport)) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.EmitContext();
        var evalᴛ3 = Ꮡnode.of(ast.FunctionDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ4 = transformers.ExtractModifiers(evalᴛ2, evalᴛ3, ~((ast.ModifierFlags)ast.ModifierFlagsExportDefault));
        var evalᴛ5 = tx.Transformer.Factory();
        var evalᴛ6 = Ꮡnode.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ7 = evalᴛ5.GetDeclarationName(evalᴛ6);
        var evalᴛ8 = tx.Transformer.Visitor();
        var evalᴛ9 = evalᴛ8.VisitNodes(node.Parameters);
        var evalᴛ10 = tx.Transformer.Visitor();
        var evalᴛ11 = evalᴛ10.VisitNode(node.Body);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionDeclaration(
            Ꮡnode,
            evalᴛ4,
            node.AsteriskToken,
            evalᴛ7,
            nil,
            evalᴛ9,
            nil,
            nil,
            evalᴛ11);
    } else {
        return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }
}

internal static ж<ast.Node> visitTopLevelClassDeclaration⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ClassDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    slice<ж<astꓸStatement>> statements = default;
    if (ast.HasSyntacticModifier(Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsExport)) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Visitor();
        var evalᴛ3 = tx.Transformer.EmitContext();
        var evalᴛ4 = Ꮡnode.of(ast.ClassDeclaration.ᏑClassLikeBase).of(ast.ClassLikeBase.ᏑModifiersBase).Modifiers();
        var evalᴛ5 = transformers.ExtractModifiers(evalᴛ3, evalᴛ4, ~((ast.ModifierFlags)ast.ModifierFlagsExportDefault));
        var evalᴛ6 = evalᴛ2.VisitModifiers(evalᴛ5);
        var evalᴛ7 = tx.Transformer.Factory();
        var evalᴛ8 = Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ9 = evalᴛ7.GetDeclarationName(evalᴛ8);
        var evalᴛ10 = tx.Transformer.Visitor();
        var evalᴛ11 = evalᴛ10.VisitNodes(node.HeritageClauses);
        var evalᴛ12 = tx.Transformer.Visitor();
        var evalᴛ13 = evalᴛ12.VisitNodes(node.Members);
        statements = append(statements, evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassDeclaration(
            Ꮡnode,
            evalᴛ6,
            evalᴛ9,
            nil,
            evalᴛ11,
            evalᴛ13));
    } else {
        statements = append(statements, tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()));
    }
    statements = tx.appendExportsOfClassOrFunctionDeclaration(statements, Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return transformers.SingleOrMany(statements, tx.Transformer.Factory());
}

internal static ж<ast.Node> visitTopLevelVariableStatement⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.VariableStatement> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    ref var statements = ref heap<slice<ж<astꓸStatement>>>(out var Ꮡstatements);
    if (ast.HasSyntacticModifier(Ꮡnode.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsExport)) {
        ref var variables = ref heap<slice<ж<astꓸVariableDeclarationNode>>>(out var Ꮡvariables);
        ref var expressions = ref heap<slice<ж<astꓸExpression>>>(out var Ꮡexpressions);
        ref var modifiers = ref heap<ж<ast.ModifierList>>(out var Ꮡmodifiers);

        [GoFunc("(*CommonJSModuleTransformer).visitTopLevelVariableStatement.func1")] void commitPendingVariables() {
            if (len(Ꮡvariables.ValueSlot) > 0) {
                var variableList = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(Ꮡvariables.ValueSlot);
                var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                var evalᴛ2 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                var evalᴛ3 = Ꮡnode.Value.DeclarationList.AsVariableDeclarationList();
                var evalᴛ4 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclarationList(
                    evalᴛ3,
                    variableList,
                    Ꮡnode.Value.DeclarationList.Flags);
                var statement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableStatement(
                    Ꮡnode,
                    Ꮡmodifiers.ValueSlot,
                    evalᴛ4);
                if (len(Ꮡstatements.ValueSlot) > 0) {
                    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, printer.EFNoComments);
                }
                Ꮡstatements.ValueSlot = append(Ꮡstatements.ValueSlot, statement);
                Ꮡvariables.ValueSlot = default;
            }
        }

        [GoFunc("(*CommonJSModuleTransformer).visitTopLevelVariableStatement.func2")] void commitPendingExpressions() {
            if (len(Ꮡexpressions.ValueSlot) > 0) {
                var evalᴛ5 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                var evalᴛ6 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                var evalᴛ7 = evalᴛ6.InlineExpressions(Ꮡexpressions.ValueSlot);
                var statement = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(evalᴛ7);
                Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AssignCommentAndSourceMapRanges(statement, Ꮡnode.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
                if (len(Ꮡstatements.ValueSlot) > 0) {
                    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, printer.EFNoComments);
                }
                Ꮡstatements.ValueSlot = append(Ꮡstatements.ValueSlot, statement);
                Ꮡexpressions.ValueSlot = default;
            }
        }

        var commitPendingExpressionsʗ1 = commitPendingExpressions;
        [GoFunc("(*CommonJSModuleTransformer).visitTopLevelVariableStatement.func3")] void pushVariable(ж<astꓸVariableDeclarationNode> variable) {
            commitPendingExpressionsʗ1();
            Ꮡvariables.ValueSlot = append(Ꮡvariables.ValueSlot, variable);
        }

        var commitPendingVariablesʗ1 = commitPendingVariables;
        [GoFunc("(*CommonJSModuleTransformer).visitTopLevelVariableStatement.func4")] void pushExpression(ж<astꓸExpression> expression) {
            commitPendingVariablesʗ1();
            Ꮡexpressions.ValueSlot = append(Ꮡexpressions.ValueSlot, expression);
        }

        foreach (var (_, vᴛ1) in range(node.DeclarationList.AsVariableDeclarationList().Declarations.Nodes)) {
            var variable = vᴛ1;

            var v = variable.AsVariableDeclaration();

            if (ast.IsIdentifier(v.Name()) && transformers.IsLocalName(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext(), v.Name())) {
                if (modifiers == nil) {
                    modifiers = transformers.ExtractModifiers(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext(), Ꮡnode.of(ast.VariableStatement.ᏑModifiersBase).Modifiers(), ~((ast.ModifierFlags)ast.ModifierFlagsExportDefault));
                }

                if ((~v).Initializer != nil) {
                    var evalᴛ8 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                    var evalᴛ9 = v.Name();
                    var evalᴛ10 = v.Name();
                    var evalᴛ11 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor();
                    var evalᴛ12 = evalᴛ11.VisitNode((~v).Initializer);
                    var evalᴛ13 = tx.createExportExpression(
                        evalᴛ10,
                        evalᴛ12,
                        nil,
                        false);
                    variable = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclaration(
                        v,
                        evalᴛ9,
                        nil,
                        nil,
                        evalᴛ13);
                }

                pushVariable(variable);
            } else if ((~v).Initializer != nil && !ast.IsBindingPattern(v.Name()) && (ast.IsArrowFunction((~v).Initializer) || ast.IsFunctionExpression((~v).Initializer) || ast.IsClassExpression((~v).Initializer))) {
                var evalᴛ14 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                var evalᴛ15 = v.Name();
                var evalᴛ16 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor();
                var evalᴛ17 = evalᴛ16.VisitNode((~v).Initializer);
                pushVariable(evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
                    evalᴛ15,
                    v.ExclamationToken,
                    (~v).Type,
                    evalᴛ17));

                var evalᴛ18 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                var evalᴛ19 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
                var evalᴛ20 = evalᴛ19.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
                var evalᴛ21 = v.Name();
                var propertyAccess = evalᴛ18.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                    evalᴛ20,
                    nil,
                    evalᴛ21,
                    ast.NodeFlagsNone);
                Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AssignCommentAndSourceMapRanges(propertyAccess, v.Name());

                pushExpression(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().NewAssignmentExpression(
                    propertyAccess,
                    v.Name().Clone(new printer.NodeFactoryжNodeFactoryCoercible(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory()))));
            } else if (ast.IsIdentifier(v.Name())) {
                var expression = Ꮡtx.transformInitializedVariable(v);
                if (expression != nil) {
                    pushExpression(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor().VisitNode(expression));
                }
            } else if (ast.IsBindingPattern(v.Name())) {
                var expression = Ꮡtx.transformInitializedVariable(v);
                if (expression != nil) {
                    pushExpression(expression);
                }
            } else {
                var expression = transformers.ConvertVariableDeclarationToAssignmentExpression(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext(), v);
                if (expression != nil) {
                    pushExpression(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor().VisitNode(expression));
                }
            }
        }

        commitPendingVariables();
        commitPendingExpressions();
        statements = tx.appendExportsOfVariableStatement(statements, Ꮡnode);
        var evalᴛ22 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
        return transformers.SingleOrMany(statements, evalᴛ22);
    }
    return tx.visitTopLevelNestedVariableStatement(Ꮡnode);
}

internal static ж<astꓸExpression> transformInitializedVariable⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.VariableDeclaration> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Initializer == nil) {
        return default;
    }
    var name = node.Name();
    if (ast.IsBindingPattern(name)) {
        var assignment = transformers.ConvertVariableDeclarationToAssignmentExpression(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext(), Ꮡnode);
        var grandparentNode = tx.pushNode(assignment);
        defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);
        return Ꮡtx.visitDestructuringAssignment(assignment.AsBinaryExpression(), true);
    }
    var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
    var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
    var propertyAccess = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
        evalᴛ3,
        nil,
        name,
        ast.NodeFlagsNone);
    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AssignCommentAndSourceMapRanges(propertyAccess, name);
    return Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().NewAssignmentExpression(propertyAccess, node.Initializer);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitTopLevelNestedVariableStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.VariableStatement> node) {
    slice<ж<astꓸStatement>> statements = default;
    statements = append(statements, tx.Transformer.Visitor().VisitEachChild(node.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()));
    statements = tx.appendExportsOfVariableStatement(statements, node);
    return transformers.SingleOrMany(statements, tx.Transformer.Factory());
}

internal static ж<ast.Node> visitTopLevelNestedForStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ForStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Initializer != nil && ast.IsVariableDeclarationList(node.Initializer) && (ast.NodeFlags)(node.Initializer.Flags & ast.NodeFlagsBlockScoped) == 0) {
        var exportStatements = tx.appendExportsOfVariableDeclarationList(default, node.Initializer.AsVariableDeclarationList(), false);
        if (len(exportStatements) > 0) {
            slice<ж<astꓸStatement>> statements = default;
            var varDeclList = tx.discardedValueVisitor.VisitNode(node.Initializer);
            var varStatement = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, varDeclList);
            statements = append(statements, varStatement);
            statements = appendꓸꓸꓸ(statements, exportStatements);

            var condition = tx.Transformer.Visitor().VisitNode(node.Condition);
            var incrementor = tx.discardedValueVisitor.VisitNode(node.Incrementor);
            var body = tx.Transformer.EmitContext().VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
            statements = append(statements, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForStatement(
                Ꮡnode,
                nil,
                condition,
                incrementor,
                body));
            return transformers.SingleOrMany(statements, tx.Transformer.Factory());
        }
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.discardedValueVisitor.VisitNode(node.Initializer);
    var evalᴛ3 = tx.Transformer.Visitor();
    var evalᴛ4 = evalᴛ3.VisitNode(node.Condition);
    var evalᴛ5 = tx.discardedValueVisitor.VisitNode(node.Incrementor);
    var evalᴛ6 = tx.Transformer.EmitContext();
    var evalᴛ7 = evalᴛ6.VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForStatement(
        Ꮡnode,
        evalᴛ2,
        evalᴛ4,
        evalᴛ5,
        evalᴛ7);
}

internal static ж<ast.Node> visitTopLevelNestedForInOrOfStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ForInOrOfStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsVariableDeclarationList(node.Initializer) && (ast.NodeFlags)(node.Initializer.Flags & ast.NodeFlagsBlockScoped) == 0) {
        var exportStatements = tx.appendExportsOfVariableDeclarationList(default, node.Initializer.AsVariableDeclarationList(), true);
        if (len(exportStatements) > 0) {
            var initializer = tx.discardedValueVisitor.VisitNode(node.Initializer);
            var expression = tx.Transformer.Visitor().VisitNode(node.Expression);
            var body = tx.Transformer.EmitContext().VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
            if (ast.IsBlock(body)) {
                var block = body.AsBlock();
                var bodyStatements = appendꓸꓸꓸ(exportStatements, (~block).Statements.Nodes);
                var bodyStatementList = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(bodyStatements);
                bodyStatementList.Loc = block.Value.Statements.Loc;
                body = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBlock(block, bodyStatementList, block.MultiLine);
            } else {
                var bodyStatements = append(exportStatements, body);
                var evalᴛ1 = tx.Transformer.Factory();
                var evalᴛ2 = tx.Transformer.Factory();
                var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(bodyStatements);
                body = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ3, true);
            }
            return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForInOrOfStatement(Ꮡnode, node.AwaitModifier, initializer, expression, body);
        }
    }
    var evalᴛ4 = tx.Transformer.Factory();
    var evalᴛ5 = tx.discardedValueVisitor.VisitNode(node.Initializer);
    var evalᴛ6 = tx.Transformer.Visitor();
    var evalᴛ7 = evalᴛ6.VisitNode(node.Expression);
    var evalᴛ8 = tx.Transformer.EmitContext();
    var evalᴛ9 = evalᴛ8.VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
    return evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForInOrOfStatement(
        Ꮡnode,
        node.AwaitModifier,
        evalᴛ5,
        evalᴛ7,
        evalᴛ9);
}

internal static ж<ast.Node> visitTopLevelNestedDoStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.DoStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.EmitContext();
    var evalᴛ3 = evalᴛ2.VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
    var evalᴛ4 = tx.Transformer.Visitor();
    var evalᴛ5 = evalᴛ4.VisitNode(node.Expression);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateDoStatement(
        Ꮡnode,
        evalᴛ3,
        evalᴛ5);
}

internal static ж<ast.Node> visitTopLevelNestedWhileStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.WhileStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.VisitNode(node.Expression);
    var evalᴛ4 = tx.Transformer.EmitContext();
    var evalᴛ5 = evalᴛ4.VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateWhileStatement(
        Ꮡnode,
        evalᴛ3,
        evalᴛ5);
}

internal static ж<ast.Node> visitTopLevelNestedLabeledStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.LabeledStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var statement = tx.topLevelNestedVisitor.VisitEmbeddedStatement(node.Statement);
    if (statement == nil) {
        statement = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewEmptyStatement();
    }
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateLabeledStatement(Ꮡnode, node.Label, statement);
}

internal static ж<ast.Node> visitTopLevelNestedWithStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.WithStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.VisitNode(node.Expression);
    var evalᴛ4 = tx.topLevelNestedVisitor.VisitEmbeddedStatement(node.Statement);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateWithStatement(
        Ꮡnode,
        evalᴛ3,
        evalᴛ4);
}

internal static ж<ast.Node> visitTopLevelNestedIfStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.IfStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var expression = tx.Transformer.Visitor().VisitNode(node.Expression);
    var thenStatement = tx.topLevelNestedVisitor.VisitEmbeddedStatement(node.ThenStatement);
    if (thenStatement == nil) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(default);
        thenStatement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ3, false);
    }
    var elseStatement = tx.topLevelNestedVisitor.VisitEmbeddedStatement(node.ElseStatement);
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateIfStatement(Ꮡnode, expression, thenStatement, elseStatement);
}

internal static ж<ast.Node> visitTopLevelNestedSwitchStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.SwitchStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.VisitNode(node.Expression);
    var evalᴛ4 = tx.topLevelNestedVisitor.VisitNode(node.CaseBlock);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSwitchStatement(
        Ꮡnode,
        evalᴛ3,
        evalᴛ4);
}

internal static partial ж<ast.Node> visitTopLevelNestedCaseBlock⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.CaseBlock> node) {
    var evalᴛ1 = node.of(ast.CaseBlock.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    return tx.topLevelNestedVisitor.VisitEachChild(evalᴛ1);
}

internal static ж<ast.Node> visitTopLevelNestedCaseOrDefaultClause⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.CaseOrDefaultClause> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.VisitNode(node.Expression);
    var evalᴛ4 = tx.topLevelNestedVisitor.VisitNodes(node.Statements);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateCaseOrDefaultClause(
        Ꮡnode,
        evalᴛ3,
        evalᴛ4);
}

internal static partial ж<ast.Node> visitTopLevelNestedTryStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.TryStatement> node) {
    var evalᴛ1 = node.of(ast.TryStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    return tx.topLevelNestedVisitor.VisitEachChild(evalᴛ1);
}

internal static ж<ast.Node> visitTopLevelNestedCatchClause⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.CatchClause> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.topLevelNestedVisitor.VisitNode(node.Block);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateCatchClause(
        Ꮡnode,
        node.VariableDeclaration,
        evalᴛ2);
}

internal static partial ж<ast.Node> visitTopLevelNestedBlock⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.Block> node) {
    var evalᴛ1 = node.of(ast.Block.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    return tx.topLevelNestedVisitor.VisitEachChild(evalᴛ1);
}

internal static ж<ast.Node> visitForStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ForStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.discardedValueVisitor.VisitNode(node.Initializer);
    var evalᴛ3 = tx.Transformer.Visitor();
    var evalᴛ4 = evalᴛ3.VisitNode(node.Condition);
    var evalᴛ5 = tx.discardedValueVisitor.VisitNode(node.Incrementor);
    var evalᴛ6 = tx.Transformer.EmitContext();
    var evalᴛ7 = evalᴛ6.VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForStatement(
        Ꮡnode,
        evalᴛ2,
        evalᴛ4,
        evalᴛ5,
        evalᴛ7);
}

internal static ж<ast.Node> visitForInOrOfStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ForInOrOfStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.discardedValueVisitor.VisitNode(node.Initializer);
    var evalᴛ3 = tx.Transformer.Visitor();
    var evalᴛ4 = evalᴛ3.VisitNode(node.Expression);
    var evalᴛ5 = tx.Transformer.EmitContext();
    var evalᴛ6 = evalᴛ5.VisitIterationBody(node.Statement, tx.topLevelNestedVisitor);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForInOrOfStatement(
        Ꮡnode,
        node.AwaitModifier,
        evalᴛ2,
        evalᴛ4,
        evalᴛ6);
}

internal static partial ж<ast.Node> visitExpressionStatement⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ExpressionStatement> node) {
    var evalᴛ1 = node.of(ast.ExpressionStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    return tx.discardedValueVisitor.VisitEachChild(evalᴛ1);
}

internal static partial ж<ast.Node> visitVoidExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.VoidExpression> node) {
    var evalᴛ1 = node.of(ast.VoidExpression.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    return tx.discardedValueVisitor.VisitEachChild(evalᴛ1);
}

internal static ж<ast.Node> visitParenthesizedExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ParenthesizedExpression> Ꮡnode, bool resultIsDiscarded) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Visitor();
    var expression = core.IfElse(resultIsDiscarded, tx.discardedValueVisitor, evalᴛ1).VisitNode(node.Expression);
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateParenthesizedExpression(Ꮡnode, expression);
}

internal static ж<ast.Node> visitPartiallyEmittedExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.PartiallyEmittedExpression> Ꮡnode, bool resultIsDiscarded) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Visitor();
    var expression = core.IfElse(resultIsDiscarded, tx.discardedValueVisitor, evalᴛ1).VisitNode(node.Expression);
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePartiallyEmittedExpression(Ꮡnode, expression);
}

internal static ж<ast.Node> visitBinaryExpression⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.BinaryExpression> node, bool resultIsDiscarded) {
    ref var tx = ref Ꮡtx.DerefOrNull();

    if (ast.IsDestructuringAssignment(node.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        return Ꮡtx.visitDestructuringAssignment(node, resultIsDiscarded);
    }

    if (ast.IsAssignmentExpression(node.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), false)) {
        return tx.visitAssignmentExpression(node);
    }

    if (ast.IsCommaExpression(node.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        return tx.visitCommaExpression(node, resultIsDiscarded);
    }

    return Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor().VisitEachChild(node.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitAssignmentExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.BinaryExpression> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsIdentifier(node.Left) && (!transformers.IsGeneratedIdentifier(tx.Transformer.EmitContext(), node.Left) || isFileLevelReservedGeneratedIdentifier(tx.Transformer.EmitContext(), node.Left)) && !transformers.IsLocalName(tx.Transformer.EmitContext(), node.Left)) {
        var exportedNames = tx.getExports(node.Left);
        if (len(exportedNames) > 0) {
            var expression = tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
            foreach (var (_, exportName) in range(exportedNames)) {
                expression = tx.createExportExpression(exportName, expression, Ꮡnode.of(ast.BinaryExpression.ᏑLoc), false);
            }
            return expression;
        }
    }

    return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static partial ж<ast.Node> visitDestructuringAssignment⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.BinaryExpression> Ꮡnode, bool valueIsDiscarded) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (tx.destructuringNeedsFlattening(node.Left)) {
        var evalᴛ1 = Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        return transformers.FlattenDestructuringAssignment(
            Ꮡtx.ᏑTransformer,
            evalᴛ1,
            !valueIsDiscarded,
            transformers.FlattenLevelAll,
            new transformers.CreateAssignmentCallback(Ꮡtx.createAllExportExpressions));
    }
    return Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static bool destructuringNeedsFlattening⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsObjectLiteralExpression(Ꮡnode)) {
        foreach (var (_, elem) in range(node.Properties())) {
            switch (elem.Kind) {
            case var ᴛ when ᴛ == ast.KindPropertyAssignment: {
                if (tx.destructuringNeedsFlattening(elem.Initializer())) {
                    return true;
                }
                break;
            }
            case var ᴛ when ᴛ == ast.KindShorthandPropertyAssignment: {
                if (tx.destructuringNeedsFlattening(elem.Name())) {
                    return true;
                }
                break;
            }
            case var ᴛ when ᴛ == ast.KindSpreadAssignment: {
                if (tx.destructuringNeedsFlattening(elem.Expression())) {
                    return true;
                }
                break;
            }
            case var ᴛ when ᴛ == ast.KindMethodDeclaration || ᴛ == ast.KindGetAccessor || ᴛ == ast.KindSetAccessor: {
                return false;
            }}

        }
    } else if (ast.IsArrayLiteralExpression(Ꮡnode)) {
        foreach (var (_, elem) in range((~node.AsArrayLiteralExpression()).Elements.Nodes)) {
            if (ast.IsSpreadElement(elem)) {
                if (tx.destructuringNeedsFlattening(elem.Expression())) {
                    return true;
                }
            } else if (tx.destructuringNeedsFlattening(elem)) {
                return true;
            }
        }
    } else if (ast.IsIdentifier(Ꮡnode)) {
        var exportedNames = tx.getExports(Ꮡnode);
        if (transformers.IsExportName(tx.Transformer.EmitContext(), Ꮡnode)) {
            return len(exportedNames) > 1;
        }
        if (len(exportedNames) == 0) {
            return false;
        }
        if (len(exportedNames) == 1 && tx.isDirectExport(Ꮡnode) && exportedNames[0].Text() == node.Text()) {
            return false;
        }
        return true;
    }
    return false;
}

internal static ж<astꓸExpression> createAllExportExpressions⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡname, ж<astꓸExpression> value, ж<core.TextRange> location) {
    ref var name = ref Ꮡname.DerefOrNull();

    var exportedNames = tx.getExports(Ꮡname);
    if (len(exportedNames) > 0) {
        ж<astꓸExpression> expression = default;
        if (tx.isDirectExport(Ꮡname)) {
            var exportName = name.Clone(new printer.NodeFactoryжNodeFactoryCoercible(tx.Transformer.Factory()));
            tx.Transformer.EmitContext().AddEmitFlags(exportName, (printer.EmitFlags)(printer.EFNoComments | printer.EFNoSourceMap));
            var evalᴛ1 = tx.Transformer.Factory();
            var evalᴛ2 = tx.Transformer.Factory();
            var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
            var propertyAccess = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                evalᴛ3,
                nil,
                exportName,
                ast.NodeFlagsNone);
            tx.Transformer.EmitContext().AddEmitFlags(propertyAccess, printer.EFNoComments);
            expression = tx.Transformer.Factory().NewAssignmentExpression(propertyAccess, value);
            tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(expression, Ꮡname);
        } else {
            expression = tx.Transformer.Factory().NewAssignmentExpression(Ꮡname, value);
        }
        foreach (var (_, exportName) in range(exportedNames)) {
            expression = tx.createExportExpression(exportName, expression, location, false);
        }
        return expression;
    }
    if (tx.isDirectExport(Ꮡname)) {
        var exportName = name.Clone(new printer.NodeFactoryжNodeFactoryCoercible(tx.Transformer.Factory()));
        tx.Transformer.EmitContext().AddEmitFlags(exportName, (printer.EmitFlags)(printer.EFNoComments | printer.EFNoSourceMap));
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = tx.Transformer.Factory();
        var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
        var propertyAccess = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
            evalᴛ6,
            nil,
            exportName,
            ast.NodeFlagsNone);
        tx.Transformer.EmitContext().AddEmitFlags(propertyAccess, printer.EFNoComments);
        var result = tx.Transformer.Factory().NewAssignmentExpression(propertyAccess, value);
        tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(result, Ꮡname);
        return result;
    }
    return tx.Transformer.Factory().NewAssignmentExpression(Ꮡname, value);
}

internal static partial bool isDirectExport⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> name) {
    var evalᴛ1 = tx.Transformer.EmitContext();
    var evalᴛ2 = evalᴛ1.MostOriginal(name);
    var exportContainer = tx.resolver.GetReferencedExportContainer(evalᴛ2, false);
    return exportContainer != nil && ast.IsSourceFile(exportContainer);
}

internal static ж<ast.Node> visitAssignmentProperty⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.PropertyAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = node.Name();
    var evalᴛ4 = evalᴛ2.VisitNode(evalᴛ3);
    var evalᴛ5 = tx.assignmentPatternVisitor.VisitNode(node.Initializer);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePropertyAssignment(
        Ꮡnode,
        nil,
        evalᴛ4,
        nil,
        nil,
        evalᴛ5);
}

internal static ж<ast.Node> visitShorthandAssignmentProperty⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.ShorthandPropertyAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var target = Ꮡtx.visitDestructuringAssignmentTargetNoStack(node.Name());
    if (ast.IsIdentifier(target)) {
        var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
        var evalᴛ2 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor();
        var evalᴛ3 = evalᴛ2.VisitNode(node.ObjectAssignmentInitializer);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateShorthandPropertyAssignment(
            Ꮡnode,
            nil,
            target,
            nil,
            nil,
            node.EqualsToken,
            evalᴛ3);
    }
    if (node.ObjectAssignmentInitializer != nil) {
        var equalsToken = node.EqualsToken;
        if (equalsToken == nil) {
            equalsToken = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindEqualsToken);
        }
        var evalᴛ4 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
        var evalᴛ5 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor();
        var evalᴛ6 = evalᴛ5.VisitNode(node.ObjectAssignmentInitializer);
        target = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewBinaryExpression(
            nil,
            target,
            nil,
            equalsToken,
            evalᴛ6);
    }
    var evalᴛ7 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
    var evalᴛ8 = node.Name();
    var updated = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(
        nil,
        evalᴛ8,
        nil,
        nil,
        target);
    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().SetOriginal(updated, Ꮡnode.of(ast.ShorthandPropertyAssignment.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext().AssignCommentAndSourceMapRanges(updated, Ꮡnode.of(ast.ShorthandPropertyAssignment.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    return updated;
}

internal static ж<ast.Node> visitAssignmentRestProperty⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SpreadAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡtx.visitDestructuringAssignmentTarget(node.Expression);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSpreadAssignment(
        Ꮡnode,
        evalᴛ2);
}

internal static ж<ast.Node> visitAssignmentRestElement⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.SpreadElement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡtx.visitDestructuringAssignmentTarget(node.Expression);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSpreadElement(
        Ꮡnode,
        evalᴛ2);
}

internal static ж<ast.Node> visitAssignmentElement⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsBinaryExpression(Ꮡnode)) {
        var n = node.AsBinaryExpression();
        if (n.OperatorToken.Kind == ast.KindEqualsToken) {
            var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ2 = Ꮡtx.visitDestructuringAssignmentTarget(n.Left);
            var evalᴛ3 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Visitor();
            var evalᴛ4 = evalᴛ3.VisitNode(n.Right);
            return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBinaryExpression(
                n,
                nil,
                evalᴛ2,
                nil,
                n.OperatorToken,
                evalᴛ4);
        }
    }

    return Ꮡtx.visitDestructuringAssignmentTargetNoStack(Ꮡnode);
}

internal static ж<ast.Node> visitDestructuringAssignmentTarget⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var grandparentNode = tx.pushNode(Ꮡnode);
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindObjectLiteralExpression || ᴛ == ast.KindArrayLiteralExpression: {
        Ꮡnode = Ꮡtx.visitAssignmentPatternNoStack(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    default: {
        Ꮡnode = Ꮡtx.visitDestructuringAssignmentTargetNoStack(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        break;
    }}

    return Ꮡnode;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitDestructuringAssignmentTargetNoStack⁔(/*this*/ ж<CommonJSModuleTransformer> Ꮡtx, ж<ast.Node> node) {
    ref var tx = ref Ꮡtx.DerefOrNull();

    if (ast.IsIdentifier(node) && (!transformers.IsGeneratedIdentifier(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext(), node) || isFileLevelReservedGeneratedIdentifier(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext(), node)) && !transformers.IsLocalName(Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).EmitContext(), node)) {
        var expression = tx.visitExpressionIdentifier(node);
        var exportedNames = tx.getExports(node);
        if (len(exportedNames) > 0) {
            var value = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().NewUniqueNameEx("value", new printer.AutoGenerateOptions(
                Flags: printer.GeneratedIdentifierFlagsOptimistic
            ));
            expression = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().NewAssignmentExpression(expression, value);

            foreach (var (_, exportName) in range(exportedNames)) {
                expression = tx.createExportExpression(exportName, expression, nil, false);
            }

            var statement = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(expression);
            var statementList = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([statement]);
            var param = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewParameterDeclaration(
                nil,
                nil,
                value,
                nil,
                nil,
                nil);
            var evalᴛ1 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ2 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("value");
            var evalᴛ4 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([param]);
            var evalᴛ6 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(statementList, false);
            var valueSetter = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewSetAccessorDeclaration(
                nil,
                evalᴛ3,
                nil,
                evalᴛ5,
                nil,
                nil,
                evalᴛ7);
            var propertyList = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([valueSetter]);
            expression = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(propertyList, false);
            var evalᴛ8 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ9 = Ꮡtx.of(CommonJSModuleTransformer.ᏑTransformer).Factory();
            var evalᴛ10 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("value");
            expression = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(expression, nil, evalᴛ10, ast.NodeFlagsNone);
        }
        return expression;
    }

    return Ꮡtx.visitNoStack(node, false);
}

internal static ж<ast.Node> visitCommaExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.BinaryExpression> Ꮡnode, bool resultIsDiscarded) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var left = tx.discardedValueVisitor.VisitNode(node.Left);
    var evalᴛ1 = tx.Transformer.Visitor();
    var right = core.IfElse(resultIsDiscarded, tx.discardedValueVisitor, evalᴛ1).VisitNode(node.Right);
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBinaryExpression(Ꮡnode, nil, left, nil, node.OperatorToken, right);
}

internal static ж<ast.Node> visitPrefixUnaryExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.PrefixUnaryExpression> Ꮡnode, bool resultIsDiscarded) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if ((node.Operator == ast.KindPlusPlusToken || node.Operator == ast.KindMinusMinusToken) && ast.IsIdentifier(node.Operand) && !transformers.IsLocalName(tx.Transformer.EmitContext(), node.Operand)) {
        var exportedNames = tx.getExports(node.Operand);
        if (len(exportedNames) > 0) {
            var evalᴛ1 = tx.Transformer.Factory();
            var evalᴛ2 = tx.Transformer.Visitor();
            var evalᴛ3 = evalᴛ2.VisitNode(node.Operand);
            var expression = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePrefixUnaryExpression(Ꮡnode, node.Operator, evalᴛ3);
            foreach (var (_, exportName) in range(exportedNames)) {
                expression = tx.createExportExpression(exportName, expression, nil, false);
                tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(expression, Ꮡnode.of(ast.PrefixUnaryExpression.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
            }
            return expression;
        }
    }
    return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.PrefixUnaryExpression.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitPostfixUnaryExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.PostfixUnaryExpression> Ꮡnode, bool resultIsDiscarded) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if ((node.Operator == ast.KindPlusPlusToken || node.Operator == ast.KindMinusMinusToken) && ast.IsIdentifier(node.Operand) && !transformers.IsLocalName(tx.Transformer.EmitContext(), node.Operand)) {
        var exportedNames = tx.getExports(node.Operand);
        if (len(exportedNames) > 0) {
            ж<astꓸIdentifierNode> temp = default;
            var evalᴛ1 = tx.Transformer.Factory();
            var evalᴛ2 = tx.Transformer.Visitor();
            var evalᴛ3 = evalᴛ2.VisitNode(node.Operand);
            var expression = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePostfixUnaryExpression(Ꮡnode, evalᴛ3, node.Operator);
            if (!resultIsDiscarded) {
                temp = tx.Transformer.Factory().NewTempVariable();
                tx.Transformer.EmitContext().AddVariableDeclaration(temp);

                expression = tx.Transformer.Factory().NewAssignmentExpression(temp, expression);
                tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(expression, Ꮡnode.of(ast.PostfixUnaryExpression.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
            }

            var evalᴛ4 = tx.Transformer.Factory();
            var evalᴛ5 = tx.Transformer.Factory();
            expression = evalᴛ4.NewCommaExpression(expression, node.Operand.Clone(new printer.NodeFactoryжNodeFactoryCoercible(evalᴛ5)));
            tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(expression, Ꮡnode.of(ast.PostfixUnaryExpression.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());

            foreach (var (_, exportName) in range(exportedNames)) {
                expression = tx.createExportExpression(exportName, expression, nil, false);
                tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(expression, Ꮡnode.of(ast.PostfixUnaryExpression.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
            }

            if (temp != nil) {
                expression = tx.Transformer.Factory().NewCommaExpression(expression, temp.AsNode());
                tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(expression, Ꮡnode.of(ast.PostfixUnaryExpression.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
            }

            return expression;
        }
    }

    return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.PostfixUnaryExpression.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitCallExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.CallExpression> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var needsRewrite = false;
    if (tx.compilerOptions.RewriteRelativeImportExtensions.IsTrue()) {
        if (ast.IsImportCall(Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()) && len(node.Arguments.Nodes) > 0 || ast.IsInJSFile(Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()) && ast.IsRequireCall(Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), false)) {
            needsRewrite = true;
        }
    }
    if (ast.IsImportCall(Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()) && tx.shouldTransformImportCall()) {
        return tx.visitImportCallExpression(Ꮡnode, needsRewrite);
    }
    if (needsRewrite) {
        return tx.shimOrRewriteImportOrRequireCall(Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).of(ast.NodeDefault.ᏑNode).AsCallExpression());
    }
    if (ast.IsIdentifier(node.Expression)) {
        var expression = tx.visitExpressionIdentifier(node.Expression);
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Visitor();
        var evalᴛ3 = evalᴛ2.VisitNodes(node.Arguments);
        var updated = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateCallExpression(
            Ꮡnode,
            expression,
            node.QuestionDotToken,
            nil,
            evalᴛ3,
            node.Flags);
        if (!ast.IsIdentifier(expression) && !transformers.IsHelperName(tx.Transformer.EmitContext(), node.Expression)) {
            tx.Transformer.EmitContext().AddEmitFlags(updated, printer.EFIndirectCall);
        }
        return updated;
    }
    return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static partial bool shouldTransformImportCall⁔(/*this*/ ref CommonJSModuleTransformer tx) {
    var evalᴛ1 = tx.currentSourceFile.FileName();
    var evalᴛ2 = tx.getEmitModuleFormatOfFile(new ast.SourceFileжHasFileName(tx.currentSourceFile));
    return ast.ShouldTransformImportCall(evalᴛ1, tx.compilerOptions, evalᴛ2);
}

internal static ж<ast.Node> visitImportCallExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.CallExpression> Ꮡnode, bool rewriteOrShim) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (tx.moduleKind == core.ModuleKindNone && tx.languageVersion >= core.ScriptTargetES2020) {
        return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var externalModuleName = getExternalModuleNameLiteral(tx.Transformer.Factory(), Ꮡnode.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ref (tx.currentSourceFile).DerefOrNull(), default, default, ref (tx.compilerOptions).DerefOrNull());
    var firstArgument = tx.Transformer.Visitor().VisitNode(core.FirstOrNil(node.Arguments.Nodes));

    ж<astꓸExpression> argument = default;
    if (externalModuleName != nil && (firstArgument == nil || !ast.IsStringLiteral(firstArgument) || firstArgument.Text() != externalModuleName.Text())) {
        argument = externalModuleName;
    } else if (firstArgument != nil && rewriteOrShim) {
        if (ast.IsStringLiteral(firstArgument)) {
            argument = rewriteModuleSpecifier(tx.Transformer.EmitContext(), firstArgument, tx.compilerOptions);
        } else {
            argument = tx.Transformer.Factory().NewRewriteRelativeImportExtensionsHelper(firstArgument, tx.compilerOptions.Jsx == core.JsxEmitPreserve);
        }
    } else {
        argument = firstArgument;
    }
    return tx.createImportCallExpressionCommonJS(argument);
}

internal static ж<astꓸExpression> createImportCallExpressionCommonJS⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸExpression> arg) {
    var needSyncEval = arg != nil && !isSimpleInlineableExpression(arg);

    slice<ж<astꓸExpression>> promiseResolveArguments = default;
    if (needSyncEval) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewTemplateHead("", "", ast.TokenFlagsNone);
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = tx.Transformer.Factory();
        var evalᴛ6 = tx.Transformer.Factory();
        var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewTemplateTail("", "", ast.TokenFlagsNone);
        var evalᴛ8 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewTemplateSpan(arg, evalᴛ7);
        var evalᴛ9 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸTemplateSpanNode>>([
            evalᴛ8
        ]));
        promiseResolveArguments = slice<ж<astꓸExpression>>([
            evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewTemplateExpression(
                evalᴛ3,
                evalᴛ9)
        ]);
    }
    var evalᴛ10 = tx.Transformer.Factory();
    var evalᴛ11 = tx.Transformer.Factory();
    var evalᴛ12 = tx.Transformer.Factory();
    var evalᴛ13 = evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("Promise");
    var evalᴛ14 = tx.Transformer.Factory();
    var evalᴛ15 = evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("resolve");
    var evalᴛ16 = evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
        evalᴛ13,
        nil,
        evalᴛ15,
        ast.NodeFlagsNone);
    var evalᴛ17 = tx.Transformer.Factory();
    var evalᴛ18 = evalᴛ17.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(promiseResolveArguments);
    var promiseResolveCall = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
        evalᴛ16,
        nil,
        nil,
        evalᴛ18,
        ast.NodeFlagsNone);

    slice<ж<astꓸExpression>> requireArguments = default;
    if (needSyncEval) {
        requireArguments = slice<ж<astꓸExpression>>([
            tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("s")
        ]);
    } else if (arg != nil) {
        requireArguments = [arg];
    }

    var evalᴛ19 = tx.Transformer.Factory();
    var evalᴛ20 = tx.Transformer.Factory();
    var evalᴛ21 = tx.Transformer.Factory();
    var evalᴛ22 = evalᴛ21.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("require");
    var evalᴛ23 = tx.Transformer.Factory();
    var evalᴛ24 = evalᴛ23.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(requireArguments);
    var requireCall = evalᴛ19.NewImportStarHelper(
        evalᴛ20.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
            evalᴛ22,
            nil,
            nil,
            evalᴛ24,
            ast.NodeFlagsNone));

    slice<ж<astꓸParameterDeclarationNode>> parameters = default;
    if (needSyncEval) {
        var evalᴛ25 = tx.Transformer.Factory();
        var evalᴛ26 = tx.Transformer.Factory();
        var evalᴛ27 = evalᴛ26.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("s");
        parameters = slice<ж<astꓸParameterDeclarationNode>>([
            evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).NewParameterDeclaration(
                nil,
                nil,
                evalᴛ27,
                nil,
                nil,
                nil)
        ]);
    }

    var evalᴛ28 = tx.Transformer.Factory();
    var evalᴛ29 = tx.Transformer.Factory();
    var evalᴛ30 = evalᴛ29.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(parameters);
    var evalᴛ31 = tx.Transformer.Factory();
    var evalᴛ32 = evalᴛ31.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindEqualsGreaterThanToken);
    var function = evalᴛ28.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrowFunction(
        nil,
        nil,
        evalᴛ30,
        nil,
        nil,
        evalᴛ32,
        requireCall);

    var evalᴛ33 = tx.Transformer.Factory();
    var evalᴛ34 = tx.Transformer.Factory();
    var evalᴛ35 = tx.Transformer.Factory();
    var evalᴛ36 = evalᴛ35.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("then");
    var evalᴛ37 = evalᴛ34.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
        promiseResolveCall,
        nil,
        evalᴛ36,
        ast.NodeFlagsNone);
    var evalᴛ38 = tx.Transformer.Factory();
    var evalᴛ39 = evalᴛ38.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([function]);
    var downleveledImport = evalᴛ33.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
        evalᴛ37,
        nil,
        nil,
        evalᴛ39,
        ast.NodeFlagsNone);
    return downleveledImport;
}

internal static ж<ast.Node> shimOrRewriteImportOrRequireCall⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.CallExpression> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var expression = tx.Transformer.Visitor().VisitNode(node.Expression);
    var argumentsList = node.Arguments;
    if (len(node.Arguments.Nodes) > 0) {
        var firstArgument = tx.Transformer.Visitor().VisitNode(node.Arguments.Nodes[0]);
        var firstArgumentChanged = false;
        if (ast.IsStringLiteralLike(firstArgument)) {
            var rewritten = rewriteModuleSpecifier(tx.Transformer.EmitContext(), firstArgument, tx.compilerOptions);
            firstArgumentChanged = rewritten != firstArgument;
            firstArgument = rewritten;
        } else {
            firstArgument = tx.Transformer.Factory().NewRewriteRelativeImportExtensionsHelper(firstArgument, tx.compilerOptions.Jsx == core.JsxEmitPreserve);
            firstArgumentChanged = true;
        }

        var (rest, restChanged) = tx.Transformer.Visitor().VisitSlice(node.Arguments.Nodes[1..]);
        if (firstArgumentChanged || restChanged) {
            var arguments = appendꓸꓸꓸ(slice<ж<astꓸExpression>>([firstArgument]), rest);
            argumentsList = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(arguments);
            argumentsList.Loc = node.Arguments.Loc;
        }
    }

    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateCallExpression(
        Ꮡnode,
        expression,
        node.QuestionDotToken,
        nil,
        argumentsList,
        node.Flags);
}

internal static ж<ast.Node> visitTaggedTemplateExpression⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.TaggedTemplateExpression> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsIdentifier(node.Tag)) {
        var expression = tx.visitExpressionIdentifier(node.Tag);
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Visitor();
        var evalᴛ3 = evalᴛ2.VisitNode(node.Template);
        var updated = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateTaggedTemplateExpression(
            Ꮡnode,
            expression,
            nil,
            nil,
            evalᴛ3,
            node.Flags);
        if (!ast.IsIdentifier(expression) && !transformers.IsHelperName(tx.Transformer.EmitContext(), node.Tag)) {
            tx.Transformer.EmitContext().AddEmitFlags(updated, printer.EFIndirectCall);
        }
        return updated;
    }
    return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.TaggedTemplateExpression.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitShorthandPropertyAssignment⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<ast.ShorthandPropertyAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var name = node.Name();
    var exportedOrImportedName = tx.visitExpressionIdentifier(name);
    if (exportedOrImportedName != name) {
        var expression = exportedOrImportedName;
        if (node.ObjectAssignmentInitializer != nil) {
            expression = tx.Transformer.Factory().NewAssignmentExpression(
                expression,
                tx.Transformer.Visitor().VisitNode(node.ObjectAssignmentInitializer));
        }
        var assignment = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, name, nil, nil, expression);
        assignment.Loc = node.Loc;
        tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(assignment, Ꮡnode.of(ast.ShorthandPropertyAssignment.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        return assignment;
    }
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.VisitNode(node.ObjectAssignmentInitializer);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateShorthandPropertyAssignment(
        Ꮡnode,
        nil,
        exportedOrImportedName,
        nil,
        nil,
        node.EqualsToken,
        evalᴛ3);
}

internal static ж<ast.Node> visitIdentifier⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> node) {
    if (transformers.IsIdentifierReference(node, tx.parentNode)) {
        return tx.visitExpressionIdentifier(node);
    }
    return node;
}

internal static partial ж<ast.Node> visitExpressionIdentifier⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var info = tx.Transformer.EmitContext().GetAutoGenerateInfo(Ꮡnode); if (!(info != nil && !info.Flags.HasAllowNameSubstitution()) && !transformers.IsHelperName(tx.Transformer.EmitContext(), Ꮡnode) && !transformers.IsLocalName(tx.Transformer.EmitContext(), Ꮡnode) && !isDeclarationNameOfEnumOrNamespace(tx.Transformer.EmitContext(), Ꮡnode)) {
        var evalᴛ1 = tx.Transformer.EmitContext();
        var evalᴛ2 = evalᴛ1.MostOriginal(Ꮡnode);
        var evalᴛ3 = tx.Transformer.EmitContext();
        var evalᴛ4 = transformers.IsExportName(evalᴛ3, Ꮡnode);
        var exportContainer = tx.resolver.GetReferencedExportContainer(evalᴛ2, evalᴛ4);
        if (exportContainer != nil && ast.IsSourceFile(exportContainer)) {
            var evalᴛ5 = tx.Transformer.Factory();
            var evalᴛ6 = tx.Transformer.Factory();
            var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("exports");
            var evalᴛ8 = tx.Transformer.Factory();
            var evalᴛ9 = node.Clone(new printer.NodeFactoryжNodeFactoryCoercible(evalᴛ8));
            var reference = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                evalᴛ7,
                nil,
                evalᴛ9,
                ast.NodeFlagsNone);
            tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(reference, Ꮡnode);
            reference.Loc = node.Loc;
            return reference;
        }

        var evalᴛ10 = tx.Transformer.EmitContext();
        var evalᴛ11 = evalᴛ10.MostOriginal(Ꮡnode);
        var importDeclaration = tx.resolver.GetReferencedImportDeclaration(evalᴛ11);
        if (importDeclaration != nil) {
            if (ast.IsImportClause(importDeclaration)) {
                var evalᴛ12 = tx.Transformer.Factory();
                var evalᴛ13 = tx.Transformer.Factory();
                var evalᴛ14 = evalᴛ13.NewGeneratedNameForNode(importDeclaration.Parent);
                var evalᴛ15 = tx.Transformer.Factory();
                var evalᴛ16 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("default");
                var reference = evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                    evalᴛ14,
                    nil,
                    evalᴛ16,
                    ast.NodeFlagsNone);
                tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(reference, Ꮡnode);
                reference.Loc = node.Loc;
                return reference;
            }
            if (ast.IsImportSpecifier(importDeclaration)) {
                var name = importDeclaration.AsImportSpecifier().of(ast.ImportSpecifier.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).of(ast.NodeDefault.ᏑNode).PropertyNameOrName();
                var decl = ast.FindAncestor(importDeclaration, ast.IsImportDeclaration);
                var target = tx.Transformer.Factory().NewGeneratedNameForNode(core.Coalesce<ast.Node>(decl, importDeclaration));
                ж<ast.Node> reference = default;
                if (ast.IsStringLiteral(name)) {
                    var evalᴛ17 = tx.Transformer.Factory();
                    var evalᴛ18 = tx.Transformer.Factory();
                    var evalᴛ19 = evalᴛ18.NewStringLiteralFromNode(name);
                    reference = evalᴛ17.of(printer.NodeFactory.ᏑΔNodeFactory).NewElementAccessExpression(
                        target,
                        nil,
                        evalᴛ19,
                        ast.NodeFlagsNone);
                } else {
                    var referenceName = name.Clone(new printer.NodeFactoryжNodeFactoryCoercible(tx.Transformer.Factory()));
                    tx.Transformer.EmitContext().AddEmitFlags(referenceName, (printer.EmitFlags)(printer.EFNoSourceMap | printer.EFNoComments));
                    reference = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                        target,
                        nil,
                        referenceName,
                        ast.NodeFlagsNone);
                }
                tx.Transformer.EmitContext().AssignCommentAndSourceMapRanges(reference, Ꮡnode);
                reference.Loc = node.Loc;
                return reference;
            }
        }
    }
    return Ꮡnode;
}

internal static slice<ж<astꓸModuleExportName>> getExports⁔(/*this*/ ref CommonJSModuleTransformer tx, ж<astꓸIdentifierNode> Ꮡname) {
    ref var name = ref Ꮡname.DerefOrNull();

    if (!transformers.IsGeneratedIdentifier(tx.Transformer.EmitContext(), Ꮡname)) {
        var evalᴛ1 = tx.Transformer.EmitContext();
        var evalᴛ2 = evalᴛ1.MostOriginal(Ꮡname);
        var importDeclaration = tx.resolver.GetReferencedImportDeclaration(evalᴛ2);
        if (importDeclaration != nil) {
            return tx.currentModuleInfo.ᏑexportedBindings.Get(importDeclaration);
        }

        ref var bindingsSet = ref heap(new collections.Set<ж<astꓸModuleExportName>>(), out var ᏑbindingsSet);
        slice<ж<astꓸModuleExportName>> bindings = default;
        var evalᴛ3 = tx.Transformer.EmitContext();
        var evalᴛ4 = evalᴛ3.MostOriginal(Ꮡname);
        var declarations = tx.resolver.GetReferencedValueDeclarations(evalᴛ4);
        if (declarations != nil) {
            foreach (var (_, declaration) in range(declarations)) {
                var exportedBindings = tx.currentModuleInfo.ᏑexportedBindings.Get(declaration);
                foreach (var (_, binding) in range(exportedBindings)) {
                    if (!ᏑbindingsSet.Has(binding)) {
                        bindingsSet.Add(binding);
                        bindings = append(bindings, binding);
                    }
                }
            }
            return bindings;
        }
    } else if (isFileLevelReservedGeneratedIdentifier(tx.Transformer.EmitContext(), Ꮡname)) {
        var evalᴛ5 = name.Text();
        var exportSpecifiers = tx.currentModuleInfo.ᏑexportSpecifiers.Get(evalᴛ5);
        if (exportSpecifiers != nil) {
            slice<ж<astꓸModuleExportName>> exportedNames = default;
            foreach (var (_, exportSpecifier) in range(exportSpecifiers)) {
                exportedNames = append(exportedNames, exportSpecifier.Name());
            }
            return exportedNames;
        }
    }
    return default;
}

} // end moduletransforms_package

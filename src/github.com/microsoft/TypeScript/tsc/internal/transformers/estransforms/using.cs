namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using debug = go.github.com.microsoft.TypeScript.tsc.@internal.debug_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class estransforms_package {

partial struct usingDeclarationTransformer {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer Transformer;
    internal map<@string, ж<astꓸExportSpecifierNode>> exportBindings;
    internal slice<@string> exportBindingNames;
    internal slice<ж<astꓸVariableDeclarationNode>> exportVars;
    internal ж<astꓸIdentifierNode> defaultExportBinding;
    internal ж<astꓸIdentifierNode> exportEqualsBinding;
}

internal static ж<transformers.Transformer> newUsingDeclarationTransformer(ж<transformers.TransformOptions> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    var tx = Ꮡ(new usingDeclarationTransformer());
    return tx.of(usingDeclarationTransformer.ᏑTransformer).NewTransformer(tx.visit, opts.Context);
}

partial struct usingKind /*num:nuint*/;

internal static usingKind usingKindNone => /* iota */ 0;
internal static usingKind usingKindSync => 1;
internal static usingKind usingKindAsync => 2;

internal static ж<ast.Node> visit⁔(/*this*/ ж<usingDeclarationTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if ((ast.SubtreeFacts)(node.SubtreeFacts() & ast.SubtreeContainsUsing) == 0) {
        return Ꮡnode;
    }

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindSourceFile: {
        Ꮡnode = Ꮡtx.visitSourceFile(node.AsSourceFile()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindBlock: {
        Ꮡnode = Ꮡtx.visitBlock(node.AsBlock()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindForStatement: {
        Ꮡnode = tx.visitForStatement(node.AsForStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    case var ᴛ when ᴛ == ast.KindForOfStatement: {
        Ꮡnode = tx.visitForOfStatement(node.AsForInOrOfStatement()); node = ref Ꮡnode.DerefOrNull();
        break;
    }
    default: {
        Ꮡnode = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        break;
    }}

    return Ꮡnode;
}

internal static ж<ast.Node> visitSourceFile⁔(/*this*/ ж<usingDeclarationTransformer> Ꮡtx, ж<ast.SourceFile> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.IsDeclarationFile) {
        return Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }

    ж<astꓸSourceFileNode> visited = default;
    usingKind usingKind = getUsingKindOfStatements(node.Statements.Nodes);
    if (usingKind != usingKindNone) {
        Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).EmitContext().StartVariableEnvironment();

        tx.exportBindings = new map<@string, ж<astꓸExportSpecifierNode>>();
        tx.exportVars = default;

        var (prologue, rest) = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory().SplitStandardPrologue(node.Statements.Nodes);
        ref var topLevelStatements = ref heap<slice<ж<astꓸStatement>>>(out var ᏑtopLevelStatements);
        var evalᴛ1 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Visitor();
        var (ᴛ1, ᴛ2) = evalᴛ1.VisitSlice(prologue);
        var evalᴛ2 = core.FirstResult(ᴛ1, ᴛ2);
        topLevelStatements = appendꓸꓸꓸ(topLevelStatements, evalᴛ2);

        nint pos = 0;
        while (pos < len(rest)) {
            var statement = rest[pos];
            if (getUsingKind(statement) != usingKindNone) {
                if (pos > 0) {
                    var evalᴛ3 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Visitor();
                    var evalᴛ4 = rest.slice(0, pos);
                    var (ᴛ3, ᴛ4) = evalᴛ3.VisitSlice(evalᴛ4);
                    var evalᴛ5 = core.FirstResult(ᴛ3, ᴛ4);
                    topLevelStatements = appendꓸꓸꓸ(topLevelStatements, evalᴛ5);
                }
                break;
            }
            pos++;
        }

        if (pos >= len(rest)) {
            throw panic("Should have encountered at least one 'using' statement.");
        }

        var envBinding = tx.createEnvBinding();
        var bodyStatements = Ꮡtx.transformUsingDeclarations(rest.slice(pos), envBinding, ᏑtopLevelStatements);

        if (len(tx.exportBindings) > 0) {
            var exportSpecifiers = new slice<ж<astꓸExportSpecifierNode>>(0, len(tx.exportBindingNames));
            foreach (var (_, name) in range(tx.exportBindingNames)) {
                var specifier = tx.exportBindings[name];
                debug.Assert(specifier != nil, "Missing export binding for hoisted export name");
                exportSpecifiers = append(exportSpecifiers, specifier);
            }
            var evalᴛ6 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ7 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ8 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ9 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(
                exportSpecifiers);
            var evalᴛ10 = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewNamedExports(
                evalᴛ9);
            var evalᴛ11 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportDeclaration(
                nil,
                false,
                evalᴛ10,
                nil,
                nil);
            topLevelStatements = append(
                topLevelStatements,
                evalᴛ11);
        }

        var evalᴛ12 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).EmitContext();
        var evalᴛ13 = evalᴛ12.EndVariableEnvironment();
        topLevelStatements = appendꓸꓸꓸ(topLevelStatements, evalᴛ13);
        if (len(tx.exportVars) > 0) {
            var evalᴛ14 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ15 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ16 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ17 = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifier(ast.KindExportKeyword);
            var evalᴛ18 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(slice<ж<ast.Node>>([
                evalᴛ17
            ]));
            var evalᴛ19 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ20 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ21 = evalᴛ20.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(tx.exportVars);
            var evalᴛ22 = evalᴛ19.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
                evalᴛ21,
                ast.NodeFlagsLet);
            var evalᴛ23 = evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
                evalᴛ18,
                evalᴛ22);
            topLevelStatements = append(topLevelStatements, evalᴛ23);
        }
        var evalᴛ24 = tx.createDownlevelUsingStatements(bodyStatements, envBinding, usingKind == usingKindAsync);
        topLevelStatements = appendꓸꓸꓸ(topLevelStatements, evalᴛ24);

        if (tx.exportEqualsBinding != nil) {
            var evalᴛ25 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
            var evalᴛ26 = evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).NewExportAssignment(
                nil,
                true,
                nil,
                tx.exportEqualsBinding);
            topLevelStatements = append(topLevelStatements, evalᴛ26);
        }

        var evalᴛ27 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ28 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
        var evalᴛ29 = evalᴛ28.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(topLevelStatements);
        visited = evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSourceFile(Ꮡnode, evalᴛ29, node.EndOfFileToken);
    } else {
        visited = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }
    Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).EmitContext().AddEmitHelper(visited, Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).EmitContext().ReadEmitHelpers().ꓸꓸꓸ);
    tx.exportVars = default;
    tx.exportBindings = default;
    tx.exportBindingNames = default;
    tx.defaultExportBinding = default;
    tx.exportEqualsBinding = default;
    return visited;
}

internal static ж<ast.Node> visitBlock⁔(/*this*/ ж<usingDeclarationTransformer> Ꮡtx, ж<ast.Block> Ꮡnode) {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    usingKind usingKind = getUsingKindOfStatements(node.Statements.Nodes);
    if (usingKind != usingKindNone) {
        var (prologue, rest) = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory().SplitStandardPrologue(node.Statements.Nodes);
        var envBinding = tx.createEnvBinding();
        var statements = new slice<ж<astꓸStatement>>(0, len(prologue) + 2);
        var (ᴛ5, ᴛ6) = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Visitor().VisitSlice(prologue);
        statements = appendꓸꓸꓸ(statements, core.FirstResult(ᴛ5, ᴛ6));
        statements = appendꓸꓸꓸ(statements, tx.createDownlevelUsingStatements(
            Ꮡtx.transformUsingDeclarations(rest, envBinding, nil),
            envBinding,
            usingKind == usingKindAsync));
        var statementList = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(statements);
        statementList.Loc = node.Statements.Loc;
        return Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBlock(Ꮡnode, statementList, node.MultiLine);
    }
    return Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.Block.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static partial ж<ast.Node> visitForStatement⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.ForStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Initializer != nil && isUsingVariableDeclarationList(node.Initializer)) {
        var evalᴛ1 = tx.Transformer.Visitor();
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = tx.Transformer.Factory();
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, node.Initializer);
        var evalᴛ6 = tx.Transformer.Factory();
        var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForStatement(
            Ꮡnode,
            nil,
            node.Condition,
            node.Incrementor,
            node.Statement);
        var evalᴛ8 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸStatement>>([
            evalᴛ5,
            evalᴛ7
        ]));
        return evalᴛ1.VisitNode(
            evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ8, false));
    }
    return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.ForStatement.ᏑIterationStatementBase).of(ast.IterationStatementBase.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitForOfStatement⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.ForInOrOfStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (isUsingVariableDeclarationList(node.Initializer)) {
        var forInitializer = node.Initializer.AsVariableDeclarationList();
        var forDecl = core.FirstOrNil(forInitializer.Declarations.Nodes);
        if (forDecl == nil) {
            var evalᴛ1 = tx.Transformer.Factory();
            var evalᴛ2 = tx.Transformer.Factory();
            var evalᴛ3 = evalᴛ2.NewTempVariable();
            forDecl = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(evalᴛ3, nil, nil, nil);
        }

        var isAwaitUsing = getUsingKindOfVariableDeclarationList(ref (forInitializer).DerefOrNull()) == usingKindAsync;
        var temp = tx.Transformer.Factory().NewGeneratedNameForNode(forDecl.Name());
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = forDecl.AsVariableDeclaration();
        var evalᴛ6 = forDecl.Name();
        var usingVar = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclaration(evalᴛ5, evalᴛ6, nil, nil, temp);
        var evalᴛ7 = tx.Transformer.Factory();
        var evalᴛ8 = tx.Transformer.Factory();
        var evalᴛ9 = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([usingVar]);
        var evalᴛ10 = core.IfElse(isAwaitUsing, ast.NodeFlagsAwaitUsing, ast.NodeFlagsUsing);
        var usingVarList = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
            evalᴛ9,
            evalᴛ10);
        var usingVarStatement = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, usingVarList);
        ж<astꓸStatement> statement = default;
        if (ast.IsBlock(node.Statement)) {
            var statements = new slice<ж<astꓸStatement>>(0, len(node.Statement.Statements()) + 1);
            statements = append(statements, usingVarStatement);
            statements = appendꓸꓸꓸ(statements, node.Statement.Statements());
            var evalᴛ11 = tx.Transformer.Factory();
            var evalᴛ12 = node.Statement.AsBlock();
            var evalᴛ13 = tx.Transformer.Factory();
            var evalᴛ14 = evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(statements);
            var evalᴛ15 = node.Statement.AsBlock();
            statement = evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBlock(
                evalᴛ12,
                evalᴛ14,
                evalᴛ15.MultiLine);
        } else {
            var evalᴛ16 = tx.Transformer.Factory();
            var evalᴛ17 = tx.Transformer.Factory();
            var evalᴛ18 = evalᴛ17.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([
                usingVarStatement,
                node.Statement
            ]);
            statement = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(
                evalᴛ18,
                true);
        }
        var evalᴛ19 = tx.Transformer.Visitor();
        var evalᴛ20 = tx.Transformer.Factory();
        var evalᴛ21 = tx.Transformer.Factory();
        var evalᴛ22 = tx.Transformer.Factory();
        var evalᴛ23 = tx.Transformer.Factory();
        var evalᴛ24 = evalᴛ23.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(temp, nil, nil, nil);
        var evalᴛ25 = evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸVariableDeclarationNode>>([
            evalᴛ24
        ]));
        var evalᴛ26 = evalᴛ21.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
            evalᴛ25,
            ast.NodeFlagsConst);
        return evalᴛ19.VisitNode(
            evalᴛ20.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForInOrOfStatement(
                Ꮡnode,
                node.AwaitModifier,
                evalᴛ26,
                node.Expression,
                statement));
    }
    return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.ForInOrOfStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static slice<ж<ast.Node>> transformUsingDeclarations⁔(/*this*/ ж<usingDeclarationTransformer> Ꮡtx, slice<ж<astꓸStatement>> statementsIn, ж<astꓸIdentifierNode> envBinding, ж<slice<ж<astꓸStatement>>> topLevelStatements) {
    ref var statements = ref heap<slice<ж<astꓸStatement>>>(out var Ꮡstatements);

    [GoFunc("(*usingDeclarationTransformer).transformUsingDeclarations.func1")] ж<astꓸStatement> hoist(ж<astꓸStatement> node) {
        if (topLevelStatements == nil) {
            return node;
        }

        switch (node.Kind) {
        case var ᴛ when ᴛ == ast.KindImportDeclaration || ᴛ == ast.KindImportEqualsDeclaration || ᴛ == ast.KindExportDeclaration || ᴛ == ast.KindFunctionDeclaration: {
            Ꮡtx.hoistImportOrExportOrHoistedDeclaration(node, topLevelStatements);
            return default;
        }
        case var ᴛ when ᴛ == ast.KindExportAssignment: {
            return Ꮡtx.hoistExportAssignment(node.AsExportAssignment());
        }
        case var ᴛ when ᴛ == ast.KindClassDeclaration: {
            return Ꮡtx.hoistClassDeclaration(node.AsClassDeclaration());
        }
        case var ᴛ when ᴛ == ast.KindVariableStatement: {
            return Ꮡtx.hoistVariableStatement(node.AsVariableStatement());
        }}

        return node;
    }

    var hoistʗ1 = hoist;
    [GoFunc("(*usingDeclarationTransformer).transformUsingDeclarations.func2")] void hoistOrAppendNode(ж<ast.Node> node) {
        node = hoistʗ1(node);
        if (node != nil) {
            Ꮡstatements.ValueSlot = append(Ꮡstatements.ValueSlot, node);
        }
    }

    foreach (var (_, statement) in range(statementsIn)) {
        usingKind usingKind = getUsingKind(statement);
        if (usingKind != usingKindNone) {
            var varStatement = statement.AsVariableStatement();
            var declarationList = varStatement.DeclarationList;
            slice<ж<astꓸVariableDeclarationNode>> declarations = default;
            foreach (var (_, vᴛ1) in range(declarationList.AsVariableDeclarationList().Declarations.Nodes)) {
                var declaration = vᴛ1;

                if (!ast.IsIdentifier(declaration.Name())) {
                    declarations = default;
                    break;
                }

                if (isNamedEvaluation(Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).EmitContext(), declaration)) {
                    declaration = transformNamedEvaluation(Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).EmitContext(), declaration, false, "");
                }

                var initializer = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Visitor().VisitNode(declaration.Initializer());
                if (initializer == nil) {
                    initializer = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory().NewVoidZeroExpression();
                }
                var evalᴛ1 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ2 = declaration.AsVariableDeclaration();
                var evalᴛ3 = declaration.Name();
                var evalᴛ4 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ5 = evalᴛ4.NewAddDisposableResourceHelper(
                    envBinding,
                    initializer,
                    usingKind == usingKindAsync);
                declarations = append(declarations, evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclaration(
                    evalᴛ2,
                    evalᴛ3,
                    nil,
                    nil,
                    evalᴛ5));
            }

            if (len(declarations) > 0) {
                var evalᴛ6 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ7 = Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory();
                var evalᴛ8 = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(declarations);
                var varList = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ8, ast.NodeFlagsConst);
                Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).EmitContext().SetOriginal(varList, declarationList);
                varList.Loc = declarationList.Loc;
                hoistOrAppendNode(Ꮡtx.of(usingDeclarationTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableStatement(varStatement, nil, varList));
                continue;
            }
        }

        var result = Ꮡtx.visit(statement); if (result != nil) {
            if (result.Kind == ast.KindSyntaxList) {
                foreach (var (_, node) in range((~result.AsSyntaxList()).Children)) {
                    hoistOrAppendNode(node);
                }
            } else {
                hoistOrAppendNode(result);
            }
        }
    }
    return statements;
}

internal static void hoistImportOrExportOrHoistedDeclaration⁔(/*this*/ ref usingDeclarationTransformer tx, ж<astꓸStatement> node, ж<slice<ж<astꓸStatement>>> ᏑtopLevelStatements) {
    ref var topLevelStatements = ref ᏑtopLevelStatements.DerefOrNull();

    topLevelStatements = append(topLevelStatements, node);
}

internal static ж<astꓸStatement> hoistExportAssignment⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.ExportAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.IsExportEquals) {
        return tx.hoistExportEquals(Ꮡnode);
    } else {
        return tx.hoistExportDefault(Ꮡnode);
    }
}

internal static ж<astꓸStatement> hoistExportDefault⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.ExportAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (tx.defaultExportBinding != nil) {
        return Ꮡnode.of(ast.ExportAssignment.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }

    tx.defaultExportBinding = tx.Transformer.Factory().NewUniqueNameEx("_default", new printer.AutoGenerateOptions(Flags: (printer.GeneratedIdentifierFlags)((UntypedInt)(printer.GeneratedIdentifierFlagsReservedInNestedScopes | printer.GeneratedIdentifierFlagsFileLevel) | (nint)printer.GeneratedIdentifierFlagsOptimistic)));
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("default");
    var evalᴛ3 = Ꮡnode.of(ast.ExportAssignment.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    tx.hoistBindingIdentifier(tx.defaultExportBinding, true, evalᴛ2, evalᴛ3);

    var expression = node.Expression;
    var innerExpression = ast.SkipOuterExpressions(expression, ast.OEKAll);
    if (isNamedEvaluation(tx.Transformer.EmitContext(), innerExpression)) {
        innerExpression = transformNamedEvaluation(tx.Transformer.EmitContext(), innerExpression, false, "default");
        expression = tx.Transformer.Factory().RestoreOuterExpressions(expression, innerExpression, ast.OEKAll);
    }

    var assignment = tx.Transformer.Factory().NewAssignmentExpression(tx.defaultExportBinding, expression);
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(assignment);
}

internal static ж<astꓸStatement> hoistExportEquals⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.ExportAssignment> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (tx.exportEqualsBinding != nil) {
        return Ꮡnode.of(ast.ExportAssignment.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }

    tx.exportEqualsBinding = tx.Transformer.Factory().NewUniqueNameEx("_default", new printer.AutoGenerateOptions(Flags: (printer.GeneratedIdentifierFlags)((UntypedInt)(printer.GeneratedIdentifierFlagsReservedInNestedScopes | printer.GeneratedIdentifierFlagsFileLevel) | (nint)printer.GeneratedIdentifierFlagsOptimistic)));
    tx.Transformer.EmitContext().AddVariableDeclaration(tx.exportEqualsBinding);

    var assignment = tx.Transformer.Factory().NewAssignmentExpression(tx.exportEqualsBinding, node.Expression);
    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(assignment);
}

internal static ж<astꓸStatement> hoistClassDeclaration⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.ClassDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Name() == nil && tx.defaultExportBinding != nil) {
        return Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    }

    var isExported = ast.HasSyntacticModifier(Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsExport);
    var isDefault = ast.HasSyntacticModifier(Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsDefault);

    var expression = convertClassDeclarationToClassExpression(tx.Transformer.EmitContext(), Ꮡnode);
    if (node.Name() != nil) {
        tx.hoistBindingIdentifier(tx.Transformer.Factory().GetLocalName(Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()), isExported && !isDefault, nil, Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        expression = tx.Transformer.Factory().NewAssignmentExpression(tx.Transformer.Factory().GetDeclarationName(Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()), expression);
        tx.Transformer.EmitContext().SetOriginal(expression, Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        tx.Transformer.EmitContext().SetSourceMapRange(expression, node.Loc);
        tx.Transformer.EmitContext().SetCommentRange(expression, node.Loc);
        if (isNamedEvaluation(tx.Transformer.EmitContext(), expression)) {
            expression = transformNamedEvaluation(tx.Transformer.EmitContext(), expression, false, "");
        }
    }

    if (isDefault && tx.defaultExportBinding == nil) {
        tx.defaultExportBinding = tx.Transformer.Factory().NewUniqueNameEx("_default", new printer.AutoGenerateOptions(Flags: (printer.GeneratedIdentifierFlags)((UntypedInt)(printer.GeneratedIdentifierFlagsReservedInNestedScopes | printer.GeneratedIdentifierFlagsFileLevel) | (nint)printer.GeneratedIdentifierFlagsOptimistic)));
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("default");
        var evalᴛ3 = Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        tx.hoistBindingIdentifier(tx.defaultExportBinding, true, evalᴛ2, evalᴛ3);
        expression = tx.Transformer.Factory().NewAssignmentExpression(tx.defaultExportBinding, expression);
        tx.Transformer.EmitContext().SetOriginal(expression, Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        if (isNamedEvaluation(tx.Transformer.EmitContext(), expression)) {
            expression = transformNamedEvaluation(tx.Transformer.EmitContext(), expression, false, "default");
        }
    }

    return tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(expression);
}

internal static ж<astꓸStatement> hoistVariableStatement⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.VariableStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    slice<ж<astꓸExpression>> expressions = default;
    var isExported = ast.HasSyntacticModifier(Ꮡnode.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsExport);
    foreach (var (_, variable) in range(node.DeclarationList.AsVariableDeclarationList().Declarations.Nodes)) {
        tx.hoistBindingElement(variable, isExported, variable);
        if (variable.Initializer() != nil) {
            expressions = append(expressions, tx.hoistInitializedVariable(variable.AsVariableDeclaration()));
        }
    }
    if (len(expressions) > 0) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = evalᴛ2.InlineExpressions(expressions);
        var statement = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(evalᴛ3);
        tx.Transformer.EmitContext().SetOriginal(statement, Ꮡnode.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        tx.Transformer.EmitContext().SetCommentRange(statement, node.Loc);
        tx.Transformer.EmitContext().SetSourceMapRange(statement, node.Loc);
        return statement;
    }
    return default;
}

internal static ж<astꓸExpression> hoistInitializedVariable⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.VariableDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Initializer == nil) {
        throw panic("Expected initializer");
    }
    ж<astꓸExpression> target = default;
    if (ast.IsIdentifier(node.Name())) {
        target = node.Name().Clone(new printer.NodeFactoryжNodeFactoryCoercible(tx.Transformer.Factory()));
        tx.Transformer.EmitContext().SetEmitFlags(target, (printer.EmitFlags)(tx.Transformer.EmitContext().EmitFlags(target) & ~((printer.EmitFlags)((printer.EmitFlags)(printer.EFLocalName | printer.EFExportName)))));
    } else {
        target = transformers.ConvertBindingPatternToAssignmentPattern(tx.Transformer.EmitContext(), node.Name().AsBindingPattern());
    }

    var assignment = tx.Transformer.Factory().NewAssignmentExpression(target, node.Initializer);
    tx.Transformer.EmitContext().SetOriginal(assignment, Ꮡnode.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    tx.Transformer.EmitContext().SetCommentRange(assignment, node.Loc);
    tx.Transformer.EmitContext().SetSourceMapRange(assignment, node.Loc);
    return assignment;
}

internal static void hoistBindingElement⁔(/*this*/ ref usingDeclarationTransformer tx, ж<ast.Node> Ꮡnode, bool isExportedDeclaration, ж<ast.Node> original) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsBindingPattern(node.Name())) {
        foreach (var (_, element) in range(node.Name().Elements())) {
            if (element.Name() != nil) {
                tx.hoistBindingElement(element, isExportedDeclaration, original);
            }
        }
    } else {
        tx.hoistBindingIdentifier(node.Name(), isExportedDeclaration, nil, original);
    }
}

internal static void hoistBindingIdentifier⁔(/*this*/ ref usingDeclarationTransformer tx, ж<astꓸIdentifierNode> node, bool isExport, ж<astꓸIdentifierNode> exportAlias, ж<ast.Node> original) {
    var name = node;
    if (!transformers.IsGeneratedIdentifier(tx.Transformer.EmitContext(), node)) {
        name = name.Clone(new printer.NodeFactoryжNodeFactoryCoercible(tx.Transformer.Factory()));
    }
    if (isExport) {
        if (exportAlias == nil && !transformers.IsLocalName(tx.Transformer.EmitContext(), name)) {
            var varDecl = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(name, nil, nil, nil);
            if (original != nil) {
                tx.Transformer.EmitContext().SetOriginal(varDecl, original);
            }
            tx.exportVars = append(tx.exportVars, varDecl);
            return;
        }

        ж<astꓸModuleExportName> localName = default;
        ж<astꓸModuleExportName> exportName = default;
        if (exportAlias != nil) {
            localName = name;
            exportName = exportAlias;
        } else {
            exportName = name;
        }
        var specifier = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExportSpecifier(false, localName, exportName);
        if (original != nil) {
            tx.Transformer.EmitContext().SetOriginal(specifier, original);
        }
        if (tx.exportBindings == nil) {
            tx.exportBindings = new map<@string, ж<astꓸExportSpecifierNode>>();
        }
        var evalᴛ1 = name.Text();
        var (_, ok) = tx.exportBindings[evalᴛ1, ꟷ]; if (!ok) {
            var evalᴛ2 = name.Text();
            tx.exportBindingNames = append(tx.exportBindingNames, evalᴛ2);
        }
        var evalᴛ3 = name.Text();
        tx.exportBindings[evalᴛ3] = specifier;
    }
    tx.Transformer.EmitContext().AddVariableDeclaration(name);
}

internal static ж<astꓸIdentifierNode> createEnvBinding⁔(/*this*/ ref usingDeclarationTransformer tx) {
    return tx.Transformer.Factory().NewUniqueName("env");
}

internal static slice<ж<astꓸStatement>> createDownlevelUsingStatements⁔(/*this*/ ref usingDeclarationTransformer tx, slice<ж<ast.Node>> bodyStatements, ж<astꓸIdentifierNode> envBinding, bool async) {
    var statements = new slice<ж<astꓸStatement>>(0, 2);

    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Factory();
    var evalᴛ3 = tx.Transformer.Factory();
    var evalᴛ4 = tx.Transformer.Factory();
    var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("stack");
    var evalᴛ6 = tx.Transformer.Factory();
    var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrayLiteralExpression(nil, false);
    var evalᴛ8 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, evalᴛ5, nil, nil, evalᴛ7);
    var evalᴛ9 = tx.Transformer.Factory();
    var evalᴛ10 = tx.Transformer.Factory();
    var evalᴛ11 = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("error");
    var evalᴛ12 = tx.Transformer.Factory();
    var evalᴛ13 = evalᴛ12.NewVoidZeroExpression();
    var evalᴛ14 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, evalᴛ11, nil, nil, evalᴛ13);
    var evalᴛ15 = tx.Transformer.Factory();
    var evalᴛ16 = tx.Transformer.Factory();
    var evalᴛ17 = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("hasError");
    var evalᴛ18 = tx.Transformer.Factory();
    var evalᴛ19 = evalᴛ18.NewFalseExpression();
    var evalᴛ20 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, evalᴛ17, nil, nil, evalᴛ19);
    var evalᴛ21 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸExpression>>([
        evalᴛ8,
        evalᴛ14,
        evalᴛ20
    ]));
    var envObject = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(evalᴛ21, false);
    var envVar = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(envBinding, nil, nil, envObject);
    var evalᴛ22 = tx.Transformer.Factory();
    var evalᴛ23 = tx.Transformer.Factory();
    var evalᴛ24 = evalᴛ23.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([envVar]);
    var envVarList = evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ24, ast.NodeFlagsConst);
    var envVarStatement = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, envVarList);
    statements = append(statements, envVarStatement);

    var evalᴛ25 = tx.Transformer.Factory();
    var evalᴛ26 = tx.Transformer.Factory();
    var evalᴛ27 = evalᴛ26.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(bodyStatements);
    var tryBlock = evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ27, true);
    var bodyCatchBinding = tx.Transformer.Factory().NewUniqueName("e");
    var evalᴛ28 = tx.Transformer.Factory();
    var evalᴛ29 = tx.Transformer.Factory();
    var evalᴛ30 = evalᴛ29.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
        bodyCatchBinding,
        nil,
        nil,
        nil);
    var evalᴛ31 = tx.Transformer.Factory();
    var evalᴛ32 = tx.Transformer.Factory();
    var evalᴛ33 = tx.Transformer.Factory();
    var evalᴛ34 = tx.Transformer.Factory();
    var evalᴛ35 = tx.Transformer.Factory();
    var evalᴛ36 = tx.Transformer.Factory();
    var evalᴛ37 = evalᴛ36.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("error");
    var evalᴛ38 = evalᴛ35.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(envBinding, nil, evalᴛ37, ast.NodeFlagsNone);
    var evalᴛ39 = evalᴛ34.NewAssignmentExpression(
        evalᴛ38,
        bodyCatchBinding);
    var evalᴛ40 = evalᴛ33.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
        evalᴛ39);
    var evalᴛ41 = tx.Transformer.Factory();
    var evalᴛ42 = tx.Transformer.Factory();
    var evalᴛ43 = tx.Transformer.Factory();
    var evalᴛ44 = tx.Transformer.Factory();
    var evalᴛ45 = evalᴛ44.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("hasError");
    var evalᴛ46 = evalᴛ43.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(envBinding, nil, evalᴛ45, ast.NodeFlagsNone);
    var evalᴛ47 = tx.Transformer.Factory();
    var evalᴛ48 = evalᴛ47.NewTrueExpression();
    var evalᴛ49 = evalᴛ42.NewAssignmentExpression(
        evalᴛ46,
        evalᴛ48);
    var evalᴛ50 = evalᴛ41.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
        evalᴛ49);
    var evalᴛ51 = evalᴛ32.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸStatement>>([
        evalᴛ40,
        evalᴛ50
    ]));
    var evalᴛ52 = evalᴛ31.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ51, true);
    var catchClause = evalᴛ28.of(printer.NodeFactory.ᏑΔNodeFactory).NewCatchClause(
        evalᴛ30,
        evalᴛ52);

    ж<astꓸBlockNode> finallyBlock = default;
    if (async) {
        var result = tx.Transformer.Factory().NewUniqueName("result");
        var evalᴛ53 = tx.Transformer.Factory();
        var evalᴛ54 = tx.Transformer.Factory();
        var evalᴛ55 = tx.Transformer.Factory();
        var evalᴛ56 = tx.Transformer.Factory();
        var evalᴛ57 = tx.Transformer.Factory();
        var evalᴛ58 = tx.Transformer.Factory();
        var evalᴛ59 = tx.Transformer.Factory();
        var evalᴛ60 = evalᴛ59.NewDisposeResourcesHelper(envBinding);
        var evalᴛ61 = evalᴛ58.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(
            result,
            nil,
            nil,
            evalᴛ60);
        var evalᴛ62 = evalᴛ57.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸVariableDeclarationNode>>([
            evalᴛ61
        ]));
        var evalᴛ63 = evalᴛ56.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ62, ast.NodeFlagsConst);
        var evalᴛ64 = evalᴛ55.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(
            nil,
            evalᴛ63);
        var evalᴛ65 = tx.Transformer.Factory();
        var evalᴛ66 = tx.Transformer.Factory();
        var evalᴛ67 = tx.Transformer.Factory();
        var evalᴛ68 = evalᴛ67.of(printer.NodeFactory.ᏑΔNodeFactory).NewAwaitExpression(result);
        var evalᴛ69 = evalᴛ66.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(evalᴛ68);
        var evalᴛ70 = evalᴛ65.of(printer.NodeFactory.ᏑΔNodeFactory).NewIfStatement(result, evalᴛ69, nil);
        var evalᴛ71 = evalᴛ54.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸStatement>>([
            evalᴛ64,
            evalᴛ70
        ]));
        finallyBlock = evalᴛ53.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ71, true);
    } else {
        var evalᴛ72 = tx.Transformer.Factory();
        var evalᴛ73 = tx.Transformer.Factory();
        var evalᴛ74 = tx.Transformer.Factory();
        var evalᴛ75 = tx.Transformer.Factory();
        var evalᴛ76 = evalᴛ75.NewDisposeResourcesHelper(envBinding);
        var evalᴛ77 = evalᴛ74.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(
            evalᴛ76);
        var evalᴛ78 = evalᴛ73.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<astꓸStatement>>([
            evalᴛ77
        ]));
        finallyBlock = evalᴛ72.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ78, true);
    }

    var tryStatement = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewTryStatement(tryBlock, catchClause, finallyBlock);
    statements = append(statements, tryStatement);
    return statements;
}

internal static bool isUsingVariableDeclarationList(ж<astꓸForInitializer> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    return ast.IsVariableDeclarationList(Ꮡnode) && getUsingKindOfVariableDeclarationList(ref (node.AsVariableDeclarationList()).DerefOrNull()) != usingKindNone;
}

internal static usingKind getUsingKindOfVariableDeclarationList(ref ast.VariableDeclarationList node) {
    switch ((ast.NodeFlags)(node.Flags & ast.NodeFlagsBlockScoped)) {
    case var ᴛ when ᴛ == ast.NodeFlagsAwaitUsing: {
        return usingKindAsync;
    }
    case var ᴛ when ᴛ == ast.NodeFlagsUsing: {
        return usingKindSync;
    }
    default: {
        return usingKindNone;
    }}

}

internal static usingKind getUsingKindOfVariableStatement(ref ast.VariableStatement node) {
    return getUsingKindOfVariableDeclarationList(ref (node.DeclarationList.AsVariableDeclarationList()).DerefOrNull());
}

internal static usingKind getUsingKind(ж<ast.Node> Ꮡstatement) {
    ref var statement = ref Ꮡstatement.DerefOrNull();

    if (ast.IsVariableStatement(Ꮡstatement)) {
        return getUsingKindOfVariableStatement(ref (statement.AsVariableStatement()).DerefOrNull());
    }
    return usingKindNone;
}

internal static usingKind getUsingKindOfStatements(slice<ж<ast.Node>> statements) {
    usingKind result = usingKindNone;
    foreach (var (_, statement) in range(statements)) {
        usingKind usingKind = getUsingKind(statement);
        if (usingKind == usingKindAsync) {
            return usingKindAsync;
        }
        if (usingKind > result) {
            result = usingKind;
        }
    }
    return result;
}

} // end estransforms_package

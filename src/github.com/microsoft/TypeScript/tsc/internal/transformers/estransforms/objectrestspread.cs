namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class estransforms_package {

partial struct objectRestSpreadTransformer {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer Transformer;
    internal ж<core.CompilerOptions> compilerOptions;
    internal bool inExportedVariableStatement;
    internal bool expressionResultIsUnused;
    internal map<ж<ast.Node>, EmptyStruct> parametersWithPrecedingObjectRestOrSpread;
}

internal static ж<ast.Node> visit⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.Node> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if ((ast.SubtreeFacts)(node.SubtreeFacts() & ast.SubtreeContainsESObjectRestOrSpread) == 0 && ch.parametersWithPrecedingObjectRestOrSpread == nil) {
        return Ꮡnode;
    }
    var expressionResultIsUnused = ch.expressionResultIsUnused;
    ch.expressionResultIsUnused = false;
    defer([GoFunc("(*objectRestSpreadTransformer).visit.func1")] () => {
        Ꮡch.Value.expressionResultIsUnused = expressionResultIsUnused;
    }, ref ᒐ);
    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindSourceFile: {
        return ch.visitSourceFile(node.AsSourceFile());
    }
    case var ᴛ when ᴛ == ast.KindObjectLiteralExpression: {
        return ch.visitObjectLiteralExpression(node.AsObjectLiteralExpression());
    }
    case var ᴛ when ᴛ == ast.KindBinaryExpression: {
        return Ꮡch.visitBinaryExpression(node.AsBinaryExpression(), expressionResultIsUnused);
    }
    case var ᴛ when ᴛ == ast.KindExpressionStatement: {
        ch.expressionResultIsUnused = true;
        return Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindParenthesizedExpression: {
        ch.expressionResultIsUnused = expressionResultIsUnused;
        return Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindForOfStatement: {
        return ch.visitForOftatement(node.AsForInOrOfStatement());
    }
    case var ᴛ when ᴛ == ast.KindVariableStatement: {
        return ch.visitVariableStatement(node.AsVariableStatement());
    }
    case var ᴛ when ᴛ == ast.KindVariableDeclaration: {
        return Ꮡch.visitVariableDeclaration(node.AsVariableDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindCatchClause: {
        return Ꮡch.visitCatchClause(node.AsCatchClause());
    }
    case var ᴛ when ᴛ == ast.KindParameter: {
        return ch.visitParameter(node.AsParameterDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindConstructor: {
        return Ꮡch.visitContructorDeclaration(node.AsConstructorDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindGetAccessor: {
        return Ꮡch.visitGetAccessorDeclaration(node.AsGetAccessorDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindSetAccessor: {
        return Ꮡch.visitSetAccessorDeclaration(node.AsSetAccessorDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindMethodDeclaration: {
        return Ꮡch.visitMethodDeclaration(node.AsMethodDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindFunctionDeclaration: {
        return Ꮡch.visitFunctionDeclaration(node.AsFunctionDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindArrowFunction: {
        return Ꮡch.visitArrowFunction(node.AsArrowFunction());
    }
    case var ᴛ when ᴛ == ast.KindFunctionExpression: {
        return Ꮡch.visitFunctionExpression(node.AsFunctionExpression());
    }
    default: {
        return Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitSourceFile⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.SourceFile> node) {
    var visited = ch.Transformer.Visitor().VisitEachChild(node.of(ast.SourceFile.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    ch.Transformer.EmitContext().AddEmitHelper(visited.AsNode(), ch.Transformer.EmitContext().ReadEmitHelpers().ꓸꓸꓸ);
    return visited;
}

internal static ж<ast.Node> visitParameter⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.ParameterDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ch.parametersWithPrecedingObjectRestOrSpread != nil) {
        var evalᴛ1 = Ꮡnode.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var (_, ok) = ch.parametersWithPrecedingObjectRestOrSpread[evalᴛ1, ꟷ]; if (ok) {
            var name = node.Name();
            if (ast.IsBindingPattern(name)) {
                name = ch.Transformer.Factory().NewGeneratedNameForNode(Ꮡnode.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
            }
            return ch.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateParameterDeclaration(
                Ꮡnode,
                nil,
                node.DotDotDotToken,
                name,
                nil,
                nil,
                nil);
        }
    }
    if ((ast.SubtreeFacts)(Ꮡnode.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).SubtreeFacts() & ast.SubtreeContainsObjectRestOrSpread) != 0) {
        var evalᴛ2 = ch.Transformer.Factory();
        var evalᴛ3 = ch.Transformer.Factory();
        var evalᴛ4 = Ꮡnode.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        var evalᴛ5 = evalᴛ3.NewGeneratedNameForNode(evalᴛ4);
        var evalᴛ6 = ch.Transformer.Visitor();
        var evalᴛ7 = evalᴛ6.VisitNode(node.Initializer);
        return evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateParameterDeclaration(
            Ꮡnode,
            nil,
            node.DotDotDotToken,
            evalᴛ5,
            nil,
            nil,
            evalᴛ7);
    }
    return ch.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.ParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static map<ж<ast.Node>, EmptyStruct> collectParametersWithPrecedingObjectRestOrSpread⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    map<ж<ast.Node>, EmptyStruct> result = default;
    foreach (var (_, parameter) in range(node.Parameters())) {
        if (result != nil) {
            result[parameter] = new EmptyStruct();
        } else if ((ast.SubtreeFacts)(parameter.SubtreeFacts() & ast.SubtreeContainsObjectRestOrSpread) != 0) {
            result = new map<ж<ast.Node>, EmptyStruct>();
        }
    }
    return result;
}

partial struct oldParamScope /*map[ж<ast.Node>, EmptyStruct]*/;

internal static oldParamScope enterParameterListContext⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.Node> node) {
    var old = ch.parametersWithPrecedingObjectRestOrSpread;
    ch.parametersWithPrecedingObjectRestOrSpread = ch.collectParametersWithPrecedingObjectRestOrSpread(node);
    return (oldParamScope)old;
}

internal static void exitParameterListContext⁔(/*this*/ ref objectRestSpreadTransformer ch, oldParamScope scope) {
    ch.parametersWithPrecedingObjectRestOrSpread = (map<ж<ast.Node>, EmptyStruct>)scope;
}

internal static ж<ast.Node> visitContructorDeclaration⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.ConstructorDeclaration> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var old = ch.enterParameterListContext(Ꮡnode.of(ast.ConstructorDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡch.exitParameterListContext, old, ref ᒐ);
    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡnode.of(ast.ConstructorDeclaration.ᏑModifiersBase).Modifiers();
    var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = evalᴛ3.VisitNodes(node.Parameters);
    var evalᴛ5 = Ꮡnode.of(ast.ConstructorDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ6 = Ꮡch.transformFunctionBody(evalᴛ5);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateConstructorDeclaration(
        Ꮡnode,
        evalᴛ2,
        nil,
        evalᴛ4,
        nil,
        nil,
        evalᴛ6);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitGetAccessorDeclaration⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.GetAccessorDeclaration> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var old = ch.enterParameterListContext(Ꮡnode.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡch.exitParameterListContext, old, ref ᒐ);
    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡnode.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNamedMemberBase).Modifiers();
    var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = node.Name();
    var evalᴛ5 = evalᴛ3.VisitNode(evalᴛ4);
    var evalᴛ6 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ7 = evalᴛ6.VisitNodes(node.Parameters);
    var evalᴛ8 = Ꮡnode.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ9 = Ꮡch.transformFunctionBody(evalᴛ8);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateGetAccessorDeclaration(
        Ꮡnode,
        evalᴛ2,
        evalᴛ5,
        nil,
        evalᴛ7,
        nil,
        nil,
        evalᴛ9);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitSetAccessorDeclaration⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.SetAccessorDeclaration> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var old = ch.enterParameterListContext(Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡch.exitParameterListContext, old, ref ᒐ);
    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNamedMemberBase).Modifiers();
    var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = node.Name();
    var evalᴛ5 = evalᴛ3.VisitNode(evalᴛ4);
    var evalᴛ6 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ7 = evalᴛ6.VisitNodes(node.Parameters);
    var evalᴛ8 = Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ9 = Ꮡch.transformFunctionBody(evalᴛ8);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSetAccessorDeclaration(
        Ꮡnode,
        evalᴛ2,
        evalᴛ5,
        nil,
        evalᴛ7,
        nil,
        nil,
        evalᴛ9);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitMethodDeclaration⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.MethodDeclaration> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var old = ch.enterParameterListContext(Ꮡnode.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡch.exitParameterListContext, old, ref ᒐ);
    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡnode.of(ast.MethodDeclaration.ᏑNamedMemberBase).Modifiers();
    var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = node.Name();
    var evalᴛ5 = evalᴛ3.VisitNode(evalᴛ4);
    var evalᴛ6 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ7 = evalᴛ6.VisitNodes(node.Parameters);
    var evalᴛ8 = Ꮡnode.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ9 = Ꮡch.transformFunctionBody(evalᴛ8);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateMethodDeclaration(
        Ꮡnode,
        evalᴛ2,
        node.AsteriskToken,
        evalᴛ5,
        node.PostfixToken,
        nil,
        evalᴛ7,
        nil,
        nil,
        evalᴛ9);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitFunctionDeclaration⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.FunctionDeclaration> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var old = ch.enterParameterListContext(Ꮡnode.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡch.exitParameterListContext, old, ref ᒐ);
    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡnode.of(ast.FunctionDeclaration.ᏑModifiersBase).Modifiers();
    var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = node.Name();
    var evalᴛ5 = evalᴛ3.VisitNode(evalᴛ4);
    var evalᴛ6 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ7 = evalᴛ6.VisitNodes(node.Parameters);
    var evalᴛ8 = Ꮡnode.of(ast.FunctionDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ9 = Ꮡch.transformFunctionBody(evalᴛ8);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionDeclaration(
        Ꮡnode,
        evalᴛ2,
        node.AsteriskToken,
        evalᴛ5,
        nil,
        evalᴛ7,
        nil,
        nil,
        evalᴛ9);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitArrowFunction⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.ArrowFunction> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var old = ch.enterParameterListContext(Ꮡnode.of(ast.ArrowFunction.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡch.exitParameterListContext, old, ref ᒐ);
    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡnode.of(ast.ArrowFunction.ᏑModifiersBase).Modifiers();
    var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = evalᴛ3.VisitNodes(node.Parameters);
    var evalᴛ5 = Ꮡnode.of(ast.ArrowFunction.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ6 = Ꮡch.transformFunctionBody(evalᴛ5);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateArrowFunction(
        Ꮡnode,
        evalᴛ2,
        nil,
        evalᴛ4,
        nil,
        nil,
        node.EqualsGreaterThanToken,
        evalᴛ6);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitFunctionExpression⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.FunctionExpression> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var old = ch.enterParameterListContext(Ꮡnode.of(ast.FunctionExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    defer(Ꮡch.exitParameterListContext, old, ref ᒐ);
    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ2 = Ꮡnode.of(ast.FunctionExpression.ᏑModifiersBase).Modifiers();
    var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = node.Name();
    var evalᴛ5 = evalᴛ3.VisitNode(evalᴛ4);
    var evalᴛ6 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor();
    var evalᴛ7 = evalᴛ6.VisitNodes(node.Parameters);
    var evalᴛ8 = Ꮡnode.of(ast.FunctionExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    var evalᴛ9 = Ꮡch.transformFunctionBody(evalᴛ8);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionExpression(
        Ꮡnode,
        evalᴛ2,
        node.AsteriskToken,
        evalᴛ5,
        nil,
        evalᴛ7,
        nil,
        nil,
        evalᴛ9);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> transformFunctionBody⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().StartVariableEnvironment();
    var body = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitNode(node.Body());
    var extras = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().EndVariableEnvironment();
    Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().StartVariableEnvironment();
    var newStatements = Ꮡch.collectObjectRestAssignments(Ꮡnode);
    extras = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().EndAndMergeVariableEnvironment(extras);
    if (len(newStatements) == 0 && len(extras) == 0) {
        return body;
    }

    if (body == nil) {
        var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
        var evalᴛ2 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
        var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
        body = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ3, true);
    }
    slice<ж<ast.Node>> prefix = default;
    slice<ж<ast.Node>> suffix = default;
    if (ast.IsBlock(body)) {
        var custom = false;
        foreach (var (i, statement) in range(body.Statements())) {
            if (!custom && ast.IsPrologueDirective(statement)) {
                prefix = append(prefix, statement);
            } else if ((printer.EmitFlags)(Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().EmitFlags(statement) & printer.EFCustomPrologue) != 0) {
                custom = true;
                prefix = append(prefix, statement);
            } else {
                suffix = body.Statements().slice(i);
                break;
            }
        }
    } else {
        var ret = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewReturnStatement(body);
        ret.Loc = body.Loc;
        var list = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
        list.Loc = body.Loc;
        body = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(list, true);
        suffix = append(suffix, ret);
    }

    var newStatementList = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(appendꓸꓸꓸ(appendꓸꓸꓸ(appendꓸꓸꓸ(prefix, extras), newStatements), suffix));
    newStatementList.Loc = body.StatementList().Loc;
    var evalᴛ4 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
    var evalᴛ5 = body.AsBlock();
    var evalᴛ6 = body.AsBlock();
    return evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBlock(evalᴛ5, newStatementList, evalᴛ6.MultiLine);
}

internal static slice<ж<ast.Node>> collectObjectRestAssignments⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var containsPrecedingObjectRestOrSpread = false;
    slice<ж<ast.Node>> results = default;
    foreach (var (_, parameter) in range(node.Parameters())) {
        if (containsPrecedingObjectRestOrSpread) {
            if (ast.IsBindingPattern(parameter.Name())) {
                if (len(parameter.Name().Elements()) > 0) {
                    var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                    var evalᴛ2 = evalᴛ1.NewGeneratedNameForNode(parameter);
                    var declarations = transformers.FlattenDestructuringBinding(
                        Ꮡch.ᏑTransformer,
                        parameter, evalᴛ2,
                        transformers.FlattenLevelAll, false, false);
                    if (declarations != nil) {
                        var evalᴛ3 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                        var evalᴛ4 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                        var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
                        var declarationList = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ5, ast.NodeFlagsNone);
                        var decls = slice<ж<ast.Node>>([declarations]);
                        if (declarations.Kind == ast.KindSyntaxList) {
                            decls = declarations.AsSyntaxList().Value.Children;
                        }
                        var evalᴛ6 = declarationList.AsVariableDeclarationList();
                        var evalᴛ7 = declarationList.AsVariableDeclarationList();
                        evalᴛ6.Declarations.Nodes = appendꓸꓸꓸ(evalᴛ7.Declarations.Nodes, decls);
                        var statement = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, declarationList);
                        Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, printer.EFCustomPrologue);
                        results = append(results, statement);
                    }
                } else if (parameter.Initializer() != nil) {
                    var name = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().NewGeneratedNameForNode(parameter);
                    var initializer = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitNode(parameter.Initializer());
                    var assignment = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().NewAssignmentExpression(name, initializer);
                    var statement = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(assignment);
                    Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, printer.EFCustomPrologue);
                    results = append(results, statement);
                }
            } else if (parameter.Initializer() != nil) {
                var name = parameter.Name().Clone(new printer.NodeFactoryжNodeFactoryCoercible(Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory()));
                name.Loc = parameter.Name().Loc;
                Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(name, printer.EFNoSourceMap);

                var initializer = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitNode(parameter.Initializer());
                Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(initializer, (printer.EmitFlags)(printer.EFNoSourceMap | printer.EFNoComments));

                var assignment = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().NewAssignmentExpression(name, initializer);
                assignment.Loc = parameter.Loc;
                Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(assignment, printer.EFNoComments);

                var evalᴛ8 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                var evalᴛ9 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                var evalᴛ10 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                var evalᴛ11 = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewExpressionStatement(assignment);
                var evalᴛ12 = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([evalᴛ11]));
                var block = evalᴛ8.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ12, false);
                block.Loc = parameter.Loc;
                Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(block, (printer.EmitFlags)((printer.EmitFlags)((printer.EmitFlags)(printer.EFSingleLine | printer.EFNoTrailingSourceMap) | printer.EFNoTokenSourceMaps) | printer.EFNoComments));

                var typeCheck = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().NewTypeCheck(name.Clone(new printer.NodeFactoryжNodeFactoryCoercible(Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory())), "undefined");
                var statement = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewIfStatement(typeCheck, block, nil);
                statement.Loc = parameter.Loc;
                Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, (printer.EmitFlags)((printer.EmitFlags)((printer.EmitFlags)((printer.EmitFlags)(printer.EFNoTokenSourceMaps | printer.EFNoTrailingSourceMap) | printer.EFCustomPrologue) | printer.EFNoComments) | printer.EFStartOnNewLine));
                results = append(results, statement);
            }
        } else if ((ast.SubtreeFacts)(parameter.SubtreeFacts() & ast.SubtreeContainsObjectRestOrSpread) != 0) {
            containsPrecedingObjectRestOrSpread = true;
            var evalᴛ13 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
            var evalᴛ14 = evalᴛ13.NewGeneratedNameForNode(parameter);
            var declarations = transformers.FlattenDestructuringBinding(
                Ꮡch.ᏑTransformer,
                parameter, evalᴛ14,
                transformers.FlattenLevelObjectRest, false, true);
            if (declarations != nil) {
                var evalᴛ15 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                var evalᴛ16 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
                var evalᴛ17 = evalᴛ16.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
                var declarationList = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ17, ast.NodeFlagsNone);
                var decls = slice<ж<ast.Node>>([declarations]);
                if (declarations.Kind == ast.KindSyntaxList) {
                    decls = declarations.AsSyntaxList().Value.Children;
                }
                var evalᴛ18 = declarationList.AsVariableDeclarationList();
                var evalᴛ19 = declarationList.AsVariableDeclarationList();
                evalᴛ18.Declarations.Nodes = appendꓸꓸꓸ(evalᴛ19.Declarations.Nodes, decls);
                var statement = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, declarationList);
                Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).EmitContext().AddEmitFlags(statement, printer.EFCustomPrologue);
                results = append(results, statement);
            }
        }
    }

    return results;
}

internal static ж<ast.Node> visitCatchClause⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.CatchClause> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.VariableDeclaration != nil && ast.IsBindingPattern(node.VariableDeclaration.Name()) && (ast.SubtreeFacts)(node.VariableDeclaration.Name().SubtreeFacts() & ast.SubtreeContainsObjectRestOrSpread) != 0) {
        var name = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().NewGeneratedNameForNode(node.VariableDeclaration.Name());
        var evalᴛ1 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
        var evalᴛ2 = node.VariableDeclaration.AsVariableDeclaration();
        var evalᴛ3 = node.VariableDeclaration.Name();
        var updatedDecl = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclaration(evalᴛ2, evalᴛ3, nil, nil, name);
        var visitedBindings = transformers.FlattenDestructuringBinding(
            Ꮡch.ᏑTransformer,
            updatedDecl, nil,
            transformers.FlattenLevelObjectRest, false, false);
        var block = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitNode(node.Block);
        if (visitedBindings != nil) {
            slice<ж<ast.Node>> decls = default;
            if (visitedBindings.Kind == ast.KindSyntaxList) {
                decls = visitedBindings.AsSyntaxList().Value.Children;
            } else {
                decls = [visitedBindings];
            }
            var evalᴛ4 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
            var evalᴛ5 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
            var evalᴛ6 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
            var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(decls);
            var evalᴛ8 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(evalᴛ7, ast.NodeFlagsNone);
            var newStatement = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, evalᴛ8);
            var statements = slice<ж<ast.Node>>([newStatement]);
            statements = appendꓸꓸꓸ(statements, block.Statements());
            var statementList = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(statements);
            statementList.Loc = block.StatementList().Loc;

            var evalᴛ9 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
            var evalᴛ10 = block.AsBlock();
            var evalᴛ11 = block.AsBlock();
            block = evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBlock(evalᴛ10, statementList, evalᴛ11.MultiLine);
        }
        var evalᴛ12 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
        var evalᴛ13 = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory();
        var evalᴛ14 = node.VariableDeclaration.AsVariableDeclaration();
        var evalᴛ15 = evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclaration(evalᴛ14, name, nil, nil, nil);
        return evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateCatchClause(
            Ꮡnode,
            evalᴛ15,
            block);
    }
    return Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.CatchClause.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitVariableStatement⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.VariableStatement> node) {
    if (ast.HasSyntacticModifier(node.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), ast.ModifierFlagsExport)) {
        var oldInExportedVariableStatement = ch.inExportedVariableStatement;
        ch.inExportedVariableStatement = true;
        var result = ch.Transformer.Visitor().VisitEachChild(node.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
        ch.inExportedVariableStatement = oldInExportedVariableStatement;
        return result;
    }
    return ch.Transformer.Visitor().VisitEachChild(node.of(ast.VariableStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitVariableDeclaration⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.VariableDeclaration> node) {
    ref var ch = ref Ꮡch.DerefOrNull();

    if (ch.inExportedVariableStatement) {
        ch.inExportedVariableStatement = false;
        var result = Ꮡch.visitVariableDeclarationWorker(node, true);
        ch.inExportedVariableStatement = true;
        return result;
    }
    return Ꮡch.visitVariableDeclarationWorker(node, false);
}

internal static partial ж<ast.Node> visitVariableDeclarationWorker⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.VariableDeclaration> Ꮡnode, bool exported) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsBindingPattern(node.Name()) && (ast.SubtreeFacts)(Ꮡnode.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).SubtreeFacts() & ast.SubtreeContainsObjectRestOrSpread) != 0) {
        var evalᴛ1 = Ꮡnode.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        return transformers.FlattenDestructuringBinding(
            Ꮡch.ᏑTransformer,
            evalᴛ1, nil,
            transformers.FlattenLevelObjectRest, exported, false);
    }
    return Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.VariableDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitForOftatement⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.ForInOrOfStatement> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if ((ast.SubtreeFacts)(node.Initializer.SubtreeFacts() & ast.SubtreeContainsObjectRestOrSpread) != 0 || (ast.IsAssignmentPattern(node.Initializer) && ast.ContainsObjectRestOrSpread(node.Initializer))) {
        var initializerWithoutParens = ast.SkipParentheses(node.Initializer);
        if (ast.IsVariableDeclarationList(initializerWithoutParens) || ast.IsAssignmentPattern(initializerWithoutParens)) {
            core.TextRange bodyLocation = default;
            core.TextRange statementsLocation = default;
            var temp = ch.Transformer.Factory().NewTempVariable();
            var res = ch.Transformer.Visitor().VisitNode(ch.Transformer.Factory().CreateForOfBindingStatement(initializerWithoutParens, temp));
            var statements = new slice<ж<ast.Node>>(0, 1);
            if (res != nil) {
                statements = append(statements, res);
            }
            if (ast.IsBlock(node.Statement)) {
                foreach (var (_, statement) in range(node.Statement.Statements())) {
                    var visited = ch.Transformer.Visitor().VisitEachChild(statement);
                    if (visited != nil) {
                        statements = append(statements, visited);
                    }
                }
                bodyLocation = node.Statement.Loc;
                statementsLocation = node.Statement.StatementList().Loc;
            } else if (node.Statement != nil) {
                statements = append(statements, ch.Transformer.Visitor().VisitEachChild(node.Statement));
                bodyLocation = node.Statement.Loc;
                statementsLocation = node.Statement.Loc;
            }

            var evalᴛ1 = ch.Transformer.Factory();
            var evalᴛ2 = ch.Transformer.Factory();
            var evalᴛ3 = ch.Transformer.Factory();
            var evalᴛ4 = evalᴛ3.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(temp, nil, nil, nil);
            var evalᴛ5 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([evalᴛ4]));
            var list = evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(
                evalᴛ5,
                ast.NodeFlagsLet);
            list.Loc = node.Initializer.Loc;

            var expr = ch.Transformer.Visitor().VisitEachChild(node.Expression);

            var statementsList = ch.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(statements);
            statementsList.Loc = statementsLocation;

            var block = ch.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(statementsList, true);
            block.Loc = bodyLocation;

            return ch.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateForInOrOfStatement(
                Ꮡnode,
                node.AwaitModifier,
                list,
                expr,
                block);
        }
    }
    return ch.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.ForInOrOfStatement.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitBinaryExpression⁔(/*this*/ ж<objectRestSpreadTransformer> Ꮡch, ж<ast.BinaryExpression> Ꮡnode, bool expressionResultIsUnused) {
    ref var ch = ref Ꮡch.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsDestructuringAssignment(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()) && ast.ContainsObjectRestOrSpread(node.Left)) {
        var evalᴛ1 = Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
        return transformers.FlattenDestructuringAssignment(
            Ꮡch.ᏑTransformer,
            evalᴛ1, !expressionResultIsUnused,
            transformers.FlattenLevelObjectRest, default);
    }
    if (node.OperatorToken.Kind == ast.KindCommaToken) {
        ch.expressionResultIsUnused = true;
        var left = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitNode(node.Left);
        ch.expressionResultIsUnused = expressionResultIsUnused;
        var right = Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitNode(node.Right);
        return Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateBinaryExpression(Ꮡnode, nil, left, nil, node.OperatorToken, right);
    }
    return Ꮡch.of(objectRestSpreadTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
}

internal static ж<ast.Node> visitObjectLiteralExpression⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.ObjectLiteralExpression> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (((ast.SubtreeFacts)(Ꮡnode.of(ast.ObjectLiteralExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).SubtreeFacts() & ast.SubtreeContainsObjectRestOrSpread)) == 0) {
        return ch.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.ObjectLiteralExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var objects = ch.chunkObjectLiteralElements(node.Properties);
    if (len(objects) > 0 && objects[0].Kind != ast.KindObjectLiteralExpression) {
        var evalᴛ1 = ch.Transformer.Factory();
        var evalᴛ2 = ch.Transformer.Factory();
        var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(default);
        objects = appendꓸꓸꓸ(slice<ж<ast.Node>>([evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(evalᴛ3, false)]), objects);
    }
    var expression = objects[0];
    if (len(objects) > 1) {
        foreach (var (i, obj) in range(objects)) {
            if (i == 0) {
                continue;
            }
            expression = ch.Transformer.Factory().NewAssignHelper([expression, obj], ch.compilerOptions.GetEmitScriptTarget());
        }
        return expression;
    }
    return ch.Transformer.Factory().NewAssignHelper(objects, ch.compilerOptions.GetEmitScriptTarget());
}

internal static slice<ж<ast.Node>> chunkObjectLiteralElements⁔(/*this*/ ref objectRestSpreadTransformer ch, ж<ast.NodeList> Ꮡlist) {
    ref var list = ref Ꮡlist.DerefOrNull();

    if (Ꮡlist == nil || len(list.Nodes) == 0) {
        return default;
    }
    var elements = list.Nodes;
    slice<ж<ast.Node>> chunkObject = default;
    var objects = new slice<ж<ast.Node>>(0, 1);
    foreach (var (_, e) in range(elements)) {
        if (e.Kind == ast.KindSpreadAssignment) {
            if (len(chunkObject) > 0) {
                var evalᴛ1 = ch.Transformer.Factory();
                var evalᴛ2 = ch.Transformer.Factory();
                var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(chunkObject);
                objects = append(objects, evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(evalᴛ3, false));
                chunkObject = default;
            }
            var target = e.Expression();
            objects = append(objects, ch.Transformer.Visitor().VisitNode(target));
        } else {
            ж<ast.Node> elem = default;
            if (e.Kind == ast.KindPropertyAssignment) {
                var evalᴛ4 = ch.Transformer.Factory();
                var evalᴛ5 = e.Name();
                var evalᴛ6 = ch.Transformer.Visitor();
                var evalᴛ7 = e.Initializer();
                var evalᴛ8 = evalᴛ6.VisitNode(evalᴛ7);
                elem = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, evalᴛ5, nil, nil, evalᴛ8);
            } else {
                elem = ch.Transformer.Visitor().VisitNode(e);
            }
            chunkObject = append(chunkObject, elem);
        }
    }
    if (len(chunkObject) > 0) {
        var evalᴛ9 = ch.Transformer.Factory();
        var evalᴛ10 = ch.Transformer.Factory();
        var evalᴛ11 = evalᴛ10.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(chunkObject);
        objects = append(objects, evalᴛ9.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(evalᴛ11, false));
    }
    return objects;
}

internal static ж<transformers.Transformer> newObjectRestSpreadTransformer(ж<transformers.TransformOptions> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    var tx = Ꮡ(new objectRestSpreadTransformer(compilerOptions: opts.CompilerOptions));
    return tx.of(objectRestSpreadTransformer.ᏑTransformer).NewTransformer(tx.visit, opts.Context);
}

} // end estransforms_package

namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using iter = iter_package;

partial class estransforms_package {

internal static ж<astꓸExpression> convertClassDeclarationToClassExpression(ж<printer.EmitContext> ᏑemitContext, ж<ast.ClassDeclaration> Ꮡnode) {
    ref var emitContext = ref ᏑemitContext.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var evalᴛ1 = Ꮡnode.of(ast.ClassDeclaration.ᏑClassLikeBase).of(ast.ClassLikeBase.ᏑModifiersBase).Modifiers();
    var evalᴛ2 = transformers.ExtractModifiers(ᏑemitContext, evalᴛ1, ~((ast.ModifierFlags)ast.ModifierFlagsExportDefault));
    var evalᴛ3 = node.Name();
    var updated = emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewClassExpression(
        evalᴛ2,
        evalᴛ3,
        node.TypeParameters,
        node.HeritageClauses,
        node.Members);
    emitContext.SetOriginal(updated, Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    updated.Loc = node.Loc;
    return updated;
}

internal static ж<ast.Node> createNotNullCondition(ref printer.EmitContext emitContext, ж<ast.Node> left, ж<ast.Node> right, bool invert) {
    var token = ast.KindExclamationEqualsEqualsToken;
    var op = ast.KindAmpersandAmpersandToken;
    if (invert) {
        token = ast.KindEqualsEqualsEqualsToken;
        op = ast.KindBarBarToken;
    }

    var evalᴛ1 = emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(token);
    var evalᴛ2 = emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordExpression(ast.KindNullKeyword);
    var evalᴛ3 = emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewBinaryExpression(
        nil,
        left,
        nil,
        evalᴛ1,
        evalᴛ2);
    var evalᴛ4 = emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(op);
    var evalᴛ5 = emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(token);
    var evalᴛ6 = emitContext.Factory.NewVoidZeroExpression();
    var evalᴛ7 = emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewBinaryExpression(
        nil,
        right,
        nil,
        evalᴛ5,
        evalᴛ6);
    return emitContext.Factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewBinaryExpression(
        nil,
        evalᴛ3,
        nil,
        evalᴛ4,
        evalᴛ7);
}

partial struct superAccessState {
    internal ж<printer.NodeFactory> factory;
    internal ж<collections.OrderedSet<@string>> capturedSuperProperties;
    internal bool hasSuperElementAccess;
    internal bool hasSuperPropertyAssignment;
    internal ж<astꓸIdentifierNode> superBinding;
    internal ж<astꓸIdentifierNode> superIndexBinding;
    internal ж<ast.NodeVisitor> superAccessVisitor;
}

internal static void initSuperAccessVisitor⁔(/*this*/ ж<superAccessState> Ꮡs, ж<printer.EmitContext> emitContext, ж<printer.NodeFactory> Ꮡfactory) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var factory = ref Ꮡfactory.DerefOrNull();

    s.factory = Ꮡfactory;
    s.superAccessVisitor = emitContext.NewNodeVisitor(Ꮡs.visitSuperAccessNode);
}

internal static ж<ast.Node> visitSuperAccessNode⁔(/*this*/ ref superAccessState s, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindCallExpression: {
        var call = node.AsCallExpression();
        if (ast.IsSuperProperty((~call).Expression)) {
            return s.substituteCallExpressionWithSuperAccess(call, s.superAccessVisitor);
        }
        return s.superAccessVisitor.VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindPropertyAccessExpression: {
        if (node.Expression().Kind == ast.KindSuperKeyword) {
            var evalᴛ1 = node.Name();
            return s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                s.superBinding, nil, evalᴛ1, ast.NodeFlagsNone);
        }
        return s.superAccessVisitor.VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindElementAccessExpression: {
        if (node.Expression().Kind == ast.KindSuperKeyword) {
            return s.createSuperElementAccessInAsyncMethod(
                node.AsElementAccessExpression().ArgumentExpression);
        }
        return s.superAccessVisitor.VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindFunctionExpression || ᴛ == ast.KindFunctionDeclaration || ᴛ == ast.KindMethodDeclaration || ᴛ == ast.KindGetAccessor || ᴛ == ast.KindSetAccessor || ᴛ == ast.KindConstructor || ᴛ == ast.KindClassDeclaration || ᴛ == ast.KindClassExpression: {
        return Ꮡnode;
    }
    default: {
        return s.superAccessVisitor.VisitEachChild(Ꮡnode);
    }}

}

internal static partial ж<ast.Node> substituteSuperAccessesInBody⁔(/*this*/ ref superAccessState s, ж<ast.Node> body) {
    return s.superAccessVisitor.VisitNode(body);
}

internal static ж<ast.Node> substituteCallExpressionWithSuperAccess⁔(/*this*/ ref superAccessState s, ж<ast.CallExpression> Ꮡcall, ж<ast.NodeVisitor> Ꮡvisitor) {
    ref var call = ref Ꮡcall.DerefOrNull();
    ref var visitor = ref Ꮡvisitor.DerefOrNull();

    var expression = call.Expression;
    ж<ast.Node> target = default;

    if (ast.IsPropertyAccessExpression(expression)) {
        var evalᴛ1 = expression.AsPropertyAccessExpression();
        var evalᴛ2 = evalᴛ1.Name();
        target = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
            s.superBinding, nil,
            evalᴛ2, ast.NodeFlagsNone);
    } else if (ast.IsElementAccessExpression(expression)) {
        target = s.createSuperElementAccessInAsyncMethod(
            expression.AsElementAccessExpression().ArgumentExpression);
    } else {
        return Ꮡvisitor.VisitEachChild(Ꮡcall.of(ast.CallExpression.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var evalᴛ3 = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("call");
    var callTarget = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
        target, nil,
        evalᴛ3, ast.NodeFlagsNone);

    slice<ж<ast.Node>> allArgs = default;
    allArgs = append(allArgs, s.factory.NewThisExpression());
    if (call.Arguments != nil) {
        var visitedArgs = visitor.VisitNodes(call.Arguments);
        if (visitedArgs != nil) {
            allArgs = appendꓸꓸꓸ(allArgs, visitedArgs.Nodes);
        }
    }

    var evalᴛ4 = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(allArgs);
    var result = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
        callTarget, nil, nil,
        evalᴛ4, ast.NodeFlagsNone);
    result.Loc = call.Loc;
    return result;
}

internal static ж<ast.Node> createSuperElementAccessInAsyncMethod⁔(/*this*/ ref superAccessState s, ж<ast.Node> argumentExpression) {
    var evalᴛ1 = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([argumentExpression]);
    var superIndexCall = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
        s.superIndexBinding, nil, nil,
        evalᴛ1,
        ast.NodeFlagsNone);
    if (s.hasSuperPropertyAssignment) {
        var evalᴛ2 = s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("value");
        return s.factory.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
            superIndexCall, nil,
            evalᴛ2, ast.NodeFlagsNone);
    }
    return superIndexCall;
}

internal static ж<ast.Node> createSuperAccessVariableStatement⁔(/*this*/ ж<superAccessState> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    var f = s.factory;
    ref var accessors = ref heap<slice<ж<ast.Node>>>(out var Ꮡaccessors);

    // for name := range s.capturedSuperProperties.Values()
    var seqᴛ1 = s.capturedSuperProperties.Values();
    var rangeᴛ1 = new golib.RangeFuncState();
    var fʗ1 = f;
    seqᴛ1([GoFunc("(*superAccessState).createSuperAccessVariableStatement-range1")] (@string name) => {
        rangeᴛ1.Enter();
        slice<ж<ast.Node>> descriptorProperties = default;

        var getterBody = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
            fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordExpression(ast.KindSuperKeyword), nil,
            fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(name), ast.NodeFlagsNone);
        var getterArrow = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrowFunction(
            nil, nil,
            fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]),
            nil, nil,
            fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindEqualsGreaterThanToken),
            getterBody);
        var getter = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("get"), nil, nil, getterArrow);
        descriptorProperties = append(descriptorProperties, getter);

        if (Ꮡs.Value.hasSuperPropertyAssignment) {
            var vParam = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewParameterDeclaration(nil, nil, fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("v"), nil, nil, nil);
            var superProp = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
                fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordExpression(ast.KindSuperKeyword), nil,
                fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(name), ast.NodeFlagsNone);
            var assignExpr = fʗ1.NewAssignmentExpression(superProp, fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("v"));
            var setterArrow = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrowFunction(
                nil, nil,
                fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([vParam]),
                nil, nil,
                fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindEqualsGreaterThanToken),
                assignExpr);
            var setter = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("set"), nil, nil, setterArrow);
            descriptorProperties = append(descriptorProperties, setter);
        }

        var descriptor = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(descriptorProperties), false);
        var accessor = fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(nil, fʗ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier(name), nil, nil, descriptor);
        Ꮡaccessors.ValueSlot = append(Ꮡaccessors.ValueSlot, accessor);
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();

    var descriptorsObject = f.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(f.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(accessors), true);

    var objectCreateCall = f.of(printer.NodeFactory.ᏑΔNodeFactory).NewCallExpression(
        f.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(
            f.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("Object"), nil,
            f.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("create"), ast.NodeFlagsNone), nil, nil,
        f.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(slice<ж<ast.Node>>([
            f.of(printer.NodeFactory.ᏑΔNodeFactory).NewKeywordExpression(ast.KindNullKeyword),
            descriptorsObject
        ])),
        ast.NodeFlagsNone);

    var decl = f.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclaration(s.superBinding, nil, nil, objectCreateCall);
    var declList = f.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableDeclarationList(f.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([decl]), ast.NodeFlagsConst);
    return f.of(printer.NodeFactory.ᏑΔNodeFactory).NewVariableStatement(nil, declList);
}

internal static void trackSuperAccess⁔(/*this*/ ref superAccessState s, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (s.capturedSuperProperties == nil) {
        return;
    }
    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindPropertyAccessExpression: {
        if (node.Expression().Kind == ast.KindSuperKeyword) {
            var evalᴛ1 = node.Name();
            var evalᴛ2 = evalᴛ1.Text();
            s.capturedSuperProperties.Add(evalᴛ2);
        }
        break;
    }
    case var ᴛ when ᴛ == ast.KindElementAccessExpression: {
        if (node.Expression().Kind == ast.KindSuperKeyword) {
            s.hasSuperElementAccess = true;
        }
        break;
    }
    case var ᴛ when ᴛ == ast.KindBinaryExpression: {
        if (ast.IsAssignmentOperator(node.AsBinaryExpression().OperatorToken.Kind) && assignmentTargetContainsSuperProperty(node.AsBinaryExpression().Left)) {
            s.hasSuperPropertyAssignment = true;
        }
        break;
    }
    case var ᴛ when ᴛ == ast.KindPrefixUnaryExpression: {
        if (isUpdateExpression(Ꮡnode) && assignmentTargetContainsSuperProperty(node.AsPrefixUnaryExpression().Operand)) {
            s.hasSuperPropertyAssignment = true;
        }
        break;
    }
    case var ᴛ when ᴛ == ast.KindPostfixUnaryExpression: {
        if (isUpdateExpression(Ꮡnode) && assignmentTargetContainsSuperProperty(node.AsPostfixUnaryExpression().Operand)) {
            s.hasSuperPropertyAssignment = true;
        }
        break;
    }}

}

internal static ж<ast.Node> createAccessorPropertyBackingField(ж<printer.NodeFactory> Ꮡf, ж<ast.PropertyDeclaration> Ꮡnode, ж<ast.ModifierList> modifiers, ж<astꓸExpression> initializer) {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    return Ꮡf.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePropertyDeclaration(
        Ꮡnode,
        modifiers,
        f.NewGeneratedPrivateNameForNodeEx(node.Name(), new printer.AutoGenerateOptions(Suffix: "_accessor_storage")),
        nil,
        nil,
        initializer);
}

} // end estransforms_package

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using fmt = fmt_package;
using strconv = strconv_package;
using strings = strings_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using debug = go.github.com.microsoft.TypeScript.tsc.@internal.debug_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using go.sync;

partial class printer_package {

partial struct NodeFactory {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeFactory ΔNodeFactory;
    internal ж<EmitContext> emitContext;
}

public static ж<NodeFactory> NewNodeFactory(ж<EmitContext> context) {
    return Ꮡ(new NodeFactory(
        ΔNodeFactory: ast.NewNodeFactory(new ast.NodeFactoryHooks(
            OnCreate: context.onCreate,
            OnUpdate: context.onUpdate,
            OnClone: context.onClone
        )).Value,
        emitContext: context
    ));
}

internal static ж<astꓸIdentifierNode> newGeneratedIdentifier⁔(/*this*/ ref NodeFactory f, GeneratedIdentifierFlags kind, @string text, ж<ast.Node> Ꮡnode, AutoGenerateOptions options) {
    ref var node = ref Ꮡnode.DerefOrNull();

    ref var id = ref heap<AutoGenerateId>((AutoGenerateId)ᏑnextAutoGenerateId.Add(1), out var Ꮡid);

    if (len(text) == 0) {
        switch (ᐧ) {
        case {} when Ꮡnode == nil: {
            text = fmt.Sprintf("(auto@%d)"u8, id);
            break;
        }
        case {} when ast.IsMemberName(Ꮡnode): {
            text = node.Text();
            break;
        }
        default: {
            text = fmt.Sprintf("(generated@%v)"u8, ast.GetNodeId(f.emitContext.getNodeForGeneratedNameWorker(Ꮡnode, id)));
            break;
        }}

        text = FormatGeneratedName(false, options.Prefix, text, options.Suffix);
    }

    var name = f.ΔNodeFactory.NewIdentifier(text);
    var autoGenerate = Ꮡ(new AutoGenerateInfo(
        Id: id,
        Flags: (GeneratedIdentifierFlags)(kind | ((GeneratedIdentifierFlags)(options.Flags & ~GeneratedIdentifierFlagsKindMask))),
        Prefix: options.Prefix,
        Suffix: options.Suffix,
        Node: Ꮡnode
    ));
    if (f.emitContext.autoGenerate == nil) {
        f.emitContext.autoGenerate = new map<ж<astꓸMemberName>, ж<AutoGenerateInfo>>();
    }
    f.emitContext.autoGenerate[name] = autoGenerate;
    return name;
}

internal static ж<astꓸIdentifierNode> NewTempVariable⁔(/*this*/ ref NodeFactory f) {
    return f.NewTempVariableEx(new AutoGenerateOptions());
}

internal static ж<astꓸIdentifierNode> NewTempVariableEx⁔(/*this*/ ref NodeFactory f, AutoGenerateOptions options) {
    return f.newGeneratedIdentifier(GeneratedIdentifierFlagsAuto, "", nil, options);
}

internal static ж<astꓸIdentifierNode> NewLoopVariable⁔(/*this*/ ref NodeFactory f) {
    return f.NewLoopVariableEx(new AutoGenerateOptions());
}

internal static ж<astꓸIdentifierNode> NewLoopVariableEx⁔(/*this*/ ref NodeFactory f, AutoGenerateOptions options) {
    return f.newGeneratedIdentifier(GeneratedIdentifierFlagsLoop, "", nil, options);
}

internal static ж<astꓸIdentifierNode> NewUniqueName⁔(/*this*/ ref NodeFactory f, @string text) {
    return f.NewUniqueNameEx(text, new AutoGenerateOptions());
}

internal static ж<astꓸIdentifierNode> NewUniqueNameEx⁔(/*this*/ ref NodeFactory f, @string text, AutoGenerateOptions options) {
    return f.newGeneratedIdentifier(GeneratedIdentifierFlagsUnique, text, nil, options);
}

internal static ж<astꓸIdentifierNode> NewGeneratedNameForNode⁔(/*this*/ ref NodeFactory f, ж<ast.Node> node) {
    return f.NewGeneratedNameForNodeEx(node, new AutoGenerateOptions());
}

internal static ж<astꓸIdentifierNode> NewGeneratedNameForNodeEx⁔(/*this*/ ref NodeFactory f, ж<ast.Node> node, AutoGenerateOptions options) {
    if (len(options.Prefix) > 0 || len(options.Suffix) > 0) {
        options.Flags |= (GeneratedIdentifierFlags)(GeneratedIdentifierFlagsOptimistic);
    }

    return f.newGeneratedIdentifier(GeneratedIdentifierFlagsNode, "", node, options);
}

internal static ж<astꓸPrivateIdentifierNode> newGeneratedPrivateIdentifier⁔(/*this*/ ref NodeFactory f, GeneratedIdentifierFlags kind, @string text, ж<ast.Node> Ꮡnode, AutoGenerateOptions options) {
    ref var node = ref Ꮡnode.DerefOrNull();

    ref var id = ref heap<AutoGenerateId>((AutoGenerateId)ᏑnextAutoGenerateId.Add(1), out var Ꮡid);

    if (len(text) == 0) {
        switch (ᐧ) {
        case {} when Ꮡnode == nil: {
            text = fmt.Sprintf("(auto@%d)"u8, id);
            break;
        }
        case {} when ast.IsMemberName(Ꮡnode): {
            text = node.Text();
            break;
        }
        default: {
            text = fmt.Sprintf("(generated@%v)"u8, ast.GetNodeId(f.emitContext.getNodeForGeneratedNameWorker(Ꮡnode, id)));
            break;
        }}

        text = FormatGeneratedName(true, options.Prefix, text, options.Suffix);
    } else if (!strings.HasPrefix(text, "#")) {
        throw panic("First character of private identifier must be #: " + text);
    }

    var name = f.ΔNodeFactory.NewPrivateIdentifier(text);
    var autoGenerate = Ꮡ(new AutoGenerateInfo(
        Id: id,
        Flags: (GeneratedIdentifierFlags)(kind | ((GeneratedIdentifierFlags)(options.Flags & ~(nint)GeneratedIdentifierFlagsKindMask))),
        Prefix: options.Prefix,
        Suffix: options.Suffix,
        Node: Ꮡnode
    ));
    if (f.emitContext.autoGenerate == nil) {
        f.emitContext.autoGenerate = new map<ж<astꓸMemberName>, ж<AutoGenerateInfo>>();
    }
    f.emitContext.autoGenerate[name] = autoGenerate;
    return name;
}

internal static ж<astꓸPrivateIdentifierNode> NewUniquePrivateName⁔(/*this*/ ref NodeFactory f, @string text) {
    return f.NewUniquePrivateNameEx(text, new AutoGenerateOptions());
}

internal static ж<astꓸPrivateIdentifierNode> NewUniquePrivateNameEx⁔(/*this*/ ref NodeFactory f, @string text, AutoGenerateOptions options) {
    return f.newGeneratedPrivateIdentifier(GeneratedIdentifierFlagsUnique, text, nil, options);
}

internal static ж<astꓸPrivateIdentifierNode> NewGeneratedPrivateNameForNode⁔(/*this*/ ref NodeFactory f, ж<ast.Node> node) {
    return f.NewGeneratedPrivateNameForNodeEx(node, new AutoGenerateOptions());
}

internal static ж<astꓸPrivateIdentifierNode> NewGeneratedPrivateNameForNodeEx⁔(/*this*/ ref NodeFactory f, ж<ast.Node> node, AutoGenerateOptions options) {
    if (len(options.Prefix) > 0 || len(options.Suffix) > 0) {
        options.Flags |= (GeneratedIdentifierFlags)(GeneratedIdentifierFlagsOptimistic);
    }

    return f.newGeneratedPrivateIdentifier(GeneratedIdentifierFlagsNode, "", node, options);
}

internal static ж<ast.Node> NewStringLiteralFromNode⁔(/*this*/ ref NodeFactory f, ж<ast.Node> ᏑtextSourceNode) {
    ref var textSourceNode = ref ᏑtextSourceNode.DerefOrNull();

    @string text = default;
    switch (textSourceNode.Kind) {
    case var ᴛ when ᴛ == ast.KindIdentifier || ᴛ == ast.KindPrivateIdentifier || ᴛ == ast.KindJsxNamespacedName || ᴛ == ast.KindStringLiteral || ᴛ == ast.KindNumericLiteral || ᴛ == ast.KindBigIntLiteral || ᴛ == ast.KindNoSubstitutionTemplateLiteral || ᴛ == ast.KindTemplateHead || ᴛ == ast.KindTemplateMiddle || ᴛ == ast.KindTemplateTail || ᴛ == ast.KindRegularExpressionLiteral: {
        text = textSourceNode.Text();
        break;
    }}

    var node = f.ΔNodeFactory.NewStringLiteral(text, ast.TokenFlagsNone);
    if (f.emitContext.textSource == nil) {
        f.emitContext.textSource = new map<ж<astꓸStringLiteralNode>, ж<ast.Node>>();
    }
    f.emitContext.textSource[node] = ᏑtextSourceNode;
    return node;
}

internal static ж<astꓸExpression> NewThisExpression⁔(/*this*/ ref NodeFactory f) {
    return f.ΔNodeFactory.NewKeywordExpression(ast.KindThisKeyword);
}

internal static ж<astꓸExpression> NewTrueExpression⁔(/*this*/ ref NodeFactory f) {
    return f.ΔNodeFactory.NewKeywordExpression(ast.KindTrueKeyword);
}

internal static ж<astꓸExpression> NewFalseExpression⁔(/*this*/ ref NodeFactory f) {
    return f.ΔNodeFactory.NewKeywordExpression(ast.KindFalseKeyword);
}

internal static ж<astꓸExpression> NewCommaExpression⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> left, ж<astꓸExpression> right) {
    var evalᴛ1 = f.ΔNodeFactory.NewToken(ast.KindCommaToken);
    return f.ΔNodeFactory.NewBinaryExpression(nil, left, nil, evalᴛ1, right);
}

internal static ж<astꓸExpression> NewAssignmentExpression⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> left, ж<astꓸExpression> right) {
    var evalᴛ1 = f.ΔNodeFactory.NewToken(ast.KindEqualsToken);
    return f.ΔNodeFactory.NewBinaryExpression(nil, left, nil, evalᴛ1, right);
}

internal static ж<astꓸExpression> NewLogicalORExpression⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> left, ж<astꓸExpression> right) {
    var evalᴛ1 = f.ΔNodeFactory.NewToken(ast.KindBarBarToken);
    return f.ΔNodeFactory.NewBinaryExpression(nil, left, nil, evalᴛ1, right);
}

internal static ж<astꓸExpression> NewLogicalANDExpression⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> left, ж<astꓸExpression> right) {
    var evalᴛ1 = f.ΔNodeFactory.NewToken(ast.KindAmpersandAmpersandToken);
    return f.ΔNodeFactory.NewBinaryExpression(nil, left, nil, evalᴛ1, right);
}

internal static ж<astꓸExpression> NewStrictEqualityExpression⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> left, ж<astꓸExpression> right) {
    var evalᴛ1 = f.ΔNodeFactory.NewToken(ast.KindEqualsEqualsEqualsToken);
    return f.ΔNodeFactory.NewBinaryExpression(nil, left, nil, evalᴛ1, right);
}

internal static ж<astꓸExpression> NewStrictInequalityExpression⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> left, ж<astꓸExpression> right) {
    var evalᴛ1 = f.ΔNodeFactory.NewToken(ast.KindExclamationEqualsEqualsToken);
    return f.ΔNodeFactory.NewBinaryExpression(nil, left, nil, evalᴛ1, right);
}

internal static ж<astꓸExpression> NewVoidZeroExpression⁔(/*this*/ ref NodeFactory f) {
    var evalᴛ1 = f.ΔNodeFactory.NewNumericLiteral("0", ast.TokenFlagsNone);
    return f.ΔNodeFactory.NewVoidExpression(evalᴛ1);
}

internal static slice<ж<astꓸExpression>> flattenCommaElement(ж<astꓸExpression> Ꮡnode, slice<ж<astꓸExpression>> expressions) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsBinaryExpression(Ꮡnode) && ast.NodeIsSynthesized(Ꮡnode) && node.AsBinaryExpression().OperatorToken.Kind == ast.KindCommaToken) {
        expressions = flattenCommaElement(node.AsBinaryExpression().Left, expressions);
        expressions = flattenCommaElement(node.AsBinaryExpression().Right, expressions);
    } else {
        expressions = append(expressions, Ꮡnode);
    }
    return expressions;
}

internal static slice<ж<astꓸExpression>> flattenCommaElements(slice<ж<astꓸExpression>> expressions) {
    slice<ж<astꓸExpression>> result = default;
    foreach (var (_, expression) in range(expressions)) {
        result = flattenCommaElement(expression, result);
    }
    return result;
}

internal static ж<astꓸExpression> InlineExpressions⁔(/*this*/ ref NodeFactory f, slice<ж<astꓸExpression>> expressions) {
    if (len(expressions) == 0) {
        return default;
    }
    if (len(expressions) == 1) {
        return expressions[0];
    }
    expressions = flattenCommaElements(expressions);
    var expression = expressions[0];
    foreach (var (_, next) in range(expressions[1..])) {
        expression = f.NewCommaExpression(expression, next);
    }
    return expression;
}

internal static ж<astꓸExpression> CreateExpressionFromEntityName⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsQualifiedName(Ꮡnode)) {
        var left = Ꮡf.CreateExpressionFromEntityName(node.AsQualifiedName().Left);
        var evalᴛ1 = node.AsQualifiedName();
        var evalᴛ2 = Ꮡf.of(NodeFactory.ᏑΔNodeFactory).AsNodeFactory();
        var right = evalᴛ1.Right.Clone(new ast.NodeFactoryжNodeFactoryCoercible(evalᴛ2));
        right.Loc = node.AsQualifiedName().Right.Loc;
        right.Parent = node.AsQualifiedName().Right.Parent;
        var propAccess = Ꮡf.of(NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(left, nil, right, ast.NodeFlagsNone);
        propAccess.Loc = node.Loc;
        return propAccess;
    }
    var res = node.Clone(new ast.NodeFactoryжNodeFactoryCoercible(Ꮡf.of(NodeFactory.ᏑΔNodeFactory).AsNodeFactory()));
    res.Loc = node.Loc;
    res.Parent = node.Parent;
    return res;
}

internal static ж<ast.Node> RestoreEnclosingLabel⁔(/*this*/ ref NodeFactory f, ж<ast.Node> node, ж<ast.LabeledStatement> ᏑoutermostLabeledStatement) {
    ref var outermostLabeledStatement = ref ᏑoutermostLabeledStatement.DerefOrNull();

    if (ᏑoutermostLabeledStatement == nil) {
        return node;
    }
    var innerLabel = node;
    if (ast.IsLabeledStatement(outermostLabeledStatement.Statement)) {
        innerLabel = f.RestoreEnclosingLabel(node, outermostLabeledStatement.Statement.AsLabeledStatement());
    }
    return f.ΔNodeFactory.UpdateLabeledStatement(
        ᏑoutermostLabeledStatement,
        outermostLabeledStatement.Label,
        innerLabel);
}

internal static ж<ast.Node> CreateForOfBindingStatement⁔(/*this*/ ref NodeFactory f, ж<ast.Node> Ꮡnode, ж<ast.Node> boundValue) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (ast.IsVariableDeclarationList(Ꮡnode)) {
        var firstDeclaration = node.AsVariableDeclarationList().Declarations.Nodes[0];
        var evalᴛ1 = firstDeclaration.AsVariableDeclaration();
        var evalᴛ2 = firstDeclaration.Name();
        var updatedDeclaration = f.ΔNodeFactory.UpdateVariableDeclaration(
            evalᴛ1,
            evalᴛ2,
            nil,
            nil,
            boundValue);
        var evalᴛ3 = node.AsVariableDeclarationList();
        var evalᴛ4 = f.ΔNodeFactory.NewNodeList([updatedDeclaration]);
        var evalᴛ5 = node.AsVariableDeclarationList();
        var evalᴛ6 = f.ΔNodeFactory.UpdateVariableDeclarationList(
            evalᴛ3,
            evalᴛ4,
            evalᴛ5.Flags);
        var statementΔ1 = f.ΔNodeFactory.NewVariableStatement(
            nil,
            evalᴛ6);
        statementΔ1.Loc = node.Loc;
        return statementΔ1;
    }
    var updatedExpression = f.NewAssignmentExpression(Ꮡnode, boundValue);
    updatedExpression.Loc = node.Loc;
    var statement = f.ΔNodeFactory.NewExpressionStatement(updatedExpression);
    statement.Loc = node.Loc;
    return statement;
}

internal static ж<ast.Node> NewTypeCheck⁔(/*this*/ ref NodeFactory f, ж<ast.Node> value, @string tag) {
    if (tag == "null"u8) {
        return f.NewStrictEqualityExpression(value, f.ΔNodeFactory.NewKeywordExpression(ast.KindNullKeyword));
    } else if (tag == "undefined"u8) {
        return f.NewStrictEqualityExpression(value, f.NewVoidZeroExpression());
    } else {
        return f.NewStrictEqualityExpression(f.ΔNodeFactory.NewTypeOfExpression(value), f.ΔNodeFactory.NewStringLiteral(tag, ast.TokenFlagsNone));
    }
}

internal static ж<ast.Node> NewMethodCall⁔(/*this*/ ref NodeFactory f, ж<ast.Node> Ꮡobject, ж<ast.Node> methodName, slice<ж<ast.Node>> argumentsList) {
    ref var @object = ref Ꮡobject.DerefOrNull();

    if (ast.IsCallExpression(Ꮡobject) && ((ast.NodeFlags)(@object.Flags & ast.NodeFlagsOptionalChain) != 0)) {
        var evalᴛ1 = f.ΔNodeFactory.NewPropertyAccessExpression(Ꮡobject, nil, methodName, ast.NodeFlagsNone);
        var evalᴛ2 = f.ΔNodeFactory.NewNodeList(argumentsList);
        return f.ΔNodeFactory.NewCallExpression(
            evalᴛ1,
            nil,
            nil,
            evalᴛ2,
            ast.NodeFlagsOptionalChain);
    }
    var evalᴛ3 = f.ΔNodeFactory.NewPropertyAccessExpression(Ꮡobject, nil, methodName, ast.NodeFlagsNone);
    var evalᴛ4 = f.ΔNodeFactory.NewNodeList(argumentsList);
    return f.ΔNodeFactory.NewCallExpression(
        evalᴛ3,
        nil,
        nil,
        evalᴛ4,
        ast.NodeFlagsNone);
}

internal static ж<ast.Node> NewGlobalMethodCall⁔(/*this*/ ref NodeFactory f, @string globalObjectName, @string methodName, slice<ж<ast.Node>> argumentsList) {
    return f.NewMethodCall(f.ΔNodeFactory.NewIdentifier(globalObjectName), f.ΔNodeFactory.NewIdentifier(methodName), argumentsList);
}

internal static ж<ast.Node> NewFunctionCallCall⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> target, ж<astꓸExpression> thisArg, slice<ж<ast.Node>> argumentsList) {
    if (thisArg == nil) {
        throw panic("Attempted to construct function call call without this argument expression");
    }
    var args = appendꓸꓸꓸ(slice<ж<astꓸExpression>>([thisArg]), argumentsList);
    return f.NewMethodCall(target, f.ΔNodeFactory.NewIdentifier("call"), args);
}

internal static ж<ast.Node> NewArraySliceCall⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> Δarray, nint start) {
    slice<ж<ast.Node>> args = default;
    if (start != 0) {
        var evalᴛ1 = strconv.Itoa(start);
        args = append(args, f.ΔNodeFactory.NewNumericLiteral(evalᴛ1, ast.TokenFlagsNone));
    }
    return f.NewMethodCall(Δarray, f.ΔNodeFactory.NewIdentifier("slice"), args);
}

internal static bool isIgnorableParen⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> node) {
    return ast.IsParenthesizedExpression(node) && ast.NodeIsSynthesized(node) && ast.RangeIsSynthesized(f.emitContext.SourceMapRange(node)) && ast.RangeIsSynthesized(f.emitContext.CommentRange(node));
}

internal static ж<astꓸExpression> updateOuterExpression⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> ᏑouterExpression, ж<astꓸExpression> expression) {
    ref var outerExpression = ref ᏑouterExpression.DerefOrNull();

    switch (outerExpression.Kind) {
    case var ᴛ when ᴛ == ast.KindParenthesizedExpression: {
        var evalᴛ1 = outerExpression.AsParenthesizedExpression();
        return f.ΔNodeFactory.UpdateParenthesizedExpression(evalᴛ1, expression);
    }
    case var ᴛ when ᴛ == ast.KindTypeAssertionExpression: {
        var evalᴛ2 = outerExpression.AsTypeAssertion();
        var evalᴛ3 = outerExpression.Type();
        return f.ΔNodeFactory.UpdateTypeAssertion(evalᴛ2, evalᴛ3, expression);
    }
    case var ᴛ when ᴛ == ast.KindAsExpression: {
        var evalᴛ4 = outerExpression.AsAsExpression();
        var evalᴛ5 = outerExpression.Type();
        return f.ΔNodeFactory.UpdateAsExpression(evalᴛ4, expression, evalᴛ5);
    }
    case var ᴛ when ᴛ == ast.KindSatisfiesExpression: {
        var evalᴛ6 = outerExpression.AsSatisfiesExpression();
        var evalᴛ7 = outerExpression.Type();
        return f.ΔNodeFactory.UpdateSatisfiesExpression(evalᴛ6, expression, evalᴛ7);
    }
    case var ᴛ when ᴛ == ast.KindNonNullExpression: {
        var evalᴛ8 = outerExpression.AsNonNullExpression();
        return f.ΔNodeFactory.UpdateNonNullExpression(evalᴛ8, expression, outerExpression.Flags);
    }
    case var ᴛ when ᴛ == ast.KindExpressionWithTypeArguments: {
        var evalᴛ9 = outerExpression.AsExpressionWithTypeArguments();
        var evalᴛ10 = outerExpression.TypeArgumentList();
        return f.ΔNodeFactory.UpdateExpressionWithTypeArguments(evalᴛ9, expression, evalᴛ10);
    }
    case var ᴛ when ᴛ == ast.KindPartiallyEmittedExpression: {
        var evalᴛ11 = outerExpression.AsPartiallyEmittedExpression();
        return f.ΔNodeFactory.UpdatePartiallyEmittedExpression(evalᴛ11, expression);
    }
    default: {
        throw panic(fmt.Sprintf("Unexpected outer expression kind: %s"u8, outerExpression.Kind));
        break;
    }}

}

internal static ж<astꓸExpression> RestoreOuterExpressions⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> ᏑouterExpression, ж<astꓸExpression> innerExpression, ast.OuterExpressionKinds kinds) {
    ref var outerExpression = ref ᏑouterExpression.DerefOrNull();

    if (ᏑouterExpression != nil && ast.IsOuterExpression(ᏑouterExpression, kinds) && !f.isIgnorableParen(ᏑouterExpression)) {
        return f.updateOuterExpression(
            ᏑouterExpression,
            f.RestoreOuterExpressions(outerExpression.Expression(), innerExpression, ast.OEKAll));
    }
    return innerExpression;
}

internal static slice<ж<astꓸStatement>> EnsureUseStrict⁔(/*this*/ ref NodeFactory f, slice<ж<astꓸStatement>> statements) {
    foreach (var (_, statement) in range(statements)) {
        if (ast.IsPrologueDirective(statement) && statement.Expression().Text() == "use strict"u8) {
            return statements;
        } else {
            break;
        }
    }
    var evalᴛ1 = f.ΔNodeFactory.NewStringLiteral("use strict", ast.TokenFlagsNone);
    var useStrictPrologue = f.ΔNodeFactory.NewExpressionStatement(evalᴛ1);
    statements = appendꓸꓸꓸ(slice<ж<astꓸStatement>>([useStrictPrologue]), statements);
    return statements;
}

internal static (slice<ж<astꓸStatement>> prologue, slice<ж<astꓸStatement>> rest) SplitStandardPrologue⁔(/*this*/ ref NodeFactory f, slice<ж<astꓸStatement>> source) {
    foreach (var (i, statement) in range(source)) {
        if (!ast.IsPrologueDirective(statement)) {
            return (source.slice(0, i), source.slice(i));
        }
    }
    return (source, default);
}

internal static (slice<ж<astꓸStatement>> prologue, slice<ж<astꓸStatement>> rest) SplitCustomPrologue⁔(/*this*/ ref NodeFactory f, slice<ж<astꓸStatement>> source) {
    foreach (var (i, statement) in range(source)) {
        if (ast.IsPrologueDirective(statement) || (EmitFlags)(f.emitContext.EmitFlags(statement) & EFCustomPrologue) == 0) {
            return (source.slice(0, i), source.slice(i));
        }
    }
    return (default, source);
}

partial struct NameOptions {
    public bool AllowComments;
    public bool AllowSourceMaps;
}

partial struct AssignedNameOptions {
    public bool AllowComments;
    public bool AllowSourceMaps;
    public bool IgnoreAssignedName;
}

internal static ж<astꓸIdentifierNode> getName⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸDeclaration> node, EmitFlags emitFlags, AssignedNameOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    ж<astꓸIdentifierNode> nodeName = default;
    if (node != nil) {
        if (opts.IgnoreAssignedName) {
            nodeName = ast.GetNonAssignedNameOfDeclaration(node);
        } else {
            nodeName = ast.GetNameOfDeclaration(node);
        }
    }

    if (nodeName != nil) {
        var name = nodeName.Clone(new NodeFactoryжNodeFactoryCoercible(Ꮡf));
        if (!opts.AllowComments) {
            emitFlags |= (EmitFlags)(EFNoComments);
        }
        if (!opts.AllowSourceMaps) {
            emitFlags |= (EmitFlags)(EFNoSourceMap);
        }
        f.emitContext.AddEmitFlags(name, emitFlags);
        return name;
    }

    return f.NewGeneratedNameForNode(node);
}

internal static ж<astꓸIdentifierNode> GetLocalName⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸDeclaration> node) {
    return Ꮡf.GetLocalNameEx(node, new AssignedNameOptions());
}

internal static ж<astꓸIdentifierNode> GetLocalNameEx⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸDeclaration> node, AssignedNameOptions opts) {
    return Ꮡf.getName(node, EFLocalName, opts);
}

internal static ж<astꓸIdentifierNode> GetExportName⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸDeclaration> node) {
    return Ꮡf.GetExportNameEx(node, new AssignedNameOptions());
}

internal static ж<astꓸIdentifierNode> GetExportNameEx⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸDeclaration> node, AssignedNameOptions opts) {
    return Ꮡf.getName(node, EFExportName, opts);
}

internal static ж<astꓸIdentifierNode> GetDeclarationName⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸDeclaration> node) {
    return Ꮡf.GetDeclarationNameEx(node, new NameOptions());
}

internal static ж<astꓸIdentifierNode> GetDeclarationNameEx⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸDeclaration> node, NameOptions opts) {
    return Ꮡf.getName(node, EFNone, new AssignedNameOptions(AllowComments: opts.AllowComments, AllowSourceMaps: opts.AllowSourceMaps));
}

internal static ж<astꓸIdentifierNode> GetNamespaceMemberName⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸIdentifierNode> ns, ж<astꓸIdentifierNode> Ꮡname, NameOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var name = ref Ꮡname.DerefOrNull();

    if (!f.emitContext.HasAutoGenerateInfo(Ꮡname)) {
        Ꮡname = name.Clone(new NodeFactoryжNodeFactoryCoercible(Ꮡf)); name = ref Ꮡname.DerefOrNull();
    }
    var qualifiedName = Ꮡf.of(NodeFactory.ᏑΔNodeFactory).NewPropertyAccessExpression(ns, nil, Ꮡname, ast.NodeFlagsNone);
    f.emitContext.AssignCommentAndSourceMapRanges(qualifiedName, Ꮡname);
    if (!opts.AllowComments) {
        f.emitContext.AddEmitFlags(qualifiedName, EFNoComments);
    }
    if (!opts.AllowSourceMaps) {
        f.emitContext.AddEmitFlags(qualifiedName, EFNoSourceMap);
    }
    return qualifiedName;
}

internal static ж<ast.Node> GetExternalModuleOrNamespaceExportName⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<astꓸIdentifierNode> ns, ж<astꓸDeclaration> node, bool allowComments, bool allowSourceMaps) {
    if (ns != nil && ast.HasSyntacticModifier(node, ast.ModifierFlagsExport)) {
        var nameOpts = new NameOptions(AllowComments: allowComments, AllowSourceMaps: allowSourceMaps);
        return Ꮡf.GetNamespaceMemberName(ns, Ꮡf.GetDeclarationNameEx(node, nameOpts), nameOpts);
    }
    return Ꮡf.GetExportNameEx(node, new AssignedNameOptions(AllowComments: allowComments, AllowSourceMaps: allowSourceMaps));
}

internal static ж<astꓸIdentifierNode> NewUnscopedHelperName⁔(/*this*/ ref NodeFactory f, @string name) {
    var node = f.ΔNodeFactory.NewIdentifier(name);
    f.emitContext.SetEmitFlags(node, EFHelperName);
    return node;
}

internal static ж<astꓸExpression> NewDecorateHelper⁔(/*this*/ ref NodeFactory f, slice<ж<ast.Node>> decoratorExpressions, ж<ast.Node> target, ж<ast.Node> memberName, ж<ast.Node> descriptor) {
    f.emitContext.RequestEmitHelper(decorateHelper);

    slice<ж<ast.Node>> argumentsArray = default;
    argumentsArray = append(argumentsArray, f.ΔNodeFactory.NewArrayLiteralExpression(f.ΔNodeFactory.NewNodeList(decoratorExpressions), true));
    argumentsArray = append(argumentsArray, target);
    if (memberName != nil) {
        argumentsArray = append(argumentsArray, memberName);
        if (descriptor != nil) {
            argumentsArray = append(argumentsArray, descriptor);
        }
    }

    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__decorate"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(argumentsArray),
        ast.NodeFlagsNone);
}

internal static ж<ast.Node> NewMetadataHelper⁔(/*this*/ ref NodeFactory f, @string metadataKey, ж<ast.Node> metadataValue) {
    f.emitContext.RequestEmitHelper(metadataHelper);

    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__metadata"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(slice<ж<ast.Node>>([
            f.ΔNodeFactory.NewStringLiteral(metadataKey, ast.TokenFlagsNone),
            metadataValue
        ])),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewParamHelper⁔(/*this*/ ref NodeFactory f, ж<ast.Node> expression, nint parameterOffset, core.TextRange location) {
    f.emitContext.RequestEmitHelper(paramHelper);
    var helper = f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__param"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(slice<ж<astꓸExpression>>([f.ΔNodeFactory.NewNumericLiteral(strconv.Itoa(parameterOffset), ast.TokenFlagsNone), expression])),
        ast.NodeFlagsNone);
    helper.Loc = location;
    return helper;
}

internal static ж<astꓸExpression> NewAddDisposableResourceHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> envBinding, ж<astꓸExpression> value, bool async) {
    f.emitContext.RequestEmitHelper(addDisposableResourceHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__addDisposableResource"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(slice<ж<astꓸExpression>>([envBinding, value, f.ΔNodeFactory.NewKeywordExpression(core.IfElse(async, ast.KindTrueKeyword, ast.KindFalseKeyword))])),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewDisposeResourcesHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> envBinding) {
    f.emitContext.RequestEmitHelper(disposeResourcesHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__disposeResources"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([envBinding]),
        ast.NodeFlagsNone);
}

partial struct PrivateIdentifierKind /*@string*/;

public static readonly PrivateIdentifierKind PrivateIdentifierKindField = "f"u8;
public static readonly PrivateIdentifierKind PrivateIdentifierKindMethod = "m"u8;
public static readonly PrivateIdentifierKind PrivateIdentifierKindAccessor = "a"u8;
public static readonly PrivateIdentifierKind PrivateIdentifierKindUntransformed = "untransformed"u8;

internal static ж<astꓸExpression> NewClassPrivateFieldGetHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> receiver, ж<astꓸIdentifierNode> state, PrivateIdentifierKind kind, ж<astꓸIdentifierNode> fn) {
    f.emitContext.RequestEmitHelper(classPrivateFieldGetHelper);
    slice<ж<ast.Node>> args = default;
    if (fn == nil) {
        args = slice<ж<ast.Node>>([receiver, state, f.ΔNodeFactory.NewStringLiteral((@string)kind, ast.TokenFlagsNone)]);
    } else {
        args = slice<ж<ast.Node>>([receiver, state, f.ΔNodeFactory.NewStringLiteral((@string)kind, ast.TokenFlagsNone), fn]);
    }
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__classPrivateFieldGet"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(args),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewClassPrivateFieldSetHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> receiver, ж<astꓸIdentifierNode> state, ж<astꓸExpression> value, PrivateIdentifierKind kind, ж<astꓸIdentifierNode> fn) {
    f.emitContext.RequestEmitHelper(classPrivateFieldSetHelper);
    slice<ж<ast.Node>> args = default;
    if (fn == nil) {
        args = slice<ж<ast.Node>>([receiver, state, value, f.ΔNodeFactory.NewStringLiteral((@string)kind, ast.TokenFlagsNone)]);
    } else {
        args = slice<ж<ast.Node>>([receiver, state, value, f.ΔNodeFactory.NewStringLiteral((@string)kind, ast.TokenFlagsNone), fn]);
    }
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__classPrivateFieldSet"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(args),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewClassPrivateFieldInHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸIdentifierNode> state, ж<astꓸExpression> receiver) {
    f.emitContext.RequestEmitHelper(classPrivateFieldInHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__classPrivateFieldIn"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([state, receiver]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewObjectDefinePropertyCall⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> target, ж<astꓸExpression> name, ж<astꓸExpression> descriptor) {
    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("Object");
    var evalᴛ2 = f.ΔNodeFactory.NewIdentifier("defineProperty");
    var evalᴛ3 = f.ΔNodeFactory.NewPropertyAccessExpression(
        evalᴛ1,
        nil,
        evalᴛ2,
        ast.NodeFlagsNone);
    var evalᴛ4 = f.ΔNodeFactory.NewNodeList([target, name, descriptor]);
    return f.ΔNodeFactory.NewCallExpression(
        evalᴛ3,
        nil,
        nil,
        evalᴛ4,
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewReflectGetCall⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> target, ж<astꓸExpression> propertyKey, ж<astꓸExpression> receiver) {
    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("Reflect");
    var evalᴛ2 = f.ΔNodeFactory.NewIdentifier("get");
    var evalᴛ3 = f.ΔNodeFactory.NewPropertyAccessExpression(
        evalᴛ1,
        nil,
        evalᴛ2,
        ast.NodeFlagsNone);
    var evalᴛ4 = f.ΔNodeFactory.NewNodeList([target, propertyKey, receiver]);
    return f.ΔNodeFactory.NewCallExpression(
        evalᴛ3,
        nil,
        nil,
        evalᴛ4,
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewReflectSetCall⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> target, ж<astꓸExpression> propertyKey, ж<astꓸExpression> value, ж<astꓸExpression> receiver) {
    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("Reflect");
    var evalᴛ2 = f.ΔNodeFactory.NewIdentifier("set");
    var evalᴛ3 = f.ΔNodeFactory.NewPropertyAccessExpression(
        evalᴛ1,
        nil,
        evalᴛ2,
        ast.NodeFlagsNone);
    var evalᴛ4 = f.ΔNodeFactory.NewNodeList([target, propertyKey, value, receiver]);
    return f.ΔNodeFactory.NewCallExpression(
        evalᴛ3,
        nil,
        nil,
        evalᴛ4,
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewFunctionBindCall⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> target, ж<astꓸExpression> thisArg, slice<ж<ast.Node>> argumentsList) {
    var args = new slice<ж<ast.Node>>(0, 1 + len(argumentsList));
    args = append(args, thisArg);
    args = appendꓸꓸꓸ(args, argumentsList);
    return f.NewMethodCall(target, f.ΔNodeFactory.NewIdentifier("bind"), args);
}

internal static ж<astꓸExpression> NewImmediatelyInvokedArrowFunction⁔(/*this*/ ref NodeFactory f, slice<ж<astꓸStatement>> statements) {
    var evalᴛ1 = f.ΔNodeFactory.NewNodeList([]);
    var evalᴛ2 = f.ΔNodeFactory.NewToken(ast.KindEqualsGreaterThanToken);
    var evalᴛ3 = f.ΔNodeFactory.NewNodeList(statements);
    var evalᴛ4 = f.ΔNodeFactory.NewBlock(evalᴛ3, true);
    var arrow = f.ΔNodeFactory.NewArrowFunction(
        nil,
        nil,
        evalᴛ1,
        nil,
        nil,
        evalᴛ2,
        evalᴛ4);
    var evalᴛ5 = f.ΔNodeFactory.NewParenthesizedExpression(arrow);
    var evalᴛ6 = f.ΔNodeFactory.NewNodeList([]);
    return f.ΔNodeFactory.NewCallExpression(
        evalᴛ5,
        nil,
        nil,
        evalᴛ6,
        ast.NodeFlagsNone);
}

internal static ж<astꓸStatement> NewExportDefault⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> expression) {
    return f.ΔNodeFactory.NewExportAssignment(nil, false, nil, expression);
}

internal static ж<astꓸStatement> NewExternalModuleExport⁔(/*this*/ ref NodeFactory f, ж<astꓸIdentifierNode> name) {
    var specifier = f.ΔNodeFactory.NewExportSpecifier(false, nil, name);
    var evalᴛ1 = f.ΔNodeFactory.NewNodeList([specifier]);
    var namedExports = f.ΔNodeFactory.NewNamedExports(evalᴛ1);
    return f.ΔNodeFactory.NewExportDeclaration(nil, false, namedExports, nil, nil);
}

internal static ж<astꓸExpression> NewAssignHelper⁔(/*this*/ ref NodeFactory f, slice<ж<astꓸExpression>> attributesSegments, core.ScriptTarget scriptTarget) {
    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("Object");
    var evalᴛ2 = f.ΔNodeFactory.NewIdentifier("assign");
    var evalᴛ3 = f.ΔNodeFactory.NewPropertyAccessExpression(evalᴛ1, nil, evalᴛ2, ast.NodeFlagsNone);
    var evalᴛ4 = f.ΔNodeFactory.NewNodeList(attributesSegments);
    return f.ΔNodeFactory.NewCallExpression(evalᴛ3, nil, nil, evalᴛ4, ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewRestHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> value, slice<ж<ast.Node>> elements, slice<ж<ast.Node>> computedTempVariables, core.TextRange location) {
    f.emitContext.RequestEmitHelper(restHelper);
    slice<ж<ast.Node>> propertyNames = default;
    nint computedTempVariableOffset = 0;
    foreach (var (i, element) in range(elements)) {
        if (i == len(elements) - 1) {
            break;
        }
        var propertyName = ast.TryGetPropertyNameOfBindingOrAssignmentElement(element);
        if (propertyName != nil) {
            if (ast.IsComputedPropertyName(propertyName)) {
                debug.Assert(computedTempVariables != nil, "Encountered computed property name but 'computedTempVariables' argument was not provided.");
                var temp = computedTempVariables[computedTempVariableOffset];
                computedTempVariableOffset++;
                propertyNames = append(propertyNames, f.ΔNodeFactory.NewConditionalExpression(
                    f.NewTypeCheck(temp, "symbol"),
                    f.ΔNodeFactory.NewToken(ast.KindQuestionToken),
                    temp,
                    f.ΔNodeFactory.NewToken(ast.KindColonToken),
                    f.ΔNodeFactory.NewBinaryExpression(nil, temp, nil, f.ΔNodeFactory.NewToken(ast.KindPlusToken), f.ΔNodeFactory.NewStringLiteral("", ast.TokenFlagsNone))));
            } else {
                propertyNames = append(propertyNames, f.NewStringLiteralFromNode(propertyName));
            }
        }
    }
    var propNames = f.ΔNodeFactory.NewArrayLiteralExpression(f.ΔNodeFactory.NewNodeList(propertyNames), false);
    propNames.Loc = location;
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__rest"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([
            value,
            propNames
        ]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewAwaitHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> expression) {
    f.emitContext.RequestEmitHelper(awaitHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__await"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([expression]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewAsyncGeneratorHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> generatorFunc, bool hasLexicalThis) {
    f.emitContext.RequestEmitHelper(awaitHelper);
    f.emitContext.RequestEmitHelper(asyncGeneratorHelper);

    f.emitContext.AddEmitFlags(generatorFunc, (EmitFlags)(EFAsyncFunctionBody | EFReuseTempVariableScope));

    ж<astꓸExpression> thisArg = default;
    if (hasLexicalThis) {
        thisArg = f.ΔNodeFactory.NewKeywordExpression(ast.KindThisKeyword);
    } else {
        thisArg = f.NewVoidZeroExpression();
    }

    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__asyncGenerator"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(slice<ж<astꓸExpression>>([
            thisArg,
            f.ΔNodeFactory.NewIdentifier("arguments"),
            generatorFunc
        ])),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewAsyncDelegatorHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> expression) {
    f.emitContext.RequestEmitHelper(awaitHelper);
    f.emitContext.RequestEmitHelper(asyncDelegatorHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__asyncDelegator"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([expression]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewAsyncValuesHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> expression) {
    f.emitContext.RequestEmitHelper(asyncValuesHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__asyncValues"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([expression]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewAwaiterHelper⁔(/*this*/ ref NodeFactory f, bool hasLexicalThis, ж<astꓸExpression> argumentsExpression, ж<ast.NodeList> parameters, ж<astꓸBlockNode> body) {
    f.emitContext.RequestEmitHelper(awaiterHelper);

    ж<ast.NodeList> @params = default;
    if (parameters != nil) {
        @params = parameters;
    } else {
        @params = f.ΔNodeFactory.NewNodeList([]);
    }

    var generatorFunc = f.ΔNodeFactory.NewFunctionExpression(
        nil,
        f.ΔNodeFactory.NewToken(ast.KindAsteriskToken),
        nil,
        nil,
        @params,
        nil,
        nil,
        body);

    f.emitContext.AddEmitFlags(generatorFunc, (EmitFlags)(EFAsyncFunctionBody | EFReuseTempVariableScope));

    ж<astꓸExpression> thisArg = default;
    if (hasLexicalThis) {
        thisArg = f.ΔNodeFactory.NewKeywordExpression(ast.KindThisKeyword);
    } else {
        thisArg = f.NewVoidZeroExpression();
    }

    ж<astꓸExpression> argsArg = default;
    if (argumentsExpression != nil) {
        argsArg = argumentsExpression;
    } else {
        argsArg = f.NewVoidZeroExpression();
    }

    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__awaiter"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(slice<ж<astꓸExpression>>([
            thisArg,
            argsArg,
            f.NewVoidZeroExpression(),
            generatorFunc
        ])),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewESDecorateClassContextObject⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> nameExpr, ж<astꓸIdentifierNode> metadata) {
    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("kind");
    var evalᴛ2 = f.ΔNodeFactory.NewStringLiteral("class", 0);
    var evalᴛ3 = f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ1, nil, nil, evalᴛ2);
    var evalᴛ4 = f.ΔNodeFactory.NewIdentifier("name");
    var evalᴛ5 = f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ4, nil, nil, nameExpr);
    var evalᴛ6 = f.ΔNodeFactory.NewIdentifier("metadata");
    var props = slice<ж<ast.Node>>([
        evalᴛ3,
        evalᴛ5,
        f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ6, nil, nil, metadata)
    ]);
    var evalᴛ7 = f.ΔNodeFactory.NewNodeList(props);
    return f.ΔNodeFactory.NewObjectLiteralExpression(evalᴛ7, false);
}

internal static ж<ast.Node> NewESDecorateClassElementAccessGetMethod⁔(/*this*/ ref NodeFactory f, bool nameComputed, ж<astꓸExpression> nameExpr) {
    ж<astꓸExpression> accessor = default;
    if (nameComputed) {
        var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("obj");
        accessor = f.ΔNodeFactory.NewElementAccessExpression(evalᴛ1, nil, nameExpr, ast.NodeFlagsNone);
    } else {
        var evalᴛ2 = f.ΔNodeFactory.NewIdentifier("obj");
        accessor = f.ΔNodeFactory.NewPropertyAccessExpression(evalᴛ2, nil, nameExpr, ast.NodeFlagsNone);
    }

    var evalᴛ3 = f.ΔNodeFactory.NewIdentifier("obj");
    var objParam = f.ΔNodeFactory.NewParameterDeclaration(nil, nil, evalᴛ3, nil, nil, nil);

    var evalᴛ4 = f.ΔNodeFactory.NewNodeList([objParam]);
    var evalᴛ5 = f.ΔNodeFactory.NewToken(ast.KindEqualsGreaterThanToken);
    var arrow = f.ΔNodeFactory.NewArrowFunction(
        nil, nil,
        evalᴛ4,
        nil, nil,
        evalᴛ5,
        accessor);

    var evalᴛ6 = f.ΔNodeFactory.NewIdentifier("get");
    return f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ6, nil, nil, arrow);
}

internal static ж<ast.Node> NewESDecorateClassElementAccessSetMethod⁔(/*this*/ ref NodeFactory f, bool nameComputed, ж<astꓸExpression> nameExpr) {
    ж<astꓸExpression> accessor = default;
    if (nameComputed) {
        var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("obj");
        accessor = f.ΔNodeFactory.NewElementAccessExpression(evalᴛ1, nil, nameExpr, ast.NodeFlagsNone);
    } else {
        var evalᴛ2 = f.ΔNodeFactory.NewIdentifier("obj");
        accessor = f.ΔNodeFactory.NewPropertyAccessExpression(evalᴛ2, nil, nameExpr, ast.NodeFlagsNone);
    }

    var assignment = f.NewAssignmentExpression(accessor, f.ΔNodeFactory.NewIdentifier("value"));
    var stmt = f.ΔNodeFactory.NewExpressionStatement(assignment);
    var evalᴛ3 = f.ΔNodeFactory.NewNodeList([stmt]);
    var body = f.ΔNodeFactory.NewBlock(evalᴛ3, false);

    var evalᴛ4 = f.ΔNodeFactory.NewIdentifier("obj");
    var objParam = f.ΔNodeFactory.NewParameterDeclaration(nil, nil, evalᴛ4, nil, nil, nil);
    var evalᴛ5 = f.ΔNodeFactory.NewIdentifier("value");
    var valueParam = f.ΔNodeFactory.NewParameterDeclaration(nil, nil, evalᴛ5, nil, nil, nil);

    var evalᴛ6 = f.ΔNodeFactory.NewNodeList([objParam, valueParam]);
    var evalᴛ7 = f.ΔNodeFactory.NewToken(ast.KindEqualsGreaterThanToken);
    var arrow = f.ΔNodeFactory.NewArrowFunction(
        nil, nil,
        evalᴛ6,
        nil, nil,
        evalᴛ7,
        body);

    var evalᴛ8 = f.ΔNodeFactory.NewIdentifier("set");
    return f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ8, nil, nil, arrow);
}

internal static ж<ast.Node> NewESDecorateClassElementAccessHasMethod⁔(/*this*/ ref NodeFactory f, bool nameComputed, ж<astꓸExpression> nameExpr) {
    ж<astꓸExpression> propertyName = default;
    if (!nameComputed && nameExpr != nil && ast.IsIdentifier(nameExpr)) {
        propertyName = f.NewStringLiteralFromNode(nameExpr);
    } else {
        propertyName = nameExpr;
    }

    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("obj");
    var objParam = f.ΔNodeFactory.NewParameterDeclaration(nil, nil, evalᴛ1, nil, nil, nil);
    var evalᴛ2 = f.ΔNodeFactory.NewToken(ast.KindInKeyword);
    var evalᴛ3 = f.ΔNodeFactory.NewIdentifier("obj");
    var inExpr = f.ΔNodeFactory.NewBinaryExpression(nil, propertyName, nil, evalᴛ2, evalᴛ3);

    var evalᴛ4 = f.ΔNodeFactory.NewNodeList([objParam]);
    var evalᴛ5 = f.ΔNodeFactory.NewToken(ast.KindEqualsGreaterThanToken);
    var arrow = f.ΔNodeFactory.NewArrowFunction(
        nil, nil,
        evalᴛ4,
        nil, nil,
        evalᴛ5,
        inExpr);

    var evalᴛ6 = f.ΔNodeFactory.NewIdentifier("has");
    return f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ6, nil, nil, arrow);
}

internal static ж<astꓸExpression> NewESDecorateClassElementAccessObject⁔(/*this*/ ref NodeFactory f, bool nameComputed, ж<astꓸExpression> nameExpr, bool hasGet, bool hasSet) {
    var accessProps = slice<ж<ast.Node>>([]);

    accessProps = append(accessProps, f.NewESDecorateClassElementAccessHasMethod(nameComputed, nameExpr));

    if (hasGet) {
        accessProps = append(accessProps, f.NewESDecorateClassElementAccessGetMethod(nameComputed, nameExpr));
    }

    if (hasSet) {
        accessProps = append(accessProps, f.NewESDecorateClassElementAccessSetMethod(nameComputed, nameExpr));
    }

    var evalᴛ1 = f.ΔNodeFactory.NewNodeList(accessProps);
    return f.ΔNodeFactory.NewObjectLiteralExpression(evalᴛ1, false);
}

internal static ж<astꓸExpression> NewESDecorateClassElementContextObject⁔(/*this*/ ref NodeFactory f, @string kind, bool nameComputed, ж<astꓸExpression> nameExpr, bool isStatic, bool isPrivate, bool hasGet, bool hasSet, ж<astꓸIdentifierNode> metadata) {
    ж<astꓸExpression> nameValue = default;
    if (!nameComputed && nameExpr != nil && (ast.IsPrivateIdentifier(nameExpr) || ast.IsIdentifier(nameExpr))) {
        nameValue = f.NewStringLiteralFromNode(nameExpr);
    } else {
        nameValue = nameExpr;
    }

    var accessObj = f.NewESDecorateClassElementAccessObject(nameComputed, nameExpr, hasGet, hasSet);

    ж<ast.Node> staticExpr = default;
    if (isStatic) {
        staticExpr = f.NewTrueExpression();
    } else {
        staticExpr = f.NewFalseExpression();
    }

    ж<ast.Node> privateExpr = default;
    if (isPrivate) {
        privateExpr = f.NewTrueExpression();
    } else {
        privateExpr = f.NewFalseExpression();
    }

    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("kind");
    var evalᴛ2 = f.ΔNodeFactory.NewStringLiteral(kind, 0);
    var evalᴛ3 = f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ1, nil, nil, evalᴛ2);
    var evalᴛ4 = f.ΔNodeFactory.NewIdentifier("name");
    var evalᴛ5 = f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ4, nil, nil, nameValue);
    var evalᴛ6 = f.ΔNodeFactory.NewIdentifier("static");
    var evalᴛ7 = f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ6, nil, nil, staticExpr);
    var evalᴛ8 = f.ΔNodeFactory.NewIdentifier("private");
    var evalᴛ9 = f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ8, nil, nil, privateExpr);
    var evalᴛ10 = f.ΔNodeFactory.NewIdentifier("access");
    var evalᴛ11 = f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ10, nil, nil, accessObj);
    var evalᴛ12 = f.ΔNodeFactory.NewIdentifier("metadata");
    var props = slice<ж<ast.Node>>([
        evalᴛ3,
        evalᴛ5,
        evalᴛ7,
        evalᴛ9,
        evalᴛ11,
        f.ΔNodeFactory.NewPropertyAssignment(nil, evalᴛ12, nil, nil, metadata)
    ]);
    var evalᴛ13 = f.ΔNodeFactory.NewNodeList(props);
    return f.ΔNodeFactory.NewObjectLiteralExpression(evalᴛ13, false);
}

internal static ж<astꓸExpression> NewESDecorateHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> ctor, ж<astꓸExpression> descriptorIn, ж<astꓸExpression> decorators, ж<astꓸExpression> contextIn, ж<astꓸExpression> initializers, ж<astꓸExpression> extraInitializers) {
    f.emitContext.RequestEmitHelper(esDecorateHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__esDecorate"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([ctor, descriptorIn, decorators, contextIn, initializers, extraInitializers]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewRunInitializersHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> thisArg, ж<astꓸExpression> initializers, ж<astꓸExpression> value) {
    f.emitContext.RequestEmitHelper(runInitializersHelper);
    slice<ж<astꓸExpression>> arguments = default;
    if (value != nil) {
        arguments = [thisArg, initializers, value];
    } else {
        arguments = [thisArg, initializers];
    }
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__runInitializers"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(arguments),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewTemplateObjectHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> cookedArray, ж<astꓸExpression> rawArray) {
    f.emitContext.RequestEmitHelper(makeTemplateObjectHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__makeTemplateObject"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([cookedArray, rawArray]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewPropKeyHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> expr) {
    f.emitContext.RequestEmitHelper(propKeyHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__propKey"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([expr]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewSetFunctionNameHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> fn, ж<astꓸExpression> name, @string prefix) {
    f.emitContext.RequestEmitHelper(setFunctionNameHelper);
    slice<ж<astꓸExpression>> arguments = default;
    if (len(prefix) > 0) {
        arguments = slice<ж<astꓸExpression>>([fn, name, f.ΔNodeFactory.NewStringLiteral(prefix, ast.TokenFlagsNone)]);
    } else {
        arguments = [fn, name];
    }
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__setFunctionName"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(arguments),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewImportDefaultHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> expression) {
    f.emitContext.RequestEmitHelper(importDefaultHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__importDefault"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([expression]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewImportStarHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> expression) {
    f.emitContext.RequestEmitHelper(importStarHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__importStar"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([expression]),
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewExportStarHelper⁔(/*this*/ ref NodeFactory f, ж<astꓸExpression> moduleExpression, ж<astꓸExpression> exportsExpression) {
    f.emitContext.RequestEmitHelper(exportStarHelper);
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__exportStar"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList([moduleExpression, exportsExpression]),
        ast.NodeFlagsNone);
}

internal static ж<ast.Node> NewAssignmentTargetWrapper⁔(/*this*/ ref NodeFactory f, ж<astꓸIdentifierNode> paramName, ж<astꓸExpression> expression) {
    var evalᴛ1 = f.ΔNodeFactory.NewIdentifier("value");
    var evalᴛ2 = f.ΔNodeFactory.NewParameterDeclaration(nil, nil, paramName, nil, nil, nil);
    var evalᴛ3 = f.ΔNodeFactory.NewNodeList(slice<ж<ast.Node>>([
        evalᴛ2
    ]));
    var evalᴛ4 = f.ΔNodeFactory.NewExpressionStatement(expression);
    var evalᴛ5 = f.ΔNodeFactory.NewNodeList(slice<ж<ast.Node>>([
        evalᴛ4
    ]));
    var evalᴛ6 = f.ΔNodeFactory.NewBlock(evalᴛ5, false);
    var setAccessor = f.ΔNodeFactory.NewSetAccessorDeclaration(
        nil,
        evalᴛ1,
        nil,
        evalᴛ3,
        nil,
        nil,
        evalᴛ6);
    var evalᴛ7 = f.ΔNodeFactory.NewNodeList([setAccessor]);
    var objLiteral = f.ΔNodeFactory.NewObjectLiteralExpression(evalᴛ7, false);
    var evalᴛ8 = f.ΔNodeFactory.NewParenthesizedExpression(objLiteral);
    var evalᴛ9 = f.ΔNodeFactory.NewIdentifier("value");
    return f.ΔNodeFactory.NewPropertyAccessExpression(
        evalᴛ8,
        nil,
        evalᴛ9,
        ast.NodeFlagsNone);
}

internal static ж<astꓸExpression> NewRewriteRelativeImportExtensionsHelper⁔(/*this*/ ref NodeFactory f, ж<ast.Node> firstArgument, bool preserveJsx) {
    f.emitContext.RequestEmitHelper(rewriteRelativeImportExtensionsHelper);
    slice<ж<astꓸExpression>> arguments = default;
    if (preserveJsx) {
        arguments = slice<ж<astꓸExpression>>([firstArgument, f.ΔNodeFactory.NewToken(ast.KindTrueKeyword)]);
    } else {
        arguments = [firstArgument];
    }
    return f.ΔNodeFactory.NewCallExpression(
        f.NewUnscopedHelperName("__rewriteRelativeImportExtension"),
        nil,
        nil,
        f.ΔNodeFactory.NewNodeList(arguments),
        ast.NodeFlagsNone);
}

} // end printer_package

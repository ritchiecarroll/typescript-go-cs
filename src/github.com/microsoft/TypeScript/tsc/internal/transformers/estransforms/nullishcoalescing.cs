namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;

partial class estransforms_package {

partial struct nullishCoalescingTransformer {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer Transformer;
}

internal static ж<ast.Node> visit⁔(/*this*/ ref nullishCoalescingTransformer ch, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if ((ast.SubtreeFacts)(node.SubtreeFacts() & ast.SubtreeContainsNullishCoalescing) == 0) {
        return Ꮡnode;
    }
    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindBinaryExpression: {
        return ch.visitBinaryExpression(node.AsBinaryExpression());
    }
    default: {
        return ch.Transformer.Visitor().VisitEachChild(Ꮡnode);
    }}

}

internal static ж<ast.Node> visitBinaryExpression⁔(/*this*/ ref nullishCoalescingTransformer ch, ж<ast.BinaryExpression> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.OperatorToken.Kind) {
    case var ᴛ when ᴛ == ast.KindQuestionQuestionToken: {
        var left = ch.Transformer.Visitor().VisitNode(node.Left);
        var right = left;
        if (!transformers.IsSimpleCopiableExpression(left)) {
            right = ch.Transformer.Factory().NewTempVariable();
            ch.Transformer.EmitContext().AddVariableDeclaration(right);
            left = ch.Transformer.Factory().NewAssignmentExpression(right, left);
        }
        var evalᴛ1 = ch.Transformer.Factory();
        var evalᴛ2 = ch.Transformer.EmitContext();
        var evalᴛ3 = createNotNullCondition(ref (evalᴛ2).DerefOrNull(), left, right, false);
        var evalᴛ4 = ch.Transformer.Factory();
        var evalᴛ5 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindQuestionToken);
        var evalᴛ6 = ch.Transformer.Factory();
        var evalᴛ7 = evalᴛ6.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindColonToken);
        var evalᴛ8 = ch.Transformer.Visitor();
        var evalᴛ9 = evalᴛ8.VisitNode(node.Right);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewConditionalExpression(
            evalᴛ3,
            evalᴛ5,
            right,
            evalᴛ7,
            evalᴛ9);
    }
    default: {
        return ch.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.BinaryExpression.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }}

}

internal static ж<transformers.Transformer> newNullishCoalescingTransformer(ж<transformers.TransformOptions> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    var tx = Ꮡ(new nullishCoalescingTransformer());
    return tx.of(nullishCoalescingTransformer.ᏑTransformer).NewTransformer(tx.visit, opts.Context);
}

} // end estransforms_package

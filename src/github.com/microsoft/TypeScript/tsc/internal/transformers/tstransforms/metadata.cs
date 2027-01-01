namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class tstransforms_package {

public const bool USE_NEW_TYPE_METADATA_FORMAT = false;

partial struct MetadataTransformer {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer Transformer;
    internal bool legacyDecorators;
    internal printer.EmitResolver resolver;
    internal ж<metadataSerializer> serializer;
    internal core.ScriptTarget languageVersion;
    internal bool strictNullChecks;
    internal ж<ast.Node> parent;
    internal ж<ast.Node> currentLexicalScope;
}

public static ж<transformers.Transformer> NewMetadataTransformer(ж<transformers.TransformOptions> Ꮡopt) {
    ref var opt = ref Ꮡopt.DerefOrNull();

    var evalᴛ1 = opt.CompilerOptions.ExperimentalDecorators.IsTrue();
    var evalᴛ2 = opt.CompilerOptions.GetEmitScriptTarget();
    var evalᴛ3 = opt.CompilerOptions.GetStrictOptionValue(opt.CompilerOptions.StrictNullChecks);
    var tx = Ꮡ(new MetadataTransformer(
        legacyDecorators: evalᴛ1,
        resolver: opt.EmitResolver,
        languageVersion: evalᴛ2,
        strictNullChecks: evalᴛ3
    ));
    return tx.of(MetadataTransformer.ᏑTransformer).NewTransformer(tx.visit, opt.Context);
}

internal static ж<ast.Node> visit⁔(/*this*/ ж<MetadataTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (((ast.SubtreeFacts)(node.SubtreeFacts() & ast.SubtreeContainsDecorators)) == 0) {
        return Ꮡnode;
    }

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindClassDeclaration: {
        return Ꮡtx.visitClassDeclaration(node.AsClassDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindClassExpression: {
        return Ꮡtx.visitClassExpression(node.AsClassExpression());
    }
    case var ᴛ when ᴛ == ast.KindPropertyDeclaration: {
        return tx.visitPropertyDeclaration(node.AsPropertyDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindMethodDeclaration: {
        return tx.visitMethodDeclaration(node.AsMethodDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindSetAccessor: {
        return tx.visitSetAccessor(node.AsSetAccessorDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindGetAccessor: {
        return tx.visitGetAccessor(node.AsGetAccessorDeclaration());
    }
    case var ᴛ when ᴛ == ast.KindSourceFile: {
        tx.parent = default;
        defer(Ꮡtx.setParent, (ж<ast.Node>)(nil), ref ᒐ);
        tx.currentLexicalScope = Ꮡnode;
        defer(Ꮡtx.setCurrentLexicalScope, (ж<ast.Node>)(nil), ref ᒐ);
        var evalᴛ1 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Factory();
        var evalᴛ2 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).EmitContext();
        tx.serializer = newMetadataSerializer(tx.resolver, evalᴛ1, evalᴛ2, tx.languageVersion, tx.strictNullChecks);
        var updated = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
        Ꮡtx.of(MetadataTransformer.ᏑTransformer).EmitContext().AddEmitHelper(updated, Ꮡtx.of(MetadataTransformer.ᏑTransformer).EmitContext().ReadEmitHelpers().ꓸꓸꓸ);
        return updated;
    }
    case var ᴛ when ᴛ == ast.KindModuleBlock || ᴛ == ast.KindBlock || ᴛ == ast.KindCaseBlock: {
        var oldScope = tx.currentLexicalScope;
        tx.currentLexicalScope = Ꮡnode;
        defer(Ꮡtx.setCurrentLexicalScope, oldScope, ref ᒐ);
        return Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    default: {
        return Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void setParent⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> node) {
    tx.parent = node;
}

internal static void setCurrentLexicalScope⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> node) {
    tx.currentLexicalScope = node;
}

internal static ж<ast.Node> visitClassExpression⁔(/*this*/ ж<MetadataTransformer> Ꮡtx, ж<ast.ClassExpression> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var oldParent = tx.parent;
    tx.parent = Ꮡnode.of(ast.ClassExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    defer(Ꮡtx.setParent, oldParent, ref ᒐ);

    var evalᴛ1 = Ꮡnode.of(ast.ClassExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    if (!ast.ClassOrConstructorParameterIsDecorated(tx.legacyDecorators, evalᴛ1)) {
        return Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.ClassExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }
    var modifiers = tx.injectClassTypeMetadata(Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor().VisitModifiers(Ꮡnode.of(ast.ClassExpression.ᏑClassLikeBase).of(ast.ClassLikeBase.ᏑModifiersBase).Modifiers()), Ꮡnode.of(ast.ClassExpression.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    var evalᴛ2 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Factory();
    var evalᴛ3 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = node.Name();
    var evalᴛ5 = evalᴛ3.VisitNode(evalᴛ4);
    var evalᴛ6 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ7 = evalᴛ6.VisitNodes(node.TypeParameters);
    var evalᴛ8 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ9 = evalᴛ8.VisitNodes(node.HeritageClauses);
    var evalᴛ10 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ11 = evalᴛ10.VisitNodes(node.Members);
    return evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassExpression(
        Ꮡnode,
        modifiers,
        evalᴛ5,
        evalᴛ7,
        evalᴛ9,
        evalᴛ11);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitClassDeclaration⁔(/*this*/ ж<MetadataTransformer> Ꮡtx, ж<ast.ClassDeclaration> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    var oldParent = tx.parent;
    tx.parent = Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    defer(Ꮡtx.setParent, oldParent, ref ᒐ);

    var evalᴛ1 = Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
    if (!ast.ClassOrConstructorParameterIsDecorated(tx.legacyDecorators, evalᴛ1)) {
        return Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }
    var modifiers = tx.injectClassTypeMetadata(Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor().VisitModifiers(Ꮡnode.of(ast.ClassDeclaration.ᏑClassLikeBase).of(ast.ClassLikeBase.ᏑModifiersBase).Modifiers()), Ꮡnode.of(ast.ClassDeclaration.ᏑStatementBase).of(ast.StatementBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    var evalᴛ2 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Factory();
    var evalᴛ3 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ4 = node.Name();
    var evalᴛ5 = evalᴛ3.VisitNode(evalᴛ4);
    var evalᴛ6 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ7 = evalᴛ6.VisitNodes(node.TypeParameters);
    var evalᴛ8 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ9 = evalᴛ8.VisitNodes(node.HeritageClauses);
    var evalᴛ10 = Ꮡtx.of(MetadataTransformer.ᏑTransformer).Visitor();
    var evalᴛ11 = evalᴛ10.VisitNodes(node.Members);
    return evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassDeclaration(
        Ꮡnode,
        modifiers,
        evalᴛ5,
        evalᴛ7,
        evalᴛ9,
        evalᴛ11);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.Node> visitPropertyDeclaration⁔(/*this*/ ref MetadataTransformer tx, ж<ast.PropertyDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (!ast.HasDecorators(Ꮡnode.of(ast.PropertyDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.PropertyDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var modifiers = tx.injectClassElementTypeMetadata(tx.Transformer.Visitor().VisitModifiers(Ꮡnode.of(ast.PropertyDeclaration.ᏑNamedMemberBase).Modifiers()), Ꮡnode.of(ast.PropertyDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), tx.parent);
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = node.Name();
    var evalᴛ4 = evalᴛ2.VisitNode(evalᴛ3);
    var evalᴛ5 = tx.Transformer.Visitor();
    var evalᴛ6 = evalᴛ5.VisitNode(node.PostfixToken);
    var evalᴛ7 = tx.Transformer.Visitor();
    var evalᴛ8 = evalᴛ7.VisitNode(node.Type);
    var evalᴛ9 = tx.Transformer.Visitor();
    var evalᴛ10 = evalᴛ9.VisitNode(node.Initializer);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePropertyDeclaration(
        Ꮡnode,
        modifiers,
        evalᴛ4,
        evalᴛ6,
        evalᴛ8,
        evalᴛ10);
}

internal static ж<ast.Node> visitMethodDeclaration⁔(/*this*/ ref MetadataTransformer tx, ж<ast.MethodDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (!ast.HasDecorators(Ꮡnode.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()) && len(getDecoratorsOfParameters(Ꮡnode.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) == 0) {
        return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var modifiers = tx.injectClassElementTypeMetadata(tx.Transformer.Visitor().VisitModifiers(Ꮡnode.of(ast.MethodDeclaration.ᏑNamedMemberBase).Modifiers()), Ꮡnode.of(ast.MethodDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), tx.parent);
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = evalᴛ2.VisitNode(node.AsteriskToken);
    var evalᴛ4 = tx.Transformer.Visitor();
    var evalᴛ5 = node.Name();
    var evalᴛ6 = evalᴛ4.VisitNode(evalᴛ5);
    var evalᴛ7 = tx.Transformer.Visitor();
    var evalᴛ8 = evalᴛ7.VisitNode(node.PostfixToken);
    var evalᴛ9 = tx.Transformer.Visitor();
    var evalᴛ10 = evalᴛ9.VisitNodes(node.TypeParameters);
    var evalᴛ11 = tx.Transformer.Visitor();
    var evalᴛ12 = evalᴛ11.VisitNodes(node.Parameters);
    var evalᴛ13 = tx.Transformer.Visitor();
    var evalᴛ14 = evalᴛ13.VisitNode(node.Type);
    var evalᴛ15 = tx.Transformer.Visitor();
    var evalᴛ16 = evalᴛ15.VisitNode(node.FullSignature);
    var evalᴛ17 = tx.Transformer.Visitor();
    var evalᴛ18 = evalᴛ17.VisitNode(node.Body);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateMethodDeclaration(
        Ꮡnode,
        modifiers,
        evalᴛ3,
        evalᴛ6,
        evalᴛ8,
        evalᴛ10,
        evalᴛ12,
        evalᴛ14,
        evalᴛ16,
        evalᴛ18);
}

internal static ж<ast.Node> visitSetAccessor⁔(/*this*/ ref MetadataTransformer tx, ж<ast.SetAccessorDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (!ast.HasDecorators(Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()) && len(getDecoratorsOfParameters(Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) == 0) {
        return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var modifiers = tx.injectClassElementTypeMetadata(tx.Transformer.Visitor().VisitModifiers(Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNamedMemberBase).Modifiers()), Ꮡnode.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), tx.parent);
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = node.Name();
    var evalᴛ4 = evalᴛ2.VisitNode(evalᴛ3);
    var evalᴛ5 = tx.Transformer.Visitor();
    var evalᴛ6 = evalᴛ5.VisitNodes(node.TypeParameters);
    var evalᴛ7 = tx.Transformer.Visitor();
    var evalᴛ8 = evalᴛ7.VisitNodes(node.Parameters);
    var evalᴛ9 = tx.Transformer.Visitor();
    var evalᴛ10 = evalᴛ9.VisitNode(node.Type);
    var evalᴛ11 = tx.Transformer.Visitor();
    var evalᴛ12 = evalᴛ11.VisitNode(node.FullSignature);
    var evalᴛ13 = tx.Transformer.Visitor();
    var evalᴛ14 = evalᴛ13.VisitNode(node.Body);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSetAccessorDeclaration(
        Ꮡnode,
        modifiers,
        evalᴛ4,
        evalᴛ6,
        evalᴛ8,
        evalᴛ10,
        evalᴛ12,
        evalᴛ14);
}

internal static ж<ast.Node> visitGetAccessor⁔(/*this*/ ref MetadataTransformer tx, ж<ast.GetAccessorDeclaration> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (!ast.HasDecorators(Ꮡnode.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode())) {
        return tx.Transformer.Visitor().VisitEachChild(Ꮡnode.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode());
    }

    var modifiers = tx.injectClassElementTypeMetadata(tx.Transformer.Visitor().VisitModifiers(Ꮡnode.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNamedMemberBase).Modifiers()), Ꮡnode.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode(), tx.parent);
    var evalᴛ1 = tx.Transformer.Factory();
    var evalᴛ2 = tx.Transformer.Visitor();
    var evalᴛ3 = node.Name();
    var evalᴛ4 = evalᴛ2.VisitNode(evalᴛ3);
    var evalᴛ5 = tx.Transformer.Visitor();
    var evalᴛ6 = evalᴛ5.VisitNodes(node.TypeParameters);
    var evalᴛ7 = tx.Transformer.Visitor();
    var evalᴛ8 = evalᴛ7.VisitNodes(node.Parameters);
    var evalᴛ9 = tx.Transformer.Visitor();
    var evalᴛ10 = evalᴛ9.VisitNode(node.Type);
    var evalᴛ11 = tx.Transformer.Visitor();
    var evalᴛ12 = evalᴛ11.VisitNode(node.FullSignature);
    var evalᴛ13 = tx.Transformer.Visitor();
    var evalᴛ14 = evalᴛ13.VisitNode(node.Body);
    return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateGetAccessorDeclaration(
        Ꮡnode,
        modifiers,
        evalᴛ4,
        evalᴛ6,
        evalᴛ8,
        evalᴛ10,
        evalᴛ12,
        evalᴛ14);
}

internal static ж<ast.ModifierList> injectClassTypeMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.ModifierList> Ꮡlist, ж<ast.Node> node) {
    ref var list = ref Ꮡlist.DerefOrNull();

    var metadata = tx.getTypeMetadata(node, node);
    if (len(metadata) > 0) {
        slice<ж<ast.Node>> originalNodes = default;
        if (Ꮡlist != nil) {
            originalNodes = list.Nodes;
        }
        if (len(originalNodes) == 0) {
            var resΔ1 = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(metadata);
            if (Ꮡlist != nil) {
                resΔ1.Loc = list.Loc;
            }
            return resΔ1;
        }
        slice<ж<ast.Node>> modifiersArray = default;
        if (ast.IsModifier(originalNodes[0]) && (originalNodes[0].Kind == ast.KindDefaultKeyword || originalNodes[0].Kind == ast.KindExportKeyword)) {
            modifiersArray = append(modifiersArray, originalNodes[0]);
            if (len(originalNodes) > 1 && (originalNodes[1].Kind == ast.KindDefaultKeyword || originalNodes[1].Kind == ast.KindExportKeyword)) {
                modifiersArray = append(modifiersArray, originalNodes[1]);
            }
        }
        nint restStart = len(modifiersArray);
        var decos = core.Filter<ж<ast.Node>>(originalNodes, ast.IsDecorator);
        modifiersArray = appendꓸꓸꓸ(modifiersArray, decos);
        modifiersArray = appendꓸꓸꓸ(modifiersArray, metadata);
        var otherModifiers = core.Filter<ж<ast.Node>>(originalNodes.slice(restStart), ast.IsModifier);
        modifiersArray = appendꓸꓸꓸ(modifiersArray, otherModifiers);
        var res = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(modifiersArray);
        res.Loc = list.Loc;
        return res;
    }
    return Ꮡlist;
}

internal static ж<ast.ModifierList> injectClassElementTypeMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.ModifierList> Ꮡlist, ж<ast.Node> node, ж<ast.Node> container) {
    ref var list = ref Ꮡlist.DerefOrNull();

    if (!ast.IsClassLike(container)) {
        return Ꮡlist;
    }
    if (!ast.ClassElementOrClassElementParameterIsDecorated(tx.legacyDecorators, node, container)) {
        return Ꮡlist;
    }
    var metadata = tx.getTypeMetadata(node, container);
    if (len(metadata) > 0) {
        slice<ж<ast.Node>> originalNodes = default;
        if (Ꮡlist != nil) {
            originalNodes = list.Nodes;
        }
        if (len(originalNodes) == 0) {
            var resΔ1 = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(metadata);
            if (Ꮡlist != nil) {
                resΔ1.Loc = list.Loc;
            }
            return resΔ1;
        }
        slice<ж<ast.Node>> modifiersArray = default;
        var decos = core.Filter<ж<ast.Node>>(originalNodes, ast.IsDecorator);
        modifiersArray = appendꓸꓸꓸ(modifiersArray, decos);
        modifiersArray = appendꓸꓸꓸ(modifiersArray, metadata);
        var modifiers = core.Filter<ж<ast.Node>>(originalNodes, ast.IsModifier);
        modifiersArray = appendꓸꓸꓸ(modifiersArray, modifiers);
        var res = tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(modifiersArray);
        res.Loc = list.Loc;
        return res;
    }
    return Ꮡlist;
}

internal static slice<ж<ast.Node>> getTypeMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> node, ж<ast.Node> container) {
    if (!tx.legacyDecorators) {
        return default;
    }
    if (USE_NEW_TYPE_METADATA_FORMAT) {
        return tx.getNewTypeMetadata(node, container);
    }
    return tx.getOldTypeMetadata(node, container);
}

internal static slice<ж<ast.Node>> getOldTypeMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> node, ж<ast.Node> container) {
    slice<ж<ast.Node>> decorators = default;
    if (tx.shouldAddTypeMetadata(node)) {
        var typeMetadata = tx.Transformer.Factory().NewMetadataHelper("design:type", tx.serializer.SerializeTypeOfNode(new metadataSerializerContext(currentLexicalScope: tx.currentLexicalScope, currentNameScope: container), node, container));
        decorators = append(decorators, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewDecorator(typeMetadata));
    }
    if (tx.shouldAddParamTypesMetadata(node)) {
        var paramTypesMetadata = tx.Transformer.Factory().NewMetadataHelper("design:paramtypes", tx.serializer.SerializeParameterTypesOfNode(new metadataSerializerContext(currentLexicalScope: tx.currentLexicalScope, currentNameScope: container), node, container));
        decorators = append(decorators, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewDecorator(paramTypesMetadata));
    }
    if (tx.shouldAddReturnTypeMetadata(node)) {
        var returnTypeMetadata = tx.Transformer.Factory().NewMetadataHelper("design:returntype", tx.serializer.SerializeReturnTypeOfNode(new metadataSerializerContext(currentLexicalScope: tx.currentLexicalScope, currentNameScope: container), node));
        decorators = append(decorators, tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewDecorator(returnTypeMetadata));
    }
    return decorators;
}

internal static slice<ж<ast.Node>> getNewTypeMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> node, ж<ast.Node> container) {
    slice<ж<ast.Node>> properties = default;
    if (tx.shouldAddTypeMetadata(node)) {
        var evalᴛ1 = tx.Transformer.Factory();
        var evalᴛ2 = tx.Transformer.Factory();
        var evalᴛ3 = evalᴛ2.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("type");
        var evalᴛ4 = tx.Transformer.Factory();
        var evalᴛ5 = tx.Transformer.Factory();
        var evalᴛ6 = evalᴛ5.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
        var evalᴛ7 = tx.Transformer.Factory();
        var evalᴛ8 = evalᴛ7.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindEqualsGreaterThanToken);
        var evalᴛ9 = tx.serializer.SerializeTypeOfNode(new metadataSerializerContext(currentLexicalScope: tx.currentLexicalScope, currentNameScope: container), node, container);
        var evalᴛ10 = evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrowFunction(
            nil,
            nil,
            evalᴛ6,
            nil,
            nil,
            evalᴛ8,
            evalᴛ9);
        properties = append(properties, evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(
            nil,
            evalᴛ3,
            nil,
            nil,
            evalᴛ10));
    }
    if (tx.shouldAddParamTypesMetadata(node)) {
        var evalᴛ11 = tx.Transformer.Factory();
        var evalᴛ12 = tx.Transformer.Factory();
        var evalᴛ13 = evalᴛ12.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("paramTypes");
        var evalᴛ14 = tx.Transformer.Factory();
        var evalᴛ15 = tx.Transformer.Factory();
        var evalᴛ16 = evalᴛ15.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
        var evalᴛ17 = tx.Transformer.Factory();
        var evalᴛ18 = evalᴛ17.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindEqualsGreaterThanToken);
        var evalᴛ19 = tx.serializer.SerializeParameterTypesOfNode(new metadataSerializerContext(currentLexicalScope: tx.currentLexicalScope, currentNameScope: container), node, container);
        var evalᴛ20 = evalᴛ14.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrowFunction(
            nil,
            nil,
            evalᴛ16,
            nil,
            nil,
            evalᴛ18,
            evalᴛ19);
        properties = append(properties, evalᴛ11.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(
            nil,
            evalᴛ13,
            nil,
            nil,
            evalᴛ20));
    }
    if (tx.shouldAddReturnTypeMetadata(node)) {
        var evalᴛ21 = tx.Transformer.Factory();
        var evalᴛ22 = tx.Transformer.Factory();
        var evalᴛ23 = evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).NewIdentifier("returnType");
        var evalᴛ24 = tx.Transformer.Factory();
        var evalᴛ25 = tx.Transformer.Factory();
        var evalᴛ26 = evalᴛ25.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList([]);
        var evalᴛ27 = tx.Transformer.Factory();
        var evalᴛ28 = evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).NewToken(ast.KindEqualsGreaterThanToken);
        var evalᴛ29 = tx.serializer.SerializeReturnTypeOfNode(new metadataSerializerContext(currentLexicalScope: tx.currentLexicalScope, currentNameScope: container), node);
        var evalᴛ30 = evalᴛ24.of(printer.NodeFactory.ᏑΔNodeFactory).NewArrowFunction(
            nil,
            nil,
            evalᴛ26,
            nil,
            nil,
            evalᴛ28,
            evalᴛ29);
        properties = append(properties, evalᴛ21.of(printer.NodeFactory.ᏑΔNodeFactory).NewPropertyAssignment(
            nil,
            evalᴛ23,
            nil,
            nil,
            evalᴛ30));
    }
    if (len(properties) > 0) {
        var evalᴛ31 = tx.Transformer.Factory();
        var evalᴛ32 = tx.Transformer.Factory();
        var evalᴛ33 = tx.Transformer.Factory();
        var evalᴛ34 = evalᴛ33.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(properties);
        var typeInfoMetadata = evalᴛ31.NewMetadataHelper("design:typeinfo", evalᴛ32.of(printer.NodeFactory.ᏑΔNodeFactory).NewObjectLiteralExpression(evalᴛ34, true));
        return slice<ж<ast.Node>>([tx.Transformer.Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewDecorator(typeInfoMetadata)]);
    }
    return default;
}

internal static bool shouldAddTypeMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindMethodDeclaration || ᴛ == ast.KindGetAccessor || ᴛ == ast.KindSetAccessor || ᴛ == ast.KindPropertyDeclaration: {
        return true;
    }}

    return false;
}

internal static bool shouldAddReturnTypeMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    return node.Kind == ast.KindMethodDeclaration;
}

internal static bool shouldAddParamTypesMetadata⁔(/*this*/ ref MetadataTransformer tx, ж<ast.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindClassDeclaration || ᴛ == ast.KindClassExpression: {
        return ast.GetFirstConstructorWithBody(Ꮡnode) != nil;
    }
    case var ᴛ when ᴛ == ast.KindMethodDeclaration || ᴛ == ast.KindGetAccessor || ᴛ == ast.KindSetAccessor: {
        return true;
    }}

    return false;
}

} // end tstransforms_package

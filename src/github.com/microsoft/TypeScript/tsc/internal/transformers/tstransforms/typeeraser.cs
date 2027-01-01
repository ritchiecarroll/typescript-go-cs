namespace go.github.com.microsoft.TypeScript.tsc.@internal.transformers;

using slices = slices_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using transformers = go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;

partial class tstransforms_package {

partial struct TypeEraserTransformer {
    /*embed*/ public go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package.Transformer Transformer;
    internal ж<core.CompilerOptions> compilerOptions;
    internal ж<ast.Node> parentNode;
    internal ж<ast.Node> currentNode;
}

public static ж<transformers.Transformer> NewTypeEraserTransformer(ж<transformers.TransformOptions> Ꮡopt) {
    ref var opt = ref Ꮡopt.DerefOrNull();

    var compilerOptions = opt.CompilerOptions;
    var emitContext = opt.Context;
    var tx = Ꮡ(new TypeEraserTransformer(compilerOptions: compilerOptions));
    return tx.of(TypeEraserTransformer.ᏑTransformer).NewTransformer(tx.visit, emitContext);
}

internal static ж<ast.Node> /*grandparentNode*/ pushNode⁔(/*this*/ ref TypeEraserTransformer tx, ж<ast.Node> node) {
    ж<ast.Node> grandparentNode = default;

    grandparentNode = tx.parentNode;
    tx.parentNode = tx.currentNode;
    tx.currentNode = node;
    return grandparentNode;
}

internal static void popNode⁔(/*this*/ ref TypeEraserTransformer tx, ж<ast.Node> grandparentNode) {
    tx.currentNode = tx.parentNode;
    tx.parentNode = grandparentNode;
}

internal static ж<astꓸStatement> elide⁔(/*this*/ ref TypeEraserTransformer tx, ж<astꓸStatement> node) {
    return tx.Transformer.EmitContext().NewNotEmittedStatement(node.AsNode());
}

internal static ж<ast.Node> visit⁔(/*this*/ ж<TypeEraserTransformer> Ꮡtx, ж<ast.Node> Ꮡnode) { GoFrame ᒐ = default; try {
    ref var tx = ref Ꮡtx.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if ((ast.SubtreeFacts)(node.SubtreeFacts() & ast.SubtreeContainsTypeScript) == 0) {
        return Ꮡnode;
    }

    if (ast.IsStatement(Ꮡnode) && ast.HasSyntacticModifier(Ꮡnode, ast.ModifierFlagsAmbient)) {
        return tx.elide(Ꮡnode);
    }

    var grandparentNode = tx.pushNode(Ꮡnode);
    defer(Ꮡtx.popNode, grandparentNode, ref ᒐ);

    switch (node.Kind) {
    case var ᴛ when ᴛ == ast.KindPublicKeyword || ᴛ == ast.KindPrivateKeyword || ᴛ == ast.KindProtectedKeyword || ᴛ == ast.KindAbstractKeyword || ᴛ == ast.KindOverrideKeyword || ᴛ == ast.KindConstKeyword || ᴛ == ast.KindDeclareKeyword || ᴛ == ast.KindReadonlyKeyword || ᴛ == ast.KindArrayType || ᴛ == ast.KindTupleType || ᴛ == ast.KindOptionalType || ᴛ == ast.KindRestType || ᴛ == ast.KindTypeLiteral || ᴛ == ast.KindTypePredicate || ᴛ == ast.KindTypeParameter || ᴛ == ast.KindAnyKeyword || ᴛ == ast.KindUnknownKeyword || ᴛ == ast.KindBooleanKeyword || ᴛ == ast.KindStringKeyword || ᴛ == ast.KindNumberKeyword || ᴛ == ast.KindNeverKeyword || ᴛ == ast.KindVoidKeyword || ᴛ == ast.KindSymbolKeyword || ᴛ == ast.KindConstructorType || ᴛ == ast.KindFunctionType || ᴛ == ast.KindTypeQuery || ᴛ == ast.KindTypeReference || ᴛ == ast.KindUnionType || ᴛ == ast.KindIntersectionType || ᴛ == ast.KindConditionalType || ᴛ == ast.KindParenthesizedType || ᴛ == ast.KindThisType || ᴛ == ast.KindTypeOperator || ᴛ == ast.KindIndexedAccessType || ᴛ == ast.KindMappedType || ᴛ == ast.KindLiteralType || ᴛ == ast.KindIndexSignature: {
        return default;
    }
    case var ᴛ when ᴛ == ast.KindInKeyword || ᴛ == ast.KindOutKeyword: {
        if (tx.parentNode == nil || !ast.IsBinaryExpression(tx.parentNode)) {
            return default;
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindJSImportDeclaration: {
        return default;
    }
    case var ᴛ when ᴛ == ast.KindTypeAliasDeclaration || ᴛ == ast.KindJSTypeAliasDeclaration || ᴛ == ast.KindInterfaceDeclaration: {
        return tx.elide(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindNamespaceExportDeclaration: {
        return default;
    }
    case var ᴛ when ᴛ == ast.KindModuleDeclaration: {
        if (!ast.IsIdentifier(node.Name()) || !ast.IsInstantiatedModule(Ꮡnode, tx.compilerOptions.ShouldPreserveConstEnums()) || (~getInnermostModuleDeclarationFromDottedModule(node.AsModuleDeclaration())).Body == nil) {
            return tx.elide(Ꮡnode);
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindExpressionWithTypeArguments: {
        var n = node.AsExpressionWithTypeArguments();
        var evalᴛ1 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ2 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ3 = evalᴛ2.VisitNode((~n).Expression);
        return evalᴛ1.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateExpressionWithTypeArguments(n, evalᴛ3, nil);
    }
    case var ᴛ when ᴛ == ast.KindPropertyDeclaration: {
        if (tx.compilerOptions.ExperimentalDecorators.IsTrue() && ast.HasSyntacticModifier(Ꮡnode, (ast.ModifierFlags)(ast.ModifierFlagsAmbient | ast.ModifierFlagsAbstract)) && ast.HasDecorators(Ꮡnode)) {
            var nΔ1 = node.AsPropertyDeclaration();
            var evalᴛ4 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
            var evalᴛ5 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
            var evalᴛ6 = nΔ1.of(ast.PropertyDeclaration.ᏑNamedMemberBase).Modifiers();
            var evalᴛ7 = evalᴛ5.VisitModifiers(evalᴛ6);
            var evalᴛ8 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
            var evalᴛ9 = nΔ1.Name();
            var evalᴛ10 = evalᴛ8.VisitNode(evalᴛ9);
            var evalᴛ11 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
            var evalᴛ12 = evalᴛ11.VisitNode((~nΔ1).Initializer);
            return evalᴛ4.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePropertyDeclaration(nΔ1, evalᴛ7, evalᴛ10, nil, nil, evalᴛ12);
        }
        if (ast.HasSyntacticModifier(Ꮡnode, (ast.ModifierFlags)(ast.ModifierFlagsAmbient | ast.ModifierFlagsAbstract))) {
            return default;
        }
        var n = node.AsPropertyDeclaration();
        var evalᴛ13 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ14 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ15 = n.of(ast.PropertyDeclaration.ᏑNamedMemberBase).Modifiers();
        var evalᴛ16 = evalᴛ14.VisitModifiers(evalᴛ15);
        var evalᴛ17 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ18 = n.Name();
        var evalᴛ19 = evalᴛ17.VisitNode(evalᴛ18);
        var evalᴛ20 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ21 = evalᴛ20.VisitNode((~n).Initializer);
        return evalᴛ13.of(printer.NodeFactory.ᏑΔNodeFactory).UpdatePropertyDeclaration(n, evalᴛ16, evalᴛ19, nil, nil, evalᴛ21);
    }
    case var ᴛ when ᴛ == ast.KindConstructor: {
        var n = node.AsConstructorDeclaration();
        if (ast.NodeIsMissing((~n).Body)) {
            return default;
        }
        var evalᴛ22 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ23 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ24 = evalᴛ23.VisitNodes((~n).Parameters);
        var evalᴛ25 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ26 = evalᴛ25.VisitNode((~n).Body);
        return evalᴛ22.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateConstructorDeclaration(n, nil, nil, evalᴛ24, nil, nil, evalᴛ26);
    }
    case var ᴛ when ᴛ == ast.KindMethodDeclaration: {
        var n = node.AsMethodDeclaration();
        if (ast.NodeIsMissing((~n).Body)) {
            return default;
        }
        var evalᴛ27 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ28 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ29 = n.of(ast.MethodDeclaration.ᏑNamedMemberBase).Modifiers();
        var evalᴛ30 = evalᴛ28.VisitModifiers(evalᴛ29);
        var evalᴛ31 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ32 = n.Name();
        var evalᴛ33 = evalᴛ31.VisitNode(evalᴛ32);
        var evalᴛ34 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ35 = evalᴛ34.VisitNodes((~n).Parameters);
        var evalᴛ36 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ37 = evalᴛ36.VisitNode((~n).Body);
        return evalᴛ27.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateMethodDeclaration(n, evalᴛ30, n.AsteriskToken, evalᴛ33, nil, nil, evalᴛ35, nil, nil, evalᴛ37);
    }
    case var ᴛ when ᴛ == ast.KindGetAccessor: {
        var n = node.AsGetAccessorDeclaration();
        if (ast.NodeIsMissing((~n).Body) && ast.HasSyntacticModifier(Ꮡnode, ast.ModifierFlagsAbstract)) {
            return default;
        }
        var body = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitNode((~n).Body);
        if (body == nil) {
            var evalᴛ38 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
            var evalᴛ39 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
            var evalᴛ40 = evalᴛ39.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(default);
            body = evalᴛ38.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ40, false);
        }
        var evalᴛ41 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ42 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ43 = n.of(ast.GetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNamedMemberBase).Modifiers();
        var evalᴛ44 = evalᴛ42.VisitModifiers(evalᴛ43);
        var evalᴛ45 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ46 = n.Name();
        var evalᴛ47 = evalᴛ45.VisitNode(evalᴛ46);
        var evalᴛ48 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ49 = evalᴛ48.VisitNodes((~n).Parameters);
        return evalᴛ41.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateGetAccessorDeclaration(n, evalᴛ44, evalᴛ47, nil, evalᴛ49, nil, nil, body);
    }
    case var ᴛ when ᴛ == ast.KindSetAccessor: {
        var n = node.AsSetAccessorDeclaration();
        if (ast.NodeIsMissing((~n).Body) && ast.HasSyntacticModifier(Ꮡnode, ast.ModifierFlagsAbstract)) {
            return default;
        }
        var body = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitNode((~n).Body);
        if (body == nil) {
            var evalᴛ50 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
            var evalᴛ51 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
            var evalᴛ52 = evalᴛ51.of(printer.NodeFactory.ᏑΔNodeFactory).NewNodeList(default);
            body = evalᴛ50.of(printer.NodeFactory.ᏑΔNodeFactory).NewBlock(evalᴛ52, false);
        }
        var evalᴛ53 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ54 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ55 = n.of(ast.SetAccessorDeclaration.ᏑAccessorDeclarationBase).of(ast.AccessorDeclarationBase.ᏑNamedMemberBase).Modifiers();
        var evalᴛ56 = evalᴛ54.VisitModifiers(evalᴛ55);
        var evalᴛ57 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ58 = n.Name();
        var evalᴛ59 = evalᴛ57.VisitNode(evalᴛ58);
        var evalᴛ60 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ61 = evalᴛ60.VisitNodes((~n).Parameters);
        return evalᴛ53.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateSetAccessorDeclaration(n, evalᴛ56, evalᴛ59, nil, evalᴛ61, nil, nil, body);
    }
    case var ᴛ when ᴛ == ast.KindVariableDeclaration: {
        var n = node.AsVariableDeclaration();
        var evalᴛ62 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ63 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ64 = n.Name();
        var evalᴛ65 = evalᴛ63.VisitNode(evalᴛ64);
        var evalᴛ66 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ67 = evalᴛ66.VisitNode((~n).Initializer);
        var updated = evalᴛ62.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateVariableDeclaration(n, evalᴛ65, nil, nil, evalᴛ67);
        if ((~n).Type != nil) {
            Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).EmitContext().SetTypeNode(updated.AsVariableDeclaration().Name(), (~n).Type);
        }
        return updated;
    }
    case var ᴛ when ᴛ == ast.KindHeritageClause: {
        var n = node.AsHeritageClause();
        if (n.Token == ast.KindImplementsKeyword) {
            return default;
        }
        var evalᴛ68 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ69 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ70 = evalᴛ69.VisitNodes(n.Types);
        return evalᴛ68.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateHeritageClause(n, n.Token, evalᴛ70);
    }
    case var ᴛ when ᴛ == ast.KindClassDeclaration: {
        var n = node.AsClassDeclaration();
        var evalᴛ71 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ72 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ73 = n.of(ast.ClassDeclaration.ᏑClassLikeBase).of(ast.ClassLikeBase.ᏑModifiersBase).Modifiers();
        var evalᴛ74 = evalᴛ72.VisitModifiers(evalᴛ73);
        var evalᴛ75 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ76 = n.Name();
        var evalᴛ77 = evalᴛ75.VisitNode(evalᴛ76);
        var evalᴛ78 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ79 = evalᴛ78.VisitNodes(n.HeritageClauses);
        var evalᴛ80 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ81 = evalᴛ80.VisitNodes((~n).Members);
        return evalᴛ71.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassDeclaration(n, evalᴛ74, evalᴛ77, nil, evalᴛ79, evalᴛ81);
    }
    case var ᴛ when ᴛ == ast.KindClassExpression: {
        var n = node.AsClassExpression();
        var evalᴛ82 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ83 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ84 = n.of(ast.ClassExpression.ᏑClassLikeBase).of(ast.ClassLikeBase.ᏑModifiersBase).Modifiers();
        var evalᴛ85 = evalᴛ83.VisitModifiers(evalᴛ84);
        var evalᴛ86 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ87 = n.Name();
        var evalᴛ88 = evalᴛ86.VisitNode(evalᴛ87);
        var evalᴛ89 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ90 = evalᴛ89.VisitNodes(n.HeritageClauses);
        var evalᴛ91 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ92 = evalᴛ91.VisitNodes((~n).Members);
        return evalᴛ82.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateClassExpression(n, evalᴛ85, evalᴛ88, nil, evalᴛ90, evalᴛ92);
    }
    case var ᴛ when ᴛ == ast.KindFunctionDeclaration: {
        var n = node.AsFunctionDeclaration();
        if (ast.NodeIsMissing((~n).Body)) {
            return tx.elide(Ꮡnode);
        }
        var evalᴛ93 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ94 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ95 = n.of(ast.FunctionDeclaration.ᏑModifiersBase).Modifiers();
        var evalᴛ96 = evalᴛ94.VisitModifiers(evalᴛ95);
        var evalᴛ97 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ98 = n.Name();
        var evalᴛ99 = evalᴛ97.VisitNode(evalᴛ98);
        var evalᴛ100 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ101 = evalᴛ100.VisitNodes((~n).Parameters);
        var evalᴛ102 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ103 = evalᴛ102.VisitNode((~n).Body);
        return evalᴛ93.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionDeclaration(n, evalᴛ96, n.AsteriskToken, evalᴛ99, nil, evalᴛ101, nil, nil, evalᴛ103);
    }
    case var ᴛ when ᴛ == ast.KindFunctionExpression: {
        var n = node.AsFunctionExpression();
        var evalᴛ104 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ105 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ106 = n.of(ast.FunctionExpression.ᏑModifiersBase).Modifiers();
        var evalᴛ107 = evalᴛ105.VisitModifiers(evalᴛ106);
        var evalᴛ108 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ109 = n.Name();
        var evalᴛ110 = evalᴛ108.VisitNode(evalᴛ109);
        var evalᴛ111 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ112 = evalᴛ111.VisitNodes((~n).Parameters);
        var evalᴛ113 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ114 = evalᴛ113.VisitNode((~n).Body);
        return evalᴛ104.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateFunctionExpression(n, evalᴛ107, n.AsteriskToken, evalᴛ110, nil, evalᴛ112, nil, nil, evalᴛ114);
    }
    case var ᴛ when ᴛ == ast.KindArrowFunction: {
        var n = node.AsArrowFunction();
        var evalᴛ115 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ116 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ117 = n.of(ast.ArrowFunction.ᏑModifiersBase).Modifiers();
        var evalᴛ118 = evalᴛ116.VisitModifiers(evalᴛ117);
        var evalᴛ119 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ120 = evalᴛ119.VisitNodes((~n).Parameters);
        var evalᴛ121 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ122 = evalᴛ121.VisitNode((~n).Body);
        return evalᴛ115.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateArrowFunction(n, evalᴛ118, nil, evalᴛ120, nil, nil, n.EqualsGreaterThanToken, evalᴛ122);
    }
    case var ᴛ when ᴛ == ast.KindParameter: {
        if (ast.IsThisParameter(Ꮡnode)) {
            return default;
        }
        var n = node.AsParameterDeclaration();
        ж<ast.ModifierList> modifiers = default;
        if (ast.IsParameterPropertyDeclaration(Ꮡnode, tx.parentNode)) {
            modifiers = transformers.ExtractModifiers(Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).EmitContext(), n.of(ast.ParameterDeclaration.ᏑModifiersBase).Modifiers(), ast.ModifierFlagsParameterPropertyModifier);
        }
        if (ast.HasDecorators(Ꮡnode)) {
            var decorators = node.Decorators();
            var (visited, _) = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitSlice(decorators);
            if (modifiers == nil) {
                modifiers = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(visited);
            } else {
                var evalᴛ123 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
                var evalᴛ124 = slices.Concat<slice<ж<ast.Node>>, ж<ast.Node>>(modifiers.Nodes, visited);
                modifiers = evalᴛ123.of(printer.NodeFactory.ᏑΔNodeFactory).NewModifierList(evalᴛ124);
            }
        }
        var evalᴛ125 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ126 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ127 = n.Name();
        var evalᴛ128 = evalᴛ126.VisitNode(evalᴛ127);
        var evalᴛ129 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ130 = evalᴛ129.VisitNode((~n).Initializer);
        return evalᴛ125.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateParameterDeclaration(n, modifiers, n.DotDotDotToken, evalᴛ128, nil, nil, evalᴛ130);
    }
    case var ᴛ when ᴛ == ast.KindCallExpression: {
        var n = node.AsCallExpression();
        var evalᴛ131 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ132 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ133 = evalᴛ132.VisitNode((~n).Expression);
        var evalᴛ134 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ135 = evalᴛ134.VisitNodes((~n).Arguments);
        return evalᴛ131.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateCallExpression(n, evalᴛ133, (~n).QuestionDotToken, nil, evalᴛ135, n.Flags);
    }
    case var ᴛ when ᴛ == ast.KindNewExpression: {
        var n = node.AsNewExpression();
        var evalᴛ136 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ137 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ138 = evalᴛ137.VisitNode((~n).Expression);
        var evalᴛ139 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ140 = evalᴛ139.VisitNodes((~n).Arguments);
        return evalᴛ136.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateNewExpression(n, evalᴛ138, nil, evalᴛ140);
    }
    case var ᴛ when ᴛ == ast.KindTaggedTemplateExpression: {
        var n = node.AsTaggedTemplateExpression();
        var evalᴛ141 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ142 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ143 = evalᴛ142.VisitNode(n.Tag);
        var evalᴛ144 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ145 = evalᴛ144.VisitNode(n.Template);
        return evalᴛ141.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateTaggedTemplateExpression(n, evalᴛ143, (~n).QuestionDotToken, nil, evalᴛ145, n.Flags);
    }
    case var ᴛ when ᴛ == ast.KindNonNullExpression || ᴛ == ast.KindTypeAssertionExpression || ᴛ == ast.KindAsExpression || ᴛ == ast.KindSatisfiesExpression: {
        var evalᴛ146 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ147 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ148 = node.Expression();
        var evalᴛ149 = evalᴛ147.VisitNode(evalᴛ148);
        var partial = evalᴛ146.of(printer.NodeFactory.ᏑΔNodeFactory).NewPartiallyEmittedExpression(evalᴛ149);
        Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).EmitContext().SetOriginal(partial, Ꮡnode);
        partial.Loc = node.Loc;
        return partial;
    }
    case var ᴛ when ᴛ == ast.KindParenthesizedExpression: {
        if (!ast.IsJSDocTypeAssertion(Ꮡnode)) {
            var n = node.AsParenthesizedExpression();
            var expression = ast.SkipOuterExpressions((~n).Expression, ast.OEKAllExceptAssertionsOrExpressionsWithTypeArguments);
            if (ast.IsAssertionExpression(expression) || ast.IsSatisfiesExpression(expression)) {
                var evalᴛ150 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
                var evalᴛ151 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
                var evalᴛ152 = evalᴛ151.VisitNode((~n).Expression);
                var partial = evalᴛ150.of(printer.NodeFactory.ᏑΔNodeFactory).NewPartiallyEmittedExpression(evalᴛ152);
                Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).EmitContext().SetOriginal(partial, Ꮡnode);
                partial.Loc = node.Loc;
                return partial;
            }
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindJsxSelfClosingElement: {
        var n = node.AsJsxSelfClosingElement();
        var evalᴛ153 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ154 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ155 = evalᴛ154.VisitNode((~n).TagName);
        var evalᴛ156 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ157 = evalᴛ156.VisitNode((~n).Attributes);
        return evalᴛ153.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateJsxSelfClosingElement(n, evalᴛ155, nil, evalᴛ157);
    }
    case var ᴛ when ᴛ == ast.KindJsxOpeningElement: {
        var n = node.AsJsxOpeningElement();
        var evalᴛ158 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ159 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ160 = evalᴛ159.VisitNode((~n).TagName);
        var evalᴛ161 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ162 = evalᴛ161.VisitNode((~n).Attributes);
        return evalᴛ158.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateJsxOpeningElement(n, evalᴛ160, nil, evalᴛ162);
    }
    case var ᴛ when ᴛ == ast.KindImportEqualsDeclaration: {
        var n = node.AsImportEqualsDeclaration();
        if ((~n).IsTypeOnly) {
            return default;
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    case var ᴛ when ᴛ == ast.KindImportDeclaration: {
        var n = node.AsImportDeclaration();
        if ((~n).ImportClause == nil) {
            return Ꮡnode;
        }
        var importClause = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitNode((~n).ImportClause);
        if (importClause == nil) {
            return default;
        }
        var evalᴛ163 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ164 = n.of(ast.ImportDeclaration.ᏑModifiersBase).Modifiers();
        return evalᴛ163.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportDeclaration(n, evalᴛ164, importClause, (~n).ModuleSpecifier, (~n).Attributes);
    }
    case var ᴛ when ᴛ == ast.KindImportClause: {
        var n = node.AsImportClause();
        if (n.of(ast.ImportClause.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).of(ast.NodeDefault.ᏑNode).IsTypeOnly()) {
            return default;
        }
        var name = n.Name();
        var namedBindings = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitNode(n.NamedBindings);
        if (name == nil && namedBindings == nil) {
            return default;
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateImportClause(n, n.PhaseModifier, name, namedBindings);
    }
    case var ᴛ when ᴛ == ast.KindNamedImports: {
        var n = node.AsNamedImports();
        if (len((~n).Elements.Nodes) == 0) {
            return Ꮡnode;
        }
        var elements = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitNodes((~n).Elements);
        if (!tx.compilerOptions.VerbatimModuleSyntax.IsTrue() && len(elements.Nodes) == 0) {
            return default;
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateNamedImports(n, elements);
    }
    case var ᴛ when ᴛ == ast.KindImportSpecifier: {
        var n = node.AsImportSpecifier();
        if ((~n).IsTypeOnly) {
            return default;
        }
        return Ꮡnode;
    }
    case var ᴛ when ᴛ == ast.KindExportDeclaration: {
        var n = node.AsExportDeclaration();
        if ((~n).IsTypeOnly) {
            return default;
        }
        ж<ast.Node> exportClause = default;
        if (n.ExportClause != nil) {
            exportClause = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitNode(n.ExportClause);
            if (exportClause == nil) {
                return default;
            }
        }
        var evalᴛ165 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory();
        var evalᴛ166 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ167 = evalᴛ166.VisitNode((~n).ModuleSpecifier);
        var evalᴛ168 = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor();
        var evalᴛ169 = evalᴛ168.VisitNode((~n).Attributes);
        return evalᴛ165.of(printer.NodeFactory.ᏑΔNodeFactory).UpdateExportDeclaration(n, nil, false, exportClause, evalᴛ167, evalᴛ169);
    }
    case var ᴛ when ᴛ == ast.KindNamedExports: {
        var n = node.AsNamedExports();
        if (len((~n).Elements.Nodes) == 0) {
            return Ꮡnode;
        }

        var elements = Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitNodes((~n).Elements);
        if (!tx.compilerOptions.VerbatimModuleSyntax.IsTrue() && len(elements.Nodes) == 0) {
            return default;
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Factory().of(printer.NodeFactory.ᏑΔNodeFactory).UpdateNamedExports(n, elements);
    }
    case var ᴛ when ᴛ == ast.KindExportSpecifier: {
        var n = node.AsExportSpecifier();
        if ((~n).IsTypeOnly) {
            return default;
        }
        return Ꮡnode;
    }
    case var ᴛ when ᴛ == ast.KindEnumDeclaration: {
        if (ast.IsEnumConst(Ꮡnode)) {
            return Ꮡnode;
        }
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }
    default: {
        return Ꮡtx.of(TypeEraserTransformer.ᏑTransformer).Visitor().VisitEachChild(Ꮡnode);
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end tstransforms_package

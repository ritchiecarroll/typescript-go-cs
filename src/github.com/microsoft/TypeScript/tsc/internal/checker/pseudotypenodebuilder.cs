namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using debug = go.github.com.microsoft.TypeScript.tsc.@internal.debug_package;
using nodebuilder = go.github.com.microsoft.TypeScript.tsc.@internal.nodebuilder_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using pseudochecker = go.github.com.microsoft.TypeScript.tsc.@internal.pseudochecker_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class checker_package {

internal static ж<ast.Node> pseudoTypeToNodeWithCheckerFallback⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<pseudochecker.PseudoType> Ꮡt, ж<Type> checkerType) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    if (t.Kind == pseudochecker.PseudoTypeKindInferred) {
        if (!b.ctx.suppressReportInferenceFallback) {
            var errorNodes = t.AsPseudoTypeInferred().ErrorNodes; if (len(errorNodes) > 0) {
                foreach (var (_, n) in range(errorNodes)) {
                    b.ctx.tracker.ReportInferenceFallback(n);
                }
            } else {
                var evalᴛ1 = t.AsPseudoTypeInferred();
                b.ctx.tracker.ReportInferenceFallback(evalᴛ1.Expression);
            }
        }
        var oldSuppress = b.ctx.suppressReportInferenceFallback;
        b.ctx.suppressReportInferenceFallback = true;
        var result = Ꮡb.typeToTypeNode(checkerType);
        b.ctx.suppressReportInferenceFallback = oldSuppress;
        return result;
    } else if (t.Kind == pseudochecker.PseudoTypeKindDirect) {
        var existing = t.AsPseudoTypeDirect().TypeNode;
        if (!b.canReuseExistingJSTypeNode(existing, checkerType)) {
            if (!b.ctx.suppressReportInferenceFallback) {
                b.ctx.tracker.ReportInferenceFallback(existing);
            }
            var oldSuppress = b.ctx.suppressReportInferenceFallback;
            b.ctx.suppressReportInferenceFallback = true;
            var result = Ꮡb.typeToTypeNode(checkerType);
            b.ctx.suppressReportInferenceFallback = oldSuppress;
            return result;
        }
    }
    return Ꮡb.pseudoTypeToNode(Ꮡt);
}

internal static ж<ast.Node> pseudoTypeToNode⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<pseudochecker.PseudoType> Ꮡt) { GoFrame ᒐ = default; try {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    debug.Assert(Ꮡt != nil, "Attempted to serialize nil pseudotype");
    switch (t.Kind) {
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindDirect: {
        return Ꮡb.reuseTypeNode(t.AsPseudoTypeDirect().TypeNode);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindInferred: {
        var inferred = t.AsPseudoTypeInferred();
        var node = inferred.Expression;
        var errorNodes = inferred.ErrorNodes; if (len(errorNodes) > 0) {
            foreach (var (_, n) in range(errorNodes)) {
                b.ctx.tracker.ReportInferenceFallback(n);
            }
        } else if (ast.IsEntityNameExpression(node) && ast.IsDeclaration(node.Parent)) {
            b.ctx.tracker.ReportInferenceFallback(node.Parent);
        } else {
            b.ctx.tracker.ReportInferenceFallback(node);
        }
        if (inferred.IsSignatureReturn) {
            return Ꮡb.serializeReturnTypeForSignature(b.ch.getSignatureFromDeclaration(node), false);
        }
        if (ast.IsReturnStatement(node.Parent)) {
            var enclosing = ast.GetContainingFunction(node);
            if (ast.IsAccessor(enclosing)) {
                return Ꮡb.serializeTypeForDeclaration(enclosing, nil, nil, false);
            }
            return Ꮡb.serializeReturnTypeForSignature(b.ch.getSignatureFromDeclaration(enclosing), false);
        }
        if (ast.IsArrowFunction(node.Parent) && (~node.Parent.AsArrowFunction()).Body == node) {
            return Ꮡb.serializeReturnTypeForSignature(b.ch.getSignatureFromDeclaration(node.Parent), false);
        }
        if (ast.IsDeclaration(node.Parent)) {
            return Ꮡb.serializeTypeForDeclaration(node.Parent, nil, nil, false);
        }
        var ty = b.ch.getTypeOfExpression(node);
        return Ꮡb.typeToTypeNode(ty);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindNoResult: {
        var node = t.AsPseudoTypeNoResult().Declaration;
        b.ctx.tracker.ReportInferenceFallback(node);
        if (ast.IsFunctionLike(node) && !ast.IsAccessor(node)) {
            return Ꮡb.serializeReturnTypeForSignature(b.ch.getSignatureFromDeclaration(node), false);
        }
        return Ꮡb.serializeTypeForDeclaration(node, nil, nil, false);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindMaybeConstLocation: {
        var d = t.AsPseudoTypeMaybeConstLocation();
        var isInConstContext = b.ch.isConstContext(d.Node);
        if (!isInConstContext && pseudochecker.IsInConstContext(d.Node)) {
            var contextualType = b.ch.getContextualType(d.Node, ContextFlagsNone);
            var tΔ2 = b.pseudoTypeToType(d.ConstType);
            if (tΔ2 != nil && ((b.ch.instantiateContextualType(contextualType, d.Node, ContextFlagsNone)) is var evalᴛ1 && b.ch.isLiteralOfContextualType(tΔ2, evalᴛ1))) {
                isInConstContext = true;
            }
        }
        if (isInConstContext) {
            return Ꮡb.pseudoTypeToNode(d.ConstType);
        } else {
            return Ꮡb.pseudoTypeToNode(d.RegularType);
        }
        break;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindUnion: {
        ref var res = ref heap<slice<ж<ast.Node>>>(out var Ꮡres);
        bool hasElidedType = default;
        bool hasUndefined = default;
        var members = t.AsPseudoTypeUnion().Types;
        ref var appendTypeNode = ref heap<Action<ж<ast.Node>>>(out var ᏑappendTypeNode);
        appendTypeNode = [GoFunc("(*NodeBuilderImpl).pseudoTypeToNode.func1")] (ж<ast.Node> node) => {
            if (ast.IsUnionTypeNode(node)) {
                foreach (var (_, nodeΔ1) in range(node.AsUnionTypeNode().Types.Nodes)) {
                    ᏑappendTypeNode.ValueSlot(nodeΔ1);
                }
                return;
            }
            if (node.Kind == ast.KindUndefinedKeyword) {
                if (hasUndefined) {
                    return;
                }
                hasUndefined = true;
            }
            Ꮡres.ValueSlot = append(Ꮡres.ValueSlot, node);
        };
        foreach (var (_, m) in range(members)) {
            if (!b.ch.strictNullChecks) {
                if (m.Kind == pseudochecker.PseudoTypeKindUndefined || m.Kind == pseudochecker.PseudoTypeKindNull) {
                    hasElidedType = true;
                    continue;
                }
            }
            appendTypeNode(Ꮡb.pseudoTypeToNode(m));
        }
        if (len(res) == 1) {
            return res[0];
        }
        if (len(res) == 0) {
            if (hasElidedType) {
                return b.f.NewKeywordTypeNode(ast.KindAnyKeyword);
            }
            return b.f.NewKeywordTypeNode(ast.KindNeverKeyword);
        }
        var evalᴛ2 = b.f.NewNodeList(res);
        return b.f.NewUnionTypeNode(evalᴛ2);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindUndefined: {
        if (!b.ch.strictNullChecks) {
            return b.f.NewKeywordTypeNode(ast.KindAnyKeyword);
        }
        return b.f.NewKeywordTypeNode(ast.KindUndefinedKeyword);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindNull: {
        if (!b.ch.strictNullChecks) {
            return b.f.NewKeywordTypeNode(ast.KindAnyKeyword);
        }
        var evalᴛ3 = b.f.NewKeywordExpression(ast.KindNullKeyword);
        return b.f.NewLiteralTypeNode(evalᴛ3);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindAny: {
        return b.f.NewKeywordTypeNode(ast.KindAnyKeyword);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindString: {
        return b.f.NewKeywordTypeNode(ast.KindStringKeyword);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindNumber: {
        return b.f.NewKeywordTypeNode(ast.KindNumberKeyword);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindBigInt: {
        return b.f.NewKeywordTypeNode(ast.KindBigIntKeyword);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindBoolean: {
        return b.f.NewKeywordTypeNode(ast.KindBooleanKeyword);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindFalse: {
        var evalᴛ4 = b.f.NewKeywordExpression(ast.KindFalseKeyword);
        return b.f.NewLiteralTypeNode(evalᴛ4);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindTrue: {
        var evalᴛ5 = b.f.NewKeywordExpression(ast.KindTrueKeyword);
        return b.f.NewLiteralTypeNode(evalᴛ5);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindSingleCallSignature: {
        var d = t.AsPseudoTypeSingleCallSignature();
        var signature = b.ch.getSignatureFromDeclaration(d.Signature);
        var expandedParams = b.ch.getExpandedParameters(signature, true)[0];
        var cleanup = Ꮡb.enterNewScope(d.Signature, expandedParams, signature.typeParameters, signature.parameters, signature.mapper);
        var cleanupʗ1 = cleanup;
        defer(cleanupʗ1, ref ᒐ);
        ж<ast.NodeList> typeParams = default;
        if (len(d.TypeParameters) > 0) {
            var res = new slice<ж<ast.Node>>(0, len(d.TypeParameters));
            foreach (var (_, tp) in range(d.TypeParameters)) {
                res = append(res, Ꮡb.reuseNode(tp.of(ast.TypeParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()));
            }
            typeParams = b.f.NewNodeList(res);
        }
        var @params = Ꮡb.pseudoParametersToNodeList(d.Parameters);
        var returnType = Ꮡb.pseudoTypeToNode(d.ReturnType);
        return b.f.NewFunctionTypeNode(typeParams, @params, returnType);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindTuple: {
        slice<ж<ast.Node>> res = default;
        var elements = t.AsPseudoTypeTuple().Elements;
        foreach (var (_, e) in range(elements)) {
            res = append(res, Ꮡb.pseudoTypeToNode(e));
        }
        var evalᴛ6 = b.f.NewNodeList(res);
        var result = b.f.NewTupleTypeNode(evalᴛ6);
        b.e.AddEmitFlags(result, printer.EFSingleLine);
        return b.f.NewTypeOperatorNode(ast.KindReadonlyKeyword, result);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindObjectLiteral: {
        var elements = t.AsPseudoTypeObjectLiteral().Elements;
        if (len(elements) == 0) {
            var evalᴛ7 = b.f.NewNodeList(default);
            var resultΔ1 = b.f.NewTypeLiteralNode(evalᴛ7);
            b.e.AddEmitFlags(resultΔ1, printer.EFSingleLine);
            return resultΔ1;
        }
        var isConst = b.ch.isConstContext(elements[0].Name.Parent.Parent);
        var newElements = new slice<ж<ast.Node>>(0, len(elements));

        var restoreObjectLiteralFlags = Ꮡb.saveRestoreFlags();
        b.ctx.flags |= (nodebuilder.Flags)(nodebuilder.FlagsInObjectTypeLiteral);

        foreach (var (_, e) in range(elements)) {
            ж<ast.ModifierList> modifiers = default;
            if (isConst || (e.Kind == pseudochecker.PseudoObjectElementKindPropertyAssignment && e.AsPseudoPropertyAssignment().Readonly)) {
                var evalᴛ8 = b.f.NewModifier(ast.KindReadonlyKeyword);
                modifiers = b.f.NewModifierList(slice<ж<ast.Node>>([evalᴛ8]));
            }
            Action cleanup = default;
            if (e.Kind != pseudochecker.PseudoObjectElementKindPropertyAssignment) {
                var evalᴛ9 = e.Signature();
                var signature = b.ch.getSignatureFromDeclaration(evalᴛ9);
                var expandedParams = b.ch.getExpandedParameters(signature, true)[0];
                cleanup = Ꮡb.enterNewScope(e.Signature(), expandedParams, signature.typeParameters, signature.parameters, signature.mapper);
            }
            ж<ast.Node> newProp = default;
            switch (e.Kind) {
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindMethod: {
                var d = e.AsPseudoObjectMethod();
                ж<ast.NodeList> typeParams = default;
                if (len(d.TypeParameters) > 0) {
                    var res = new slice<ж<ast.Node>>(0, len(d.TypeParameters));
                    foreach (var (_, tp) in range(d.TypeParameters)) {
                        res = append(res, Ꮡb.reuseNode(tp.of(ast.TypeParameterDeclaration.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode()));
                    }
                    typeParams = b.f.NewNodeList(res);
                }
                if (isConst) {
                    var evalᴛ10 = Ꮡb.reuseName(e.Name, false);
                    var evalᴛ11 = Ꮡb.pseudoParametersToNodeList(d.Parameters);
                    var evalᴛ12 = Ꮡb.pseudoTypeToNode(d.ReturnType);
                    var evalᴛ13 = b.f.NewFunctionTypeNode(
                        typeParams,
                        evalᴛ11,
                        evalᴛ12);
                    newProp = b.f.NewPropertySignatureDeclaration(
                        modifiers,
                        evalᴛ10,
                        nil,
                        evalᴛ13,
                        nil);
                    break;
                }
                var evalᴛ14 = Ꮡb.reuseName(e.Name, true);
                var evalᴛ15 = Ꮡb.pseudoParametersToNodeList(d.Parameters);
                var evalᴛ16 = Ꮡb.pseudoTypeToNode(d.ReturnType);
                newProp = b.f.NewMethodSignatureDeclaration(
                    modifiers,
                    evalᴛ14,
                    nil,
                    typeParams,
                    evalᴛ15,
                    evalᴛ16);
                break;
            }
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindPropertyAssignment: {
                var d = e.AsPseudoPropertyAssignment();
                var evalᴛ17 = Ꮡb.reuseName(e.Name, false);
                var evalᴛ18 = Ꮡb.pseudoTypeToNode(d.Type);
                newProp = b.f.NewPropertySignatureDeclaration(
                    modifiers,
                    evalᴛ17,
                    nil,
                    evalᴛ18,
                    nil);
                break;
            }
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindSetAccessor: {
                var d = e.AsPseudoSetAccessor();
                var evalᴛ19 = Ꮡb.reuseName(e.Name, false);
                var evalᴛ20 = Ꮡb.pseudoParameterToNode(d.Parameter);
                var evalᴛ21 = b.f.NewNodeList(slice<ж<ast.Node>>([evalᴛ20]));
                newProp = b.f.NewSetAccessorDeclaration(
                    nil,
                    evalᴛ19,
                    nil,
                    evalᴛ21,
                    nil,
                    nil,
                    nil);
                break;
            }
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindGetAccessor: {
                var d = e.AsPseudoGetAccessor();
                var evalᴛ22 = Ꮡb.reuseName(e.Name, false);
                var evalᴛ23 = Ꮡb.pseudoTypeToNode(d.Type);
                newProp = b.f.NewGetAccessorDeclaration(
                    nil,
                    evalᴛ22,
                    nil,
                    nil,
                    evalᴛ23,
                    nil,
                    nil);
                break;
            }}

            var evalᴛ24 = ast.GetSourceFileOfNode(e.Name);
            if (b.ctx.enclosingFile == evalᴛ24) {
                b.e.SetCommentRange(newProp, e.Name.Parent.Loc);
            }
            newElements = append(newElements, newProp);
            if (cleanup != nil) {
                cleanup();
            }
        }
        restoreObjectLiteralFlags();
        var evalᴛ25 = b.f.NewNodeList(newElements);
        var result = b.f.NewTypeLiteralNode(evalᴛ25);
        if ((nodebuilder.Flags)(b.ctx.flags & nodebuilder.FlagsMultilineObjectLiterals) == 0) {
            b.e.AddEmitFlags(result, printer.EFSingleLine);
        }
        return result;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindStringLiteral || ᴛ == pseudochecker.PseudoTypeKindNumericLiteral || ᴛ == pseudochecker.PseudoTypeKindBigIntLiteral: {
        var source = t.AsPseudoTypeLiteral().Node;
        var evalᴛ26 = Ꮡb.reuseNode(source);
        return b.f.NewLiteralTypeNode(evalᴛ26);
    }
    default: {
        debug.AssertNever(t.Kind, "Unhandled pseudotype kind in pseudotype node construction");
        return default;
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<ast.NodeList> pseudoParametersToNodeList⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, slice<ж<pseudochecker.PseudoParameter>> @params) {
    ref var b = ref Ꮡb.DerefOrNull();

    var res = new slice<ж<ast.Node>>(0, len(@params));
    foreach (var (_, p) in range(@params)) {
        res = append(res, Ꮡb.pseudoParameterToNode(p));
    }
    return b.f.NewNodeList(res);
}

internal static ж<ast.Node> pseudoParameterToNode⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<pseudochecker.PseudoParameter> Ꮡp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var p = ref Ꮡp.DerefOrNull();

    ж<ast.Node> dotDotDot = default;
    ж<ast.Node> questionMark = default;
    if (p.Rest) {
        dotDotDot = b.f.NewToken(ast.KindDotDotDotToken);
    }
    if (p.Optional) {
        questionMark = b.f.NewToken(ast.KindQuestionToken);
    }
    var evalᴛ1 = p.Name.Parent.Symbol();
    var evalᴛ2 = b.parameterToParameterDeclarationName(evalᴛ1, p.Name.Parent);
    var evalᴛ3 = Ꮡb.pseudoTypeToNode(p.Type);
    var parameter = b.f.NewParameterDeclaration(
        nil,
        dotDotDot,
        evalᴛ2,
        questionMark,
        evalᴛ3,
        nil);
    var original = p.Name.Parent; if (ast.IsParameterDeclaration(original)) {
        b.setCommentRange(parameter, original);
    }
    return parameter;
}

internal static bool pseudoTypeEquivalentToType⁔(/*this*/ ref NodeBuilderImpl b, ж<pseudochecker.PseudoType> Ꮡt, ж<Type> Ꮡtype_, bool isOptionalAnnotated, bool reportErrors) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var type_ = ref Ꮡtype_.DerefOrNull();

    if (Ꮡtype_ != nil && b.ch.isErrorType(Ꮡtype_)) {
        return true;
    }
    var typeFromPseudo = b.pseudoTypeToType(Ꮡt);
    if (typeFromPseudo == Ꮡtype_) {
        return true;
    }
    var undefinedStripped = Ꮡtype_;
    if (isOptionalAnnotated) {
        undefinedStripped = b.ch.getTypeWithFacts(Ꮡtype_, TypeFactsNEUndefined);
    }
    if (typeFromPseudo != nil && Ꮡtype_ != nil) {
        if (isOptionalAnnotated) {
            if (undefinedStripped == typeFromPseudo) {
                return true;
            }
            if ((TypeFlags)(typeFromPseudo.flags & TypeFlagsUnion) != 0 && (TypeFlags)(undefinedStripped.flags & TypeFlagsUnion) != 0) {
                if (b.ch.compareTypesIdentical(typeFromPseudo, undefinedStripped) == TernaryTrue) {
                    return true;
                }
            }
        }
        if (b.ch.getRegularTypeOfLiteralType(typeFromPseudo) == b.ch.getRegularTypeOfLiteralType(Ꮡtype_)) {
            return true;
        }
        if ((TypeFlags)(typeFromPseudo.flags & TypeFlagsUnion) != 0 && (TypeFlags)(type_.flags & TypeFlagsUnion) != 0) {
            if (b.ch.compareTypesIdentical(typeFromPseudo, Ꮡtype_) == TernaryTrue) {
                return true;
            }
        }
    }
    switch (t.Kind) {
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindInferred: {
        var errorNodes = t.AsPseudoTypeInferred().ErrorNodes; if (len(errorNodes) > 0) {
            if (reportErrors) {
                foreach (var (_, n) in range(errorNodes)) {
                    b.ctx.tracker.ReportInferenceFallback(n);
                }
            }
            return false;
        }
        if (reportErrors) {
            var evalᴛ1 = t.AsPseudoTypeInferred();
            b.ctx.tracker.ReportInferenceFallback(evalᴛ1.Expression);
        }
        return false;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindObjectLiteral: {
        var pt = t.AsPseudoTypeObjectLiteral();
        if (Ꮡtype_ == nil) {
            return false;
        }
        var targetProps = b.ch.getPropertiesOfType(undefinedStripped);
        nint targetDeclCount = 0;
        foreach (var (_, prop) in range(targetProps)) {
            targetDeclCount += len(prop.Declarations);
        }
        if (len(pt.Elements) != targetDeclCount) {
            return false;
        }
        foreach (var (_, e) in range(pt.Elements)) {
            ж<ast.Symbol> targetProp = default;
            var elemSymbol = e.Name.Parent.Symbol();
            if (elemSymbol != nil) {
                targetProp = b.ch.getPropertyOfType(undefinedStripped, elemSymbol.Name);
            }
            if (targetProp == nil) {
                foreach (var (_, prop) in range(targetProps)) {
                    if (prop.ValueDeclaration != nil && prop.ValueDeclaration.Name() == e.Name) {
                        targetProp = prop;
                        break;
                    }
                }
                if (targetProp == nil) {
                    if (reportErrors) {
                        b.ctx.tracker.ReportInferenceFallback(e.Name.Parent);
                    }
                    return false;
                }
            }
            var targetIsOptional = (ast.SymbolFlags)(targetProp.Flags & ast.SymbolFlagsOptional) != 0;
            if (e.Optional != targetIsOptional) {
                if (reportErrors) {
                    b.ctx.tracker.ReportInferenceFallback(e.Name.Parent);
                }
                return false;
            }
            var propType = b.ch.getTypeOfSymbol(targetProp);
            propType = b.ch.removeMissingType(propType, targetIsOptional);
            switch (e.Kind) {
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindPropertyAssignment: {
                var d = e.AsPseudoPropertyAssignment();
                if (!b.pseudoTypeEquivalentToType(d.Type, propType, e.Optional, false)) {
                    if (reportErrors) {
                        if (d.Type.Kind == pseudochecker.PseudoTypeKindInferred && len(d.Type.AsPseudoTypeInferred().ErrorNodes) > 0) {
                            foreach (var (_, n) in range(d.Type.AsPseudoTypeInferred().ErrorNodes)) {
                                b.ctx.tracker.ReportInferenceFallback(n);
                            }
                        } else if (!isStructuralPseudoType(d.Type)) {
                            b.ctx.tracker.ReportInferenceFallback(e.Name.Parent);
                        }
                    }
                    return false;
                }
                break;
            }
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindMethod: {
                var d = e.AsPseudoObjectMethod();
                var targetSig = b.ch.getSingleCallSignature(propType);
                if (targetSig == nil) {
                    continue;
                }
                var paramEq = b.pseudoParametersEquivalentToParameters(d.Parameters, targetSig, reportErrors, e.Name.Parent);
                if (!paramEq) {
                    return false;
                }
                var targetPredicate = b.ch.getTypePredicateOfSignature(targetSig);
                if (targetPredicate != nil) {
                    if (!b.pseudoReturnTypeMatchesPredicate(d.ReturnType, targetPredicate)) {
                        if (reportErrors) {
                            b.ctx.tracker.ReportInferenceFallback(e.Name.Parent);
                        }
                        return false;
                    }
                } else {
                    var evalᴛ2 = b.ch.getReturnTypeOfSignature(targetSig);
                    if (!b.pseudoTypeEquivalentToType(d.ReturnType, evalᴛ2, false, false)) {
                        if (reportErrors) {
                            b.ctx.tracker.ReportInferenceFallback(e.Name.Parent);
                        }
                        return false;
                    }
                }
                break;
            }
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindGetAccessor: {
                var d = e.AsPseudoGetAccessor();
                if (!b.pseudoTypeEquivalentToType(d.Type, propType, false, false)) {
                    if (reportErrors) {
                        b.ctx.tracker.ReportInferenceFallback(e.Name.Parent);
                    }
                    return false;
                }
                break;
            }
            case var ᴛ2 when ᴛ2 == pseudochecker.PseudoObjectElementKindSetAccessor: {
                var d = e.AsPseudoSetAccessor();
                var writeType = b.ch.getWriteTypeOfSymbol(targetProp);
                if (!b.pseudoTypeEquivalentToType(d.Parameter.Type, writeType, false, false)) {
                    if (reportErrors) {
                        b.ctx.tracker.ReportInferenceFallback(e.Name.Parent);
                    }
                    return false;
                }
                break;
            }}

        }
        return true;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindTuple: {
        var pt = t.AsPseudoTypeTuple();
        if (undefinedStripped == nil || !isTupleType(undefinedStripped)) {
            return false;
        }
        var tupleTarget = undefinedStripped.TargetTupleType();
        if ((ElementFlags)(tupleTarget.combinedFlags & ElementFlagsNonRequired) != 0) {
            return false;
        }
        var elementTypes = b.ch.getTypeArguments(undefinedStripped);
        if (len(pt.Elements) != len(elementTypes)) {
            return false;
        }
        foreach (var (i, elem) in range(pt.Elements)) {
            if (!b.pseudoTypeEquivalentToType(elem, elementTypes[i], false, reportErrors)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindSingleCallSignature: {
        var targetSig = b.ch.getSingleCallSignature(undefinedStripped);
        if (targetSig == nil) {
            return false;
        }
        var pt = t.AsPseudoTypeSingleCallSignature();
        if (len(targetSig.typeParameters) != len(pt.TypeParameters)) {
            if (reportErrors) {
                b.ctx.tracker.ReportInferenceFallback(pt.Signature);
            }
            return false;
        }
        var paramEq = b.pseudoParametersEquivalentToParameters(pt.Parameters, targetSig, reportErrors, pt.Signature);
        if (!paramEq) {
            return false;
        }
        var targetPredicate = b.ch.getTypePredicateOfSignature(targetSig);
        if (targetPredicate != nil) {
            if (!b.pseudoReturnTypeMatchesPredicate(pt.ReturnType, targetPredicate)) {
                if (reportErrors) {
                    b.ctx.tracker.ReportInferenceFallback(pt.Signature);
                }
                return false;
            }
        } else {
            var evalᴛ3 = b.ch.getReturnTypeOfSignature(targetSig);
            if (!b.pseudoTypeEquivalentToType(pt.ReturnType, evalᴛ3, false, reportErrors)) {
                return false;
            }
        }
        return true;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindNoResult: {
        if (reportErrors) {
            var evalᴛ4 = t.AsPseudoTypeNoResult();
            b.ctx.tracker.ReportInferenceFallback(evalᴛ4.Declaration);
        }
        return false;
    }
    default: {
        return false;
    }}

}

internal static bool pseudoParametersEquivalentToParameters⁔(/*this*/ ref NodeBuilderImpl b, slice<ж<pseudochecker.PseudoParameter>> @params, ж<Signature> ᏑtargetSig, bool reportErrors, ж<ast.Node> nonParamErrorLocation) {
    ref var targetSig = ref ᏑtargetSig.DerefOrNull();

    if (targetSig.thisParameter != nil && len(@params) == 0) {
        if (reportErrors) {
            b.ctx.tracker.ReportInferenceFallback(nonParamErrorLocation);
        }
        return false;
    } else if (targetSig.thisParameter != nil && ast.IsThisIdentifier(@params[0].Name)) {
        var targetParam = targetSig.thisParameter;
        var paramType = b.ch.getTypeOfParameter(targetParam);
        if (!b.pseudoTypeEquivalentToType(@params[0].Type, paramType, @params[0].Optional, false)) {
            if (reportErrors) {
                b.ctx.tracker.ReportInferenceFallback(@params[0].Name.Parent);
            }
            return false;
        }
        @params = @params[1..];
    } else if (targetSig.thisParameter != nil) {
        if (reportErrors) {
            b.ctx.tracker.ReportInferenceFallback(nonParamErrorLocation);
        }
        return false;
    }
    if (len(targetSig.parameters) != len(@params)) {
        if (reportErrors) {
            b.ctx.tracker.ReportInferenceFallback(nonParamErrorLocation);
        }
        return false;
    }
    foreach (var (i, p) in range(@params)) {
        var targetParam = targetSig.parameters[i];
        var evalᴛ1 = b.ch.isOptionalParameter(targetParam.ValueDeclaration);
        if (p.Optional != evalᴛ1) {
            if (reportErrors) {
                b.ctx.tracker.ReportInferenceFallback(p.Name.Parent);
            }
            return false;
        }
        var paramType = b.ch.getTypeOfParameter(targetParam);
        if (!b.pseudoTypeEquivalentToType(p.Type, paramType, p.Optional, false)) {
            if (reportErrors) {
                b.ctx.tracker.ReportInferenceFallback(p.Name.Parent);
            }
            return false;
        }
    }
    return true;
}

internal static bool isStructuralPseudoType(ж<pseudochecker.PseudoType> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    switch (t.Kind) {
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindObjectLiteral || ᴛ == pseudochecker.PseudoTypeKindTuple || ᴛ == pseudochecker.PseudoTypeKindSingleCallSignature: {
        return true;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindMaybeConstLocation: {
        var d = t.AsPseudoTypeMaybeConstLocation();
        return isStructuralPseudoType(d.ConstType) || isStructuralPseudoType(d.RegularType);
    }}

    return false;
}

internal static bool pseudoReturnTypeMatchesPredicate⁔(/*this*/ ref NodeBuilderImpl b, ж<pseudochecker.PseudoType> Ꮡrt, ж<TypePredicate> Ꮡpredicate) {
    ref var rt = ref Ꮡrt.DerefOrNull();
    ref var predicate = ref Ꮡpredicate.DerefOrNull();

    if (rt.Kind != pseudochecker.PseudoTypeKindDirect) {
        return false;
    }
    var node = rt.AsPseudoTypeDirect().TypeNode;
    if (!ast.IsTypePredicateNode(node)) {
        return false;
    }
    var tp = node.AsTypePredicateNode();
    var isAsserts = tp.AssertsModifier != nil;
    var predicateIsAsserts = predicate.kind == TypePredicateKindAssertsThis || predicate.kind == TypePredicateKindAssertsIdentifier;
    if (isAsserts != predicateIsAsserts) {
        return false;
    }
    var isThis = ast.IsThisTypeNode(tp.ParameterName);
    var predicateIsThis = predicate.kind == TypePredicateKindThis || predicate.kind == TypePredicateKindAssertsThis;
    if (isThis != predicateIsThis) {
        return false;
    }
    if (!isThis) {
        if (tp.ParameterName.Text() != predicate.parameterName) {
            return false;
        }
    }
    if (predicate.t != nil) {
        if ((~tp).Type == nil) {
            return false;
        }
        var predicateTypeFromNode = b.ch.getTypeFromTypeNode((~tp).Type);
        if (predicateTypeFromNode != predicate.t) {
            if (b.ch.compareTypesIdentical(predicateTypeFromNode, predicate.t) != TernaryTrue) {
                return false;
            }
        }
    } else if ((~tp).Type != nil) {
        return false;
    }
    return true;
}

internal static ж<Type> pseudoTypeToType⁔(/*this*/ ref NodeBuilderImpl b, ж<pseudochecker.PseudoType> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    debug.Assert(Ꮡt != nil, "Attempted to realize nil pseudotype");
    switch (t.Kind) {
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindDirect: {
        var evalᴛ1 = t.AsPseudoTypeDirect();
        return b.ch.getTypeFromTypeNode(evalᴛ1.TypeNode);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindInferred: {
        var node = t.AsPseudoTypeInferred().Expression;
        if (t.AsPseudoTypeInferred().IsSignatureReturn) {
            var evalᴛ2 = b.ch.getSignatureFromDeclaration(node);
            return b.ch.getReturnTypeOfSignature(evalᴛ2);
        }
        var evalᴛ3 = b.ch.getRegularTypeOfExpression(node);
        var ty = b.ch.getWidenedType(evalᴛ3);
        return ty;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindNoResult: {
        return default;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindMaybeConstLocation: {
        var d = t.AsPseudoTypeMaybeConstLocation();
        if (b.ch.isConstContext(d.Node)) {
            return b.pseudoTypeToType(d.ConstType);
        }
        return b.pseudoTypeToType(d.RegularType);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindUnion: {
        slice<ж<Type>> res = default;
        bool hasElidedType = default;
        var members = t.AsPseudoTypeUnion().Types;
        foreach (var (_, m) in range(members)) {
            if (!b.ch.strictNullChecks) {
                if (m.Kind == pseudochecker.PseudoTypeKindUndefined || m.Kind == pseudochecker.PseudoTypeKindNull) {
                    hasElidedType = true;
                    continue;
                }
            }
            var tΔ2 = b.pseudoTypeToType(m);
            if (tΔ2 == nil) {
                return default;
            }
            res = append(res, tΔ2);
        }
        if (len(res) == 1) {
            return res[0];
        }
        if (len(res) == 0) {
            if (hasElidedType) {
                return b.ch.anyType;
            }
            return b.ch.neverType;
        }
        return b.ch.getUnionType(res);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindUndefined: {
        return b.ch.undefinedWideningType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindNull: {
        return b.ch.nullWideningType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindAny: {
        return b.ch.anyType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindString: {
        return b.ch.stringType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindNumber: {
        return b.ch.numberType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindBigInt: {
        return b.ch.bigintType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindBoolean: {
        return b.ch.booleanType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindFalse: {
        return b.ch.falseType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindTrue: {
        return b.ch.trueType;
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindStringLiteral || ᴛ == pseudochecker.PseudoTypeKindNumericLiteral || ᴛ == pseudochecker.PseudoTypeKindBigIntLiteral: {
        var source = t.AsPseudoTypeLiteral().Node;
        return b.ch.getRegularTypeOfExpression(source);
    }
    case var ᴛ when ᴛ == pseudochecker.PseudoTypeKindObjectLiteral || ᴛ == pseudochecker.PseudoTypeKindSingleCallSignature || ᴛ == pseudochecker.PseudoTypeKindTuple: {
        return default;
    }
    default: {
        debug.Fail("Unhandled pseudochecker.PseudoTypeKind in pseudoTypeToType");
        return default;
    }}

}

} // end checker_package

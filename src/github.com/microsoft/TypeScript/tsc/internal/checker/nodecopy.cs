namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using strings = strings_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using nodebuilder = go.github.com.microsoft.TypeScript.tsc.@internal.nodebuilder_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class checker_package {

internal static ж<ast.Node> reuseNode⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<ast.Node> node) {
    if (node == nil) {
        return node;
    }

    return Ꮡb.tryReuseExistingNodeHelper(node);
}

internal static ж<ast.Node> tryJSTypeNodeToTypeNode⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<ast.Node> node) {
    return Ꮡb.reuseNode(node);
}

internal static ж<ast.Node> reuseName⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<ast.Node> node, bool isMethod) {
    ref var b = ref Ꮡb.DerefOrNull();

    var res = Ꮡb.reuseNode(node);
    if (res == nil) {
        return res;
    }

    var (text, ok) = ast.TryGetTextOfPropertyName(res);
    if (!ok) {
        return res;
    }

    propertyNameNodeKind kind = classifyPropertyName(text, ast.IsStringLiteral(res), isMethod);
    if (ast.IsIdentifier(res) && kind == propertyNameNodeKindIdentifier) {
        return res;
    }
    if (ast.IsStringLiteral(res) && kind == propertyNameNodeKindStringLiteral) {
        return res;
    }

    ж<ast.Node> renamed = default;
    switch (kind) {
    case var ᴛ when ᴛ == propertyNameNodeKindIdentifier: {
        renamed = b.newIdentifier(text, nil);
        break;
    }
    case var ᴛ when ᴛ == propertyNameNodeKindStringLiteral: {
        renamed = b.f.NewStringLiteral(text, ast.TokenFlagsNone);
        break;
    }
    default: {
        return res;
    }}

    b.e.SetOriginal(renamed, res);
    return b.setTextRange(renamed, res);
}

internal static partial ж<ast.Node> reuseTypeNode⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<ast.Node> node) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (node == nil) {
        return node;
    }
    var r = Ꮡb.reuseNode(node);
    if (r != nil) {
        if (b.ctx.maxExpansionDepth >= 0 && !b.ctx.canIncreaseExpansionDepth) {
            Ꮡb.walkNodeForExpandability(node);
        }
        return r;
    }
    b.ctx.tracker.ReportInferenceFallback(node);
    var t = b.getTypeFromTypeNode(node, false);
    return Ꮡb.typeToTypeNode(t);
}

internal static void walkNodeForExpandability⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<ast.Node> Ꮡnode) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (b.ctx.canIncreaseExpansionDepth || Ꮡnode == nil) {
        return;
    }
    if (ast.IsTypeReferenceNode(Ꮡnode) || ast.IsExpressionWithTypeArguments(Ꮡnode) || ast.IsTypePredicateNode(Ꮡnode) || ast.IsImportTypeNode(Ꮡnode)) {
        var t = b.getTypeFromTypeNode(Ꮡnode, false);
        if (t != nil) {
            Ꮡb.checkTypeExpandability(t);
            if (b.ctx.canIncreaseExpansionDepth) {
                return;
            }
        }
    }
    node.ForEachChild([GoFunc("(*NodeBuilderImpl).walkNodeForExpandability.func1")] (ж<ast.Node> child) => {
        Ꮡb.walkNodeForExpandability(child);
        return Ꮡb.Value.ctx.canIncreaseExpansionDepth;
    });
}

partial struct recoveryBoundary {
    internal ж<NodeBuilderContext> ctx;
    internal bool hadError;
    internal slice<Action> deferredReports;
    internal nodebuilder.SymbolTracker oldTracker;
    internal slice<ж<TrackedSymbolArgs>> oldTrackedSymbols;
    internal slice<ж<TrackedSymbolArgs>> trackedSymbols;
    internal bool oldEncounteredError;
    internal nint oldApproximateLength;
}

internal static void markError⁔(/*this*/ ref recoveryBoundary b, Action f) {
    b.hadError = true;
    if (f != nil) {
        b.deferredReports = append(b.deferredReports, f);
    }
}

partial struct originalRecoveryScopeState {
    internal nint trackedSymbolsTop;
    internal nint unreportedErrorsTop;
    internal bool hadError;
}

internal static originalRecoveryScopeState startRecoveryScope⁔(/*this*/ ref recoveryBoundary b) {
    nint trackedSymbolsTop = len(b.ctx.trackedSymbols);
    nint unreportedErrorsTop = len(b.deferredReports);
    return new originalRecoveryScopeState(trackedSymbolsTop: trackedSymbolsTop, unreportedErrorsTop: unreportedErrorsTop, hadError: b.hadError);
}

internal static void endRecoveryScope⁔(/*this*/ ref recoveryBoundary b, originalRecoveryScopeState state) {
    b.hadError = state.hadError;
    b.ctx.trackedSymbols = b.ctx.trackedSymbols.slice(0, state.trackedSymbolsTop);
    b.deferredReports = b.deferredReports.slice(0, state.unreportedErrorsTop);
}

partial struct wrappingTracker {
    internal nodebuilder.SymbolTracker wrapped;
    internal ж<recoveryBoundary> bound;
}

internal static partial void PopErrorFallbackNode⁔(/*this*/ ref wrappingTracker w) {
    w.wrapped.PopErrorFallbackNode();
}

internal static partial void PushErrorFallbackNode⁔(/*this*/ ref wrappingTracker w, ж<ast.Node> node) {
    w.wrapped.PushErrorFallbackNode(node);
}

internal static void ReportCyclicStructureError⁔(/*this*/ ref wrappingTracker w) {
    w.bound.markError(w.wrapped.ReportCyclicStructureError);
}

internal static void ReportInaccessibleThisError⁔(/*this*/ ref wrappingTracker w) {
    w.bound.markError(w.wrapped.ReportInaccessibleThisError);
}

internal static void ReportInaccessibleUniqueSymbolError⁔(/*this*/ ref wrappingTracker w) {
    w.bound.markError(w.wrapped.ReportInaccessibleUniqueSymbolError);
}

internal static partial void ReportInferenceFallback⁔(/*this*/ ref wrappingTracker w, ж<ast.Node> node) {
    w.wrapped.ReportInferenceFallback(node);
}

internal static void ReportLikelyUnsafeImportRequiredError⁔(/*this*/ ж<wrappingTracker> Ꮡw, @string specifier, @string symbolName) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.bound.markError([GoFunc("(*wrappingTracker).ReportLikelyUnsafeImportRequiredError.func1")] () => {
        Ꮡw.Value.wrapped.ReportLikelyUnsafeImportRequiredError(specifier, symbolName);
    });
}

internal static void ReportNonSerializableProperty⁔(/*this*/ ж<wrappingTracker> Ꮡw, @string propertyName) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.bound.markError([GoFunc("(*wrappingTracker).ReportNonSerializableProperty.func1")] () => {
        Ꮡw.Value.wrapped.ReportNonSerializableProperty(propertyName);
    });
}

internal static partial void ReportNonlocalAugmentation⁔(/*this*/ ref wrappingTracker w, ж<ast.SourceFile> containingFile, ж<ast.Symbol> parentSymbol, ж<ast.Symbol> augmentingSymbol) {
    w.wrapped.ReportNonlocalAugmentation(containingFile, parentSymbol, augmentingSymbol);
}

internal static void ReportPrivateInBaseOfClassExpression⁔(/*this*/ ж<wrappingTracker> Ꮡw, @string propertyName) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.bound.markError([GoFunc("(*wrappingTracker).ReportPrivateInBaseOfClassExpression.func1")] () => {
        Ꮡw.Value.wrapped.ReportPrivateInBaseOfClassExpression(propertyName);
    });
}

internal static partial void ReportTruncationError⁔(/*this*/ ref wrappingTracker w) {
    w.wrapped.ReportTruncationError();
}

internal static bool TrackSymbol⁔(/*this*/ ref wrappingTracker w, ж<ast.Symbol> symbol, ж<ast.Node> enclosingDeclaration, ast.SymbolFlags meaning) {
    w.bound.trackedSymbols = append(w.bound.trackedSymbols, Ꮡ(new TrackedSymbolArgs(symbol, enclosingDeclaration, meaning)));
    return false;
}

internal static ж<wrappingTracker> newWrappingTracker(nodebuilder.SymbolTracker inner, ж<recoveryBoundary> bound) {
    return Ꮡ(new wrappingTracker(
        wrapped: inner,
        bound: bound
    ));
}

internal static ж<recoveryBoundary> createRecoveryBoundary⁔(/*this*/ ref NodeBuilderImpl b) {
    b.ch.checkNotCanceled();
    var bound = Ꮡ(new recoveryBoundary(ctx: b.ctx, oldTracker: b.ctx.tracker, oldTrackedSymbols: b.ctx.trackedSymbols, oldEncounteredError: b.ctx.encounteredError, oldApproximateLength: b.ctx.approximateLength));
    var evalᴛ1 = newWrappingTracker(b.ctx.tracker, bound);
    var newTracker = NewSymbolTrackerImpl(b.ctx, new wrappingTrackerжSymbolTracker(evalᴛ1));
    b.ctx.tracker = new SymbolTrackerImplжSymbolTracker(newTracker);
    b.ctx.trackedSymbols = default;
    return bound;
}

internal static bool finalizeBoundary⁔(/*this*/ ref NodeBuilderImpl b, ж<recoveryBoundary> Ꮡbound) {
    ref var bound = ref Ꮡbound.DerefOrNull();

    b.ctx.tracker = bound.oldTracker;
    b.ctx.trackedSymbols = bound.oldTrackedSymbols;
    b.ctx.encounteredError = bound.oldEncounteredError;
    b.ctx.approximateLength = bound.oldApproximateLength;

    foreach (var (_, f) in range(bound.deferredReports)) {
        f();
    }
    if (bound.hadError) {
        return false;
    }
    foreach (var (_, a) in range(bound.trackedSymbols)) {
        b.ctx.tracker.TrackSymbol(a.symbol, a.enclosingDeclaration, a.meaning);
    }
    return true;
}

internal static ж<astꓸTypeNode> tryReuseExistingNodeHelper⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<astꓸTypeNode> Ꮡexisting) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var existing = ref Ꮡexisting.DerefOrNull();

    var bound = b.createRecoveryBoundary();
    ж<ast.Node> transformed = default;
    var v = getExistingNodeTreeVisitor(Ꮡb, bound);
    transformed = v.VisitNode(Ꮡexisting);
    if (!b.finalizeBoundary(bound)) {
        return default;
    }
    var evalᴛ1 = existing.Loc.End();
    var evalᴛ2 = existing.Loc.Pos();
    b.ctx.approximateLength += evalᴛ1 - evalᴛ2;
    return transformed;
}

internal static partial @string getModuleSpecifierOverride⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<ast.Node> Ꮡparent, ж<ast.Node> Ꮡlit) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var parent = ref Ꮡparent.DerefOrNull();
    ref var lit = ref Ꮡlit.DerefOrNull();

    var evalᴛ1 = ast.GetSourceFileOfNode(Ꮡlit);
    if (b.ctx.enclosingFile != evalᴛ1) {
        var mode = core.ResolutionModeNone;
        if ((~parent.AsImportTypeNode()).Attributes != nil) {
            (mode, _) = (~parent.AsImportTypeNode()).Attributes.AsImportAttributes().of(ast.ImportAttributes.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).of(ast.NodeDefault.ᏑNode).GetResolutionModeOverride(default);
        }
        @string name = lit.Text();
        @string originalName = name;
        var nodeSymbol = b.tryGetResolvedSymbolFromTypeNode(Ꮡparent);
        var meaning = ast.SymbolFlagsType;
        if (parent.AsImportTypeNode().IsTypeOf) {
            meaning = ast.SymbolFlagsValue;
        }
        ж<ast.Symbol> parentSymbol = default;
        if (nodeSymbol != nil && b.ch.IsSymbolAccessible(nodeSymbol, b.ctx.enclosingDeclaration, meaning, false).Accessibility == printer.SymbolAccessibilityAccessible) {
            parentSymbol = Ꮡb.lookupSymbolChain(nodeSymbol, meaning, true)[0];
        }
        if (parentSymbol != nil && IsExternalModuleSymbol(parentSymbol)) {
            name = Ꮡb.getSpecifierForModuleSymbol(parentSymbol, mode).specifier;
        } else {
            var targetFile = b.ch.getExternalModuleFileFromDeclaration(Ꮡparent);
            if (targetFile != nil) {
                name = Ꮡb.getSpecifierForModuleSymbol((~targetFile).Symbol, mode).specifier;
            }
        }
        if (len(name) > 0 && strings.Contains(name, "/node_modules/")) {
            b.ctx.encounteredError = true;
            b.ctx.tracker.ReportLikelyUnsafeImportRequiredError(name, "");
        }
        if (name != originalName) {
            return name;
        }
    }
    return "";
}

internal static ж<ast.Node> rewriteModuleSpecifier⁔(/*this*/ ж<NodeBuilderImpl> Ꮡb, ж<ast.Node> parent, ж<ast.Node> lit) {
    ref var b = ref Ꮡb.DerefOrNull();

    @string newName = Ꮡb.getModuleSpecifierOverride(parent, lit);
    if (len(newName) == 0) {
        return lit;
    }
    var res = b.f.NewStringLiteral(newName, ast.TokenFlagsNone);
    b.e.SetOriginal(res, lit);
    return res;
}

internal static ж<ast.Node> getEnclosingDeclarationIgnoringFakeScope⁔(/*this*/ ref NodeBuilderImpl b) {
    var enc = b.ctx.enclosingDeclaration;
    while (enc != nil && b.links.Get(enc).fakeScopeForSignatureDeclaration != nil) {
        enc = enc.Parent;
    }
    return enc;
}

internal static ж<ast.NodeVisitor> getExistingNodeTreeVisitor(ж<NodeBuilderImpl> Ꮡb, ж<recoveryBoundary> bound) {
    ref var b = ref Ꮡb.DerefOrNull();

    ref var visitor = ref heap<ж<ast.NodeVisitor>>(out var Ꮡvisitor);
    [GoFunc("getExistingNodeTreeVisitor.func1")] ж<ast.Node> attachSymbolToLeftmostIdentifier(ж<ast.Node> leftmost, ж<ast.Node> node, ж<ast.Symbol> sym) {
        ref var vis = ref heap<ж<ast.NodeVisitor>>(out var Ꮡvis);
        var visitorFunc = [GoFunc("getExistingNodeTreeVisitor.func1.1")] (ж<ast.Node> nodeΔ1) => {
            if (nodeΔ1 == leftmost) {
                ж<Type> type_ = default;
                ж<ast.Node> name = default;
                if (sym != nil) {
                    type_ = Ꮡb.Value.ch.getDeclaredTypeOfSymbol(sym);
                    if ((ast.SymbolFlags)(sym.Flags & ast.SymbolFlagsTypeParameter) != 0) {
                        name = Ꮡb.typeParameterToName(type_).of(ast.Identifier.ᏑPrimaryExpressionBase).of(ast.PrimaryExpressionBase.ᏑMemberExpressionBase).of(ast.MemberExpressionBase.ᏑLeftHandSideExpressionBase).of(ast.LeftHandSideExpressionBase.ᏑUpdateExpressionBase).of(ast.UpdateExpressionBase.ᏑUnaryExpressionBase).of(ast.UnaryExpressionBase.ᏑExpressionBase).of(ast.ExpressionBase.ᏑNodeBase).of(ast.NodeBase.ᏑNodeDefault).AsNode();
                    }
                }
                if (name == nil) {
                    name = Ꮡb.Value.newIdentifier(nodeΔ1.Text(), sym);
                }
                name = Ꮡb.Value.setTextRange(name, nodeΔ1);
                Ꮡb.Value.e.AddEmitFlags(name, printer.EFNoAsciiEscaping);
                return name;
            }
            return Ꮡb.Value.setTextRange(nodeΔ1.VisitEachChild(Ꮡvis.ValueSlot), nodeΔ1);
        };
        Ꮡvis.ValueSlot = ast.NewNodeVisitor(visitorFunc, Ꮡb.Value.f, new ast.NodeVisitorHooks());
        return visitorFunc(node);
    }
    var attachSymbolToLeftmostIdentifierʗ1 = attachSymbolToLeftmostIdentifier;
    [GoFunc("getExistingNodeTreeVisitor.func2")] (bool, ж<ast.Node>, ж<ast.Symbol>) trackExistingEntityName(ж<ast.Node> node, ж<ast.Node> overrideEnclosing) {
        var enclosingDeclaration = Ꮡb.Value.ctx.enclosingDeclaration;
        if (overrideEnclosing != nil) {
            enclosingDeclaration = overrideEnclosing;
        }
        var introducesError = false;
        var leftmost = ast.GetFirstIdentifier(node);
        if (ast.IsInJSFile(node) && (ast.IsExportsIdentifier(leftmost) || ast.IsModuleExportsAccessExpression(leftmost.Parent) || (ast.IsQualifiedName(leftmost.Parent) && ast.IsModuleIdentifier(leftmost.Parent.AsQualifiedName().Left) && ast.IsExportsIdentifier(leftmost.Parent.AsQualifiedName().Right)))) {
            introducesError = true;
            return (introducesError, Ꮡb.Value.setTextRange(Ꮡb.Value.f.DeepCloneNode(node), node), default);
        }
        var meaning = getMeaningOfEntityNameReference(node);
        ж<ast.Symbol> sym = default;
        if (ast.IsThisIdentifier(leftmost)) {
            var evalᴛ1 = Ꮡb.Value.ch.getThisContainer(leftmost, false, false);
            sym = Ꮡb.Value.ch.getSymbolOfDeclaration(evalᴛ1);
            if (Ꮡb.Value.ch.IsSymbolAccessible(sym, leftmost, meaning, false).Accessibility != printer.SymbolAccessibilityAccessible) {
                introducesError = true;
                Ꮡb.Value.ctx.tracker.ReportInaccessibleThisError();
            }
            return (introducesError, attachSymbolToLeftmostIdentifierʗ1(leftmost, node, sym), default);
        }
        sym = Ꮡb.Value.ch.resolveEntityName(leftmost, meaning, true, true, nil);
        if (Ꮡb.Value.ctx.enclosingDeclaration != nil && !(sym != nil && (ast.SymbolFlags)(sym.Flags & ast.SymbolFlagsTypeParameter) != 0)) {
            sym = Ꮡb.Value.ch.getExportSymbolOfValueSymbolIfExported(sym);
            var symAtLocation = Ꮡb.Value.ch.resolveEntityName(leftmost, meaning, true, true, Ꮡb.Value.ctx.enclosingDeclaration);
            if (symAtLocation == Ꮡb.Value.ch.unknownSymbol || (symAtLocation == nil && sym != nil) || (symAtLocation != nil && sym != nil && Ꮡb.Value.ch.getSymbolIfSameReference(Ꮡb.Value.ch.getExportSymbolOfValueSymbolIfExported(symAtLocation), sym) == nil)) {
                if (symAtLocation != Ꮡb.Value.ch.unknownSymbol) {
                    Ꮡb.Value.ctx.tracker.ReportInferenceFallback(node);
                }
                introducesError = true;
                return (introducesError, Ꮡb.Value.setTextRange(Ꮡb.Value.f.DeepCloneNode(node), node), sym);
            } else {
                sym = symAtLocation;
            }
        }

        if (sym != nil) {
            if ((ast.SymbolFlags)(sym.Flags & ast.SymbolFlagsFunctionScopedVariable) != 0 && sym.ValueDeclaration != nil) {
                if (ast.IsPartOfParameterDeclaration(sym.ValueDeclaration) || ast.IsJSDocParameterTag(sym.ValueDeclaration)) {
                    return (introducesError, attachSymbolToLeftmostIdentifierʗ1(leftmost, node, sym), default);
                }
            }
            if ((ast.SymbolFlags)(sym.Flags & ast.SymbolFlagsTypeParameter) == 0 && !ast.IsDeclarationName(node) && Ꮡb.Value.ch.IsSymbolAccessible(sym, enclosingDeclaration, meaning, false).Accessibility != printer.SymbolAccessibilityAccessible) {
                Ꮡb.Value.ctx.tracker.ReportInferenceFallback(node);
                introducesError = true;
            } else {
                Ꮡb.Value.ctx.tracker.TrackSymbol(sym, enclosingDeclaration, meaning);
            }
            return (introducesError, attachSymbolToLeftmostIdentifierʗ1(leftmost, node, sym), default);
        }
        return (introducesError, Ꮡb.Value.setTextRange(Ꮡb.Value.f.DeepCloneNode(node), node), default);
    }
    ref var tryVisitSimpleTypeNode = ref heap<Func<ж<ast.Node>, ж<ast.Node>>>(out var ᏑtryVisitSimpleTypeNode);
    [GoFunc("getExistingNodeTreeVisitor.func3")] ж<ast.Node> tryVisitIndexedAccess(ж<ast.Node> node) {
        var resultObjectType = ᏑtryVisitSimpleTypeNode.ValueSlot(node.AsIndexedAccessTypeNode().ObjectType);
        if (resultObjectType == nil) {
            return default;
        }
        var evalᴛ2 = node.AsIndexedAccessTypeNode();
        var evalᴛ3 = node.AsIndexedAccessTypeNode();
        var evalᴛ4 = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ3.IndexType);
        return Ꮡb.Value.setTextRange(Ꮡb.Value.f.UpdateIndexedAccessTypeNode(evalᴛ2, resultObjectType, evalᴛ4), node);
    }
    [GoFunc("getExistingNodeTreeVisitor.func4")] ж<ast.Node> tryVisitKeyOf(ж<ast.Node> node) {
        var to = node.AsTypeOperatorNode();
        var t = ᏑtryVisitSimpleTypeNode.ValueSlot((~to).Type);
        if (t == nil) {
            return default;
        }
        return Ꮡb.Value.setTextRange(Ꮡb.Value.f.UpdateTypeOperatorNode(to, to.Operator, t), node);
    }
    var trackExistingEntityNameʗ1 = trackExistingEntityName;
    [GoFunc("getExistingNodeTreeVisitor.func5")] ж<ast.Node> tryVisitTypeQuery(ж<ast.Node> node) {
        var (introducesError, exprName, _) = trackExistingEntityNameʗ1(node.AsTypeQueryNode().ExprName, nil);
        if (!introducesError) {
            var evalᴛ5 = node.AsTypeQueryNode();
            var evalᴛ6 = node.AsTypeQueryNode();
            var evalᴛ7 = Ꮡvisitor.ValueSlot.VisitNodes((~evalᴛ6).TypeArguments);
            return Ꮡb.Value.setTextRange(Ꮡb.Value.f.UpdateTypeQueryNode(
                evalᴛ5,
                exprName,
                evalᴛ7), node);
        }

        var evalᴛ8 = node.AsTypeQueryNode();
        var evalᴛ9 = node.AsTypeQueryNode();
        var evalᴛ10 = Ꮡvisitor.ValueSlot.VisitNodes((~evalᴛ9).TypeArguments);
        var serializedName = Ꮡb.serializeTypeName(evalᴛ8.ExprName, true, evalᴛ10);
        if (serializedName != nil) {
            return Ꮡb.Value.setTextRange(serializedName, node.AsTypeQueryNode().ExprName);
        }
        return default;
    }
    var trackExistingEntityNameʗ2 = trackExistingEntityName;
    [GoFunc("getExistingNodeTreeVisitor.func6")] ж<ast.Node> tryVisitTypeReference(ж<ast.Node> node) {
        if (ast.IsConstTypeReference(node)) {
            return default;
        }
        var s = Ꮡb.Value.tryGetResolvedSymbolFromTypeNode(node);
        if (s == nil) {
            return default;
        }
        if ((ast.SymbolFlags)(s.Flags & ast.SymbolFlagsTypeParameter) != 0) {
            var declaredType = Ꮡb.Value.ch.getDeclaredTypeOfSymbol(s);
            if (Ꮡb.Value.ctx.mapper != nil && getMappedType(declaredType, Ꮡb.Value.ctx.mapper) != declaredType) {
                return default;
            }
        }
        if (!Ꮡb.Value.canReuseExistingJSTypeNode(node, Ꮡb.Value.getTypeFromTypeNode(node, false))) {
            return default;
        }
        var (introducesError, newName, _) = trackExistingEntityNameʗ2(node.AsTypeReferenceNode().TypeName, nil);
        if (!introducesError) {
            var evalᴛ11 = node.AsTypeReferenceNode();
            var typeArguments = Ꮡvisitor.ValueSlot.VisitNodes((~evalᴛ11).TypeArguments);
            var evalᴛ12 = node.AsTypeReferenceNode();
            return Ꮡb.Value.setTextRange(Ꮡb.Value.f.UpdateTypeReferenceNode(
                evalᴛ12,
                newName,
                typeArguments), node);
        } else {
            var evalᴛ13 = node.AsTypeReferenceNode();
            var evalᴛ14 = node.AsTypeReferenceNode();
            var evalᴛ15 = Ꮡvisitor.ValueSlot.VisitNodes((~evalᴛ14).TypeArguments);
            var serializedName = Ꮡb.serializeTypeName(evalᴛ13.TypeName, false, evalᴛ15);
            if (serializedName != nil) {
                return Ꮡb.Value.setTextRange(serializedName, node.AsTypeReferenceNode().TypeName);
            }
            return default;
        }
    }
    var tryVisitIndexedAccessʗ1 = tryVisitIndexedAccess;
    var tryVisitKeyOfʗ1 = tryVisitKeyOf;
    var tryVisitTypeQueryʗ1 = tryVisitTypeQuery;
    var tryVisitTypeReferenceʗ1 = tryVisitTypeReference;
    tryVisitSimpleTypeNode = [GoFunc("getExistingNodeTreeVisitor.func7")] (ж<ast.Node> node) => {
        var innerNode = ast.SkipParentheses(node);
        switch (innerNode.Kind) {
        case var ᴛ when ᴛ == ast.KindTypeReference: {
            return tryVisitTypeReferenceʗ1(innerNode);
        }
        case var ᴛ when ᴛ == ast.KindTypeQuery: {
            return tryVisitTypeQueryʗ1(innerNode);
        }
        case var ᴛ when ᴛ == ast.KindIndexedAccessType: {
            return tryVisitIndexedAccessʗ1(innerNode);
        }
        case var ᴛ when ᴛ == ast.KindTypeOperator: {
            if (innerNode.AsTypeOperatorNode().Operator == ast.KindKeyOfKeyword) {
                return tryVisitKeyOfʗ1(innerNode);
            }
            break;
        }}

        return Ꮡvisitor.ValueSlot.VisitNode(node);
    };
    var trackExistingEntityNameʗ3 = trackExistingEntityName;
    var tryVisitIndexedAccessʗ2 = tryVisitIndexedAccess;
    var tryVisitKeyOfʗ2 = tryVisitKeyOf;
    var tryVisitTypeQueryʗ2 = tryVisitTypeQuery;
    var tryVisitTypeReferenceʗ2 = tryVisitTypeReference;
    [GoFunc("getExistingNodeTreeVisitor.func8")] ж<ast.Node> visitExistingNodeTreeSymbolsWorker(ж<ast.Node> node) {
        var factory = Ꮡb.Value.f;
        if (node.Kind == ast.KindJSDocTypeExpression) {
            var evalᴛ16 = node.AsJSDocTypeExpression();
            return Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ16).Type);
        }
        if (node.Kind == ast.KindJSDocAllType) {
            return factory.NewKeywordTypeNode(ast.KindAnyKeyword);
        }
        if (node.Kind == ast.KindJSDocNullableType) {
            var evalᴛ17 = node.AsJSDocNullableType();
            var unionMembers = slice<ж<ast.Node>>([
                Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ17).Type),
                factory.NewLiteralTypeNode(factory.NewKeywordExpression(ast.KindNullKeyword))
            ]);
            return factory.NewUnionTypeNode(factory.NewNodeList(unionMembers));
        }
        if (node.Kind == ast.KindJSDocOptionalType) {
            var evalᴛ18 = node.AsJSDocOptionalType();
            var unionMembers = slice<ж<ast.Node>>([
                Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ18).Type),
                factory.NewKeywordTypeNode(ast.KindUndefinedKeyword)
            ]);
            return factory.NewUnionTypeNode(factory.NewNodeList(unionMembers));
        }
        if (node.Kind == ast.KindJSDocNonNullableType) {
            var evalᴛ19 = node.AsJSDocNonNullableType();
            return Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ19).Type);
        }
        if (node.Kind == ast.KindJSDocVariadicType) {
            var evalᴛ20 = node.AsJSDocVariadicType();
            return factory.NewArrayTypeNode(Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ20).Type));
        }
        if (node.Kind == ast.KindJSDocTypeLiteral) {
            slice<ж<ast.Node>> members = default;
            foreach (var (_, t) in range(node.AsJSDocTypeLiteral().JSDocPropertyTags)) {
                if (t.Kind != ast.KindJSDocPropertyTag && t.Kind != ast.KindJSDocParameterTag) {
                    continue;
                }
                var n = t.Name();
                ж<ast.Node> targetName = default;
                if (ast.IsIdentifier(n)) {
                    targetName = n;
                } else {
                    targetName = n.AsQualifiedName().Right;
                }
                var name = Ꮡvisitor.ValueSlot.VisitNode(targetName);
                var shouldBeOptional = t.AsJSDocParameterOrPropertyTag().IsBracketed || (t.TypeExpression() != nil && t.TypeExpression().Kind == ast.KindJSDocOptionalType);
                ж<ast.Node> question = default;
                if (shouldBeOptional) {
                    question = factory.NewToken(ast.KindQuestionToken);
                }
                var evalᴛ21 = t.TypeExpression();
                var ty = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ21);

                members = append(members, factory.NewPropertySignatureDeclaration(nil, name, question, ty, nil));
            }
            return factory.NewTypeLiteralNode(factory.NewNodeList(members));
        }

        if (ast.IsTypeReferenceNode(node) && ast.IsIdentifier(node.AsTypeReferenceNode().TypeName) && (~node.AsTypeReferenceNode().TypeName.AsIdentifier()).Text == ""u8) {
            var replacement = factory.NewKeywordTypeNode(ast.KindAnyKeyword);
            Ꮡb.Value.e.SetOriginal(replacement, node);
            return replacement;
        }
        if (ast.IsThisTypeNode(node)) {
            return node;
        }
        if (ast.IsTypeParameterDeclaration(node)) {
            var (_, newName, _) = trackExistingEntityNameʗ3(node.Name(), nil);
            var evalᴛ22 = node.AsTypeParameterDeclaration();
            var evalᴛ23 = node.Modifiers();
            var evalᴛ24 = Ꮡvisitor.ValueSlot.VisitModifiers(evalᴛ23);
            var evalᴛ25 = node.AsTypeParameterDeclaration();
            var evalᴛ26 = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ25.Constraint);
            var evalᴛ27 = node.AsTypeParameterDeclaration();
            var evalᴛ28 = Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ27).Expression);
            var evalᴛ29 = node.AsTypeParameterDeclaration();
            return factory.UpdateTypeParameterDeclaration(
                evalᴛ22,
                evalᴛ24,
                newName,
                evalᴛ26,
                evalᴛ28,
                Ꮡvisitor.ValueSlot.VisitNode(evalᴛ29.DefaultType));
        }
        if (ast.IsIndexedAccessTypeNode(node)) {
            var result = tryVisitIndexedAccessʗ2(node);
            if (result != nil) {
                return result;
            }
            bound.Value.markError(default);
            return node;
        }
        if (ast.IsTypeReferenceNode(node)) {
            var result = tryVisitTypeReferenceʗ2(node);
            if (result != nil) {
                return result;
            }
            bound.Value.markError(default);
            return node;
        }
        if (ast.IsTypeQueryNode(node)) {
            var result = tryVisitTypeQueryʗ2(node);
            if (result != nil) {
                return result;
            }
            bound.Value.markError(default);
            return node;
        }
        if (ast.IsTypeOperatorNode(node)) {
            if (node.AsTypeOperatorNode().Operator == ast.KindUniqueKeyword && (~node.AsTypeOperatorNode()).Type.Kind == ast.KindSymbolKeyword) {
                var nonFakeEnclosing = Ꮡb.Value.getEnclosingDeclarationIgnoringFakeScope();
                var nonFakeEnclosingʗ1 = nonFakeEnclosing;
                var sameScope = ast.FindAncestor(node, [GoFunc("getExistingNodeTreeVisitor.func8.1")] (ж<ast.Node> a) => a == nonFakeEnclosingʗ1);
                if (sameScope == nil) {
                    bound.Value.markError(default);
                    return node;
                }
            } else if (node.AsTypeOperatorNode().Operator == ast.KindKeyOfKeyword) {
                var result = tryVisitKeyOfʗ2(node);
                if (result != nil) {
                    return result;
                }
                bound.Value.markError(default);
                return node;
            }
        }
        if (ast.IsLiteralImportTypeNode(node)) {
            if ((~node.AsImportTypeNode()).Attributes != nil && (~node.AsImportTypeNode()).Attributes.AsImportAttributes().Token == ast.KindAssertKeyword) {
                bound.Value.markError(default);
                return node;
            }
            var t = Ꮡb.Value.getTypeFromTypeNode(node, true);
            if (t == nil) {
                bound.Value.markError(default);
                return node;
            }
            if (ast.IsInJSFile(node)) {
            }
            var originalSpec = node.AsImportTypeNode().Argument.AsLiteralTypeNode().Literal;
            var specifier = Ꮡb.rewriteModuleSpecifier(node, originalSpec);
            if (originalSpec == specifier) {
                specifier = Ꮡvisitor.ValueSlot.VisitNode(specifier);
            }
            var arg = node.AsImportTypeNode().Argument;
            if (specifier != originalSpec) {
                arg = factory.NewLiteralTypeNode(specifier);
            }
            var evalᴛ30 = node.AsImportTypeNode();
            var evalᴛ31 = node.AsImportTypeNode();
            var evalᴛ32 = node.AsImportTypeNode();
            var evalᴛ33 = Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ32).Attributes);
            var evalᴛ34 = node.AsImportTypeNode();
            var evalᴛ35 = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ34.Qualifier);
            var evalᴛ36 = node.AsImportTypeNode();
            var evalᴛ37 = Ꮡvisitor.ValueSlot.VisitNodes((~evalᴛ36).TypeArguments);
            return factory.UpdateImportTypeNode(
                evalᴛ30,
                evalᴛ31.IsTypeOf,
                arg,
                evalᴛ33,
                evalᴛ35,
                evalᴛ37);
        }
        if (node.Name() != nil && node.Name().Kind == ast.KindComputedPropertyName && !Ꮡb.Value.ch.hasLateBindableName(node)) {
            if (!ast.HasDynamicName(node)) {
                return Ꮡvisitor.ValueSlot.VisitEachChild(node);
            }
            var shouldRemoveDeclaration = !(((nodebuilder.InternalFlags)(Ꮡb.Value.ctx.internalFlags & nodebuilder.InternalFlagsAllowUnresolvedNames) != 0) && ast.IsEntityNameExpression((~node.Name().AsComputedPropertyName()).Expression) && ((TypeFlags)(Ꮡb.Value.ch.checkComputedPropertyName(node.Name()).flags & TypeFlagsAny) != 0));
            if (shouldRemoveDeclaration) {
                return default;
            }
        }
        if ((ast.IsFunctionLike(node) && node.Type() == nil) || (ast.IsPropertyDeclaration(node) && node.Type() == nil && node.Initializer() == nil) || (ast.IsPropertySignatureDeclaration(node) && node.Type() == nil && node.Initializer() == nil) || (ast.IsParameterDeclaration(node) && node.Type() == nil && node.Initializer() == nil)) {
            var visited = Ꮡvisitor.ValueSlot.VisitEachChild(node);
            if (visited == node) {
                visited = Ꮡb.Value.setTextRange(node.Clone(new ast.NodeFactoryжNodeFactoryCoercible(factory)), node);
            }
            node = visited;
            var newType = factory.NewKeywordTypeNode(ast.KindAnyKeyword);
            switch (node.Kind) {
            case var ᴛ when ᴛ == ast.KindPropertyDeclaration: {
                return factory.UpdatePropertyDeclaration(
                    node.AsPropertyDeclaration(),
                    node.Modifiers(),
                    node.Name(),
                    node.PostfixToken(),
                    newType,
                    nil);
            }
            case var ᴛ when ᴛ == ast.KindPropertySignature: {
                return factory.UpdatePropertySignatureDeclaration(
                    node.AsPropertySignatureDeclaration(),
                    node.Modifiers(),
                    node.Name(),
                    node.PostfixToken(),
                    newType,
                    nil);
            }
            case var ᴛ when ᴛ == ast.KindParameter: {
                var evalᴛ38 = node.AsParameterDeclaration();
                var evalᴛ39 = node.AsParameterDeclaration();
                var evalᴛ40 = node.Name();
                var evalᴛ41 = node.AsParameterDeclaration();
                return factory.UpdateParameterDeclaration(
                    evalᴛ38,
                    nil,
                    evalᴛ39.DotDotDotToken,
                    evalᴛ40,
                    (~evalᴛ41).QuestionToken,
                    newType,
                    nil);
            }
            case var ᴛ when ᴛ == ast.KindMethodSignature: {
                var evalᴛ42 = node.AsMethodSignatureDeclaration();
                var evalᴛ43 = node.Modifiers();
                var evalᴛ44 = node.Name();
                var evalᴛ45 = node.AsMethodSignatureDeclaration();
                var evalᴛ46 = node.AsMethodSignatureDeclaration();
                var evalᴛ47 = node.AsMethodSignatureDeclaration();
                return factory.UpdateMethodSignatureDeclaration(
                    evalᴛ42,
                    evalᴛ43,
                    evalᴛ44,
                    (~evalᴛ45).PostfixToken,
                    (~evalᴛ46).TypeParameters,
                    (~evalᴛ47).Parameters,
                    newType);
            }
            case var ᴛ when ᴛ == ast.KindCallSignature: {
                var evalᴛ48 = node.AsCallSignatureDeclaration();
                var evalᴛ49 = node.AsCallSignatureDeclaration();
                var evalᴛ50 = node.AsCallSignatureDeclaration();
                return factory.UpdateCallSignatureDeclaration(
                    evalᴛ48,
                    (~evalᴛ49).TypeParameters,
                    (~evalᴛ50).Parameters,
                    newType);
            }
            case var ᴛ when ᴛ == ast.KindJSDocSignature: {
                var evalᴛ51 = node.AsJSDocSignature();
                var evalᴛ52 = node.AsJSDocSignature();
                var evalᴛ53 = node.AsJSDocSignature();
                return factory.UpdateJSDocSignature(
                    evalᴛ51,
                    (~evalᴛ52).TypeParameters,
                    (~evalᴛ53).Parameters,
                    newType);
            }
            case var ᴛ when ᴛ == ast.KindConstructSignature: {
                var evalᴛ54 = node.AsConstructSignatureDeclaration();
                var evalᴛ55 = node.AsConstructSignatureDeclaration();
                var evalᴛ56 = node.AsConstructSignatureDeclaration();
                return factory.UpdateConstructSignatureDeclaration(
                    evalᴛ54,
                    (~evalᴛ55).TypeParameters,
                    (~evalᴛ56).Parameters,
                    newType);
            }
            case var ᴛ when ᴛ == ast.KindIndexSignature: {
                return factory.UpdateIndexSignatureDeclaration(
                    node.AsIndexSignatureDeclaration(),
                    node.Modifiers(),
                    (~node.AsIndexSignatureDeclaration()).Parameters,
                    newType);
            }
            case var ᴛ when ᴛ == ast.KindFunctionType: {
                var evalᴛ57 = node.AsFunctionTypeNode();
                var evalᴛ58 = node.AsFunctionTypeNode();
                var evalᴛ59 = node.AsFunctionTypeNode();
                return factory.UpdateFunctionTypeNode(
                    evalᴛ57,
                    (~evalᴛ58).TypeParameters,
                    (~evalᴛ59).Parameters,
                    newType);
            }
            case var ᴛ when ᴛ == ast.KindConstructorType: {
                var evalᴛ60 = node.AsConstructorTypeNode();
                var evalᴛ61 = node.Modifiers();
                var evalᴛ62 = node.AsConstructorTypeNode();
                var evalᴛ63 = node.AsConstructorTypeNode();
                return factory.UpdateConstructorTypeNode(
                    evalᴛ60,
                    evalᴛ61,
                    (~evalᴛ62).TypeParameters,
                    (~evalᴛ63).Parameters,
                    newType);
            }}

        }
        if (ast.IsComputedPropertyName(node) && ast.IsEntityNameExpression((~node.AsComputedPropertyName()).Expression)) {
            var (introducesError, result, _) = trackExistingEntityNameʗ3((~node.AsComputedPropertyName()).Expression, nil);
            if (!introducesError) {
                return factory.UpdateComputedPropertyName(node.AsComputedPropertyName(), result);
            } else {
                bound.Value.markError(default);
                return Ꮡvisitor.ValueSlot.VisitEachChild(node);
            }
        }
        if (ast.IsTypePredicateNode(node)) {
            ж<ast.Node> parameterName = default;
            if (ast.IsIdentifier(node.AsTypePredicateNode().ParameterName)) {
                var (introducesError, result, _) = trackExistingEntityNameʗ3(node.AsTypePredicateNode().ParameterName, nil);
                if (introducesError) {
                    bound.Value.markError(default);
                }
                parameterName = result;
            } else {
                parameterName = node.AsTypePredicateNode().ParameterName.Clone(new ast.NodeFactoryжNodeFactoryCoercible(factory));
            }
            var evalᴛ64 = node.AsTypePredicateNode();
            var evalᴛ65 = node.AsTypePredicateNode();
            var evalᴛ66 = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ65.AssertsModifier);
            var evalᴛ67 = node.AsTypePredicateNode();
            return factory.UpdateTypePredicateNode(
                evalᴛ64,
                evalᴛ66,
                parameterName,
                Ꮡvisitor.ValueSlot.VisitNode((~evalᴛ67).Type));
        }
        if (ast.IsConditionalTypeNode(node)) {
            var evalᴛ68 = node.AsConditionalTypeNode();
            var checkType = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ68.CheckType);
            var dispose = Ꮡb.enterNewScope(node, default, Ꮡb.Value.ch.getInferTypeParameters(node), default, nil);
            var evalᴛ69 = node.AsConditionalTypeNode();
            var extendsType = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ69.ExtendsType);
            var evalᴛ70 = node.AsConditionalTypeNode();
            var trueType = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ70.TrueType);
            dispose();
            var evalᴛ71 = node.AsConditionalTypeNode();
            var falseType = Ꮡvisitor.ValueSlot.VisitNode(evalᴛ71.FalseType);
            return factory.UpdateConditionalTypeNode(
                node.AsConditionalTypeNode(),
                checkType,
                extendsType,
                trueType,
                falseType);
        }

        if (ast.IsTupleTypeNode(node) || ((nodebuilder.Flags)(Ꮡb.Value.ctx.flags & nodebuilder.FlagsMultilineObjectLiterals) == 0 && ast.IsTypeLiteralNode(node)) || ast.IsMappedTypeNode(node)) {
            var res = Ꮡvisitor.ValueSlot.VisitEachChild(node);
            if (res == node) {
                res = res.Clone(new ast.NodeFactoryжNodeFactoryCoercible(factory));
                res = Ꮡb.Value.setTextRange(res, node);
            }
            Ꮡb.Value.e.AddEmitFlags(res, printer.EFSingleLine);
            return res;
        }

        if (ast.IsStringLiteralLike(node)) {
            var c = node.Clone(new ast.NodeFactoryжNodeFactoryCoercible(Ꮡb.Value.f));
            if (ast.IsStringLiteral(node) && (nodebuilder.Flags)(Ꮡb.Value.ctx.flags & nodebuilder.FlagsUseSingleQuotesForStringLiteralType) != 0 && (ast.TokenFlags)(node.AsStringLiteral().TokenFlags & ast.TokenFlagsSingleQuote) == 0) {
                c.AsStringLiteral().TokenFlags ^= (ast.TokenFlags)(ast.TokenFlagsSingleQuote);
            }
            Ꮡb.Value.e.AddEmitFlags(c, printer.EFNoAsciiEscaping);
            return c;
        }

        return Ꮡvisitor.ValueSlot.VisitEachChild(node);
    }
    var nonLocalNode = true;
    var visitExistingNodeTreeSymbolsWorkerʗ1 = visitExistingNodeTreeSymbolsWorker;


    visitor = ast.NewNodeVisitor([GoFunc("getExistingNodeTreeVisitor.func9")] (ж<ast.Node> node) => {
        if (bound.Value.hadError) {
            return node;
        }
        var recover_ = bound.Value.startRecoveryScope();
        var introducesNewScope = ast.IsFunctionLike(node) || ast.IsMappedTypeNode(node);
        Action exit = default;
        if (introducesNewScope) {
            slice<ж<ast.Symbol>> @params = default;
            slice<ж<Type>> typeParams = default;
            if (ast.IsFunctionLike(node)) {
                var sig = Ꮡb.Value.ch.getSignatureFromDeclaration(node);
                @params = sig.parameters;
                typeParams = sig.typeParameters;
            } else if (ast.IsConditionalTypeNode(node)) {
                typeParams = Ꮡb.Value.ch.getInferTypeParameters(node);
            } else if (ast.IsMappedTypeNode(node)) {
                var evalᴛ72 = node.AsMappedTypeNode();
                var evalᴛ73 = Ꮡb.Value.ch.getSymbolOfDeclaration(evalᴛ72.TypeParameter);
                typeParams = slice<ж<Type>>([Ꮡb.Value.ch.getDeclaredTypeOfTypeParameter(evalᴛ73)]);
            }
            exit = Ꮡb.enterNewScope(node, @params, typeParams, default, nil);
        }
        var result = visitExistingNodeTreeSymbolsWorkerʗ1(node);
        if (exit != nil) {
            exit();
        }

        if (result == node && !ast.NodeIsSynthesized(node)) {
            result = Ꮡb.Value.f.DeepCloneNode(node);
        }

        result = Ꮡb.Value.setTextRange(result, node);

        if (bound.Value.hadError) {
            if (ast.IsTypeNode(node) && !ast.IsTypePredicateNode(node)) {
                bound.Value.endRecoveryScope(recover_);
                var t = Ꮡb.Value.getTypeFromTypeNode(node, false);
                return Ꮡb.typeToTypeNode(t);
            }
            return Ꮡb.Value.setTextRange(node.Clone(new ast.NodeFactoryжNodeFactoryCoercible(Ꮡb.Value.f)), node);
        }

        return result;
    }, b.f, new ast.NodeVisitorHooks(
        VisitNodes: [GoFunc("getExistingNodeTreeVisitor.func10")] (ж<ast.NodeList> nodes, ж<ast.NodeVisitor> v) => {
            var res = v.VisitNodes(nodes);
            if (nonLocalNode && res != nil) {
                if (res == nodes) {
                    res = nodes.Clone(new ast.NodeFactoryжNodeFactoryCoercible(Ꮡb.Value.f));
                }
                res.Loc = core.NewTextRange(-1, -1);
            }
            return res;
        },
        VisitNode: [GoFunc("getExistingNodeTreeVisitor.func11")] (ж<ast.Node> node, ж<ast.NodeVisitor> v) => {
            var oldNonLocalNode = nonLocalNode;
            nonLocalNode = Ꮡb.Value.ctx.enclosingFile == nil || Ꮡb.Value.ctx.enclosingFile != ast.GetSourceFileOfNode(Ꮡb.Value.e.MostOriginal(node));
            var res = v.VisitNode(node);
            nonLocalNode = oldNonLocalNode;
            return res;
        }
    ));
    return visitor;
}

} // end checker_package

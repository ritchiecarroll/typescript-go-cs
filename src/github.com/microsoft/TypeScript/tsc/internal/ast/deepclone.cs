namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class ast_package {

internal static ж<NodeVisitor> getDeepCloneVisitor(ж<NodeFactory> f, bool syntheticLocation) {
    ref var visitor = ref heap<ж<NodeVisitor>>(out var Ꮡvisitor);
    visitor = NewNodeVisitor(
        [GoFunc("getDeepCloneVisitor.func1")] (ж<Node> node) => {
            var visited = Ꮡvisitor.ValueSlot.VisitEachChild(node);
            if (visited != node) {
                if (syntheticLocation) {
                    visited.Loc = core.NewTextRange(-1, -1);
                }
                return visited;
            }
            var c = node.Clone(new NodeFactoryжNodeFactoryCoercible(f));
            if (syntheticLocation) {
                c.Loc = core.NewTextRange(-1, -1);
            }
            return c;
        },
        f,
        new NodeVisitorHooks(
            VisitNodes: [GoFunc("getDeepCloneVisitor.func2")] (ж<NodeList> nodes, ж<NodeVisitor> v) => {
                if (nodes == nil) {
                    return default;
                }
                var visited = v.VisitNodes(nodes);
                ж<NodeList> newList = default;
                if (visited != nodes) {
                    newList = visited;
                } else {
                    newList = nodes.Clone(new NodeFactoryжNodeFactoryCoercible(v.Factory));
                }
                if (syntheticLocation) {
                    newList.Loc = core.NewTextRange(-1, -1);
                    if (nodes.HasTrailingComma()) {
                        var evalᴛ1 = len(newList.Nodes);
                        var evalᴛ2 = core.NewTextRange(-2, -2);
                        newList.Nodes[evalᴛ1 - 1].Loc = evalᴛ2;
                    }
                }
                return newList;
            },
            VisitModifiers: [GoFunc("getDeepCloneVisitor.func3")] (ж<ModifierList> nodes, ж<NodeVisitor> v) => {
                if (nodes == nil) {
                    return default;
                }
                var visited = v.VisitModifiers(nodes);
                ж<ModifierList> newList = default;
                if (visited != nodes) {
                    newList = visited;
                } else {
                    newList = nodes.Clone(v.Factory);
                }
                if (syntheticLocation) {
                    newList.Loc = core.NewTextRange(-1, -1);
                    if (nodes.of(ModifierList.ᏑNodeList).HasTrailingComma()) {
                        var evalᴛ3 = len(newList.Nodes);
                        var evalᴛ4 = core.NewTextRange(-2, -2);
                        newList.Nodes[evalᴛ3 - 1].Loc = evalᴛ4;
                    }
                }
                return newList;
            }
        ));
    return visitor;
}

internal static partial ж<Node> DeepCloneNode⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<Node> node) {
    return getDeepCloneVisitor(Ꮡf, true).VisitNode(node);
}

internal static ж<Node> DeepCloneReparse⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (Ꮡnode != nil) {
        Ꮡnode = getDeepCloneVisitor(Ꮡf, false).VisitNode(Ꮡnode); node = ref Ꮡnode.DerefOrNull();
        SetParentInChildren(Ꮡnode);
        node.Flags |= (NodeFlags)(NodeFlagsReparsed);
    }
    return Ꮡnode;
}

internal static ж<ModifierList> DeepCloneReparseModifiers⁔(/*this*/ ж<NodeFactory> Ꮡf, ж<ModifierList> modifiers) {
    return getDeepCloneVisitor(Ꮡf, false).VisitModifiers(modifiers);
}

} // end ast_package

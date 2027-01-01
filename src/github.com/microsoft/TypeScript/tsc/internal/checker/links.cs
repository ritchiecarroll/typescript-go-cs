namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class checker_package {

partial struct nodeLinkStore<V> {
    internal core.PagedLinkStore<V> store;
}

internal static ж<V> Get⁔<V>(/*this*/ ref nodeLinkStore<V> s, ж<ast.Node> node) {
    var evalᴛ1 = ast.GetNodeId(node);
    return s.store.Get((uint64)evalᴛ1);
}

internal static bool Has⁔<V>(/*this*/ ref nodeLinkStore<V> s, ж<ast.Node> node) {
    var evalᴛ1 = ast.GetNodeId(node);
    return s.store.Has((uint64)evalᴛ1);
}

internal static ж<V> TryGet⁔<V>(/*this*/ ref nodeLinkStore<V> s, ж<ast.Node> node) {
    var evalᴛ1 = ast.GetNodeId(node);
    return s.store.TryGet((uint64)evalᴛ1);
}

partial struct symbolArenaLinkStore<V> {
    internal core.PagedLinkStore<ж<V>> store;
    internal core.Arena<V> arena;
}

internal static ж<V> Get⁔<V>(/*this*/ ref symbolArenaLinkStore<V> s, ж<ast.Symbol> symbol) {
    var evalᴛ1 = ast.GetSymbolId(symbol);
    var link = s.store.Get((uint64)evalᴛ1);
    if (link.ValueSlot == nil) {
        link.ValueSlot = s.arena.New();
    }
    return link.ValueSlot;
}

internal static bool Has⁔<V>(/*this*/ ref symbolArenaLinkStore<V> s, ж<ast.Symbol> symbol) {
    return s.TryGet(symbol) != nil;
}

internal static ж<V> TryGet⁔<V>(/*this*/ ref symbolArenaLinkStore<V> s, ж<ast.Symbol> symbol) {
    var evalᴛ1 = ast.GetSymbolId(symbol);
    var link = s.store.TryGet((uint64)evalᴛ1); if (link != nil) {
        return link.ValueSlot;
    }
    return default;
}

} // end checker_package

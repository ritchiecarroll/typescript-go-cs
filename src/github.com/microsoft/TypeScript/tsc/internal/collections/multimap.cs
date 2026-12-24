namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using iter = iter_package;
using maps = maps_package;
using slices = slices_package;

partial class collections_package {

partial struct MultiMap<K, V> {
    public map<K, slice<V>> M;
}

public static ж<MultiMap<K, V>> NewMultiMapWithSizeHint<K, V>(nint hint) {
    return Ꮡ(new MultiMap<K, V>(
        M: new map<K, slice<V>>(hint)
    ));
}

public static ж<MultiMap<K, V>> GroupBy<K, V>(slice<V> items, Func<V, K> groupId) {
    var m = Ꮡ(new MultiMap<K, V>());
    foreach (var (_, vᴛ1) in range(items)) {
        var item = vᴛ1.ΔCopy();

        m.Add(groupId(item), item);
    }
    return m;
}

internal static bool Has⁔<K, V>(/*this*/ ref MultiMap<K, V> s, K key) {
    var (_, ok) = s.M[key, ꟷ];
    return ok;
}

internal static slice<V> Get⁔<K, V>(/*this*/ ref MultiMap<K, V> s, K key) {
    return s.M[key];
}

internal static void Add⁔<K, V>(/*this*/ ref MultiMap<K, V> s, K key, V value) {
    key = key.ΔCopy();
    value = value.ΔCopy();

    if (s.M == nil) {
        s.M = new map<K, slice<V>>();
    }
    s.M[key] = append(s.M[key], value.ΔCopy());
}

internal static void Remove⁔<K, V>(/*this*/ ref MultiMap<K, V> s, K key, V value) {
    key = key.ΔCopy();

    var (values, ok) = s.M[key, ꟷ]; if (ok) {
        nint i = slices.Index(values, value);
        if (i >= 0) {
            if (len(values) == 1) {
                delete(s.M, key);
            } else {
                values = appendꓸꓸꓸ(values.slice(0, i), values.slice(i + 1));
                s.M[key] = values;
            }
        }
    }
}

internal static void RemoveAll⁔<K, V>(/*this*/ ref MultiMap<K, V> s, K key) {
    key = key.ΔCopy();

    delete(s.M, key);
}

internal static nint Len⁔<K, V>(/*this*/ ref MultiMap<K, V> s) {
    return len(s.M);
}

internal static iter.Seq<K> Keys⁔<K, V>(/*this*/ ref MultiMap<K, V> s) {
    return maps.Keys<map<K, slice<V>>, K, slice<V>>(s.M);
}

internal static iter.Seq<slice<V>> Values⁔<K, V>(/*this*/ ref MultiMap<K, V> s) {
    return maps.Values<map<K, slice<V>>, K, slice<V>>(s.M);
}

internal static void Clear⁔<K, V>(/*this*/ ref MultiMap<K, V> s) {
    clear(s.M);
}

} // end collections_package

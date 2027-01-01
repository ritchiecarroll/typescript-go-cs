namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using iter = iter_package;
using sync = sync_package;

partial class collections_package {

partial struct SyncMap<K, V> {
    internal array<K> _ = new(0);
    internal array<V> __ = new(0);
    internal sync.Map m;
}

internal static (V value, bool ok) Load⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs, K key) {
    V value = builtin.GoZero<V>();
    bool ok = default;
    key = key.ΔCopy();

    (var val, ok) = Ꮡs.Ꮡm.Load((key).OrTypedNilOf());
    if (!ok || val == nil) {
        return (value, ok);
    }
    return (val._<V>([]), true);
}

internal static void Store⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs, K key, V value) {
    key = key.ΔCopy();
    value = value.ΔCopy();

    Ꮡs.Ꮡm.Store((key).OrTypedNilOf(), (value).OrTypedNilOf());
}

internal static (V actual, bool loaded) LoadOrStore⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs, K key, V value) {
    V actual = builtin.GoZero<V>();
    bool loaded = default;
    key = key.ΔCopy();
    value = value.ΔCopy();

    (var actualAny, loaded) = Ꮡs.Ꮡm.LoadOrStore((key).OrTypedNilOf(), (value).OrTypedNilOf());
    if (actualAny == nil) {
        return (actual, loaded);
    }

    return (actualAny._<V>([]), loaded);
}

internal static void Delete⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs, K key) {
    key = key.ΔCopy();

    Ꮡs.Ꮡm.Delete((key).OrTypedNilOf());
}

internal static void Clear⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs) {
    Ꮡs.Ꮡm.Clear();
}

internal static void Range⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs, Func<K, V, bool> f) {
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncMap[...]).Range.func1")] (any key, any value) => {
        K k = builtin.GoZero<K>();
        if (key != nil) {
            k = key._<K>([]);
        }

        V v = builtin.GoZero<V>();
        if (value != nil) {
            v = value._<V>([]);
        }

        return f(k, v);
    });
}

internal static nint Size⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs) {
    nint count = 0;
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncMap[...]).Size.func1")] (any _Δp0, any _Δp1) => {
        count++;
        return true;
    });
    return count;
}

internal static map<K, V> ToMap⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs) {
    var m = new map<K, V>(Ꮡs.Size());
    var mʗ1 = m;
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncMap[...]).ToMap.func1")] (any key, any value) => {
        mʗ1[key._<K>([])] = value._<V>([]);
        return true;
    });
    return m;
}

internal static iter.Seq<K> Keys⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs) {
    return [GoFunc("(*SyncMap[...]).Keys.func1")] (Func<K, bool> yield) => {
        Ꮡs.Ꮡm.Range([GoFunc("(*SyncMap[...]).Keys.func1.1")] (any key, any value) => {
            if (!yield(key._<K>([]))) {
                return false;
            }
            return true;
        });
    };
}

internal static ж<SyncMap<K, V>> Clone⁔<K, V>(/*this*/ ж<SyncMap<K, V>> Ꮡs) {
    var clone = Ꮡ(new SyncMap<K, V>());
    var cloneʗ1 = clone;
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncMap[...]).Clone.func1")] (any key, any value) => {
        cloneʗ1.Ꮡm.Store(key, value);
        return true;
    });
    return clone;
}

} // end collections_package

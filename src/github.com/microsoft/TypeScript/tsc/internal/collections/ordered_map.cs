namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using encoding = encoding_package;
using errors = errors_package;
using iter = iter_package;
using maps = maps_package;
using reflect = reflect_package;
using slices = slices_package;
using strconv = strconv_package;
using json = go.github.com.microsoft.TypeScript.tsc.@internal.json_package;
using go.github.com.go_json_experiment.json;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using jsonopts = go.github.com.go_json_experiment.json.@internal.jsonopts_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;

partial class collections_package {

partial struct OrderedMap<K, V> {
    internal noCopy _;
    internal slice<K> keys;
    internal map<K, V> mp;
}

partial struct noCopy {
}

internal static void Lock⁔(/*this*/ ref noCopy _) { }
internal static void Unlock⁔(/*this*/ ref noCopy _) { }

public static ж<OrderedMap<K, V>> NewOrderedMapWithSizeHint<K, V>(nint hint) {
    ref var m = ref heap<OrderedMap<K, V>>(newMapWithSizeHint<K, V>(hint), out var Ꮡm);
    return Ꮡm;
}

internal static OrderedMap<K, V> newMapWithSizeHint<K, V>(nint hint) {
    return new OrderedMap<K, V>(
        keys: new slice<K>(0, hint),
        mp: new map<K, V>(hint)
    );
}

partial struct MapEntry<K, V> {
    public K Key;
    public V Value;
}

public static ж<OrderedMap<K, V>> NewOrderedMapFromList<K, V>(slice<MapEntry<K, V>> items) {
    var mp = NewOrderedMapWithSizeHint<K, V>(len(items));
    foreach (var (_, item) in range(items)) {
        mp.Set(item.Key, item.Value);
    }
    return mp;
}

internal static void Set⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, K key, V value) {
    key = key.ΔCopy();
    value = value.ΔCopy();

    if (m.mp == nil) {
        m.mp = new map<K, V>();
    }

    var (_, ok) = m.mp[key, ꟷ]; if (!ok) {
        m.keys = append(m.keys, key.ΔCopy());
    }
    m.mp[key] = value.ΔCopy();
}

internal static (V, bool) Get⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, K key) {
    var (v, ok) = m.mp[key, builtin.GoZero<V>, ꟷ].ΔCopy();
    return (v, ok);
}

internal static V GetOrZero⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, K key) {
    return m.mp[key, builtin.GoZero<V>].ΔCopy();
}

internal static (K, V, bool) EntryAt⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, nint index) {
    if (index < 0 || index >= len(m.keys)) {
        K zero = builtin.GoZero<K>();
        V zeroV = builtin.GoZero<V>();
        return (zero, zeroV, false);
    }

    var key = m.keys[index].ΔCopy();
    var value = m.mp[key, builtin.GoZero<V>].ΔCopy();
    return (key, value, true);
}

internal static bool Has⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, K key) {
    var (_, ok) = m.mp[key, ꟷ];
    return ok;
}

internal static (V, bool) Delete⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, K key) {
    key = key.ΔCopy();

    var (v, ok) = m.mp[key, builtin.GoZero<V>, ꟷ].ΔCopy();
    if (!ok) {
        V zero = builtin.GoZero<V>();
        return (zero, false);
    }

    delete(m.mp, key);
    nint i = slices.Index(m.keys, key);
    if (i == 0) {
        K zero = builtin.GoZero<K>();
        m.keys[0] = zero.ΔCopy();
        m.keys = m.keys[1..];
    } else {
        nint end = len(m.keys) - 1; if (i == end) {
            K zero = builtin.GoZero<K>();
            m.keys[end] = zero.ΔCopy();
            m.keys = m.keys.slice(0, end);
        } else {
            m.keys = slices.Delete<slice<K>, K>(m.keys, i, i + 1);
        }
    }

    return (v, true);
}

internal static iter.Seq<K> Keys⁔<K, V>(/*this*/ ж<OrderedMap<K, V>> Ꮡm) {
    return [GoFunc("(*OrderedMap[...]).Keys.func1")] (Func<K, bool> yield) => {
        if (Ꮡm == nil) {
            return;
        }

        for (nint i = 0; i < len(Ꮡm.Value.keys); i++) {
            if (!yield(Ꮡm.Value.keys[i])) {
                break;
            }
        }
    };
}

internal static iter.Seq<V> Values⁔<K, V>(/*this*/ ж<OrderedMap<K, V>> Ꮡm) {
    return [GoFunc("(*OrderedMap[...]).Values.func1")] (Func<V, bool> yield) => {
        if (Ꮡm == nil) {
            return;
        }

        for (nint i = 0; i < len(Ꮡm.Value.keys); i++) {
            if (!yield(Ꮡm.Value.mp[Ꮡm.Value.keys[i], builtin.GoZero<V>])) {
                break;
            }
        }
    };
}

internal static iter.Seq2<K, V> Entries⁔<K, V>(/*this*/ ж<OrderedMap<K, V>> Ꮡm) {
    return [GoFunc("(*OrderedMap[...]).Entries.func1")] (Func<K, V, bool> yield) => {
        if (Ꮡm == nil) {
            return;
        }

        for (nint i = 0; i < len(Ꮡm.Value.keys); i++) {
            var key = Ꮡm.Value.keys[i];
            if (!yield(key, Ꮡm.Value.mp[key, builtin.GoZero<V>])) {
                break;
            }
        }
    };
}

internal static void Clear⁔<K, V>(/*this*/ ref OrderedMap<K, V> m) {
    clear(m.keys);
    m.keys = m.keys[..0];
    clear(m.mp);
}

internal static nint Size⁔<K, V>(/*this*/ ж<OrderedMap<K, V>> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }

    return len(m.keys);
}

internal static ж<OrderedMap<K, V>> Clone⁔<K, V>(/*this*/ ж<OrderedMap<K, V>> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return default;
    }

    ref var m2 = ref heap<OrderedMap<K, V>>(m.clone(), out var Ꮡm2);
    return Ꮡm2;
}

internal static OrderedMap<K, V> clone⁔<K, V>(/*this*/ ref OrderedMap<K, V> m) {
    return new OrderedMap<K, V>(
        keys: slices.Clone<slice<K>, K>(m.keys),
        mp: maps.Clone<map<K, V>, K, V>(m.mp)
    );
}

internal static jsonꓸMarshalerTo _ᴛ1ʗ = new OrderedMapжMarshalerTo<@string, @string>(((ж<OrderedMap<@string, @string>>)nil));

internal static error MarshalJSONTo⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, ж<jsontext.Encoder> enc) {
    {
        var err = enc.WriteToken(json.BeginObject); if (err != nil) {
            return err;
        }
    }

    foreach (var (_, vᴛ1) in range(m.keys)) {
        var k = vᴛ1.ΔCopy();

        var (keyString, err) = resolveKeyName(reflect.ValueOf((k.ΔCopy()).OrTypedNilOf()));
        if (err != nil) {
            return err;
        }

        var errΔ1 = json.MarshalEncode(enc, keyString); if (errΔ1 != nil) {
            return errΔ1;
        }

        var errΔ2 = json.MarshalEncode(enc, (m.mp[k, builtin.GoZero<V>].ΔCopy()).OrTypedNilOf()); if (errΔ2 != nil) {
            return errΔ2;
        }
    }

    return enc.WriteToken(json.EndObject);
}

internal static (@string, error) resolveKeyName(reflect.Value k) {
    if (k.Kind() == reflect.String) {
        return (k.String(), default);
    }
    var (tm, ok) = reflect.TypeAssert<encoding.TextMarshaler>(k); if (ok) {
        if (k.Kind() == reflect.Pointer && k.IsNil()) {
            return ("", default);
        }
        var (buf, err) = tm.MarshalText();
        return ((@string)buf, err);
    }
    switch (k.Kind()) {
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        return (strconv.FormatInt(k.Int(), 10), default);
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        return (strconv.FormatUint(k.Uint(), 10), default);
    }}

    throw panic("unexpected map key type");
}

internal static jsonꓸUnmarshalerFrom _ᴛ2ʗ = new OrderedMapжUnmarshalerFrom<@string, @string>(((ж<OrderedMap<@string, @string>>)nil));

internal static error UnmarshalJSONFrom⁔<K, V>(/*this*/ ref OrderedMap<K, V> m, ж<jsontext.Decoder> dec) {
    var (token, err) = dec.ReadToken();
    if (err != nil) {
        return err;
    }
    if (token.Kind() == (rune)'n') {
        return default;
    }
    if (token.Kind() != (rune)'{') {
        return errors.New("cannot unmarshal non-object JSON value into Map");
    }
    while (dec.PeekKind() != (rune)'}') {
        ref var key = ref heap(builtin.GoZero<K>(), out var Ꮡkey);
        ref var value = ref heap(builtin.GoZero<V>(), out var Ꮡvalue);
        var errΔ1 = json.UnmarshalDecode(dec, Ꮡkey); if (errΔ1 != nil) {
            return errΔ1;
        }
        var errΔ2 = json.UnmarshalDecode(dec, Ꮡvalue); if (errΔ2 != nil) {
            return errΔ2;
        }
        m.Set(key, value);
    }
    var (_, errΔ3) = dec.ReadToken(); if (errΔ3 != nil) {
        return errΔ3;
    }
    return default;
}

public static void DiffOrderedMaps<K, V>(ж<OrderedMap<K, V>> m1, ж<OrderedMap<K, V>> m2, Action<K, V> onAdded, Action<K, V> onRemoved, Action<K, V, V> onModified) {
    DiffOrderedMapsFunc(m1, m2, [GoFunc("DiffOrderedMaps[...].func1")] (V a, V b) => AreEqual(a, b), onAdded, onRemoved, onModified);
}

public static void DiffOrderedMapsFunc<K, V>(ж<OrderedMap<K, V>> m1, ж<OrderedMap<K, V>> m2, Func<V, V, bool> equalValues, Action<K, V> onAdded, Action<K, V> onRemoved, Action<K, V, V> onModified) {
    // for k, v2 := range m2.Entries()
    var seqᴛ1 = m2.Entries();
    var rangeᴛ1 = new golib.RangeFuncState();
    seqᴛ1([GoFunc("DiffOrderedMapsFunc[...]-range1")] (K k, V v2) => {
        k = k.ΔCopy();
        v2 = v2.ΔCopy();
        rangeᴛ1.Enter();
        var (_, ok) = m1.Value.Get(k); if (!ok) {
            onAdded(k, v2);
        }
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();
    // for k, v1 := range m1.Entries()
    var seqᴛ2 = m1.Entries();
    var rangeᴛ2 = new golib.RangeFuncState();
    seqᴛ2([GoFunc("DiffOrderedMapsFunc[...]-range2")] (K k, V v1) => {
        k = k.ΔCopy();
        v1 = v1.ΔCopy();
        rangeᴛ2.Enter();
        var (v2, ok) = m2.Value.Get(k); if (ok) {
            if (!equalValues(v1, v2)) {
                onModified(k, v1, v2);
            }
        } else {
            onRemoved(k, v1);
        }
        return rangeᴛ2.Continue();
    });
    rangeᴛ2.Exit();
}

} // end collections_package

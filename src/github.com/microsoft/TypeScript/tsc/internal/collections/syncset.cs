namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using iter = iter_package;

partial class collections_package {

partial struct SyncSet<T> {
    internal SyncMap<T, EmptyStruct> m;
}

internal static bool Has⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs, T key) {
    var (_, ok) = Ꮡs.Ꮡm.Load(key);
    return ok;
}

internal static void Add⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs, T key) {
    Ꮡs.AddIfAbsent(key);
}

internal static bool AddIfAbsent⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs, T key) {
    var (_, loaded) = Ꮡs.Ꮡm.LoadOrStore(key, new EmptyStruct());
    return !loaded;
}

internal static void Delete⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs, T key) {
    Ꮡs.Ꮡm.Delete(key);
}

internal static void Range⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs, Func<T, bool> fn) {
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncSet[...]).Range.func1")] (T key, EmptyStruct value) => fn(key));
}

internal static nint Size⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs) {
    nint count = 0;
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncSet[...]).Size.func1")] (T _Δp0, EmptyStruct _Δp1) => {
        count++;
        return true;
    });
    return count;
}

internal static bool IsEmpty⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs) {
    var empty = true;
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncSet[...]).IsEmpty.func1")] (T _Δp0, EmptyStruct _Δp1) => {
        empty = false;
        return false;
    });

    return empty;
}

internal static slice<T> ToSlice⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs) {
    ref var arr = ref heap<slice<T>>(out var Ꮡarr);
    arr = new slice<T>(0, Ꮡs.Ꮡm.Size());
    Ꮡs.Ꮡm.Range([GoFunc("(*SyncSet[...]).ToSlice.func1")] (T key, EmptyStruct value) => {
        Ꮡarr.ValueSlot = append(Ꮡarr.ValueSlot, key.ΔCopy());
        return true;
    });
    return arr;
}

internal static iter.Seq<T> Keys⁔<T>(/*this*/ ж<SyncSet<T>> Ꮡs) {
    return [GoFunc("(*SyncSet[...]).Keys.func1")] (Func<T, bool> yield) => {
        Ꮡs.Ꮡm.Range([GoFunc("(*SyncSet[...]).Keys.func1.1")] (T key, EmptyStruct value) => {
            if (!yield(key)) {
                return false;
            }
            return true;
        });
    };
}

} // end collections_package

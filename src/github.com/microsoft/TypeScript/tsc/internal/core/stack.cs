namespace go.github.com.microsoft.TypeScript.tsc.@internal;

partial class core_package {

partial struct Stack<T> {
    internal slice<T> data;
}

internal static void Push⁔<T>(/*this*/ ref Stack<T> s, T item) {
    s.data = append(s.data, item.ΔCopy());
}

internal static T Pop⁔<T>(/*this*/ ref Stack<T> s) {
    nint l = len(s.data);
    if (l == 0) {
        throw panic("stack is empty");
    }
    var item = s.data[l - 1].ΔCopy();
    T zero = builtin.GoZero<T>();
    assign(ref s.data[l - 1], zero);
    s.data = s.data.slice(0, l - 1);
    return item;
}

internal static T Peek⁔<T>(/*this*/ ref Stack<T> s) {
    nint l = len(s.data);
    if (l == 0) {
        throw panic("stack is empty");
    }
    return s.data[l - 1].ΔCopy();
}

internal static nint Len⁔<T>(/*this*/ ref Stack<T> s) {
    return len(s.data);
}

} // end core_package

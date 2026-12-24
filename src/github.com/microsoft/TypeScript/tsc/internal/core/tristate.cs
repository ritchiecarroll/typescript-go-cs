namespace go.github.com.microsoft.TypeScript.tsc.@internal;

partial class core_package {

partial struct Tristate /*num:byte*/;

public static Tristate TSUnknown => /* iota */ 0;
public static Tristate TSFalse => 1;
public static Tristate TSTrue => 2;

internal static bool IsTrue⁔(/*this*/ Tristate t) {
    return t == TSTrue;
}

internal static bool IsTrueOrUnknown⁔(/*this*/ Tristate t) {
    return t == TSTrue || t == TSUnknown;
}

internal static bool IsFalse⁔(/*this*/ Tristate t) {
    return t == TSFalse;
}

internal static bool IsFalseOrUnknown⁔(/*this*/ Tristate t) {
    return t == TSFalse || t == TSUnknown;
}

internal static bool IsUnknown⁔(/*this*/ Tristate t) {
    return t == TSUnknown;
}

internal static Tristate DefaultIfUnknown⁔(/*this*/ Tristate t, Tristate value) {
    if (t == TSUnknown) {
        return value;
    }
    return t;
}

internal static error UnmarshalJSON⁔(/*this*/ ref Tristate t, slice<byte> data) {
    var exprᴛ1 = ((sstring)data);
    switch (ᐧ) {
    case {} when exprᴛ1 == "true"u8: {
        t = TSTrue;
        break;
    }
    case {} when exprᴛ1 == "false"u8: {
        t = TSFalse;
        break;
    }
    default: {
        t = TSUnknown;
        break;
    }}

    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Tristate t) {
    switch (t) {
    case var ᴛ when ᴛ == TSTrue: {
        return (slice<byte>("true"u8), default);
    }
    case var ᴛ when ᴛ == TSFalse: {
        return (slice<byte>("false"u8), default);
    }
    default: {
        return (slice<byte>("null"u8), default);
    }}

}

public static Tristate BoolToTristate(bool b) {
    if (b) {
        return TSTrue;
    }
    return TSFalse;
}

} // end core_package

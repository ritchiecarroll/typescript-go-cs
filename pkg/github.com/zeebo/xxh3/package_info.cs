// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
// </ImportedTypeAliases>

using go;
using static go.github.com.zeebo.xxh3_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<Hasher, hash_package.Hash64>(Pointer = true)]
[assembly: GoImplement<Hasher, hash_package.Hash>(Pointer = true)]
[assembly: GoImplement<Hasher128, hash_package.Hash>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Hasher128))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/accum_generic.go", "accum_generic.cs", "7oKCgpSCloKCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgqaCgrqCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgqaClIKCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgqaCgriClIKCgpSCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCgoLKgoKCloKCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgpSCgoKCgpSCgoKUgqaogoKUgoKUgoKUgoKUgoKUgoKUgoKUgoKogoKWgoKCgoKClIKCgpSClIKCgoKClIKCgpSClIKCgoKClIKCgpSClIKCgoKClIKCgpSCpoKCuoKSlIKSlIKSlIKSlIKSlIKSlIKSlIKSpoKUgoKCgoKClIKCgpSClIKCgoKClIKCgpSClIKCgoKClIKCgpSClIKCgoKClIKCgpSCpoKCuIKUgoKClIKCgpSCgoKUgoKClIKCgpSCgoKUgoKClIKCgsyEgoKCgoKCgoKUgoKClIKUgoKCgoKUgoKClIKUgoKCgoKUgoKClIKUgoKCgoKUgoKClIKmuoKSlIKSlIKSlIKSlIKSlIKSlIKSlIKS")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/accum_stubs_other.go", "accum_stubs_other.cs", "AAkagoKCgoKCgpSCgoI=")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/consts.go", "consts.cs", "AA8k")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/hash128.go", "hash128.cs", "AAcQgqiCpqKklJSClIKUlIKUlJSClIKUppSCgoKUlIKUgoKClKaCgraCtoK2poKClIKUppSCgoKClIKCgqiClIKCgqiClIKCgqiClIKCgpSUgpSmlIKUgoKCpoKUgoKCpoKUgoKCpoKUgoKCqIKWgoKClIKCgqiClIKCgqaUgpSmgpTKgoKCgoKCgpSogpSClIKUgpSClA==")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/hash128_seed.go", "hash128_seed.cs", "AAcQgqiCpqKklJSClIKUlIKUlJSClIKUpoKCgoKClJSClIKCgpSmgoK2graCtoKCpoKClIKUppSCgoKClIKCgqiClIKCgqiClIKCgqiClIKCgpSUgpSmlIKUgoKCpoKUgoKCpoKUgoKCpoKUgoKCqIKWgoKClIKCgqiClIKCgoKmlIKUpoKUgoKCpsqCgoKCgoKClKiUorSitKK0orSClA==")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/hash64.go", "hash64.cs", "/IKogqaipJSUgoKCpoKCgoKmgoK2graCtqaCppSCgoKClIKUgpSClKaUgoKCgoKCgpaWgoKolKaUyoKCgoKCgoKUqIKCgpQ=")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/hash64_seed.go", "hash64_seed.cs", "/IKqgqaipJSUgoKCpoKCgoKCpoKCtoK2gramgqaUgoKCgpSClIKUgpSmlIKCgoKCgoKWloKCqJSmlIKCgqbKgoKCgoKCgpSooqKitA==")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/hasher.go", "hasher.cs", "ABEmgpiCqIKCgoKWgoKUqIK4gqqChIKWgoKClK6WmIKCoqqCgqqCgqaEpqKCgqiCgoKCgoKCgpSUgqaCgoKCgqaCgoKCgoKClKaCgrqCgoKmgoKUpoKClISCgoKCgpS4goKCgpSCoqKixpSogoKCpoKClKaCgpSEgoKCgoKUuIKClIKUgpSClIKUorSitKK0osaClA==")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/hasher128.go", "hasher128.cs", "AAocmIKogoKCqIKqgq6WmIKCqoKCqoKCqII=")]
[assembly: GoPositionMap("github.com/zeebo/xxh3@v1.1.0/utils.go", "utils.cs", "ABMeggANNoLugpSCpoKmgqaCpoLKgoKCgoK4hoKCgoKmgoKCgoKCpoKCgoKCgqaCgoKCpoKCgoKCgqaCgg==")]
// </GoSourcePositionMaps>

namespace go.github.com.zeebo;

using static go.github.com.zeebo.xxh3_package;

[GoPackage("xxh3", ImportPath = "github.com/zeebo/xxh3")]
public static partial class xxh3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct ptr {}
    internal partial struct str {}
    [GoValueClone("acc", "buf")] public partial struct Hasher {}
    [GoBoxViews] [GoValueClone("h")] public partial struct Hasher128 {}
    public partial struct Uint128 {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸhash() => builtin.initPackage(typeof(hash_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(xxh3_package.Hasher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class xxh3ᴛHasher;
[GoMethodHost(typeof(xxh3_package.Hasher128)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class xxh3ᴛHasher128;
[GoMethodHost(typeof(xxh3_package.Uint128)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class xxh3ᴛUint128;
[GoMethodHost(typeof(xxh3_package.ptr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class xxh3ᴛptr;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class xxh3ᴛHasher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Hasher h) => xxh3_package.Reset⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetSeed(this ref Hasher h, uint64 seed) => xxh3_package.ResetSeed⁔(ref h, seed);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint BlockSize(this ref Hasher h) => xxh3_package.BlockSize⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size(this ref Hasher h) => xxh3_package.Size⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Sum(this ref Hasher h, slice<byte> b) => xxh3_package.Sum⁔(ref h, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) Write(this ж<Hasher> Ꮡh, slice<byte> buf) => xxh3_package.Write⁔(Ꮡh, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) WriteString(this ж<Hasher> Ꮡh, @string buf) => xxh3_package.WriteString⁔(Ꮡh, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void update(this ж<Hasher> Ꮡh, slice<byte> buf) => xxh3_package.update⁔(Ꮡh, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateString(this ж<Hasher> Ꮡh, @string buf) => xxh3_package.updateString⁔(Ꮡh, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uint64 Sum64(this ref Hasher h) => xxh3_package.Sum64⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Uint128 Sum128(this ref Hasher h) => xxh3_package.Sum128⁔(ref h);
}
partial class xxh3ᴛHasher128 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Hasher128 h) => xxh3_package.Reset⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetSeed(this ref Hasher128 h, uint64 seed) => xxh3_package.ResetSeed⁔(ref h, seed);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint BlockSize(this ref Hasher128 h) => xxh3_package.BlockSize⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size(this ref Hasher128 h) => xxh3_package.Size⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Sum(this ref Hasher128 h, slice<byte> b) => xxh3_package.Sum⁔(ref h, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) Write(this ж<Hasher128> Ꮡh, slice<byte> buf) => xxh3_package.Write⁔(Ꮡh, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) WriteString(this ж<Hasher128> Ꮡh, @string buf) => xxh3_package.WriteString⁔(Ꮡh, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Uint128 Sum128(this ref Hasher128 h) => xxh3_package.Sum128⁔(ref h);
}
partial class xxh3ᴛUint128 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*[16]*/ array<byte> Bytes(this Uint128 u) => xxh3_package.Bytes⁔(u);
}
partial class xxh3ᴛptr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ptr add(this ptr p, ui n) => xxh3_package.add⁔(p, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ptr sub(this ptr p, ui n) => xxh3_package.sub⁔(p, n);
}
// </MethodForwarders>

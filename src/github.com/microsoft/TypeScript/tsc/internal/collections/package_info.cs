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
global using jsonꓸMarshalerTo = go.github.com.go_json_experiment.json_package.MarshalerTo;
global using jsonꓸUnmarshalerFrom = go.github.com.go_json_experiment.json_package.UnmarshalerFrom;
using iter = go.iter_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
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
[assembly: GoImplement<OrderedMap<@string, @string>, go.github.com.go_json_experiment.json_package.MarshalerTo>(Pointer = true)]
[assembly: GoImplement<OrderedMap<@string, @string>, go.github.com.go_json_experiment.json_package.UnmarshalerFrom>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CopyOnWriteSet<>))]
[assembly: GoFieldAccess(typeof(OrderedSet<>))]
[assembly: GoFieldAccess(typeof(Set<>))]
[assembly: GoFieldAccess(typeof(SyncMap<,>))]
[assembly: GoFieldAccess(typeof(SyncSet<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/collections/cow.go", "cow.cs", "AAsggoKogoKosoKmgoKUgpSUrqKCgpAABxCCgqiCroI=", "52-52:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/collections/multimap.go", "multimap.cs", "AAwagsqCgqKUpoKCpoKmsoKUpqKCgoKClILcoqaCpoKmgqaC")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/collections/ordered_map.go", "ordered_map.cs", "ABo8gpaCgqaCAAoWgoKClKiygqaClKiCgqiCqIKCgoKmgoKogoKoooKCgqaChIKCgoKAgoKClLaqgoKCqoKCAAUQgoKCqoKC3oKCgqqCgoIABRCCgoKoooKmqKKCpoKmgtyUgoCCtqSCgqaCpoK4poKClIKClIKUlKSkppSCgoKUipSClIKCgoKUgpSUgpSmgqqCgICAoIKClJCCgICAoIKCgqaUkA==", "130-142:1;148-160:1;165-178:1;296-298:1;302-306:1;307-315:2", "", "194=Clone/1/2/1,Clone/2/2/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/collections/ordered_set.go", "ordered_set.cs", "AAoWgsyCqIKogoKogqqCqIKogg==", "", "", "12=newMapWithSizeHint/1/1/1;43=clone/1/1/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/collections/set.go", "set.cs", "AAoUgsqigpSCpqKClKaipqKClKaigpSmooKUqLKClIKmooKUgqaygpSClIKClKaigpSCgoKUgpSUprKClIKUpqKClIKCpqaigpSCgqamooKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/collections/syncmap.go", "syncmap.cs", "AA0cwoKClKayptKCgqamoqaCpoKCgoKmgoKmvoKCgoKUpoKCkoKUpoKCgoKUyoKCkoKU", "44-56:1;64-67:1;73-76:1;81-88:1;82-87:1.1;93-96:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/collections/syncset.go", "syncset.cs", "AAoSgoKmgqyCgqaCpoIAAhCCgoKClKaCgoKCpqaCgoKCgpSmgoKCgpQ=", "31-33:1;41-44:1;50-53:1;61-64:1;69-76:1;70-75:1.1")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using iter = go.iter_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("collections", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/collections")]
public static partial class collections_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct noCopy {}
    public partial struct CopyOnWriteMap<K, V> {}
    [GoBoxViews] public partial struct CopyOnWriteSet<K> {}
    [GoValueClone("Key", "Value")] public partial struct MapEntry<K, V> {}
    public partial struct MultiMap<K, V> {}
    public partial struct OrderedMap<K, V> {}
    [GoBoxViews] public partial struct OrderedSet<T> {}
    public partial struct Set<T> {}
    [GoBoxViews] public partial struct SyncMap<K, V> {}
    [GoBoxViews] public partial struct SyncSet<T> {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(collections_package.CopyOnWriteMap<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛCopyOnWriteMap;
[GoMethodHost(typeof(collections_package.CopyOnWriteSet<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛCopyOnWriteSet;
[GoMethodHost(typeof(collections_package.MultiMap<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛMultiMap;
[GoMethodHost(typeof(collections_package.OrderedMap<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛOrderedMap;
[GoMethodHost(typeof(collections_package.OrderedSet<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛOrderedSet;
[GoMethodHost(typeof(collections_package.Set<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛSet;
[GoMethodHost(typeof(collections_package.SyncMap<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛSyncMap;
[GoMethodHost(typeof(collections_package.SyncSet<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛSyncSet;
[GoMethodHost(typeof(collections_package.noCopy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class collectionsᴛnoCopy;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class collectionsᴛCopyOnWriteMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (V, bool) Get<K, V>(this ref CopyOnWriteMap<K, V> c, K k) => collections_package.Get⁔<K, V>(ref c, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<K, V>(this ref CopyOnWriteMap<K, V> c, K k) => collections_package.Has⁔<K, V>(ref c, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set<K, V>(this ref CopyOnWriteMap<K, V> c, K k, V v) => collections_package.Set⁔<K, V>(ref c, k, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureOwned<K, V>(this ref CopyOnWriteMap<K, V> c) => collections_package.ensureOwned⁔<K, V>(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action EnterScope<K, V>(this ж<CopyOnWriteMap<K, V>> Ꮡc) => collections_package.EnterScope⁔<K, V>(Ꮡc);
}
partial class collectionsᴛCopyOnWriteSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<K>(this ref CopyOnWriteSet<K> c, K k) => collections_package.Has⁔<K>(ref c, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add<K>(this ref CopyOnWriteSet<K> c, K k) => collections_package.Add⁔<K>(ref c, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action EnterScope<K>(this ж<CopyOnWriteSet<K>> Ꮡc) => collections_package.EnterScope⁔<K>(Ꮡc);
}
partial class collectionsᴛMultiMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<K, V>(this ref MultiMap<K, V> s, K key) => collections_package.Has⁔<K, V>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<V> Get<K, V>(this ref MultiMap<K, V> s, K key) => collections_package.Get⁔<K, V>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add<K, V>(this ref MultiMap<K, V> s, K key, V value) => collections_package.Add⁔<K, V>(ref s, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Remove<K, V>(this ref MultiMap<K, V> s, K key, V value) => collections_package.Remove⁔<K, V>(ref s, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RemoveAll<K, V>(this ref MultiMap<K, V> s, K key) => collections_package.RemoveAll⁔<K, V>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<K, V>(this ref MultiMap<K, V> s) => collections_package.Len⁔<K, V>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<K> Keys<K, V>(this ref MultiMap<K, V> s) => collections_package.Keys⁔<K, V>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<slice<V>> Values<K, V>(this ref MultiMap<K, V> s) => collections_package.Values⁔<K, V>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clear<K, V>(this ref MultiMap<K, V> s) => collections_package.Clear⁔<K, V>(ref s);
}
partial class collectionsᴛOrderedMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set<K, V>(this ref OrderedMap<K, V> m, K key, V value) => collections_package.Set⁔<K, V>(ref m, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (V, bool) Get<K, V>(this ref OrderedMap<K, V> m, K key) => collections_package.Get⁔<K, V>(ref m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static V GetOrZero<K, V>(this ref OrderedMap<K, V> m, K key) => collections_package.GetOrZero⁔<K, V>(ref m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (K, V, bool) EntryAt<K, V>(this ref OrderedMap<K, V> m, nint index) => collections_package.EntryAt⁔<K, V>(ref m, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<K, V>(this ref OrderedMap<K, V> m, K key) => collections_package.Has⁔<K, V>(ref m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (V, bool) Delete<K, V>(this ref OrderedMap<K, V> m, K key) => collections_package.Delete⁔<K, V>(ref m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<K> Keys<K, V>(this ж<OrderedMap<K, V>> Ꮡm) => collections_package.Keys⁔<K, V>(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<V> Values<K, V>(this ж<OrderedMap<K, V>> Ꮡm) => collections_package.Values⁔<K, V>(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq2<K, V> Entries<K, V>(this ж<OrderedMap<K, V>> Ꮡm) => collections_package.Entries⁔<K, V>(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clear<K, V>(this ref OrderedMap<K, V> m) => collections_package.Clear⁔<K, V>(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size<K, V>(this ж<OrderedMap<K, V>> Ꮡm) => collections_package.Size⁔<K, V>(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OrderedMap<K, V>> Clone<K, V>(this ж<OrderedMap<K, V>> Ꮡm) => collections_package.Clone⁔<K, V>(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static OrderedMap<K, V> clone<K, V>(this ref OrderedMap<K, V> m) => collections_package.clone⁔<K, V>(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalJSONTo<K, V>(this ref OrderedMap<K, V> m, ж<jsontext.Encoder> Ꮡenc) => collections_package.MarshalJSONTo⁔<K, V>(ref m, Ꮡenc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSONFrom<K, V>(this ref OrderedMap<K, V> m, ж<jsontext.Decoder> Ꮡdec) => collections_package.UnmarshalJSONFrom⁔<K, V>(ref m, Ꮡdec);
}
partial class collectionsᴛOrderedSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add<T>(this ref OrderedSet<T> s, T value) => collections_package.Add⁔<T>(ref s, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<T>(this ref OrderedSet<T> s, T value) => collections_package.Has⁔<T>(ref s, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Delete<T>(this ref OrderedSet<T> s, T value) => collections_package.Delete⁔<T>(ref s, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<T> Values<T>(this ж<OrderedSet<T>> Ꮡs) => collections_package.Values⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clear<T>(this ref OrderedSet<T> s) => collections_package.Clear⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size<T>(this ж<OrderedSet<T>> Ꮡs) => collections_package.Size⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OrderedSet<T>> Clone<T>(this ref OrderedSet<T> s) => collections_package.Clone⁔<T>(ref s);
}
partial class collectionsᴛSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<T>(this ж<Set<T>> Ꮡs, T key) => collections_package.Has⁔<T>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add<T>(this ref Set<T> s, T key) => collections_package.Add⁔<T>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete<T>(this ref Set<T> s, T key) => collections_package.Delete⁔<T>(ref s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ж<Set<T>> Ꮡs) => collections_package.Len⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<T, EmptyStruct> Keys<T>(this ж<Set<T>> Ꮡs) => collections_package.Keys⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clear<T>(this ж<Set<T>> Ꮡs) => collections_package.Clear⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AddIfAbsent<T>(this ж<Set<T>> Ꮡs, T key) => collections_package.AddIfAbsent⁔<T>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set<T>> Clone<T>(this ж<Set<T>> Ꮡs) => collections_package.Clone⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Union<T>(this ж<Set<T>> Ꮡs, ж<Set<T>> Ꮡother) => collections_package.Union⁔<T>(Ꮡs, Ꮡother);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Set<T>> UnionedWith<T>(this ж<Set<T>> Ꮡs, ж<Set<T>> Ꮡother) => collections_package.UnionedWith⁔<T>(Ꮡs, Ꮡother);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals<T>(this ж<Set<T>> Ꮡs, ж<Set<T>> Ꮡother) => collections_package.ΔEquals⁔<T>(Ꮡs, Ꮡother);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSubsetOf<T>(this ж<Set<T>> Ꮡs, ж<Set<T>> Ꮡother) => collections_package.IsSubsetOf⁔<T>(Ꮡs, Ꮡother);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Intersects<T>(this ж<Set<T>> Ꮡs, ж<Set<T>> Ꮡother) => collections_package.Intersects⁔<T>(Ꮡs, Ꮡother);
}
partial class collectionsᴛSyncMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (V value, bool ok) Load<K, V>(this ж<SyncMap<K, V>> Ꮡs, K key) => collections_package.Load⁔<K, V>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Store<K, V>(this ж<SyncMap<K, V>> Ꮡs, K key, V value) => collections_package.Store⁔<K, V>(Ꮡs, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (V actual, bool loaded) LoadOrStore<K, V>(this ж<SyncMap<K, V>> Ꮡs, K key, V value) => collections_package.LoadOrStore⁔<K, V>(Ꮡs, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete<K, V>(this ж<SyncMap<K, V>> Ꮡs, K key) => collections_package.Delete⁔<K, V>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clear<K, V>(this ж<SyncMap<K, V>> Ꮡs) => collections_package.Clear⁔<K, V>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Range<K, V>(this ж<SyncMap<K, V>> Ꮡs, Func<K, V, bool> f) => collections_package.Range⁔<K, V>(Ꮡs, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size<K, V>(this ж<SyncMap<K, V>> Ꮡs) => collections_package.Size⁔<K, V>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<K, V> ToMap<K, V>(this ж<SyncMap<K, V>> Ꮡs) => collections_package.ToMap⁔<K, V>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<K> Keys<K, V>(this ж<SyncMap<K, V>> Ꮡs) => collections_package.Keys⁔<K, V>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SyncMap<K, V>> Clone<K, V>(this ж<SyncMap<K, V>> Ꮡs) => collections_package.Clone⁔<K, V>(Ꮡs);
}
partial class collectionsᴛSyncSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<T>(this ж<SyncSet<T>> Ꮡs, T key) => collections_package.Has⁔<T>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add<T>(this ж<SyncSet<T>> Ꮡs, T key) => collections_package.Add⁔<T>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AddIfAbsent<T>(this ж<SyncSet<T>> Ꮡs, T key) => collections_package.AddIfAbsent⁔<T>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete<T>(this ж<SyncSet<T>> Ꮡs, T key) => collections_package.Delete⁔<T>(Ꮡs, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Range<T>(this ж<SyncSet<T>> Ꮡs, Func<T, bool> fn) => collections_package.Range⁔<T>(Ꮡs, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size<T>(this ж<SyncSet<T>> Ꮡs) => collections_package.Size⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsEmpty<T>(this ж<SyncSet<T>> Ꮡs) => collections_package.IsEmpty⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> ToSlice<T>(this ж<SyncSet<T>> Ꮡs) => collections_package.ToSlice⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<T> Keys<T>(this ж<SyncSet<T>> Ꮡs) => collections_package.Keys⁔<T>(Ꮡs);
}
partial class collectionsᴛnoCopy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Lock(this ref noCopy _) => collections_package.Lock⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Unlock(this ref noCopy _) => collections_package.Unlock⁔(ref _);
}
// </MethodForwarders>

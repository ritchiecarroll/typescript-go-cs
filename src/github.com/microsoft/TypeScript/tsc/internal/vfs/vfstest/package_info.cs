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
using fs = go.io.fs_package;
using fstest = go.testing.fstest_package;
using iter = go.iter_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.vfs.vfstest_package;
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
[assembly: GoImplement<@file, go.io.fs_package.File>(Pointer = true)]
[assembly: GoImplement<MapFS, go.github.com.microsoft.TypeScript.tsc.@internal.vfs.iovfs_package.RealpathFS>(Pointer = true)]
[assembly: GoImplement<MapFS, go.github.com.microsoft.TypeScript.tsc.@internal.vfs.iovfs_package.WritableFS>(Pointer = true)]
[assembly: GoImplement<MapFS, go.io.fs_package.FS>(Pointer = true)]
[assembly: GoImplement<brokenSymlinkError, error>(Pointer = true)]
[assembly: GoImplement<clockImpl, Clock>(Pointer = true)]
[assembly: GoImplement<fileInfo, go.io.fs_package.FileInfo>(Pointer = true)]
[assembly: GoImplement<readDirFile, go.io.fs_package.File>(Pointer = true)]
[assembly: GoImplement<readDirFile, go.io.fs_package.ReadDirFile>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(MapFS))]
[assembly: GoFieldAccess(typeof(go.testing.fstest_package.MapFile))]
[assembly: GoFieldAccess(typeof(sys))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/vfs/vfstest/vfstest.go", "vfstest.cs", "AClcgqaCqIIABhyCAAISgoKUgoKmgqaClLiEgoKigpSCpLS0goLEtoKClIKCgqaCpoKmpoKClN6CooKEgpSqgpSCmoKCpqamgoKClIKmgqbcgqaCpoKCgoKElIKUgoKCgoK4poLcgu6CpoKCpoKAgraAgriCgriCgpSmgqaigqa4lIKClMiCgoKUpoKCpoKCpoKCqICCgpS2goKCgoKCgoKUlIKUhIKCgqaClKaC3AAYEoKmggAPEIIADxCCpoKCgqaCgpKCgpSmpqKClIKCgqakgoSCpgAJFILc3KKClIKClKaCgoKUAAgSooKUpqKClIK4lKKClIKCgoKUgriCgoSmgrjcpqKClIKCgoKUgriCgoKChKaClIKmgoKUgoKm3KaigpSmooKCgoKChJSCpqKCgoKCgoKCpqaigoKCgoKClKaigoKCgpSCgoKClIKmpqKCgoKCgqaigpQ=", "84-98:1;646-662:1", "", "360=Now/1/1/2;474=Sys/1/1/4;574=Now/1/1/2;624=Now/1/1/2")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal.vfs;

using static go.github.com.microsoft.TypeScript.tsc.@internal.vfs.vfstest_package;
using fs = go.io.fs_package;
using fstest = go.testing.fstest_package;
using iter = go.iter_package;
using time = go.time_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("vfstest", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/vfs/vfstest")]
public static partial class vfstest_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct @file {}
    internal partial struct brokenSymlinkError {}
    internal partial struct canonicalPath {}
    internal partial struct clockImpl {}
    internal partial struct fileInfo {}
    internal partial struct readDirFile {}
    internal partial struct sys {}
    public partial interface Clock {}
    [GoBoxViews] public partial struct MapFS {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfs() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfsꓸiovfs() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs.iovfs_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸfs() => builtin.initPackage(typeof(io.fs_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtestingꓸfstest() => builtin.initPackage(typeof(testing.fstest_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(vfstest_package.MapFS)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class vfstestᴛMapFS;
[GoMethodHost(typeof(vfstest_package.brokenSymlinkError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class vfstestᴛbrokenSymlinkError;
[GoMethodHost(typeof(vfstest_package.clockImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class vfstestᴛclockImpl;
[GoMethodHost(typeof(vfstest_package.@file)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class vfstestᴛfile;
[GoMethodHost(typeof(vfstest_package.fileInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class vfstestᴛfileInfo;
[GoMethodHost(typeof(vfstest_package.readDirFile)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class vfstestᴛreadDirFile;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class vfstestᴛMapFS {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static canonicalPath getCanonicalPath(this ref MapFS m, @string p) => vfstest_package.getCanonicalPath⁔(ref m, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (fs.File, error) open(this ref MapFS m, canonicalPath p) => vfstest_package.open⁔(ref m, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error remove(this ref MapFS m, @string path) => vfstest_package.remove⁔(ref m, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<fstest.MapFile>, canonicalPath, error) getFollowingSymlinks(this ref MapFS m, canonicalPath p) => vfstest_package.getFollowingSymlinks⁔(ref m, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<fstest.MapFile>, canonicalPath, error) getFollowingSymlinksWorker(this ref MapFS m, canonicalPath p, canonicalPath symlinkFrom, canonicalPath symlinkTo) => vfstest_package.getFollowingSymlinksWorker⁔(ref m, p, symlinkFrom, symlinkTo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void set(this ref MapFS m, canonicalPath p, ж<fstest.MapFile> Ꮡfile) => vfstest_package.set⁔(ref m, p, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setEntry(this ref MapFS m, @string realpath, canonicalPath canonical, fstest.MapFile @fileʗp) => vfstest_package.setEntry⁔(ref m, realpath, canonical, @fileʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error mkdirAll(this ref MapFS m, @string p, fs.FileMode perm) => vfstest_package.mkdirAll⁔(ref m, p, perm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (fs.File, error) Open(this ж<MapFS> Ꮡm, @string name) => vfstest_package.Open⁔(Ꮡm, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, error) Realpath(this ж<MapFS> Ꮡm, @string name) => vfstest_package.Realpath⁔(Ꮡm, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MkdirAll(this ж<MapFS> Ꮡm, @string path, fs.FileMode perm) => vfstest_package.MkdirAll⁔(Ꮡm, path, perm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddSymlink(this ж<MapFS> Ꮡm, @string path, @string target) => vfstest_package.AddSymlink⁔(Ꮡm, path, target);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteFile(this ж<MapFS> Ꮡm, @string path, @string data, fs.FileMode perm) => vfstest_package.WriteFile⁔(Ꮡm, path, data, perm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AppendFile(this ж<MapFS> Ꮡm, @string path, @string data, fs.FileMode perm) => vfstest_package.AppendFile⁔(Ꮡm, path, data, perm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Remove(this ж<MapFS> Ꮡm, @string path) => vfstest_package.Remove⁔(Ꮡm, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Chtimes(this ж<MapFS> Ꮡm, @string path, time.Time aTime, time.Time mTime) => vfstest_package.Chtimes⁔(Ꮡm, path, aTime, mTime);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, bool) GetTargetOfSymlink(this ж<MapFS> Ꮡm, @string path) => vfstest_package.GetTargetOfSymlink⁔(Ꮡm, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Time GetModTime(this ж<MapFS> Ꮡm, @string path) => vfstest_package.GetModTime⁔(Ꮡm, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq2<@string, ж<fstest.MapFile>> Entries(this ж<MapFS> Ꮡm) => vfstest_package.Entries⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<fstest.MapFile> GetFileInfo(this ж<MapFS> Ꮡm, @string path) => vfstest_package.GetFileInfo⁔(Ꮡm, path);
}
partial class vfstestᴛbrokenSymlinkError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref brokenSymlinkError e) => vfstest_package.Error⁔(ref e);
}
partial class vfstestᴛclockImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Time Now(this ref clockImpl c) => vfstest_package.Now⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration SinceStart(this ref clockImpl c) => vfstest_package.SinceStart⁔(ref c);
}
partial class vfstestᴛfile {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this @file recvᴛ) => vfstest_package.Close⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this @file recvᴛ, slice<byte> arg1ᴛ) => vfstest_package.Read⁔(recvᴛ, arg1ᴛ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (fs.FileInfo, error) Stat(this ref @file f) => vfstest_package.Stat⁔(ref f);
}
partial class vfstestᴛfileInfo {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsDir(this fileInfo recvᴛ) => vfstest_package.IsDir⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Time ModTime(this fileInfo recvᴛ) => vfstest_package.ModTime⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fs.FileMode Mode(this fileInfo recvᴛ) => vfstest_package.Mode⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int64 Size(this fileInfo recvᴛ) => vfstest_package.Size⁔(recvᴛ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Name(this ref fileInfo fi) => vfstest_package.Name⁔(ref fi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Sys(this ref fileInfo fi) => vfstest_package.Sys⁔(ref fi);
}
partial class vfstestᴛreadDirFile {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this readDirFile recvᴛ) => vfstest_package.Close⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this readDirFile recvᴛ, slice<byte> arg1ᴛ) => vfstest_package.Read⁔(recvᴛ, arg1ᴛ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (fs.FileInfo, error) Stat(this ref readDirFile f) => vfstest_package.Stat⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<fs.DirEntry>, error) ReadDir(this ref readDirFile f, nint n) => vfstest_package.ReadDir⁔(ref f, n);
}
// </MethodForwarders>

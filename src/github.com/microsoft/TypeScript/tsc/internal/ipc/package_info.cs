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
using context = go.context_package;
using io = go.io_package;
using jsonrpc = go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.ipc_package;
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
[assembly: GoTypeAlias("Message", "go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package.Message")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<AsyncConn, Conn>(Pointer = true)]
[assembly: GoImplement<JSONRPCProtocol, Protocol>(Pointer = true)]
[assembly: GoImplement<PipeTransport, Transport>(Pointer = true)]
[assembly: GoImplement<StdioTransport, Transport>(Pointer = true)]
[assembly: GoImplement<SyncConn, Conn>(Pointer = true)]
[assembly: GoImplement<io_package.ReadWriteCloser, io_package.ReadWriter>]
[assembly: GoImplement<net_package.Conn, io_package.ReadWriteCloser>]
[assembly: GoImplement<stdioConn, io_package.ReadWriteCloser>(Pointer = true)]
[assembly: GoImplement<stdioConn, io_package.Reader>(Promoted = true)]
[assembly: GoImplement<stdioConn, io_package.Writer>(Promoted = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(AsyncConn))]
[assembly: GoFieldAccess(typeof(Message))]
[assembly: GoFieldAccess(typeof(SyncConn))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package.ResponseError))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ipc/conn.go", "conn.cs", "AAsWggAMMoKClIKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ipc/conn_async.go", "conn_async.cs", "ACJSgqiCAAcWgoKUvKKCgqKCgoKk6oKCpoKCgpSmgoKCsoKCgsqCot6igoKCgpSigoKClIKCpoKCgoKCgpSCgoKUpoKCgrqygoKClJSCgrq2pIKSgoKUpIKUgoKCgpSmgpSCgqiCgoKUgsiUgsqUgraClIKC2qaClKiiqKSWgoKCgoKUgpSSgoKCgpSWgoKUgqa0pIKCgoKUgpTKooKCgoKUgoKC", "71-81:1;98-106:2;108-110:3;207-223:1;271-278:1", "", "220=Error/1/1/2;245=Error/1/1/2", "", "63:52,64:9,214:104,215:9,282:53,283:9")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ipc/conn_sync.go", "conn_sync.cs", "ABpEggAGFIKClLyigoKmgoKUgoKUpoKClIKWzLakgpKCgpSkgpSCgoKClKaClIKCqIKCgpSCyJSCypSCtoKUgoLapoKUqKKqrIKUlIKmgqiCgqaCgpSoqKKCgg==", "120-136:1", "", "117=Error/1/1/2;142=Error/1/1/2", "", "111:103,112:9")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ipc/protocol_jsonrpc.go", "protocol_jsonrpc.cs", "ABAiloLegoKCpoKCpqiCyoKClKiCuIKClKiCgpS4goKUqIK4goKU", "", "", "20=NewReader/1/1/1,NewWriter/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ipc/timing.go", "timing.cs", "ACR+gqiilIKUgpTKgpSClJiigpSCgpQABhCigpSCgoKYgoKUqoIABRKCgpQ=", "", "", "52=Now/1/1/3,UnixMilli/1/1/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ipc/transport.go", "transport.cs", "ABEugoKClKiCuIKoggAIGILegoKUggAHEoIACRSCgoKClA==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/ipc/transport_unix.go", "transport_unix.cs", "AAgYhIKohA==")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.ipc_package;
using context = go.context_package;
using io = go.io_package;
using jsonrpc = go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package;
using jsontext = go.github.com.go_json_experiment.json.jsontext_package;
using time = go.time_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("ipc", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/ipc")]
public static partial class ipc_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct serverTimingInfo {}
    internal partial struct stdioConn {}
    internal partial struct timingCollector {}
    public partial interface Conn {}
    public partial interface Handler {}
    public partial interface Protocol {}
    public partial interface Transport {}
    [GoBoxViews] public partial struct AsyncConn {}
    public partial struct JSONRPCProtocol {}
    public partial struct PipeTransport {}
    public partial struct StdioTransport {}
    [GoBoxViews] public partial struct SyncConn {}
    public partial struct serverRequestTiming {}
    public partial struct serverTimingTotals {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjsonrpc() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.jsonrpc_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸruntimeꓸdebug() => builtin.initPackage(typeof(runtime.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(ipc_package.AsyncConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class ipcᴛAsyncConn;
[GoMethodHost(typeof(ipc_package.JSONRPCProtocol)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class ipcᴛJSONRPCProtocol;
[GoMethodHost(typeof(ipc_package.PipeTransport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class ipcᴛPipeTransport;
[GoMethodHost(typeof(ipc_package.StdioTransport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class ipcᴛStdioTransport;
[GoMethodHost(typeof(ipc_package.SyncConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class ipcᴛSyncConn;
[GoMethodHost(typeof(ipc_package.stdioConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class ipcᴛstdioConn;
[GoMethodHost(typeof(ipc_package.timingCollector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class ipcᴛtimingCollector;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class ipcᴛAsyncConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCollectTiming(this ref AsyncConn c, bool enabled) => ipc_package.SetCollectTiming⁔(ref c, enabled);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Run(this ж<AsyncConn> Ꮡc, context.Context ctx) => ipc_package.Run⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closePendingCalls(this ж<AsyncConn> Ꮡc, error runErr) => ipc_package.closePendingCalls⁔(Ꮡc, runErr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool recordRequestError(this ж<AsyncConn> Ꮡc, error requestErr, channel/*<-*/<error> requestErrors) => ipc_package.recordRequestError⁔(Ꮡc, requestErr, requestErrors);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool recordTerminalErrorLocked(this ref AsyncConn c, error terminalErr) => ipc_package.recordTerminalErrorLocked⁔(ref c, terminalErr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closePendingCallsLocked(this ref AsyncConn c) => ipc_package.closePendingCallsLocked⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void handleResponse(this ж<AsyncConn> Ꮡc, ж<Message> Ꮡmsg) => ipc_package.handleResponse⁔(Ꮡc, Ꮡmsg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*retErr*/ handleRequest(this ж<AsyncConn> Ꮡc, context.Context ctx, ж<Message> Ꮡmsg) => ipc_package.handleRequest⁔(Ꮡc, ctx, Ꮡmsg);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void handleNotification(this ref AsyncConn c, context.Context ctx, ж<Message> Ꮡmsg) => ipc_package.handleNotification⁔(ref c, ctx, Ꮡmsg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (jsontext.Value, error) Call(this ж<AsyncConn> Ꮡc, context.Context ctx, @string method, any @params) => ipc_package.Call⁔(Ꮡc, ctx, method, @params);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Notify(this ж<AsyncConn> Ꮡc, context.Context ctx, @string method, any @params) => ipc_package.Notify⁔(Ꮡc, ctx, method, @params);
}
partial class ipcᴛJSONRPCProtocol {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Message>, error) ReadMessage(this ref JSONRPCProtocol p) => ipc_package.ReadMessage⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteRequest(this ref JSONRPCProtocol p, ж<jsonrpc.ID> Ꮡid, @string method, any @params) => ipc_package.WriteRequest⁔(ref p, Ꮡid, method, @params);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteNotification(this ref JSONRPCProtocol p, @string method, any @params) => ipc_package.WriteNotification⁔(ref p, method, @params);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteResponse(this ref JSONRPCProtocol p, ж<jsonrpc.ID> Ꮡid, any result) => ipc_package.WriteResponse⁔(ref p, Ꮡid, result);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteError(this ref JSONRPCProtocol p, ж<jsonrpc.ID> Ꮡid, ж<jsonrpc.ResponseError> ᏑrespErr) => ipc_package.WriteError⁔(ref p, Ꮡid, ᏑrespErr);
}
partial class ipcᴛPipeTransport {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (io.ReadWriteCloser, error) Accept(this ref PipeTransport t) => ipc_package.Accept⁔(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Close(this ref PipeTransport t) => ipc_package.Close⁔(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Path(this ref PipeTransport t) => ipc_package.Path⁔(ref t);
}
partial class ipcᴛStdioTransport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (io.ReadWriteCloser, error) Accept(this ref StdioTransport t) => ipc_package.Accept⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ref StdioTransport t) => ipc_package.Close⁔(ref t);
}
partial class ipcᴛSyncConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCollectTiming(this ref SyncConn c, bool enabled) => ipc_package.SetCollectTiming⁔(ref c, enabled);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Run(this ж<SyncConn> Ꮡc, context.Context ctx) => ipc_package.Run⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*retErr*/ handleRequest(this ж<SyncConn> Ꮡc, context.Context ctx, ж<Message> Ꮡmsg) => ipc_package.handleRequest⁔(Ꮡc, ctx, Ꮡmsg);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void handleNotification(this ref SyncConn c, context.Context ctx, ж<Message> Ꮡmsg) => ipc_package.handleNotification⁔(ref c, ctx, Ꮡmsg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (jsontext.Value, error) Call(this ж<SyncConn> Ꮡc, context.Context ctx, @string method, any @params) => ipc_package.Call⁔(Ꮡc, ctx, method, @params);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Notify(this ж<SyncConn> Ꮡc, context.Context ctx, @string method, any @params) => ipc_package.Notify⁔(Ꮡc, ctx, method, @params);
}
partial class ipcᴛstdioConn {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref stdioConn c) => ipc_package.Close⁔(ref c);
}
partial class ipcᴛtimingCollector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void record(this ж<timingCollector> Ꮡc, @string method, time.Duration d) => ipc_package.record⁔(Ꮡc, method, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static serverTimingInfo snapshot(this ж<timingCollector> Ꮡc) => ipc_package.snapshot⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ж<timingCollector> Ꮡc) => ipc_package.reset⁔(Ꮡc);
}
// </MethodForwarders>

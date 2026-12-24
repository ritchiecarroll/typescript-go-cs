namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using sync = sync_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using semver = go.github.com.microsoft.TypeScript.tsc.@internal.semver_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using iter = iter_package;

partial class packagejson_package {

internal static readonly ж<semver.Version> ᏑtypeScriptVersion = new StaticBox<semver.Version>(semver.MustParse(core.Version()));
internal static ref semver.Version typeScriptVersion => ref ((StaticBox<semver.Version>)ᏑtypeScriptVersion).ValueSlot;

partial struct PackageJson {
    /*embed*/ public Fields Fields;
    public bool Parseable;
    internal VersionPaths versionPaths;
    internal slice<diagnosticAndArgs> versionTraces;
    internal sync.Once once;
}

partial struct diagnosticAndArgs {
    internal ж<diagnostics.Message> message;
    internal slice<any> args;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
private static readonly object typesVersionsˢ = (@string)"typesVersions"u8;
private static readonly object objectˢ = (@string)"object"u8;

internal static VersionPaths GetVersionPaths⁔(/*this*/ ж<PackageJson> Ꮡp, Actionꓸꓸꓸ<ж<diagnostics.Message>, any> trace) {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.Ꮡonce.Do([GoFunc("(*PackageJson).GetVersionPaths.func1")] () => {
        if (Ꮡp.Value.Fields.TypesVersions.Type == JSONValueTypeNotPresent) {
            Ꮡp.Value.versionTraces = append(Ꮡp.Value.versionTraces, new diagnosticAndArgs(
                diagnostics.X_package_json_does_not_have_a_0_field,
                [typesVersionsˢ]
            ));
            return;
        }
        if (Ꮡp.Value.Fields.TypesVersions.Type != JSONValueTypeObject) {
            var evalᴛ1 = Ꮡp.Value.Fields.TypesVersions.Type.String();
            Ꮡp.Value.versionTraces = append(Ꮡp.Value.versionTraces, new diagnosticAndArgs(
                diagnostics.Expected_type_of_0_field_in_package_json_to_be_1_got_2,
                slice<any>([typesVersionsˢ, objectˢ, evalᴛ1])
            ));
            return;
        }

        Ꮡp.Value.versionTraces = append(Ꮡp.Value.versionTraces, new diagnosticAndArgs(
            diagnostics.X_package_json_has_a_typesVersions_field_with_version_specific_path_mappings,
            [typesVersionsˢ]
        ));

        // for key, value := range p.Fields.TypesVersions.AsObject().Entries()
        var seqᴛ1 = Ꮡp.Value.Fields.TypesVersions.AsObject().Entries();
        var rangeᴛ1 = new golib.RangeFuncState();
        nint nextᴛ1 = default;
        seqᴛ1([GoFunc("(*PackageJson).GetVersionPaths.func1-range1")] (@string key, JSONValue value) => {
            rangeᴛ1.Enter();
            var (keyRange, ok) = semver.TryParseVersionRange(key);
            if (!ok) {
                Ꮡp.Value.versionTraces = append(Ꮡp.Value.versionTraces, new diagnosticAndArgs(
                    diagnostics.X_package_json_has_a_typesVersions_entry_0_that_is_not_a_valid_semver_range,
                    [key]
                ));
                return rangeᴛ1.Continue();
            }
            if (keyRange.Test(ᏑtypeScriptVersion)) {
                if (value.Type != JSONValueTypeObject) {
                    var evalᴛ2 = value.Type.String();
                    Ꮡp.Value.versionTraces = append(Ꮡp.Value.versionTraces, new diagnosticAndArgs(
                        diagnostics.Expected_type_of_0_field_in_package_json_to_be_1_got_2,
                        slice<any>(["typesVersions['" + key + "']", objectˢ, evalᴛ2])
                    ));
                    nextᴛ1 = -1;
                    return rangeᴛ1.Break();
                }
                Ꮡp.Value.versionPaths = new VersionPaths(
                    Version: key,
                    pathsJSON: value.AsObject()
                );
                nextᴛ1 = -1;
                return rangeᴛ1.Break();
            }
            return rangeᴛ1.Continue();
        });
        rangeᴛ1.Exit();
        if (nextᴛ1 == -1) {
            return;
        }

        var evalᴛ3 = core.VersionMajorMinor();
        Ꮡp.Value.versionTraces = append(Ꮡp.Value.versionTraces, new diagnosticAndArgs(
            diagnostics.X_package_json_does_not_have_a_typesVersions_entry_that_matches_version_0,
            slice<any>([evalᴛ3])
        ));
    });
    if (trace != nil) {
        foreach (var (_, msg) in range(p.versionTraces)) {
            trace(msg.message, msg.args.ꓸꓸꓸ);
        }
    }
    return p.versionPaths;
}

partial struct VersionPaths {
    public @string Version;
    internal ж<collections.OrderedMap<@string, JSONValue>> pathsJSON;
    internal ж<collections.OrderedMap<@string, slice<@string>>> paths;
}

internal static bool Exists⁔(/*this*/ ж<VersionPaths> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    return Ꮡv != nil && v.Version != ""u8 && v.pathsJSON != nil;
}

internal static ж<collections.OrderedMap<@string, slice<@string>>> GetPaths⁔(/*this*/ ж<VersionPaths> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    if (!Ꮡv.Exists()) {
        return default;
    }
    if (v.paths != nil) {
        return v.paths;
    }
    var paths = collections.NewOrderedMapWithSizeHint<@string, slice<@string>>(v.pathsJSON.Size());
    // for key, value := range v.pathsJSON.Entries()
    var seqᴛ1 = v.pathsJSON.Entries();
    var rangeᴛ1 = new golib.RangeFuncState();
    var pathsʗ1 = paths;
    seqᴛ1([GoFunc("(*VersionPaths).GetPaths-range1")] (@string key, JSONValue value) => {
        rangeᴛ1.Enter();
        if (value.Type != JSONValueTypeArray) {
            return rangeᴛ1.Continue();
        }
        var Δslice = new slice<@string>(len(value.AsArray()));
        foreach (var (i, path) in range(value.AsArray())) {
            if (path.Type != JSONValueTypeString) {
                continue;
            }
            Δslice[i] = path.Value._<@string>();
        }
        pathsʗ1.Set(key, Δslice);
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();
    v.paths = paths;
    return v.paths;
}

partial struct InfoCacheEntry {
    public @string PackageDirectory;
    public bool DirectoryExists;
    public ж<PackageJson> Contents;
}

internal static bool Exists⁔(/*this*/ ж<InfoCacheEntry> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    return Ꮡp != nil && p.Contents != nil;
}

internal static ж<PackageJson> GetContents⁔(/*this*/ ж<InfoCacheEntry> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil || p.Contents == nil) {
        return default;
    }
    return p.Contents;
}

internal static @string GetDirectory⁔(/*this*/ ж<InfoCacheEntry> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil) {
        return "";
    }
    return p.PackageDirectory;
}

internal static ж<InfoCacheEntry> WithPackageDirectory⁔(/*this*/ ж<InfoCacheEntry> Ꮡp, @string packageDirectory) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.PackageDirectory == packageDirectory) {
        return Ꮡp;
    }
    return Ꮡ(new InfoCacheEntry(
        PackageDirectory: packageDirectory,
        DirectoryExists: p.DirectoryExists,
        Contents: p.Contents
    ));
}

partial struct InfoCache {
    internal collections.SyncMap<tspath.Path, ж<InfoCacheEntry>> cache;
    internal @string currentDirectory;
    internal bool useCaseSensitiveFileNames;
}

public static ж<InfoCache> NewInfoCache(@string currentDirectory, bool useCaseSensitiveFileNames) {
    return Ꮡ(new InfoCache(
        currentDirectory: currentDirectory,
        useCaseSensitiveFileNames: useCaseSensitiveFileNames
    ));
}

internal static ж<InfoCacheEntry> Get⁔(/*this*/ ж<InfoCache> Ꮡp, @string packageJsonPath) {
    ref var p = ref Ꮡp.DerefOrNull();

    tspath.Path key = tspath.ToPath(packageJsonPath, p.currentDirectory, p.useCaseSensitiveFileNames);
    var (value, ok) = Ꮡp.Ꮡcache.Load(key); if (ok) {
        return value;
    }
    return default;
}

internal static ж<InfoCacheEntry> Set⁔(/*this*/ ж<InfoCache> Ꮡp, @string packageJsonPath, ж<InfoCacheEntry> info) {
    ref var p = ref Ꮡp.DerefOrNull();

    tspath.Path key = tspath.ToPath(packageJsonPath, p.currentDirectory, p.useCaseSensitiveFileNames);
    var (actual, _) = Ꮡp.Ꮡcache.LoadOrStore(key, info);
    return actual;
}

internal static void Range⁔(/*this*/ ж<InfoCache> Ꮡp, Func<tspath.Path, ж<InfoCacheEntry>, bool> f) {
    Ꮡp.Ꮡcache.Range(f);
}

} // end packagejson_package

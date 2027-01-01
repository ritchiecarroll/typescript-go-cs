namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using gzip = compress.gzip_package;
// import _ "embed" (init forced in ImportInitializers)
using strings = strings_package;
using sync = sync_package;
using json = go.github.com.microsoft.TypeScript.tsc.@internal.json_package;
using language = golang.org.x.text.language_package;
using compress;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using golang.org.x.text;
using io = io_package;
using jsonopts = go.github.com.go_json_experiment.json.@internal.jsonopts_package;

partial class diagnostics_package {

internal static language.Tag evalᴛ1ʗ = language.MustParse("zh-CN");
internal static language.Tag evalᴛ2ʗ = language.MustParse("zh-TW");
internal static language.Tag evalᴛ3ʗ = language.MustParse("cs-CZ");
internal static language.Tag evalᴛ4ʗ = language.MustParse("de-DE");
internal static language.Tag evalᴛ5ʗ = language.MustParse("es-ES");
internal static language.Tag evalᴛ6ʗ = language.MustParse("fr-FR");
internal static language.Tag evalᴛ7ʗ = language.MustParse("it-IT");
internal static language.Tag evalᴛ8ʗ = language.MustParse("ja-JP");
internal static language.Tag evalᴛ9ʗ = language.MustParse("ko-KR");
internal static language.Tag evalᴛ10ʗ = language.MustParse("pl-PL");
internal static language.Tag evalᴛ11ʗ = language.MustParse("pt-BR");
internal static language.Tag evalᴛ12ʗ = language.MustParse("ru-RU");
internal static language.Tag evalᴛ13ʗ = language.MustParse("tr-TR");
internal static language.Matcher matcher = language.NewMatcher(slice<language.Tag>([
    language.English,
    evalᴛ1ʗ,
    evalᴛ2ʗ,
    evalᴛ3ʗ,
    evalᴛ4ʗ,
    evalᴛ5ʗ,
    evalᴛ6ʗ,
    evalᴛ7ʗ,
    evalᴛ8ʗ,
    evalᴛ9ʗ,
    evalᴛ10ʗ,
    evalᴛ11ʗ,
    evalᴛ12ʗ,
    evalᴛ13ʗ
]));

internal static slice<Func<map<Key, @string>>> localeFuncs;
internal static void initᴛlocaleFuncs() { localeFuncs = [
    default,
    zhCN,
    zhTW,
    csCZ,
    deDE,
    esES,
    frFR,
    itIT,
    jaJP,
    koKR,
    plPL,
    ptBR,
    ruRU,
    trTR
]; }

internal static map<Key, @string> loadLocaleData(@string data) { GoFrame ᒐ = default; try {
    var (gr, err) = gzip.NewReader(new strings_ReaderжReader(strings.NewReader(data)));
    if (err != nil) {
        throw panic("failed to create gzip reader: " + err.Error());
    }
    var grʗ1 = gr;
    defer(() => grʗ1.Close(), ref ᒐ);
    ref var result = ref heap<map<Key, @string>>(out var Ꮡresult);
    var errΔ1 = json.UnmarshalRead(new gzip_ReaderжReader(gr), Ꮡresult); if (errΔ1 != nil) {
        throw panic("failed to unmarshal locale data: " + errΔ1.Error());
    }
    return result;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static @string zhCNData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/zh-CN.json.gz");

internal static Func<map<Key, @string>> zhCN = sync.OnceValue([GoFunc("init.func1")] map<Key, @string> () => loadLocaleData(zhCNData));

internal static @string zhTWData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/zh-TW.json.gz");

internal static Func<map<Key, @string>> zhTW = sync.OnceValue([GoFunc("init.func2")] map<Key, @string> () => loadLocaleData(zhTWData));

internal static @string csCZData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/cs-CZ.json.gz");

internal static Func<map<Key, @string>> csCZ = sync.OnceValue([GoFunc("init.func3")] map<Key, @string> () => loadLocaleData(csCZData));

internal static @string deDEData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/de-DE.json.gz");

internal static Func<map<Key, @string>> deDE = sync.OnceValue([GoFunc("init.func4")] map<Key, @string> () => loadLocaleData(deDEData));

internal static @string esESData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/es-ES.json.gz");

internal static Func<map<Key, @string>> esES = sync.OnceValue([GoFunc("init.func5")] map<Key, @string> () => loadLocaleData(esESData));

internal static @string frFRData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/fr-FR.json.gz");

internal static Func<map<Key, @string>> frFR = sync.OnceValue([GoFunc("init.func6")] map<Key, @string> () => loadLocaleData(frFRData));

internal static @string itITData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/it-IT.json.gz");

internal static Func<map<Key, @string>> itIT = sync.OnceValue([GoFunc("init.func7")] map<Key, @string> () => loadLocaleData(itITData));

internal static @string jaJPData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/ja-JP.json.gz");

internal static Func<map<Key, @string>> jaJP = sync.OnceValue([GoFunc("init.func8")] map<Key, @string> () => loadLocaleData(jaJPData));

internal static @string koKRData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/ko-KR.json.gz");

internal static Func<map<Key, @string>> koKR = sync.OnceValue([GoFunc("init.func9")] map<Key, @string> () => loadLocaleData(koKRData));

internal static @string plPLData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/pl-PL.json.gz");

internal static Func<map<Key, @string>> plPL = sync.OnceValue([GoFunc("init.func10")] map<Key, @string> () => loadLocaleData(plPLData));

internal static @string ptBRData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/pt-BR.json.gz");

internal static Func<map<Key, @string>> ptBR = sync.OnceValue([GoFunc("init.func11")] map<Key, @string> () => loadLocaleData(ptBRData));

internal static @string ruRUData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/ru-RU.json.gz");

internal static Func<map<Key, @string>> ruRU = sync.OnceValue([GoFunc("init.func12")] map<Key, @string> () => loadLocaleData(ruRUData));

internal static @string trTRData = go.embed_package.ΔEmbedString(typeof(diagnostics_package).Assembly, "go.embed/github.com/microsoft/TypeScript/tsc/internal/diagnostics/", "loc/tr-TR.json.gz");

internal static Func<map<Key, @string>> trTR = sync.OnceValue([GoFunc("init.func13")] map<Key, @string> () => loadLocaleData(trTRData));

} // end diagnostics_package

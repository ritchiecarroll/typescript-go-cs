namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using strconv = strconv_package;
using strings = strings_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using stringutil = go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using Δvfs = go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using iter = iter_package;

partial class tsoptions_package {

internal static ж<AlternateModeDiagnostics> AlternateMode⁔(/*this*/ ref commandLineParser p) {
    return p.workerDiagnostics.didYouMean.alternateMode;
}

internal static slice<ж<CommandLineOption>> OptionsDeclarations⁔(/*this*/ ref commandLineParser p) {
    return p.workerDiagnostics.didYouMean.OptionDeclarations;
}

internal static ж<diagnostics.Message> UnknownOptionDiagnostic⁔(/*this*/ ref commandLineParser p) {
    return p.workerDiagnostics.didYouMean.UnknownOptionDiagnostic;
}

internal static ж<diagnostics.Message> UnknownDidYouMeanDiagnostic⁔(/*this*/ ref commandLineParser p) {
    return p.workerDiagnostics.didYouMean.UnknownDidYouMeanDiagnostic;
}

partial struct commandLineParser {
    internal ж<ParseCommandLineWorkerDiagnostics> workerDiagnostics;
    internal ж<NameMap> optionsMap;
    internal Δvfs.FS fs;
    internal @string currentDirectory;
    internal ж<collections.OrderedMap<@string, any>> options;
    internal slice<@string> fileNames;
    internal slice<ж<ast.Diagnostic>> errors;
    internal collections.Set<tspath.Path> responseFileStack;
}

public static partial ж<ParsedCommandLine> ParseCommandLine(slice<@string> commandLine, ParseConfigHost host) {
    if (commandLine == nil) {
        commandLine = [];
    }
    var evalᴛ1 = host.FS();
    var evalᴛ2 = host.GetCurrentDirectory();
    var parser = parseCommandLineWorker(CompilerOptionsDidYouMeanDiagnostics, commandLine, evalᴛ1, evalᴛ2);
    var evalᴛ3 = parser.options.Clone();
    var evalᴛ4 = host.GetCurrentDirectory();
    var options = convertToOptionsWithAbsolutePaths(evalᴛ3, CommandLineCompilerOptionsMap, evalᴛ4);
    var compilerOptions = ((ж<compilerOptionsParser>)(convertMapToOptions<compilerOptionsParserжoptionParserᴾ>(options, Ꮡ(new compilerOptionsParser(Ꮡ(new core.CompilerOptions())))))).CompilerOptions;
    var watchOptions = ((ж<watchOptionsParser>)(convertMapToOptions<watchOptionsParserжoptionParserᴾ>(options, Ꮡ(new watchOptionsParser(Ꮡ(new core.WatchOptions())))))).WatchOptions;
    var evalᴛ5 = host.FS();
    var evalᴛ6 = evalᴛ5.UseCaseSensitiveFileNames();
    var evalᴛ7 = host.GetCurrentDirectory();
    var result = NewParsedCommandLine(compilerOptions, parser.fileNames, default, new tspath.ComparePathsOptions(
        UseCaseSensitiveFileNames: evalᴛ6,
        CurrentDirectory: evalᴛ7
    ));
    result.ParsedConfig.WatchOptions = watchOptions;
    result.Errors = parser.errors;
    result.Raw = parser.options.OrTypedNil();
    return result;
}

public static ж<ParsedBuildCommandLine> ParseBuildCommandLine(slice<@string> commandLine, ParseConfigHost host) {
    if (commandLine == nil) {
        commandLine = [];
    }
    var evalᴛ1 = host.FS();
    var evalᴛ2 = host.GetCurrentDirectory();
    var parser = parseCommandLineWorker(buildOptionsDidYouMeanDiagnostics, commandLine, evalᴛ1, evalᴛ2);
    var compilerOptions = Ꮡ(new core.CompilerOptions());
    // for key, value := range parser.options.Entries()
    var seqᴛ1 = parser.options.Entries();
    var rangeᴛ1 = new golib.RangeFuncState();
    var compilerOptionsʗ1 = compilerOptions;
    seqᴛ1([GoFunc("ParseBuildCommandLine-range1")] (@string key, any value) => {
        rangeᴛ1.Enter();
        var buildOption = BuildNameMap.Get(key);
        if (buildOption == ᏑTscBuildOption || buildOption == CompilerNameMap.Get(key)) {
            ParseCompilerOptions(key, value, compilerOptionsʗ1);
        }
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();
    var evalᴛ3 = ((ж<buildOptionsParser>)(convertMapToOptions<buildOptionsParserжoptionParserᴾ>(parser.options, Ꮡ(new buildOptionsParser(Ꮡ(new core.BuildOptions()))))));
    var evalᴛ4 = ((ж<watchOptionsParser>)(convertMapToOptions<watchOptionsParserжoptionParserᴾ>(parser.options, Ꮡ(new watchOptionsParser(Ꮡ(new core.WatchOptions()))))));
    var evalᴛ5 = host.FS();
    var evalᴛ6 = evalᴛ5.UseCaseSensitiveFileNames();
    var evalᴛ7 = host.GetCurrentDirectory();
    var result = Ꮡ(new ParsedBuildCommandLine(
        BuildOptions: evalᴛ3.BuildOptions,
        CompilerOptions: compilerOptions,
        WatchOptions: evalᴛ4.WatchOptions,
        Projects: parser.fileNames,
        Errors: parser.errors,
        Raw: parser.options.OrTypedNil(),

        comparePathsOptions: new tspath.ComparePathsOptions(
            UseCaseSensitiveFileNames: evalᴛ6,
            CurrentDirectory: evalᴛ7
        )
    ));

    if (len(result.Projects) == 0) {
        result.Projects = append(result.Projects, (@string)".");
    }

    if (result.BuildOptions.Clean.IsTrue() && result.BuildOptions.Force.IsTrue()) {
        var evalᴛ8 = ast.NewCompilerDiagnostic(diagnostics.Options_0_and_1_cannot_be_combined, "clean", "force");
        result.Errors = append(result.Errors, evalᴛ8);
    }
    if (result.BuildOptions.Clean.IsTrue() && result.BuildOptions.Verbose.IsTrue()) {
        var evalᴛ9 = ast.NewCompilerDiagnostic(diagnostics.Options_0_and_1_cannot_be_combined, "clean", "verbose");
        result.Errors = append(result.Errors, evalᴛ9);
    }
    if (result.BuildOptions.Clean.IsTrue() && result.CompilerOptions.Watch.IsTrue()) {
        var evalᴛ10 = ast.NewCompilerDiagnostic(diagnostics.Options_0_and_1_cannot_be_combined, "clean", "watch");
        result.Errors = append(result.Errors, evalᴛ10);
    }
    if (result.CompilerOptions.Watch.IsTrue() && result.BuildOptions.Dry.IsTrue()) {
        var evalᴛ11 = ast.NewCompilerDiagnostic(diagnostics.Options_0_and_1_cannot_be_combined, "watch", "dry");
        result.Errors = append(result.Errors, evalᴛ11);
    }

    return result;
}

internal static ж<commandLineParser> parseCommandLineWorker(ж<ParseCommandLineWorkerDiagnostics> parseCommandLineWithDiagnostics, slice<@string> commandLine, Δvfs.FS fs, @string currentDirectory) {
    var parser = Ꮡ(new commandLineParser(
        fs: fs,
        currentDirectory: currentDirectory,
        workerDiagnostics: parseCommandLineWithDiagnostics,
        fileNames: [],
        options: Ꮡ(new collections.OrderedMap<@string, any>()),
        errors: []
    ));
    parser.optionsMap = GetNameMapFromList(parser.OptionsDeclarations());
    parser.parseStrings(commandLine);
    return parser;
}

internal static void parseStrings⁔(/*this*/ ж<commandLineParser> Ꮡp, slice<@string> args) {
    ref var p = ref Ꮡp.DerefOrNull();

    nint i = 0;
    while (i < len(args)) {
        @string s = args[i];
        i++;
        if (s == ""u8) {
            continue;
        }
        switch (s[0]) {
        case (byte)'@': {
            Ꮡp.parseResponseFile(s[1..]);
            break;
        }
        case (byte)'-': {
            @string inputOptionName = getInputOptionName(s);
            var opt = p.optionsMap.GetOptionDeclarationFromName(inputOptionName, true);
            if (opt != nil) {
                i = p.parseOptionValue(args, i, opt, p.workerDiagnostics.OptionTypeMismatchDiagnostic);
            } else {
                var watchOpt = WatchNameMap.GetOptionDeclarationFromName(inputOptionName, true);
                if (watchOpt != nil) {
                    i = p.parseOptionValue(args, i, watchOpt, watchOptionsDidYouMeanDiagnostics.OptionTypeMismatchDiagnostic);
                } else {
                    var evalᴛ1 = p.createUnknownOptionError(inputOptionName, s, nil, nil);
                    p.errors = append(p.errors, evalᴛ1);
                }
            }
            break;
        }
        default: {
            p.fileNames = append(p.fileNames, s);
            break;
        }}

    }
}

internal static @string getInputOptionName(@string input) {
    return strings.TrimPrefix(strings.TrimPrefix(input, "-"), "-");
}

internal static void parseResponseFile⁔(/*this*/ ж<commandLineParser> Ꮡp, @string fileName) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    fileName = tspath.GetNormalizedAbsolutePath(fileName, p.currentDirectory);
    var evalᴛ1 = p.fs.UseCaseSensitiveFileNames();
    tspath.Path path = tspath.ToPath(fileName, p.currentDirectory, evalᴛ1);
    if (Ꮡp.ᏑresponseFileStack.Has(path)) {
        return;
    }
    p.responseFileStack.Add(path);
    defer(Ꮡp.ᏑresponseFileStack.Delete, path, ref ᒐ);

    var (fileContents, errors) = tryReadFile(fileName, [GoFunc("(*commandLineParser).parseResponseFile.func1")] (@string fileNameΔ1) => {
        if (Ꮡp.Value.fs == nil) {
            return ("", false);
        }
        var (read, err) = Ꮡp.Value.fs.ReadFile(fileNameΔ1);
        return (read, err);
    }, p.errors);
    p.errors = errors;

    if (fileContents == ""u8) {
        return;
    }

    slice<@string> args = default;
    var text = slice<rune>(fileContents);
    nint textLength = len(text);
    nint pos = 0;
    while (pos < textLength) {
        while (pos < textLength && text[pos] <= ' ') {
            pos++;
        }
        if (pos >= textLength) {
            break;
        }
        nint start = pos;
        if (text[pos] == '"') {
            pos++;
            while (pos < textLength && text[pos] != '"') {
                pos++;
            }
            if (pos < textLength) {
                args = append(args, (@string)(text.slice(start + 1, pos)));
                pos++;
            } else {
                var evalᴛ2 = ast.NewCompilerDiagnostic(diagnostics.Unterminated_quoted_string_in_response_file_0, fileName);
                p.errors = append(p.errors, evalᴛ2);
            }
        } else {
            while (pos < textLength && text[pos] > ' ') {
                pos++;
            }
            args = append(args, (@string)(text.slice(start, pos)));
        }
    }
    Ꮡp.parseStrings(args);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial (@string, slice<ж<ast.Diagnostic>>) tryReadFile(@string fileName, Func<@string, (@string, bool)> readFile, slice<ж<ast.Diagnostic>> errors) {
    var (text, e) = readFile(fileName);

    if (!e) {
        text = "";
        errors = append(errors, ast.NewCompilerDiagnostic(diagnostics.Cannot_read_file_0, fileName));
    }
    return (text, errors);
}

internal static nint parseOptionValue⁔(/*this*/ ref commandLineParser p, slice<@string> args, nint i, ж<CommandLineOption> Ꮡopt, ж<diagnostics.Message> diag) {
    ref var opt = ref Ꮡopt.DerefOrNull();

    if (opt.IsTSConfigOnly && i <= len(args)) {
        @string optValue = "";
        if (i < len(args)) {
            optValue = args[i];
        }
        if (optValue == "null"u8) {
            p.options.Set(opt.Name, (any)(default));
            i++;
        } else if (opt.Kind == "boolean"u8) {
            if (optValue == "false"u8) {
                p.options.Set(opt.Name, (any)(false));
                i++;
            } else {
                if (optValue == "true"u8) {
                    i++;
                }
                var evalᴛ1 = ast.NewCompilerDiagnostic(diagnostics.Option_0_can_only_be_specified_in_tsconfig_json_file_or_set_to_false_or_null_on_command_line, opt.Name);
                p.errors = append(p.errors, evalᴛ1);
            }
        } else {
            var evalᴛ2 = ast.NewCompilerDiagnostic(diagnostics.Option_0_can_only_be_specified_in_tsconfig_json_file_or_set_to_null_on_command_line, opt.Name);
            p.errors = append(p.errors, evalᴛ2);
            if (len(optValue) != 0 && !strings.HasPrefix(optValue, "-")) {
                i++;
            }
        }
    } else {
        if (i >= len(args)) {
            if (opt.Kind != "boolean"u8) {
                var evalᴛ3 = getCompilerOptionValueTypeString(Ꮡopt);
                var evalᴛ4 = ast.NewCompilerDiagnostic(diag, opt.Name, evalᴛ3);
                p.errors = append(p.errors, evalᴛ4);
                if (opt.Kind == "list"u8) {
                    p.options.Set(opt.Name, slice<@string>([]));
                } else if (opt.Kind == "enum"u8) {
                    var evalᴛ5 = createDiagnosticForInvalidEnumType(Ꮡopt, nil, nil);
                    p.errors = append(p.errors, evalᴛ5);
                }
            } else {
                p.options.Set(opt.Name, (any)(true));
            }
            return i;
        }
        if (args[i] != "null") {
            var exprᴛ1 = opt.Kind;
            switch (ᐧ) {
            case {} when exprᴛ1 == (CommandLineOptionKind)("number"u8): {
                var (num, e) = strconv.Atoi(args[i]);
                if (e == nil) {
                    if (num >= opt.minValue) {
                        p.options.Set(opt.Name, num);
                    } else {
                        var evalᴛ6 = strconv.Itoa(opt.minValue);
                        var evalᴛ7 = ast.NewCompilerDiagnostic(diagnostics.Option_0_requires_value_to_be_greater_than_1, opt.Name, evalᴛ6);
                        p.errors = append(p.errors, evalᴛ7);
                    }
                } else {
                    var evalᴛ8 = ast.NewCompilerDiagnostic(diag, opt.Name, "number");
                    p.errors = append(p.errors, evalᴛ8);
                }
                i++;
                break;
            }
            case {} when exprᴛ1 == (CommandLineOptionKind)("boolean"u8): {
                @string optValue = args[i];

                if (optValue == "false"u8) {
                    p.options.Set(opt.Name, (any)(false));
                } else {
                    p.options.Set(opt.Name, (any)(true));
                }
                if (optValue == "false"u8 || optValue == "true"u8) {
                    i++;
                }
                break;
            }
            case {} when exprᴛ1 == (CommandLineOptionKind)("string"u8): {
                var (val, err) = validateJsonOptionValue(ref (Ꮡopt).DerefOrNull(), args[i], nil, nil);
                if (err == nil) {
                    p.options.Set(opt.Name, val);
                } else {
                    p.errors = appendꓸꓸꓸ(p.errors, err);
                }
                i++;
                break;
            }
            case {} when exprᴛ1 == (CommandLineOptionKind)("list"u8): {
                var (result, err) = p.parseListTypeOption(Ꮡopt, args[i]);
                p.options.Set(opt.Name, result);
                p.errors = appendꓸꓸꓸ(p.errors, err);
                if (len(result) > 0 || len(err) > 0) {
                    i++;
                }
                break;
            }
            case {} when exprᴛ1 == (CommandLineOptionKind)("listOrElement"u8): {
                throw panic("listOrElement not supported here");
                break;
            }
            default: {
                var (val, err) = convertJsonOptionOfEnumType(Ꮡopt, strings.TrimFunc(args[i], stringutil.IsWhiteSpaceLike), nil, nil);
                p.options.Set(opt.Name, val);
                p.errors = appendꓸꓸꓸ(p.errors, err);
                i++;
                break;
            }}

        } else {
            p.options.Set(opt.Name, (any)(default));
            i++;
        }
    }
    return i;
}

internal static (slice<any>, slice<ж<ast.Diagnostic>>) parseListTypeOption⁔(/*this*/ ref commandLineParser p, ж<CommandLineOption> opt, @string value) {
    return ParseListTypeOption(opt, value);
}

public static (slice<any>, slice<ж<ast.Diagnostic>>) ParseListTypeOption(ж<CommandLineOption> Ꮡopt, @string value) {
    ref var opt = ref Ꮡopt.DerefOrNull();

    value = strings.TrimSpace(value);
    ref var errors = ref heap<slice<ж<ast.Diagnostic>>>(out var Ꮡerrors);
    if (strings.HasPrefix(value, "-")) {
        return (slice<any>([]), errors);
    }
    if (opt.Kind == "listOrElement"u8 && !strings.ContainsRune(value, ',')) {
        var (val, err) = validateJsonOptionValue(ref (Ꮡopt).DerefOrNull(), value, nil, nil);
        if (err != nil) {
            return (slice<any>([]), err);
        }
        return (slice<any>([val._<@string>()]), errors);
    }
    if (value == ""u8) {
        return (slice<any>([]), errors);
    }
    var values = strings.Split(value, ",");
    var exprᴛ1 = opt.Elements().Kind;
    switch (ᐧ) {
    case {} when exprᴛ1 == (CommandLineOptionKind)("string"u8): {
        var elements = core.MapFiltered(values, [GoFunc("ParseListTypeOption.func1")] (any, bool) (@string v) => {
            var (val, err) = validateJsonOptionValue(ref (Ꮡopt.Value.Elements()).DerefOrNull(), v, nil, nil);
            var (s, ok) = val._<@string>(ᐧ); if (ok && len(err) == 0 && s != ""u8) {
                return (s, true);
            }
            Ꮡerrors.ValueSlot = appendꓸꓸꓸ(Ꮡerrors.ValueSlot, err);
            return ((@string)""u8, false);
        });
        return (elements, errors);
    }
    case {} when exprᴛ1 == (CommandLineOptionKind)("boolean"u8) || exprᴛ1 == (CommandLineOptionKind)("object"u8) || exprᴛ1 == (CommandLineOptionKind)("number"u8): {
        throw panic("List of "u8 + opt.Elements().Kind + " is not yet supported."u8);
        break;
    }
    default: {
        var result = core.MapFiltered(values, [GoFunc("ParseListTypeOption.func2")] (any, bool) (@string v) => {
            var (val, err) = convertJsonOptionOfEnumType(Ꮡopt.Value.Elements(), strings.TrimFunc(v, stringutil.IsWhiteSpaceLike), nil, nil);
            var (s, ok) = val._<@string>(ᐧ); if (ok && len(err) == 0 && s != ""u8) {
                return (s, true);
            }
            Ꮡerrors.ValueSlot = appendꓸꓸꓸ(Ꮡerrors.ValueSlot, err);
            return ((@string)""u8, false);
        });
        return (result, errors);
    }}

}

internal static (any, slice<ж<ast.Diagnostic>>) convertJsonOptionOfEnumType(ж<CommandLineOption> Ꮡopt, @string value, ж<astꓸExpression> valueExpression, ж<ast.SourceFile> sourceFile) {
    ref var opt = ref Ꮡopt.DerefOrNull();

    if (value == ""u8) {
        return (default, default);
    }
    @string key = strings.ToLower(value);
    var typeMap = opt.EnumMap();
    if (typeMap == nil) {
        return (default, default);
    }
    var (val, ok) = typeMap.Get(key);
    if (ok) {
        return validateJsonOptionValue(ref (Ꮡopt).DerefOrNull(), val, valueExpression, sourceFile);
    }
    return (default, slice<ж<ast.Diagnostic>>([createDiagnosticForInvalidEnumType(Ꮡopt, sourceFile, valueExpression)]));
}

} // end tsoptions_package

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using fmt = fmt_package;
using iter = iter_package;
using slices = slices_package;
using strings = strings_package;
using sync = sync_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using contentmapper = go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using glob = go.github.com.microsoft.TypeScript.tsc.@internal.glob_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using module = go.github.com.microsoft.TypeScript.tsc.@internal.module_package;
using outputpaths = go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using Δvfs = go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package;
using vfsmatch = go.github.com.microsoft.TypeScript.tsc.@internal.vfs.vfsmatch_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using go.github.com.microsoft.TypeScript.tsc.@internal.vfs;

partial class tsoptions_package {

internal static readonly @string fileGlobPattern = "*.{js,jsx,mjs,cjs,ts,tsx,mts,cts,json}"u8;
internal static readonly @string recursiveFileGlobPattern = "**/*.{js,jsx,mjs,cjs,ts,tsx,mts,cts,json}"u8;

internal static (@string fileGlob, @string recursiveFileGlob) fileGlobPatterns⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    @string fileGlob = default;

    var mapperExtensions = Ꮡp.ContentMapperExtensions();
    if (len(mapperExtensions) == 0) {
        return (fileGlobPattern, recursiveFileGlobPattern);
    }
    var extensions = new slice<@string>(0, 9 + len(mapperExtensions));
    extensions = append(extensions, (@string)"js", (@string)"jsx", (@string)"mjs", (@string)"cjs", (@string)"ts", (@string)"tsx", (@string)"mts", (@string)"cts", (@string)"json");
    foreach (var (_, extension) in range(mapperExtensions)) {
        extensions = append(extensions, strings.TrimPrefix(extension, "."));
    }
    fileGlob = "*.{"u8 + strings.Join(extensions, ",") + "}"u8;
    return (fileGlob, "**/" + fileGlob);
}

partial struct ParsedCommandLine {
    public ж<ParsedOptions> ParsedConfig; /*`json:"parsedConfig"`*/
    public ж<TsConfigSourceFile> ConfigFile; /*`json:"configFile"`*/
    public slice<ж<ast.Diagnostic>> Errors; /*`json:"errors"`*/
    public any Raw; /*`json:"raw"`*/
    public ж<bool> CompileOnSave; /*`json:"compileOnSave"`*/
    internal tspath.ComparePathsOptions comparePathsOptions;
    internal sync.Once wildcardDirectoriesOnce;
    internal map<@string, bool> wildcardDirectories;
    internal sync.Once includeGlobsOnce;
    internal slice<ж<glob.Glob>> includeGlobs;
    internal sync.Once sourceAndOutputMapsOnce;
    internal map<tspath.Path, ж<SourceOutputAndProjectReference>> sourceToProjectReference;
    internal map<tspath.Path, ж<SourceOutputAndProjectReference>> outputDtsToProjectReference;
    internal @string commonSourceDirectory;
    internal sync.Once commonSourceDirectoryOnce;
    internal slice<@string> resolvedProjectReferencePaths;
    internal sync.Once resolvedProjectReferencePathsOnce;
    internal nint literalFileNamesLen;
    internal map<tspath.Path, @string> fileNamesByPath;
    internal sync.Once fileNamesByPathOnce;
    internal locale.Locale locale;
    internal sync.Once localeOnce;
}

public static ж<ParsedCommandLine> NewParsedCommandLine(ж<core.CompilerOptions> compilerOptions, slice<@string> rootFileNames, slice<ж<core.ProjectReference>> projectReferences, tspath.ComparePathsOptions comparePathsOptions) {
    return Ꮡ(new ParsedCommandLine(
        ParsedConfig: Ꮡ(new ParsedOptions(
            CompilerOptions: compilerOptions,
            FileNames: rootFileNames,
            ProjectReferences: projectReferences
        )),
        comparePathsOptions: comparePathsOptions
    ));
}

internal static ж<ParsedCommandLine> WithFileNames⁔(/*this*/ ref ParsedCommandLine p, slice<@string> fileNames) {
    ref var parsedConfig = ref heap<ParsedOptions>(p.ParsedConfig.Value, out var ᏑparsedConfig);
    parsedConfig.FileNames = fileNames;
    return Ꮡ(new ParsedCommandLine(
        ParsedConfig: ᏑparsedConfig,
        ConfigFile: p.ConfigFile,
        Errors: p.Errors,
        Raw: p.Raw,
        CompileOnSave: p.CompileOnSave,
        comparePathsOptions: p.comparePathsOptions,
        wildcardDirectories: p.wildcardDirectories,
        includeGlobs: p.includeGlobs,
        literalFileNamesLen: p.literalFileNamesLen
    ));
}

partial struct SourceOutputAndProjectReference {
    public @string Source;
    public @string OutputDts;
    public ж<ParsedCommandLine> Resolved;
}

internal static module.ResolvedProjectReference _ᴛ1ʗ = new ParsedCommandLineжResolvedProjectReference(((ж<ParsedCommandLine>)nil));
internal static outputpaths.OutputPathsHost _ᴛ2ʗ = new ParsedCommandLineжOutputPathsHost(((ж<ParsedCommandLine>)nil));

internal static @string ConfigName⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil || p.ConfigFile == nil) {
        return "";
    }
    return p.ConfigFile.SourceFile.FileName();
}

internal static map<tspath.Path, ж<SourceOutputAndProjectReference>> SourceToProjectReference⁔(/*this*/ ref ParsedCommandLine p) {
    return p.sourceToProjectReference;
}

internal static map<tspath.Path, ж<SourceOutputAndProjectReference>> OutputDtsToProjectReference⁔(/*this*/ ref ParsedCommandLine p) {
    return p.outputDtsToProjectReference;
}

internal static void ParseInputOutputNames⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    Ꮡp.ᏑsourceAndOutputMapsOnce.Do([GoFunc("(*ParsedCommandLine).ParseInputOutputNames.func1")] () => {
        var sourceToOutput = new map<tspath.Path, ж<SourceOutputAndProjectReference>>{};
        var outputDtsToSource = new map<tspath.Path, ж<SourceOutputAndProjectReference>>{};

        // for outputDts, source := range p.getOutputDeclarationAndSourceFileNames()
        var seqᴛ1 = Ꮡp.getOutputDeclarationAndSourceFileNames();
        var rangeᴛ1 = new golib.RangeFuncState();
        var outputDtsToSourceʗ1 = outputDtsToSource;
        var sourceToOutputʗ1 = sourceToOutput;
        seqᴛ1([GoFunc("(*ParsedCommandLine).ParseInputOutputNames.func1-range1")] (@string outputDts, @string source) => {
            rangeᴛ1.Enter();
            tspath.Path path = tspath.ToPath(source, Ꮡp.Value.GetCurrentDirectory(), Ꮡp.Value.UseCaseSensitiveFileNames());
            var projectReference = Ꮡ(new SourceOutputAndProjectReference(
                Source: source,
                OutputDts: outputDts,
                Resolved: Ꮡp
            ));
            if (outputDts != ""u8) {
                outputDtsToSourceʗ1[tspath.ToPath(outputDts, Ꮡp.Value.GetCurrentDirectory(), Ꮡp.Value.UseCaseSensitiveFileNames())] = projectReference;
            }
            sourceToOutputʗ1[path] = projectReference;
            return rangeᴛ1.Continue();
        });
        rangeᴛ1.Exit();
        Ꮡp.Value.outputDtsToProjectReference = outputDtsToSource;
        Ꮡp.Value.sourceToProjectReference = sourceToOutput;
    });
}

internal static @string CommonSourceDirectory⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑcommonSourceDirectoryOnce.Do([GoFunc("(*ParsedCommandLine).CommonSourceDirectory.func1")] () => {
        var files = [GoFunc("(*ParsedCommandLine).CommonSourceDirectory.func1.1")] () => core.Filter(Ꮡp.Value.ParsedConfig.FileNames, [GoFunc("(*ParsedCommandLine).CommonSourceDirectory.func1.1.1")] (@string @file) => !(Ꮡp.Value.ParsedConfig.CompilerOptions.NoEmitForJsFiles.IsTrue() && tspath.HasJSFileExtension(@file)) && !tspath.IsDeclarationFileName(@file));

        var evalᴛ1 = Ꮡp.Value.GetCurrentDirectory();
        var evalᴛ2 = Ꮡp.Value.UseCaseSensitiveFileNames();
        Ꮡp.Value.commonSourceDirectory = outputpaths.GetCommonSourceDirectory(
            Ꮡp.Value.ParsedConfig.CompilerOptions,
            files,
            evalᴛ1,
            evalᴛ2,
            Ꮡp.checkSourceFilesBelongToPath);
    });
    return p.commonSourceDirectory;
}

internal static bool checkSourceFilesBelongToPath⁔(/*this*/ ref ParsedCommandLine p, slice<@string> sourceFiles, @string rootDirectory) {
    var allFilesBelongToPath = true;
    foreach (var (_, @file) in range(sourceFiles)) {
        @string absoluteSourceFilePath = tspath.GetCanonicalFileName(tspath.GetNormalizedAbsolutePath(@file, p.GetCurrentDirectory()), p.UseCaseSensitiveFileNames());
        if (!tspath.ContainsPath(rootDirectory, @file, p.comparePathsOptions)) {
            var evalᴛ1 = ast.NewCompilerDiagnostic(diagnostics.File_0_is_not_under_rootDir_1_rootDir_is_expected_to_contain_all_source_files, absoluteSourceFilePath, rootDirectory);
            p.Errors = append(p.Errors, evalᴛ1);
            allFilesBelongToPath = false;
        }
    }

    return allFilesBelongToPath;
}

internal static @string GetCurrentDirectory⁔(/*this*/ ref ParsedCommandLine p) {
    return p.comparePathsOptions.CurrentDirectory;
}

internal static bool UseCaseSensitiveFileNames⁔(/*this*/ ref ParsedCommandLine p) {
    return p.comparePathsOptions.UseCaseSensitiveFileNames;
}

internal static iter.Seq2<@string, @string> getOutputDeclarationAndSourceFileNames⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    return [GoFunc("(*ParsedCommandLine).getOutputDeclarationAndSourceFileNames.func1")] (Func<@string, @string, bool> yield) => {
        foreach (var (_, fileName) in range(Ꮡp.Value.ParsedConfig.FileNames)) {
            @string outputDts = default;
            if (!tspath.IsDeclarationFileName(fileName) && !tspath.FileExtensionIs(fileName, tspath.ExtensionJson)) {
                outputDts = outputpaths.GetOutputDeclarationFileNameWorker(fileName, Ꮡp.CompilerOptions(), new ParsedCommandLineжOutputPathsHost(Ꮡp));
            }
            if (!yield(outputDts, fileName)) {
                return;
            }
        }
    };
}

internal static iter.Seq<@string> GetOutputFileNames⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    return [GoFunc("(*ParsedCommandLine).GetOutputFileNames.func1")] (Func<@string, bool> yield) => {
        foreach (var (_, fileName) in range(Ꮡp.Value.ParsedConfig.FileNames)) {
            if (tspath.IsDeclarationFileName(fileName)) {
                continue;
            }
            @string jsFileName = outputpaths.GetOutputJSFileName(fileName, Ꮡp.CompilerOptions(), new ParsedCommandLineжOutputPathsHost(Ꮡp));
            var isJson = tspath.FileExtensionIs(fileName, tspath.ExtensionJson);
            if (jsFileName != ""u8) {
                if (!yield(jsFileName)) {
                    return;
                }
                if (!isJson) {
                    @string sourceMap = outputpaths.GetSourceMapFilePath(jsFileName, Ꮡp.CompilerOptions());
                    if (sourceMap != ""u8) {
                        if (!yield(sourceMap)) {
                            return;
                        }
                    }
                }
            }
            if (isJson) {
                continue;
            }
            if (Ꮡp.CompilerOptions().GetEmitDeclarations()) {
                @string dtsFileName = outputpaths.GetOutputDeclarationFileNameWorker(fileName, Ꮡp.CompilerOptions(), new ParsedCommandLineжOutputPathsHost(Ꮡp));
                if (dtsFileName != ""u8) {
                    if (!yield(dtsFileName)) {
                        return;
                    }
                    if (Ꮡp.GetContentMapperForFileName(fileName) == nil && Ꮡp.CompilerOptions().GetAreDeclarationMapsEnabled()) {
                        @string declarationMap = dtsFileName + ".map"u8;
                        if (!yield(declarationMap)) {
                            return;
                        }
                    }
                }
            }
        }
    };
}

internal static @string GetBuildInfoFileName⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    return outputpaths.GetBuildInfoFileName(Ꮡp.CompilerOptions(), p.comparePathsOptions);
}

internal static map<@string, bool> WildcardDirectories⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil) {
        return default;
    }

    Ꮡp.ᏑwildcardDirectoriesOnce.Do([GoFunc("(*ParsedCommandLine).WildcardDirectories.func1")] () => {
        if (Ꮡp.Value.wildcardDirectories == nil) {
            Ꮡp.Value.wildcardDirectories = getWildcardDirectories(
                Ꮡp.Value.ConfigFile.configFileSpecs.validatedIncludeSpecs,
                Ꮡp.Value.ConfigFile.configFileSpecs.validatedExcludeSpecs,
                Ꮡp.Value.comparePathsOptions);
        }
    });

    return p.wildcardDirectories;
}

internal static slice<ж<glob.Glob>> WildcardDirectoryGlobs⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var wildcardDirectories = Ꮡp.WildcardDirectories();
    if (wildcardDirectories == nil) {
        return default;
    }

    var wildcardDirectoriesʗ1 = wildcardDirectories;
    Ꮡp.ᏑincludeGlobsOnce.Do([GoFunc("(*ParsedCommandLine).WildcardDirectoryGlobs.func1")] () => {
        if (Ꮡp.Value.includeGlobs == nil) {
            var (fileGlob, recursiveFileGlob) = Ꮡp.fileGlobPatterns();
            var globs = new slice<ж<glob.Glob>>(0, len(wildcardDirectoriesʗ1));
            foreach (var (dir, recursive) in wildcardDirectoriesʗ1) {
                var (parsed, err) = glob.Parse(fmt.Sprintf("%s/%s"u8, tspath.NormalizePath(dir), core.IfElse(recursive, recursiveFileGlob, fileGlob))); if (err == nil) {
                    globs = append(globs, parsed);
                }
            }
            Ꮡp.Value.includeGlobs = globs;
        }
    });

    return p.includeGlobs;
}

internal static slice<@string> LiteralFileNames⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp != nil && p.ConfigFile != nil) {
        return p.FileNames().slice(0, p.literalFileNamesLen);
    }
    return default;
}

internal static void SetParsedOptions⁔(/*this*/ ref ParsedCommandLine p, ж<ParsedOptions> o) {
    p.ParsedConfig = o;
}

internal static void SetCompilerOptions⁔(/*this*/ ref ParsedCommandLine p, ж<core.CompilerOptions> o) {
    p.ParsedConfig.CompilerOptions = o;
}

internal static ж<core.CompilerOptions> CompilerOptions⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil) {
        return default;
    }
    return p.ParsedConfig.CompilerOptions;
}

internal static void SetTypeAcquisition⁔(/*this*/ ref ParsedCommandLine p, ж<core.TypeAcquisition> o) {
    p.ParsedConfig.TypeAcquisition = o;
}

internal static ж<core.TypeAcquisition> TypeAcquisition⁔(/*this*/ ref ParsedCommandLine p) {
    return p.ParsedConfig.TypeAcquisition;
}

internal static slice<@string> FileNames⁔(/*this*/ ref ParsedCommandLine p) {
    return p.ParsedConfig.FileNames;
}

internal static map<tspath.Path, @string> FileNamesByPath⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑfileNamesByPathOnce.Do([GoFunc("(*ParsedCommandLine).FileNamesByPath.func1")] () => {
        Ꮡp.Value.fileNamesByPath = new map<tspath.Path, @string>(len(Ꮡp.Value.ParsedConfig.FileNames));
        foreach (var (_, fileName) in range(Ꮡp.Value.ParsedConfig.FileNames)) {
            tspath.Path path = tspath.ToPath(fileName, Ꮡp.Value.GetCurrentDirectory(), Ꮡp.Value.UseCaseSensitiveFileNames());
            Ꮡp.Value.fileNamesByPath[path] = fileName;
        }
    });
    return p.fileNamesByPath;
}

internal static slice<ж<core.ProjectReference>> ProjectReferences⁔(/*this*/ ref ParsedCommandLine p) {
    return p.ParsedConfig.ProjectReferences;
}

internal static slice<ж<contentmapper.Mapper>> ContentMappers⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil || p.ParsedConfig == nil) {
        return default;
    }
    return p.ParsedConfig.ContentMappers;
}

internal static slice<@string> ContentMapperExtensions⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    return core.FlatMap(Ꮡp.ContentMappers(), [GoFunc("(*ParsedCommandLine).ContentMapperExtensions.func1")] slice<@string> (ж<contentmapper.Mapper> m) => m.Definition.Extensions);
}

internal static ж<contentmapper.Mapper> GetContentMapperForFileName⁔(/*this*/ ж<ParsedCommandLine> Ꮡp, @string fileName) {
    ref var p = ref Ꮡp.DerefOrNull();

    var ignoreCase = !p.UseCaseSensitiveFileNames();
    @string extension = tspath.GetLongestExtensionFromPath(fileName, Ꮡp.ContentMapperExtensions(), ignoreCase);
    foreach (var (_, mapper) in range(Ꮡp.ContentMappers())) {
        if (slices.ContainsFunc(mapper.Definition.Extensions, [GoFunc("(*ParsedCommandLine).GetContentMapperForFileName.func1")] (@string mapperExtension) => extension == mapperExtension || ignoreCase && strings.EqualFold(extension, mapperExtension))) {
            return mapper;
        }
    }
    return default;
}

internal static slice<@string> ResolvedProjectReferencePaths⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑresolvedProjectReferencePathsOnce.Do([GoFunc("(*ParsedCommandLine).ResolvedProjectReferencePaths.func1")] () => {
        Ꮡp.Value.resolvedProjectReferencePaths = core.Map<ж<core.ProjectReference>, @string>(Ꮡp.Value.ParsedConfig.ProjectReferences, core.ResolveProjectReferencePath);
    });
    return p.resolvedProjectReferencePaths;
}

internal static slice<@string> ExtendedSourceFiles⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (Ꮡp == nil || p.ConfigFile == nil) {
        return default;
    }
    return p.ConfigFile.ExtendedSourceFiles;
}

internal static slice<ж<ast.Diagnostic>> GetConfigFileParsingDiagnostics⁔(/*this*/ ref ParsedCommandLine p) {
    if (p.ConfigFile != nil) {
        return slices.Concat<slice<ж<ast.Diagnostic>>, ж<ast.Diagnostic>>(p.ConfigFile.SourceFile.Diagnostics(), p.Errors);
    }
    return p.Errors;
}

internal static bool PossiblyMatchesFileName⁔(/*this*/ ж<ParsedCommandLine> Ꮡp, @string fileName) {
    ref var p = ref Ꮡp.DerefOrNull();

    tspath.Path path = tspath.ToPath(fileName, p.GetCurrentDirectory(), p.UseCaseSensitiveFileNames());
    var (_, ok) = Ꮡp.FileNamesByPath()[path, ꟷ]; if (ok) {
        return true;
    }

    foreach (var (_, include) in range(p.ConfigFile.configFileSpecs.validatedIncludeSpecs)) {
        if (!strings.ContainsAny(include, "*?") && !vfsmatch.IsImplicitGlob(include)) {
            tspath.Path includePath = tspath.ToPath(include, p.GetCurrentDirectory(), p.UseCaseSensitiveFileNames());
            if (includePath == path) {
                return true;
            }
        }
    }
    if (Ꮡp.GetContentMapperForFileName(fileName) != nil) {
        tspath.Path directoryPath = path.GetDirectoryPath();
        if (Ꮡp.PossiblyMatchesDirectoryName(directoryPath)) {
            return true;
        }
    }
    var wildcardDirectoryGlobs = Ꮡp.WildcardDirectoryGlobs(); if (len(wildcardDirectoryGlobs) > 0) {
        foreach (var (_, glob) in range(wildcardDirectoryGlobs)) {
            if (glob.Match(fileName)) {
                return true;
            }
        }
    }
    return false;
}

internal static bool PossiblyMatchesDirectoryName⁔(/*this*/ ж<ParsedCommandLine> Ꮡp, tspath.Path directoryPath) {
    ref var p = ref Ꮡp.DerefOrNull();

    foreach (var (wildcardDir, recursive) in Ꮡp.WildcardDirectories()) {
        tspath.Path wildcardDirPath = tspath.ToPath(wildcardDir, p.GetCurrentDirectory(), p.UseCaseSensitiveFileNames());
        if (recursive) {
            if (wildcardDirPath.ContainsPath(directoryPath)) {
                return true;
            }
        } else {
            if (wildcardDirPath == directoryPath) {
                return true;
            }
        }
    }
    return false;
}

internal static @string GetMatchedFileSpec⁔(/*this*/ ref ParsedCommandLine p, @string fileName) {
    return p.ConfigFile.configFileSpecs.getMatchedFileSpec(fileName, p.comparePathsOptions);
}

internal static (@string, bool) GetMatchedIncludeSpec⁔(/*this*/ ref ParsedCommandLine p, @string fileName) {
    if (len(p.ConfigFile.configFileSpecs.validatedIncludeSpecs) == 0) {
        return ("", false);
    }

    if (p.ConfigFile.configFileSpecs.isDefaultIncludeSpec) {
        return (p.ConfigFile.configFileSpecs.validatedIncludeSpecs[0], true);
    }

    return (p.ConfigFile.configFileSpecs.getMatchedIncludeSpec(fileName, p.comparePathsOptions), false);
}

internal static ж<ParsedCommandLine> ReloadFileNamesOfParsedCommandLine⁔(/*this*/ ж<ParsedCommandLine> Ꮡp, Δvfs.FS fs) {
    ref var p = ref Ꮡp.DerefOrNull();

    ref var parsedConfig = ref heap<ParsedOptions>(p.ParsedConfig.Value, out var ᏑparsedConfig);
    var evalᴛ1 = p.GetCurrentDirectory();
    var evalᴛ2 = Ꮡp.CompilerOptions();
    var evalᴛ3 = Ꮡp.ContentMapperExtensions();
    var (fileNames, literalFileNamesLen) = getFileNamesFromConfigSpecs(
        p.ConfigFile.configFileSpecs.Value,
        evalᴛ1,
        evalᴛ2,
        fs,
        evalᴛ3);
    parsedConfig.FileNames = fileNames;
    ref var parsedCommandLine = ref heap<ParsedCommandLine>(new ParsedCommandLine(
        ParsedConfig: ᏑparsedConfig,
        ConfigFile: p.ConfigFile,
        Errors: p.Errors,
        Raw: p.Raw,
        CompileOnSave: p.CompileOnSave,
        comparePathsOptions: p.comparePathsOptions,
        wildcardDirectories: p.wildcardDirectories,
        includeGlobs: p.includeGlobs,
        literalFileNamesLen: literalFileNamesLen
    ), out var ᏑparsedCommandLine);
    return ᏑparsedCommandLine;
}

internal static locale.Locale Locale⁔(/*this*/ ж<ParsedCommandLine> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑlocaleOnce.Do([GoFunc("(*ParsedCommandLine).Locale.func1")] () => {
        (Ꮡp.Value.locale, _) = locale.Parse(Ꮡp.CompilerOptions().Locale);
    });
    return p.locale;
}

} // end tsoptions_package

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using maps = maps_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using tracing = go.github.com.microsoft.TypeScript.tsc.@internal.tracing_package;
using tsoptions = go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;
using module = go.github.com.microsoft.TypeScript.tsc.@internal.module_package;

partial class compiler_package {

partial struct projectReferenceParseTask {
    internal @string configName;
    internal ж<tsoptions.ParsedCommandLine> resolved;
    internal slice<ж<projectReferenceParseTask>> subTasks;
}

internal static void parse⁔(/*this*/ ж<projectReferenceParseTask> Ꮡt, ж<projectReferenceParser> ᏑprojectReferenceParser) { GoFrame ᒐ = default; try {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var projectReferenceParser = ref ᏑprojectReferenceParser.DerefOrNull();

    var loader = projectReferenceParser.loader;
    {
        var tr = loader.opts.Tracing; if (tr != nil) {
            var trʗ1 = tr;
            defer(trʗ1.Push(tracing.PhaseParse, "parseJsonSourceFileConfigFileContent", new map<@string, any>{["path"] = Ꮡt.Value.configName}, false), ref ᒐ);
        }
    }
    var evalᴛ1 = loader.toPath(t.configName);
    t.resolved = loader.opts.Host.GetResolvedProjectReference(t.configName, evalᴛ1);
    if (t.resolved == nil) {
        return;
    }
    t.resolved.ParseInputOutputNames();
    var subReferences = t.resolved.ResolvedProjectReferencePaths(); if (len(subReferences) > 0) {
        t.subTasks = createProjectReferenceParseTasks(subReferences);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static slice<ж<projectReferenceParseTask>> createProjectReferenceParseTasks(slice<@string> projectReferences) {
    return core.Map(projectReferences, [GoFunc("createProjectReferenceParseTasks.func1")] ж<projectReferenceParseTask> (@string configName) => Ꮡ(new projectReferenceParseTask(
            configName: configName
        )));
}

partial struct projectReferenceParser {
    internal ж<fileLoader> loader;
    internal core.WorkGroup wg;
    internal collections.SyncMap<tspath.Path, ж<projectReferenceParseTask>> tasksByFileName;
}

internal static partial void parse⁔(/*this*/ ж<projectReferenceParser> Ꮡp, slice<ж<projectReferenceParseTask>> tasks) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.loader.projectReferenceFileMapper.loader = p.loader;
    Ꮡp.start(tasks);
    p.wg.RunAndWait();
    Ꮡp.initMapper(tasks);
}

internal static void start⁔(/*this*/ ж<projectReferenceParser> Ꮡp, slice<ж<projectReferenceParseTask>> tasks) {
    ref var p = ref Ꮡp.DerefOrNull();

    foreach (var (i, task) in range(tasks)) {
        tspath.Path path = p.loader.toPath(task.configName);
        {
            var (loadedTask, loaded) = Ꮡp.ᏑtasksByFileName.LoadOrStore(path, task); if (loaded) {
                tasks[i] = loadedTask;
            } else {
                var taskʗ1 = task;
                p.wg.Queue([GoFunc("(*projectReferenceParser).start.func1")] () => {
                    taskʗ1.parse(Ꮡp);
                    Ꮡp.start(taskʗ1.subTasks);
                });
            }
        }
    }
}

internal static void initMapper⁔(/*this*/ ж<projectReferenceParser> Ꮡp, slice<ж<projectReferenceParseTask>> tasks) {
    ref var p = ref Ꮡp.DerefOrNull();

    nint totalReferences = Ꮡp.ᏑtasksByFileName.Size() + 1;
    p.loader.projectReferenceFileMapper.configToProjectReference = new map<tspath.Path, ж<tsoptions.ParsedCommandLine>>(totalReferences);
    p.loader.projectReferenceFileMapper.referencesInConfigFile = new map<tspath.Path, slice<tspath.Path>>(totalReferences);
    p.loader.projectReferenceFileMapper.sourceToProjectReference = new map<tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>();
    p.loader.projectReferenceFileMapper.outputDtsToProjectReference = new map<tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>();
    var evalᴛ1 = p.loader.projectReferenceFileMapper.rootConfigPath();
    var evalᴛ2 = p.initMapperWorker(tasks, Ꮡ(new collections.Set<ж<projectReferenceParseTask>>()));
    p.loader.projectReferenceFileMapper.referencesInConfigFile[evalᴛ1] = evalᴛ2;
    if (p.loader.projectReferenceFileMapper.Ꮡopts.canUseProjectReferenceSource() && len(p.loader.projectReferenceFileMapper.outputDtsToProjectReference) != 0) {
        var evalᴛ3 = newProjectReferenceDtsFakingHost(ref (p.loader).DerefOrNull());
        p.loader.projectReferenceFileMapper.host = evalᴛ3;
    }
}

internal static slice<tspath.Path> initMapperWorker⁔(/*this*/ ref projectReferenceParser p, slice<ж<projectReferenceParseTask>> tasks, ж<collections.Set<ж<projectReferenceParseTask>>> seen) {
    if (len(tasks) == 0) {
        return default;
    }
    var results = new slice<tspath.Path>(0, len(tasks));
    foreach (var (_, task) in range(tasks)) {
        tspath.Path path = p.loader.toPath(task.configName);
        results = append(results, path);
        if (!seen.AddIfAbsent(task)) {
            continue;
        }
        p.loader.projectReferenceFileMapper.configToProjectReference[path] = task.resolved;
        if (task.resolved != nil && p.loader.projectReferenceFileMapper.opts.Config.ConfigFile != task.resolved.ConfigFile) {
            var evalᴛ1 = task.resolved.SourceToProjectReference();
            maps.Copy<map<tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>, map<tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>, tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>(p.loader.projectReferenceFileMapper.sourceToProjectReference, evalᴛ1);
            var evalᴛ2 = task.resolved.OutputDtsToProjectReference();
            maps.Copy<map<tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>, map<tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>, tspath.Path, ж<tsoptions.SourceOutputAndProjectReference>>(p.loader.projectReferenceFileMapper.outputDtsToProjectReference, evalᴛ2);
            if (p.loader.projectReferenceFileMapper.Ꮡopts.canUseProjectReferenceSource()) {
                @string declDir = task.resolved.CompilerOptions().DeclarationDir;
                if (declDir == ""u8) {
                    declDir = task.resolved.CompilerOptions().OutDir;
                }
                if (declDir != ""u8) {
                    var evalᴛ3 = p.loader.toPath(declDir);
                    p.loader.ᏑdtsDirectories.Add(evalᴛ3);
                }
            }
        }
        var referencesInConfig = p.initMapperWorker(task.subTasks, seen);
        p.loader.projectReferenceFileMapper.referencesInConfigFile[path] = referencesInConfig;
    }
    return results;
}

} // end compiler_package

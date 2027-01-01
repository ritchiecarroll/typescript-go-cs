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
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸPropertyName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸTokenSyntaxKind = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Kind;
global using coreꓸResolutionMode = go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ModuleKind;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using contentmapper = go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using glob = go.github.com.microsoft.TypeScript.tsc.@internal.glob_package;
using iter = go.iter_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using Δvfs = go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package;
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
[assembly: GoTypeAlias("CompilerOptionsValue", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<ParseConfigHost, go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolutionHost>]
[assembly: GoImplement<ParsedCommandLine, go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolvedProjectReference>(Pointer = true)]
[assembly: GoImplement<ParsedCommandLine, go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package.OutputPathsHost>(Pointer = true)]
[assembly: GoImplement<buildOptionsParser, optionParser>(ConstraintProxy = true)]
[assembly: GoImplement<compilerOptionsParser, optionParser>(ConstraintProxy = true)]
[assembly: GoImplement<resolverHost, ParseConfigHost>(Promoted = true)]
[assembly: GoImplement<resolverHost, ParseConfigHost>]
[assembly: GoImplement<resolverHost, go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolutionHost>(Pointer = true)]
[assembly: GoImplement<typeAcquisitionParser, optionParser>(ConstraintProxy = true)]
[assembly: GoImplement<watchOptionsParser, optionParser>(ConstraintProxy = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CommandLineOption))]
[assembly: GoFieldAccess(typeof(ExtendedConfigCacheEntry))]
[assembly: GoFieldAccess(typeof(ParseCommandLineWorkerDiagnostics))]
[assembly: GoFieldAccess(typeof(ParsedBuildCommandLine))]
[assembly: GoFieldAccess(typeof(ParsedCommandLine))]
[assembly: GoFieldAccess(typeof(ParsedOptions))]
[assembly: GoFieldAccess(typeof(TSConfig))]
[assembly: GoFieldAccess(typeof(TsConfigSourceFile))]
[assembly: GoFieldAccess(typeof(astꓸExpression))]
[assembly: GoFieldAccess(typeof(astꓸTokenNode))]
[assembly: GoFieldAccess(typeof(buildOptionsParser))]
[assembly: GoFieldAccess(typeof(commandLineParser))]
[assembly: GoFieldAccess(typeof(compilerOptionsParser))]
[assembly: GoFieldAccess(typeof(configFileSpecs))]
[assembly: GoFieldAccess(typeof(extendsResult))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.PrefixUnaryExpression))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package.Mapper))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.BuildOptions))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.CompilerOptions))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ProjectReference))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.TypeAcquisition))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolvedModule))]
[assembly: GoFieldAccess(typeof(parsedTsconfig))]
[assembly: GoFieldAccess(typeof(projectReferenceParseResult))]
[assembly: GoFieldAccess(typeof(watchOptionsParser))]
[assembly: GoFieldAccess(typeof(wildcardDirectoryMatch))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/commandlineoption.go", "commandlineoption.cs", "ADeeAYKClKaCgpSmgoKUpoKoADqcAQAMHA==", "", "", "153=NewSetFromItems/1/3/1,NewSetFromItems/2/3/2,NewSetFromItems/3/3/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/commandlineparser.go", "commandlineparser.cs", "ABAggqaCpoKmggANHIiClKKigoLogoKCpoiClKKCgICAkIKCgpSQggASHISogqSCpIKkgramjAAHEIKCpqKCgoKCgpSUtIKCgpSCgpTo6oSmooKSgpSClIKClIKUlIKmgoKCgoKClIKUgoKCgpSCgpS2gpSmgpSElIaClKasgoKClIKCgoKCgpSClLaSgrqCgqKCgoK2lJSCpoKCgpTGpLaWgpSWgsaCgpSUtIKCgoLItIKCgsaCpqaCpqKCgoKUgoKClJSClIKkgoKClIKUqLSCgoKUgpTIrIKUgoKClIKClA==", "73-78:1;178-184:1;366-373:1;380-387:2", "", "56=FS/1/1/1,UseCaseSensitiveFileNames/1/1/1,GetCurrentDirectory/1/1/2;90=convertMapToOptions/1/2/1,convertMapToOptions/2/2/3,FS/1/1/9,UseCaseSensitiveFileNames/1/1/9,GetCurrentDirectory/1/1/10")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/contentmappers.go", "contentmappers.cs", "AA4igoKCgpSUgoKClIKClIKClJiCgpSCgpSCgg==")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/declsbuild.go", "declsbuild.cs", "AAoSAAsUAC1k")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/declscompiler.go", "declscompiler.cs", "AAwWpADWAfQDAKYG6A6UgoKUgpSCkoKCgpSClLiCgoKCgpSCgrimiKqIqoI=", "1221-1231:1;1254-1256:1;1263-1265:1;1269-1271:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/declstypeacquisition.go", "declstypeacquisition.cs", "1t4=", "", "", "6=commandLineOptionsToMap/1/1/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/declswatch.go", "declswatch.cs", "AAoQ")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/diagnostics.go", "diagnostics.cs", "ABw4lIQADhwACRQ=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/enummaps.go", "enummaps.cs", "AAwWAG/qAZKWhIKClIKClLYACRIAESIAESLsAAgQygAOHoKmopKClLYACRL+")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/errors.go", "errors.cs", "ABAcooKCgqaigpSmoqSkpMiMAAoeAAIUgpKEgoKUpoKUgoKmpsKmooKUpoKUpKSkpMiClKSkpKQ=", "23-23:1", "", "53=UnknownOptionDiagnostic/1/1/2,AlternateMode/1/1/6,UnknownDidYouMeanDiagnostic/1/1/7,commandLineOptionsToMap/1/1/8")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/namemap.go", "namemap.cs", "AAkUkpKWgoKCgoKCpgAKFoK2hIKClKaChIKCgqY=")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/parsedbuildcommandline.go", "parsedbuildcommandline.cs", "ABk6ooKspqKClA==", "30-36:1;31-35:1.1;41-43:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/parsedcommandline.go", "parsedcommandline.cs", "ABo+ooKClIKCgpSCABtGjAAJFIKCggASKIKWooKUpoKmgqaCgoKUgICAoIKCyoKUgpCCgriigpwACBCmgoKCgoKSuKaCpoKmgoKCgoKUgtyCgoKClIKCgoKUgoKCgsqClIKCgoKUgoKCAAgSoqiigqaCggAGEKaigoKmkoKCgoKCprioooKUpoKmgqaigpSmgqaCqIKmooKCgoKmpoKmooKUqoKuooKCgoampqKClKaigpSmgoSUqqKCgqaCgoKCuIKCgqaCgoK4pqKCgoKCpoK4poKmgoKmgqamooIACA6CAAoWpqKClA==", "136-154:1;140-151:1.1;158-172:1;159-163:1.1;160-162:1.1.1;198-208:1;212-250:1;263-271:1;282-293:1;335-341:1;359-361:1;370-372:1;380-382:1;490-492:1", "", "157=GetCurrentDirectory/1/1/3,UseCaseSensitiveFileNames/1/1/4;473=GetCurrentDirectory/1/1/2,CompilerOptions/1/1/3,ContentMapperExtensions/1/1/5")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/parsinghelpers.go", "parsinghelpers.cs", "ABEggoKUgpSClLiCgoKUgoKCppSmgoCCgoCAgJCCgpCCpKaCgpSmgoCSpICCgqQADhaCgoKAgoKCgraAgoKCgraU9oKCgpSCgoKClKaUgoKUppSCgpSmgpSqgoKClIKCgoKUlAANBoKCgoCCpICCpICCpICCpICCpICCgpSkgIKkgIKkgIK2AAwagqaCpoLugqaCpoLugqaCpoLugqaCpoKmgoKUgpSCpoKCgpSUtLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLSClMa0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLS0tLakpqKClKaigpSUtILGgsaCxrS0tKaigpSClJS0tLS0pqKClIKUgoKUlLS0tLS0tK6CgqiCgoCEgIKAgoCAgICCgpSQAAgOgoKUgoKWgoKCuoK4poaClICAgJCCgoKUkIKmgoKClIKCgIKogIKCgpTIgoKm", "49-51:1;660-664:1;702-707:1;719-721:1;724-729:2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/showconfig.go", "showconfig.cs", "AA0eggAJJgAZOqKClILMgoKCgqiWuKyUuoKCgoKCgpSUqIKogoKCgpSogoKmqIKClIKUqoCCgICAgICCgoCAlJCAgJKsgoKUgpSCgoKmgoKogqaWgqaClIKEgoKUpqS0goSCgoKClIKmhIKCgoSCgpSmgqa2hIKCgqa2goKCgqbIttiqgJaCgoKAgICAgIKCgoCAlJCAgKasroKAgICQgoKQlJSEgoKogqqCqIKWgqiCgpS8goKCgqasooKUgoKCgpSUlKSCgoKUlA==", "16-18:1;154-158:1;286-291:1;308-310:1", "", "25=computeFn/1/14/1,computeFn/2/14/2,computeFn/3/14/3,computeFn/4/14/4,computeFn/5/14/5,computeFn/6/14/6,computeFn/7/14/7,computeFn/8/14/8,computeFn/9/14/9,computeFn/10/14/10,computeFn/11/14/11,computeFn/12/14/12,computeFn/13/14/13,computeFn/14/14/14;58=GetCurrentDirectory/1/1/1,UseCaseSensitiveFileNames/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/tsconfigparsing.go", "tsconfigparsing.cs", "AChI7OwACRIAJWaCgpSCgpSClIKCpqaCgpSCgoKmpoKClIKCgqYADBqCgpQACRaMgoKCgoIAAhCCgpSCgoKktLSCgoKCgoKUggAGEAAMHoKCgoKCgoKUgsim3oKC7gANHKKClKaCuAAJFKiCgpSCgoKUiIKCgqaUtpSigoKUgpSCgpSmgpSClIKUgpSCpqaMgqaUpILGgsiClKYAAhCCgoCCgoKUgoKUgoKYpMqCgoKUpoKCgoKUgqamAAMQgoKClIKUpoKktIKkxoKUpoKClKbIAAISgoKClIKClIKCgpSUgoKCgoKUgoKClJSCuJSmjoKCgoKUgoKCgoKCppaCgpSClJQAChaCgoKUpoIABhCCgoKClMaUxICAgICCgpCCpsKClIKElIKAgICQgoKEopSCsqaCgoKCkIKmjIKClJaGlIKCgoKCgqamhqyCuIKClAALGJQAABaEpr6CgpSCgoKCpoKUgoKUgoKCgoKmgoKCgpaCgrisrIKClKaCgpSmgqaylKSkpoKUpqSClKSOtMymgoKklK6CgoKClIKmgpSAgICAgoKQgqSCgoKUpIKClLSCgpSClIKClLqigoKUpoKCgoLupoKCgpSmgoKCgpSmgoKC1qyCgpSCgoKCgoKUgoKClNymgoKC7oKmgrgAAhCClIqClKaCpoKCkoK4po6CuIKCpoKCpoKCgqoAAhKCooKCgpKClIKClKaCgoKUlIKKppKCgoKCgqKAgqSCgIKAgoKCgpSClIK4lKaCgoKCggAIDoKCgoCCpICCgra4hIKmgoKCgqaClIKUgpSClIKUgoKmpAAJFIKCAAISAAIWlIKClKaCgoKCgoKkkoKCgoKCgraCgpKmlIKCgoKClIKCgoKClJSCgqTIgoKCgoKCgoKClIKUpoKClIKCgoKIgoKCgoKmgoKCgoKmgoKCgqaCpgALGIKmgoKUgoKCgoKCtIKCpoKClIKCgoaCgoKCgpTY1IK0goLYlIK2goKGgoKUgoKCgoKilIKUgqrCgpKCgoKClIKU5KaSgoKCgoKCgpSCkpSCkpSCpO6mkoKCkqYAFyqigoKmgqaCgoKCgpSUgoKCgoKUgoKUpqaCgpSClKaGgqaMgoKUlIKUgoKUlKaCgpKClLiCgpSmspKCgoKmuLKCgoKCgoKAhqSmpqaCgoKYuIKugoKUgoKUgoKUgoKAhra4ooKUgoKCgpSCgpSCgsa4gpSUgpSCqoKClK6CgoKAhraswoKClKaygoKClIKCyqaigoKCpqaCpoKCgoKClKaClKaigqqCgICAgIKCgoKUlJCUgpSClIKUgpSClIKUgpSClIKUgryCgoKCpoKUiIKUgoiUpqqigoKCpoKUgoKClIIAAxaOgoiIiIKCgoaChoKCpoKCgoKCgoKUgoKUgoKCpgABEJKClJyCgoK4goCAgICCgpCCgICAgIKCkIKAgICAgoKQgraigoKClJSClIKCgoKmgpSmooKUgpSClKiOgqYAABCCgoSmhg==", "189-257:1;251-251:1.1;415-422:1;425-427:2;610-610:1;611-611:2;628-630:1;644-660:1;885-887:1;1123-1179:1;1129-1164:1.1;1136-1153:1.1.1;1265-1282:1;1283-1283:2;1300-1300:3;1385-1385:4;1403-1405:5;1414-1416:6;1455-1457:7;1460-1475:8;1477-1506:9;1479-1479:9.1;1547-1554:1;1615-1620:1;1631-1639:1;1645-1658:1;1649-1651:1.1;1664-1671:1;1666-1668:1.1;1686-1703:1;1696-1698:1.1;1725-1727:1;1747-1749:1;1757-1759:1;1831-1839:1;1942-1942:1;1975-1975:2;1996-1999:3;2014-2016:4;2017-2019:5;2020-2022:6", "", "55=commandLineOptionsToMap/1/1/4;65=commandLineOptionsToMap/1/1/3;208=Name/1/1/2,extraKeyDidYouMeanDiagnostics/1/1/3;215=Name/1/1/4;254=GetTextOfPropertyName/1/1/4;578=Values/1/1/2;814=Elements/1/1/2;970=ParseSourceFile/1/1/1;978=NewNodeList/1/1/1,NewToken/1/1/1,NewSourceFile/1/1/1,AsSourceFile/1/1/1;1100=FS/1/1/1,UseCaseSensitiveFileNames/1/1/1;1471=GetNormalizedAbsolutePath/1/1/1;1490=Invoke/1/1/5,FS/1/1/14,UseCaseSensitiveFileNames/1/1/14;2041=GetDirectoryPath/1/1/3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/tsoptions/wildcarddirectories.go", "wildcarddirectories.cs", "AAoUAAAcgqaUgpSUgoKCpoKCgoKUgpSCpoKCgpSUgqaCzIKCgoLcpoKClAAIFISChIKCgpiUAAcQgoKCggAHEA==", "", "", "95=toCanonicalKey/1/1/1;107=toCanonicalKey/1/1/1")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using contentmapper = go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using glob = go.github.com.microsoft.TypeScript.tsc.@internal.glob_package;
using iter = go.iter_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using Δvfs = go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("tsoptions", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/tsoptions")]
public static partial class tsoptions_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface optionParser {}
    internal partial struct buildOptionsParser {}
    [GoBoxViews] internal partial struct commandLineParser {}
    internal partial struct compilerOptionsParser {}
    internal partial struct configFileSpecs {}
    [GoBoxViews] internal partial struct extendsResult {}
    internal partial struct extraValidation {}
    internal partial struct impliedOption {}
    internal partial struct jsonConversionNotifier {}
    internal partial struct parsedTsconfig {}
    internal partial struct projectReferenceParseResult {}
    internal partial struct propOfRaw {}
    internal partial struct resolverHost {}
    internal partial struct tsConfigOptions {}
    internal partial struct typeAcquisitionParser {}
    internal partial struct watchOptionsParser {}
    internal partial struct wildcardDirectoryMatch {}
    [GoLocalName("CompilerOptionsValue", Stored = typeof(object))] public partial interface CompilerOptionsValueᴅ {}
    public partial interface ExtendedConfigCache {}
    public partial interface ParseConfigHost {}
    public partial struct AlternateModeDiagnostics {}
    public partial struct CommandLineOption {}
    public partial struct CommandLineOptionKind {}
    public partial struct CommandLineOptionNameMap {}
    public partial struct DidYouMeanOptionsDiagnostics {}
    public partial struct ExtendedConfigCacheEntry {}
    public partial struct NameMap {}
    public partial struct ParseCommandLineWorkerDiagnostics {}
    [GoBoxViews] public partial struct ParsedBuildCommandLine {}
    [GoBoxViews] public partial struct ParsedCommandLine {}
    public partial struct ParsedOptions {}
    public partial struct SourceOutputAndProjectReference {}
    public partial struct TSConfig {}
    public partial struct TsConfigSourceFile {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcontentmapper() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdebug() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.debug_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸglob() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.glob_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjsnum() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.jsnum_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸlocale() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.locale_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸmodule() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.module_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸoutputpaths() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸpackagejson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸparser() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.parser_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfs() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfsꓸvfsmatch() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs.vfsmatch_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(tsoptions_package.CommandLineOption)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛCommandLineOption;
[GoMethodHost(typeof(tsoptions_package.CommandLineOptionNameMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛCommandLineOptionNameMap;
[GoMethodHost(typeof(tsoptions_package.ExtendedConfigCacheEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛExtendedConfigCacheEntry;
[GoMethodHost(typeof(tsoptions_package.NameMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛNameMap;
[GoMethodHost(typeof(tsoptions_package.ParsedBuildCommandLine)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛParsedBuildCommandLine;
[GoMethodHost(typeof(tsoptions_package.ParsedCommandLine)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛParsedCommandLine;
[GoMethodHost(typeof(tsoptions_package.buildOptionsParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛbuildOptionsParser;
[GoMethodHost(typeof(tsoptions_package.commandLineParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛcommandLineParser;
[GoMethodHost(typeof(tsoptions_package.compilerOptionsParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛcompilerOptionsParser;
[GoMethodHost(typeof(tsoptions_package.configFileSpecs)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛconfigFileSpecs;
[GoMethodHost(typeof(tsoptions_package.resolverHost)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛresolverHost;
[GoMethodHost(typeof(tsoptions_package.typeAcquisitionParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛtypeAcquisitionParser;
[GoMethodHost(typeof(tsoptions_package.watchOptionsParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class tsoptionsᴛwatchOptionsParser;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class tsoptionsᴛCommandLineOption {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.Set<@string>> DeprecatedKeys(this ref CommandLineOption o) => tsoptions_package.DeprecatedKeys⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.OrderedMap<@string, any>> EnumMap(this ref CommandLineOption o) => tsoptions_package.EnumMap⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CommandLineOption> Elements(this ref CommandLineOption o) => tsoptions_package.Elements⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool DisallowNullOrUndefined(this ref CommandLineOption o) => tsoptions_package.DisallowNullOrUndefined⁔(ref o);
}
partial class tsoptionsᴛCommandLineOptionNameMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CommandLineOption> Get(this CommandLineOptionNameMap m, @string name) => tsoptions_package.Get⁔(m, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CommandLineOption> GetSpellingSuggestion(this CommandLineOptionNameMap m, @string name) => tsoptions_package.GetSpellingSuggestion⁔(m, name);
}
partial class tsoptionsᴛExtendedConfigCacheEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ExtendedFileNames(this ref ExtendedConfigCacheEntry e) => tsoptions_package.ExtendedFileNames⁔(ref e);
}
partial class tsoptionsᴛNameMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CommandLineOption> Get(this ref NameMap nm, @string name) => tsoptions_package.Get⁔(ref nm, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CommandLineOption> GetFromShort(this ref NameMap nm, @string shortName) => tsoptions_package.GetFromShort⁔(ref nm, shortName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CommandLineOption> GetOptionDeclarationFromName(this ref NameMap nm, @string optionName, bool allowShort) => tsoptions_package.GetOptionDeclarationFromName⁔(ref nm, optionName, allowShort);
}
partial class tsoptionsᴛParsedBuildCommandLine {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ResolvedProjectPaths(this ж<ParsedBuildCommandLine> Ꮡp) => tsoptions_package.ResolvedProjectPaths⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static locale.Locale Locale(this ж<ParsedBuildCommandLine> Ꮡp) => tsoptions_package.Locale⁔(Ꮡp);
}
partial class tsoptionsᴛParsedCommandLine {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string fileGlob, @string recursiveFileGlob) fileGlobPatterns(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.fileGlobPatterns⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParsedCommandLine> WithFileNames(this ref ParsedCommandLine p, slice<@string> fileNames) => tsoptions_package.WithFileNames⁔(ref p, fileNames);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ConfigName(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.ConfigName⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<tspath.Path, ж<SourceOutputAndProjectReference>> SourceToProjectReference(this ref ParsedCommandLine p) => tsoptions_package.SourceToProjectReference⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<tspath.Path, ж<SourceOutputAndProjectReference>> OutputDtsToProjectReference(this ref ParsedCommandLine p) => tsoptions_package.OutputDtsToProjectReference⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ParseInputOutputNames(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.ParseInputOutputNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string CommonSourceDirectory(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.CommonSourceDirectory⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool checkSourceFilesBelongToPath(this ref ParsedCommandLine p, slice<@string> sourceFiles, @string rootDirectory) => tsoptions_package.checkSourceFilesBelongToPath⁔(ref p, sourceFiles, rootDirectory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetCurrentDirectory(this ref ParsedCommandLine p) => tsoptions_package.GetCurrentDirectory⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UseCaseSensitiveFileNames(this ref ParsedCommandLine p) => tsoptions_package.UseCaseSensitiveFileNames⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static iter.Seq2<@string, @string> getOutputDeclarationAndSourceFileNames(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.getOutputDeclarationAndSourceFileNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<@string> GetOutputFileNames(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.GetOutputFileNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetBuildInfoFileName(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.GetBuildInfoFileName⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, bool> WildcardDirectories(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.WildcardDirectories⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<glob.Glob>> WildcardDirectoryGlobs(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.WildcardDirectoryGlobs⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> LiteralFileNames(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.LiteralFileNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetParsedOptions(this ref ParsedCommandLine p, ж<ParsedOptions> Ꮡo) => tsoptions_package.SetParsedOptions⁔(ref p, Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCompilerOptions(this ref ParsedCommandLine p, ж<core.CompilerOptions> Ꮡo) => tsoptions_package.SetCompilerOptions⁔(ref p, Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<core.CompilerOptions> CompilerOptions(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.CompilerOptions⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetTypeAcquisition(this ref ParsedCommandLine p, ж<core.TypeAcquisition> Ꮡo) => tsoptions_package.SetTypeAcquisition⁔(ref p, Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<core.TypeAcquisition> TypeAcquisition(this ref ParsedCommandLine p) => tsoptions_package.TypeAcquisition⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> FileNames(this ref ParsedCommandLine p) => tsoptions_package.FileNames⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<tspath.Path, @string> FileNamesByPath(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.FileNamesByPath⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<core.ProjectReference>> ProjectReferences(this ref ParsedCommandLine p) => tsoptions_package.ProjectReferences⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<contentmapper.Mapper>> ContentMappers(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.ContentMappers⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ContentMapperExtensions(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.ContentMapperExtensions⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<contentmapper.Mapper> GetContentMapperForFileName(this ж<ParsedCommandLine> Ꮡp, @string fileName) => tsoptions_package.GetContentMapperForFileName⁔(Ꮡp, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ResolvedProjectReferencePaths(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.ResolvedProjectReferencePaths⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ExtendedSourceFiles(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.ExtendedSourceFiles⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetConfigFileParsingDiagnostics(this ref ParsedCommandLine p) => tsoptions_package.GetConfigFileParsingDiagnostics⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool PossiblyMatchesFileName(this ж<ParsedCommandLine> Ꮡp, @string fileName) => tsoptions_package.PossiblyMatchesFileName⁔(Ꮡp, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool PossiblyMatchesDirectoryName(this ж<ParsedCommandLine> Ꮡp, tspath.Path directoryPath) => tsoptions_package.PossiblyMatchesDirectoryName⁔(Ꮡp, directoryPath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetMatchedFileSpec(this ref ParsedCommandLine p, @string fileName) => tsoptions_package.GetMatchedFileSpec⁔(ref p, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, bool) GetMatchedIncludeSpec(this ref ParsedCommandLine p, @string fileName) => tsoptions_package.GetMatchedIncludeSpec⁔(ref p, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParsedCommandLine> ReloadFileNamesOfParsedCommandLine(this ж<ParsedCommandLine> Ꮡp, Δvfs.FS fs) => tsoptions_package.ReloadFileNamesOfParsedCommandLine⁔(Ꮡp, fs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static locale.Locale Locale(this ж<ParsedCommandLine> Ꮡp) => tsoptions_package.Locale⁔(Ꮡp);
}
partial class tsoptionsᴛbuildOptionsParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> ParseOption(this ref buildOptionsParser o, @string key, any value) => tsoptions_package.ParseOption⁔(ref o, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownOptionDiagnostic(this ref buildOptionsParser o) => tsoptions_package.UnknownOptionDiagnostic⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownDidYouMeanDiagnostic(this ref buildOptionsParser o) => tsoptions_package.UnknownDidYouMeanDiagnostic⁔(ref o);
}
partial class tsoptionsᴛcommandLineParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<AlternateModeDiagnostics> AlternateMode(this ref commandLineParser p) => tsoptions_package.AlternateMode⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<CommandLineOption>> OptionsDeclarations(this ref commandLineParser p) => tsoptions_package.OptionsDeclarations⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownOptionDiagnostic(this ref commandLineParser p) => tsoptions_package.UnknownOptionDiagnostic⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownDidYouMeanDiagnostic(this ref commandLineParser p) => tsoptions_package.UnknownDidYouMeanDiagnostic⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseStrings(this ж<commandLineParser> Ꮡp, slice<@string> args) => tsoptions_package.parseStrings⁔(Ꮡp, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseResponseFile(this ж<commandLineParser> Ꮡp, @string fileName) => tsoptions_package.parseResponseFile⁔(Ꮡp, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint parseOptionValue(this ref commandLineParser p, slice<@string> args, nint i, ж<CommandLineOption> Ꮡopt, ж<diagnostics.Message> Ꮡdiag) => tsoptions_package.parseOptionValue⁔(ref p, args, i, Ꮡopt, Ꮡdiag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<any>, slice<ж<ast.Diagnostic>>) parseListTypeOption(this ref commandLineParser p, ж<CommandLineOption> Ꮡopt, @string value) => tsoptions_package.parseListTypeOption⁔(ref p, Ꮡopt, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> createUnknownOptionError(this ref commandLineParser parser, @string unknownOption, @string unknownOptionErrorText, ж<ast.Node> Ꮡnode, ж<ast.SourceFile> ᏑsourceFile) => tsoptions_package.createUnknownOptionError⁔(ref parser, unknownOption, unknownOptionErrorText, Ꮡnode, ᏑsourceFile);
}
partial class tsoptionsᴛcompilerOptionsParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> ParseOption(this ref compilerOptionsParser o, @string key, any value) => tsoptions_package.ParseOption⁔(ref o, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownOptionDiagnostic(this ref compilerOptionsParser o) => tsoptions_package.UnknownOptionDiagnostic⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownDidYouMeanDiagnostic(this ref compilerOptionsParser o) => tsoptions_package.UnknownDidYouMeanDiagnostic⁔(ref o);
}
partial class tsoptionsᴛconfigFileSpecs {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool matchesExclude(this ref configFileSpecs c, @string fileName, tspath.ComparePathsOptions comparePathsOptions) => tsoptions_package.matchesExclude⁔(ref c, fileName, comparePathsOptions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getMatchedIncludeSpec(this ref configFileSpecs c, @string fileName, tspath.ComparePathsOptions comparePathsOptions) => tsoptions_package.getMatchedIncludeSpec⁔(ref c, fileName, comparePathsOptions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string getMatchedFileSpec(this ref configFileSpecs c, @string fileName, tspath.ComparePathsOptions comparePathsOptions) => tsoptions_package.getMatchedFileSpec⁔(ref c, fileName, comparePathsOptions);
}
partial class tsoptionsᴛresolverHost {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Trace(this ref resolverHost r, @string msg) => tsoptions_package.Trace⁔(ref r, msg);
}
partial class tsoptionsᴛtypeAcquisitionParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> ParseOption(this ref typeAcquisitionParser o, @string key, any value) => tsoptions_package.ParseOption⁔(ref o, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownOptionDiagnostic(this ref typeAcquisitionParser o) => tsoptions_package.UnknownOptionDiagnostic⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownDidYouMeanDiagnostic(this ref typeAcquisitionParser o) => tsoptions_package.UnknownDidYouMeanDiagnostic⁔(ref o);
}
partial class tsoptionsᴛwatchOptionsParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> ParseOption(this ref watchOptionsParser o, @string key, any value) => tsoptions_package.ParseOption⁔(ref o, key, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownOptionDiagnostic(this ref watchOptionsParser o) => tsoptions_package.UnknownOptionDiagnostic⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<diagnostics.Message> UnknownDidYouMeanDiagnostic(this ref watchOptionsParser o) => tsoptions_package.UnknownDidYouMeanDiagnostic⁔(ref o);
}
// </MethodForwarders>

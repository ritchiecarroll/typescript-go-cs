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
global using astꓸDeclarationName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸExpression = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportAttributesNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸImportClauseNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸLiteralLikeNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸModuleName = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStringLiteralLike = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using astꓸStringLiteralNode = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node;
global using coreꓸResolutionMode = go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ModuleKind;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using checker = go.github.com.microsoft.TypeScript.tsc.@internal.checker_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using contentmapper = go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package;
using context = go.context_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using declarations = go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using fs = go.io.fs_package;
using io = go.io_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using module = go.github.com.microsoft.TypeScript.tsc.@internal.module_package;
using packagejson = go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using sourcemap = go.github.com.microsoft.TypeScript.tsc.@internal.sourcemap_package;
using symlinks = go.github.com.microsoft.TypeScript.tsc.@internal.symlinks_package;
using time = go.time_package;
using tracing = go.github.com.microsoft.TypeScript.tsc.@internal.tracing_package;
using tsoptions = go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using Δvfs = go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.microsoft.TypeScript.tsc.@internal.compiler_package;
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
[assembly: GoImplement<CompilerHost, go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolutionHost>]
[assembly: GoImplement<EmitHost, SourceFileMayBeEmittedHost>]
[assembly: GoImplement<Program, ProgramLike>(Pointer = true)]
[assembly: GoImplement<Program, SourceFileMayBeEmittedHost>(Pointer = true)]
[assembly: GoImplement<Program, go.github.com.microsoft.TypeScript.tsc.@internal.checker_package.Program>(Pointer = true)]
[assembly: GoImplement<Program, go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package.OutputPathsHost>(Pointer = true)]
[assembly: GoImplement<checkerPool, CheckerPool>(Pointer = true)]
[assembly: GoImplement<compilerHost, CompilerHost>(Pointer = true)]
[assembly: GoImplement<compilerHost, go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package.ParseConfigHost>(Pointer = true)]
[assembly: GoImplement<declarationMapSource, go.github.com.microsoft.TypeScript.tsc.@internal.sourcemap_package.Source>(Pointer = true)]
[assembly: GoImplement<emitHost, EmitHost>(Pointer = true)]
[assembly: GoImplement<emitHost, SourceFileMayBeEmittedHost>(Pointer = true)]
[assembly: GoImplement<emitHost, go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package.OutputPathsHost>(Pointer = true)]
[assembly: GoImplement<go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package.OutputPaths, go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package.OutputPaths>(Pointer = true)]
[assembly: GoImplement<go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package.DeclarationTransformer, declarationTransformer>(Pointer = true)]
[assembly: GoImplement<go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package.SupplementalReferencesTransformer, declarationTransformer>(Pointer = true)]
[assembly: GoImplement<parseTask, go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.HasFileName>(Pointer = true)]
[assembly: GoImplement<projectReferenceDtsFakingHost, go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolutionHost>(Pointer = true)]
[assembly: GoImplement<projectReferenceDtsFakingVfs, go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package.FS>(Pointer = true)]
[assembly: GoImplement<redirectsFile, go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.HasFileName>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("github.com/microsoft/TypeScript/tsc")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(EmitResult))]
[assembly: GoFieldAccess(typeof(FileIncludeReason))]
[assembly: GoFieldAccess(typeof(LibFile))]
[assembly: GoFieldAccess(typeof(Program))]
[assembly: GoFieldAccess(typeof(WriteFileData))]
[assembly: GoFieldAccess(typeof(astꓸLiteralLikeNode))]
[assembly: GoFieldAccess(typeof(astꓸModuleName))]
[assembly: GoFieldAccess(typeof(automaticTypeDirectiveFileData))]
[assembly: GoFieldAccess(typeof(checkerPool))]
[assembly: GoFieldAccess(typeof(emitter))]
[assembly: GoFieldAccess(typeof(fileLoader))]
[assembly: GoFieldAccess(typeof(filesParser))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.CheckJsDirective))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.FileReference))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.Node))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package.SourceFile))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.checker_package.Checker))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package.DiagnosticDirectiveError))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package.InitializeError))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package.InvalidVirtualExtensionError))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package.ProjectError))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package.SupplementalFileCollisionError))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package.TransformError))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.CompilerOptions))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package.ProjectReference))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolvedModule))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.module_package.ResolvedTypeReferenceDirective))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package.InfoCacheEntry))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package.PackageJson))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.symlinks_package.KnownDirectoryLink))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package.ParsedCommandLine))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package.SourceOutputAndProjectReference))]
[assembly: GoFieldAccess(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package.TsConfigSourceFile))]
[assembly: GoFieldAccess(typeof(includeExplainingDiagnostic))]
[assembly: GoFieldAccess(typeof(includeProcessor))]
[assembly: GoFieldAccess(typeof(jsxRuntimeImportSpecifier))]
[assembly: GoFieldAccess(typeof(lazyValue<>))]
[assembly: GoFieldAccess(typeof(libResolution))]
[assembly: GoFieldAccess(typeof(packageNamesInfo))]
[assembly: GoFieldAccess(typeof(parseTask))]
[assembly: GoFieldAccess(typeof(parseTaskData))]
[assembly: GoFieldAccess(typeof(projectReferenceDtsFakingVfs))]
[assembly: GoFieldAccess(typeof(projectReferenceFileMapper))]
[assembly: GoFieldAccess(typeof(projectReferenceParseTask))]
[assembly: GoFieldAccess(typeof(projectReferenceParser))]
[assembly: GoFieldAccess(typeof(redirectsFile))]
[assembly: GoFieldAccess(typeof(referenceFileLocation))]
[assembly: GoFieldAccess(typeof(referencedFileData))]
[assembly: GoFieldAccess(typeof(sourceFileFromReferenceDiagnostic))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/checkerpool.go", "checkerpool.cs", "AB5IAA2+AYKC3ILKAAUmgoKmgoKCgoKCpoKClIKCgoKClIKCgqaCgoK4goKCgpSCgoKCgoKmgoKCgriClAACEoKClIKClLKCgoKUgpSUpoIAAhiCAAIUgoKCgoKUgoKUgoKUpoKmooKCgoKmlO6qooKUgoKCgr6igqaigoKCgoK6ooKmgoKCgoKCgoKUyJSCgoKCgoKCgpKCgpSCgpSChoKCuIKCgpSCggAEEIKCgpSCgpKCgpSCgoKUgqaqooKCgpKCgoKUpqKCgpKUrKKUgoKCkoKCgoKmlKY=", "245-255:1;334-336:1;352-354:1;364-415:1;368-374:1.1;451-455:1;463-465:1;478-486:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/emitHost.go", "emitHost.cs", "ACI8AAYQooLcgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmpKaCpoKmgoKClIKmgqaCpoKmgqaCpoKmgoI=", "", "", "46=GetEmitResolver/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/emitter.go", "emitter.cs", "AC5cooKkoqKC7oKCzLKCpIKUprKCpIKCgpSmopYAAhamyKKCloKUlIKClKYABxKEgqiWgqiUgriCpoKCppaWgpSmspSCpoKCpoKmgqSUAA4YmIKUspSClIKUgqaCkpSEpoKCpoKCgqYADSCCgIKCsoKUgoKUtpTMggAHEKKC7oKClMSCgoIACRaUgoKCAAgOAAYQgoKkgoKogoKCgqS4qIKClMqCgoKSgqimgoKUpqKohoKClKaygpSCgoYABhCElJSmsoSmgoKChgAGEISCAAkYpgALGKSEgqiCqoKogqiCqoKogqiCqIKCsri4poKClKqCpoSCgpSCgoI=", "273-282:1;540-540:1;557-559:1;569-569:1", "", "70=Options/1/1/1,NewDeclarationTransformer/1/1/1,NewSupplementalReferencesTransformer/1/1/2;209=IsTrue/1/5/1,IsTrue/2/5/3,IsTrue/3/5/4,IsTrue/4/5/5,IsTrue/5/5/6;265=IsTrue/1/2/1,GetEmitScriptTarget/1/1/6,IsTrue/2/2/8;300=IfElse/1/1/1;318=OriginalFileName/1/1/1,ComputeECMALineStarts/1/1/3;337=NormalizeSlashes/1/1/1,GetBaseFileName/1/1/1,getSourceRoot/1/1/2,getSourceMapDirectory/1/1/3,UseCaseSensitiveFileNames/1/1/5,GetCurrentDirectory/1/1/6;352=Sources/1/1/1,RawSourceMap/1/1/2;396=GetDiagnostics/1/1/2;423=FileName/1/1/1,FileExtensionIs/1/1/1;444=FileName/1/1/1,GetCurrentDirectory/1/1/3,CommonSourceDirectory/1/1/4,UseCaseSensitiveFileNames/1/1/5;471=FileName/1/1/1,GetCurrentDirectory/1/1/3,CommonSourceDirectory/1/1/4,UseCaseSensitiveFileNames/1/1/5;480=NormalizePath/1/1/2,GetDirectoryPath/1/1/2,CombinePaths/1/1/3,UseCaseSensitiveFileNames/1/1/6,GetCurrentDirectory/1/1/7,GetRelativePathToDirectoryOrUrl/1/1/1;547=UseCaseSensitiveFileNames/1/1/1,GetCurrentDirectory/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/fileInclude.go", "fileInclude.cs", "ADJygoKClKa4ooKUAAgSgqaCgqaipoKmgqaigoKUgoKCgoKilIKCgoKClMiC/tra2tiigoKYlIKUuLKClJSCgrKCkoKClMamxoKCgqSmgqTYgpKAgpTWgsTYsoKClIKCxLSAkoLExoLEAAgIxILE5sTYsoKUgpSClLKCgqSCguiCgoLogoKkgIKC+KS0prKCgpSUpKSkpA==", "156-160:1;157-159:1.1;163-165:2;164-164:2.1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/fileloader.go", "fileloader.cs", "AFnKAZSCpoIAHVKIgoKCgoKClAAPIIKSgrSylIKCgoKWsoKC3oKmloKUpoKmgoKCAAcQgoKCgoKUksqCgoIACBKmgoKCgpSUgtzcgoKCgraCgoKCpIKCggAKFgALGIK4pqK4goKmuIKmgqqkgpSEgoKUgoKCpqaCgsqSlIKCgoKEyoLusoKUgoLagpQAAhaigoKChJSCgoKAgoKkgoKClJSUlKaCgIKkgIKUgpSkpLakpKSClIKClLS0tLS0goKUpqTGqIKClKSkpKS2pqKmggAGFIKClKSkpKSkAAQQooKCpqaCgoLuqIKAgqSCgIKUpKSkpKSkpMaogoKUqKKClIKCpqKCgoKUgpKaooKCgpSClIKC3KaCgoKmpoyCgpSCgoKClMaCpoKUpoKmgqaCgoK4xoKClIKUggAHENyCAAkU3LKCgpSCtJSCgrKCgoKCgqSC7pSCAAcQyoK4goK4soKkgpSUgpSCgoKCgoK4goKCgoLulIKCgrqCpoKClIKCgqaCgoKUgqaChIIAARCUnIIAESKClJSigoKCgoKCpqKCpoKCgoKCgoKClO6CpqKAgrSmiIKCgoKUgoKClJSClKaCgoKUlKaigpS4ooKUuIKCgoKCgpS0tLSCuIKCuIKmpqKCqIKClIKCgpQAAhSClIKm", "345-347:1", "", "136=DefaultLibraryPath/1/1/2,GetCurrentDirectory/1/2/2,GetNormalizedAbsolutePath/1/1/2,FS/1/1/4,UseCaseSensitiveFileNames/1/1/4,GetCurrentDirectory/2/2/5,NewWorkGroup/1/1/8,ContentMapperExtensions/1/1/14;322=NewWorkGroup/1/1/2;356=GetImpliedNodeFormatForFile/1/1/1;369=Contains/1/1/1;392=GetExternalModuleIndicatorOptions/1/1/3;543=NewTextRange/1/1/2,AddMessageChain/1/1/5;754=toPath/1/1/3;926=GetResolutionDiagnostic/1/1/1,IsTrue/1/1/2,GetAllowJS/1/1/3,Imports/1/3/4,Imports/2/3/4,IsInJSFile/1/1/4,Imports/3/3/4;929=IfElse/1/1/9;1096=GetResolvePackageJsonExports/1/1/1,GetResolvePackageJsonImports/1/1/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/filesparser.go", "filesparser.cs", "ADJmgqaCprKCgoKUhpSClIKCgqaCgoKCooKCAAgSAAoSyoKChpSmgoKUgqaCgpSUgoKCkoKClKamgrLugoLKAAcQgoIAChSUgsymsoKUgoKCgoKUAAkUgoIABxAACBIABhCigoKCpqKCAAoYooKmsoKCgoKCprKCpIKCgpSEuoKmgoaCgqaCpoKCgoKEgqaCgqa4ooKUgoKClIaCgqamgoKUgoKCgoKClIKCgoKCpgAAEIIACgKiiIKClJSCgqiCgoKUgoKClIIADRSEgoKCppSmgoKClLiClIKmgoKCiAAMEqKClAAIDIKClIKCuIKsgoKkpoKCgpSmlIKmgoKmgoKUlIKCgpSCgpSUgoKUlILKgpSCgqaCgoKCpoK4ABYusoKCgoKU", "278-326:1;379-543:1", "", "98=Flatten/1/1/5,Join/1/1/5;180=FileName/1/1/1;194=NormalizePath/1/1/1;425=ParseOptions/1/1/1,ContentMapperParseOptions/1/1/2,ContentMapper/1/1/5,IsContentMapperFailureStub/1/1/6;471=ParseOptions/1/1/1,ContentMapperParseOptions/1/1/2,ContentMapper/1/1/5,IsContentMapperFailureStub/1/1/6;490=Path/1/1/4")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/host.go", "host.cs", "AB5CAAoWAAAQpgAAEIK0AAkUgqaCpoKmoqaCgoKUpoKClIKClIKClKaCpqKC", "64-64:1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/includeprocessor.go", "includeprocessor.cs", "ABs4gtyigoKCpIKCgriCgoLKpqKmgoYACRQACxiigqaCpqKCgoKGpqamgoKmgqaqgpSCgoKClIKClJSCgtyCguyCgpSC/IKSgoK26oI=", "36-55:1;64-66:1;99-110:1", "", "148=Invoke/1/1/2;156=FileName/1/1/2,Invoke/1/1/2;168=Invoke/1/1/2")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/processingDiagnostic.go", "processingDiagnostic.cs", "ABk2ggAJFIKmgpSCgpSkgoKC3Oak2KKCgoKCgoKCpoKCgoKCgriSgpSSqoKCgoKUlIKUgoKCgpSCpoKClIKUgpSClA==", "80-89:1;90-96:2;106-106:3")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/program.go", "program.cs", "ADVmggAIEqKCgpSUprKCggAhbIKogqaCqIKogoKClKiCgoKClKiCqoKugpKUqIKogqaCpoKmgoKmgsaCpoKmiKiCpoKmlrqCgoKCgoKCgoKCgqaCuJSCgoK6goKCpqaCgoLEkoKCggACFqKClIKCgpQAAxSigoKCpoKCgoKIgoKCgoKUgpSsgoKCpoKYkpSSlIKUgoKElJKUkqgACRKCgoKCkoKCgpKCgoKSgraCpqKCpoKUgoK6gqayAAIiooKCgpSCgoKUpqKClIKCprKmsqayprKmgoKYooKUkoKUpoKCgoKCqoKmgpSCgoK4pqKUkoKChLimgraigoKCkoK0gqaogoKUpoKCAAMQgoKUqoKClKaCkoKmpqKClIKmgqqigoKCgoLKrIKCgpSClKaCgoKCoqaCAAIQooKClIKCgpSmgoKCgpSCuqKCgqKmgoKClKKCgqaUpqKCiIKUAAMUgoKUhoKCgpSCgoK2gpSCpqKClJSqgqaCgoKCpKaCpqIACBCigoKUgoKCuKKClIKmoq6igqaCpoKCmqaigoKUlAAJBqKUgoKClKaSgoKUpqiSgoaUpqKmgpSmsoKCgpSUgqbCgoKUpqKCgoKmoqaSgoKCgpSCpoKCvISCgoKClIKkpoKmgqaClIKUgqaCpoKmgqaCpoKmgqaClIKmgoKUgriCgpSCuIKClIK4gqaUgoKCpoKCAA4YqMKigpSUgpSmwqKCooKCgoKCgqamlIKUpoCAgKCGgpSCgoKUgoKUgqaQlIKClIK4hKaCgriCpoKmgoLYjIKCuAAAEIKCgoKmgoSCgoKClJSCgpQACBC4gqaCgriCpoKClIKkgpSCpoKClIKkgriCgsiCgsiUgqaCgpSClIKmgqaEgoKClJSChIKsgpaSgoSCgoSUpoKClKiElMqSgoKCgpS4gpKmoraigpKCgpSmkoaCgpSCgoKClIK4goKUuIKCgoKClrimgqiCpoKClIKYpqKmooKUqqIABBKigoKogpSCgoLIgoKCpoKGgqaCpqKCgpSCooKUgoKCppSWgoIACBSmooKWgoKClIKCgoKGgoKCgpaCpoKmpqKCpoKmgpKCgqaCgqamgoKUqoKCgqqCgpSCgoKCgoKUgoKClIKCgqaCgpSCpoKCgpSmgoKClKaCgoKUgoKClKaCgoKUpoKCgpSmgqaCpoKmgtaCpoLWooKClIKCgoKUpqaC1oKCpoKClKaCgpSmooKKAAYQpoKCgoKCAAcQuAAgQqKAgsaCzIK4gqqCgoKClIIABxCCwoKSloKWgsqCloKolqqCgoKClIKUgoKCpgAULIKCgqYABhCClMqClIKCgqamAAAQgpSSgpSClKaChpSYgpaUgpSChKaCuKaCpoKCpoKCgoKCpqaCpoKmogACEIKogqiiqqKGgqKCkpSSlKaCmIKCooKCuISCqKaigoKUgpSmoraCkoKmpoKmooKUpqK2goKUpoKmgqaCpoKmgqaCgoKChpSCgpSSgoKCmIKEgoK4hJaCiIKCgsimtriikqaigoKCgrimgoKWgqiCgoaUgoKCpoaCgpSCgoK4gt64goKmgqaCpqKCgqK4goLc", "62-67:1;401-401:1;409-409:2;443-446:1;561-566:1;630-639:1;661-663:1;688-695:1;702-704:1;711-715:2;723-732:1;749-761:1;772-774:1;809-812:1;852-854:1;863-869:1;871-877:2;879-881:3;883-891:4;893-901:5;894-896:5.1;903-913:6;915-921:7;923-928:8;930-932:9;934-949:10;1069-1071:11;1073-1084:12;1074-1079:12.1;1086-1108:13;1087-1103:13.1;1089-1100:13.1.1;1110-1129:14;1172-1172:15;1315-1343:16;1345-1351:17;1367-1373:1;1375-1399:2;1446-1448:1;1473-1475:1;1502-1513:1;1514-1516:2;1662-1664:1;1670-1672:1;1678-1680:1;1749-1762:1;1750-1754:1.1;1751-1753:1.1.1;1835-1837:1;1855-1876:2;1883-1885:3;1970-1978:1;2042-2045:1;2045-2047:2;2061-2063:1;2067-2069:1;2071-2080:2;2083-2085:3;2089-2094:4;2173-2226:1;2235-2242:1;2247-2292:1", "", "335=canReplaceFileInProgram/1/1/1;347=Clone/1/1/7;406=ParseOptions/1/2/1,ParseOptions/2/2/1,IsExternalOrCommonJSModule/1/2/3,IsExternalOrCommonJSModule/2/2/3,Imports/1/2/5,Imports/2/2/5,EqualFunc/1/5/5,EqualFunc/2/5/9,Equal/1/1/10,EqualFunc/3/5/11,EqualFunc/4/5/12,EqualFunc/5/5/13,equalCheckJSDirectives/1/1/14;516=IsExternalModuleNameRelative/1/1/1;764=getDiagnostics/1/1/4,GetGlobalDiagnostics/1/1/4;800=Options/2/3/1,IsTrue/2/3/1,Options/3/3/2,IsTrue/3/3/2,Path/1/2/2,IsSourceFileDefaultLibrary/1/1/2,Path/2/2/3,IsSourceFromProjectReference/1/1/3,canIncludeBindAndCheckDiagnostics/1/1/4;868=IsObjectLiteralExpression/1/1/2;1050=Path/1/1/3,FileName/1/1/5,Invoke/1/1/5;1181=GetEmitDeclarations/1/1/4;1188=IsTrue/2/2/1,GetEmitDeclarations/1/1/5;1210=GetBaseFileName/1/1/5,GetRelativePathFromFile/1/1/6;1344=getSourceFilesToEmit/1/1/6;1458=getBindAndCheckDiagnosticsWithChecker/1/1/1,Options/1/1/1,FilterNoEmitSemanticDiagnostics/1/1/1,GetIncludeProcessorDiagnostics/1/1/2;1765=Options/1/1/1,GetCurrentDirectory/1/1/3,UseCaseSensitiveFileNames/1/1/4;2039=EqualFunc/2/2/3;2257=GetSourceFileByPath/1/1/1,SourceFileMayBeEmitted/1/1/1,toPath/1/1/2,AddIfAbsent/1/1/2;2279=CombinePaths/1/2/1,CombinePaths/2/2/2;2322=Code/1/91/2,Code/2/91/3,Code/3/91/4,Code/4/91/5,Code/5/91/6,Code/6/91/7,Code/7/91/8,Code/8/91/9,Code/9/91/10,Code/10/91/11,Code/11/91/12,Code/12/91/13,Code/13/91/14,Code/14/91/15,Code/15/91/17,Code/16/91/18,Code/17/91/19,Code/18/91/20,Code/19/91/21,Code/20/91/22,Code/21/91/23,Code/22/91/24,Code/23/91/25,Code/24/91/26,Code/25/91/27,Code/26/91/28,Code/27/91/29,Code/28/91/30,Code/29/91/31,Code/30/91/32,Code/31/91/33,Code/32/91/34,Code/33/91/35,Code/34/91/36,Code/35/91/37,Code/36/91/38,Code/37/91/39,Code/38/91/40,Code/39/91/41,Code/40/91/42,Code/41/91/43,Code/42/91/44,Code/43/91/45,Code/44/91/46,Code/45/91/47,Code/46/91/48,Code/47/91/49,Code/48/91/50,Code/49/91/51,Code/50/91/52,Code/51/91/53,Code/52/91/54,Code/53/91/55,Code/54/91/56,Code/55/91/57,Code/56/91/58,Code/57/91/59,Code/58/91/60,Code/59/91/61,Code/60/91/62,Code/61/91/63,Code/62/91/64,Code/63/91/65,Code/64/91/66,Code/65/91/67,Code/66/91/68,Code/67/91/69,Code/68/91/70,Code/69/91/71,Code/70/91/72,Code/71/91/73,Code/72/91/74,Code/73/91/75,Code/74/91/76,Code/75/91/77,Code/76/91/78,Code/77/91/79,Code/78/91/80,Code/79/91/81,Code/80/91/82,Code/81/91/83,Code/82/91/84,Code/83/91/85,Code/84/91/86,Code/85/91/87,Code/86/91/88,Code/87/91/89,Code/88/91/90,Code/89/91/91,Code/90/91/92,Code/91/91/94")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/projectreferencedtsfakinghost.go", "projectreferencedtsfakinghost.cs", "ABcqlIQACRCogqiCAAgSloKoooKUgpaohKiCqIKogqiCqKKCgpSogqiCqKKCgpSmgqaigqiCpoKCpoKChJSElNyihIKCpoKCloKUgoKUgoKCuoKSgoKUgoSCzJSUpoKSgpSmooKCgqY=", "189-207:1", "", "27=From/1/1/2;148=EnsureTrailingDirectorySeparator/1/1/1")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/projectreferencefilemapper.go", "projectreferencefilemapper.cs", "ABk4goKUpqKEgoKUgqiCgqamgpKCgoKCgqamgqaCpoKmooKmgoKmooSCgqiCgqaCgpSmgoKmhoKUgoKCgqaMgoKUgoKUgqamqIKUgoKSpqqCgoKUgoKClKKClIKCgpS4")]
[assembly: GoPositionMap("github.com/microsoft/TypeScript/tsc@/internal/compiler/projectreferenceparser.go", "projectreferenceparser.cs", "ABMmsoKAgrSSgpSCgpSUggAKGqKCgoKmooKCgISUkoLsooKCgoKCooLIgoKUgoKChIKUgoiSkoKCgpSCyIKU", "35-39:1;62-65:1")]
// </GoSourcePositionMaps>

namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using static go.github.com.microsoft.TypeScript.tsc.@internal.compiler_package;
using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using checker = go.github.com.microsoft.TypeScript.tsc.@internal.checker_package;
using collections = go.github.com.microsoft.TypeScript.tsc.@internal.collections_package;
using contentmapper = go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package;
using context = go.context_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using declarations = go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package;
using diagnostics = go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package;
using fs = go.io.fs_package;
using io = go.io_package;
using locale = go.github.com.microsoft.TypeScript.tsc.@internal.locale_package;
using module = go.github.com.microsoft.TypeScript.tsc.@internal.module_package;
using packagejson = go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package;
using printer = go.github.com.microsoft.TypeScript.tsc.@internal.printer_package;
using sourcemap = go.github.com.microsoft.TypeScript.tsc.@internal.sourcemap_package;
using symlinks = go.github.com.microsoft.TypeScript.tsc.@internal.symlinks_package;
using time = go.time_package;
using tracing = go.github.com.microsoft.TypeScript.tsc.@internal.tracing_package;
using tsoptions = go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package;
using tspath = go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package;
using Δvfs = go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸжprocessingDiagnostic = variadic<ж<compiler_package.processingDiagnostic>>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("compiler", ImportPath = "github.com/microsoft/TypeScript/tsc/internal/compiler")]
public static partial class compiler_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface declarationTransformer {}
    [GoBoxViews] internal partial struct automaticTypeDirectiveFileData {}
    internal partial struct checkerAssociationPolicy {}
    [GoBoxViews] internal partial struct checkerPool {}
    internal partial struct compilerHost {}
    internal partial struct declarationMapSource {}
    internal partial struct emitHost {}
    [GoBoxViews] internal partial struct emitter {}
    internal partial struct fileIncludeKind {}
    [GoBoxViews] internal partial struct fileLoader {}
    [GoBoxViews] internal partial struct filesParser {}
    internal partial struct includeExplainingDiagnostic {}
    [GoBoxViews] internal partial struct includeProcessor {}
    internal partial struct jsxRuntimeImportSpecifier {}
    [GoBoxViews] internal partial struct lazyValue<T> {}
    internal partial struct libResolution {}
    internal partial struct packageNamesInfo {}
    internal partial struct parseTask {}
    [GoBoxViews] internal partial struct parseTaskData {}
    internal partial struct processedFiles {}
    internal partial struct processingDiagnostic {}
    internal partial struct processingDiagnosticKind {}
    internal partial struct projectReferenceDtsFakingHost {}
    [GoBoxViews] internal partial struct projectReferenceDtsFakingVfs {}
    [GoBoxViews] internal partial struct projectReferenceFileMapper {}
    internal partial struct projectReferenceParseTask {}
    [GoBoxViews] internal partial struct projectReferenceParser {}
    internal partial struct redirectsFile {}
    [GoBoxViews] internal partial struct referenceFileLocation {}
    internal partial struct referencedFileData {}
    internal partial struct resolvedRef {}
    internal partial struct sourceFileFromReferenceDiagnostic {}
    public partial interface CheckerPool {}
    public partial interface CompilerHost {}
    public partial interface EmitHost {}
    public partial interface ProgramLike {}
    public partial interface SourceFileMayBeEmittedHost {}
    public partial struct DuplicateSourceFile {}
    public partial struct EmitOnly {}
    public partial struct EmitOptions {}
    public partial struct EmitResult {}
    [GoBoxViews] public partial struct FileIncludeReason {}
    public partial struct LibFile {}
    [GoBoxViews] public partial struct Program {}
    public partial struct ProgramOptions {}
    public partial struct SourceMapEmitResult {}
    public partial struct WriteFileData {}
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
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸast() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.ast_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸbinder() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.binder_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸchecker() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.checker_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcollections() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.collections_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcontentmapper() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.contentmapper_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸcore() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.core_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸdiagnostics() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.diagnostics_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸjson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸlocale() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.locale_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸmodule() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.module_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸmodulespecifiers() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.modulespecifiers_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸoutputpaths() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.outputpaths_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸpackagejson() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.packagejson_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸparser() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.parser_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸprinter() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.printer_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸscanner() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.scanner_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸsourcemap() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.sourcemap_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸspanmap() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.spanmap_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸstringutil() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.stringutil_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸsymlinks() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.symlinks_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtracing() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tracing_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformers() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformersꓸdeclarations() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers.declarations_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformersꓸestransforms() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers.estransforms_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformersꓸinliners() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers.inliners_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformersꓸjsxtransforms() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers.jsxtransforms_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformersꓸmoduletransforms() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers.moduletransforms_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtransformersꓸtstransforms() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.transformers.tstransforms_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtsoptions() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tsoptions_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸtspath() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.tspath_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfs() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmicrosoftꓸTypeScriptꓸtscꓸinternalꓸvfsꓸcachedvfs() => builtin.initPackage(typeof(go.github.com.microsoft.TypeScript.tsc.@internal.vfs.cachedvfs_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸzeeboꓸxxh3() => builtin.initPackage(typeof(go.github.com.zeebo.xxh3_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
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
[GoMethodHost(typeof(compiler_package.FileIncludeReason)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛFileIncludeReason;
[GoMethodHost(typeof(compiler_package.Program)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛProgram;
[GoMethodHost(typeof(compiler_package.ProgramOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛProgramOptions;
[GoMethodHost(typeof(compiler_package.checkerPool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛcheckerPool;
[GoMethodHost(typeof(compiler_package.compilerHost)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛcompilerHost;
[GoMethodHost(typeof(compiler_package.declarationMapSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛdeclarationMapSource;
[GoMethodHost(typeof(compiler_package.emitHost)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛemitHost;
[GoMethodHost(typeof(compiler_package.emitter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛemitter;
[GoMethodHost(typeof(compiler_package.fileLoader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛfileLoader;
[GoMethodHost(typeof(compiler_package.filesParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛfilesParser;
[GoMethodHost(typeof(compiler_package.includeProcessor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛincludeProcessor;
[GoMethodHost(typeof(compiler_package.lazyValue<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛlazyValue;
[GoMethodHost(typeof(compiler_package.parseTask)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛparseTask;
[GoMethodHost(typeof(compiler_package.processingDiagnostic)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛprocessingDiagnostic;
[GoMethodHost(typeof(compiler_package.projectReferenceDtsFakingHost)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛprojectReferenceDtsFakingHost;
[GoMethodHost(typeof(compiler_package.projectReferenceDtsFakingVfs)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛprojectReferenceDtsFakingVfs;
[GoMethodHost(typeof(compiler_package.projectReferenceFileMapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛprojectReferenceFileMapper;
[GoMethodHost(typeof(compiler_package.projectReferenceParseTask)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛprojectReferenceParseTask;
[GoMethodHost(typeof(compiler_package.projectReferenceParser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛprojectReferenceParser;
[GoMethodHost(typeof(compiler_package.redirectsFile)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛredirectsFile;
[GoMethodHost(typeof(compiler_package.referenceFileLocation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛreferenceFileLocation;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class compilerᴛFileIncludeReason {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint asIndex(this ref FileIncludeReason r) => compiler_package.asIndex⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, bool) asLibFileIndex(this ref FileIncludeReason r) => compiler_package.asLibFileIndex⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isReferencedFile(this ж<FileIncludeReason> Ꮡr) => compiler_package.isReferencedFile⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<referencedFileData> asReferencedFileData(this ref FileIncludeReason r) => compiler_package.asReferencedFileData⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<automaticTypeDirectiveFileData> asAutomaticTypeDirectiveFileData(this ref FileIncludeReason r) => compiler_package.asAutomaticTypeDirectiveFileData⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<referenceFileLocation> getReferencedLocation(this ref FileIncludeReason r, ж<Program> Ꮡprogram) => compiler_package.getReferencedLocation⁔(ref r, Ꮡprogram);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> toDiagnostic(this ж<FileIncludeReason> Ꮡr, ж<Program> Ꮡprogram, bool relativeFileName) => compiler_package.toDiagnostic⁔(Ꮡr, Ꮡprogram, relativeFileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> computeDiagnostic(this ж<FileIncludeReason> Ꮡr, ж<Program> Ꮡprogram, Func<@string, @string> toFileName) => compiler_package.computeDiagnostic⁔(Ꮡr, Ꮡprogram, toFileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> computeReferenceFileDiagnostic(this ж<FileIncludeReason> Ꮡr, ж<Program> Ꮡprogram, Func<@string, @string> toFileName) => compiler_package.computeReferenceFileDiagnostic⁔(Ꮡr, Ꮡprogram, toFileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> toRelatedInfo(this ж<FileIncludeReason> Ꮡr, ж<Program> Ꮡprogram) => compiler_package.toRelatedInfo⁔(Ꮡr, Ꮡprogram);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> computeReferenceFileRelatedInfo(this ж<FileIncludeReason> Ꮡr, ж<Program> Ꮡprogram) => compiler_package.computeReferenceFileRelatedInfo⁔(Ꮡr, Ꮡprogram);
}
partial class compilerᴛProgram {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool FileExists(this ref Program p, @string path) => compiler_package.FileExists⁔(ref p, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string GetCurrentDirectory(this ref Program p) => compiler_package.GetCurrentDirectory⁔(ref p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static contentmapper.Project ContentMapperProject(this ref Program p) => compiler_package.ContentMapperProject⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetGlobalTypingsCacheLocation(this ref Program p) => compiler_package.GetGlobalTypingsCacheLocation⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNearestAncestorDirectoryWithPackageJson(this ref Program p, @string dirname) => compiler_package.GetNearestAncestorDirectoryWithPackageJson⁔(ref p, dirname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<packagejson.InfoCacheEntry> GetPackageJsonInfo(this ref Program p, @string pkgJsonPath) => compiler_package.GetPackageJsonInfo⁔(ref p, pkgJsonPath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PackageJsonCacheEntries(this ref Program p, Func<tspath.Path, ж<packagejson.InfoCacheEntry>, bool> f) => compiler_package.PackageJsonCacheEntries⁔(ref p, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetRedirectTargets(this ref Program p, tspath.Path path) => compiler_package.GetRedirectTargets⁔(ref p, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string GetSourceOfProjectReferenceIfOutputIncluded(this ref Program p, ast.HasFileName @file) => compiler_package.GetSourceOfProjectReferenceIfOutputIncluded⁔(ref p, @file);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<tsoptions.SourceOutputAndProjectReference> GetProjectReferenceFromSource(this ref Program p, tspath.Path path) => compiler_package.GetProjectReferenceFromSource⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSourceFromProjectReference(this ref Program p, tspath.Path path) => compiler_package.IsSourceFromProjectReference⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<tsoptions.SourceOutputAndProjectReference> GetProjectReferenceFromOutputDts(this ref Program p, tspath.Path path) => compiler_package.GetProjectReferenceFromOutputDts⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<tsoptions.ParsedCommandLine>, bool) GetResolvedProjectReferenceFor(this ref Program p, tspath.Path path) => compiler_package.GetResolvedProjectReferenceFor⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<tsoptions.ParsedCommandLine> GetRedirectForResolution(this ref Program p, ast.HasFileName @file) => compiler_package.GetRedirectForResolution⁔(ref p, @file);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string GetParseFileRedirect(this ref Program p, @string fileName) => compiler_package.GetParseFileRedirect⁔(ref p, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<tsoptions.ParsedCommandLine>> GetResolvedProjectReferences(this ref Program p) => compiler_package.GetResolvedProjectReferences⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool RangeResolvedProjectReference(this ref Program p, Func<tspath.Path, ж<tsoptions.ParsedCommandLine>, ж<tsoptions.ParsedCommandLine>, nint, bool> f) => compiler_package.RangeResolvedProjectReference⁔(ref p, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool RangeResolvedProjectReferenceInChildConfig(this ref Program p, ж<tsoptions.ParsedCommandLine> ᏑchildConfig, Func<tspath.Path, ж<tsoptions.ParsedCommandLine>, ж<tsoptions.ParsedCommandLine>, nint, bool> f) => compiler_package.RangeResolvedProjectReferenceInChildConfig⁔(ref p, ᏑchildConfig, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool UseCaseSensitiveFileNames(this ref Program p) => compiler_package.UseCaseSensitiveFileNames⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static core.Tristate UsesUriStyleNodeCoreModules(this ref Program p) => compiler_package.UsesUriStyleNodeCoreModules⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.SourceFile> GetSourceFileFromReference(this ref Program p, ж<ast.SourceFile> Ꮡorigin, ж<ast.FileReference> Ꮡref) => compiler_package.GetSourceFileFromReference⁔(ref p, Ꮡorigin, Ꮡref);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Program>, ж<ast.SourceFile>, bool) UpdateProgram(this ж<Program> Ꮡp, tspath.Path changedFilePath, CompilerHost newHost, Func<ж<Program>, CheckerPool> createCheckerPool) => compiler_package.UpdateProgram⁔(Ꮡp, changedFilePath, newHost, createCheckerPool);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Program>, ж<ast.SourceFile>, bool) ReuseProgram(this ж<Program> Ꮡp, tspath.Path changedFilePath, CompilerHost newHost, Func<ж<Program>, CheckerPool> createCheckerPool) => compiler_package.ReuseProgram⁔(Ꮡp, changedFilePath, newHost, createCheckerPool);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void initCheckerPool(this ж<Program> Ꮡp) => compiler_package.initCheckerPool⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static CheckerPool GetCheckerPool(this ref Program p) => compiler_package.GetCheckerPool⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canReplaceFileInProgram(this ж<Program> Ꮡp, ж<ast.SourceFile> Ꮡfile1, ж<ast.SourceFile> Ꮡfile2) => compiler_package.canReplaceFileInProgram⁔(Ꮡp, Ꮡfile1, Ꮡfile2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool needsImportHelpersImportSpecifier(this ref Program p, ж<ast.SourceFile> Ꮡfile) => compiler_package.needsImportHelpersImportSpecifier⁔(ref p, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string jsxRuntimeImportSpecifier(this ref Program p, ж<ast.SourceFile> Ꮡfile) => compiler_package.jsxRuntimeImportSpecifier⁔(ref p, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.SourceFile>> SourceFiles(this ref Program p) => compiler_package.SourceFiles⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<DuplicateSourceFile>> DuplicateSourceFiles(this ref Program p) => compiler_package.DuplicateSourceFiles⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<core.CompilerOptions> Options(this ref Program p) => compiler_package.Options⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<contentmapper.Mapper> GetContentMapper(this ref Program p, ж<ast.SourceFile> Ꮡfile) => compiler_package.GetContentMapper⁔(ref p, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ContentMapperExtensions(this ref Program p) => compiler_package.ContentMapperExtensions⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<tsoptions.ParsedCommandLine> CommandLine(this ref Program p) => compiler_package.CommandLine⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static CompilerHost Host(this ref Program p) => compiler_package.Host⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<tracing.Tracing> Tracing(this ref Program p) => compiler_package.Tracing⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetConfigFileParsingDiagnostics(this ref Program p) => compiler_package.GetConfigFileParsingDiagnostics⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.Set<@string>> GetUnresolvedImports(this ж<Program> Ꮡp) => compiler_package.GetUnresolvedImports⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<collections.Set<@string>> extractUnresolvedImports(this ref Program p) => compiler_package.extractUnresolvedImports⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> extractUnresolvedImportsFromSourceFile(this ref Program p, ж<ast.SourceFile> Ꮡfile) => compiler_package.extractUnresolvedImportsFromSourceFile⁔(ref p, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool SingleThreaded(this ref Program p) => compiler_package.SingleThreaded⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void BindSourceFiles(this ж<Program> Ꮡp) => compiler_package.BindSourceFiles⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<checker.Checker>, Action) GetTypeChecker(this ref Program p, context.Context ctx) => compiler_package.GetTypeChecker⁔(ref p, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ForEachCheckerParallel(this ref Program p, Action<nint, ж<checker.Checker>> cb) => compiler_package.ForEachCheckerParallel⁔(ref p, cb);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<checker.Checker>, Action) GetTypeCheckerForFile(this ref Program p, context.Context ctx, ж<ast.SourceFile> Ꮡfile) => compiler_package.GetTypeCheckerForFile⁔(ref p, ctx, Ꮡfile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<checker.Checker>, Action) GetTypeCheckerForFileExclusive(this ref Program p, context.Context ctx, ж<ast.SourceFile> Ꮡfile) => compiler_package.GetTypeCheckerForFileExclusive⁔(ref p, ctx, Ꮡfile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<module.ResolvedModule> GetResolvedModule(this ref Program p, ast.HasFileName @file, @string moduleReference, coreꓸResolutionMode mode) => compiler_package.GetResolvedModule⁔(ref p, @file, moduleReference, mode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<module.ResolvedModule> GetResolvedModuleFromModuleSpecifier(this ref Program p, ast.HasFileName @file, ж<astꓸStringLiteralLike> ᏑmoduleSpecifier) => compiler_package.GetResolvedModuleFromModuleSpecifier⁔(ref p, @file, ᏑmoduleSpecifier);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<tspath.Path, module.ModeAwareCache<ж<module.ResolvedModule>>> GetResolvedModules(this ref Program p) => compiler_package.GetResolvedModules⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, bool> GetPackagesMap(this ж<Program> Ꮡp) => compiler_package.GetPackagesMap⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<ж<ast.Diagnostic>> collectDiagnostics(this ref Program p, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile, bool concurrent, Func<context.Context, ж<ast.SourceFile>, slice<ж<ast.Diagnostic>>> collect) => compiler_package.collectDiagnostics⁔(ref p, ctx, ᏑsourceFile, concurrent, collect);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<slice<ж<ast.Diagnostic>>> collectDiagnosticsFromFiles(this ref Program p, context.Context ctx, slice<ж<ast.SourceFile>> sourceFiles, bool concurrent, Func<context.Context, ж<ast.SourceFile>, slice<ж<ast.Diagnostic>>> collect) => compiler_package.collectDiagnosticsFromFiles⁔(ref p, ctx, sourceFiles, concurrent, collect);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<ж<ast.Diagnostic>> collectCheckerDiagnostics(this ж<Program> Ꮡp, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile, Func<context.Context, ж<checker.Checker>, ж<ast.SourceFile>, slice<ж<ast.Diagnostic>>> collect) => compiler_package.collectCheckerDiagnostics⁔(Ꮡp, ctx, ᏑsourceFile, collect);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<slice<ж<ast.Diagnostic>>> collectCheckerDiagnosticsFromFiles(this ж<Program> Ꮡp, context.Context ctx, slice<ж<ast.SourceFile>> sourceFiles, Func<context.Context, ж<checker.Checker>, ж<ast.SourceFile>, slice<ж<ast.Diagnostic>>> collect) => compiler_package.collectCheckerDiagnosticsFromFiles⁔(Ꮡp, ctx, sourceFiles, collect);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<ж<ast.Diagnostic>> GetSyntacticDiagnostics(this ж<Program> Ꮡp, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.GetSyntacticDiagnostics⁔(Ꮡp, ctx, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetBindDiagnostics(this ж<Program> Ꮡp, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.GetBindDiagnostics⁔(Ꮡp, ctx, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<ж<ast.Diagnostic>> GetSemanticDiagnostics(this ж<Program> Ꮡp, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.GetSemanticDiagnostics⁔(Ꮡp, ctx, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<ж<ast.SourceFile>, slice<ж<ast.Diagnostic>>> GetSemanticDiagnosticsWithoutNoEmitFiltering(this ж<Program> Ꮡp, context.Context ctx, slice<ж<ast.SourceFile>> sourceFiles) => compiler_package.GetSemanticDiagnosticsWithoutNoEmitFiltering⁔(Ꮡp, ctx, sourceFiles);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<ж<ast.Diagnostic>> GetSuggestionDiagnostics(this ж<Program> Ꮡp, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.GetSuggestionDiagnostics⁔(Ꮡp, ctx, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetProgramDiagnostics(this ж<Program> Ꮡp) => compiler_package.GetProgramDiagnostics⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void collectContentMapperOptionDiagnostics(this ж<Program> Ꮡp) => compiler_package.collectContentMapperOptionDiagnostics⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetIncludeProcessorDiagnostics(this ж<Program> Ꮡp, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.GetIncludeProcessorDiagnostics⁔(Ꮡp, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool SkipTypeChecking(this ref Program p, ж<ast.SourceFile> ᏑsourceFile, bool ignoreNoCheck) => compiler_package.SkipTypeChecking⁔(ref p, ᏑsourceFile, ignoreNoCheck);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canIncludeBindAndCheckDiagnostics(this ref Program p, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.canIncludeBindAndCheckDiagnostics⁔(ref p, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.SourceFile>> getSourceFilesToEmit(this ж<Program> Ꮡp, slice<ж<ast.SourceFile>> targetSourceFiles, bool forceDtsEmit, bool forceJsEmit) => compiler_package.getSourceFilesToEmit⁔(Ꮡp, targetSourceFiles, forceDtsEmit, forceJsEmit);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void verifyCompilerOptions(this ж<Program> Ꮡp) => compiler_package.verifyCompilerOptions⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void blockEmittingOfFile(this ref Program p, @string emitFileName, ж<ast.Diagnostic> Ꮡdiag) => compiler_package.blockEmittingOfFile⁔(ref p, emitFileName, Ꮡdiag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsEmitBlocked(this ж<Program> Ꮡp, @string emitFileName) => compiler_package.IsEmitBlocked⁔(Ꮡp, emitFileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void verifyProjectReferences(this ж<Program> Ꮡp) => compiler_package.verifyProjectReferences⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.Diagnostic>> GetGlobalDiagnostics(this ref Program p, context.Context ctx) => compiler_package.GetGlobalDiagnostics⁔(ref p, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<ж<ast.Diagnostic>> GetDeclarationDiagnostics(this ж<Program> Ꮡp, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.GetDeclarationDiagnostics⁔(Ꮡp, ctx, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> getSemanticDiagnosticsWithChecker(this ж<Program> Ꮡp, context.Context ctx, ж<checker.Checker> Ꮡc, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.getSemanticDiagnosticsWithChecker⁔(Ꮡp, ctx, Ꮡc, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> getBindAndCheckDiagnosticsWithChecker(this ref Program p, context.Context ctx, ж<checker.Checker> ᏑfileChecker, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.getBindAndCheckDiagnosticsWithChecker⁔(ref p, ctx, ᏑfileChecker, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<ast.Diagnostic>>, map<nint, ast.CommentDirective>) getDiagnosticsWithPrecedingDirectives(this ref Program p, ж<ast.SourceFile> ᏑsourceFile, slice<ж<ast.Diagnostic>> diags) => compiler_package.getDiagnosticsWithPrecedingDirectives⁔(ref p, ᏑsourceFile, diags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> getDeclarationDiagnosticsForFile(this ж<Program> Ꮡp, context.Context ctx, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.getDeclarationDiagnosticsForFile⁔(Ꮡp, ctx, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> getSuggestionDiagnosticsWithChecker(this ref Program p, context.Context ctx, ж<checker.Checker> ᏑfileChecker, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.getSuggestionDiagnosticsWithChecker⁔(ref p, ctx, ᏑfileChecker, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint LineCount(this ref Program p) => compiler_package.LineCount⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint IdentifierCount(this ref Program p) => compiler_package.IdentifierCount⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint SymbolCount(this ref Program p) => compiler_package.SymbolCount⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint TypeCount(this ref Program p) => compiler_package.TypeCount⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint InstantiationCount(this ref Program p) => compiler_package.InstantiationCount⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Program> Program(this ж<Program> Ꮡp) => compiler_package.Program⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ast.SourceFileMetaData GetSourceFileMetaData(this ref Program p, tspath.Path path) => compiler_package.GetSourceFileMetaData⁔(ref p, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static core.ModuleKind GetEmitModuleFormatOfFile(this ref Program p, ast.HasFileName sourceFile) => compiler_package.GetEmitModuleFormatOfFile⁔(ref p, sourceFile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static coreꓸResolutionMode GetEmitSyntaxForUsageLocation(this ref Program p, ast.HasFileName sourceFile, ж<astꓸStringLiteralLike> Ꮡlocation) => compiler_package.GetEmitSyntaxForUsageLocation⁔(ref p, sourceFile, Ꮡlocation);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static coreꓸResolutionMode GetImpliedNodeFormatForEmit(this ref Program p, ast.HasFileName sourceFile) => compiler_package.GetImpliedNodeFormatForEmit⁔(ref p, sourceFile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static coreꓸResolutionMode GetModeForUsageLocation(this ref Program p, ast.HasFileName sourceFile, ж<astꓸStringLiteralLike> Ꮡlocation) => compiler_package.GetModeForUsageLocation⁔(ref p, sourceFile, Ꮡlocation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static coreꓸResolutionMode GetModeForResolutionAtIndex(this ref Program p, ж<ast.SourceFile> ᏑsourceFile, nint index) => compiler_package.GetModeForResolutionAtIndex⁔(ref p, ᏑsourceFile, index);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static coreꓸResolutionMode GetDefaultResolutionModeForFile(this ref Program p, ast.HasFileName sourceFile) => compiler_package.GetDefaultResolutionModeForFile⁔(ref p, sourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSourceFileDefaultLibrary(this ref Program p, tspath.Path path) => compiler_package.IsSourceFileDefaultLibrary⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsGlobalTypingsFile(this ref Program p, @string fileName) => compiler_package.IsGlobalTypingsFile⁔(ref p, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LibFile> GetDefaultLibFile(this ref Program p, tspath.Path path) => compiler_package.GetDefaultLibFile⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string CommonSourceDirectory(this ж<Program> Ꮡp) => compiler_package.CommonSourceDirectory⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool checkSourceFilesBelongToPath(this ref Program p, slice<@string> sourceFiles, @string rootDirectory) => compiler_package.checkSourceFilesBelongToPath⁔(ref p, sourceFiles, rootDirectory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EmitResult> Emit(this ж<Program> Ꮡp, context.Context ctx, EmitOptions options) => compiler_package.Emit⁔(Ꮡp, ctx, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static tspath.Path toPath(this ref Program p, @string filename) => compiler_package.toPath⁔(ref p, filename);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.SourceFile> GetSourceFile(this ref Program p, @string filename) => compiler_package.GetSourceFile⁔(ref p, filename);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.SourceFile> GetSourceFileForResolvedModule(this ref Program p, @string fileName) => compiler_package.GetSourceFileForResolvedModule⁔(ref p, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<tspath.Path, ж<ast.SourceFile>> FilesByPath(this ref Program p) => compiler_package.FilesByPath⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.SourceFile> GetSourceFileByPath(this ref Program p, tspath.Path path) => compiler_package.GetSourceFileByPath⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasSameFileNames(this ref Program p, ж<Program> Ꮡother) => compiler_package.HasSameFileNames⁔(ref p, Ꮡother);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<ast.SourceFile>> GetSourceFiles(this ref Program p) => compiler_package.GetSourceFiles⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<tspath.Path, slice<ж<FileIncludeReason>>> GetIncludeReasons(this ref Program p) => compiler_package.GetIncludeReasons⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsMissingPath(this ж<Program> Ꮡp, tspath.Path path) => compiler_package.IsMissingPath⁔(Ꮡp, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ExplainFiles(this ж<Program> Ꮡp, io.Writer w, locale.Locale localeΔ1) => compiler_package.ExplainFiles⁔(Ꮡp, w, localeΔ1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.SourceFile> GetLibFileFromReference(this ref Program p, ж<ast.FileReference> Ꮡref) => compiler_package.GetLibFileFromReference⁔(ref p, Ꮡref);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<module.ResolvedTypeReferenceDirective> GetResolvedTypeReferenceDirectiveFromTypeReferenceDirective(this ref Program p, ж<ast.FileReference> ᏑtypeRef, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.GetResolvedTypeReferenceDirectiveFromTypeReferenceDirective⁔(ref p, ᏑtypeRef, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<module.ResolvedTypeReferenceDirective> GetResolvedTypeReferenceDirective(this ref Program p, ast.HasFileName @file, @string typeDirectiveName, coreꓸResolutionMode mode) => compiler_package.GetResolvedTypeReferenceDirective⁔(ref p, @file, typeDirectiveName, mode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<tspath.Path, module.ModeAwareCache<ж<module.ResolvedTypeReferenceDirective>>> GetResolvedTypeReferenceDirectives(this ref Program p) => compiler_package.GetResolvedTypeReferenceDirectives⁔(ref p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static coreꓸResolutionMode getModeForTypeReferenceDirectiveInFile(this ref Program p, ж<ast.FileReference> Ꮡref, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.getModeForTypeReferenceDirectiveInFile⁔(ref p, Ꮡref, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSourceFileFromExternalLibrary(this ж<Program> Ꮡp, ж<ast.SourceFile> Ꮡfile) => compiler_package.IsSourceFileFromExternalLibrary⁔(Ꮡp, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string moduleReference, ж<ast.Node> specifier) GetJSXRuntimeImportSpecifier(this ref Program p, tspath.Path path) => compiler_package.GetJSXRuntimeImportSpecifier⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ast.Node> GetImportHelpersImportSpecifier(this ref Program p, tspath.Path path) => compiler_package.GetImportHelpersImportSpecifier⁔(ref p, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool SourceFileMayBeEmitted(this ж<Program> Ꮡp, ж<ast.SourceFile> ᏑsourceFile, bool forceDtsEmit) => compiler_package.SourceFileMayBeEmitted⁔(Ꮡp, ᏑsourceFile, forceDtsEmit);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.Set<@string>> ResolvedPackageNames(this ж<Program> Ꮡp) => compiler_package.ResolvedPackageNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.Set<@string>> UnresolvedPackageNames(this ж<Program> Ꮡp) => compiler_package.UnresolvedPackageNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<collections.Set<@string>> DeepImportPackageNames(this ж<Program> Ꮡp) => compiler_package.DeepImportPackageNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<packageNamesInfo> collectPackageNames(this ж<Program> Ꮡp) => compiler_package.collectPackageNames⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsLibFile(this ref Program p, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.IsLibFile⁔(ref p, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasTSFile(this ж<Program> Ꮡp) => compiler_package.HasTSFile⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<symlinks.KnownSymlinks> GetSymlinkCache(this ж<Program> Ꮡp) => compiler_package.GetSymlinkCache⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<module.ResolvedModule> ResolveModuleName(this ref Program p, @string moduleName, @string containingFile, coreꓸResolutionMode resolutionMode) => compiler_package.ResolveModuleName⁔(ref p, moduleName, containingFile, resolutionMode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ForEachResolvedModule(this ref Program p, Action<ж<module.ResolvedModule>, @string, coreꓸResolutionMode, tspath.Path> callback, ж<ast.SourceFile> Ꮡfile) => compiler_package.ForEachResolvedModule⁔(ref p, callback, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ForEachResolvedTypeReferenceDirective(this ref Program p, Action<ж<module.ResolvedTypeReferenceDirective>, @string, coreꓸResolutionMode, tspath.Path> callback, ж<ast.SourceFile> Ꮡfile) => compiler_package.ForEachResolvedTypeReferenceDirective⁔(ref p, callback, Ꮡfile);
}
partial class compilerᴛProgramOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canUseProjectReferenceSource(this ref ProgramOptions p) => compiler_package.canUseProjectReferenceSource⁔(ref p);
}
partial class compilerᴛcheckerPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<checker.Checker>, Action) GetChecker(this ж<checkerPool> Ꮡp, context.Context ctx, ж<ast.SourceFile> Ꮡfile) => compiler_package.GetChecker⁔(Ꮡp, ctx, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<checker.Checker>, Action) getCheckerForFileNonExclusive(this ж<checkerPool> Ꮡp, ж<ast.SourceFile> Ꮡfile) => compiler_package.getCheckerForFileNonExclusive⁔(Ꮡp, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<checker.Checker>, Action) getCheckerForFileExclusive(this ж<checkerPool> Ꮡp, context.Context ctx, ж<ast.SourceFile> Ꮡfile) => compiler_package.getCheckerForFileExclusive⁔(Ꮡp, ctx, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<checker.Checker>, Action) getCheckerNonExclusive(this ж<checkerPool> Ꮡp) => compiler_package.getCheckerNonExclusive⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void createCheckers(this ж<checkerPool> Ꮡp) => compiler_package.createCheckers⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<slice<nint>> getImportAdjacency(this ref checkerPool p) => compiler_package.getImportAdjacency⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void forEachCheckerParallel(this ж<checkerPool> Ꮡp, Action<nint, ж<checker.Checker>> cb) => compiler_package.forEachCheckerParallel⁔(Ꮡp, cb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> GetGlobalDiagnostics(this ж<checkerPool> Ꮡp) => compiler_package.GetGlobalDiagnostics⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void forEachCheckerGroupDo(this ж<checkerPool> Ꮡp, context.Context ctx, slice<ж<ast.SourceFile>> files, bool singleThreaded, Action<ж<checker.Checker>, nint, ж<ast.SourceFile>> cb) => compiler_package.forEachCheckerGroupDo⁔(Ꮡp, ctx, files, singleThreaded, cb);
}
partial class compilerᴛcompilerHost {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Δvfs.FS FS(this ref compilerHost h) => compiler_package.FS⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string DefaultLibraryPath(this ref compilerHost h) => compiler_package.DefaultLibraryPath⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetCurrentDirectory(this ref compilerHost h) => compiler_package.GetCurrentDirectory⁔(ref h);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Trace(this ref compilerHost h, ж<diagnostics.Message> Ꮡmsg, params ꓸꓸꓸany argsʗp) => compiler_package.Trace⁔(ref h, Ꮡmsg, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.SourceFile> GetSourceFile(this ref compilerHost h, ast.SourceFileParseOptions opts) => compiler_package.GetSourceFile⁔(ref h, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (contentmapper.SourceFiles, error) GetContentMappedSourceFiles(this ref compilerHost h, ast.SourceFileParseOptions parseOptions, ж<contentmapper.Mapper> Ꮡmapper) => compiler_package.GetContentMappedSourceFiles⁔(ref h, parseOptions, Ꮡmapper);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static contentmapper.Project ContentMapperProject(this ref compilerHost h) => compiler_package.ContentMapperProject⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tsoptions.ParsedCommandLine> GetResolvedProjectReference(this ж<compilerHost> Ꮡh, @string fileName, tspath.Path path) => compiler_package.GetResolvedProjectReference⁔(Ꮡh, fileName, path);
}
partial class compilerᴛdeclarationMapSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string FileName(this ref declarationMapSource s) => compiler_package.FileName⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Text(this ref declarationMapSource s) => compiler_package.Text⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<core.TextPos> ECMALineMap(this ref declarationMapSource s) => compiler_package.ECMALineMap⁔(ref s);
}
partial class compilerᴛemitHost {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static coreꓸResolutionMode GetModeForUsageLocation(this ref emitHost host, ast.HasFileName @file, ж<astꓸStringLiteralLike> ᏑmoduleSpecifier) => compiler_package.GetModeForUsageLocation⁔(ref host, @file, ᏑmoduleSpecifier);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<module.ResolvedModule> GetResolvedModuleFromModuleSpecifier(this ref emitHost host, ast.HasFileName @file, ж<astꓸStringLiteralLike> ᏑmoduleSpecifier) => compiler_package.GetResolvedModuleFromModuleSpecifier⁔(ref host, @file, ᏑmoduleSpecifier);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static coreꓸResolutionMode GetDefaultResolutionModeForFile(this ref emitHost host, ast.HasFileName @file) => compiler_package.GetDefaultResolutionModeForFile⁔(ref host, @file);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static core.ModuleKind GetEmitModuleFormatOfFile(this ref emitHost host, ast.HasFileName @file) => compiler_package.GetEmitModuleFormatOfFile⁔(ref host, @file);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool FileExists(this ref emitHost host, @string path) => compiler_package.FileExists⁔(ref host, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetGlobalTypingsCacheLocation(this ref emitHost host) => compiler_package.GetGlobalTypingsCacheLocation⁔(ref host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetNearestAncestorDirectoryWithPackageJson(this ref emitHost host, @string dirname) => compiler_package.GetNearestAncestorDirectoryWithPackageJson⁔(ref host, dirname);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<packagejson.InfoCacheEntry> GetPackageJsonInfo(this ref emitHost host, @string pkgJsonPath) => compiler_package.GetPackageJsonInfo⁔(ref host, pkgJsonPath);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string GetSourceOfProjectReferenceIfOutputIncluded(this ref emitHost host, ast.HasFileName @file) => compiler_package.GetSourceOfProjectReferenceIfOutputIncluded⁔(ref host, @file);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tsoptions.SourceOutputAndProjectReference> GetProjectReferenceFromSource(this ref emitHost host, tspath.Path path) => compiler_package.GetProjectReferenceFromSource⁔(ref host, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> GetRedirectTargets(this ref emitHost host, tspath.Path path) => compiler_package.GetRedirectTargets⁔(ref host, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ast.ModifierFlags GetEffectiveDeclarationFlags(this ref emitHost host, ж<ast.Node> Ꮡnode, ast.ModifierFlags flags) => compiler_package.GetEffectiveDeclarationFlags⁔(ref host, Ꮡnode, flags);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static declarations.OutputPaths GetOutputPathsFor(this ж<emitHost> Ꮡhost, ж<ast.SourceFile> Ꮡfile, bool forceDtsPaths) => compiler_package.GetOutputPathsFor⁔(Ꮡhost, Ꮡfile, forceDtsPaths);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool SourceFileMayBeEmitted(this ж<emitHost> Ꮡhost, ж<ast.SourceFile> Ꮡfile, bool forceDtsEmit) => compiler_package.SourceFileMayBeEmitted⁔(Ꮡhost, Ꮡfile, forceDtsEmit);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.SourceFile> GetSourceFileFromReference(this ref emitHost host, ж<ast.SourceFile> Ꮡorigin, ж<ast.FileReference> Ꮡref) => compiler_package.GetSourceFileFromReference⁔(ref host, Ꮡorigin, Ꮡref);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<core.CompilerOptions> Options(this ref emitHost host) => compiler_package.Options⁔(ref host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.SourceFile>> SourceFiles(this ref emitHost host) => compiler_package.SourceFiles⁔(ref host);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string GetCurrentDirectory(this ref emitHost host) => compiler_package.GetCurrentDirectory⁔(ref host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string CommonSourceDirectory(this ref emitHost host) => compiler_package.CommonSourceDirectory⁔(ref host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> ContentMapperExtensions(this ref emitHost host) => compiler_package.ContentMapperExtensions⁔(ref host);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool UseCaseSensitiveFileNames(this ref emitHost host) => compiler_package.UseCaseSensitiveFileNames⁔(ref host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsEmitBlocked(this ref emitHost host, @string @file) => compiler_package.IsEmitBlocked⁔(ref host, @file);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error WriteFile(this ref emitHost host, @string fileName, @string text) => compiler_package.WriteFile⁔(ref host, fileName, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static printer.EmitResolver GetEmitResolver(this ref emitHost host) => compiler_package.GetEmitResolver⁔(ref host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsSourceFileFromExternalLibrary(this ref emitHost host, ж<ast.SourceFile> Ꮡfile) => compiler_package.IsSourceFileFromExternalLibrary⁔(ref host, Ꮡfile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<symlinks.KnownSymlinks> GetSymlinkCache(this ref emitHost host) => compiler_package.GetSymlinkCache⁔(ref host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<module.ResolvedModule> ResolveModuleName(this ref emitHost host, @string moduleName, @string containingFile, coreꓸResolutionMode resolutionMode) => compiler_package.ResolveModuleName⁔(ref host, moduleName, containingFile, resolutionMode);
}
partial class compilerᴛemitter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void emit(this ж<emitter> Ꮡe) => compiler_package.emit⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<declarationTransformer> getDeclarationTransformers(this ref emitter e, ж<printer.EmitContext> ᏑemitContext, ж<ast.SourceFile> ᏑsourceFile, @string declarationFilePath, @string declarationMapPath) => compiler_package.getDeclarationTransformers⁔(ref e, ᏑemitContext, ᏑsourceFile, declarationFilePath, declarationMapPath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.SourceFile> runScriptTransformers(this ж<emitter> Ꮡe, ж<printer.EmitContext> ᏑemitContext, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.runScriptTransformers⁔(Ꮡe, ᏑemitContext, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<ast.SourceFile>, slice<ж<ast.Diagnostic>>) runDeclarationTransformers(this ж<emitter> Ꮡe, ж<printer.EmitContext> ᏑemitContext, ж<ast.SourceFile> ᏑsourceFile, @string declarationFilePath, @string declarationMapPath) => compiler_package.runDeclarationTransformers⁔(Ꮡe, ᏑemitContext, ᏑsourceFile, declarationFilePath, declarationMapPath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void emitJSFile(this ж<emitter> Ꮡe, ж<ast.SourceFile> ᏑsourceFile, @string jsFilePath, @string sourceMapFilePath) => compiler_package.emitJSFile⁔(Ꮡe, ᏑsourceFile, jsFilePath, sourceMapFilePath);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void emitDeclarationFile(this ж<emitter> Ꮡe, ж<ast.SourceFile> ᏑsourceFile, @string declarationFilePath, @string declarationMapPath) => compiler_package.emitDeclarationFile⁔(Ꮡe, ᏑsourceFile, declarationFilePath, declarationMapPath);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printSourceFile(this ж<emitter> Ꮡe, @string jsFilePath, @string sourceMapFilePath, ж<ast.SourceFile> ᏑsourceFile, ж<printer.Printer> Ꮡprinter_, ж<core.CompilerOptions> ᏑmapOptions, bool shouldEmitSourceMaps) => compiler_package.printSourceFile⁔(Ꮡe, jsFilePath, sourceMapFilePath, ᏑsourceFile, Ꮡprinter_, ᏑmapOptions, shouldEmitSourceMaps);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeText(this ref emitter e, @string fileName, @string text, ж<WriteFileData> Ꮡdata) => compiler_package.writeText⁔(ref e, fileName, text, Ꮡdata);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string getSourceMapDirectory(this ref emitter e, ж<core.CompilerOptions> ᏑmapOptions, @string filePath, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.getSourceMapDirectory⁔(ref e, ᏑmapOptions, filePath, ᏑsourceFile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string getSourceMappingURL(this ref emitter e, ж<core.CompilerOptions> ᏑmapOptions, ж<sourcemap.Generator> ᏑsourceMapGenerator, @string filePath, @string sourceMapFilePath, ж<ast.SourceFile> ᏑsourceFile) => compiler_package.getSourceMappingURL⁔(ref e, ᏑmapOptions, ᏑsourceMapGenerator, filePath, sourceMapFilePath, ᏑsourceFile);
}
partial class compilerᴛfileLoader {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static tspath.Path toPath(this ref fileLoader p, @string @file) => compiler_package.toPath⁔(ref p, @file);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void addRootTask(this ref fileLoader p, @string fileName, ж<LibFile> ᏑlibFile, ж<FileIncludeReason> ᏑincludeReason) => compiler_package.addRootTask⁔(ref p, fileName, ᏑlibFile, ᏑincludeReason);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void addRootFileTask(this ref fileLoader p, @string fileName, ж<LibFile> ᏑlibFile, ж<FileIncludeReason> ᏑincludeReason) => compiler_package.addRootFileTask⁔(ref p, fileName, ᏑlibFile, ᏑincludeReason);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void addAutomaticTypeDirectiveTasks(this ref fileLoader p) => compiler_package.addAutomaticTypeDirectiveTasks⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<resolvedRef> toParse, module.ModeAwareCache<ж<module.ResolvedTypeReferenceDirective>> typeResolutionsInFile, slice<module.DiagAndArgs> typeResolutionsTrace, slice<ж<processingDiagnostic>> pDiagnostics) resolveAutomaticTypeDirectives(this ref fileLoader p, @string containingFileName) => compiler_package.resolveAutomaticTypeDirectives⁔(ref p, containingFileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addProjectReferenceTasks(this ж<fileLoader> Ꮡp, bool singleThreaded) => compiler_package.addProjectReferenceTasks⁔(Ꮡp, singleThreaded);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void sortLibs(this ж<fileLoader> Ꮡp, slice<ж<ast.SourceFile>> libFiles) => compiler_package.sortLibs⁔(Ꮡp, libFiles);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint getDefaultLibFilePriority(this ref fileLoader p, ж<ast.SourceFile> Ꮡa) => compiler_package.getDefaultLibFilePriority⁔(ref p, Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ast.SourceFileMetaData loadSourceFileMetaData(this ref fileLoader p, @string fileName) => compiler_package.loadSourceFileMetaData⁔(ref p, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.SourceFile> parseSourceFile(this ж<fileLoader> Ꮡp, ж<parseTask> Ꮡt) => compiler_package.parseSourceFile⁔(Ꮡp, Ꮡt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.SourceFile> parseContentMappedFile(this ж<fileLoader> Ꮡp, ast.SourceFileParseOptions opts) => compiler_package.parseContentMappedFile⁔(Ꮡp, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string getContentMapperTransformIdentity(this ref fileLoader p, ж<contentmapper.Mapper> Ꮡmapper) => compiler_package.getContentMapperTransformIdentity⁔(ref p, Ꮡmapper);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<ast.SourceFile> emptyContentMappedFile(this ref fileLoader p, ast.SourceFileParseOptions opts, @string mapperIdentity, @string transformIdentity) => compiler_package.emptyContentMappedFile⁔(ref p, opts, mapperIdentity, transformIdentity);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool contentMapperUnavailable(this ж<fileLoader> Ꮡp, ж<contentmapper.Mapper> Ꮡmapper) => compiler_package.contentMapperUnavailable⁔(Ꮡp, Ꮡmapper);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void recordContentMapperInitializationFailure(this ж<fileLoader> Ꮡp, ж<contentmapper.Mapper> Ꮡmapper, @string label, error err) => compiler_package.recordContentMapperInitializationFailure⁔(Ꮡp, Ꮡmapper, label, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool recordContentMapperFailure(this ж<fileLoader> Ꮡp, ж<contentmapper.Mapper> Ꮡmapper, @string label) => compiler_package.recordContentMapperFailure⁔(Ꮡp, Ꮡmapper, label);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isSupportedExtension(this ref fileLoader p, @string canonicalFileName) => compiler_package.isSupportedExtension⁔(ref p, canonicalFileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, ж<sourceFileFromReferenceDiagnostic>) getSourceFileFromReference(this ref fileLoader p, @string fileName, @string referenceText, @string containingFile, ж<FileIncludeReason> ᏑincludeReason) => compiler_package.getSourceFileFromReference⁔(ref p, fileName, referenceText, containingFile, ᏑincludeReason);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<resolvedRef>, ж<processingDiagnostic>) resolveTripleslashPathReference(this ref fileLoader p, @string moduleName, @string containingFile, nint index) => compiler_package.resolveTripleslashPathReference⁔(ref p, moduleName, containingFile, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resolveTypeReferenceDirectives(this ж<fileLoader> Ꮡp, ж<parseTask> Ꮡt) => compiler_package.resolveTypeReferenceDirectives⁔(Ꮡp, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resolveImportsAndModuleAugmentations(this ж<fileLoader> Ꮡp, ж<parseTask> Ꮡt) => compiler_package.resolveImportsAndModuleAugmentations⁔(Ꮡp, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<astꓸStringLiteralNode> createSyntheticImport(this ж<fileLoader> Ꮡp, @string text, ж<ast.SourceFile> Ꮡfile) => compiler_package.createSyntheticImport⁔(Ꮡp, text, Ꮡfile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<LibFile> pathForLibFile(this ж<fileLoader> Ꮡp, @string name) => compiler_package.pathForLibFile⁔(Ꮡp, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<module.ResolvedModule>, slice<module.DiagAndArgs>) resolveLibrary(this ж<fileLoader> Ꮡp, @string libraryName, @string resolveFrom) => compiler_package.resolveLibrary⁔(Ꮡp, libraryName, resolveFrom);
}
partial class compilerᴛfilesParser {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void parse(this ж<filesParser> Ꮡw, ж<fileLoader> Ꮡloader, slice<ж<parseTask>> tasks) => compiler_package.parse⁔(Ꮡw, Ꮡloader, tasks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void start(this ж<filesParser> Ꮡw, ж<fileLoader> Ꮡloader, slice<ж<parseTask>> tasks, nint depth) => compiler_package.start⁔(Ꮡw, Ꮡloader, tasks, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static processedFiles getProcessedFiles(this ж<filesParser> Ꮡw, ж<fileLoader> Ꮡloader) => compiler_package.getProcessedFiles⁔(Ꮡw, Ꮡloader);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addIncludeReason(this ref filesParser w, ж<includeProcessor> ᏑincludeProcessor, ж<parseTask> Ꮡtask, ж<FileIncludeReason> Ꮡreason) => compiler_package.addIncludeReason⁔(ref w, ᏑincludeProcessor, Ꮡtask, Ꮡreason);
}
partial class compilerᴛincludeProcessor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.DiagnosticsCollection> getDiagnostics(this ж<includeProcessor> Ꮡi, ж<Program> Ꮡp) => compiler_package.getDiagnostics⁔(Ꮡi, Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addProcessingDiagnostic(this ref includeProcessor i, params ꓸꓸꓸжprocessingDiagnostic dʗp) => compiler_package.addProcessingDiagnostic⁔(ref i, dʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addProcessingDiagnosticsForFileCasing(this ref includeProcessor i, tspath.Path @file, @string existingCasing, @string currentCasing, ж<FileIncludeReason> Ꮡreason) => compiler_package.addProcessingDiagnosticsForFileCasing⁔(ref i, @file, existingCasing, currentCasing, Ꮡreason);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<referenceFileLocation> getReferenceLocation(this ж<includeProcessor> Ꮡi, ж<FileIncludeReason> Ꮡr, ж<Program> Ꮡprogram) => compiler_package.getReferenceLocation⁔(Ꮡi, Ꮡr, Ꮡprogram);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.ObjectLiteralExpression> getCompilerOptionsObjectLiteralSyntax(this ж<includeProcessor> Ꮡi, ж<Program> Ꮡprogram) => compiler_package.getCompilerOptionsObjectLiteralSyntax⁔(Ꮡi, Ꮡprogram);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> getRelatedInfo(this ж<includeProcessor> Ꮡi, ж<FileIncludeReason> Ꮡr, ж<Program> Ꮡprogram) => compiler_package.getRelatedInfo⁔(Ꮡi, Ꮡr, Ꮡprogram);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<ast.Diagnostic>> explainRedirectAndImpliedFormat(this ж<includeProcessor> Ꮡi, ж<Program> Ꮡprogram, tspath.Path filePath, Func<@string, @string> toFileName) => compiler_package.explainRedirectAndImpliedFormat⁔(Ꮡi, Ꮡprogram, filePath, toFileName);
}
partial class compilerᴛlazyValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<T> getValue<T>(this ж<lazyValue<T>> Ꮡl, Func<ж<T>> compute) => compiler_package.getValue⁔<T>(Ꮡl, compute);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void tryReuse<T>(this ж<lazyValue<T>> Ꮡl, ж<lazyValue<T>> Ꮡfrom) => compiler_package.tryReuse⁔<T>(Ꮡl, Ꮡfrom);
}
partial class compilerᴛparseTask {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string FileName(this ref parseTask t) => compiler_package.FileName⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static tspath.Path Path(this ref parseTask t) => compiler_package.Path⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void load(this ж<parseTask> Ꮡt, ж<fileLoader> Ꮡloader) => compiler_package.load⁔(Ꮡt, Ꮡloader);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void redirect(this ref parseTask t, ж<fileLoader> Ꮡloader, @string fileName) => compiler_package.redirect⁔(ref t, Ꮡloader, fileName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void loadAutomaticTypeDirectives(this ж<parseTask> Ꮡt, ж<fileLoader> Ꮡloader) => compiler_package.loadAutomaticTypeDirectives⁔(Ꮡt, Ꮡloader);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addSubTask(this ref parseTask t, resolvedRef @ref, ж<LibFile> ᏑlibFile) => compiler_package.addSubTask⁔(ref t, @ref, ᏑlibFile);
}
partial class compilerᴛprocessingDiagnostic {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<FileIncludeReason> asFileIncludeReason(this ref processingDiagnostic d) => compiler_package.asFileIncludeReason⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<includeExplainingDiagnostic> asIncludeExplainingDiagnostic(this ref processingDiagnostic d) => compiler_package.asIncludeExplainingDiagnostic⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> toDiagnostic(this ref processingDiagnostic d, ж<Program> Ꮡprogram) => compiler_package.toDiagnostic⁔(ref d, Ꮡprogram);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> createDiagnosticExplainingFile(this ref processingDiagnostic d, ж<Program> Ꮡprogram) => compiler_package.createDiagnosticExplainingFile⁔(ref d, Ꮡprogram);
}
partial class compilerᴛprojectReferenceDtsFakingHost {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Δvfs.FS FS(this ref projectReferenceDtsFakingHost h) => compiler_package.FS⁔(ref h);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string GetCurrentDirectory(this ref projectReferenceDtsFakingHost h) => compiler_package.GetCurrentDirectory⁔(ref h);
}
partial class compilerᴛprojectReferenceDtsFakingVfs {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool UseCaseSensitiveFileNames(this ref projectReferenceDtsFakingVfs fs) => compiler_package.UseCaseSensitiveFileNames⁔(ref fs);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool FileExists(this ж<projectReferenceDtsFakingVfs> Ꮡfs, @string path) => compiler_package.FileExists⁔(Ꮡfs, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string contents, bool ok) ReadFile(this ref projectReferenceDtsFakingVfs fs, @string path) => compiler_package.ReadFile⁔(ref fs, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error WriteFile(this ref projectReferenceDtsFakingVfs fs, @string path, @string data) => compiler_package.WriteFile⁔(ref fs, path, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error AppendFile(this ref projectReferenceDtsFakingVfs fs, @string path, @string data) => compiler_package.AppendFile⁔(ref fs, path, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Remove(this ref projectReferenceDtsFakingVfs fs, @string path) => compiler_package.Remove⁔(ref fs, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Chtimes(this ref projectReferenceDtsFakingVfs fs, @string path, time.Time aTime, time.Time mTime) => compiler_package.Chtimes⁔(ref fs, path, aTime, mTime);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool DirectoryExists(this ж<projectReferenceDtsFakingVfs> Ꮡfs, @string path) => compiler_package.DirectoryExists⁔(Ꮡfs, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Δvfs.Entries GetAccessibleEntries(this ref projectReferenceDtsFakingVfs fs, @string path) => compiler_package.GetAccessibleEntries⁔(ref fs, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fs.FileInfo Stat(this ref projectReferenceDtsFakingVfs fs, @string path) => compiler_package.Stat⁔(ref fs, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string Realpath(this ж<projectReferenceDtsFakingVfs> Ꮡfs, @string path) => compiler_package.Realpath⁔(Ꮡfs, path);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static tspath.Path toPath(this ref projectReferenceDtsFakingVfs fs, @string path) => compiler_package.toPath⁔(ref fs, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void handleDirectoryCouldBeSymlink(this ж<projectReferenceDtsFakingVfs> Ꮡfs, @string directory) => compiler_package.handleDirectoryCouldBeSymlink⁔(Ꮡfs, directory);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool fileOrDirectoryExistsUsingSource(this ж<projectReferenceDtsFakingVfs> Ꮡfs, @string fileOrDirectory, bool isFile) => compiler_package.fileOrDirectoryExistsUsingSource⁔(Ꮡfs, fileOrDirectory, isFile);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static core.Tristate fileExistsIfProjectReferenceDts(this ref projectReferenceDtsFakingVfs fs, @string @file) => compiler_package.fileExistsIfProjectReferenceDts⁔(ref fs, @file);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static core.Tristate directoryExistsIfProjectReferenceDeclDir(this ж<projectReferenceDtsFakingVfs> Ꮡfs, @string dir) => compiler_package.directoryExistsIfProjectReferenceDeclDir⁔(Ꮡfs, dir);
}
partial class compilerᴛprojectReferenceFileMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static tspath.Path rootConfigPath(this ref projectReferenceFileMapper mapper) => compiler_package.rootConfigPath⁔(ref mapper);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string getParseFileRedirect(this ж<projectReferenceFileMapper> Ꮡmapper, ast.HasFileName @file) => compiler_package.getParseFileRedirect⁔(Ꮡmapper, @file);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<tsoptions.ParsedCommandLine>> getResolvedProjectReferences(this ref projectReferenceFileMapper mapper) => compiler_package.getResolvedProjectReferences⁔(ref mapper);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tsoptions.SourceOutputAndProjectReference> getProjectReferenceFromSource(this ref projectReferenceFileMapper mapper, tspath.Path path) => compiler_package.getProjectReferenceFromSource⁔(ref mapper, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tsoptions.SourceOutputAndProjectReference> getProjectReferenceFromOutputDts(this ref projectReferenceFileMapper mapper, tspath.Path path) => compiler_package.getProjectReferenceFromOutputDts⁔(ref mapper, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isSourceFromProjectReference(this ref projectReferenceFileMapper mapper, tspath.Path path) => compiler_package.isSourceFromProjectReference⁔(ref mapper, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<core.CompilerOptions> getCompilerOptionsForFile(this ж<projectReferenceFileMapper> Ꮡmapper, ast.HasFileName @file) => compiler_package.getCompilerOptionsForFile⁔(Ꮡmapper, @file);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tsoptions.ParsedCommandLine> getRedirectParsedCommandLineForResolution(this ж<projectReferenceFileMapper> Ꮡmapper, ast.HasFileName @file) => compiler_package.getRedirectParsedCommandLineForResolution⁔(Ꮡmapper, @file);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<tsoptions.ParsedCommandLine>, @string) getRedirectForResolution(this ж<projectReferenceFileMapper> Ꮡmapper, ast.HasFileName @file) => compiler_package.getRedirectForResolution⁔(Ꮡmapper, @file);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<tsoptions.ParsedCommandLine>, bool) getResolvedReferenceFor(this ref projectReferenceFileMapper mapper, tspath.Path path) => compiler_package.getResolvedReferenceFor⁔(ref mapper, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool rangeResolvedProjectReference(this ref projectReferenceFileMapper mapper, Func<tspath.Path, ж<tsoptions.ParsedCommandLine>, ж<tsoptions.ParsedCommandLine>, nint, bool> f) => compiler_package.rangeResolvedProjectReference⁔(ref mapper, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool rangeResolvedReferenceWorker(this ref projectReferenceFileMapper mapper, slice<tspath.Path> references, Func<tspath.Path, ж<tsoptions.ParsedCommandLine>, ж<tsoptions.ParsedCommandLine>, nint, bool> f, ж<tsoptions.ParsedCommandLine> Ꮡparent, ж<collections.Set<tspath.Path>> ᏑseenRef) => compiler_package.rangeResolvedReferenceWorker⁔(ref mapper, references, f, Ꮡparent, ᏑseenRef);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool rangeResolvedProjectReferenceInChildConfig(this ref projectReferenceFileMapper mapper, ж<tsoptions.ParsedCommandLine> ᏑchildConfig, Func<tspath.Path, ж<tsoptions.ParsedCommandLine>, ж<tsoptions.ParsedCommandLine>, nint, bool> f) => compiler_package.rangeResolvedProjectReferenceInChildConfig⁔(ref mapper, ᏑchildConfig, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<tsoptions.SourceOutputAndProjectReference> getSourceToDtsIfSymlink(this ж<projectReferenceFileMapper> Ꮡmapper, ast.HasFileName @file) => compiler_package.getSourceToDtsIfSymlink⁔(Ꮡmapper, @file);
}
partial class compilerᴛprojectReferenceParseTask {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parse(this ж<projectReferenceParseTask> Ꮡt, ж<projectReferenceParser> ᏑprojectReferenceParser) => compiler_package.parse⁔(Ꮡt, ᏑprojectReferenceParser);
}
partial class compilerᴛprojectReferenceParser {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void parse(this ж<projectReferenceParser> Ꮡp, slice<ж<projectReferenceParseTask>> tasks) => compiler_package.parse⁔(Ꮡp, tasks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void start(this ж<projectReferenceParser> Ꮡp, slice<ж<projectReferenceParseTask>> tasks) => compiler_package.start⁔(Ꮡp, tasks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initMapper(this ж<projectReferenceParser> Ꮡp, slice<ж<projectReferenceParseTask>> tasks) => compiler_package.initMapper⁔(Ꮡp, tasks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<tspath.Path> initMapperWorker(this ref projectReferenceParser p, slice<ж<projectReferenceParseTask>> tasks, ж<collections.Set<ж<projectReferenceParseTask>>> Ꮡseen) => compiler_package.initMapperWorker⁔(ref p, tasks, Ꮡseen);
}
partial class compilerᴛredirectsFile {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string FileName(this ref redirectsFile r) => compiler_package.FileName⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static tspath.Path Path(this ref redirectsFile r) => compiler_package.Path⁔(ref r);
}
partial class compilerᴛreferenceFileLocation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string text(this ref referenceFileLocation r) => compiler_package.text⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<ast.Diagnostic> diagnosticAt(this ref referenceFileLocation r, ж<diagnostics.Message> Ꮡmessage, params ꓸꓸꓸany argsʗp) => compiler_package.diagnosticAt⁔(ref r, Ꮡmessage, argsʗp);
}
// </MethodForwarders>

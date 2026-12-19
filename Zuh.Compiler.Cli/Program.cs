using System.CommandLine;
using Zuh.Compiler.Emission;
using Zuh.Compiler.Generation;
using Zuh.Compiler.Parsing;
using Zuh.Compiler.Semantics.Analyzers;

namespace Zuh.Compiler.Cli {
    public static class Program {
        public enum EmitterType {
            Json
        }

        public static async Task Main(string[] args) {
            var rootCommand = new RootCommand("CLI for compiling Zuh files");

            var verboseOption = new Option<bool>("--verbose", "-v") {
                Description = "show detailed output",
                Recursive = true
            };

            var emitterOption = new Option<EmitterType>("--emitter", "-e") {
                Description = "which emitter to use"
            };

            var outputOption = new Option<FileInfo>("--output", "-o") {
                Description = "where to put the output file"
            };

            // TODO: maybe accept multiple?
            var fileArgument = new Argument<FileInfo>("file") {
                Arity = ArgumentArity.ExactlyOne
            };

            rootCommand.Options.Add(verboseOption);
            rootCommand.Options.Add(emitterOption);
            rootCommand.Options.Add(outputOption);

            rootCommand.Arguments.Add(fileArgument);

            rootCommand.SetAction(async (parseResult, cancellationToken) => {
                // file handling
                var file = parseResult.GetValue(fileArgument);

                if (file is not { }) {
                    Console.Error.WriteLine("no input file provided");

                    return;
                }

                var fileContent = await File.ReadAllTextAsync(file.FullName, cancellationToken);
                
                // parsing
                var parsedFile = ZuhParser.ParseOrThrow(fileContent);

                // analyzing
                var importResolver = new FileImportResolver();

                var compilationAnalyzer = new CompilationAnalyzer() {
                    UnitAsts = new() {
                        [file.FullName] = parsedFile
                    },
                    ImportResolver = importResolver
                };

                compilationAnalyzer.Analyze();

                var diagnosticsLogger = new DiagnosticsLogger();
                
                diagnosticsLogger.Log(
                    compilationAnalyzer,
                    new() {
                        [file.FullName] = fileContent
                    }
                );

                var tooCookedToContinue = compilationAnalyzer.UnitAnalyzers.Values
                    .Any(analyzer => analyzer.Diagnostics
                        .Any(diagnostic => diagnostic.Severity == Diagnostics.Diagnostic.DiagnosticSeverity.Error)
                    );
                
                if (tooCookedToContinue) {
                    Console.Error.WriteLine("compilation failed!");

                    return;
                }

                // generation
                var generator = new Generator() {
                    Analyzer = compilationAnalyzer
                };

                var generations = generator.Generate([file.FullName]);

                // emission
                var emitterType = parseResult.GetValue(emitterOption);
                var emitter = emitterType switch {
                    EmitterType.Json => new JsonSchemaEmitter(),
                    _ => null
                };

                if (emitter is not { })
                    throw new Exception("failed to create emitter!");

                var emission = emitter.Emit(generations[file.FullName]);

                // output
                var outputFile = parseResult.GetValue(outputOption);

                if (outputFile is not { }) {
                    Console.Error.WriteLine("no output file provided");

                    return;
                }

                await File.WriteAllTextAsync(outputFile.FullName, emission, cancellationToken);
            });

            await rootCommand.Parse(args).InvokeAsync();
        }
    }
}
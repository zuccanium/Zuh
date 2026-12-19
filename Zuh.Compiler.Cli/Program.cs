using System.CommandLine;
using System.Diagnostics;
using Zuh.Compiler.Ast;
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

            var emitterOption = new Option<EmitterType>("--emitter", "-e") {
                Description = "which emitter to use (only json right now) (defaults to json)",
                DefaultValueFactory = _ => EmitterType.Json
            };

            var outputOption = new Option<string>("--output", "-o") {
                Description = "where to output the emitted data (- for stdout)",
                DefaultValueFactory = _ => "-",
                Required = true
            };

            // TODO: maybe accept multiple?
            var fileArgument = new Argument<FileInfo>("file") {
                Arity = ArgumentArity.ExactlyOne,
            };

            rootCommand.Options.Add(emitterOption);
            rootCommand.Options.Add(outputOption);

            rootCommand.Arguments.Add(fileArgument);

            rootCommand.SetAction(async (parseResult, cancellationToken) => {
                // file handling
                var file = parseResult.GetRequiredValue(fileArgument);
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
                var emitterType = parseResult.GetRequiredValue(emitterOption);
                var emitter = (IEmitter)(emitterType switch {
                    EmitterType.Json => new JsonSchemaEmitter(),
                    _ => throw new Exception("how does that even happen")
                });
                
                var emission = emitter.Emit(generations[file.FullName]);

                // output
                var output = parseResult.GetRequiredValue(outputOption);

                if (output == "-")
                    await Console.Out.WriteAsync(emission);

                else
                    await File.WriteAllTextAsync(output, emission, cancellationToken);
            });

            await rootCommand.Parse(args).InvokeAsync();
        }
    }
}
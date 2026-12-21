using Zuh.Compiler.Semantics.Analyzers;

namespace Zuh.Compiler.Cli {
    public class DiagnosticsLogger {
        public static readonly string ErrorSequence = "\e[31m";
        public static readonly string WarningSequence = "\e[33m";
        public static readonly string BoldSequence = "\e[1m";
        public static readonly string ResetSequence = "\e[1m";

        public void Log(CompilationAnalyzer compilationAnalyzer, Dictionary<string, string> sourceFiles) {
            foreach (var (id, analyzer) in compilationAnalyzer.UnitAnalyzers) {
                if (analyzer.Diagnostics is [])
                    continue;

                var errorCount = 0;
                var warningCount = 0;

                foreach (var diagnostic in analyzer.Diagnostics) {
                    if (diagnostic.Severity == Diagnostics.Diagnostic.DiagnosticSeverity.Warning)
                        errorCount++;

                    else if (diagnostic.Severity == Diagnostics.Diagnostic.DiagnosticSeverity.Warning)
                        warningCount++;
                }
                
                Console.Error.Write($"{id} (");

                if (errorCount > 0)
                    Console.Write($"{errorCount} {ErrorSequence}error{(errorCount != 1 ? 's' : null)}{ResetSequence}");
                
                if (warningCount > 0) {
                    if (errorCount > 0)
                        Console.Write(", ");

                    Console.Write($"{warningCount} {WarningSequence}warning{(warningCount != 1 ? 's' : null)}{ResetSequence}");
                }

                Console.WriteLine(":");

                foreach (var diagnostic in analyzer.Diagnostics) {
                    var bulletString = "- ";
                    
                    Console.Write(bulletString);
                    
                    // severity
                    var severity = diagnostic.Severity;

                    var colorSequence = severity switch {
                        Diagnostics.Diagnostic.DiagnosticSeverity.Warning => WarningSequence,
                        Diagnostics.Diagnostic.DiagnosticSeverity.Error => ErrorSequence,
                        _ => "" // what
                    };
                    
                    Console.Write($"[{colorSequence}{BoldSequence}{severity.ToString().ToUpper()}{ResetSequence}]");

                    // message
                    Console.Write(diagnostic.Message);
                    Console.Write(' ');

                    // location
                    if (diagnostic.Location is { } location) {
                        Console.WriteLine(new string(' ', bulletString.Length));
                        Console.Write($"at {sourceFiles[id][location.StartIndex .. location.EndIndex]}");
                    }

                    Console.WriteLine("\n");
                }
            }
        }
    }
}
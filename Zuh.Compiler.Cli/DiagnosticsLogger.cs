using Zuh.Compiler.Semantics.Analyzers;

namespace Zuh.Compiler.Cli {
    public class DiagnosticsLogger {
        public static readonly ConsoleColor ErrorColor = ConsoleColor.Red;
        public static readonly ConsoleColor WarningColor = ConsoleColor.Yellow;

        public static readonly string BoldSequence = "\x1b[1m";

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
                
                Console.Write($"{id} (");

                if (errorCount > 0) {
                    Console.Write(errorCount);
                    Console.ForegroundColor = ErrorColor;
                    Console.Write($"error{(errorCount != 1 ? 's' : null)}");
                    Console.ResetColor();
                }
                
                if (warningCount > 0) {
                    if (errorCount > 0)
                        Console.Write(", ");

                    Console.Write(warningCount);
                    Console.ForegroundColor = WarningColor;
                    Console.Write($"warning{(warningCount != 1 ? 's' : null)}");
                    Console.ResetColor();
                }

                Console.WriteLine(":");

                foreach (var diagnostic in analyzer.Diagnostics) {
                    // severity thing
                    var severity = diagnostic.Severity;

                    var bulletString = "- ";

                    Console.Write(bulletString);

                    Console.Write('[');
                    Console.ForegroundColor = severity switch {
                        Diagnostics.Diagnostic.DiagnosticSeverity.Warning => WarningColor,
                        Diagnostics.Diagnostic.DiagnosticSeverity.Error => ErrorColor,
                        _ => ConsoleColor.Green // what
                    };
                    Console.Write(BoldSequence); // bold
                    Console.Write(severity.ToString().ToUpper());
                    Console.ResetColor();
                    Console.Write("] ");

                    // message
                    Console.Write(diagnostic.Message);
                    Console.Write(' ');

                    // location
                    if (diagnostic.Location is { } location) {
                        // TODO: make support imported files
                        Console.WriteLine(new string(' ', bulletString.Length));
                        Console.Write("at ");
                        Console.Write(sourceFiles[id][location.Start .. location.End]);
                    }

                    Console.WriteLine("\n");
                }
            }
        }
    }
}
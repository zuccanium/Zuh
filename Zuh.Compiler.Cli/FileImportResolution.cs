using Zuh.Compiler.Ast;
using Zuh.Compiler.Diagnostics;
using Zuh.Compiler.Semantics;

namespace Zuh.Compiler.Cli {
    public class FileImportResolution : IImportResolution {
        public bool Success { get; init; }
        
        public string? Id { get; init; }
        
        // TODO: make work
        public ZuhFile FetchFile(out DiagnosticCollector diagnostics) {
            diagnostics = [];

            return null!;
        }
    }
}
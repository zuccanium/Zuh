using Zuh.Compiler.Ast;
using Zuh.Compiler.Diagnostics;
using Zuh.Compiler.Parsing;
using Zuh.Compiler.Semantics;

namespace Zuh.Server {
    // copied from cli
    public class FileImportResolution : IImportResolution {
        public bool Success { get; init; }
        
        public string? Id { get; init; }
        
        public DocumentStore? Store { get; init; }
        
        public ZuhFile FetchFile(out DiagnosticCollector diagnostics) {
            diagnostics = [];
            
            return Store!.GetDocument(Id!).Parsed;
        }
    }
}
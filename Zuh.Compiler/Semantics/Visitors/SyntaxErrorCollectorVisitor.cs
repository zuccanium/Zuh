using Zuh.Compiler.Ast;
using Zuh.Compiler.Diagnostics;
using Zuh.Compiler.Semantics.Diagnostics;

namespace Zuh.Compiler.Semantics.Visitors {
    public class SyntaxErrorCollectorVisitor : Visitor {
        public required DiagnosticCollector Diagnostics { get; init; }
        
        protected override List<Overload> Overloads
            => [
                new Overload<IErrorNode>((node, next) => {
                    Diagnostics.Add(new SyntaxError() {
                        ParseErrorMessage = node.Error.ToString(),
                        Location = node.SourceSpan
                    });
                })
            ];
    }
}
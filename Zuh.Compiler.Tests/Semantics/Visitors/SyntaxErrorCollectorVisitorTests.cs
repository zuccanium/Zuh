using Zuh.Compiler.Ast;
using Zuh.Compiler.Diagnostics;
using Zuh.Compiler.Semantics.Diagnostics;
using Zuh.Compiler.Semantics.Visitors;

namespace Zuh.Compiler.Tests.Semantics.Visitors {
    public class SyntaxErrorCollectorVisitorTests {
        // copied from another file
        private static readonly SourceSpan arbitrarySourceSpan
            = new() {
                Start = 10,
                End = 11
            };
        
        [Fact]
        public void SyntaxErrorCollectorVisitor_Collects_ErrorStatement() {
            var errorStatement = new ErrorStatement() {
                Error = new ExpectionError { Expected = [], Unexpected = "" },
                SourceSpan = arbitrarySourceSpan
            };
            
            var file = new ZuhFile() {
                RootStatements = [
                    errorStatement
                ]
            };
            
            var diagnostics = new DiagnosticCollector();
            var visitor = new SyntaxErrorCollectorVisitor() {
                Diagnostics = diagnostics
            };
                
            visitor.Visit(file);
            
            var expectedDiagnostic = new SyntaxError() {
                ParseErrorMessage = errorStatement.Error.ToString(),
                Location = errorStatement.SourceSpan
            };
            
            Assert.Equivalent((List<Diagnostic>)[expectedDiagnostic], diagnostics);
        }
    }
}
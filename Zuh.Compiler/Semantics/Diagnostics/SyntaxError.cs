using Zuh.Compiler.Diagnostics;

namespace Zuh.Compiler.Semantics.Diagnostics {
    public record SyntaxError : Error {
        public required string ParseErrorMessage { get; init; }
        public override string Message => ParseErrorMessage;
    }
}
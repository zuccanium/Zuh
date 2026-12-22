using Zuh.Compiler.Ast;

namespace Zuh.Server.Extensions {
    public static class SourceSpanExtensions {
        extension(SourceSpan span) {
            public OmniSharp.Extensions.LanguageServer.Protocol.Models.Range ToRange()
                => new (span.StartLine, span.StartChar, span.EndLine, span.EndChar);
        }
    }
}
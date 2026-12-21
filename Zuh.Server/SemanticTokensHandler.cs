using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using Zuh.Compiler.Ast;
using Zuh.Compiler.Parsing;
using Zuh.Compiler.Semantics.Analyzers;
using Zuh.Compiler.Semantics.Visitors;
using Zuh.Compiler.Utils;
using Range = System.Range;

namespace Zuh.Server {
    public class SemanticTokensHandler : SemanticTokensHandlerBase {
        public class SemanticTokenVisitor : Visitor {
            public required UnitAnalyzer Analyzer { get; init; }
            public required LineMap LineMap { get; init; }
            public required SemanticTokensBuilder Builder { get; init; }
            
            protected override List<Overload> Overloads
                => [
                    new Overload<ImportStatement>((node, next) => {
                        var start = LineMap.IndexToLineAndCol(node.SourceSpan!.Value.Start);
                        
                        Builder.Push(start.Line, start.Col, "import".Length, SemanticTokenType.Keyword, SemanticTokenModifier.Defaults);
                        
                        next();
                    })
                ];
        }
        
        private readonly ILogger logger;
        
        public SemanticTokensHandler(ILogger<SemanticTokensHandler> logger) {
            this.logger = logger;
        }
        
        protected override SemanticTokensRegistrationOptions CreateRegistrationOptions(
            SemanticTokensCapability capability,
            ClientCapabilities clientCapabilities
        ) =>
            new() {
                DocumentSelector = TextDocumentSelector.ForLanguage("zuh"),
                Legend = new SemanticTokensLegend() {
                    TokenModifiers = capability.TokenModifiers,
                    TokenTypes = capability.TokenTypes
                },
                Full = new SemanticTokensCapabilityRequestFull() {
                    Delta = true
                },
                Range = true
            };
        
        public override async Task<SemanticTokens?> Handle(
            SemanticTokensParams request,
            CancellationToken cancellationToken
        ) {
            var result = await base.Handle(request, cancellationToken).ConfigureAwait(false);
            
            return result;
        }
        
        public override async Task<SemanticTokens?> Handle(
            SemanticTokensRangeParams request,
            CancellationToken cancellationToken
        ) {
            var result = await base.Handle(request, cancellationToken).ConfigureAwait(false);
            
            return result;
        }
        
        public override async Task<SemanticTokensFullOrDelta?> Handle(
            SemanticTokensDeltaParams request,
            CancellationToken cancellationToken
        ) {
            var result = await base.Handle(request, cancellationToken).ConfigureAwait(false);
            
            return result;
        }

        protected override async Task Tokenize(
            SemanticTokensBuilder builder,
            ITextDocumentIdentifierParams identifier,
            CancellationToken cancellationToken
        ) {
            var text = await File.ReadAllTextAsync(DocumentUri.GetFileSystemPath(identifier), cancellationToken).ConfigureAwait(false);
            
            var parsed = ZuhParser.ParseOrThrow(text);
            
            var analyzer = new CompilationAnalyzer() {
                ImportResolver = new FileImportResolver(),
                UnitAsts = new() {
                    [identifier.TextDocument.Uri.Path] = parsed
                }
            };
            
            analyzer.Analyze();

            var lineMap = new LineMap(text);

            var visitor = new SemanticTokenVisitor() {
                Analyzer = analyzer.UnitAnalyzers[identifier.TextDocument.Uri.Path],
                LineMap = lineMap,
                Builder = builder
            };
            
            visitor.Visit(parsed);
        }

        protected override Task<SemanticTokensDocument> GetSemanticTokensDocument(
            ITextDocumentIdentifierParams @params,
            CancellationToken cancellationToken
        ) =>
            Task.FromResult(new SemanticTokensDocument(RegistrationOptions.Legend));
    }
}
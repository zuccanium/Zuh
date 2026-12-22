using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using Zuh.Compiler.Ast;
using Zuh.Compiler.Parsing;
using Zuh.Compiler.Semantics.Analyzers;
using Zuh.Compiler.Semantics.Types;
using Zuh.Compiler.Semantics.Visitors;
using Zuh.Compiler.Utils;
using Range = System.Range;

namespace Zuh.Server {
    public class SemanticTokensHandler : SemanticTokensHandlerBase {
        public class SemanticTokenVisitor : Visitor {
            public required UnitAnalyzer Analyzer { get; init; }
            public required SemanticTokensBuilder Builder { get; init; }
            
            protected override List<Overload> Overloads
                => [
                    new Overload<StaticKey>((node, next) => {
                        push(
                            node,
                            SemanticTokenType.Property,
                            SemanticTokenModifier.Declaration
                        );

                        next();
                    }),
                    new Overload<FunctionParameter>((node, next) => {
                        push(
                            node.Name,
                            SemanticTokenType.Parameter,
                            SemanticTokenModifier.Declaration
                        );
                        
                        next();
                    }),
                    new Overload<Identifier>((node, next) => {
                        if (!Analyzer.UnitSymbolTracker.IdentifierToSymbol.TryGetValue(node, out var symbol))
                            return;
                        
                        if (symbol.Type is FunctionType)
                            push(
                                node,
                                SemanticTokenType.Method
                            );

                        else
                            push(
                                node,
                                SemanticTokenType.Variable
                            );
                    }),
                    new Overload<Declaration>((node, next) => {
                        push(
                            node.Name,
                            SemanticTokenType.Variable,
                            SemanticTokenModifier.Declaration,
                            SemanticTokenModifier.Definition
                        );
                        
                        next();
                    })
                ];

            private void push(ZuhNode node, int length, SemanticTokenType type, params IEnumerable<SemanticTokenModifier> modifiers) {
                Builder.Push(
                    node.SourceSpan!.Value.StartLine,
                    node.SourceSpan!.Value.StartChar,
                    node.SourceSpan!.Value.Length,
                    type,
                    modifiers
                );
            }
            
            private void push(ZuhNode node, SemanticTokenType type, params IEnumerable<SemanticTokenModifier> modifiers) {
                push(
                    node,
                    node.SourceSpan!.Value.Length,
                    type,
                    modifiers
                );
            }
        }
        
        private readonly ILogger logger;
        private readonly DocumentStore documentStore;
        
        public SemanticTokensHandler(ILogger<SemanticTokensHandler> logger, DocumentStore documentStore) {
            this.logger = logger;
            this.documentStore = documentStore;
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
                Full = new SemanticTokensCapabilityRequestFull(),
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
            var cachedDocument = documentStore.GetDocument(identifier.TextDocument.Uri.Path);
            
            var analyzer = new CompilationAnalyzer() {
                ImportResolver = new FileImportResolver() {
                    Store = documentStore
                },
                UnitAsts = new() {
                    [identifier.TextDocument.Uri.Path] = cachedDocument.Parsed
                }
            };
            
            analyzer.Analyze();

            var visitor = new SemanticTokenVisitor() {
                Analyzer = analyzer.UnitAnalyzers[identifier.TextDocument.Uri.Path],
                Builder = builder
            };
            
            visitor.Visit(cachedDocument.Parsed);
        }

        protected override Task<SemanticTokensDocument> GetSemanticTokensDocument(
            ITextDocumentIdentifierParams @params,
            CancellationToken cancellationToken
        ) =>
            Task.FromResult(new SemanticTokensDocument(RegistrationOptions.Legend));
    }
}
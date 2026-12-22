using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using Zuh.Compiler.Ast;
using Zuh.Compiler.Parsing;
using Zuh.Compiler.Semantics.Analyzers;
using Zuh.Compiler.Semantics.Types;
using Zuh.Compiler.Utils;
using Zuh.Server.Extensions;
using Range = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace Zuh.Server {
    public class DocumentSymbolHandler : IDocumentSymbolHandler {
        private readonly ILogger logger;
        private readonly DocumentStore documentStore;
        
        public DocumentSymbolHandler(ILogger<SemanticTokensHandler> logger, DocumentStore documentStore) {
            this.logger = logger;
            this.documentStore = documentStore;
        }
        
        public async Task<SymbolInformationOrDocumentSymbolContainer?> Handle(DocumentSymbolParams request, CancellationToken cancellationToken) {
            var cachedDocument = documentStore.GetDocument(request.TextDocument.Uri.Path);
            
            var analyzer = new CompilationAnalyzer() {
                ImportResolver = new FileImportResolver() {
                    Store = documentStore
                },
                UnitAsts = new() {
                    [request.TextDocument.Uri.Path] = cachedDocument.Parsed
                }
            };
            
            analyzer.Analyze();

            var symbolTracker = analyzer.UnitAnalyzers[request.TextDocument.Uri.Path].UnitSymbolTracker;

            var symbols = new List<SymbolInformationOrDocumentSymbol>();

            foreach (var (node, personalSymbol) in symbolTracker.NodeToPersonalSymbol) {
                if (node is not Declaration declarationNode)
                    continue;
                
                symbols.Add(new DocumentSymbol() {
                    Name = personalSymbol.Name,
                    Kind = personalSymbol.Type switch {
                        ArrayType => SymbolKind.Array,
                        FunctionType => SymbolKind.Function,
                        SchemaType => SymbolKind.Class,
                        SumType => SymbolKind.Enum,
                        _ => (SymbolKind)0
                    },
                    Detail = node is IDocumentationHolder { FormattedLines: { } formattedLines }
                        ? string.Join(Environment.NewLine, formattedLines)
                        : null,
                    Range = declarationNode.SourceSpan!.Value.ToRange(),
                    SelectionRange = declarationNode.Name.SourceSpan!.Value.ToRange()
                });
            }
            
            return symbols;
        }

        public DocumentSymbolRegistrationOptions GetRegistrationOptions(
            DocumentSymbolCapability capability,
            ClientCapabilities clientCapabilities
        ) => new() {
            DocumentSelector = TextDocumentSelector.ForLanguage("zuh")
        };
    }
}
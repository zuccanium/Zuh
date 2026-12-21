using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using Zuh.Compiler.Ast;
using Zuh.Compiler.Parsing;
using Zuh.Compiler.Semantics.Analyzers;
using Zuh.Compiler.Semantics.Types;
using Zuh.Compiler.Utils;
using Range = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace Zuh.Server {
    public class DocumentSymbolHandler : IDocumentSymbolHandler {
        public async Task<SymbolInformationOrDocumentSymbolContainer?> Handle(DocumentSymbolParams request, CancellationToken cancellationToken) {
            var text = await File.ReadAllTextAsync(DocumentUri.GetFileSystemPath(request)!, cancellationToken).ConfigureAwait(false);
            
            var parsed = ZuhParser.ParseOrThrow(text);
            
            var analyzer = new CompilationAnalyzer() {
                ImportResolver = new FileImportResolver(),
                UnitAsts = new() {
                    [request.TextDocument.Uri.Path] = parsed
                }
            };
            
            analyzer.Analyze();

            var lineMap = new LineMap(text);
            var symbolTracker = analyzer.UnitAnalyzers[request.TextDocument.Uri.Path].UnitSymbolTracker;

            var symbols = new List<SymbolInformationOrDocumentSymbol>();

            foreach (var (node, personalSymbol) in symbolTracker.NodeToPersonalSymbol) {
                var start = lineMap.IndexToLineAndCol(node.SourceSpan!.Value.Start);
                var end = lineMap.IndexToLineAndCol(node.SourceSpan!.Value.End);

                if (node is not Declaration)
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
                    
                    // TODO: JASO;DFJOAIDSFL
                    Range = new Range(start.Line, start.Col, end.Line, end.Col),
                    SelectionRange = new Range(start.Line, start.Col, end.Line, end.Col)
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
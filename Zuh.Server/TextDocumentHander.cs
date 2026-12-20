using MediatR;
using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Server.Capabilities;
using Zuh.Compiler.Parsing;
using Zuh.Compiler.Semantics.Analyzers;
using Zuh.Compiler.Utils;
using Range = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace Zuh.Server {
    public class TextDocumentHandler : TextDocumentSyncHandlerBase {
        private readonly ILanguageServerFacade router;
        private readonly ILogger<TextDocumentHandler> logger;
        private readonly ILanguageServerConfiguration configuration;
        
        private readonly TextDocumentSelector textDocumentSelector = new TextDocumentSelector(
            new TextDocumentFilter() {
                Pattern = "**/*.zuh"
            }
        );

        public TextDocumentHandler(ILanguageServerFacade router, ILogger<TextDocumentHandler> logger, ILanguageServerConfiguration configuration) {
            this.router = router;
            this.logger = logger;
            this.configuration = configuration;
            
            logger.LogError("ctor");
        }

        public override TextDocumentAttributes GetTextDocumentAttributes(DocumentUri uri) {
            return new TextDocumentAttributes(uri, "zuh");
        }

        public override async Task<Unit> Handle(DidOpenTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();
            
            logger.LogError("opened");
            logger.LogInformation("opened");
            
            return Unit.Value;
        }

        public override async Task<Unit> Handle(DidChangeTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();

            var uri = request.TextDocument.Uri;
            var text = request.ContentChanges.First().Text;
            var parsed = ZuhParser.ParseOrThrow(text);
            
            // TODO: add import stuff
            var analyzer = new CompilationAnalyzer() {
                ImportResolver = null!,
                UnitAsts = new() {
                    [uri.Path] = parsed
                }
            };
            
            analyzer.Analyze();

            var lineMap = new LineMap(text);
            
            router.TextDocument.PublishDiagnostics(new PublishDiagnosticsParams() {
                Uri = uri,
                Diagnostics = new Container<Diagnostic>(analyzer.UnitAnalyzers[uri.Path].Diagnostics.Select(diagnostic => {
                    return new Diagnostic() {
                        Message = diagnostic.Message,
                        Severity = diagnostic.Severity switch {
                            Compiler.Diagnostics.Diagnostic.DiagnosticSeverity.Warning => DiagnosticSeverity.Warning,
                            Compiler.Diagnostics.Diagnostic.DiagnosticSeverity.Error => DiagnosticSeverity.Error,
                            _ => throw new NotImplementedException()
                        },
                        // please give me closure support 😭
                        Range = new Func<Range>(() => {
                            if (diagnostic.Location is { } location) {
                                var (startLine, startCol) = lineMap.IndexToLineAndCol(location.Start);
                                var (endLine, endCol) = lineMap.IndexToLineAndCol(location.End);

                                return new Range(startLine, startCol, endLine, endCol);
                            }

                            var (fileEndLine, fileEndCol) = lineMap.IndexToLineAndCol(text.Length);

                            return new Range(0, 0, fileEndLine, fileEndCol);
                        })()
                    };
                }))
            });
            
            return Unit.Value;
        }

        public override async Task<Unit> Handle(DidSaveTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();
            
            logger.LogError("saved");
            
            return Unit.Value;
        }

        public override async Task<Unit> Handle(DidCloseTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();
            
            logger.LogError("closing");
            
            return Unit.Value;
        }
        
        protected override TextDocumentSyncRegistrationOptions CreateRegistrationOptions(TextSynchronizationCapability capability, ClientCapabilities clientCapabilities)
            => new TextDocumentSyncRegistrationOptions() {
                DocumentSelector = textDocumentSelector,
                Change = TextDocumentSyncKind.Full,
                Save = new SaveOptions() { IncludeText = true }
            };
    }
}
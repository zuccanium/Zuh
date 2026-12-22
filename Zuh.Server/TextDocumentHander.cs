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
using Zuh.Server.Extensions;
using Range = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace Zuh.Server {
    public class TextDocumentHandler : TextDocumentSyncHandlerBase {
        private readonly ILanguageServerFacade router;
        private readonly ILogger<TextDocumentHandler> logger;
        private readonly ILanguageServerConfiguration configuration;
        private readonly DocumentStore documentStore;
        
        private readonly TextDocumentSelector textDocumentSelector = new TextDocumentSelector(
            new TextDocumentFilter() {
                Pattern = "**/*.zuh"
            }
        );

        public TextDocumentHandler(ILanguageServerFacade router, ILogger<TextDocumentHandler> logger, ILanguageServerConfiguration configuration, DocumentStore documentStore) {
            this.router = router;
            this.logger = logger;
            this.configuration = configuration;
            this.documentStore = documentStore;
        }

        public override TextDocumentAttributes GetTextDocumentAttributes(DocumentUri uri) {
            return new TextDocumentAttributes(uri, "zuh");
        }

        public override async Task<Unit> Handle(DidOpenTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();
            
            return Unit.Value;
        }

        public override async Task<Unit> Handle(DidChangeTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();

            var uri = request.TextDocument.Uri;
            var cachedDocument = documentStore.Update(uri.Path, request.ContentChanges.First().Text);
            
            var analyzer = new CompilationAnalyzer() {
                ImportResolver = new FileImportResolver() {
                    Store = documentStore
                },
                UnitAsts = new() {
                    [uri.Path] = cachedDocument.Parsed
                }
            };
            
            analyzer.Analyze();
            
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
                        Range = diagnostic.Location is { } location 
                            ? location.ToRange() 
                            : cachedDocument.Parsed.SourceSpan!.Value.ToRange()
                    };
                }))
            });
            
            return Unit.Value;
        }

        public override async Task<Unit> Handle(DidSaveTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();
            
            return Unit.Value;
        }

        public override async Task<Unit> Handle(DidCloseTextDocumentParams request, CancellationToken cancellationToken) {
            await Task.Yield();
            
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
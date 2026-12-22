using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using Zuh.Compiler.Semantics.Analyzers;
using Zuh.Server.Extensions;

namespace Zuh.Server.Handlers {
    public class DiagnosticHandler : DocumentDiagnosticHandlerBase {
        private readonly ILogger logger;
        private readonly DocumentStore documentStore;
        
        public DiagnosticHandler(ILogger<SemanticTokensHandler> logger, DocumentStore documentStore) {
            this.logger = logger;
            this.documentStore = documentStore;
        }
        
        protected override DiagnosticsRegistrationOptions CreateRegistrationOptions(
            DiagnosticClientCapabilities capability,
            ClientCapabilities clientCapabilities
        )
            => new () {
                InterFileDependencies = true,
                WorkspaceDiagnostics = false,
                DocumentSelector = TextDocumentSelector.ForLanguage("zuh"),
                WorkDoneProgress = false,
            };

        public override async Task<RelatedDocumentDiagnosticReport> Handle(DocumentDiagnosticParams request, CancellationToken cancellationToken) {
            var uri = request.TextDocument.Uri;
            var cachedDocument = documentStore.GetDocument(uri.Path);
            
            var analyzer = new CompilationAnalyzer() {
                ImportResolver = new FileImportResolver() {
                    Store = documentStore
                },
                UnitAsts = new() {
                    [uri.Path] = cachedDocument.Parsed
                }
            };
            
            analyzer.Analyze();

            return new RelatedFullDocumentDiagnosticReport() {
                Items = new Container<Diagnostic>(analyzer.UnitAnalyzers[uri.Path].Diagnostics.Select(diagnostic => {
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
            };
        }
    }
}
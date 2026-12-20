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
            
            router.TextDocument.PublishDiagnostics(new PublishDiagnosticsParams() {
                Uri = uri,
                Diagnostics = new Container<Diagnostic>(analyzer.UnitAnalyzers[uri.Path].Diagnostics.Select(diagnostic => {
                    var startPosition = null as Position;
                    var endPosition = null as Position;
                    
                    // TODO: FIX!!! THIS SUCKS!!!
                    if (diagnostic.Location is { } location) {
                        var lineCount = 0;
                        var charCount = 0;
                        
                        for (var i = 0; i < text.Length; i++) {
                            var character = text[i];
                            
                            if (i == location.Start)
                                startPosition = new Position(lineCount, charCount);
                            
                            else if (i == location.End)
                                endPosition = new Position(lineCount, charCount);
            
                            if (character != '\n')
                                continue;
                            
                            lineCount++;
                            charCount = 0;
                        }
                    } 
                    
                    return new Diagnostic() {
                        Message = diagnostic.Message,
                        Severity = diagnostic.Severity switch {
                            Compiler.Diagnostics.Diagnostic.DiagnosticSeverity.Warning => DiagnosticSeverity.Warning,
                            Compiler.Diagnostics.Diagnostic.DiagnosticSeverity.Error => DiagnosticSeverity.Error,
                            _ => throw new NotImplementedException()
                        },
                        Range = startPosition is { } && endPosition is { }
                            ? new Range(startPosition, endPosition)
                            : new Range(0, 0, 0, 1) // TODO: yeah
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
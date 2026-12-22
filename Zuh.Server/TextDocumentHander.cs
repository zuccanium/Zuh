using MediatR;
using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Server.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Workspace;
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

            documentStore.Update(request.TextDocument.Uri.Path, request.ContentChanges.First().Text);
            
            router.Workspace.SendSemanticTokensRefresh(new SemanticTokensRefreshParams());
            router.Workspace.SendDiagnosticRefresh(new DiagnosticRefreshParams());
            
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
                DocumentSelector = TextDocumentSelector.ForLanguage("zuh"),
                Change = TextDocumentSyncKind.Full,
                Save = new SaveOptions() { IncludeText = true }
            };
    }
}
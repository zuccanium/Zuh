using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Server;
using Zuh.Server.Handlers;

namespace Zuh.Server {
    public static class Program {
        public static async Task Main(string[] args) {
            var server = await LanguageServer.From(options => 
                options
                    .WithInput(Console.OpenStandardInput())
                    .WithOutput(Console.OpenStandardOutput())
                    .ConfigureLogging(
                        x => x
                            .AddLanguageProtocolLogging()
                            .SetMinimumLevel(LogLevel.Warning)
                    )
                    .WithServices(services => {
                        services.AddSingleton<DocumentStore>();
                    })
                    .WithHandler<TextDocumentHandler>()
                    .WithHandler<DocumentSymbolHandler>()
                    .WithHandler<SemanticTokensHandler>()
                    .WithHandler<DiagnosticHandler>()
            );
            
            await server.WaitForExit.ConfigureAwait(false);
        }
    }
}
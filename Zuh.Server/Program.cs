using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Server;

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
                    .WithHandler<TextDocumentHandler>()
                    // .WithHandler<DocumentSymbolHandler>()
                    .WithHandler<SemanticTokensHandler>()
                    // .WithServices(services => {
                    //     services.AddSingleton(provider => {
                    //         
                    //     });
                    // })
            );
            
            await server.WaitForExit.ConfigureAwait(false);
        }
    }
}
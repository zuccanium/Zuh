using OmniSharp.Extensions.LanguageServer.Protocol;
using Zuh.Compiler.Semantics;

namespace Zuh.Server {
    public class FileImportResolver : IImportResolver {
        public required DocumentStore Store { get; init; }
        
        public IImportResolution ResolveImport(string sourceId, string module) {
            var sourcePath = sourceId;
            var sourceDirectoryMaybe = Path.GetDirectoryName(sourcePath);
            
            if (sourceDirectoryMaybe is not { } sourceDirectory)
                return new FileImportResolution() {
                    Success = false
                };
            
            var moduleFullPath = Path.Combine(sourceDirectory, module);

            var possiblePaths = new[] {
                moduleFullPath,
                moduleFullPath + ".zuh"
            };

            foreach (var possiblePath in possiblePaths)
                if (File.Exists(possiblePath))
                    return new FileImportResolution() {
                        Success = true,
                        Store = Store,
                        Id = possiblePath
                    };
            
            return new FileImportResolution() {
                Success = false
            };
        }
    }
}
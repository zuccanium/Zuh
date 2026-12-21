using OmniSharp.Extensions.LanguageServer.Protocol;
using Zuh.Compiler.Semantics;

namespace Zuh.Server {
    public class FileImportResolver : IImportResolver {
        // copied from cli
        public IImportResolution ResolveImport(string sourceId, string module) {
            // sourceId is the uri path
            if (DocumentUri.GetFileSystemPath(sourceId) is not { } sourcePath)
                return new FileImportResolution() {
                    Success = false
                };
            
            // converting to full paths to avoid instances of the same file with different names because of relative path bs
            var sourceFullPath = Path.Combine(Directory.GetCurrentDirectory(), sourcePath);
            var sourceFullDir = Path.GetDirectoryName(sourceFullPath);
            
            if (sourceFullDir is not { })
                return new FileImportResolution() {
                    Success = false
                };
            
            var moduleFullPath = Path.Combine(sourceFullDir, module);

            var possiblePaths = new[] {
                moduleFullPath,
                moduleFullPath + ".zuh"
            };

            foreach (var possiblePath in possiblePaths)
                if (File.Exists(possiblePath))
                    return new FileImportResolution() {
                        Success = true,
                        Id = Path.GetRelativePath(Directory.GetCurrentDirectory(), possiblePath),
                        Path = possiblePath
                    };
            
            return new FileImportResolution() {
                Success = false
            };
        }
    }
}
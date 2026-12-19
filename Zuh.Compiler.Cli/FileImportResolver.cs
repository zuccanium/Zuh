using Zuh.Compiler.Semantics;

namespace Zuh.Compiler.Cli {
    public class FileImportResolver : IImportResolver {
        // TODO: make work
        public IImportResolution ResolveImport(string sourceId, string module) {
            return new FileImportResolution() {
                Success = false
            };
        }
    }
}
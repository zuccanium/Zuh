using System.Collections.Concurrent;
using OmniSharp.Extensions.LanguageServer.Protocol;
using Zuh.Compiler.Ast;
using Zuh.Compiler.Parsing;

namespace Zuh.Server {
    public class DocumentStore {
        public struct CachedDocument {
            public required string Text { get; init; }
            public required ZuhFile Parsed { get; init; }
        }
        
        private ConcurrentDictionary<string, CachedDocument> documents { get; } = [];

        public CachedDocument Update(string path, string text) {
            var parsed = ZuhParser.ParseOrThrow(text);
            
            return documents[path] = new CachedDocument() {
                Text = text,
                Parsed = parsed
            };
        }

        public CachedDocument GetDocument(string path) {
            if (documents.TryGetValue(path, out var cachedDocument))
                return cachedDocument;

            var text = File.ReadAllText(path);
            
            return Update(path, text);
        }
    }
}
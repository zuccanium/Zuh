namespace Zuh.Compiler.Ast {
    public record struct SourceSpan {
        public required int StartIndex { get; init; }
        public required int StartLine { get; init; }
        public required int StartChar { get; init; }
        public required int EndIndex { get; init; }
        public required int EndLine { get; init; }
        public required int EndChar { get; init; }
        
        public int Length => EndChar - StartChar;

        public static SourceSpan Zero => new SourceSpan() {
            StartIndex = 0,
            StartLine = 0,
            StartChar = 0,
            EndIndex = 0,
            EndLine = 0,
            EndChar = 0
        };

        /// <summary>
        /// creates a new <see cref="SourceSpan"/> that spans the length between and including both.
        /// </summary>
        public static SourceSpan operator -(SourceSpan a, SourceSpan b) {
            var (startIndex, startLine, startChar) = a.StartIndex < b.StartIndex
                ? (a.StartIndex, a.StartLine, a.StartChar)
                : (b.StartIndex, b.StartLine, b.StartChar);
            
            var (endIndex, endLine, endChar) = a.EndIndex > b.EndIndex
                ? (a.EndIndex, a.EndLine, a.EndChar)
                : (b.EndIndex, b.EndLine, b.EndChar);

            return new() {
                StartIndex = startIndex,
                StartLine = startLine,
                StartChar = startChar,
                EndIndex = endIndex,
                EndLine = endLine,
                EndChar = endChar
            };
        }
    }
}
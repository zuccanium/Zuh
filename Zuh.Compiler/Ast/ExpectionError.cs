using System.Collections.Immutable;
using System.Text;
using Pidgin;

namespace Zuh.Compiler.Ast {
    // supposed to be agnostic to pidgin's system
    public record ExpectionError {
        public required string Unexpected { get; init; }
        public required ImmutableArray<string> Expected { get; init; }

        
        public static ExpectionError FromParseError(ParseError<char> parseError) {
            var unexpected
                = parseError.EOF
                    ? nameof(parseError.EOF)

                : parseError.Unexpected is { HasValue: true, Value: { } unexpectedValue }
                    ? unexpectedValue.ToString()

                : "?";

            var expectedList = new List<string>();
            
            foreach (var expected in parseError.Expected) {
                if (expected.IsEof)
                    expectedList.Add(nameof(parseError.EOF));

                else if (expected.Tokens.IsDefault)
                    expectedList.Add("null???");
                
                else
                    expectedList.Add($"\"{string.Join("", expected.Tokens)}\"");
            }

            return new ExpectionError() {
                Unexpected = unexpected,
                Expected = [.. expectedList]
            };
        }
        
        public override string ToString() {
            var builder = new StringBuilder();

            builder.Append("unexpected ");
            builder.Append(Unexpected);
            builder.Append("; expected ");

            // im so clean with it
            builder.Append(
                Expected.Length > 0
                    ? Expected[0]
                    : "nothing???"
            );

            if (Expected.Length > 2) {
                for (var i = 1; i < Expected.Length - 1; i++) {
                    builder.Append(", ");
                    builder.Append(Expected[i]);
                }
                
                builder.Append(", ");
            }

            if (Expected.Length > 1) {
                builder.Append("or ");
                builder.Append(Expected[^1]);
            }

            return builder.ToString();
        }
    }
}
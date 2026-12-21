using Zuh.Compiler.Ast;
using static Zuh.Compiler.Tests.Infrastructure.SpanMarker;

namespace Zuh.Compiler.Tests.Infrastructure {
    public class SpanMarkerTests {
        [Fact]
        public void SpanMarker_BasicThing_Works() {
            var outerExpected = new SpanMarker() {
                Value = "yo hi",
                SourceSpan = new SourceSpan() {
                    StartIndex = 0,
                    StartLine = 0,
                    StartChar = 0,
                    EndIndex = 5,
                    EndLine = 0,
                    EndChar = 5
                }
            };

            var innerExpected = new SpanMarker() {
                Value = "hi",
                SourceSpan = new SourceSpan() {
                    StartIndex = 3,
                    StartLine = 0,
                    StartChar = 3,
                    EndIndex = 5,
                    EndLine = 0,
                    EndChar = 5
                }
            };
            
            Resolve(Mark(out var outer, $"yo {Mark(out var inner, "hi")}"));
            
            Assert.Equivalent(outerExpected, outer);
            Assert.Equivalent(innerExpected, inner);
        }
    }
}
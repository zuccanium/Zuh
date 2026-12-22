using System.Runtime.CompilerServices;
using System.Text;
using Zuh.Compiler.Ast;
using Zuh.Compiler.Tests.Infrastructure.Extensions;

namespace Zuh.Compiler.Tests.Infrastructure {
    /// <summary>
    /// utility class for creating strings of zuh code with markers for each section.
    /// </summary>
    public class SpanMarker {
        public abstract class Node {
            public abstract List<Node> Children { get; }
        }

        public class StringNode : Node {
            public override List<Node> Children
                => [];

            public required string Value { get; set; }
        }
        
        public class MappingNode : Node {
            public override List<Node> Children { get; } = [];
            public required SpanMarker SpanMarker { get; set; }
        }
        
        [InterpolatedStringHandler]
        public class SpanMarkingInterpolatedStringHandler {
            public MappingNode MappingNode { get; init; } = new() {
                SpanMarker = new SpanMarker()
            };
            
            public SpanMarkingInterpolatedStringHandler(int literalLength, int formattedCount) { }

            public void AppendLiteral(string literal)
                => AppendFormatted(new StringNode() {
                    Value = literal
                });

            public void AppendFormatted<T>(T formatted) {
                if(formatted is Node formattedNode)
                    AppendFormatted(formattedNode);

                else
                    AppendLiteral(formatted?.ToString() ?? "");
            }

            public void AppendFormatted(Node node)
                => MappingNode.Children.Add(node);

            public void AppendFormatted<T>(IEnumerableExtensions.MarkedAsJoined<T> joined) {
                if(!joined.Enumerable.Any())
                    return;
                    
                foreach(var member in joined.Enumerable) {
                    AppendFormatted(member);
                    
                    AppendFormatted(new StringNode() {
                        Value = joined.Joiner
                    });
                }
                
                if(!joined.IncludeEnd)
                    MappingNode.Children.RemoveAt(MappingNode.Children.Count - 1);
            }
        }
        
        public SourceSpan SourceSpan { get; set; }
        public string Value { get; set; } = null!;

        public static MappingNode Mark(out SpanMarker spanMarker, SpanMarkingInterpolatedStringHandler formatted) {
            spanMarker = formatted.MappingNode.SpanMarker;

            return formatted.MappingNode;
        }
        
        public static MappingNode Mark(out SpanMarker spanMarker, string literal) {
            var mappingNode = new MappingNode() {
                Children = {
                    new StringNode() {
                        Value = literal
                    }
                },
                SpanMarker = spanMarker = new SpanMarker()
            };

            return mappingNode;
        }

        public static void Resolve(MappingNode node) {
            StringBuilder recur(MappingNode current, ref int index, ref int lineCount, ref int charCount) {
                var builder = new StringBuilder();

                var startIndex = index;
                var startLine = lineCount;
                var startChar = charCount;
                    
                foreach(var child in current.Children) {
                    if (child is StringNode stringChild) {
                        builder.Append(stringChild.Value);

                        index += stringChild.Value.Length;

                        foreach (var character in stringChild.Value) {
                            charCount++;

                            if (character != '\n')
                                continue;
                            
                            charCount = 0;
                            lineCount++;
                        }
                    }

                    else if (child is MappingNode mappingChild) {
                        var subBuilder = recur(
                            mappingChild,
                            ref index,
                            ref lineCount,
                            ref charCount
                        );
                        
                        builder.Append(subBuilder);
                    }
                }

                current.SpanMarker.Value = builder.ToString();
                current.SpanMarker.SourceSpan = new SourceSpan() {
                    StartIndex = startIndex,
                    StartLine = startLine,
                    StartChar = startChar,
                    EndIndex = index,
                    EndLine = lineCount,
                    EndChar = charCount
                };

                return builder;
            }

            var index = 0;
            var lineCount = 0;
            var charCount = 0;
                
            recur(node, ref index, ref lineCount, ref charCount);
        }
    }
}
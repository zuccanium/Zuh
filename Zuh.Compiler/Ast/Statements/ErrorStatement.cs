namespace Zuh.Compiler.Ast {
    public record ErrorStatement : Statement, IErrorNode {
        public required ExpectionError Error { get; init; }

        public override IEnumerator<IZuhNode> GetChildrenEnumerator() {
            yield break;
        }
    }
}
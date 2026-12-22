using Pidgin;

namespace Zuh.Compiler.Ast {
    public interface IErrorNode : IZuhNode {
        public ExpectionError Error { get; init; }
    }
}
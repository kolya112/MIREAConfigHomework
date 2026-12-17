using Antlr4.Runtime;

namespace MIREAConfigHomework
{
    internal class ConfigErrorListener : BaseErrorListener, IAntlrErrorListener<int>
    {
        public override void SyntaxError(TextWriter output, IRecognizer recognizer, IToken offendingSymbol,
            int line, int charPositionInLine, string msg, RecognitionException e)
        {
            throw new ConfigException(line, charPositionInLine, $"Ошибка синтаксиса: {msg}");
        }

        public void SyntaxError(TextWriter output, IRecognizer recognizer, int offendingSymbol,
            int line, int charPositionInLine, string msg, RecognitionException e)
        {
            throw new ConfigException(line, charPositionInLine, $"Ошибка лексики: {msg}");
        }
    }
}

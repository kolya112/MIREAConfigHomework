using Antlr4.Runtime;

namespace MIREAConfigHomework
{
    internal class ConfigException : Exception
    {
        internal ConfigException(int line, int column, string message)
            : base($"Строка {line}, столбец {column + 1}: {message}")
        {
        }

        internal ConfigException(IToken token, string message)
            : this(token.Line, token.Column, message)
        {
        }
    }
}

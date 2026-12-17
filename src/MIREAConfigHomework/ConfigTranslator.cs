using Antlr4.Runtime;
using MIREAConfigHomework.Grammar;
using YamlDotNet.RepresentationModel;

namespace MIREAConfigHomework
{
    internal class ConfigTranslator
    {
        internal static string ConvertToYaml(string source)
        {
            var errors = new ConfigErrorListener();
            var lexer = new ConfigurationLexer(new AntlrInputStream(source.TrimStart('\uFEFF')));
            lexer.RemoveErrorListeners();
            lexer.AddErrorListener(errors);

            var parser = new ConfigurationParser(new CommonTokenStream(lexer));
            parser.RemoveErrorListeners();
            parser.AddErrorListener(errors);

            var visitor = new ConfigVisitor();
            YamlNode root = visitor.VisitDocument(parser.document());

            using var output = new StringWriter();
            var yaml = new YamlStream(new YamlDocument(root));
            yaml.Save(output, assignAnchors: false);
            return output.ToString();
        }
    }
}

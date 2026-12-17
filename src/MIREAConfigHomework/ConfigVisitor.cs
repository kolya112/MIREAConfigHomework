using System.Globalization;
using System.Numerics;
using Antlr4.Runtime;
using MIREAConfigHomework.Grammar;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace MIREAConfigHomework
{
    internal class ConfigVisitor : ConfigurationBaseVisitor<YamlNode>
    {
        private static readonly HashSet<string> YamlKeywords = new(StringComparer.Ordinal)
        {
            "true", "false", "null", "yes", "no", "on", "off", "y", "n"
        };

        private readonly Dictionary<string, YamlNode> constants = new(StringComparer.Ordinal);

        public override YamlNode VisitDocument(ConfigurationParser.DocumentContext context)
        {
            foreach (ConfigurationParser.DeclarationContext declaration in context.declaration())
                RegisterConstant(declaration);

            return Visit(context.value());
        }

        public override YamlNode VisitIntegerValue(ConfigurationParser.IntegerValueContext context)
        {
            BigInteger number = BigInteger.Parse(context.NUMBER().GetText(), CultureInfo.InvariantCulture);
            return new YamlScalarNode(number.ToString(CultureInfo.InvariantCulture)) { Style = ScalarStyle.Plain };
        }

        public override YamlNode VisitArrayValue(ConfigurationParser.ArrayValueContext context)
        {
            var array = new YamlSequenceNode();
            foreach (ConfigurationParser.ValueContext value in context.array().value())
                array.Add(Visit(value));

            return array;
        }

        public override YamlNode VisitDictionaryValue(ConfigurationParser.DictionaryValueContext context)
        {
            var dictionary = new YamlMappingNode();
            foreach (ConfigurationParser.EntryContext entry in context.dictionary().entry())
            {
                IToken token = entry.NAME().Symbol;
                YamlScalarNode key = CreateKey(token.Text);
                if (dictionary.Children.ContainsKey(key))
                    throw new ConfigException(token, $"Ключ «{token.Text}» уже есть в словаре");

                dictionary.Add(key, Visit(entry.value()));
            }

            return dictionary;
        }

        public override YamlNode VisitConstantValue(ConfigurationParser.ConstantValueContext context)
        {
            IToken token = context.NAME().Symbol;
            if (!constants.TryGetValue(token.Text, out YamlNode? value))
                throw new ConfigException(token, $"Константа «{token.Text}» не объявлена");

            return value;
        }

        private void RegisterConstant(ConfigurationParser.DeclarationContext context)
        {
            IToken token = context.NAME().Symbol;
            if (constants.ContainsKey(token.Text))
                throw new ConfigException(token, $"Константа «{token.Text}» уже объявлена");

            constants.Add(token.Text, Visit(context.value()));
        }

        private static YamlScalarNode CreateKey(string name)
        {
            var key = new YamlScalarNode(name);
            if (YamlKeywords.Contains(name))
                key.Style = ScalarStyle.SingleQuoted;

            return key;
        }
    }
}

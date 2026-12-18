using YamlDotNet.RepresentationModel;

namespace MIREAConfigHomework.Tests
{
    public class TranslationTests
    {
        [Theory]
        [InlineData("0", "0")]
        [InlineData("-0", "0")]
        [InlineData("+0", "0")]
        [InlineData("42", "42")]
        [InlineData("-128", "-128")]
        [InlineData("+75", "75")]
        [InlineData("123456789012345678901234567890", "123456789012345678901234567890")]
        public void ConvertsInteger(string source, string expected)
        {
            var root = Assert.IsType<YamlScalarNode>(ReadYaml(source));

            Assert.Equal(expected, root.Value);
        }

        [Fact]
        public void ConvertsNestedArraysAndDictionaries()
        {
            var root = Assert.IsType<YamlMappingNode>(ReadYaml("[items => {+1, [value => {-2, 0}], {}, []}]"));
            var items = Assert.IsType<YamlSequenceNode>(root.Children[new YamlScalarNode("items")]);
            var inner = Assert.IsType<YamlMappingNode>(items.Children[1]);
            var values = Assert.IsType<YamlSequenceNode>(inner.Children[new YamlScalarNode("value")]);

            Assert.Equal("1", Assert.IsType<YamlScalarNode>(items.Children[0]).Value);
            Assert.Equal(new[] { "-2", "0" }, values.Children.Cast<YamlScalarNode>().Select(node => node.Value));
            Assert.Empty(Assert.IsType<YamlSequenceNode>(items.Children[2]).Children);
            Assert.Empty(Assert.IsType<YamlMappingNode>(items.Children[3]).Children);
        }

        [Fact]
        public void EvaluatesConstantsInDeclarationOrder()
        {
            const string source = """
                NB. Константы не попадают в вывод.
                rate := -5;
                items := {!(rate), 9};
                config := [items => !(items)];
                {!(config), !(items), !(rate)} NB. Комментарий в конце.
                """;
            YamlNode root = ReadYaml(source);
            YamlNode expected = ReadYaml("{[items => {-5, 9}], {-5, 9}, -5}");

            Assert.Equal(expected, root);
        }

        [Fact]
        public void WritesYamlKeysThatLookLikeScalarsAsStrings()
        {
            string yaml = ConfigTranslator.ConvertToYaml("[true => 1, null => 2, on => 3]");

            Assert.Contains("'true': 1", yaml);
            Assert.Contains("'null': 2", yaml);
            Assert.Contains("'on': 3", yaml);
        }

        [Theory]
        [InlineData("", "Ошибка синтаксиса")]
        [InlineData("NB. Только комментарий", "Ошибка синтаксиса")]
        [InlineData("01", "Ошибка синтаксиса")]
        [InlineData("1 2", "Ошибка синтаксиса")]
        [InlineData("{1 2}", "Ошибка синтаксиса")]
        [InlineData("{1,}", "Ошибка синтаксиса")]
        [InlineData("[a => 1", "Ошибка синтаксиса")]
        [InlineData("a := 1 !(a)", "Ошибка синтаксиса")]
        [InlineData("a := 1;", "Ошибка синтаксиса")]
        [InlineData("[A => 1]", "Ошибка лексики")]
        [InlineData("[a1 => 1]", "Ошибка синтаксиса")]
        [InlineData("1.2", "Ошибка лексики")]
        [InlineData("1 @", "Ошибка лексики")]
        [InlineData("!(missing)", "не объявлена")]
        [InlineData("a := !(b); b := 1; !(a)", "не объявлена")]
        [InlineData("a := 1; a := 2; !(a)", "уже объявлена")]
        [InlineData("[a => 1, a => 2]", "уже есть в словаре")]
        public void ReportsErrorsWithoutWritingYaml(string source, string expected)
        {
            using var input = new StringReader(source);
            using var output = new StringWriter();
            using var errors = new StringWriter();

            int result = Program.Run(input, output, errors);

            Assert.Equal(1, result);
            Assert.Empty(output.ToString());
            Assert.Contains("Строка 1, столбец ", errors.ToString());
            Assert.Contains(expected, errors.ToString());
        }

        [Fact]
        public void ReportsPositionAfterComment()
        {
            ConfigException error = Assert.Throws<ConfigException>(() => ReadYaml("NB. Строка\r\n  @"));

            Assert.Contains("Строка 2, столбец 3", error.Message);
        }

        private static YamlNode ReadYaml(string source)
        {
            using var input = new StringReader(ConfigTranslator.ConvertToYaml(source));
            var yaml = new YamlStream();
            yaml.Load(input);
            return Assert.Single(yaml.Documents).RootNode;
        }
    }
}

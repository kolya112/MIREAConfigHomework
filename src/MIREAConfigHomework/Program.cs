using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("MIREAConfigHomework.Tests")]

namespace MIREAConfigHomework
{
    internal class Program
    {
        private static int Main()
        {
            return Run(Console.In, Console.Out, Console.Error);
        }

        internal static int Run(TextReader input, TextWriter output, TextWriter errors)
        {
            try
            {
                output.Write(ConfigTranslator.ConvertToYaml(input.ReadToEnd()));
                return 0;
            }
            catch (ConfigException ex)
            {
                errors.WriteLine(ex.Message);
                return 1;
            }
        }
    }
}

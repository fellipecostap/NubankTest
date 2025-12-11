using NubankTest.Input;
using NubankTest.Services;
using System.Text.Json;

namespace CapitalGains;

class Program
{
    static void Main()
    {
        var calculator = new CapitalGainsCalculator();
        bool isFirstLine = true;

        while (true)
        {
            if (isFirstLine && Console.IsInputRedirected == false)
            {
                Console.WriteLine();
            }

            var line = Console.ReadLine();
            isFirstLine = false;

            if (line == null || string.IsNullOrWhiteSpace(line))
            {
                break;
            }

            try
            {
                var operations = InputParser.ParseLine(line);

                if (operations.Count == 0)
                {
                    Console.WriteLine("[]");
                    continue;
                }

                var taxResults = calculator.CalculateTaxes(operations);

                var output = JsonSerializer.Serialize(taxResults, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });

                Console.WriteLine(output);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Erro ao processar linha: {ex.Message}");
                Console.WriteLine("[]");
            }
        }
    }
}
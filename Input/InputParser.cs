using NubankTest.Models;
using System.Text.Json;

namespace NubankTest.Input;

public static class InputParser
{
    public static List<Operation> ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return new List<Operation>();

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var operations = JsonSerializer.Deserialize<List<Operation>>(line, options);
            return operations ?? new List<Operation>();
        }
        catch (JsonException)
        {
            Console.Error.WriteLine("Error parsing JSON line");
            return new List<Operation>();
        }
    }
}
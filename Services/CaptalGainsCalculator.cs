using NubankTest.Calculators;
using NubankTest.Models;

namespace NubankTest.Services;

public class CapitalGainsCalculator
{
    private readonly WeightedAverageCalculator _calculator;

    public CapitalGainsCalculator()
    {
        _calculator = new WeightedAverageCalculator();
    }

    public List<TaxResult> CalculateTaxes(List<Operation> operations)
    {
        _calculator.Reset();
        var results = new List<TaxResult>();

        foreach (var operation in operations)
        {
            if (operation.OperationType.ToLower() == "buy")
            {
                _calculator.ProcessBuy(operation.UnitCost, operation.Quantity);
                results.Add(new TaxResult { Tax = 0 });
            }
            else if (operation.OperationType.ToLower() == "sell")
            {
                decimal totalOperationValue = operation.UnitCost * operation.Quantity;
                (decimal tax, decimal _) = _calculator.ProcessSell(
                    operation.UnitCost,
                    operation.Quantity,
                    totalOperationValue
                );
                results.Add(new TaxResult { Tax = tax });
            }
        }

        return results;
    }
}
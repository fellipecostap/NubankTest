namespace NubankTest.Calculators;

public class WeightedAverageCalculator
{
    private decimal _weightedAveragePrice;
    private int _currentStockQuantity;
    private decimal _accumulatedLoss;

    public WeightedAverageCalculator()
    {
        _weightedAveragePrice = 0;
        _currentStockQuantity = 0;
        _accumulatedLoss = 0;
    }

    public void ProcessBuy(decimal unitCost, int quantity)
    {
        var totalValue = _currentStockQuantity * _weightedAveragePrice + quantity * unitCost;
        _currentStockQuantity += quantity;

        if (_currentStockQuantity > 0)
        {
            _weightedAveragePrice = Math.Round(totalValue / _currentStockQuantity, 2);
        }
        else
        {
            _weightedAveragePrice = 0;
        }
    }

    public (decimal tax, decimal newLoss) ProcessSell(decimal unitCost, int quantity, decimal totalOperationValue)
    {
        if (totalOperationValue <= 20000)
        {
            // For small operations, calculate loss but don't pay tax
            var profitOrLoss = (unitCost - _weightedAveragePrice) * quantity;

            if (profitOrLoss < 0)
            {
                _accumulatedLoss += Math.Abs(profitOrLoss);
            }

            _currentStockQuantity -= quantity;
            return (0, _accumulatedLoss);
        }

        var profit = (unitCost - _weightedAveragePrice) * quantity;

        if (profit <= 0)
        {
            // It's a loss
            _accumulatedLoss += Math.Abs(profit);
            _currentStockQuantity -= quantity;
            return (0, _accumulatedLoss);
        }

        // It's a profit, but we need to deduct accumulated losses
        decimal taxableProfit = profit;

        if (_accumulatedLoss > 0)
        {
            if (_accumulatedLoss >= profit)
            {
                _accumulatedLoss -= profit;
                taxableProfit = 0;
            }
            else
            {
                taxableProfit = profit - _accumulatedLoss;
                _accumulatedLoss = 0;
            }
        }

        _currentStockQuantity -= quantity;
        decimal tax = Math.Round(taxableProfit * 0.20m, 2);

        return (tax, _accumulatedLoss);
    }

    public void Reset()
    {
        _weightedAveragePrice = 0;
        _currentStockQuantity = 0;
        _accumulatedLoss = 0;
    }
}
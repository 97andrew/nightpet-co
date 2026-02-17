using CalculatorDay.Models;

namespace CalculatorDay.Services;

public interface IDateCalculationService
{
    DateCalculationResult Calculate(DateCalculationRequest request);
}

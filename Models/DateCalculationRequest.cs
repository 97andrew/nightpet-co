namespace CalculatorDay.Models;

public class DateCalculationRequest
{
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public List<DateTime> SpecialDates { get; set; } = [];
}

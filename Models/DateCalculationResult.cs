namespace CalculatorDay.Models;

public class DateCalculationResult
{
    public int Years { get; set; }

    public int Months { get; set; }

    public int Days { get; set; }

    public int Hours { get; set; }

    public int TotalDays { get; set; }

    public int TotalHours { get; set; }

    public int TotalDaysExcludingSpecialDates { get; set; }
}

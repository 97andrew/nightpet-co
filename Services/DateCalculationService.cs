using CalculatorDay.Models;

namespace CalculatorDay.Services;

public class DateCalculationService : IDateCalculationService
{
    public DateCalculationResult Calculate(DateCalculationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var startDate = NormalizeToLocal(request.StartDate);
        var endDate = NormalizeToLocal(request.EndDate);

        ValidateDateRange(startDate, endDate);

        var detailedDifference = CalculateDetailedDifference(startDate, endDate);
        var totalDays = CalculateTotalDays(startDate, endDate);
        var totalHours = CalculateTotalHours(startDate, endDate);
        var totalDaysExcludingSpecialDates = CalculateTotalDaysExcludingSpecialDates(
            startDate,
            endDate,
            totalDays,
            request.SpecialDates);

        return new DateCalculationResult
        {
            Years = detailedDifference.Years,
            Months = detailedDifference.Months,
            Days = detailedDifference.Days,
            Hours = detailedDifference.Hours,
            TotalDays = totalDays,
            TotalHours = totalHours,
            TotalDaysExcludingSpecialDates = totalDaysExcludingSpecialDates
        };
    }

    private static void ValidateDateRange(DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
        {
            throw new ArgumentException("A data final deve ser maior que a data inicial.");
        }
    }

    private static (int Years, int Months, int Days, int Hours) CalculateDetailedDifference(
        DateTime startDate,
        DateTime endDate)
    {
        var referenceDate = startDate;

        var years = CalculateYears(ref referenceDate, endDate);
        var months = CalculateMonths(ref referenceDate, endDate);
        var days = CalculateDays(ref referenceDate, endDate);
        var hours = (int)Math.Floor((endDate - referenceDate).TotalHours);

        return (years, months, days, hours);
    }

    private static int CalculateYears(ref DateTime referenceDate, DateTime endDate)
    {
        var years = 0;

        while (referenceDate.AddYears(1) <= endDate)
        {
            referenceDate = referenceDate.AddYears(1);
            years++;
        }

        return years;
    }

    private static int CalculateMonths(ref DateTime referenceDate, DateTime endDate)
    {
        var months = 0;

        while (referenceDate.AddMonths(1) <= endDate)
        {
            referenceDate = referenceDate.AddMonths(1);
            months++;
        }

        return months;
    }

    private static int CalculateDays(ref DateTime referenceDate, DateTime endDate)
    {
        var days = 0;

        while (referenceDate.AddDays(1) <= endDate)
        {
            referenceDate = referenceDate.AddDays(1);
            days++;
        }

        return days;
    }

    private static int CalculateTotalDays(DateTime startDate, DateTime endDate)
    {
        return (endDate.Date - startDate.Date).Days;
    }

    private static int CalculateTotalHours(DateTime startDate, DateTime endDate)
    {
        return (int)Math.Floor((endDate - startDate).TotalHours);
    }

    private static int CalculateTotalDaysExcludingSpecialDates(
        DateTime startDate,
        DateTime endDate,
        int totalDays,
        IReadOnlyCollection<DateTime> specialDates)
    {
        if (totalDays == 0 || specialDates.Count == 0)
        {
            return totalDays;
        }

        var startDateOnly = startDate.Date;
        var endDateOnly = endDate.Date;

        var uniqueSpecialDatesInRange = specialDates
            .Select(NormalizeToLocal)
            .Select(date => date.Date)
            .Where(date => date >= startDateOnly && date < endDateOnly)
            .Distinct()
            .Count();

        return Math.Max(0, totalDays - uniqueSpecialDatesInRange);
    }

    private static DateTime NormalizeToLocal(DateTime date)
    {
        return date.Kind switch
        {
            DateTimeKind.Utc => date.ToLocalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(date, DateTimeKind.Local),
            _ => date
        };
    }
}

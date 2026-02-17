using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CalculatorDay.Models;
using CalculatorDay.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CalculatorDay.Pages;

public class IndexModel : PageModel
{
    private static readonly string[] SupportedSpecialDateFormats =
    [
        "yyyy-MM-dd",
        "yyyy-MM-ddTHH:mm",
        "dd/MM/yyyy",
        "dd/MM/yyyy HH:mm"
    ];

    private readonly IDateCalculationService dateCalculationService;

    public IndexModel(IDateCalculationService dateCalculationService)
    {
        this.dateCalculationService = dateCalculationService;
    }

    [BindProperty]
    public DateCalculationInput Input { get; set; } = new();

    [BindProperty]
    public string? SpecialDatesRaw { get; set; }

    public DateCalculationResult? Result { get; private set; }

    public void OnGet()
    {
        var now = DateTime.Now;

        Input.StartDate = now;
        Input.EndDate = now.AddDays(1);
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!TryParseSpecialDates(SpecialDatesRaw, out var specialDates, out var errorMessage))
        {
            ModelState.AddModelError(nameof(SpecialDatesRaw), errorMessage!);
            return Page();
        }

        var request = new DateCalculationRequest
        {
            StartDate = Input.StartDate,
            EndDate = Input.EndDate,
            SpecialDates = specialDates
        };

        try
        {
            Result = dateCalculationService.Calculate(request);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }

        return Page();
    }

    private static bool TryParseSpecialDates(
        string? rawSpecialDates,
        out List<DateTime> specialDates,
        out string? errorMessage)
    {
        specialDates = [];
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(rawSpecialDates))
        {
            return true;
        }

        var lines = rawSpecialDates
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var line in lines)
        {
            if (!TryParseSpecialDate(line, out var specialDate))
            {
                errorMessage =
                    $"Data especial invalida: \"{line}\". Use formatos como 2026-02-17 ou 2026-02-17T08:30.";
                return false;
            }

            specialDates.Add(specialDate);
        }

        return true;
    }

    private static bool TryParseSpecialDate(string value, out DateTime date)
    {
        return DateTime.TryParseExact(
                   value,
                   SupportedSpecialDateFormats,
                   CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeLocal,
                   out date)
               || DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out date);
    }

    public class DateCalculationInput
    {
        [Required(ErrorMessage = "Informe a data inicial.")]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Informe a data final.")]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }
    }
}

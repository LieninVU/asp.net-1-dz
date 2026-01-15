using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace asp.net.Pages;

public class DiscountCalculatorModel : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public CalculationResult? CalculatedResult { get; set; }
    
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        // Server-side validation
        bool isValid = true;
        
        if (Input.Price <= 0)
        {
            ModelState.AddModelError(nameof(Input.Price), "Цена должна быть больше 0.");
            isValid = false;
        }
        
        if (Input.DiscountPercentage < 0 || Input.DiscountPercentage > 100)
        {
            ModelState.AddModelError(nameof(Input.DiscountPercentage), "Процент скидки должен быть от 0 до 100.");
            isValid = false;
        }

        if (!isValid)
        {
            return Page();
        }

        try
        {
            // Calculate discount
            decimal discountAmount = Input.Price * (Input.DiscountPercentage / 100);
            decimal finalPrice = Input.Price - discountAmount;

            CalculatedResult = new CalculationResult
            {
                OriginalPrice = Input.Price,
                DiscountPercentage = Input.DiscountPercentage,
                DiscountAmount = discountAmount,
                FinalPrice = finalPrice
            };
        }
        catch (Exception ex)
        {
            ErrorMessage = "Произошла ошибка при расчете: " + ex.Message;
        }

        return Page();
    }

    public class InputModel
    {
        [Required(ErrorMessage = "Цена обязательна для заполнения.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Процент скидки обязателен для заполнения.")]
        [Range(0, 100, ErrorMessage = "Процент скидки должен быть от 0 до 100.")]
        public decimal DiscountPercentage { get; set; }
    }

    public class CalculationResult
    {
        public decimal OriginalPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalPrice { get; set; }
    }
}
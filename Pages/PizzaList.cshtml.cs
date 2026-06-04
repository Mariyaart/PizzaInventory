using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PizzaInventory.Pages
{
    public class PizzaListModel : PageModel
    {
        public static List<string> Pizzas = new()
        {
            "Маргарита",
            "Пепероні",
            "Гавайська"
        };

        [BindProperty]
        public string NewPizza { get; set; } = "";

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrWhiteSpace(NewPizza))
            {
                Pizzas.Add(NewPizza);
            }

            return RedirectToPage();
        }
    }
}
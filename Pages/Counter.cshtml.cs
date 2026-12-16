using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class CounterModel : PageModel
{
    [BindProperty]
    public int Count { get; set; }

    public void OnPostIncrement()
    {
        Count++;
    }
}
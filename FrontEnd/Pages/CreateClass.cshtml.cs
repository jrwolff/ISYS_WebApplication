using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class CreateClassModel : PageModel
    {
        [BindProperty] public CLASS ClassObj { get; set; } = new CLASS();
        public async Task<IActionResult> OnPostAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var json = JsonSerializer.Serialize(ClassObj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PostAsync("api/CLASS", content);
                return RedirectToPage("./Class");
            }
        }
    }
}
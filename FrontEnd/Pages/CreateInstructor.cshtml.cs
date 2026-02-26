using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class CreateInstructorModel : PageModel
    {
        [BindProperty] public Instructor Teacher { get; set; } = new Instructor();
        public async Task<IActionResult> OnPostAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var json = JsonSerializer.Serialize(Teacher);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PostAsync("api/INSTRUCTOR", content);
                return RedirectToPage("./Instructor");
            }
        }
    }
}

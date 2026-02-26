using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class CreateStudentModel : PageModel
    {
        [BindProperty] public STUDENT Student { get; set; } = new STUDENT();
        public async Task<IActionResult> OnPostAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var json = JsonSerializer.Serialize(Student);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PostAsync("api/STUDENT", content);
                return RedirectToPage("./Student");
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class UpdateInstructorModel : PageModel
    {
        [BindProperty] public Instructor Teacher { get; set; } = new Instructor();
        public async Task OnGetAsync(int id)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var res = await client.GetAsync($"api/INSTRUCTOR/{id}");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    Teacher = JsonSerializer.Deserialize<Instructor>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var json = JsonSerializer.Serialize(Teacher);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PutAsync($"api/INSTRUCTOR/{Teacher.INST_ID}", content);
                return RedirectToPage("./Instructor");
            }
        }
    }
}

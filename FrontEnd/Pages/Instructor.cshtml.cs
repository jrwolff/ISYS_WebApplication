using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class InstructorModel : PageModel
    {
        public List<Instructor> Instructors { get; set; } = new List<Instructor>();
        public async Task OnGetAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var res = await client.GetAsync("api/INSTRUCTOR");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    var opt = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    Instructors = JsonSerializer.Deserialize<List<Instructor>>(json, opt) ?? new List<Instructor>();
                }
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class UpdateStudentModel : PageModel
    {
        [BindProperty] public STUDENT Student { get; set; } = new STUDENT();
        public async Task OnGetAsync(int id)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var res = await client.GetAsync($"api/STUDENT/{id}");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    Student = JsonSerializer.Deserialize<STUDENT>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var json = JsonSerializer.Serialize(Student);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PutAsync($"api/STUDENT/{Student.Student_ID}", content);
                return RedirectToPage("./Student");
            }
        }
    }
}

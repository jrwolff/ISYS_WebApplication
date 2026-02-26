using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class UpdateClassModel : PageModel
    {
        [BindProperty] public CLASS ClassObj { get; set; } = new CLASS();
        public async Task OnGetAsync(string id)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var res = await client.GetAsync($"api/CLASS/{id}");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    ClassObj = JsonSerializer.Deserialize<CLASS>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var json = JsonSerializer.Serialize(ClassObj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PutAsync($"api/CLASS/{ClassObj.CLASS_ID}", content);
                return RedirectToPage("./Class");
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
namespace FrontEnd.Pages
{
    public class ClassModel : PageModel
    {
        public List<CLASS> ClassList { get; set; } = new List<CLASS>();
        public async Task OnGetAsync()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5197/");
                var res = await client.GetAsync("api/CLASS");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    ClassList = JsonSerializer.Deserialize<List<CLASS>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CLASS>();
                }
            }
        }
    }
}
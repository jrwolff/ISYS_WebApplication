using Microsoft.AspNetCore.Mvc.RazorPages;

using System.Text.Json;

namespace FrontEnd.Pages
{

    public class StudentModel : PageModel
    {

        public List<STUDENT> StudentList { get; set; } = new List<STUDENT>();

        public async Task OnGetAsync()
        {

            using (var client = new HttpClient())
            {

                client.BaseAddress = new Uri("http://localhost:5197/");

                var res = await client.GetAsync("api/STUDENT");

                if (res.IsSuccessStatusCode)
                {

                    var json = await res.Content.ReadAsStringAsync();

                    StudentList = JsonSerializer.Deserialize<List<STUDENT>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<STUDENT>();

                }

            }

        }

    }

}
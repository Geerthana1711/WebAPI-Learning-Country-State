using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using World.Web.DTO;

namespace World.Web.Pages
{
    public class CountryModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CountryModel(IHttpClientFactory httpClientFactory)
        {
            this._httpClientFactory = httpClientFactory;
        }
        public List<CountryDTO> Countries { get; set; }
        public async Task OnGet()
        {
            var httpClient = _httpClientFactory.CreateClient("WorldAPI");
            Countries = await httpClient.GetFromJsonAsync<List<CountryDTO>>("api/Country");
        }
    }
}

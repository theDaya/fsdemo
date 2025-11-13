using FreeStyler.Components.Models;

namespace FreeStyler.Services
{
    public class StyleService
    {

        private readonly HttpClient _http;

        public StyleService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Style>> GetStylesAsync()
        {
            var styles = await _http.GetFromJsonAsync<List<Style>>("data/styles.json");
            return styles ?? new List<Style>();
        }
        public async Task<PagedResult<Style>> GetStylesPagedAsync(int pageNumber, int pageSize)
        {
            // Load the JSON file once per request
            var styles = await _http.GetFromJsonAsync<List<Style>>("data/styles.json")
                         ?? new List<Style>();

            var totalCount = styles.Count;

            var items = styles
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Style>
            {
                Items = items,
                TotalCount = totalCount
            };
        }

    }
}

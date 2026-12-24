using MudBlazor;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SpotsToTry.Services
{
    public class CategoryService(HttpClient httpClient, string projectUrl, string publishableKey)
    {

        private readonly List<string> _categories = ["Restaurants", "Bars", "Outdoor Activities", "Coffee Shops", "Nightlife", "Quick Bites"];

        public IReadOnlyList<string> Categories => _categories;

        /// <summary>
        /// this is for adding a categories table in the database
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        private string _accessToken;

        public event Action Changed;

        public record CategoryRow(string Name);

        public async Task LoadCategoriesAsync(string accessToken) 
        {
            _accessToken = accessToken;

            using var request = CreateRequest(HttpMethod.Get, accessToken);
            using var response = await httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var categories = await response.Content.ReadFromJsonAsync<List<CategoryRow>>() ?? [];

            if (_accessToken != accessToken)
                return;

            foreach (var category in categories) 
            {
                if (!_categories.Contains(category.Name, StringComparer.OrdinalIgnoreCase)) 
                {
                    _categories.Add(category.Name);
                }
            }

            Changed?.Invoke();
        }

        public async Task<bool> TryAddCategoryAsync(string? name) 
        {
            if (string.IsNullOrWhiteSpace(name) || _accessToken == null)
                return false;

            name = name.Trim();

            if (_categories.Contains(name, StringComparer.OrdinalIgnoreCase))
                return false;

            var token = _accessToken;

            using var request = CreateRequest(HttpMethod.Post, token);
            request.Content = JsonContent.Create(new { name });

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            if (_accessToken != token)
                return false;

            _categories.Add(name);
            Changed?.Invoke();

            return true;
        }

        public void ResetCategories()
        {
            _accessToken = null;
            _categories.Clear();
            _categories.AddRange(["Restaurants", "Bar", "Outdoor Activities", "Coffee Shops", "Nightlife"]);

            Changed?.Invoke();
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string token)
        {
            var request = new HttpRequestMessage(method, $"{projectUrl}/rest/v1/categories");

            request.Headers.Add("apikey", publishableKey);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return request;
        }


        public string GetIcon(string? category) 
        {
            switch (category?.ToLowerInvariant()) 
            {
                case "restaurants":
                    return Icons.Material.Filled.RestaurantMenu;
                case "bar":
                    return Icons.Material.Filled.LocalBar;
                case "outdoor activities":
                    return Icons.Material.Filled.Hiking;
                case "coffee shops":
                    return Icons.Material.Filled.LocalCafe;
                case "nightlife":
                    return Icons.Material.Filled.Nightlife;
                case "quick bites":
                    return Icons.Material.Filled.Fastfood;
                case "desserts":
                    return Icons.Material.Filled.Icecream;
                default:
                    return Icons.Material.Filled.Place;
            }
        }



    }
}

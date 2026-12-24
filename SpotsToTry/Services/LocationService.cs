using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SpotsToTry.Services
{
    public class LocationService(HttpClient httpClient, string projectUrl, string publishableKey)
    {
        private static readonly string[] DefaultLocations = ["Denver Metro", "Colorado Springs"];
        private readonly List<string> _locations = new List<string>(DefaultLocations);
        public IReadOnlyList<string> Locations => _locations;

        private string _accessToken;

        public event Action Changed;

        public record LocationRow(string Name);

        public async Task LoadLocationsAsync(string accessToken) 
        {
            //
            _accessToken = accessToken;

            using var request = CreateRequest(HttpMethod.Get, accessToken);
            using var response = await httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();
            
            var locations = await response.Content.ReadFromJsonAsync<List<LocationRow>>() ?? [];

            if (_accessToken != accessToken)
                return;

            foreach (var location in locations) 
            {
                if (!_locations.Contains(location.Name, StringComparer.OrdinalIgnoreCase)) 
                {
                    _locations.Add(location.Name);
                }
            }

            Changed?.Invoke();
        }

        public async Task<bool> TryAddLocationAsync(string? name)
        {
            if (string.IsNullOrWhiteSpace(name) || _accessToken == null)
                return false;

            name = name.Trim();

            if (_locations.Contains(name, StringComparer.OrdinalIgnoreCase))
                return false;

            var token = _accessToken;

            using var request = CreateRequest(HttpMethod.Post, token);
            request.Content = JsonContent.Create(new { name });

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            if (_accessToken != token)
                return false;

            _locations.Add(name);
            Changed?.Invoke();

            return true;
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string token)
        {
            var request = new HttpRequestMessage(method, $"{projectUrl}/rest/v1/locations");

            request.Headers.Add("apikey", publishableKey);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return request;
        }

        public void ResetLocations()
        {
            _accessToken = null;
            _locations.Clear();
            _locations.AddRange(DefaultLocations);
            Changed?.Invoke();
        }

    }
}

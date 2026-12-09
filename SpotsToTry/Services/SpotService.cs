using SpotsToTry.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SpotsToTry.Services
{
    public class SpotService(HttpClient http, string projectUrl, string publishableKey)
    {
        public async Task<List<Spot>> GetSpotsAsync(string accessToken)
        {
            using var request = CreateRequest(HttpMethod.Get, accessToken);
            using var response = await http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Spot>>() ?? [];
        }

        public async Task AddSpotAsync(Spot spot, string accessToken)
        {
            using var request = CreateRequest(HttpMethod.Post, accessToken);
            request.Content = JsonContent.Create(new
            {
                name = spot.Name,
                location = spot.Location
            });

            using var response = await http.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string accessToken)
        {
            var request = new HttpRequestMessage(method, $"{projectUrl}/rest/v1/spots");
            request.Headers.Add("apikey", publishableKey);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            return request;
        }
    }
}

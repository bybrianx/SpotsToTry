using SpotsToTry.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SpotsToTry.Services;

public class SpotService(HttpClient http, string projectUrl, string publishableKey)
{
    public async Task<string> SignInAsync(string email, string password)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{projectUrl}/auth/v1/token?grant_type=password");
        request.Headers.Add("apikey", publishableKey);
        request.Content = JsonContent.Create(new { email, password });

        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var session = await response.Content.ReadFromJsonAsync<JsonElement>();
        return session.GetProperty("access_token").GetString()!;
    }

    public async Task<List<Spot>> GetSpotsAsync(string accessToken)
    {
        using var request = CreateRequest(HttpMethod.Get, accessToken, "?order=id.desc");
        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<Spot>>() ?? [];
    }

    public Task<Spot> AddSpotAsync(Spot spot, string accessToken) =>
        SaveSpotAsync(HttpMethod.Post, "", spot, accessToken);

    public Task<Spot> UpdateSpotAsync(uint id, Spot spot, string accessToken) =>
        SaveSpotAsync(HttpMethod.Patch, $"?id=eq.{id}", spot, accessToken);

    private async Task<Spot> SaveSpotAsync(
        HttpMethod method, string query, Spot spot, string accessToken)
    {
        using var request = CreateRequest(method, accessToken, query);
        request.Headers.Add("Prefer", "return=representation");
        request.Content = JsonContent.Create(new
        {
            name = spot.Name,
            location = spot.Location,
            category = spot.Category,
            address = spot.Address,
            have_visited = spot.haveVisited ?? false,
            rating = spot.Rating,
            notes = spot.Notes
        });

        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var saved = await response.Content.ReadFromJsonAsync<List<Spot>>();
        if (saved is not { Count: 1 })
            throw new HttpRequestException("Supabase did not return the saved spot.");

        return saved[0];
    }

    public async Task DeleteSpotAsync(uint id, string accessToken)
    {
        using var request = CreateRequest(HttpMethod.Delete, accessToken, $"?id=eq.{id}");
        request.Headers.Add("Prefer", "return=representation");

        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var deletedSpots = await response.Content.ReadFromJsonAsync<List<Spot>>();

        if (deletedSpots == null || deletedSpots.Count != 1)
        {
            throw new HttpRequestException("Supabase did not delete the spot.");
        }
    }

    private HttpRequestMessage CreateRequest(
        HttpMethod method, string accessToken, string query)
    {
        var request = new HttpRequestMessage(method, $"{projectUrl}/rest/v1/spots{query}");
        request.Headers.Add("apikey", publishableKey);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return request;
    }
}
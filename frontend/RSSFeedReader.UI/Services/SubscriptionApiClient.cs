using System.Net;
using System.Net.Http.Json;
using RSSFeedReader.UI.Models;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionApiClient
{
    private readonly HttpClient _http;

    public SubscriptionApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IReadOnlyCollection<Subscription>> GetAllAsync()
    {
        var subscriptions = await _http.GetFromJsonAsync<Subscription[]>("subscriptions");
        return subscriptions ?? [];
    }

    public async Task<(bool Succeeded, string Message)> AddAsync(string? url)
    {
        var response = await _http.PostAsJsonAsync("subscriptions", new AddSubscriptionRequest(url));

        if (response.IsSuccessStatusCode)
        {
            return (true, "Subscription added.");
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            return (false, "This subscription is already in the list.");
        }

        return (false, "Enter a valid absolute HTTP or HTTPS URL.");
    }
}

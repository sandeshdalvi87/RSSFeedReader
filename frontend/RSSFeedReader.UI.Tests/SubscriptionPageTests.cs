using System.Net;
using System.Text;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.Tests;

public sealed class SubscriptionPageTests
{
    [Fact]
    public async Task ApiClientAddsUniqueSubscription()
    {
        var handler = new StubHandler(HttpStatusCode.Created, "{}");
        var client = new SubscriptionApiClient(new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:5151/api/")
        });

        var result = await client.AddAsync("https://example.com/feed.xml");

        Assert.True(result.Succeeded);
        Assert.Equal("Subscription added.", result.Message);
    }

    [Fact]
    public async Task ApiClientReportsDuplicateAndMalformedValues()
    {
        var duplicateClient = CreateClient(HttpStatusCode.Conflict);
        var duplicate = await duplicateClient.AddAsync("https://example.com/feed.xml");
        Assert.False(duplicate.Succeeded);

        var invalidClient = CreateClient(HttpStatusCode.BadRequest);
        var invalid = await invalidClient.AddAsync("");
        Assert.False(invalid.Succeeded);
    }

    [Fact]
    public async Task ApiClientReturnsEmptyList()
    {
        var client = CreateClient(HttpStatusCode.OK, "[]");

        var subscriptions = await client.GetAllAsync();

        Assert.Empty(subscriptions);
    }

    private static SubscriptionApiClient CreateClient(HttpStatusCode status, string content = "{}")
    {
        var handler = new StubHandler(status, content);
        return new SubscriptionApiClient(new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:5151/api/")
        });
    }

    private sealed class StubHandler(HttpStatusCode status, string content) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            });
        }
    }
}

using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionContractTests
{
    [Fact]
    public void AddAcceptsUniqueAbsoluteHttpUrl()
    {
        var service = new SubscriptionService();

        var result = service.Add("  https://example.com/feed.xml  ");

        Assert.True(result.Status == AddSubscriptionStatus.Added);
        Assert.Equal("https://example.com/feed.xml", result.Url);
        Assert.Single(service.GetAll());
    }

    [Fact]
    public void AddRejectsBlankAndMalformedUrls()
    {
        var service = new SubscriptionService();

        Assert.True(service.Add("").Status == AddSubscriptionStatus.Invalid);
        Assert.True(service.Add("not a url").Status == AddSubscriptionStatus.Invalid);
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void AddRejectsDuplicateAndGetReturnsCurrentList()
    {
        var service = new SubscriptionService();

        Assert.True(service.Add("https://example.com/feed.xml").Status == AddSubscriptionStatus.Added);
        Assert.True(service.Add("https://example.com/feed.xml").Status == AddSubscriptionStatus.Duplicate);

        var subscriptions = service.GetAll();
        Assert.Single(subscriptions);
        Assert.Equal("https://example.com/feed.xml", subscriptions.First().Url);
    }
}

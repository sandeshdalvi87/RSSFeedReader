namespace RSSFeedReader.UI.Models;

public sealed record Subscription(string Url);

public sealed class AddSubscriptionRequest
{
    public string? Url { get; set; }

    public AddSubscriptionRequest()
    {
    }

    public AddSubscriptionRequest(string? url)
    {
        Url = url;
    }
}

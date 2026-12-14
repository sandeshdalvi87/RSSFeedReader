namespace RSSFeedReader.Api.Models;

public sealed record Subscription(string Url);

public sealed record AddSubscriptionRequest(string? Url);

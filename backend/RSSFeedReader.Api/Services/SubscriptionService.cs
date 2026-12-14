using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public enum AddSubscriptionStatus
{
    Added,
    Invalid,
    Duplicate
}

public sealed record AddSubscriptionResult(AddSubscriptionStatus Status, string? Url = null);

public sealed class SubscriptionService
{
    private readonly object _lock = new();
    private readonly HashSet<string> _subscriptions = new(StringComparer.Ordinal);

    public IReadOnlyCollection<Subscription> GetAll()
    {
        lock (_lock)
        {
            return _subscriptions
                .Select(url => new Subscription(url))
                .ToArray();
        }
    }

    public AddSubscriptionResult Add(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return new AddSubscriptionResult(AddSubscriptionStatus.Invalid);
        }

        var normalizedUrl = url.Trim();
        if (!Uri.TryCreate(normalizedUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrWhiteSpace(uri.Host))
        {
            return new AddSubscriptionResult(AddSubscriptionStatus.Invalid);
        }

        lock (_lock)
        {
            if (!_subscriptions.Add(normalizedUrl))
            {
                return new AddSubscriptionResult(AddSubscriptionStatus.Duplicate);
            }
        }

        return new AddSubscriptionResult(AddSubscriptionStatus.Added, normalizedUrl);
    }
}

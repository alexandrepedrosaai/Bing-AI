namespace Bing.Maps.Galactic.Core.Caching;

/// <summary>Provides a bounded, testable caching building block.</summary>
public sealed class CachingComponent03
{
    public string Name => nameof(CachingComponent03);
    public ValueTask<CachingResult> ExecuteAsync(CachingRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(new CachingResult(request.Id, true, DateTimeOffset.UtcNow));
    }
}

public sealed record CachingRequest(string Id);
public sealed record CachingResult(string Id, bool Succeeded, DateTimeOffset Timestamp);

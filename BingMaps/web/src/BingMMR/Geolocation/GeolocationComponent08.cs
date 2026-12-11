namespace Bing.Maps.Galactic.Core.Geolocation;

/// <summary>Provides a bounded, testable geolocation building block.</summary>
public sealed class GeolocationComponent08
{
    public string Name => nameof(GeolocationComponent08);
    public ValueTask<GeolocationResult> ExecuteAsync(GeolocationRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(new GeolocationResult(request.Id, true, DateTimeOffset.UtcNow));
    }
}

public sealed record GeolocationRequest(string Id);
public sealed record GeolocationResult(string Id, bool Succeeded, DateTimeOffset Timestamp);

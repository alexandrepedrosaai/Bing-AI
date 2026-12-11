namespace Bing.Maps.Galactic.Core.Coordinates;

/// <summary>Provides a bounded, testable coordinates building block.</summary>
public sealed class CoordinatesComponent06
{
    public string Name => nameof(CoordinatesComponent06);
    public ValueTask<CoordinatesResult> ExecuteAsync(CoordinatesRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(new CoordinatesResult(request.Id, true, DateTimeOffset.UtcNow));
    }
}

public sealed record CoordinatesRequest(string Id);
public sealed record CoordinatesResult(string Id, bool Succeeded, DateTimeOffset Timestamp);

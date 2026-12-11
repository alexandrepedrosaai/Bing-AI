namespace Bing.Maps.Galactic.Core.Atmosphere;

/// <summary>Provides a bounded, testable atmosphere building block.</summary>
public sealed class AtmosphereComponent06
{
    public string Name => nameof(AtmosphereComponent06);
    public ValueTask<AtmosphereResult> ExecuteAsync(AtmosphereRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(new AtmosphereResult(request.Id, true, DateTimeOffset.UtcNow));
    }
}

public sealed record AtmosphereRequest(string Id);
public sealed record AtmosphereResult(string Id, bool Succeeded, DateTimeOffset Timestamp);

namespace Bing.Maps.Galactic.Core.Camera;

/// <summary>Provides a bounded, testable camera building block.</summary>
public sealed class CameraComponent06
{
    public string Name => nameof(CameraComponent06);
    public ValueTask<CameraResult> ExecuteAsync(CameraRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(new CameraResult(request.Id, true, DateTimeOffset.UtcNow));
    }
}

public sealed record CameraRequest(string Id);
public sealed record CameraResult(string Id, bool Succeeded, DateTimeOffset Timestamp);

using PKForge.Domain;

namespace PKForge.App.Services;

/// <summary>
/// Adapts the backward-compatible emulator scanner contract to the unified source-provider
/// contract. A provider is scoped to one persisted source kind; the SAF grant stays opaque.
/// </summary>
public sealed class EmulatorSaveSourceProvider(IEmulatorDetectionService scanner, EmulatorKind kind)
    : IIncrementalSaveSourceProvider
{
    public SaveSourceDefinition Definition => SaveSourceCatalog.Get(kind);

    public ValueTask<EmulatorScanResult> ScanAsync(string rootId, CancellationToken cancellationToken = default) =>
        scanner.ScanAsync(rootId, kind, cancellationToken);

    public IAsyncEnumerable<EmulatorScanUpdate> ScanIncrementalAsync(string rootId, CancellationToken cancellationToken = default) =>
        scanner is IIncrementalEmulatorDetectionService incremental
            ? incremental.ScanIncrementalAsync(rootId, kind, cancellationToken)
            : ScanAsUpdatesAsync(rootId, cancellationToken);

    private async IAsyncEnumerable<EmulatorScanUpdate> ScanAsUpdatesAsync(
        string rootId,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var result = await scanner.ScanAsync(rootId, kind, cancellationToken);
        foreach (var save in result.Saves)
            yield return new EmulatorScanUpdate(save, false);
        yield return new EmulatorScanUpdate(null, true, result.FilesSeen, result.Saves.Count,
            result.RejectedCandidates, result.Diagnostics);
    }
}

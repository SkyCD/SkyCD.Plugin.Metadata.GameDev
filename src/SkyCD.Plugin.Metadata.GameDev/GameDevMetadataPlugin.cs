using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.GameDev.Models;
using SkyCD.Plugin.Metadata.GameDev.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.GameDev;

/// <summary>
/// Publishes typed project and asset facts for game engine files: family, format and the counts, names and
/// sizes each engine records. Only the bytes the host exposes are read, bounded per format, and no
/// referenced asset, script or texture is ever opened.
/// </summary>
/// <remarks>
/// A damaged or foreign file that still matches its extension's signature yields <c>Valid=false</c>;
/// content that does not match the extension at all yields no result. Both cases leave the rest of the
/// cataloguing pass untouched.
/// </remarks>
public sealed class GameDevMetadataPlugin : IMetadataGatherer, IMediaFormatProbe
{
    public string SourceId => Descriptor.Schema.Id;
    public string DisplayName => "Game Dev Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public MediaDescriptor FileDescriptor => Descriptor;

    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input) =>
        input.File is not null && input.FileSource is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, string> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Success(SourceId, null, NoFacts));

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, string> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        var data = await ExtractAsync(input.File!, input.FileSource!, input.Progress, cancellationToken).ConfigureAwait(false);
        return new MetadataGatheringResult(SourceId, null, true, NoFacts, null) { Extraction = data };
    }

    private static readonly IReadOnlyDictionary<string, string> NoFacts = new Dictionary<string, string>();

    private const int ProviderPriority = 10;

    public MediaDescriptor Descriptor =>
        new(GameDevSchema.Extensions, GameDevSchema.ContentTypes, GameDevSchema.Metadata,
            Priority: ProviderPriority);

    public ValueTask<bool> CanHandleAsync(MediaItem item, IMediaSource source,
        CancellationToken cancellationToken) =>
        GameDevProbe.AcceptsAsync(item, source, cancellationToken);

    public async Task<MediaExtractionResult> ExtractAsync(
        MediaItem item,
        IMediaSource source,
        IProgress<MediaProgress>? progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(source);

        var facts = await GameDevReader.ReadAsync(item, source, cancellationToken).ConfigureAwait(false);
        progress?.Report(new MediaProgress(0.9));

        List<MediaMetadataValue> values = facts is null ? [] : GameDevValueProjection.Build(facts);

        progress?.Report(new MediaProgress(1));
        return new MediaExtractionResult(values);
    }
}

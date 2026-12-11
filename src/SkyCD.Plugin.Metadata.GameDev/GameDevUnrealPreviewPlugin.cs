using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.GameDev.Models;
using SkyCD.Plugin.Metadata.GameDev.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.GameDev;

/// <summary>
/// Publishes the thumbnail an Unreal package stores in its summary for the asset browser. The image is handed
/// through unchanged; a package without a thumbnail table, or with an entry that does not validate against the
/// file length, yields no artifact.
/// </summary>
public sealed class GameDevUnrealPreviewPlugin : IMetadataGatherer
{
    internal const string PngContentType = "image/png";
    internal const string JpegContentType = "image/jpeg";

    private const int PreviewPriority = 20;

    public string OutputSchemaId => GameDevSchema.PreviewSchemaId;
    public int OutputSchemaVersion => GameDevSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => GameDevSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.UnrealExtensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => PreviewPriority;
    public bool IsOptIn => false;

    public string SourceId => OutputSchemaId;
    public string DisplayName => "Game Dev Unreal Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
            return MetadataGatheringResult.Skip(SourceId);


        var (data, truncated) = await GameDevSource
            .ReadWholeAsync(input.Stream, GameDevLimits.MaxWholeSourceBytes, cancellationToken)
            .ConfigureAwait(false);
        input.Progress?.Report(new MediaProgress(0.6));

        if (truncated || data.Length == 0)
        {
            return MetadataGatheringResult.Skip(SourceId);
        }

        var image = UnrealReader.TryReadThumbnail(data);
        input.Progress?.Report(new MediaProgress(1));

        if (image is null || image.Length == 0)
        {
            return MetadataGatheringResult.Skip(SourceId);
        }

        var contentType = GameDevSource.StartsWith(image, 0x89, 0x50, 0x4E, 0x47)
            ? PngContentType
            : JpegContentType;
        properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(contentType, image);
        return MetadataGatheringResult.Success(SourceId);
    }
}

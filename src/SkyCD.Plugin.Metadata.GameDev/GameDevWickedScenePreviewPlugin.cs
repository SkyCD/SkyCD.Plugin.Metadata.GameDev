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
/// Publishes the JPEG thumbnail a Wicked Engine scene embeds after its header. Only the header and the declared
/// thumbnail bytes are read, so a large scene never has to fit in the read budget.
/// </summary>
public sealed class GameDevWickedScenePreviewPlugin : IMetadataGatherer
{
    internal const string JpegContentType = "image/jpeg";

    private const int PreviewPriority = 20;

    public string OutputSchemaId => GameDevSchema.PreviewSchemaId;
    public int OutputSchemaVersion => GameDevSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => GameDevSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.WickedExtensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => PreviewPriority;
    public bool IsOptIn => false;

    public string SourceId => OutputSchemaId;
    public string DisplayName => "Game Dev Wicked Scene Preview";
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


        var (data, _) = await GameDevSource
            .ReadPrefixAsync(input.Stream, GameDevLimits.MaxArtifactBytes + 16, cancellationToken)
            .ConfigureAwait(false);
        input.Progress?.Report(new MediaProgress(0.6));

        var image = WickedReader.TryReadThumbnail(data);
        input.Progress?.Report(new MediaProgress(1));

        if (image is null || image.Length == 0)
            return MetadataGatheringResult.Skip(SourceId);

        properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(JpegContentType, image);
        return MetadataGatheringResult.Success(SourceId);
    }
}

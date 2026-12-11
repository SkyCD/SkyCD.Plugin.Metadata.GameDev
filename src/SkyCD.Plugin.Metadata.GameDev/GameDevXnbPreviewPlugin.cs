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
/// Publishes a compiled XNB Texture2D as the list thumbnail. Only uncompressed surfaces in a plain color
/// format are decoded; a compressed (LZ4/DXT) or non-texture asset yields no artifact, and the metadata
/// extraction still reports what the header says.
/// </summary>
public sealed class GameDevXnbPreviewPlugin : IMetadataGatherer
{
    private const int PreviewPriority = 20;

    public string OutputSchemaId => GameDevSchema.PreviewSchemaId;
    public int OutputSchemaVersion => GameDevSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => GameDevSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.XnbExtensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => PreviewPriority;
    public bool IsOptIn => false;

    public string SourceId => OutputSchemaId;
    public string DisplayName => "Game Dev Xnb Preview";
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

        var image = MonoGameReader.TryRender(data, out var contentType);
        input.Progress?.Report(new MediaProgress(1));

        if (image is null || image.Length == 0)
            return MetadataGatheringResult.Skip(SourceId);

        properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(contentType, image);
        return MetadataGatheringResult.Success(SourceId);
    }
}

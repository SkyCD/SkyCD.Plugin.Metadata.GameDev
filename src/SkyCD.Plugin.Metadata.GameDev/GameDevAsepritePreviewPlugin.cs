using SkyCD.SDK.Database.Catalog.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.GameDev.Models;
using SkyCD.Plugin.Metadata.GameDev.Parsing;
using SkyCD.SDK.Scanning.Metadata.Gathering;

namespace SkyCD.Plugin.Metadata.GameDev;

/// <summary>
/// Publishes frame zero of an Aseprite document as the list thumbnail. Visible layers are flattened, so a
/// sprite that draws its artwork on named layers still shows that artwork; transparent pixels keep a PNG,
/// while an opaque first frame is stored as JPEG.
/// </summary>
public sealed class GameDevAsepritePreviewPlugin : IMetadataGathererCapability
{
    private const int PreviewPriority = 20;

    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.AsepriteExtensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => PreviewPriority;
    public bool IsOptIn => false;

    public string SourceId => GameDevSchema.PreviewSchemaId;
    public string DisplayName => "Game Dev Aseprite Preview";
    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(SupportedExtensions, SupportedContentTypes);

    public async Task<MetadataGatheringResult> GatherAsync(MetadataGatheringInput input, IDictionary<string, object> properties,
        CancellationToken cancellationToken)
    {
        if (!IsSupported(input))
            return MetadataGatheringResult.Skip(SourceId);


        var (data, truncated) = await GameDevSource
            .ReadWholeAsync(input.Stream, GameDevLimits.MaxWholeSourceBytes, cancellationToken)
            .ConfigureAwait(false);
        input.Progress?.Report(new MediaProgress(0.6));

        if (truncated || data.Length == 0)
        {
            return MetadataGatheringResult.Skip(SourceId);
        }

        var image = AsepriteReader.TryRenderFrame(data, out _);
        input.Progress?.Report(new MediaProgress(1));

        if (image is null || image.Length == 0)
            return MetadataGatheringResult.Skip(SourceId);

        properties[KnownPropertyKeys.Thumbnail] = image;
        return MetadataGatheringResult.Success(SourceId);
    }
}

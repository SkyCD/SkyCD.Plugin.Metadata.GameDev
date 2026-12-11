using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.GameDev.Export;
using SkyCD.Plugin.Metadata.GameDev.Models;
using SkyCD.Plugin.Metadata.GameDev.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.GameDev;

/// <summary>
/// Generates an on-demand structure page for project and scene files: family, format, sizes, versions, counts
/// and the collected node, class or layout names.
/// </summary>
/// <remarks>
/// The page is not produced during indexing because it duplicates facts the metadata extraction already
/// stores; it is drawn only when a caller asks for a larger view. A file that does not match its extension
/// yields no artifact.
/// </remarks>
public sealed class GameDevStructurePreviewPlugin : IMetadataGatherer
{
    internal const string ThumbnailContentType = "image/png";

    private const int PreviewPriority = 30;

    private readonly GameDevStructurePageRenderer renderer = new();

    public string OutputSchemaId => GameDevSchema.PreviewSchemaId;
    public int OutputSchemaVersion => GameDevSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => GameDevSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.StructureExtensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => PreviewPriority;
    public bool IsOptIn => true;

    public string SourceId => OutputSchemaId;
    public string DisplayName => "Game Dev Structure Preview";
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


        var facts = await GameDevReader.ReadAsync(System.IO.Path.GetExtension(input.FileName)!, input.Stream, cancellationToken).ConfigureAwait(false);
        input.Progress?.Report(new MediaProgress(0.6));

        if (facts is null || facts.Valid == false)
        {
            return MetadataGatheringResult.Skip(SourceId);
        }

        var png = await renderer.RenderAsync(facts, GameDevLimits.MaxThumbnailDimension, cancellationToken)
            .ConfigureAwait(false);
        input.Progress?.Report(new MediaProgress(1));

        if (png is null || png.Length == 0)
        {
            return MetadataGatheringResult.Skip(SourceId);
        }

        properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(ThumbnailContentType, png);
        return MetadataGatheringResult.Success(SourceId);
    }
}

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
/// Publishes the package's own <c>preview.png</c> as the list thumbnail, choosing the largest one when the
/// package carries several assets. The image is passed through unchanged unless it exceeds the thumbnail
/// bound, so no asset inside the package is decoded, imported or written.
/// </summary>
public sealed class GameDevUnityPackagePreviewPlugin : IMetadataGatherer
{
    private const int PreviewPriority = 20;

    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.UnityPackageExtensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => PreviewPriority;
    public bool IsOptIn => false;

    public string SourceId => GameDevSchema.PreviewSchemaId;
    public string DisplayName => "Game Dev Unity Package Preview";
    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(SupportedExtensions, SupportedContentTypes);

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(input))
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));

        cancellationToken.ThrowIfCancellationRequested();

        var image = UnityPackageReader.TryReadLargestPreview(input.Stream, cancellationToken);
        input.Progress?.Report(new MediaProgress(1));

        if (image is null || image.Length == 0)
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));

        properties[KnownPropertyKeys.Thumbnail] = image;
        return Task.FromResult(MetadataGatheringResult.Success(SourceId));
    }
}

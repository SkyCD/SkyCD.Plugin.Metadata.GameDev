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

    public string OutputSchemaId => GameDevSchema.PreviewSchemaId;
    public int OutputSchemaVersion => GameDevSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => GameDevSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.UnityPackageExtensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => PreviewPriority;
    public bool IsOptIn => false;

    public string SourceId => OutputSchemaId;
    public string DisplayName => "Game Dev Unity Package Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));

        cancellationToken.ThrowIfCancellationRequested();

        var image = UnityPackageReader.TryReadLargestPreview(input.Stream, cancellationToken);
        input.Progress?.Report(new MediaProgress(1));

        if (image is null || image.Length == 0)
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));

        properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(ContentType(image), image);
        return Task.FromResult(MetadataGatheringResult.Success(SourceId));
    }

    private static string ContentType(ReadOnlySpan<byte> image)
    {
        if (GameDevSource.StartsWith(image, 0x89, 0x50, 0x4E, 0x47))
        {
            return "image/png";
        }

        return GameDevSource.StartsWith(image, 0xFF, 0xD8) ? "image/jpeg" : "image/png";
    }
}

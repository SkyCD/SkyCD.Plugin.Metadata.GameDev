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
public sealed class GameDevMetadataPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Game Dev Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    private const int ProviderPriority = 10;

    public string OutputSchemaId => GameDevSchema.MetadataSchemaId;
    public int OutputSchemaVersion => GameDevSchema.MetadataSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => GameDevSchema.MetadataPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => GameDevSchema.MetadataUnits;
    public IReadOnlyList<string> SupportedExtensions => GameDevSchema.Extensions;
    public IReadOnlyList<string> SupportedContentTypes => GameDevSchema.ContentTypes;
    public int GatheringPriority => ProviderPriority;
    public bool IsOptIn => false;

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

        var facts = await GameDevReader.ReadAsync(System.IO.Path.GetExtension(input.FileName)!, input.Stream,
            cancellationToken).ConfigureAwait(false);
        input.Progress?.Report(new MediaProgress(0.9));
        if (facts is not null)
            GameDevValueProjection.Write(facts, properties);

        input.Progress?.Report(new MediaProgress(1));
        return facts is null ? MetadataGatheringResult.Skip(SourceId) : MetadataGatheringResult.Success(SourceId);
    }
}

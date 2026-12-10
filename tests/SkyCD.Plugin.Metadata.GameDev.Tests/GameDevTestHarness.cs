using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.GameDev.Tests;

/// <summary>Sends a fixture through the public capability exactly as the host would and indexes the values.</summary>
internal static class GameDevTestHarness
{
    internal static async Task<Dictionary<string, object>> ExtractAsync(string extension, byte[] data) =>
        await GatherAsync(new GameDevMetadataPlugin(), extension, data).ConfigureAwait(false);

    internal static Task<Dictionary<string, object>> ExtractAsync(string extension, string text) =>
        ExtractAsync(extension, GameDevFixtures.Utf8(text));

    internal static async Task<MediaPreviewArtifact[]> PreviewAsync(IMetadataGatherer plugin, string extension, byte[] data)
    {
        var values = await GatherAsync(plugin, extension, data).ConfigureAwait(false);
        return values.TryGetValue(KnownPropertyKeys.Thumbnail, out var value) && value is MediaPreviewArtifact image
            ? [image]
            : [];
    }

    private static async Task<Dictionary<string, object>> GatherAsync(IMetadataGatherer plugin, string extension, byte[] data)
    {
        var name = "fixture" + extension;
        using var input = new MetadataGatheringInput(name, new MemoryStream(data, writable: false));
        var values = new Dictionary<string, object>(StringComparer.Ordinal);
        await plugin.GatherAsync(MetadataTarget.Text(name), values, input, CancellationToken.None).ConfigureAwait(false);
        return values;
    }

    internal static string? Text(this Dictionary<string, object> values, string key) =>
        values.GetValueOrDefault(key) as string;

    internal static long? Integer(this Dictionary<string, object> values, string key) =>
        values.GetValueOrDefault(key) as long?;

    internal static bool? Boolean(this Dictionary<string, object> values, string key) =>
        values.GetValueOrDefault(key) as bool?;

    internal static byte[] Repeat(string text, int times)
    {
        var builder = new System.Text.StringBuilder(text.Length * times);
        for (var index = 0; index < times; index++)
        {
            builder.Append(text);
        }

        return GameDevFixtures.Utf8(builder.ToString());
    }
}

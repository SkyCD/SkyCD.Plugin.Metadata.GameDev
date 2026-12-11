using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.GameDev.Models;

/// <summary>
/// Stable schema identities, field keys and claimed extensions for game engine project and asset facts.
/// Field keys and units are part of the cached-data contract: changing the meaning or unit of a field
/// requires a new schema version, because the host keys stored results by schema id and version.
/// </summary>
/// <remarks>
/// Extensions that another provider or engine family also claims are guarded by the shared media format probe
/// (#1258): the probe reads a bounded header and rejects foreign content, so <c>.prefab</c>, <c>.scene</c>,
/// <c>.material</c>, <c>.mat</c>, <c>.mtl</c>, <c>.scn</c>, <c>.meta</c>, <c>.anim</c>, <c>.tsx</c>, <c>.go</c>
/// and <c>.project</c> can be claimed without stealing files from the text provider or publishing empty
/// records. The markers are documented in <c>docs/plugins/gamedev.md</c>.
/// </remarks>
public static class GameDevSchema
{
    public const string MetadataSchemaId = "skycd.gamedev.metadata";
    public const int MetadataSchemaVersion = 1;

    public const string PreviewSchemaId = "skycd.gamedev.preview";
    public const int PreviewSchemaVersion = 2;

    public const string Family = "Family";
    public const string Format = "Format";
    public const string FormatVersion = "FormatVersion";
    public const string EngineVersion = "EngineVersion";
    public const string Application = "Application";
    public const string ProjectName = "ProjectName";
    public const string ItemName = "ItemName";
    public const string MetaGuid = "MetaGuid";
    public const string ImporterType = "ImporterType";
    public const string Compiled = "Compiled";
    public const string Cooked = "Cooked";
    public const string Valid = "Valid";
    public const string ScanIncomplete = "ScanIncomplete";
    public const string NodeCount = "NodeCount";
    public const string EntityCount = "EntityCount";
    public const string InstanceCount = "InstanceCount";
    public const string ObjectCount = "ObjectCount";
    public const string SceneCount = "SceneCount";
    public const string LevelCount = "LevelCount";
    public const string LayerCount = "LayerCount";
    public const string TileLayerCount = "TileLayerCount";
    public const string ObjectGroupCount = "ObjectGroupCount";
    public const string FrameCount = "FrameCount";
    public const string TagCount = "TagCount";
    public const string AssetCount = "AssetCount";
    public const string ResourceCount = "ResourceCount";
    public const string ImportCount = "ImportCount";
    public const string ExportCount = "ExportCount";
    public const string FileCount = "FileCount";
    public const string ScriptCount = "ScriptCount";
    public const string LabelCount = "LabelCount";
    public const string CharacterCount = "CharacterCount";
    public const string TrackCount = "TrackCount";
    public const string ClipCount = "ClipCount";
    public const string ChunkCount = "ChunkCount";
    public const string BlockCount = "BlockCount";
    public const string ClassCount = "ClassCount";
    public const string ImageWidth = "ImageWidth";
    public const string ImageHeight = "ImageHeight";
    public const string MapWidth = "MapWidth";
    public const string MapHeight = "MapHeight";
    public const string TileWidth = "TileWidth";
    public const string TileHeight = "TileHeight";
    public const string ColorMode = "ColorMode";
    public const string ColorDepth = "ColorDepth";
    public const string TotalDuration = "TotalDuration";
    public const string Loop = "Loop";
    public const string HasThumbnail = "HasThumbnail";
    public const string AnimationNames = "AnimationNames";
    public const string NameSamples = "NameSamples";
    public const string TilesetNames = "TilesetNames";

    /// <summary>Extensions this plugin claims. Shared rows are guarded by <see cref="Parsing.GameDevProbe"/>.</summary>
    public static readonly IReadOnlyList<string> Extensions =
    [
        // Aseprite
        ".aseprite", ".ase",
        // Godot text and binary resources
        ".tscn", ".escn", ".tres", ".import", ".gdextension", ".godot", ".res", ".pck",
        // Godot binary scenes use the same .scn extension as no other claimed format
        ".scn",
        // Unity (shared .prefab/.mat/.anim/.meta rows are separated from engine JSON by the probe)
        ".unity", ".prefab", ".asset", ".mat", ".controller", ".anim", ".overrideController",
        ".physicMaterial", ".meta", ".unitypackage",
        // Tiled and LDtk (.tsx is shared with TypeScript in Metadata.Text)
        ".tmx", ".tmj", ".tsx", ".tsj", ".world", ".ldtk", ".ldtkl",
        // Unreal and UEFN
        ".uproject", ".uplugin", ".uasset", ".umap", ".verse",
        // Roblox Studio
        ".rbxl", ".rbxm", ".rbxlx", ".rbxmx",
        // GameMaker
        ".yyp", ".yy", ".yyz",
        // RPG Maker MV/MZ and XP/VX/VX Ace
        ".rpgproject", ".rmmzproject", ".rxdata", ".rvdata", ".rvdata2",
        // Construct 3
        ".c3p",
        // Cocos (.scene is shared with Flax and s&box)
        ".fire", ".scene", ".csd",
        // Defold (.project and .go are shared with Eclipse projects and Go source; .material with O3DE/Flax)
        ".project", ".collection", ".go", ".gui", ".tilemap", ".atlas", ".material", ".sprite",
        // CRYENGINE (.mtl is shared with Wavefront material text and Cocos JSON)
        ".cryproject", ".cryproj", ".mtl", ".chrparams",
        // O3DE
        ".slice", ".azasset",
        // Flax
        ".flaxproj",
        // Stride
        ".sdscene", ".sdprefab", ".sdmat", ".sdtex",
        // Wicked Engine
        ".wiscene",
        // Ren'Py
        ".rpy", ".rpym", ".rpyc", ".rpa",
        // s&box
        ".sbproj",
        // MonoGame and FNA
        ".mgcb", ".xnb",
        // LÖVE
        ".love"
    ];

    /// <summary>Extensions another provider or engine family also uses; the format probe must accept them.</summary>
    public static readonly IReadOnlyList<string> SharedExtensions =
    [
        ".prefab", ".scene", ".material", ".mat", ".anim", ".meta", ".mtl", ".tsx", ".go", ".project", ".scn"
    ];

    private static readonly HashSet<string> SharedExtensionSet =
        new(SharedExtensions, StringComparer.OrdinalIgnoreCase);

    /// <summary>True when the extension is claimed by another provider or by several families.</summary>
    public static bool IsSharedExtension(string extension) => SharedExtensionSet.Contains(extension);

    /// <summary>None of these project containers has a registered media type; selection is by extension.</summary>
    public static readonly IReadOnlyList<string> ContentTypes = [];

    /// <summary>Sources with these extension roots produce an on-demand structure page.</summary>
    public static readonly IReadOnlyList<string> StructureExtensions =
    [
        ".tscn", ".escn", ".tres", ".godot", ".unity", ".prefab", ".scene",
        ".tmx", ".tmj", ".ldtk", ".rbxlx", ".rbxmx",
        ".slice", ".sdscene", ".sdprefab", ".csd",
        ".collection", ".gui", ".rpy", ".yyp", ".c3p", ".uproject"
    ];

    public static readonly IReadOnlyList<string> AsepriteExtensions = [".aseprite", ".ase"];
    public static readonly IReadOnlyList<string> UnityPackageExtensions = [".unitypackage"];
    public static readonly IReadOnlyList<string> UnrealExtensions = [".uasset", ".umap"];
    public static readonly IReadOnlyList<string> WickedExtensions = [".wiscene"];
    public static readonly IReadOnlyList<string> XnbExtensions = [".xnb"];

    public static readonly IReadOnlyDictionary<string, string> MetadataUnits = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [GameDevSchema.ImageWidth] = "px",
        [GameDevSchema.ImageHeight] = "px",
        [GameDevSchema.TileWidth] = "px",
        [GameDevSchema.TileHeight] = "px",
        [GameDevSchema.ColorDepth] = "bit",
        [GameDevSchema.TotalDuration] = "ms"
    };
    public static readonly IReadOnlyList<string> MetadataPropertyKeys = [
        GameDevSchema.Family,
        GameDevSchema.Format,
        GameDevSchema.FormatVersion,
        GameDevSchema.EngineVersion,
        GameDevSchema.Application,
        GameDevSchema.ProjectName,
        GameDevSchema.ItemName,
        GameDevSchema.MetaGuid,
        GameDevSchema.ImporterType,
        GameDevSchema.Compiled,
        GameDevSchema.Cooked,
        GameDevSchema.Valid,
        GameDevSchema.ScanIncomplete,
        GameDevSchema.NodeCount,
        GameDevSchema.EntityCount,
        GameDevSchema.InstanceCount,
        GameDevSchema.ObjectCount,
        GameDevSchema.SceneCount,
        GameDevSchema.LevelCount,
        GameDevSchema.LayerCount,
        GameDevSchema.TileLayerCount,
        GameDevSchema.ObjectGroupCount,
        GameDevSchema.FrameCount,
        GameDevSchema.TagCount,
        GameDevSchema.AssetCount,
        GameDevSchema.ResourceCount,
        GameDevSchema.ImportCount,
        GameDevSchema.ExportCount,
        GameDevSchema.FileCount,
        GameDevSchema.ScriptCount,
        GameDevSchema.LabelCount,
        GameDevSchema.CharacterCount,
        GameDevSchema.TrackCount,
        GameDevSchema.ClipCount,
        GameDevSchema.ChunkCount,
        GameDevSchema.BlockCount,
        GameDevSchema.ClassCount,
        GameDevSchema.ImageWidth,
        GameDevSchema.ImageHeight,
        GameDevSchema.MapWidth,
        GameDevSchema.MapHeight,
        GameDevSchema.TileWidth,
        GameDevSchema.TileHeight,
        GameDevSchema.ColorMode,
        GameDevSchema.ColorDepth,
        GameDevSchema.TotalDuration,
        GameDevSchema.Loop,
        GameDevSchema.HasThumbnail,
        GameDevSchema.AnimationNames,
        GameDevSchema.NameSamples,
        GameDevSchema.TilesetNames
    ];

    /// <summary>Schema for the image published by preview gatherers.</summary>
    public static readonly IReadOnlyList<string> PreviewPropertyKeys = [KnownPropertyKeys.Thumbnail];
}

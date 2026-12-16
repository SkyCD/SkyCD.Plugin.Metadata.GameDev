[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.GameDev?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.GameDev?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.GameDev/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.GameDev/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.GameDev/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.GameDev/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.GameDev/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Game Engine Project and Asset Metadata

Game engines save their projects and assets in their own file formats: scene files list the objects
of a level, asset packages bundle art and models for sharing, and sprite documents hold animation
frames. This plugin reads those files and adds what they contain to your SkyCD catalog: the engine
and version that wrote the file, the project name, counts of scenes, levels, assets, frames and
other items, plus sizes and sample names. Supported formats also get thumbnails, such as the first
frame of an [Aseprite](https://www.aseprite.org) sprite or the preview image a [Unity](https://unity.com)
package carries. The plugin is read-only: it inspects file headers and structure, never writes to
the file, and never opens the textures, scripts or other assets a file references.

## What this plugin supports

### Metadata

Select a supported file and press Alt+Enter to see the facts under Properties. Every reader reports
the engine family and format, and most add:

- Format and engine versions, project and item names.
- Counts of scenes, levels, nodes, entities, instances, objects, layers, tile layers, frames, tags,
  assets, resources, files, scripts and classes.
- Canvas, map and tile sizes, color mode and depth, total duration and loop state.
- Sample lists of animation names, tileset names and stored node or class names.
- Flags for compiled or cooked content, and an explicit invalid mark for a damaged file that still
  matches its extension.

Absent facts are omitted, so a field you do not see means the reader could not determine it.

### Thumbnails

- [Aseprite](https://www.aseprite.org) sprite documents (`.aseprite`, `.ase`): the first frame with
  its visible layers flattened. Transparent pixels keep a PNG, an opaque frame becomes a JPEG.
- [Unity](https://unity.com) asset packages (`.unitypackage`): the largest embedded preview image,
  passed through unchanged.
- [Unreal Engine](https://www.unrealengine.com) packages (`.uasset`, `.umap`): the thumbnail the
  package stores for its asset browser.
- [Wicked Engine](https://github.com/turanszkij/WickedEngine) scenes (`.wiscene`): the JPEG
  thumbnail embedded after the file header.
- [MonoGame](https://monogame.net) and [FNA](https://github.com/FNA-XNA/FNA) compiled content (`.xnb`): an
  uncompressed texture surface in a plain color format. Compressed or non-texture content gets
  metadata but no image.
- Project and scene files: an optional structure page that lists family, versions, sizes, counts and
  up to 64 collected names. It is drawn on demand, not during indexing.

### File families

| Family | Extensions |
| --- | --- |
| [Aseprite](https://www.aseprite.org) sprites and animations | `.aseprite`, `.ase` |
| [Godot](https://godotengine.org) projects, scenes, resources and packs | `.godot`, `.tscn`, `.escn`, `.tres`, `.scn`, `.res`, `.pck`, `.import`, `.gdextension` |
| [Unity](https://unity.com) serialized assets and packages | `.unity`, `.prefab`, `.asset`, `.mat`, `.controller`, `.overrideController`, `.anim`, `.physicMaterial`, `.meta`, `.unitypackage` |
| [Unreal Engine](https://www.unrealengine.com) and UEFN (Unreal Editor for Fortnite) projects, plugins and assets | `.uproject`, `.uplugin`, `.uasset`, `.umap`, `.verse` |
| [Tiled](https://www.mapeditor.org) maps, tilesets and worlds | `.tmx`, `.tmj`, `.tsx`, `.tsj`, `.world` |
| [LDtk](https://ldtk.io) projects and levels | `.ldtk`, `.ldtkl` |
| [Roblox](https://www.roblox.com) Studio places and models | `.rbxl`, `.rbxm`, `.rbxlx`, `.rbxmx` |
| [GameMaker](https://gamemaker.io) projects and resources | `.yyp`, `.yy`, `.yyz` |
| [RPG Maker](https://www.rpgmakerweb.com) projects and data | `.rpgproject`, `.rmmzproject`, `.rxdata`, `.rvdata`, `.rvdata2` |
| [Construct 3](https://www.construct.net) projects | `.c3p` |
| [Cocos](https://www.cocos.com) Creator and Studio scenes | `.fire`, `.scene`, `.csd` |
| [Defold](https://defold.com) projects and resources | `.project`, `.collection`, `.go`, `.gui`, `.tilemap`, `.atlas`, `.material`, `.sprite` |
| [CRYENGINE](https://www.cryengine.com) projects, materials and character parameters | `.cryproject`, `.cryproj`, `.mtl`, `.chrparams` |
| [O3DE](https://www.o3de.org) assets and legacy slices | `.azasset`, `.slice` |
| [Flax](https://flaxengine.com) projects | `.flaxproj` |
| [Stride](https://www.stride3d.net) scenes, prefabs, materials and textures | `.sdscene`, `.sdprefab`, `.sdmat`, `.sdtex` |
| [Wicked Engine](https://github.com/turanszkij/WickedEngine) scenes | `.wiscene` |
| [Ren'Py](https://www.renpy.org) scripts and archives | `.rpy`, `.rpym`, `.rpyc`, `.rpa` |
| [s&box](https://sbox.game) projects | `.sbproj` |
| [MonoGame](https://monogame.net) and [FNA](https://github.com/FNA-XNA/FNA) content builders and compiled content | `.mgcb`, `.xnb` |
| [LÖVE](https://love2d.org) game packages | `.love` |
| [libGDX](https://libgdx.com) texture atlases | `.atlas` (libGDX content; the same extension holds Defold atlases) |

Some extensions are shared with other programs or engines, such as `.prefab`, `.scene`, `.material`,
`.meta`, `.mtl`, `.tsx`, `.go`, `.project` and `.scn`. A content probe reads a bounded header and
routes each file to the right engine, so a file from another program is never misread as a game
asset.

## Not supported

- No export: the plugin adds metadata and thumbnails only, and the File → Export menu is not
  affected.
- Read bounds: files that must be read whole (Aseprite documents, Unreal packages, XNB content,
  Wicked scenes, archives) larger than 16 MB are skipped. Text and header formats read at most the
  first 4 MB. Archives contribute at most 4096 entries and 8 MB of decompressed bytes. Generated
  thumbnails are at most 512 px on the longest edge.
- A damaged file that still matches its extension is marked invalid or skipped; content that does
  not match the extension at all produces nothing. Neither case fails the scan.
- Compressed XNB textures get no thumbnail, and a Unity package that is not a readable tar.gz
  archive is reported without one.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Game Engine Project and Asset Metadata" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.GameDev.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.GameDev/releases).
2. Rename it to `.zip`, extract it, and copy the files from `lib/net10.0` (the plugin assembly, its
   decoder libraries and the native image libraries) into a new folder under your SkyCD plugin
   folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.GameDev/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main`
  under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout);
  restore requires access to the SkyCD GitHub Packages feed.
- There is no solution file; build and test each project:
  `dotnet build src/SkyCD.Plugin.Metadata.GameDev/SkyCD.Plugin.Metadata.GameDev.csproj -c Release`
  and `dotnet test tests/SkyCD.Plugin.Metadata.GameDev.Tests/SkyCD.Plugin.Metadata.GameDev.Tests.csproj -c Release`.
- The test suite builds minimal synthetic files for every claimed family, so a fixture change is
  usually the place to reproduce a parsing bug.

## License

[MIT](LICENSE). Bundled dependencies ([AsepriteDotNet](https://github.com/AristurtleDev/AsepriteDotNet),
[SkiaSharp](https://github.com/mono/SkiaSharp), SkyCD.Media.Imaging) retain their own licenses.
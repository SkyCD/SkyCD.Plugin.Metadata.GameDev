# Game Engine Project and Asset Metadata for SkyCD

See project and asset facts for supported game engines and tools, with thumbnails for supported resources.

## Install and use

Open **Options → Plugins → Browse** in SkyCD 3. Search for **Game Engine Project and Asset Metadata**, install it, and restart SkyCD. Scan or rescan the media you want the plugin to inspect.

## Supported formats

- [Aseprite sprites (`.aseprite`, `.ase`)](https://github.com/aseprite/aseprite/blob/main/docs/ase-file-specs.md)
- [Godot text scenes and resources (`.tscn`, `.escn`, `.tres`)](https://docs.godotengine.org/en/latest/engine_details/file_formats/tscn.html)
- [Godot project, imports, extensions, binary resources, and packs (`.godot`, `.import`, `.gdextension`, `.res`, `.scn`, `.pck`)](https://docs.godotengine.org/en/stable/tutorials/assets_pipeline/index.html)
- [Unity serialized scenes and assets (`.unity`, `.prefab`, `.asset`, `.mat`, `.controller`, `.anim`, `.overrideController`, `.physicMaterial`, `.meta`)](https://docs.unity3d.com/Manual/FormatDescription.html)
- [Unity asset packages (`.unitypackage`)](https://docs.unity3d.com/Manual/AssetPackages.html)
- [Tiled maps, tilesets, and worlds (`.tmx`, `.tmj`, `.tsx`, `.tsj`, `.world`)](https://doc.mapeditor.org/en/latest/reference/tmx-map-format/)
- [LDtk projects and levels (`.ldtk`, `.ldtkl`)](https://ldtk.io/json/)
- [Unreal Engine and UEFN projects, plugins, assets and Verse (`.uproject`, `.uplugin`, `.uasset`, `.umap`, `.verse`)](https://dev.epicgames.com/documentation/)
- [Roblox place and model files (`.rbxl`, `.rbxm`, `.rbxlx`, `.rbxmx`)](https://dom.rojo.space/)
- [GameMaker projects and assets (`.yyp`, `.yy`, `.yyz`)](https://manual.gamemaker.io/)
- [RPG Maker projects and data (`.rpgproject`, `.rmmzproject`, `.rxdata`, `.rvdata`, `.rvdata2`)](https://www.rpgmakerweb.com/)
- [Construct 3 projects (`.c3p`)](https://www.construct.net/en/make-games/manuals/construct-3/overview/saving-projects)
- [Cocos Creator and Cocos Studio scenes (`.fire`, `.scene`, `.csd`)](https://docs.cocos.com/creator/manual/en/)
- [Defold project and resource files (`game.project`, `.collection`, `.go`, `.gui`, `.tilemap`, `.atlas`, `.material`, `.sprite`)](https://defold.com/manuals/project-settings/)
- [CRYENGINE projects, materials, and character parameters (`.cryproject`, `.cryproj`, `.mtl`, `.chrparams`)](https://www.cryengine.com/docs/)
- [O3DE assets and legacy slices (`.azasset`, `.slice`)](https://www.docs.o3de.org/docs/user-guide/assets/)
- [Flax projects (`.flaxproj`)](https://docs.flaxengine.com/manual/get-started/project-structure.html)
- [Stride assets (`.sdscene`, `.sdprefab`, `.sdmat`, `.sdtex`)](https://doc.stride3d.net/latest/en/manual/game-studio/assets.html)
- [Wicked Engine scenes (`.wiscene`)](https://github.com/turanszkij/WickedEngine)
- [Ren’Py scripts and archives (`.rpy`, `.rpym`, `.rpyc`, `.rpa`)](https://www.renpy.org/doc/html/language_basics.html)
- [s&box projects (`.sbproj`)](https://sbox.game/dev/doc/)
- [MonoGame and FNA content (`.mgcb`, `.xnb`)](https://docs.monogame.net/articles/getting_started/tools/mgcb.html)
- [LÖVE packages (`.love`)](https://love2d.org/wiki/Game_Distribution)
- [libGDX texture atlases (`.atlas`)](https://libgdx.com/wiki/tools/texture-packer)

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.Metadata.GameDev.Tests/SkyCD.Plugin.Metadata.GameDev.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.

# Laundry Day

Doing laundry gives you Morale, once a day.

Without the mod, laundry takes 30 minutes and 5 Stamina and does nothing for your Morale. Laundry Day makes it worth doing, like cleaning the house already is.

## Features

- **Morale for doing laundry**: you get 10 Morale when you finish. The button on the washing machine shows it before you start.
- **Once a day**: after that, the button is locked until midnight. All your washing machines share the limit.
- **Works with Small Spaces**: the Slim Washing Machine from [Small Spaces](https://github.com/AnExiledDev/SurvivalLog-SmallSpaces) gives the same Morale.
- **You set the numbers**: change how much Morale you get and how many times a day you can do laundry.

The settings are explained in English and Simplified Chinese. On Mod Manager's Mods screen, they show in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's `Language` setting.

## Requirements

- Survival Log 1.3.25706. A game update can break it until the mod is updated.
- The [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12), the BepInEx 6 (IL2CPP) build for the game.
- [Exiled's Toolkit](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit) 0.25.0 or newer, which applies settings changed on the Mod Manager's Mods screen without restarting the game. Laundry Day does not load without it.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73). With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.

## Install

1. Install the [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12) (if no other mods were installed before, start the game once so BepInEx finishes setup, then quit).
2. Install Exiled's Toolkit: download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
3. Download `LaundryDay-x.y.z.zip` from the [latest release](https://github.com/AnExiledDev/SurvivalLog-LaundryDay/releases/latest).
4. Extract the zip into the game folder (the folder with `SurvivalLog.exe`). It holds a `BepInEx` folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
   `C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\LaundryDay.dll`

## Uninstall

Delete `LaundryDay.dll` from the `BepInEx\plugins` folder. For a clean slate, also delete `BepInEx\config\com.dev.survivallog.laundryday.cfg`.

Your save keeps working. Laundry stops giving Morale and has no daily limit again.

## Configuration

Settings live in `BepInEx\config\com.dev.survivallog.laundryday.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. See [CONFIG.md](CONFIG.md) for every setting.

## Troubleshooting

Built against BepInEx `6.0.0-be.788`.

Check `BepInEx\LogOutput.log` for `===== Laundry Day 0.1.1 started`. Shortly after, it says `laundry gives 10 Morale, 1 time(s) a day`, with your own numbers.

## Feedback and bug reports

Found a bug or have an idea? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). When reporting a bug, attach `BepInEx\LogOutput.log`.

To reach me directly, message `exiled.dev` on Discord. You can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

Check out my [Survival Log wiki](https://sldb.core-directive.com/en/) for items, crafting, maps and more.

## Build

This is a BepInEx 6 IL2CPP plugin. It compiles against BepInEx, the game's IL2CPP interop assemblies and Exiled's Toolkit, so a game install with BepInEx set up and started once is required. Those assemblies are not part of this repo. The .NET 8 SDK is required.

```
dotnet build src/LaundryDay -c Release -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

`GameDir` is the game folder and `ToolkitDll` is a built `ExiledToolkit.dll` (0.25.0 or newer). The defaults in the project file are paths on my PC, so you'll need to set both. The output DLL is at `src\LaundryDay\bin\Release\LaundryDay.dll`.

The unit tests cover the Morale, the daily limit, the text on the button and the translations and don't need the game:

```
dotnet test tests/LaundryDay.Tests
```

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).

# PvZ Fusion True Cheats

A MelonLoader (net6 / Il2Cpp) cheat & utility mod for **Plants vs. Zombies: Fusion** (tested on game version `4.0.5`).

It is a clean, self-contained replacement for the old broken `PVZ_Hyper_Fusion` cheat mod.

## Features

| Key | Feature | Description |
|-----|---------|-------------|
| `F2` | No Cooldown | Seed cards and tools (Glove / Hammer / Shovel) are always ready. |
| `F3` | Plants HP >= 1 | Plants cannot die from normal damage: HP can drop but never goes below 1, so HP-triggered plant effects still fire. Self-destruct / explode / lifetime mechanics are left untouched. |
| `F4` | Column Plant | Enables the column-plant board flag. |
| `F5` | **Cheater** | All-in-one: developer mode + free plant selection + unlock all Odyssey plants + unlimited sun (999,999,999) + Odyssey shop economy (buying/rerolling **adds** points instead of spending, each zombie kill grants >= 50k points, zombie modifiers can be skipped in Purgatory). |
| `F6` | Modifier Search | Read-only "glass" window (uGUI) listing every Odyssey modifier (index + name + plant) with keyword filtering. |
| `Insert` | Help | Toggles the on-screen help overlay. |

> `F1` (Unlimited Sun) was merged into `F5` and removed.

## Install

1. Install [MelonLoader](https://melonwiki.xyz/) on the game.
2. Drop `PvZFusion_TrueCheats.dll` into `<game>\Game Files\Mods\`.

## Build

Requirements: **.NET 6 SDK**, plus the `MelonLoader\net6` and `MelonLoader\Il2CppAssemblies` folders from your game install.

1. Open `PvZFusion_TrueCheats.csproj` and set `<GameDir>` to your game's `Game Files` folder.
2. Run:
   ```bash
   dotnet build -c Debug
   ```
3. The DLL is produced at `bin\PvZFusion_TrueCheats.dll` — copy it to `Game Files\Mods\`.

## Robustness

- Every feature and every Harmony patch is wrapped in its own `try/catch`. A failing patch only logs `Patch FAILED ...` and never crashes the game.
- Patches bind against the exact class/method/field names of game build `4.0.5`. Other game versions may rename things and require re-mapping.

## License

MIT

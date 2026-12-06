# PvZ Fusion Cheat

A MelonLoader cheat / utility mod for **Plants vs. Zombies: Fusion**.

> ⚠️ **Built for PvZ Fusion `4.2` (game files in the same folder as MelonLoader).**
> It may not work correctly on other game versions — the patches target the exact
> class / method / field names of that build.
> Give this repo a star if you like it ❤️
## How to install (just drop in the DLL)

1. Install [MelonLoader](https://melonwiki.xyz/) on your game.
2. Copy **`PvZFusion_UdonCheats.dll`** into your game's `Game Files\Mods\` folder.

   Example path:
   ```
   ...\Plants vs Zombies Fusion\Game Files\Mods\PvZFusion_UdonCheats.dll
   ```

3. Launch the game.

That's it — the mod is a single self-contained DLL.

## Features

| Key | Feature | Description |
|-----|---------|-------------|
| `F2` | No Cooldown | Seed cards and tools (Glove / Hammer / Shovel) are always ready. |
| `F3` | Plants cannot die | HP is capped at 1: damage can lower it but never kill the plant (enemy crush is blocked too). Self-destructing plants, fusion and Gods Evolved are not affected. |
| `F4` | Column Plant | Enables the column-plant board flag. |
| `F5` | **Cheater** | Dev mode + free plant selection + unlock all Odyssey plants + unlimited sun / bean / coin + max sun cap + reroll that grows the more you use it (Gods Evolved, Odyssey, ...) + Odyssey shop economy (buying / rerolling **adds** points instead of spending, >= 50k points per zombie kill, zombie modifiers can still be skipped). |
| `F6` | Modifier Search ⚠️ *unstable* | Read-only "glass" window (uGUI) listing every Odyssey modifier, searchable. |
| `F7` + `0`-`9` | Drop Metal Object | Hold `F7` and press a number to spawn a metal object at the mouse cursor (see list below). While `F7` is held the game's letter/number hotkeys (shovel, glove, ...) are paused. |
| `Insert` | Help ⚠️ *unstable* | Toggles the help overlay. |

> `F1` (Unlimited Sun) was merged into `F5` and removed.

### Metal objects (F7 drop)

| Key | Metal object |
|-----|--------------|
| `F7` + `0` | Bucket |
| `F7` + `1` | Helmet |
| `F7` + `2` | Jackbox |
| `F7` + `3` | Pickaxe |
| `F7` + `4` | Machine |
| `F7` + `5` | SuperMachine |
| `F7` + `6` | Jumper |
| `F7` + `7` | Ladder |
| `F7` + `8` | IronHead |
| `F7` + `9` | RedIronHead |
| `F7` + `-` | Door |
| `F7` + `=` | PortalHeart |

## Building from source

Requirements: **.NET 6 SDK**, plus the `MelonLoader\net6` and `MelonLoader\Il2CppAssemblies`
folders from your game install.

1. Open `PvZFusion_UdonCheats.csproj` and set `<GameDir>` to your game folder (the one containing `MelonLoader` and `Mods`).
2. Run:
   ```bash
   dotnet build -c Debug
   ```
3. Output: `bin\PvZFusion_UdonCheats.dll`.

## Notes

- Every patch is wrapped in its own `try/catch` — a failing patch only logs
  `Patch FAILED ...` and never crashes the game.
- Not affiliated with the game or the original `PVZ_Hyper_Fusion` mod.

## License

MIT


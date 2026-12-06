using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppPlaceRule;
using MelonLoader;
using UnityEngine;
using PvZFusionUdonCheats.Util;

namespace PvZFusionUdonCheats.Patches
{
    /// <summary>
    /// F8 — Titan squeeze. Double-box ("titan") plants cover two tiles, but their
    /// action area is only the left one. The two placement rules that reserve the
    /// right half (DoubleBoxRule / DoubleBoxOverlapRule) are forced to pass for
    /// double-box plant types, so a titan fits on any tile whose LEFT half is valid
    /// (last column, next to another plant, ...).
    ///
    /// Also holds a small, rate-limited diagnostic log (placement + modifier keys)
    /// used to see what the 4.2 game does when planting onto pots / pumpkins.
    /// </summary>
    internal static class PlaceRulePatch
    {
        private const int MaxLogs = 120;
        private static int _logs;

        public static void Apply()
        {
            Type t = typeof(PlaceRulePatch);
            MethodInfo squeeze = AccessTools.Method(t, nameof(SqueezePostfix));
            PatchRunner.PatchAllOverloads(typeof(DoubleBoxRule), "Check", null, squeeze);
            PatchRunner.PatchAllOverloads(typeof(DoubleBoxOverlapRule), "Check", null, squeeze);

            if (!Core.Off("diag"))
            {
                PatchRunner.PatchAllOverloads(typeof(CreatePlant), "SetPlant", AccessTools.Method(t, nameof(SetPlantPrefix)), null);
                PatchRunner.PatchAllOverloads(typeof(Mouse), "SetPlantFromCard", AccessTools.Method(t, nameof(FromCardPrefix)), null);
            }
        }

        // A titan at column c covers tiles c (action tile, left) and c+1 (right, zombie side).
        // Rules:
        //  * placing a titan: the left tile is judged by the game's other rules; the right
        //    tile is ignored (may be occupied by a normal plant or be off-board), but a
        //    titan may not overlap a neighbouring titan (one at c-1 or c+1).
        //  * placing a normal plant on the right half of a titan is allowed.
        private static void SqueezePostfix(Board board, BoardGrid grid, PlantType plantType, ref bool __result)
        {
            try
            {
                if (!Core.TitanSqueeze || grid == null) return;
                int c = grid.theColumn, r = grid.theRow;
                if (TypeMgr.DoubleBoxPlants(plantType))
                {
                    // Tail-to-head is allowed (titan at c-1 or c+1); only the same head tile is blocked.
                    bool overlap = TitanAt(board, c, r);
                    bool want = !overlap;
                    if (want != __result)
                        Log("titan " + plantType + " @" + c + "," + r + " -> " + (want ? "allowed" : "blocked (titan overlap)"));
                    __result = want;
                }
                else if (!__result && TitanAt(board, c - 1, r) && !TitanAt(board, c, r))
                {
                    __result = true;
                    Log("normal " + plantType + " @" + c + "," + r + " -> allowed on titan right half");
                }
            }
            catch { }
        }

        private static bool TitanAt(Board board, int column, int row)
        {
            try
            {
                if (board == null || board.gridSystem == null || column < 0) return false;
                BoardGrid g = board.gridSystem.GetGrid(column, row);
                if (g == null || g.plantList == null) return false;
                foreach (Plant p in g.plantList)
                {
                    if (p != null && !p.dying && TypeMgr.DoubleBoxPlants(p.thePlantType)) return true;
                }
            }
            catch { }
            return false;
        }

        private static void SetPlantPrefix(int newColumn, int newRow, PlantType theSeedType, Plant targetPlant)
        {
            try
            {
                string mods = Modifiers();
                if (targetPlant == null && mods.Length == 0) return;
                Log("SetPlant " + theSeedType + " @" + newColumn + "," + newRow
                    + " target=" + (targetPlant != null ? targetPlant.thePlantType.ToString() : "null")
                    + (mods.Length > 0 ? " held=" + mods : ""));
            }
            catch { }
        }

        private static void FromCardPrefix(int column, int row, PlantType type)
        {
            try
            {
                string mods = Modifiers();
                if (mods.Length == 0) return;
                Log("SetPlantFromCard " + type + " @" + column + "," + row + " held=" + mods);
            }
            catch { }
        }

        private static string Modifiers()
        {
            string s = "";
            if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) s += "Ctrl ";
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) s += "Shift ";
            if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) s += "Alt ";
            return s.Trim();
        }

        public static void Log(string msg)
        {
            if (_logs >= MaxLogs) return;
            _logs++;
            MelonLogger.Msg("[Place] " + msg);
        }
    }
}

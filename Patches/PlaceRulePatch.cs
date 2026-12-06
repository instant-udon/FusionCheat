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

        private static void SqueezePostfix(BoardGrid grid, PlantType plantType, ref bool __result)
        {
            try
            {
                if (!Core.TitanSqueeze) return;
                bool titan = TypeMgr.DoubleBoxPlants(plantType);
                if (titan && !__result)
                {
                    __result = true;
                    Log("squeeze: allowed " + plantType + " at col " + (grid != null ? grid.theColumn : -1) + " row " + (grid != null ? grid.theRow : -1));
                }
            }
            catch { }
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

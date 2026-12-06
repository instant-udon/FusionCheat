using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using PvZFusionUdonCheats.Util;

namespace PvZFusionUdonCheats.Patches
{
    /// <summary>
    /// While the F6 window is open, block the game's alphanumeric shortcut keys so
    /// typing in the search box never triggers in-game hotkeys (shovel, cards, ...).
    /// Function keys / Insert / Escape / Backspace are left alone.
    /// </summary>
    internal static class HotkeyGuard
    {
        public static void Apply()
        {
            MethodInfo pre = AccessTools.Method(typeof(HotkeyGuard), nameof(BlockPrefix));
            TryPatchInput("GetKeyDown", pre);
            TryPatchInput("GetKeyUp", pre);
            TryPatchInput("GetKey", pre);
        }

        private static void TryPatchInput(string name, MethodInfo prefix)
        {
            try
            {
                MethodInfo m = AccessTools.Method(typeof(Input), name, new Type[] { typeof(KeyCode) });
                if (m == null) { MelonLoader.MelonLogger.Warning("[HotkeyGuard] Input." + name + " not found"); return; }
                PatchRunner.PatchMethod(typeof(Input), m, prefix, null);
            }
            catch (Exception e)
            {
                MelonLoader.MelonLogger.Warning("[HotkeyGuard] Input." + name + " patch failed: " + e.Message);
            }
        }

        /// <summary>Set by the mod itself while it reads keys, so its own F7+number combo is not blocked.</summary>
        public static bool Bypass;

        private static int _modLogs;

        private static bool IsModifier(KeyCode k)
        {
            return k == KeyCode.LeftControl || k == KeyCode.RightControl || k == KeyCode.LeftShift
                || k == KeyCode.RightShift || k == KeyCode.LeftAlt || k == KeyCode.RightAlt;
        }

        private static bool BlockPrefix(KeyCode key, ref bool __result)
        {
            if (!Bypass && _modLogs < 40 && IsModifier(key) && !Core.Off("diag"))
            {
                try
                {
                    var m = Il2Cpp.Mouse.Instance;
                    bool holding = m != null && (m.thePlantTypeOnMouse != Il2Cpp.PlantType.Nothing || m.theCardOnMouse != null);
                    if (holding)
                    {
                        _modLogs++;
                        MelonLoader.MelonLogger.Msg("[Keys] game queried " + key + " while holding a card (" + m.thePlantTypeOnMouse + ")");
                    }
                }
                catch { }
            }
            if (Bypass || !IsGameplayHotkey(key)) return true;
            if (!F6Window.Visible && !F7Held()) return true;
            __result = false;
            return false;
        }

        // Uses the string overload of Input.GetKey, which is NOT patched (no recursion).
        private static bool F7Held()
        {
            try { return Input.GetKey("f7"); }
            catch { return false; }
        }

        private static bool IsGameplayHotkey(KeyCode key)
        {
            return (key >= KeyCode.A && key <= KeyCode.Z)
                || (key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
                || (key >= KeyCode.Keypad0 && key <= KeyCode.Keypad9);
        }
    }
}

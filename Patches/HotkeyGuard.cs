using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using PvZFusionTrueCheats.Util;

namespace PvZFusionTrueCheats.Patches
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

        private static bool BlockPrefix(KeyCode key, ref bool __result)
        {
            if (!F6Window.Visible) return true;
            if (IsGameplayHotkey(key))
            {
                __result = false;
                return false;
            }
            return true;
        }

        private static bool IsGameplayHotkey(KeyCode key)
        {
            return (key >= KeyCode.A && key <= KeyCode.Z)
                || (key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
                || (key >= KeyCode.Keypad0 && key <= KeyCode.Keypad9);
        }
    }
}

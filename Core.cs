using System;
using Il2Cpp;
using MelonLoader;
using PvZFusionUdonCheats.Patches;
using UnityEngine;

[assembly: MelonInfo(typeof(PvZFusionUdonCheats.Core), "PvZ Fusion Cheat", "1.2.0", "Cline")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]

namespace PvZFusionUdonCheats
{
    public class Core : MelonMod
    {
        public const string ModName = "PvZ Fusion Cheat";

        // Feature toggles. All default OFF.
        public static bool NoCooldown;      // F2
        public static bool PlantsInvincible; // F3: HP can drop but never below 1 from normal damage
        public static bool ColumnPlant;     // F4
        public static bool DeveloperMode;   // F5: dev mode + select plants + unlock all Odyssey plants

        private static bool _showHelp;
        private static float _hudUntil;
        private static string _toast = "";

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg(ModName + " initializing...");
            try
            {
                PlantPatch.Apply();
                FusionPatch.Apply();
                TravelCheatPatch.Apply();
                HotkeyGuard.Apply();
            }
            catch (Exception e)
            {
                MelonLogger.Error("Patch init error: " + e);
            }
            MelonLogger.Msg(ModName + " ready.");
            MelonLogger.Msg("F2 No Cooldown | F3 Plants cannot die | F4 Column Plant | F5 Cheater | F6 Modifier Editor | F7+N Metal drop (hotkeys paused) | Insert Help");
        }

        public override void OnUpdate()
        {
            try
            {
                HandleKey(KeyCode.F2, ref NoCooldown, "No Cooldown");
                HandleKey(KeyCode.F3, ref PlantsInvincible, "Plants cannot die (HP>=1)");
                HandleKey(KeyCode.F4, ref ColumnPlant, "Column Plant");
                HandleKey(KeyCode.F5, ref DeveloperMode, "Cheater");
                if (Input.GetKeyDown(KeyCode.Insert)) _showHelp = !_showHelp;
                HandleF6();
            }
            catch (Exception e)
            {
                MelonLogger.Error("OnUpdate error: " + e);
            }

            try { F6Window.Update(); }
            catch (Exception e) { MelonLogger.Warning("[F6] " + e.Message); }

            try { MetalDrop.Update(); }
            catch (Exception e) { MelonLogger.Warning("[MetalDrop] " + e.Message); }
        }

        private void HandleF6()
        {
            if (!Input.GetKeyDown(KeyCode.F6)) return;

            if (Board.Instance == null)
            {
                _toast = "[F6] Modifier Search is only available in gameplay";
                _hudUntil = Time.realtimeSinceStartup + 3.5f;
                MelonLogger.Warning("F6 Modifier Search is only available during gameplay.");
                return;
            }

            F6Window.SetVisible(!F6Window.Visible);
            _toast = "[F6] Modifier Search " + (F6Window.Visible ? "ON" : "OFF");
            _hudUntil = Time.realtimeSinceStartup + 3.5f;
            MelonLogger.Msg("Modifier Search -> " + (F6Window.Visible ? "ON" : "OFF"));
        }

        public override void OnLateUpdate()
        {
            try { Continuous.Apply(); }
            catch (Exception e) { MelonLogger.Error("OnLateUpdate error: " + e); }
        }

        public override void OnGUI()
        {
            if (!_showHelp && Time.realtimeSinceStartup > _hudUntil)
                return;

            int x = 12, y = 12;
            GUIStyle style = new GUIStyle();
            style.fontSize = 16;
            style.normal.textColor = Color.yellow;

            if (_showHelp)
            {
                string[] lines =
                {
                    "=== " + ModName + " ===",
                    "[F2] No Cooldown                " + On(NoCooldown),
                    "[F3] Plants cannot die (HP>=1)" + On(PlantsInvincible),
                    "[F4] Column Plant               " + On(ColumnPlant),
                    "[F5] Cheater                     " + On(DeveloperMode),
                    "[F6] Modifier Search             " + On(F6Window.Visible),
                    "[F7]+0-9 Drop metal object (game hotkeys paused while held)",
                    "[Insert] Toggle this help",
                };
                foreach (string line in lines)
                {
                    GUI.Label(new Rect(x, y, 620, 22), line, style);
                    y += 20;
                }
            }
            else if (!string.IsNullOrEmpty(_toast))
            {
                GUI.Label(new Rect(x, y, 620, 26), _toast, style);
            }
        }

        private static string On(bool b)
        {
            return b ? "[ON]" : "[OFF]";
        }

        private void HandleKey(KeyCode key, ref bool state, string name)
        {
            if (Input.GetKeyDown(key))
            {
                state = !state;
                _toast = "[" + key + "] " + name + " " + (state ? "ON" : "OFF");
                _hudUntil = Time.realtimeSinceStartup + 3.5f;
                MelonLogger.Msg(name + " -> " + (state ? "ON" : "OFF"));
            }
        }
    }
}


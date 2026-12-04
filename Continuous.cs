using System;
using System.Collections.Generic;
using Il2Cpp;
using MelonLoader;

namespace PvZFusionUdonCheats
{
    /// <summary>
    /// Applies the persistent (per-frame) parts of each cheat from OnLateUpdate.
    /// </summary>
    internal static class Continuous
    {
        private const int SunCap = 999999999;

        private static readonly HashSet<string> LoggedErrors = new HashSet<string>();

        public static void Apply()
        {
            if (Core.DeveloperMode) ApplySun(); // F5 now includes unlimited sun
            if (Core.DeveloperMode) ApplyGodLuck();
            if (Core.NoCooldown) ApplyNoCooldown();
            if (Core.PlantsInvincible) ApplyClamp();
            if (Core.DeveloperMode || Core.ColumnPlant) ApplyBoardFlags();
            if (Core.DeveloperMode) ApplyDevMode();
        }

        private static void ApplySun()
        {
            try
            {
                Board b = Board.Instance;
                if (b == null) return;
                if (b.maxSun < SunCap) b.maxSun = SunCap;
                if (b.theSun < SunCap) b.theSun = SunCap;
            }
            catch (Exception e) { LogOnce("Sun", e); }
        }

        private static void ApplyGodLuck()
        {
            try
            {
                // TGE (Rogue Shooting / The Gods Evolved): luck pinned to mode cap, unlimited reroll.
                var shooting = Il2CppGameLevel.RogueShooting.ShootingManager.Instance;
                if (shooting != null)
                {
                    // Luck is tied to the lucky damage multiplier: pin to the mode cap
                    // (maxLucky) so it is "nice" without turning plants into one-shots.
                    if (shooting._lucky < shooting.maxLucky) shooting._lucky = shooting.maxLucky;
                    if (shooting.Lucky < shooting.maxLucky) shooting.Lucky = shooting.maxLucky;
                    if (shooting.refreshCount < 999) shooting.refreshCount = 999;
                }
            }
            catch (Exception e) { LogOnce("GodLuck-TGE", e); }

            try
            {
                // Odyssey/Travel luck.
                TravelMgr mgr = TravelMgr.Instance;
                if (mgr == null) return;
                if (mgr.luckyStrike < 999f) mgr.luckyStrike = 999f;
                if (mgr.luckyDamage < 999f) mgr.luckyDamage = 999f;
                TravelData data = mgr.data;
                if (data != null)
                {
                    if (data.moreLuckyStrike < 999f) data.moreLuckyStrike = 999f;
                }
            }
            catch (Exception e) { LogOnce("GodLuck", e); }
        }

        private static void ApplyNoCooldown()
        {
            try
            {
                InGameUI ui = InGameUI.Instance;
                if (ui != null && ui.Cards != null)
                {
                    foreach (CardUI card in ui.Cards)
                    {
                        if (card == null) continue;
                        card.fullCD = 0f;
                        card.CD = 0f;
                        card.isAvailable = true;
                    }
                }
            }
            catch (Exception e) { LogOnce("NoCD-cards", e); }

            foreach (InGameTool tool in new InGameTool[] { Shovel.Instance, Glove.Instance, Hammer.Instance })
            {
                try
                {
                    if (tool == null) continue;
                    tool.fullCD = 0f;
                    tool.CD = 0f;
                    tool.avaliable = true;
                }
                catch (Exception e) { LogOnce("NoCD-tool", e); }
            }
        }

        private static void ApplyClamp()
        {
            try
            {
                Board b = Board.Instance;
                if (b == null || b.boardEntity == null) return;
                var plants = b.boardEntity.plantArray;
                if (plants == null) return;
                foreach (Plant p in plants)
                {
                    if (p == null) continue;
                    Patches.PlantPatch.ClampMinOne(p);
                }
            }
            catch (Exception e) { LogOnce("Clamp", e); }
        }

        private static void ApplyBoardFlags()
        {
            try
            {
                Board b = Board.Instance;
                if (b == null) return;

                Board.BoardTag tag = b.boardTag;

                if (Core.DeveloperMode)
                {
                    tag.disableSelectCard = false;
                    tag.enableTravelPlant = true;
                    tag.enableAllTravelPlant = true;
                    tag.enableTravelBuff = true;
                    tag.isEasyTravel = true;
                }

                if (Core.ColumnPlant)
                {
                    tag.isColumn = true;
                }

                b.boardTag = tag;
            }
            catch (Exception e) { LogOnce("BoardFlags", e); }
        }

        private static void ApplyDevMode()
        {
            try { GameAPP.developerMode = true; }
            catch (Exception e) { LogOnce("DevMode", e); }

            try
            {
                Board b = Board.Instance;
                if (b != null) b.freeCD = true;
            }
            catch (Exception e) { LogOnce("DevMode-freeCD", e); }
        }

        private static void LogOnce(string key, Exception e)
        {
            if (LoggedErrors.Add(key))
                MelonLogger.Warning("[" + key + "] " + e.GetType().Name + ": " + e.Message);
        }
    }
}

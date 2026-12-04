using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using PvZFusionUdonCheats.Util;

namespace PvZFusionUdonCheats.Patches
{
    /// <summary>
    /// F5 — Odyssey economy cheats.
    ///  * Reroll / buy / select modifiers: instead of spending points, GAIN points.
    ///  * Zombie-modifier selection: allow skipping (debuffNeedCount forced to 0).
    /// Uses Board.thePoints (float) as the Odyssey point store.
    /// </summary>
    internal static class TravelCheatPatch
    {
        private static float _beforePoints;
        private static int _beforeMoney;
        private static long _beforeMoneyCount;
        private static int _beforeRefreshCount;

        public static void Apply()
        {
            Type t = typeof(TravelCheatPatch);
            MethodInfo pre = AccessTools.Method(t, nameof(CapturePrefix));
            MethodInfo post = AccessTools.Method(t, nameof(InvertPostfix));

            // Reroll
            PatchRunner.PatchAllOverloads(typeof(TravelData), "Refresh", pre, post);
            // Buy / select (investment shop + buff selection)
            PatchRunner.PatchAllOverloads(typeof(TravelInvestMenu), "SelectBuff", pre, post);
            PatchRunner.PatchAllOverloads(typeof(TravelBuffMenu), "SelectBuff", pre, post);

            // Allow skip in zombie-modifier selection without disabling it for
            // later rounds (do NOT touch withDebuff or force debuffNeedCount).
            MethodInfo skipPrefix = AccessTools.Method(t, nameof(SkipPrefix));
            PatchRunner.PatchAllOverloads(typeof(TravelBuffMenu), "GiveUpBuff", skipPrefix, null);
            PatchRunner.PatchAllOverloads(typeof(TravelBuffMenu), "Quit", skipPrefix, null);
            PatchRunner.PatchAllOverloads(typeof(TravelBuffMenu), "OnBackEnter", skipPrefix, null);

            // Direct money/point mutators: spend becomes gain, zombie points floored.
            MethodInfo getPoint = AccessTools.Method(t, nameof(GetPointPrefix));
            MethodInfo useMoney = AccessTools.Method(t, nameof(UseMoneyPrefix));
            PatchRunner.PatchAllOverloads(typeof(Board), "GetPoint", getPoint, null);
            PatchRunner.PatchAllOverloads(typeof(Board), "UseMoney", useMoney, null);

            // Gods/Evolve reroll: count never decreases.
            MethodInfo reroll = AccessTools.Method(t, nameof(ModifyRefrashTimesPrefix));
            PatchRunner.PatchAllOverloads(typeof(TravelRefresh), "ModifyRefrashTimes", reroll, null);

            // TGE buff reroll: refreshCount increases instead of decreasing.
            MethodInfo refreshPre = AccessTools.Method(t, nameof(RefreshPrefix));
            MethodInfo refreshPost = AccessTools.Method(t, nameof(RefreshPostfix));
            PatchRunner.PatchAllOverloads(typeof(MultipleChoiceMenu), "Refresh", refreshPre, refreshPost);
        }

        private static void CapturePrefix()
        {
            Board b = Board.Instance;
            _beforePoints = (b != null) ? b.thePoints : 0f;
            _beforeMoney = (b != null) ? b.theMoney : 0;
            _beforeMoneyCount = GameAPP.theMoneyCount;
        }

        private static void InvertPostfix()
        {
            if (!Core.DeveloperMode) return;
            try
            {
                const float HugeF = 999999f;
                const int HugeI = 999999;
                const long HugeL = 999999L;

                Board b = Board.Instance;
                if (b != null)
                {
                    // Add instead of subtract on every likely point/money store.
                    if (b.thePoints < _beforePoints) b.thePoints = _beforePoints + (_beforePoints - b.thePoints);
                    if (b.theMoney < _beforeMoney) b.theMoney = _beforeMoney + (_beforeMoney - b.theMoney);
                    // Forceful floor so buying never runs out.
                    if (b.thePoints < HugeF) b.thePoints = HugeF;
                    if (b.theMoney < HugeI) b.theMoney = HugeI;
                }

                if (GameAPP.theMoneyCount < _beforeMoneyCount)
                    GameAPP.theMoneyCount = _beforeMoneyCount + (_beforeMoneyCount - GameAPP.theMoneyCount);
                if (GameAPP.theMoneyCount < HugeL) GameAPP.theMoneyCount = HugeL;
            }
            catch { }
        }

        private static void SkipPrefix(TravelBuffMenu __instance)
        {
            if (!Core.DeveloperMode) return;
            try
            {
                // Clear the "currently picking debuff" flag + the required count
                // only for THIS skip action; withDebuff is left untouched so the
                // zombie-modifier picker keeps appearing every round until Skip.
                __instance.isDebuff = false;
                __instance.debuffNeedCount = 0;
            }
            catch { }
        }

        // Per-zombie points are floored at 50k; a negative grant (shop purchase)
        // becomes a gain instead of a spend.
        private static void GetPointPrefix(ref float count, bool killZombie)
        {
            if (!Core.DeveloperMode) return;
            if (killZombie)
            {
                if (count < 50000f) count = 50000f;
            }
            else if (count < 0f)
            {
                count = -count;
            }
        }

        private static void UseMoneyPrefix(ref int value)
        {
            if (!Core.DeveloperMode) return;
            value = -value; // spend -> gain
        }

        private static void ModifyRefrashTimesPrefix(ref int value)
        {
            if (!Core.DeveloperMode) return;
            if (value < 0) value = -value; // reroll count increases instead of decreasing
        }

        private static void RefreshPrefix()
        {
            var s = Il2CppGameLevel.RogueShooting.ShootingManager.Instance;
            _beforeRefreshCount = (s != null) ? s.refreshCount : 0;
        }

        private static void RefreshPostfix()
        {
            if (!Core.DeveloperMode) return;
            try
            {
                var s = Il2CppGameLevel.RogueShooting.ShootingManager.Instance;
                if (s == null) return;
                if (s.refreshCount < _beforeRefreshCount)
                    s.refreshCount = _beforeRefreshCount + (_beforeRefreshCount - s.refreshCount);
            }
            catch { }
        }
    }
}

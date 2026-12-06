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

            // Odyssey reroll button: the counter grows instead of shrinking.
            PatchRunner.PatchAllOverloads(typeof(TravelRefresh), "ModifyRefrashTimes", AccessTools.Method(t, nameof(ModifyRefrashPrefix)), null);

            // Generic multiple-choice menus (Gods Evolved buffs, ...): after a reroll,
            // the remaining count ends up higher than before (more use -> more rerolls).
            PatchRunner.PatchAllOverloads(typeof(MultipleChoiceMenu), "Refresh",
                AccessTools.Method(t, nameof(MenuRefreshPrefix)), AccessTools.Method(t, nameof(MenuRefreshPostfix)));

            // Zombie-modifier skip: ONLY the explicit "give up" action is touched.
            // Quit / OnBackEnter run as part of normal picking and must never alter
            // debuffNeedCount (that cut the required picks from 2 to 1).
            PatchRunner.PatchAllOverloads(typeof(TravelBuffMenu), "GiveUpBuff", AccessTools.Method(t, nameof(SkipPrefix)), null);

            // Direct money/point mutators: spend becomes gain, zombie points floored.
            MethodInfo getPoint = AccessTools.Method(t, nameof(GetPointPrefix));
            MethodInfo useMoney = AccessTools.Method(t, nameof(UseMoneyPrefix));
            PatchRunner.PatchAllOverloads(typeof(Board), "GetPoint", getPoint, null);
            PatchRunner.PatchAllOverloads(typeof(Board), "UseMoney", useMoney, null);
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

        private static void ModifyRefrashPrefix(ref int value)
        {
            if (!Core.DeveloperMode) return;
            if (value < 0) value = -value;
        }

        private static void MenuRefreshPrefix(MultipleChoiceMenu __instance, bool first, out int __state)
        {
            __state = -1;
            if (!Core.DeveloperMode || first) return;
            try { __state = __instance.refreshCount; } catch { }
        }

        private static void MenuRefreshPostfix(MultipleChoiceMenu __instance, bool first, int __state)
        {
            if (!Core.DeveloperMode || first || __state < 0) return;
            try
            {
                int want = __state + 1;
                if (__instance.refreshCount < want) __instance.refreshCount = want;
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
    }
}

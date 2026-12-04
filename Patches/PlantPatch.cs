using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using PvZFusionUdonCheats.Util;

namespace PvZFusionUdonCheats.Patches
{
    /// <summary>
    /// F3 — Plants never die from ordinary damage.
    /// Caps incoming damage so HP can decrease (firing HP-based effects) but never
    /// reaches 0 from normal damage. Self-destruct / explode / lifetime (Die, Explode)
    /// are intentionally NOT touched.
    /// </summary>
    internal static class PlantPatch
    {
        public static void Apply()
        {
            Type t = typeof(PlantPatch);

            PatchRunner.PatchAllOverloads(typeof(Plant), "TakeDamage", AccessTools.Method(t, nameof(TakeDamagePrefix)), null);
            PatchRunner.PatchAllOverloads(typeof(Plant), "RealTakeDamage", AccessTools.Method(t, nameof(RealTakeDamagePrefix)), null);
            PatchRunner.PatchAllOverloads(typeof(Plant), "DecreaseHealth", AccessTools.Method(t, nameof(DecreaseHealthPrefix)), null);
            PatchRunner.PatchAllOverloads(typeof(Plant), "ModifyHealth", AccessTools.Method(t, nameof(ModifyHealthPrefix)), null);
            PatchRunner.PatchAllOverloads(typeof(Plant), "Crashed", AccessTools.Method(t, nameof(CrashedPrefix)), null);
            PatchRunner.PatchAllOverloads(typeof(Plant), "Die", AccessTools.Method(t, nameof(DiePrefix)), null);
        }

        private static void TakeDamagePrefix(Plant __instance, ref int damage)
        {
            if (!Core.PlantsInvincible) return;
            CapDamage(__instance.thePlantHealth, ref damage);
        }

        private static void RealTakeDamagePrefix(Plant __instance, ref int damage)
        {
            if (!Core.PlantsInvincible) return;
            CapDamage(__instance.thePlantHealth, ref damage);
        }

        private static void DecreaseHealthPrefix(Plant __instance, ref int value)
        {
            if (!Core.PlantsInvincible) return;
            CapDamage(__instance.thePlantHealth, ref value);
        }

        private static void ModifyHealthPrefix(Plant __instance, ref float value, bool add)
        {
            if (!Core.PlantsInvincible) return;
            if (add) return; // healing untouched
            int hp = __instance.thePlantHealth;
            if (hp > 0 && value >= hp) value = hp - 1f;
            if (value < 0f) value = 0f;
        }

        private static bool CrashedPrefix(Plant __instance)
        {
            if (!Core.PlantsInvincible) return true;
            ClampAlive(__instance);
            return false; // crush is an enemy insta-kill, not a self-destruct mechanic
        }

        private static void CapDamage(int hp, ref int damage)
        {
            if (hp > 0 && damage >= hp) damage = hp - 1;
            if (damage < 0) damage = 0;
        }

        private static bool DiePrefix(Plant __instance, PlantDieReason reason)
        {
            if (!Core.PlantsInvincible) return true;
            if (reason == PlantDieReason.ByMix) return true; // allow fusion
            if (__instance.dying) return true; // allow already-dying (self-destruct / expiry)
            ClampAlive(__instance); // keep >=1 HP and clear death flags
            return false; // block external insta-kill (boss) on a healthy plant
        }

        public static void ClampAlive(Plant p)
        {
            try
            {
                if (p == null) return;
                if (p.thePlantHealth < 1) p.thePlantHealth = 1;
                p.isCrashed = false;
                p.dying = false;
            }
            catch { }
        }

        public static void ClampMinOne(Plant p)
        {
            try
            {
                if (p == null || p.dying) return;
                if (p.thePlantHealth < 1) p.thePlantHealth = 1;
            }
            catch { }
        }
    }
}

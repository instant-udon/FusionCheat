using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using PvZFusionUdonCheats.Util;

namespace PvZFusionUdonCheats.Patches
{
    /// <summary>
    /// F3 — Plants cannot die from ordinary means (HP floor = 1).
    ///  * Damage is capped at (hp - 1) in every damage chokepoint, so HP can still
    ///    drop (HP-based effects keep firing) but never reaches 0.
    ///  * A real zombie crush (Plant.Crashed with a zombie) is blocked.
    ///  * Plant.Die / Explode / lifetime / fusion (Die(ByMix)) / shovel are NOT touched,
    ///    so self-destructing plants, fusion and Gods Evolved keep working.
    ///  * ModifyHealth (max-HP multiplier source) is intentionally NOT patched.
    /// </summary>
    internal static class PlantPatch
    {
        public static void Apply()
        {
            Type t = typeof(PlantPatch);
            MethodInfo post = AccessTools.Method(t, nameof(FloorPostfix));

            PatchRunner.PatchAllOverloads(typeof(Plant), "TakeDamage", AccessTools.Method(t, nameof(TakeDamagePrefix)), post);
            PatchRunner.PatchAllOverloads(typeof(Plant), "RealTakeDamage", AccessTools.Method(t, nameof(RealTakeDamagePrefix)), post);

            PatchRunner.PatchAllOverloads(typeof(Plant), "DecreaseHealth", AccessTools.Method(t, nameof(DecreaseHealthPrefix)), post);

            PatchRunner.PatchAllOverloads(typeof(Plant), "Crashed", AccessTools.Method(t, nameof(CrashedPrefix)), null);

            // Patching plant SUBCLASS overrides crashes the 4.2 runtime (coreclr AV right
            // after load, even for a single method), so it is opt-in for debugging only.
            if (Core.Off("subclass-on")) PatchSubclassOverrides(t, post);
        }

        // Many plant subclasses override TakeDamage / DecreaseHealth with their own
        // native method; Harmony only hooks the declaring class, so hook them too.
        private static void PatchSubclassOverrides(Type t, MethodInfo post)
        {
            MethodInfo takeDmg = AccessTools.Method(t, nameof(TakeDamagePrefix));
            MethodInfo decHp = AccessTools.Method(t, nameof(DecreaseHealthPrefix));
            int ok = 0, fail = 0, idx = -1, lo = 0, hi = int.MaxValue;
            Core.Range("sub", ref lo, ref hi); // debug bisect: "sub=10-20" in UdonCheats.off
            try
            {
                foreach (Type sub in typeof(Plant).Assembly.GetTypes())
                {
                    if (sub == typeof(Plant) || !sub.IsSubclassOf(typeof(Plant))) continue;
                    foreach (MethodInfo m in AccessTools.GetDeclaredMethods(sub))
                    {
                        MethodInfo pre = null;
                        if (m.Name == "TakeDamage") pre = takeDmg;
                        else if (m.Name == "DecreaseHealth") pre = decHp;
                        if (pre == null) continue;
                        // Only damage-style signatures (int damage/value); skips e.g. Chomper.DecreaseHealth(float dt).
                        ParameterInfo[] ps = m.GetParameters();
                        if (ps.Length == 0 || ps[0].ParameterType != typeof(int)) continue;
                        if (pre == decHp && ps[0].Name != "value") continue;
                        if (pre == takeDmg && ps[0].Name != "damage") continue;
                        idx++;
                        if (idx < lo || idx > hi) continue;
                        if (lo > 0 || hi < int.MaxValue) MelonLoader.MelonLogger.Msg("[sub] #" + idx + " " + sub.Name + "." + m.Name + "(" + ps[0].Name + ")");
                        if (PatchRunner.PatchMethod(sub, m, pre, post, false)) ok++; else fail++;
                    }
                }
            }
            catch (Exception e)
            {
                MelonLoader.MelonLogger.Warning("[PlantPatch] subclass scan failed: " + e.Message);
            }
            MelonLoader.MelonLogger.Msg("[PlantPatch] subclass overrides patched: " + ok + " ok, " + fail + " failed");
        }

        private static void TakeDamagePrefix(Plant __instance, ref int damage)
        {
            if (!Core.PlantsInvincible) return;
            Cap(__instance, ref damage);
        }

        private static void RealTakeDamagePrefix(Plant __instance, ref int damage)
        {
            if (!Core.PlantsInvincible) return;
            Cap(__instance, ref damage);
        }

        private static void DecreaseHealthPrefix(Plant __instance, ref int value)
        {
            if (!Core.PlantsInvincible) return;
            Cap(__instance, ref value);
        }

        // Safety net right after a damage call: if HP still ended below 1 without the
        // plant actually dying/being crushed, put it back at 1.
        private static void FloorPostfix(Plant __instance)
        {
            if (!Core.PlantsInvincible) return;
            try
            {
                if (__instance == null || __instance.dying || __instance.isCrashed) return;
                if (__instance.thePlantHealth < 1) __instance.thePlantHealth = 1;
            }
            catch { }
        }

        // Block only a real enemy crush (zombie != null). Crashed without a zombie is
        // part of other mechanics (fusion consume etc.) and must go through.
        private static bool CrashedPrefix(Plant __instance, Zombie zombie)
        {
            if (!Core.PlantsInvincible) return true;
            if (zombie == null) return true;
            return false;
        }

        private static void Cap(Plant p, ref int damage)
        {
            try
            {
                if (p == null || p.dying || p.isCrashed) return;
                int hp = p.thePlantHealth;
                if (hp > 0 && damage >= hp) damage = hp - 1;
                if (damage < 0) damage = 0;
            }
            catch { }
        }
    }
}


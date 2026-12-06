using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MelonLoader;

namespace PvZFusionUdonCheats.Util
{
    internal static class PatchRunner
    {
        private static readonly HarmonyLib.Harmony Harmony = new HarmonyLib.Harmony("pvzfusion.udoncheats");

        /// <summary>
        /// Patches every declared method with the given name. Each overload is patched
        /// individually so that a single mismatched overload cannot abort the others.
        /// </summary>
        public static int PatchAllOverloads(Type type, string methodName, MethodInfo prefix, MethodInfo postfix)
        {
            MethodInfo[] methods = AccessTools.GetDeclaredMethods(type)
                .Where(m => m.Name == methodName)
                .ToArray();

            if (methods.Length == 0)
            {
                MelonLogger.Warning("Patch: no method " + type.Name + "." + methodName);
                return 0;
            }

            int ok = 0;
            foreach (MethodInfo m in methods)
            {
                if (PatchMethod(type, m, prefix, postfix))
                    ok++;
            }
            return ok;
        }

        public static bool PatchMethod(Type type, MethodInfo method, MethodInfo prefix, MethodInfo postfix, bool log = true)
        {
            try
            {
                HarmonyLib.HarmonyMethod hp = prefix != null ? new HarmonyLib.HarmonyMethod(prefix) : null;
                HarmonyLib.HarmonyMethod hpo = postfix != null ? new HarmonyLib.HarmonyMethod(postfix) : null;
                Harmony.Patch(method, hp, hpo);
                if (log) MelonLogger.Msg("Patched " + type.Name + "." + method.Name);
                return true;
            }
            catch (Exception e)
            {
                MelonLogger.Warning("Patch FAILED " + type.Name + "." + method.Name + ": " + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }
    }
}

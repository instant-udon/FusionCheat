using System;
using System.Collections.Generic;
using Il2Cpp;

namespace PvZFusionUdonCheats
{
    /// <summary>
    /// Builds the list of Odyssey modifier labels (index + name + plant) used by the
    /// F6 window. Uses Enum.GetValues (pure .NET) plus guarded dictionary lookups so
    /// a stripped method can never crash the mod.
    /// </summary>
    internal static class ModifierData
    {
        private static readonly HashSet<string> Logged = new HashSet<string>();

        public static List<string> Build(string filter)
        {
            var list = new List<string>();
            try { AddAdv(list, filter); }
            catch (Exception e) { LogOnce("[ModifierData] AdvBuff failed: " + e.GetType().Name + ": " + e.Message); }
            try { AddUlti(list, filter); }
            catch (Exception e) { LogOnce("[ModifierData] UltiBuff failed: " + e.GetType().Name + ": " + e.Message); }
            try { AddDeb(list, filter); }
            catch (Exception e) { LogOnce("[ModifierData] Debuff failed: " + e.GetType().Name + ": " + e.Message); }
            return list;
        }

        private static void AddAdv(List<string> list, string filter)
        {
            var texts = TravelDictionary.advancedBuffsText;
            if (texts == null) return;
            var pairs = TravelDictionary.AdvBuffPlantPairs;

            foreach (AdvBuff b in Enum.GetValues(typeof(AdvBuff)))
            {
                if (!texts.ContainsKey(b)) continue;
                string name = texts[b];
                if (string.IsNullOrEmpty(name)) name = "AdvBuff#" + (int)b;

                string plant = "";
                if (pairs != null && pairs.ContainsKey(b)) plant = "Plant#" + (int)pairs[b];

                string label = "[Adv#" + (int)b + "] " + name + (plant.Length > 0 ? "  (" + plant + ")" : "");
                if (Matches(label, filter)) list.Add(label);
            }
        }

        private static void AddUlti(List<string> list, string filter)
        {
            var texts = TravelDictionary.ultimateBuffsText;
            if (texts == null) return;

            foreach (UltiBuff b in Enum.GetValues(typeof(UltiBuff)))
            {
                if (!texts.ContainsKey(b)) continue;
                string name = texts[b];
                if (string.IsNullOrEmpty(name)) name = "UltiBuff#" + (int)b;
                string label = "[Ulti#" + (int)b + "] " + name;
                if (Matches(label, filter)) list.Add(label);
            }
        }

        private static void AddDeb(List<string> list, string filter)
        {
            var data = TravelDictionary.debuffData;
            if (data == null) return;

            foreach (TravelDebuff b in Enum.GetValues(typeof(TravelDebuff)))
            {
                if (!data.ContainsKey(b)) continue;
                string name = null;
                try { var t = data[b]; if (t != null) name = t.Item1; }
                catch { }
                if (string.IsNullOrEmpty(name)) name = "Debuff#" + (int)b;
                string label = "[Deb#" + (int)b + "] " + name;
                if (Matches(label, filter)) list.Add(label);
            }
        }

        private static bool Matches(string label, string filter)
        {
            return string.IsNullOrEmpty(filter) || label.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void LogOnce(string msg)
        {
            if (Logged.Add(msg))
                MelonLoader.MelonLogger.Warning(msg);
        }
    }
}

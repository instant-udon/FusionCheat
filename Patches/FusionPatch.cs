using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using PvZFusionTrueCheats.Util;

namespace PvZFusionTrueCheats.Patches
{
    /// <summary>
    /// Fusion cleanup — avoid "ghost plants" / locked tiles after fusing.
    ///
    /// The fusion flow consumes ingredient plants via Plant.Die(PlantDieReason.ByMix)
    /// and the result plant receives Plant.OnMix(p1, p2). If an ingredient lingers
    /// (still in the board plant list or still occupying its grid cell), it shows a
    /// stale HP bar and blocks the tile. This postfix force-cleans clearly-dead
    /// ingredients after the mix completes.
    /// </summary>
    internal static class FusionPatch
    {
        private static bool _logged;

        public static void Apply()
        {
            // DISABLED on 4.0.5.
            // Plant.OnMix(Plant p1, Plant p2) is invoked with pointers to ingredient
            // plants that are already freed at call time. Harmony's il2cpp bridge
            // marshals p1/p2 from raw IntPtr to managed Plant *before* the postfix
            // body runs (Il2CppObjectPool.Get -> il2cpp_object_get_class), and a
            // dangling pointer there throws AccessViolationException and crashes the
            // game. A postfix cannot safely inspect p1/p2, so the patch is turned off.
            MelonLogger.Warning("[Fusion] OnMix cleanup disabled: OnMix args can be dangling IntPtr in this build.");
        }

        private static void OnMixPostfix(Plant __instance, Plant p1, Plant p2)
        {
            try { CleanupIngredient(__instance, p1); } catch { }
            try { CleanupIngredient(__instance, p2); } catch { }
        }

        private static void CleanupIngredient(Plant result, Plant p)
        {
            if (p == null || ReferenceEquals(p, result)) return;

            bool dead = p.dying || p.isCrashed || p.thePlantHealth <= 0;
            if (!dead) return;

            Board b = Board.Instance;
            if (b == null || b.boardEntity == null) return;

            var arr = b.boardEntity.plantArray;
            if (arr != null && arr.Contains(p))
            {
                arr.Remove(p);
                LogOnce();
            }

            if (b.gridSystem != null && b.gridSystem.viewable != null)
            {
                foreach (BoardGrid g in b.gridSystem.viewable)
                {
                    if (g == null) continue;
                    try
                    {
                        if (g.RemovePlant(p)) LogOnce();
                    }
                    catch { }
                }
            }
        }

        private static void LogOnce()
        {
            if (!_logged)
            {
                _logged = true;
                MelonLogger.Msg("[Fusion] cleaned up a lingering fusion ingredient (ghost plant / tile).");
            }
        }
    }
}

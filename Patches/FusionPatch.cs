using MelonLoader;

namespace PvZFusionUdonCheats.Patches
{
    /// <summary>
    /// Fusion is intentionally left untouched. F3 only caps damage and blocks a real zombie
    /// crush, it never blocks Die / Crashed(no zombie) / OnMix, so fusion and Gods Evolved
    /// consume their ingredients normally. The old OnMix cleanup hook was removed (it
    /// crashed the game with dangling IntPtr arguments).
    /// </summary>
    internal static class FusionPatch
    {
        public static void Apply()
        {
            MelonLogger.Msg("[Fusion] no hooks (F3 does not interfere with fusion).");
        }
    }
}

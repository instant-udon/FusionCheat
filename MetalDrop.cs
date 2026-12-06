using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace PvZFusionUdonCheats
{
    /// <summary>
    /// F7 + number: drop a metal object (BucketType) at the mouse cursor.
    /// F7+0 Bucket, F7+1 Helmet, F7+2 Jackbox, F7+3 Pickaxe, F7+4 Machine,
    /// F7+5 SuperMachine, F7+6 Jumper, F7+7 Ladder, F7+8 IronHead,
    /// F7+9 RedIronHead, F7+- Door, F7+= PortalHeart.
    /// </summary>
    internal static class MetalDrop
    {
        public static void Update()
        {
            if (!Input.GetKey(KeyCode.F7)) return;
            Patches.HotkeyGuard.Bypass = true; // let our own F7+number reads through the guard
            try
            {
                BucketType? t = null;
                if (Input.GetKeyDown(KeyCode.Alpha0)) t = BucketType.Bucket;
                else if (Input.GetKeyDown(KeyCode.Alpha1)) t = BucketType.Helmet;
                else if (Input.GetKeyDown(KeyCode.Alpha2)) t = BucketType.Jackbox;
                else if (Input.GetKeyDown(KeyCode.Alpha3)) t = BucketType.Pickaxe;
                else if (Input.GetKeyDown(KeyCode.Alpha4)) t = BucketType.Machine;
                else if (Input.GetKeyDown(KeyCode.Alpha5)) t = BucketType.SuperMachine;
                else if (Input.GetKeyDown(KeyCode.Alpha6)) t = BucketType.Jumper;
                else if (Input.GetKeyDown(KeyCode.Alpha7)) t = BucketType.Ladder;
                else if (Input.GetKeyDown(KeyCode.Alpha8)) t = BucketType.IronHead;
                else if (Input.GetKeyDown(KeyCode.Alpha9)) t = BucketType.RedIronHead;
                else if (Input.GetKeyDown(KeyCode.Minus)) t = BucketType.Door;
                else if (Input.GetKeyDown(KeyCode.Equals)) t = BucketType.PortalHeart;

                if (t.HasValue) Drop(t.Value);
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[MetalDrop] " + e.GetType().Name + ": " + e.Message);
            }
            finally { Patches.HotkeyGuard.Bypass = false; }
        }

        private static void Drop(BucketType type)
        {
            Board board = Board.Instance;
            if (board == null) return;
            ItemManager mgr = GameAPP.itemManager;
            if (mgr == null) return;
            Camera cam = Camera.main;
            if (cam == null) return;

            Vector3 wp = cam.ScreenToWorldPoint(Input.mousePosition);
            mgr.SetBucket(board, type, new Vector2(wp.x, wp.y));
            MelonLogger.Msg("[MetalDrop] dropped " + type + " at mouse");
        }
    }
}


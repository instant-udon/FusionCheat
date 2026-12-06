using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppGameLevel.RogueShooting;
using MelonLoader;
using UnityEngine;

namespace PvZFusionUdonCheats
{
    /// <summary>
    /// Applies the persistent (per-frame) parts of each cheat from OnLateUpdate.
    /// </summary>
    internal static class Continuous
    {
        private const int SunCap = 999999999;
        private const int BeanCap = 99999999;      // int.MaxValue headroom so "+gain" never overflows
        private const long CoinCap = 999999999L;
        private const float PointCap = 99999999f;
        private const int RerollFloor = 5;

        private static readonly HashSet<string> LoggedErrors = new HashSet<string>();

        // Original board flags, saved when a cheat turns ON and restored when it turns OFF.
        private static IntPtr _devBoard;
        private static bool _devApplied;
        private static bool _oSelect, _oTravelPlant, _oAllTravelPlant, _oTravelBuff, _oFreeCD;

        private static IntPtr _colBoard;
        private static bool _colApplied;
        private static bool _oColumn;

        private static bool _devModeApplied, _oDevMode;

        private static IntPtr _shootPtr;
        private static int _shootLast = -1;
        private static float _nextScan;

        public static void Apply()
        {
            if (Core.DeveloperMode) ApplyEconomy();
            if (Core.NoCooldown) ApplyNoCooldown();
            ApplyBoardFlags();
            ApplyDevMode();
        }

        // F5: unlimited sun / bean / coin / points + max cap + ever-growing rerolls.
        private static void ApplyEconomy()
        {
            try
            {
                Board b = Board.Instance;
                if (b != null)
                {
                    if (b.maxSun < SunCap) b.maxSun = SunCap;
                    if (b.theSun < SunCap) b.theSun = SunCap;
                    if (b.maxMoney < BeanCap) b.maxMoney = BeanCap;
                    if (b.theMoney < BeanCap) b.theMoney = BeanCap;
                    if (b.thePoints < PointCap) b.thePoints = PointCap;
                }
                if (GameAPP.theMoneyCount < CoinCap) GameAPP.theMoneyCount = CoinCap;
            }
            catch (Exception e) { LogOnce("Economy", e); }

            ApplyShootingReroll();
            ApplyTravelReroll();
        }

        // The Gods Evolved / rogue-shooting reroll: never below the floor, and every
        // time the game spends one the pool grows by one instead (the more you use, the more you get).
        private static void ApplyShootingReroll()
        {
            try
            {
                ShootingManager sm = ShootingManager.Instance;
                if (sm == null) { _shootPtr = IntPtr.Zero; _shootLast = -1; return; }
                if (sm.Pointer != _shootPtr) { _shootPtr = sm.Pointer; _shootLast = -1; }

                int cur = sm.refreshCount;
                if (_shootLast >= 0 && cur < _shootLast) cur = _shootLast + 1;
                if (cur < RerollFloor) cur = RerollFloor;
                if (cur != sm.refreshCount) sm.refreshCount = cur;
                _shootLast = cur;
            }
            catch (Exception e) { LogOnce("ShootReroll", e); }
        }

        // Odyssey reroll button (TravelRefresh). Spending is inverted in TravelCheatPatch;
        // here we only make sure the counter is not stuck at 0 when the menu opens.
        private static void ApplyTravelReroll()
        {
            try
            {
                if (Time.realtimeSinceStartup < _nextScan) return;
                _nextScan = Time.realtimeSinceStartup + 0.5f;
                TravelRefresh tr = UnityEngine.Object.FindObjectOfType<TravelRefresh>();
                if (tr != null && tr.refreshTimes < RerollFloor) tr.SetRefrashTimes(RerollFloor);
            }
            catch (Exception e) { LogOnce("TravelReroll", e); }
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

        // F4 column plant + F5 Odyssey plant selection. Original flags are saved when a
        // cheat turns ON and restored when it turns OFF or the board changes.
        // NOTE: isEasyTravel is deliberately NOT touched - forcing it cut the number of
        // zombie modifiers the player has to pick in Cursed Purgatory from 2 to 1.
        private static void ApplyBoardFlags()
        {
            try
            {
                Board b = Board.Instance;
                IntPtr cur = b != null ? b.Pointer : IntPtr.Zero;

                // ---- F5 ----
                if (_devApplied && (cur != _devBoard || !Core.DeveloperMode))
                {
                    if (cur == _devBoard && b != null)
                    {
                        Board.BoardTag t = b.boardTag;
                        t.disableSelectCard = _oSelect;
                        t.enableTravelPlant = _oTravelPlant;
                        t.enableAllTravelPlant = _oAllTravelPlant;
                        t.enableTravelBuff = _oTravelBuff;
                        b.boardTag = t;
                        b.freeCD = _oFreeCD;
                    }
                    _devApplied = false;
                }
                if (Core.DeveloperMode && b != null)
                {
                    Board.BoardTag t = b.boardTag;
                    if (!_devApplied)
                    {
                        _devBoard = cur;
                        _oSelect = t.disableSelectCard;
                        _oTravelPlant = t.enableTravelPlant;
                        _oAllTravelPlant = t.enableAllTravelPlant;
                        _oTravelBuff = t.enableTravelBuff;
                        _oFreeCD = b.freeCD;
                        _devApplied = true;
                    }
                    t.disableSelectCard = false;
                    t.enableTravelPlant = true;
                    t.enableAllTravelPlant = true;
                    t.enableTravelBuff = true;
                    b.boardTag = t;
                    b.freeCD = true;
                }

                // ---- F4 ----
                if (_colApplied && (cur != _colBoard || !Core.ColumnPlant))
                {
                    if (cur == _colBoard && b != null)
                    {
                        Board.BoardTag t = b.boardTag;
                        t.isColumn = _oColumn;
                        b.boardTag = t;
                    }
                    _colApplied = false;
                }
                if (Core.ColumnPlant && b != null)
                {
                    Board.BoardTag t = b.boardTag;
                    if (!_colApplied)
                    {
                        _colBoard = cur;
                        _oColumn = t.isColumn;
                        _colApplied = true;
                    }
                    t.isColumn = true;
                    b.boardTag = t;
                }
            }
            catch (Exception e) { LogOnce("BoardFlags", e); }
        }

        private static void ApplyDevMode()
        {
            try
            {
                if (Core.DeveloperMode)
                {
                    if (!_devModeApplied) { _oDevMode = GameAPP.developerMode; _devModeApplied = true; }
                    GameAPP.developerMode = true;
                }
                else if (_devModeApplied)
                {
                    GameAPP.developerMode = _oDevMode;
                    _devModeApplied = false;
                }
            }
            catch (Exception e) { LogOnce("DevMode", e); }
        }

        private static void LogOnce(string key, Exception e)
        {
            if (LoggedErrors.Add(key))
                MelonLogger.Warning("[" + key + "] " + e.GetType().Name + ": " + e.Message);
        }
    }
}


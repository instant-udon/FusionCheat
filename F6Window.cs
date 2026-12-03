using System;
using System.Collections.Generic;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace PvZFusionTrueCheats
{
    /// <summary>
    /// F6 — self-contained uGUI "glass" window (Canvas + Image + Text), designed by
    /// this mod and independent of the game UI / IMGUI (avoids stripped GUILayout).
    /// </summary>
    internal static class F6Window
    {
        private static GameObject _root;
        private static RectTransform _closeRt;
        private static Text _searchText;
        private static Text _statusText;
        private static Transform _listParent;
        private static string _search = "";
        private static Font _font;
        private static readonly List<GameObject> Rows = new List<GameObject>();

        private const float PanelW = 600f;
        private const float PanelH = 660f;
        private const float Left = -PanelW / 2f + 24f;
        private const int RowGap = 28;
        private const int MaxRows = 18;
        private const float ListTop = 196f;

        public static bool Visible => _root != null;

        public static void SetVisible(bool visible)
        {
            if (visible) Show();
            else Hide();
        }

        private static void Show()
        {
            if (_root != null) return;
            try { BuildUI(); }
            catch (Exception e) { MelonLogger.Error("[F6] UI build failed: " + e); }
        }

        private static void Hide()
        {
            if (_root != null)
            {
                try { UnityEngine.Object.Destroy(_root); } catch { }
                _root = null;
            }
            Rows.Clear();
        }

        private static Font GetFont()
        {
            Font f = null;
            try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
            if (f == null) { try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { } }
            return f;
        }

        private static GameObject NewUI(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void SetRect(GameObject go, Vector2 anchor, Vector2 size, Vector2 pos, Vector2 pivot)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
        }

        private static void BuildUI()
        {
            _font = GetFont();

            _root = new GameObject("PvZ_F6_Window");
            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32760;

            try
            {
                var scaler = _root.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
            }
            catch { }

            var panel = NewUI("Panel", _root.transform);
            var panelImg = panel.AddComponent<Image>();
            panelImg.color = new Color(0.06f, 0.10f, 0.18f, 0.92f);
            SetRect(panel, new Vector2(0.5f, 0.5f), new Vector2(PanelW, PanelH), Vector2.zero, new Vector2(0.5f, 0.5f));

            var title = NewUI("Title", panel.transform);
            var titleTxt = title.AddComponent<Text>();
            titleTxt.text = "Modifier Search";
            titleTxt.font = _font;
            titleTxt.fontSize = 28;
            titleTxt.color = Color.white;
            titleTxt.alignment = TextAnchor.MiddleLeft;
            SetRect(title, new Vector2(0.5f, 0.5f), new Vector2(PanelW - 100f, 40f), new Vector2(Left, PanelH / 2f - 34f), new Vector2(0f, 1f));

            var close = NewUI("Close", panel.transform);
            var closeImg = close.AddComponent<Image>();
            closeImg.color = new Color(0.85f, 0.28f, 0.28f, 0.95f);
            SetRect(close, new Vector2(0.5f, 0.5f), new Vector2(42f, 42f), new Vector2(PanelW / 2f - 18f, PanelH / 2f - 18f), new Vector2(1f, 1f));
            _closeRt = close.GetComponent<RectTransform>();

            var closeTxt = NewUI("CloseTxt", close.transform).AddComponent<Text>();
            closeTxt.text = "X";
            closeTxt.font = _font;
            closeTxt.fontSize = 24;
            closeTxt.color = Color.white;
            closeTxt.alignment = TextAnchor.MiddleCenter;
            closeTxt.rectTransform.anchorMin = Vector2.zero;
            closeTxt.rectTransform.anchorMax = Vector2.one;
            closeTxt.rectTransform.offsetMin = Vector2.zero;
            closeTxt.rectTransform.offsetMax = Vector2.zero;

            var search = NewUI("Search", panel.transform);
            _searchText = search.AddComponent<Text>();
            _searchText.font = _font;
            _searchText.fontSize = 22;
            _searchText.color = new Color(0.75f, 0.85f, 1f);
            _searchText.alignment = TextAnchor.MiddleLeft;
            SetRect(search, new Vector2(0.5f, 0.5f), new Vector2(PanelW - 48f, 30f), new Vector2(Left, PanelH / 2f - 84f), new Vector2(0f, 1f));

            var list = NewUI("List", panel.transform);
            list.AddComponent<RectTransform>();
            _listParent = list.transform;

            var status = NewUI("Status", panel.transform);
            _statusText = status.AddComponent<Text>();
            _statusText.font = _font;
            _statusText.fontSize = 16;
            _statusText.color = new Color(0.6f, 0.7f, 0.8f);
            _statusText.alignment = TextAnchor.MiddleLeft;
            SetRect(status, new Vector2(0.5f, 0.5f), new Vector2(PanelW - 48f, 26f), new Vector2(Left, -PanelH / 2f + 20f), new Vector2(0f, 0f));

            RebuildList();
        }

        private static void RebuildList()
        {
            foreach (var go in Rows)
            {
                if (go != null) { try { UnityEngine.Object.Destroy(go); } catch { } }
            }
            Rows.Clear();
            if (_listParent == null) return;

            var items = ModifierData.Build(_search);
            float y = ListTop;
            int i = 0;
            foreach (var label in items)
            {
                if (i >= MaxRows) break;

                var row = NewUI("Row", _listParent);
                var img = row.AddComponent<Image>();
                img.color = new Color(1f, 1f, 1f, 0.07f);
                SetRect(row, new Vector2(0.5f, 0.5f), new Vector2(PanelW - 48f, RowH(0)), new Vector2(Left, y), new Vector2(0f, 1f));

                var txt = NewUI("Txt", row.transform).AddComponent<Text>();
                txt.text = label;
                txt.font = _font;
                txt.fontSize = 17;
                txt.color = Color.white;
                txt.alignment = TextAnchor.MiddleLeft;
                txt.rectTransform.anchorMin = Vector2.zero;
                txt.rectTransform.anchorMax = Vector2.one;
                txt.rectTransform.offsetMin = new Vector2(12, 2);
                txt.rectTransform.offsetMax = new Vector2(-6, -2);

                Rows.Add(row);
                y -= RowGap;
                i++;
            }

            if (_statusText != null)
                _statusText.text = items.Count + " modifier(s)" + (items.Count > MaxRows ? "  (showing " + MaxRows + " - type to filter)" : "");
            if (_searchText != null)
                _searchText.text = "Search: " + _search;
        }

        private static float RowH(int i)
        {
            return RowGap - 2f;
        }

        public static void Update()
        {
            if (_root == null) return;
            try
            {
                bool changed = false;
                string s = Input.inputString;
                if (!string.IsNullOrEmpty(s))
                {
                    foreach (char c in s)
                    {
                        if (c == '\b') { if (_search.Length > 0) { _search = _search.Substring(0, _search.Length - 1); changed = true; } }
                        else if (c >= ' ') { _search += c; changed = true; }
                    }
                }
                if (Input.GetKeyDown(KeyCode.Backspace) && _search.Length > 0)
                {
                    _search = _search.Substring(0, _search.Length - 1);
                    changed = true;
                }
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    SetVisible(false);
                    return;
                }
                if (changed) RebuildList();

                if (Input.GetMouseButtonDown(0))
                {
                    if (_closeRt != null && RectTransformUtility.RectangleContainsScreenPoint(_closeRt, Input.mousePosition, null))
                        SetVisible(false);
                }
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[F6] update: " + e.GetType().Name + ": " + e.Message);
            }
        }
    }
}

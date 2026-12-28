// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.EditorIcons
{
    internal sealed class IconBrowser : EditorWindow
    {
        private static readonly string[] Sizes = { "16", "32", "64" };
        private static readonly string[] Themes = { "Dark", "Light" };
        [SerializeField] private int size = 1;
        [SerializeField] private int theme = -1;
        [SerializeField] private string query = "";
        private int pack, category;
        private string[] packs, categories;
        private IconCatalog.Entry[] rows;
        private Vector2 scroll;

        [MenuItem("Tools/EditorIcons")]
        private static void Open() => GetWindow<IconBrowser>("EditorIcons").Show();

        private void OnEnable()
        {
            minSize = new Vector2(440, 240);
            // Unity can restore a stale selection after an icon pack was removed.
            if (pack < 0 || pack > IconCatalog.Packs.Count) pack = 0;
            if (theme < 0) theme = EditorGUIUtility.isProSkin ? 0 : 1;
            packs = new[] { "All Packs" }.Concat(IconCatalog.Packs.Select(p => p.name)).ToArray();
            Filter(true);
        }

        private void Filter(bool resetCategory)
        {
            var selected = pack == 0 ? null : IconCatalog.Packs[pack - 1];
            var entries = IconCatalog.Entries.Where(e => selected == null || e.pack == selected);
            if (resetCategory)
            {
                categories = new[] { "All Categories" }.Concat(entries.SelectMany(e => e.categories)
                    .Distinct().OrderBy(s => s, StringComparer.OrdinalIgnoreCase)).ToArray();
                category = 0;
            }
            var words = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            rows = entries.Where(e => (category == 0 || Array.IndexOf(e.categories, categories[category]) >= 0) &&
                words.All(w => e.search.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0)).ToArray();
            scroll = Vector2.zero;
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("EditorIcons", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                size = GUILayout.Toolbar(size, Sizes, EditorStyles.toolbarButton, GUILayout.Width(108));
                GUILayout.Space(6);
                theme = GUILayout.Toolbar(theme, Themes, EditorStyles.toolbarButton, GUILayout.Width(96));
            }
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                EditorGUI.BeginChangeCheck();
                query = EditorGUILayout.TextField(query, EditorStyles.toolbarSearchField, GUILayout.MinWidth(100));
                int previousPack = pack;
                pack = EditorGUILayout.Popup(pack, packs, EditorStyles.toolbarPopup, GUILayout.Width(125));
                category = EditorGUILayout.Popup(category, categories, EditorStyles.toolbarPopup, GUILayout.Width(138));
                if (EditorGUI.EndChangeCheck()) Filter(previousPack != pack);
            }

            int pixels = 16 << size;
            float height = Mathf.Max(60, pixels + 16);
            var area = GUILayoutUtility.GetRect(0, 100000, 0, 100000, GUILayout.ExpandHeight(true));
            if (rows.Length == 0)
            {
                GUI.Label(area, IconCatalog.Entries.Count == 0 ? "No icon packs found" : "No matching icons",
                    EditorStyles.centeredGreyMiniLabel);
            }
            else
            {
                float width = area.width - 17;
                scroll = GUI.BeginScrollView(area, scroll, new Rect(0, 0, width, height * rows.Length));
                int start = Mathf.Max(0, Mathf.FloorToInt(scroll.y / height));
                int end = Mathf.Min(rows.Length, Mathf.CeilToInt((scroll.y + area.height) / height));
                for (int i = start; i < end; i++)
                    DrawRow(rows[i], new Rect(0, height * i, width, height), pixels);
                GUI.EndScrollView();
            }

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                int count = pack == 0 ? IconCatalog.Packs.Count : 1;
                GUILayout.Label($"{rows.Length} icons  ·  {count} icon pack{(count == 1 ? "" : "s")}", EditorStyles.miniLabel);
                if (pack != 0)
                {
                    GUILayout.FlexibleSpace();
                    var selected = IconCatalog.Packs[pack - 1];
                    GUILayout.Label(new GUIContent(selected.author ?? "", selected.id + "\n" + selected.url),
                        EditorStyles.miniLabel);
                }
            }
        }

        private void DrawRow(IconCatalog.Entry entry, Rect row, int pixels)
        {
            bool light = theme == 1;
            float side = row.height - 10;
            var box = new Rect(6, row.y + 5, side, side);
            float gray = light ? .88f : .14f;
            EditorGUI.DrawRect(box, new Color(gray, gray, gray));
            EditorGUI.DrawRect(new Rect(6, row.yMax - 1, row.width - 6, 1), new Color(.5f, .5f, .5f, .2f));
            bool unavailable = false;
            if (Event.current.type == EventType.Repaint)
            {
                var image = entry.Preview(light);
                unavailable = !image;
                if (image)
                    GUI.DrawTexture(new Rect(box.center.x - pixels / 2, box.center.y - pixels / 2, pixels, pixels),
                        image, ScaleMode.ScaleToFit);
                else
                    GUI.Label(box, "—", EditorStyles.centeredGreyMiniLabel);
            }

            float x = box.xMax + 10;
            float y = row.center.y;
            float width = row.width - x - 70;
            string state = unavailable ? " · Preview unavailable" : entry.previewOnly ? " · Preview only" : "";
            string caption = entry.pack.name + " / " + entry.categories[0] + state;
            EditorGUI.LabelField(new Rect(x, y - 25, width, 18), new GUIContent(entry.name, entry.name), EditorStyles.boldLabel);
            EditorGUI.LabelField(new Rect(x, y - 7, width, 16), new GUIContent(entry.id, entry.id), EditorStyles.miniLabel);
            EditorGUI.LabelField(new Rect(x, y + 9, width, 16), new GUIContent(caption, entry.search), EditorStyles.miniLabel);
            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(entry.code)))
            {
                if (GUI.Button(new Rect(row.xMax - 60, y - 10, 54, 20), new GUIContent("Copy", entry.code), EditorStyles.miniButton))
                {
                    EditorGUIUtility.systemCopyBuffer = entry.code;
                    ShowNotification(new GUIContent("Copied " + entry.code));
                }
            }
        }
    }
}

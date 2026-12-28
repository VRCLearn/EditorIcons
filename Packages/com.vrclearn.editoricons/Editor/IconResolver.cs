// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using static VRCLearn.EditorIcons.IconCatalog;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.EditorIcons
{
    public static class IconResolver
    {
        private static Dictionary<Type, MonoScript> scripts;

        static IconResolver()
        {
            EditorApplication.projectChanged += () => scripts = null;
        }

        // Cache script references only. The assigned icon can change without a domain reload.
        private static MonoScript Script(Type type)
        {
            if (scripts == null)
            {
                scripts = new Dictionary<Type, MonoScript>();
                foreach (var script in MonoImporter.GetAllRuntimeMonoScripts())
                {
                    if (!script) continue;
                    var scriptType = script.GetClass();
                    if (scriptType != null) scripts[scriptType] = script;
                }
            }
            return scripts.TryGetValue(type, out var source) ? source : null;
        }

        /// <summary>Return the matching replacement or null. Never modifies the script.</summary>
        public static Texture2D Get(Type type) => Resolve(type, out _);

        /// <summary>Resolve an instance, including the original Unity icon when no rule matches.</summary>
        public static Texture Display(Component component) =>
            component ? Display(component.GetType(), component) : null;

        /// <summary>Resolve the icon for a component type, including when no instance exists.</summary>
        public static Texture Display(Type type, Component component = null)
        {
            if (type == null) return null;
            var replacement = Resolve(type, out var original);
            if (replacement != null) return replacement;
            if (original != null) return original;
            return EditorGUIUtility.ObjectContent(component, type).image;
        }

        private static Texture2D Resolve(Type type, out Texture2D original)
        {
            original = null;
            if (type == null || Rules.Count == 0) return null;
            var current = type;
            while (current != null && !Rules.ContainsKey(current)) current = current.BaseType;
            if (current == null) return null;

            // Always read the concrete script, even when the rule belongs to a base class.
            var script = Script(type);
            if (!script) return null;
            var source = EditorGUIUtility.GetIconForObject(script);
            original = source as Texture2D;
            string guid = null;
            long fileId = 0;
            if (!ReferenceEquals(source, null) && (!source ||
                !AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source, out guid, out fileId) ||
                string.IsNullOrEmpty(guid))) return null;

            for (; current != null; current = current.BaseType)
            {
                if (!Rules.TryGetValue(current, out var list)) continue;
                foreach (var rule in list)
                {
                    if (rule.fileId != fileId || !string.Equals(rule.guid, guid, StringComparison.OrdinalIgnoreCase))
                        continue;
                    var icon = rule.icon.Preview(!EditorGUIUtility.isProSkin);
                    if (icon != null) return icon;
                }
            }
            return null;
        }
    }
}

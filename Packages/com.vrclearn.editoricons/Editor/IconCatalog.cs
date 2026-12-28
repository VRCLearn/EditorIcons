// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.EditorIcons
{
    public static class IconCatalog
    {
        internal sealed class Pack
        {
            internal string id, name, author, url;
            internal readonly Dictionary<string, Entry> icons = new Dictionary<string, Entry>();
        }

        internal sealed class Entry
        {
            internal Pack pack;
            internal string id, name, code, search;
            internal string[] categories;
            internal bool previewOnly;
            internal Func<bool, Texture2D> draw;
            private double darkRetry, lightRetry;

            internal void ResetFailures() => darkRetry = lightRetry = 0;

            internal Texture2D Preview(bool light)
            {
                ref double retry = ref (light ? ref lightRetry : ref darkRetry);
                if (retry > 0 && EditorApplication.timeSinceStartup < retry) return null;
                try
                {
                    var texture = draw(light);
                    retry = 0;
                    return texture;
                }
                catch (Exception error)
                {
                    // Retry transient failures without logging every repaint or disabling the other theme.
                    bool firstFailure = retry == 0;
                    retry = EditorApplication.timeSinceStartup + 5;
                    if (firstFailure)
                        Debug.LogWarning($"EditorIcons: {pack.id}/{id} ({(light ? "light" : "dark")}) failed. {error}");
                    return null;
                }
            }
        }

        internal sealed class Rule
        {
            internal string guid;
            internal long fileId;
            internal Entry icon;
        }

        internal static readonly List<Entry> Entries = new List<Entry>();
        internal static readonly List<Pack> Packs = new List<Pack>();
        internal static readonly Dictionary<Type, List<Rule>> Rules = new Dictionary<Type, List<Rule>>();
        private static readonly Dictionary<string, Pack> ById = new Dictionary<string, Pack>();

        /// <summary>Get catalog artwork, including previews without installed components.</summary>
        public static Texture2D Get(string packId, string iconId) =>
            Get(packId, iconId, !EditorGUIUtility.isProSkin);

        public static Texture2D Get(string packId, string iconId, bool light) =>
            packId != null && iconId != null && ById.TryGetValue(packId, out var pack) &&
            pack.icons.TryGetValue(iconId, out var entry) ? entry.Preview(light) : null;

        static IconCatalog()
        {
            EditorApplication.projectChanged += ResetFailures;
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            Array.Sort(assemblies, (a, b) => string.CompareOrdinal(a.FullName, b.FullName));
            foreach (var assembly in assemblies)
            {
                if (assembly.IsDynamic) continue;
                try { Discover(assembly); }
                catch (Exception error)
                {
                    Debug.LogWarning($"EditorIcons: cannot read metadata for {assembly.FullName}. {error}");
                }
            }
        }

        private static void ResetFailures()
        {
            foreach (var entry in Entries) entry.ResetFailures();
        }

        private static void Discover(Assembly assembly)
        {
            foreach (var metadata in assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
            {
                if (metadata.Key != "VRCLearn.EditorIconRules" || string.IsNullOrEmpty(metadata.Value)) continue;
                try { Register(assembly.GetType(metadata.Value, true)); }
                catch (Exception error)
                {
                    Debug.LogWarning($"EditorIcons: skipped {metadata.Value} in {assembly.FullName}. {error.GetBaseException()}");
                }
            }
        }

        private static void Invoke<T>(Type provider, string name, T callback, bool optional = false)
        {
            var method = provider.GetMethod(name, BindingFlags.Public | BindingFlags.Static,
                null, new[] { typeof(T) }, null);
            if (optional && method == null && provider.GetMethod(name) == null) return;
            if (method == null || method.ReturnType != typeof(void) || method.ContainsGenericParameters)
                throw new MissingMethodException(provider.FullName, name);
            method.Invoke(null, new object[] { callback });
        }

        private static void Register(Type provider)
        {
            // Validate the entire pack before making it visible to consumers.
            var pack = new Pack();
            var entries = new List<Entry>();
            var rules = new List<(Type type, Rule rule)>();
            Invoke<Action<string, string, string, string>>(provider, "RegisterPack", (id, name, author, url) =>
            {
                if (pack.id != null || string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name) || ById.ContainsKey(id))
                    throw new ArgumentException($"Invalid or duplicate pack ID: {id}");
                pack.id = id;
                pack.name = name;
                pack.author = author;
                pack.url = url;
            });
            if (pack.id == null) throw new ArgumentException($"Missing pack ID on {provider.FullName}");

            Invoke<Action<string, string, string[], string, string, bool, Func<bool, Texture2D>>>(
                provider, "RegisterIcons", (id, name, categories, code, keywords, previewOnly, draw) =>
            {
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name) || draw == null ||
                    categories == null || categories.Length == 0 || Array.Exists(categories, string.IsNullOrWhiteSpace))
                    throw new ArgumentException($"Invalid icon in {pack.id}: {id}");
                var entry = new Entry
                {
                    pack = pack, id = id, name = name, categories = categories, code = code,
                    previewOnly = previewOnly, draw = draw,
                    search = $"{pack.name} {id} {name} {string.Join(" ", categories)} {keywords} {code}"
                };
                pack.icons.Add(id, entry);
                entries.Add(entry);
            });

            Invoke<Action<Type, string, long, string>>(provider, "RegisterComponentRules", (type, guid, fileId, id) =>
            {
                if (type == null || !pack.icons.TryGetValue(id, out var entry) ||
                    (guid == null ? fileId != 0 : !Guid.TryParseExact(guid, "N", out _)))
                    throw new ArgumentException($"Invalid component rule in {pack.id}: {id}");
                rules.Add((type, new Rule { guid = guid, fileId = fileId, icon = entry }));
                entry.search += " " + type.FullName;
            }, optional: true);

            ById.Add(pack.id, pack);
            Packs.Add(pack);
            Entries.AddRange(entries);
            foreach (var (type, rule) in rules)
            {
                if (!Rules.TryGetValue(type, out var list)) Rules.Add(type, list = new List<Rule>());
                list.Add(rule);
            }
        }
    }
}

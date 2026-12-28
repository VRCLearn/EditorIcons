using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using VRCLearn.EditorIcons;

[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "BrowserProbe")]

public static class BrokenPack
{
    public static void RegisterPack(Action<string, string, string, string> add) =>
        add("Broken", "Broken", "Tests", null);

    public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add)
    {
        add("partial", "Partial", new[] { "Tests" }, null, null, false, light => Texture2D.whiteTexture);
        throw new InvalidOperationException("Intentional registration failure");
    }
}

public static class BrowserProbe
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    private static int attempts;

    public static void RegisterPack(Action<string, string, string, string> add) =>
        add("BrowserProbe", "Browser Test", "Tests", null);

    public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add)
    {
        add("sample", "Test Sample", new[] { "Badges", "Shared" }, "Example.Sample", "needle", true,
            light => light ? Texture2D.whiteTexture : Texture2D.blackTexture);
        add("other", "Another", new[] { "Other" }, null, null, false, light => Texture2D.grayTexture);
        add("retry", "Transient", new[] { "Other" }, null, null, false, light =>
        {
            if (light) return Texture2D.whiteTexture;
            if (++attempts == 1) throw new InvalidOperationException("Intentional preview failure");
            return Texture2D.blackTexture;
        });
    }

    public static void Run()
    {
        if (IconCatalog.Get("Broken", "partial") != null)
            throw new Exception("Partial registration escaped");
        attempts = 0;
        if (IconCatalog.Get("BrowserProbe", "retry", false) != null ||
            IconCatalog.Get("BrowserProbe", "retry", false) != null || attempts != 1 ||
            IconCatalog.Get("BrowserProbe", "retry", true) != Texture2D.whiteTexture)
            throw new Exception("Failure throttling or theme isolation failed");
        typeof(IconCatalog).GetMethod("ResetFailures", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
        if (IconCatalog.Get("BrowserProbe", "retry", false) != Texture2D.blackTexture || attempts != 2)
            throw new Exception("Retry failed");

        var type = typeof(IconCatalog).Assembly.GetType("VRCLearn.EditorIcons.IconBrowser", true);
        var window = ScriptableObject.CreateInstance(type);
        try
        {
            FieldInfo Field(string name) => type.GetField(name, Instance);
            Array Rows(string query, bool reset = false)
            {
                Field("query").SetValue(window, query);
                type.GetMethod("Filter", Instance).Invoke(window, new object[] { reset });
                return (Array)Field("rows").GetValue(window);
            }
            Field("pack").SetValue(window, int.MaxValue);
            type.GetMethod("OnEnable", Instance).Invoke(window, null);
            if ((int)Field("pack").GetValue(window) != 0) throw new Exception("Invalid pack selection");
            int pack = Array.IndexOf((string[])Field("packs").GetValue(window), "Browser Test");
            if (pack <= 0) throw new Exception("Test pack missing");
            Field("pack").SetValue(window, pack);
            if (Rows("", true).Length != 3 || Rows("NEEDLE sample").Length != 1 || Rows("unknown").Length != 0)
                throw new Exception("Search or pack filter failed");
            int category = Array.IndexOf((string[])Field("categories").GetValue(window), "Shared");
            if (category <= 0) throw new Exception("Missing secondary category");
            Field("category").SetValue(window, category);
            var rows = Rows("");
            if (rows.Length != 1) throw new Exception("Category filter failed");
            var entry = rows.GetValue(0);
            var preview = entry.GetType().GetMethod("Preview", Instance);
            if ((Texture2D)preview.Invoke(entry, new object[] { true }) != Texture2D.whiteTexture ||
                (Texture2D)preview.Invoke(entry, new object[] { false }) != Texture2D.blackTexture)
                throw new Exception("Incorrect preview theme");
            Debug.Log("PASS browser search, packs, categories, previews and recovery");
        }
        finally { UnityEngine.Object.DestroyImmediate(window); }
    }
}

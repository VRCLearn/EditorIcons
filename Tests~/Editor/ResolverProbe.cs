// Run in a disposable project with the EditorIcons package installed.
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using VRCLearn.EditorIcons;

[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "BrokenPack")]
[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "ResolverProbe")]
[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "ChildPack")]

public static class ResolverProbe
{
    private static Texture2D first, second;
    internal static string guid;
    internal static long fileId;

    public static void RegisterPack(Action<string, string, string, string> add) =>
        add("ResolverProbe", "ResolverProbe", "Tests", null);

    public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add)
    {
        add("icon0", "icon0", new[] { "Tests" }, null, null, false, light => first);
        add("icon1", "icon1", new[] { "Tests" }, null, null, false, light => second);
    }

    public static void RegisterComponentRules(Action<Type, string, long, string> add)
    {
        add(typeof(ResolverParent), null, 0, "icon0");
        add(typeof(ResolverParent), guid, fileId, "icon1");
        add(typeof(ResolverChild), guid, fileId + 1, "icon0");
    }

    public static void Run()
    {
        var script = AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/ResolverChild.cs");
        var original = EditorGUIUtility.GetIconForObject(script);
        var folder = "Assets/" + Guid.NewGuid().ToString("N");
        AssetDatabase.CreateFolder("Assets", folder.Substring(7));
        try
        {
            first = new Texture2D(1, 1);
            second = new Texture2D(1, 1);
            AssetDatabase.CreateAsset(first, folder + "/first.asset");
            AssetDatabase.CreateAsset(second, folder + "/second.asset");
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(first, out guid, out fileId))
                throw new Exception("Missing test texture identity");
            void Check(Texture2D source, Texture2D expected)
            {
                EditorGUIUtility.SetIconForObject(script, source);
                if (IconResolver.Get(typeof(ResolverChild)) != expected ||
                    IconResolver.Display(typeof(ResolverChild)) != (expected ? expected : source))
                    throw new Exception("Unexpected resolution for " + source);
            }
            if (IconCatalog.Get("ResolverProbe", "icon0") != first ||
                IconCatalog.Get("ChildPack", "icon0", true) != ChildPack.Icon ||
                IconCatalog.Get("ResolverProbe", "missing") != null)
                throw new Exception("Unexpected catalog result");
            Check(null, first);
            Check(first, ChildPack.Icon);
            Check(second, null);
            Check(EditorGUIUtility.whiteTexture, null);
            Check(null, first);
            BrowserProbe.Run();
            Debug.Log("PASS EditorIcons resolution");
        }
        finally
        {
            EditorGUIUtility.SetIconForObject(script, original);
            AssetDatabase.DeleteAsset(folder);
        }
    }
}

public static class ChildPack
{
    public static Texture2D Icon => Texture2D.blackTexture;

    public static void RegisterPack(Action<string, string, string, string> add) =>
        add("ChildPack", "ChildPack", "Tests", null);

    public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add)
    {
        add("icon0", "icon0", new[] { "Tests" }, null, null, false, light => Icon);
    }

    public static void RegisterComponentRules(Action<Type, string, long, string> add)
    {
        add(typeof(ResolverChild), ResolverProbe.guid, ResolverProbe.fileId, "icon0");
    }
}

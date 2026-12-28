# EditorIcons API

Reference the `VRCLearn.EditorIcons` assembly from an editor-only assembly definition. Call the resolver on Unity's main thread. Shared textures belong to their providers.

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

`Get(Type)` returns a replacement or null. `Display(Component)` and `Display(Type)` return the replacement, the assigned script icon or Unity’s standard image. Each consumer controls whether to use icon packs.

## Browsing and querying artwork

Open **Tools → EditorIcons**. Filter by pack and category or search for a name, ID, keyword or registered component type. Preview only means that the component is unavailable. A missing source texture can prevent a preview. **Copy** copies the property expression supplied by the pack.

```csharp
var icon = IconCatalog.Get("com.vrclearn.vrcicons", "VRChat.VRCPhysBone");
var light = IconCatalog.Get("com.vrclearn.vrcicons", "VRChat.VRCPhysBone", true);
```

The two-argument overload follows the editor theme. Unknown IDs and unavailable textures return null. Catalog lookups can return preview artwork even when no matching component exists.

## Publishing rules

Declare these public static methods in an editor assembly. No compile-time reference to EditorIcons is required.

```csharp
using System;
using System.Reflection;
using UnityEngine;

[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "Example.Icons")]

namespace Example
{
    public static class Icons
    {
        public static void RegisterPack(Action<string, string, string, string> add) =>
            add("com.example.icons", "Example", "Example Studio", "https://example.com");

        public static Texture2D Sample => Load(!UnityEditor.EditorGUIUtility.isProSkin);

        private static Texture2D Load(bool light) =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(
                light ? "Assets/Light.png" : "Assets/Dark.png");

        public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add) =>
            add("Sample", "Sample Component", new[] { "Examples" }, "Example.Icons.Sample",
                "demo", false, Load);

        public static void RegisterComponentRules(Action<Type, string, long, string> add) =>
            add(typeof(MyComponent), null, 0, "Sample");
    }
}
```

Use a unique pack ID. Each icon needs an ID unique within its pack, a label, one or more categories, a C# reference (null disables Copy), keywords, a preview-only flag and a factory accepting true for the light theme. Register each icon once even when multiple rules use it. A catalog without component overrides can omit RegisterComponentRules.

Replace MyComponent with your own component. Use null and 0 for unassigned icons or a texture GUID and local file ID for an assigned icon. The final argument is the icon ID in the same pack. Rules apply to subclasses automatically. The concrete script determines the source. Unknown sources remain untouched. The closest matching type wins, followed by ordinal assembly full name and registration order. Returning null allows the next matching rule to run.

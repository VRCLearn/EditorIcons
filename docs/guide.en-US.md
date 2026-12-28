# EditorIcons API

Reference the `VRCLearn.EditorIcons` assembly from an editor-only assembly definition. Call the resolver on Unity's main thread. Shared textures belong to their providers.

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

`Get(Type)` returns a replacement or null. `Display(Component)` and `Display(Type)` return the replacement, the assigned script icon or Unity’s standard image. Each consumer controls whether to use icon packs.

## Publishing rules

An icon pack can register rules without referencing EditorIcons.

```csharp
using System;
using System.Reflection;
using UnityEngine;

[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "Example.Icons")]

namespace Example
{
    public static class Icons
    {
        public static void RegisterComponentRules(Action<Type, string, long, Func<Texture2D>> add)
        {
            add(typeof(MyComponent), null, 0, () =>
                UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/MyComponent.png"));
        }
    }
}
```

Replace `MyComponent` and the texture path with your own. Use null and 0 for unassigned icons or a texture GUID and local file ID for an assigned icon. The resolver checks the concrete script on each lookup. An unknown source never matches. A rule applies to derived types automatically. The nearest matching type wins, followed by ordinal assembly full name and registration order. Returning null allows the next rule to run. The resolver never assigns script icons.

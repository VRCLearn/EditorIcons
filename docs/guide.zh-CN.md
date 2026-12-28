# EditorIcons

在 Unity 编辑器中从已安装的图标库解析组件图标。

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API & icon pack protocol](guide.en-US.md)

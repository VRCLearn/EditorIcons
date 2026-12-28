# EditorIcons

在 Unity 編輯器中從已安裝的圖示庫解析元件圖示。

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API & icon pack protocol](guide.en-US.md)

# EditorIcons

Unity エディターでインストール済みのアイコンパックからコンポーネントのアイコンを取得します。

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API & icon pack protocol](guide.en-US.md)

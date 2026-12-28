# EditorIcons

[en-US](../README.md) · [zh-CN](../docs/README.zh-CN.md) · [zh-TW](../docs/README.zh-TW.md) · [ja-JP](../docs/README.ja-JP.md) · [ko-KR](../docs/README.ko-KR.md)

在 Unity 編輯器中從已安裝的圖示庫解析元件圖示。

Unity 2022.3+ · Editor only

在 Unity 套件管理器中新增以下 Git 網址。

```text
https://github.com/VRCLearn/EditorIcons.git?path=/Packages/com.vrclearn.editoricons
```

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API](../docs/guide.zh-TW.md)

## License

[MIT](../LICENSE-MIT) OR [Apache-2.0](../LICENSE-APACHE)

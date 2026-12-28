# EditorIcons

[en-US](README.md) · [zh-CN](docs/README.zh-CN.md) · [zh-TW](docs/README.zh-TW.md) · [ja-JP](docs/README.ja-JP.md) · [ko-KR](docs/README.ko-KR.md)

Resolve component icons from installed icon packs in the Unity Editor.

Open **Tools → EditorIcons** to search by icon name or component type, filter by pack and category, compare sizes and themes, and copy C# references.

Unity 2022.3+ · Editor only

Add this Git URL in the Unity Package Manager.

```text
https://github.com/VRCLearn/EditorIcons.git?path=/Packages/com.vrclearn.editoricons
```

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API](docs/guide.en-US.md)

## License

[MIT](LICENSE-MIT) OR [Apache-2.0](LICENSE-APACHE)

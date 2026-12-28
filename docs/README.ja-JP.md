# EditorIcons

[en-US](../README.md) · [zh-CN](../docs/README.zh-CN.md) · [zh-TW](../docs/README.zh-TW.md) · [ja-JP](../docs/README.ja-JP.md) · [ko-KR](../docs/README.ko-KR.md)

Unity エディターでインストール済みのアイコンパックからコンポーネントのアイコンを取得します。

**Tools → EditorIcons** でアイコン名や型名を検索し、パックやカテゴリで絞り込めます。サイズとテーマの切り替えや C# の参照のコピーもできます。

Unity 2022.3+ · Editor only

Unity のパッケージマネージャーで次の Git URL を追加してください。

```text
https://github.com/VRCLearn/EditorIcons.git?path=/Packages/com.vrclearn.editoricons
```

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API](../docs/guide.ja-JP.md)

## License

[MIT](../LICENSE-MIT) OR [Apache-2.0](../LICENSE-APACHE)

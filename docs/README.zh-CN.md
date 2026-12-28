# EditorIcons

[en-US](../README.md) · [zh-CN](../docs/README.zh-CN.md) · [zh-TW](../docs/README.zh-TW.md) · [ja-JP](../docs/README.ja-JP.md) · [ko-KR](../docs/README.ko-KR.md)

在 Unity 编辑器中从已安装的图标库解析组件图标。

通过 **Tools → EditorIcons** 按图标名称或组件类型搜索，按图标库和分类筛选，切换尺寸与深浅主题，并复制 C# 引用。

Unity 2022.3+ · Editor only

在 Unity 包管理器中添加以下 Git 地址。

```text
https://github.com/VRCLearn/EditorIcons.git?path=/Packages/com.vrclearn.editoricons
```

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API](../docs/guide.zh-CN.md)

## License

[MIT](../LICENSE-MIT) OR [Apache-2.0](../LICENSE-APACHE)

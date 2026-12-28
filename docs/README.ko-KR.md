# EditorIcons

[en-US](../README.md) · [zh-CN](../docs/README.zh-CN.md) · [zh-TW](../docs/README.zh-TW.md) · [ja-JP](../docs/README.ja-JP.md) · [ko-KR](../docs/README.ko-KR.md)

Unity 에디터에서 설치된 아이콘 팩의 컴포넌트 아이콘을 찾습니다.

**Tools → EditorIcons**에서 아이콘 이름이나 컴포넌트 타입을 검색하고 팩과 카테고리로 필터링할 수 있습니다. 크기와 테마를 바꾸고 C# 참조를 복사할 수 있습니다.

Unity 2022.3+ · Editor only

Unity 패키지 관리자에 다음 Git URL을 추가하세요.

```text
https://github.com/VRCLearn/EditorIcons.git?path=/Packages/com.vrclearn.editoricons
```

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API](../docs/guide.ko-KR.md)

## License

[MIT](../LICENSE-MIT) OR [Apache-2.0](../LICENSE-APACHE)

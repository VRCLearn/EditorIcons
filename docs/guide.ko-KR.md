# EditorIcons

Unity 에디터에서 설치된 아이콘 팩의 컴포넌트 아이콘을 찾습니다.

```csharp
using VRCLearn.EditorIcons;

// Inside an editor method with a Component instance
var replacement = IconResolver.Get(component.GetType());
var displayed = IconResolver.Display(component);
```

[API & icon pack protocol](guide.en-US.md)

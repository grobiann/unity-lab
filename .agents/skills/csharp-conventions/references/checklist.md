# C# 코딩 컨벤션 최종 체크리스트

## 1. 명명 규칙

- [ ] 클래스: **PascalCase** (예: `BenchmarkRegistry`)
- [ ] 인터페이스: **I + PascalCase** (예: `IDataProvider`)
- [ ] 메서드: **PascalCase** (예: `RunBenchmark`)
- [ ] 속성: **PascalCase** (예: `ConfigurationName`)
- [ ] 지역 변수: **camelCase** (예: `configCount`)
- [ ] 메서드 파라미터: **camelCase** (예: `inputData`)
- [ ] Private 필드: **_camelCase** (예: `_id`)
- [ ] 상수: **PascalCase** 또는 **UPPER_SNAKE_CASE** (예: `DefaultTimeout`)
- [ ] Boolean: **is/has/can/should** 접두사 (예: `IsValid`, `HasInitialized`)
- [ ] 약자: 풀어서 쓰기 (예: `HttpServer` not `HTTPServer`)

---

## 2. 코드 스타일

- [ ] 접근 제한자를 명시적으로 선언했는가?
- [ ] `this` 키워드는 필요한 경우만 사용했는가?
- [ ] 변수는 사용 위치 가까이 선언했는가?
- [ ] 중괄호 스타일이 일관된가?
- [ ] 문자열은 보간(`$`) 또는 `StringBuilder`로 연결했는가?
- [ ] `null` 체크는 Null-coalescing (`??`) 연산자를 사용했는가?
- [ ] 예외는 구체적으로 처리했는가? (일반적인 `Exception` 피함)
- [ ] 예외 메시지가 의미 있는가?
- [ ] 입력 파라미터를 검증했는가?
- [ ] 비동기 메서드는 `async Task` 또는 `Task<T>`를 반환하는가?
- [ ] `async void`는 이벤트 핸들러를 제외하고 피했는가?

---

## 3. 구조 및 설계

- [ ] 클래스 멤버 순서가 올바른가? (const → 필드 → 속성 → 생성자 → 메서드)
- [ ] 메서드는 50줄 이하인가?
- [ ] 한 메서드는 하나의 책임을 가지는가?
- [ ] 메서드 파라미터는 3개 이하인가? (아니면 Value Object로 묶었는가?)
- [ ] 클래스는 200줄 이하인가?
- [ ] 상속 깊이는 3단계 이하인가?
- [ ] 인터페이스는 3-5개 메서드를 가지는가?
- [ ] 순환 복잡도는 10 이하인가?
- [ ] 파일당 하나의 public 타입만 정의했는가?
- [ ] 파일명이 public 클래스명과 일치하는가?

---

## 4. 주석 및 문서화

- [ ] Public 클래스에 XML 주석이 있는가?
  ```csharp
  /// <summary>
  /// 벤치마크를 실행합니다.
  /// </summary>
  /// <param name="name">벤치마크 이름</param>
  /// <returns>실행 결과</returns>
  public BenchmarkResult Run(string name) { }
  ```
- [ ] Public 메서드에 XML 주석이 있는가?
- [ ] Public 속성에 XML 주석이 있는가?
- [ ] 코드 주석은 **Why**를 설명하는가? (What이 아니라)
- [ ] 자명한 코드에는 주석이 없는가?
- [ ] TODO, FIXME 주석은 구체적인가?
  ```csharp
  // ✅ Good
  // TODO: JIRA-123 - Refactor for performance (remove O(n²) loop)

  // ❌ Bad
  // TODO: Fix this
  ```

---

## 5. 최신 C# 기능

- [ ] Property auto-initialization을 사용했는가? (C# 6.0+)
- [ ] Pattern matching을 활용했는가? (C# 7.0+)
  ```csharp
  public string GetMessage(object obj) =>
      obj switch
      {
          string s => s,
          int i => i.ToString(),
          _ => "Unknown"
      };
  ```
- [ ] Null-coalescing 연산자(`??`)를 사용했는가? (C# 8.0+)
- [ ] Null-conditional 연산자(`?.`)를 사용했는가?
- [ ] Target-typed new expression을 사용했는가? (C# 9.0+)
  ```csharp
  List<int> items = new();  // new List<int>() 대신
  ```
- [ ] Record를 활용했는가? (C# 9.0+)
  ```csharp
  public record User(string Name, int Age);
  ```

---

## 6. 성능

- [ ] Boxing/Unboxing을 피했는가?
  ```csharp
  // ❌ Bad
  ArrayList list = new ArrayList();
  list.Add(10);  // Boxing

  // ✅ Good
  List<int> list = new List<int>();
  list.Add(10);
  ```
- [ ] 루프 내에서 문자열 연결을 피했는가?
- [ ] N+1 쿼리 문제가 없는가? (데이터베이스 접근)
- [ ] 불필요한 객체 생성을 피했는가?
- [ ] 성능이 중요한 부분에 캐싱을 적용했는가?

---

## 7. SOLID 원칙

### Single Responsibility Principle (SRP)
- [ ] 클래스는 변경 이유가 하나인가?
- [ ] 메서드는 하나의 책임만 가지는가?

### Open/Closed Principle (OCP)
- [ ] 기존 코드를 수정하지 않고 확장 가능한가?
- [ ] 상속 또는 컴포지션으로 기능을 추가했는가?

### Liskov Substitution Principle (LSP)
- [ ] 서브클래스가 부모 클래스를 완벽히 대체할 수 있는가?
- [ ] 타입 체크(`if (obj is Type)`)가 없는가?

### Interface Segregation Principle (ISP)
- [ ] 인터페이스가 너무 크지 않은가?
- [ ] 클라이언트가 불필요한 메서드를 강요받지 않는가?

### Dependency Inversion Principle (DIP)
- [ ] 고수준 모듈이 저수준 모듈에 의존하지 않는가?
- [ ] 의존성 주입(DI)을 사용했는가?

---

## 8. 테스트 가능성

- [ ] 클래스가 테스트하기 용이한가?
- [ ] 의존성이 주입 가능한가?
- [ ] 메서드가 부수 효과(side effect)를 최소화하는가?
- [ ] public 메서드들이 예측 가능한가?

---

## 9. 보안

- [ ] SQL Injection을 피했는가? (파라미터화된 쿼리 사용)
- [ ] 경로 이동(Path Traversal)을 확인했는가?
- [ ] 민감한 정보를 로그에 기록하지 않았는가?
- [ ] 사용자 입력을 검증했는가?
- [ ] 암호화가 필요한 데이터는 암호화했는가?

---

## 10. 마지막 체크

- [ ] 코드가 읽기 쉬운가?
- [ ] 필요한 주석이 모두 있는가?
- [ ] 불필요한 코드가 없는가?
- [ ] 변수명이 명확한가?
- [ ] 메서드명이 동작을 명확히 나타내는가?
- [ ] IDE 경고가 모두 해결되었는가?
- [ ] 코드 분석 도구(Roslyn)의 권고를 따랐는가?

---

## 자동화 도구

### EditorConfig
`.editorconfig` 파일로 자동 포맷팅 설정:

```ini
root = true

[*.cs]
# 들여쓰기
indent_style = space
indent_size = 4

# 네이밍 규칙
dotnet_naming_rule.privates_should_be_camel_case.severity = warning
dotnet_naming_rule.privates_should_be_camel_case.symbols = privates
dotnet_naming_rule.privates_should_be_camel_case.style = camel_case_style
dotnet_naming_symbols.privates.applicable_kinds = local,parameter,field
dotnet_naming_symbols.privates.applicable_accessibilities = private
dotnet_naming_style.camel_case_style.required_prefix = _
dotnet_naming_style.camel_case_style.capitalization = camel_case
```

### Roslyn 분석기
- `StyleCop.Analyzers` - 코딩 스타일 검사
- `Microsoft.CodeAnalysis.NetAnalyzers` - .NET 분석기

### IDE 확장
- **Visual Studio**: ReSharper, Visual Studio IntelliCode
- **VS Code**: C# Extension, OmniSharp

---

## 검토 팁

1. **작은 PR**: 100줄 이하로 유지 → 검토 용이
2. **명확한 메시지**: 커밋 메시지에 Why를 포함
3. **테스트 먼저**: TDD 원칙 따르기
4. **점진적 개선**: 모든 것을 한 번에 완벽하게 하려 하지 말 것
5. **동료 검토**: 정기적인 코드 리뷰 실시

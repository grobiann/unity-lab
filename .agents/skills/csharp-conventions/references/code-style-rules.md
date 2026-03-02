# C# 코드 스타일 규칙

## 1. 접근 제한자 (Access Modifiers)

### 항상 명시적으로 선언

```csharp
// ✅ Good
public class MyClass
{
    private int _value;
    public void Method() { }
    protected void ProtectedMethod() { }
}

// ❌ Bad (기본값에 의존)
class MyClass
{
    int _value;
    void Method() { }
}
```

### 순서: public → private → protected → internal

```csharp
// ✅ Good
public class Entity
{
    // public 멤버
    public int Id { get; set; }

    // private 멤버
    private int _internalId;

    // protected 멤버
    protected void OnChanged() { }
}
```

## 2. this 키워드 사용

### 필요한 경우만 사용

```csharp
// ✅ Good (명확함)
public class Entity
{
    private int _id;

    public void SetId(int id)
    {
        _id = id;  // 접두사로 구분
    }
}

// ❌ Bad (불필요)
public void SetValue(int value)
{
    this._value = value;
}

// ✅ Good (필요함)
public class Config
{
    private int _timeout;

    public Config(int timeout)
    {
        this._timeout = timeout;  // 파라미터와 필드가 같은 이름
    }
}
```

## 3. 인라인 변수 선언

### 변수를 사용하기 직전에 선언 (C# 7.0+)

```csharp
// ✅ Good
if (int.TryParse(input, out int number))
{
    return number;
}

// ✅ Good
var config = BenchmarkConfigurations.GetConfiguration(benchmarkType);
return config;

// ❌ Bad
int number;
if (int.TryParse(input, out number))
{
    return number;
}
```

## 4. 중괄호 (Braces)

### 일관되게 사용 (Egypt 스타일 권장)

```csharp
// ✅ Good (Egypt style)
public void Method()
{
    if (condition)
    {
        DoSomething();
    }
}

// ✅ Good (Allman style - 단, 일관성 유지)
public void Method()
{
    if (condition)
    {
        DoSomething();
    }
}

// ✅ OK (한 줄 문장)
if (value == 0) return;

// ❌ Bad (일관성 없음)
public void Method() {
    if (condition) {
        DoSomething();
    }
}
```

## 5. 한 줄 문장

### 간단한 경우만 한 줄로

```csharp
// ✅ Good
if (value == 0) return;
public int Value => _value;
public string Name => GetName();

// ❌ Bad (복잡함)
if (value == 0 && string.IsNullOrEmpty(name) && count > 10 && status == Active) return;

// ✅ Good (복잡함 - 여러 줄)
if (value == 0 &&
    string.IsNullOrEmpty(name) &&
    count > 10 &&
    status == Active)
{
    return;
}
```

## 6. 문자열 연결

### 문자열 보간(Interpolation) 또는 StringBuilder 사용

```csharp
// ✅ Good (문자열 보간)
string result = $"Name: {name}, Age: {age}";

// ✅ Good (StringBuilder - 많은 연결)
var builder = new StringBuilder();
builder.Append(value1)
        .Append(value2)
        .Append(value3);
string result = builder.ToString();

// ❌ Bad (여러 번 할당)
string result = "Name: " + name + ", Age: " + age;

// ❌ Bad (루프 내 연결)
for (int i = 0; i < 1000; i++)
{
    result += GetValue(i);  // 성능 저하
}
```

## 7. null 체크

### Null-coalescing 및 Null-conditional 연산자 (C# 6.0+)

```csharp
// ✅ Good (null-coalescing)
string name = user?.Name ?? "Unknown";

// ✅ Good (null-conditional)
int? age = user?.Age;

// ✅ Good (null-coalescing assignment)
name ??= "Default";

// ❌ Bad
if (user != null)
{
    return user.Name;
}
return "Unknown";

// ❌ Bad
if (user == null)
{
    name = "Unknown";
}
else
{
    name = user.Name;
}
```

## 8. LINQ 사용

### 간단한 LINQ - 메서드 체인

```csharp
// ✅ Good
var result = items.Where(x => x.IsActive)
                   .Select(x => x.Name)
                   .ToList();
```

### 복잡한 LINQ - 쿼리 문법

```csharp
// ✅ Good
var result = from item in items
             where item.IsActive
             orderby item.Name
             select new { item.Id, item.Name };
```

## 9. 예외 처리

### 구체적인 예외 처리

```csharp
// ✅ Good
try
{
    int.Parse(input);
}
catch (FormatException ex)
{
    Console.WriteLine("Invalid format", ex);
}
catch (OverflowException ex)
{
    Console.WriteLine("Number too large", ex);
}

// ❌ Bad (너무 일반적)
try
{
    int.Parse(input);
}
catch (Exception ex)
{
    Console.WriteLine("Error", ex);
}

// ❌ Bad (예외 무시)
try
{
    int.Parse(input);
}
catch { }
```

### 의미 있는 메시지 제공

```csharp
// ✅ Good
if (value < 0)
    throw new ArgumentException("Value cannot be negative.", nameof(value));

// ❌ Bad
if (value < 0)
    throw new Exception("Error");
```

## 10. 변수 초기화

### 선언 시 초기화 (가능한 경우)

```csharp
// ✅ Good
public class Config
{
    private List<Item> _items = new List<Item>();
    private Dictionary<string, int> _cache = new Dictionary<string, int>();
}

// ✅ Good (C# 9.0+)
public class Config
{
    private List<Item> _items = new();
    private Dictionary<string, int> _cache = new();
}

// ❌ Bad (지연 초기화)
private List<Item> _items;
public void Initialize()
{
    _items = new List<Item>();
}
```

## 11. 파라미터 검증

### 입력 매개변수는 반드시 검증

```csharp
// ✅ Good
public void Process(string input)
{
    if (string.IsNullOrWhiteSpace(input))
        throw new ArgumentException("Input cannot be empty.", nameof(input));

    // Process...
}

// ✅ Good (Argument Null Exception)
public void SetValue(object value)
{
    ArgumentNullException.ThrowIfNull(value);
    // Process...
}
```

## 12. async/await 사용

### 비동기 작업은 async/await 사용

```csharp
// ✅ Good
public async Task<int> GetCountAsync()
{
    return await _service.GetCountAsync();
}

// ✅ Good (Task 반환)
public Task<int> GetCountAsync()
{
    return _service.GetCountAsync();
}

// ❌ Bad (Task 반환 + await 불필요)
public Task<int> GetCountAsync()
{
    return Task.Run(() => GetCount());
}

// ❌ Bad (async void - 이벤트 핸들러 제외)
public async void LoadData()
{
    await _service.LoadAsync();
}
```

## 체크리스트

- [ ] 모든 멤버에 접근 제한자가 명시적으로 있는가?
- [ ] private 필드는 _camelCase인가?
- [ ] 문자열은 보간 또는 StringBuilder로 연결했는가?
- [ ] null 체크는 Null-coalescing 연산자를 사용했는가?
- [ ] 예외는 구체적으로 처리했는가?
- [ ] 입력 파라미터는 검증했는가?
- [ ] 비동기 작업은 async/await를 사용했는가?
- [ ] LINQ는 적절하게 사용했는가? (간단: 메서드, 복잡: 쿼리)

# C# 명명 규칙 (Naming Conventions)

## 1. 클래스, 인터페이스, 메서드, 속성

### PascalCase 사용

- 클래스명
- 인터페이스명 (I 접두사)
- 메서드명
- 속성명 (Properties)
- 열거형 (Enum)
- 상수 (const) - PascalCase 또는 UPPER_SNAKE_CASE

```csharp
// ✅ Good
public class BenchmarkRegistry { }
public interface IDataProvider { }
public class Entity { }
public void RunBenchmark() { }
public string ConfigurationName { get; set; }

// ❌ Bad
public class benchmark_registry { }
public class BR { }
public interface DataProvider { }
public void run_benchmark() { }
public string configurationName { get; set; }
```

## 2. 지역 변수, 메서드 파라미터

### camelCase 사용

```csharp
// ✅ Good
int configurationCount = 0;
string benchmarkName = "ListVsDictionary";
void Process(string inputData, int maxRetries) { }

// ❌ Bad
int ConfigurationCount = 0;
string BenchmarkName = "";
void Process(string InputData, int MaxRetries) { }
```

## 3. Private 필드

### _camelCase (언더스코어 접두사)

```csharp
public class Entity
{
    // ✅ Good
    private int _id;
    private string _name;
    private Entity[] _entities;
    private Dictionary<int, Entity> _dict;

    // ❌ Bad
    private int id;
    private string name;
    private int _Id;
    private string _Name;
}
```

## 4. 상수 (Constants)

### PascalCase 또는 UPPER_SNAKE_CASE

```csharp
// ✅ Good (PascalCase - 권장)
private const int DefaultIterationTime = 500;
private const int MaxRetries = 3;
public const string AppVersion = "1.0.0";

// ✅ Good (UPPER_SNAKE_CASE)
private const int DEFAULT_ITERATION_TIME = 500;
public const string APP_VERSION = "1.0.0";

// ❌ Bad
private const int default_iteration_time = 500;
private const int Default_Iteration_Time = 500;
```

## 5. Boolean 변수/속성

### is, has, can, should 접두사 사용

```csharp
// ✅ Good
public bool IsValid { get; set; }
private bool _hasInitialized;
public bool CanExecute { get; set; }
public bool ShouldRetry { get; set; }

// ❌ Bad
public bool Valid { get; set; }
private bool Initialized { get; set; }
public bool Execute { get; set; }
```

## 6. 인터페이스

### I 접두사 필수

```csharp
// ✅ Good
public interface IDataProvider { }
public interface IRepository { }
public interface ILogger { }

// ❌ Bad
public interface DataProvider { }
public interface Repository { }
```

## 7. 이넘 (Enum)

### 멤버는 PascalCase

```csharp
// ✅ Good
public enum BenchmarkStatus
{
    Pending,
    Running,
    Completed,
    Failed
}

// ❌ Bad
public enum BenchmarkStatus
{
    pending,
    running,
    COMPLETED
}
```

## 8. 약자 (Acronyms)

### 가능한 한 풀어서 쓰기

```csharp
// ✅ Good
public class HttpServer { }
public string UserId { get; set; }
public interface IXmlParser { }

// ❌ Bad
public class HTTPServer { }
public string UID { get; set; }
public interface IXMLParser { }
```

**예외**: 잘 알려진 약자
```csharp
public class JsonSerializer { }  // JSON
public interface IDbConnection { }  // Db
public class XmlDocument { }  // Xml
```

## 9. Generic 타입 파라미터

### T, U, V 또는 TypeParamName 사용

```csharp
// ✅ Good (짧은 형식)
public class Repository<T> { }
public void Process<T>(T item) { }

// ✅ Good (명확한 형식)
public class Repository<TEntity> { }
public void Merge<TOutput>(List<TOutput> items) { }

// ❌ Bad
public class Repository<Entity> { }
public void Process<Item>(Item item) { }
```

## 10. 이벤트 핸들러

### EventHandler 접미사

```csharp
// ✅ Good
public event EventHandler OnComplete;
public event EventHandler<EventArgs> DataReceivedHandler;

// ❌ Bad
public event EventHandler OnCompleteEvent;
public event EventHandler DataReceived;
```

## 11. 메서드 이름 - 동작 반영

### 동사 + 명사 패턴

```csharp
// ✅ Good
public void Create() { }
public void Update() { }
public void Delete() { }
public void Process() { }
public bool Validate() { }
public void Send() { }

// ❌ Bad
public void Handler() { }
public void DoIt() { }
public void Stuff() { }
```

## 체크리스트

- [ ] 클래스/메서드/속성은 PascalCase인가?
- [ ] 지역 변수/파라미터는 camelCase인가?
- [ ] private 필드는 _camelCase인가?
- [ ] Boolean은 is/has/can/should 접두사를 가지는가?
- [ ] 인터페이스는 I 접두사를 가지는가?
- [ ] 약자는 풀어서 썼는가? (HTTPServer → HttpServer)
- [ ] 상수는 PascalCase 또는 UPPER_SNAKE_CASE인가?

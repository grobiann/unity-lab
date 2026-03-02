# C# 구조 지침 (Structure Guidelines)

## 1. 클래스/구조체 멤버 순서

### 추천 순서
1. 필드 (const, static, private, protected, public)
2. 속성 (Properties)
3. 생성자 (Constructors)
4. 메서드 (public, protected, private)
5. 중첩 클래스 (Nested Classes)

```csharp
// ✅ Good
public class Entity
{
    // 1. 상수
    private const int DefaultCapacity = 10;
    public const string Version = "1.0.0";

    // 2. 정적 필드
    private static int _instanceCount;

    // 3. 인스턴스 필드
    private int _id;
    private string _name;

    // 4. 속성
    public int Id
    {
        get => _id;
        set => _id = value;
    }

    public string Name { get; set; }

    // 5. 생성자
    public Entity(int id, string name)
    {
        _id = id;
        _name = name;
    }

    // 6. Public 메서드
    public void Save() { }
    public void Delete() { }

    // 7. Protected 메서드
    protected void OnChanged() { }

    // 8. Private 메서드
    private void Validate() { }

    // 9. 중첩 클래스
    private class InternalHelper { }
}
```

## 2. 메서드 길이

### 한 메서드는 하나의 책임 (SRP)

- **권장**: 50줄 이하
- **최대**: 100줄 (특수한 경우에만)

```csharp
// ❌ Bad (너무 김)
public void ProcessData(List<Item> items)
{
    // 검증 로직 (10줄)
    // 변환 로직 (15줄)
    // 저장 로직 (20줄)
    // 로깅 로직 (10줄)
    // ...
}

// ✅ Good (책임 분리)
public void ProcessData(List<Item> items)
{
    ValidateItems(items);
    var transformed = TransformItems(items);
    SaveItems(transformed);
    LogOperation(transformed);
}

private void ValidateItems(List<Item> items) { }
private List<Item> TransformItems(List<Item> items) { }
private void SaveItems(List<Item> items) { }
private void LogOperation(List<Item> items) { }
```

## 3. 메서드 파라미터 개수

### 3개 이상이면 Value Object로 묶기

```csharp
// ❌ Bad (파라미터 많음)
public void CreateUser(
    string name,
    int age,
    string email,
    string phone,
    string address,
    string city,
    string zipCode)
{
    // ...
}

// ✅ Good (Value Object)
public void CreateUser(UserInfo info)
{
    // ...
}

public class UserInfo
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string ZipCode { get; set; }
}

// ✅ Good (최대 3개까지 허용)
public void Create(string name, string email, int age)
{
    // ...
}
```

## 4. 지역 변수 범위

### 변수는 사용 위치에 가깝게 선언

```csharp
// ❌ Bad
public void Process()
{
    var result = new List<Item>();
    var count = 0;
    var config = GetConfig();

    // ... 30줄의 다른 코드 ...

    result.Add(item);  // 위에서 선언했으므로 혼란
    count++;
}

// ✅ Good
public void Process()
{
    // ... 다른 코드 ...

    var result = new List<Item>();
    result.Add(item);

    var count = 0;
    count++;

    var config = GetConfig();
    Use(config);
}
```

## 5. 클래스 크기

### 권장: 200줄 이하

```csharp
// ❌ Bad (큰 클래스)
public class UserManager
{
    // 사용자 관리
    // 권한 관리
    // 로깅
    // 이메일 발송
    // 캐싱
    // ... 500줄
}

// ✅ Good (책임 분리)
public class UserManager
{
    private readonly IUserRepository _repository;
    private readonly IPermissionService _permissionService;
    private readonly INotificationService _notificationService;

    public void CreateUser(UserInfo info) { }
    public void DeleteUser(int userId) { }
    public void UpdateProfile(int userId, Profile profile) { }
}
```

## 6. 상속 깊이

### 권장: 3단계 이하

```csharp
// ❌ Bad (깊은 상속)
public class Base { }
public class Middle : Base { }
public class Deep : Middle { }
public class VeryDeep : Deep { }
public class TooDeep : VeryDeep { }  // 5단계 - 너무 깊음

// ✅ Good (구성 선호)
public class Component
{
    private Helper _helper;
    private Processor _processor;

    public void Execute()
    {
        _helper.Prepare();
        _processor.Process();
    }
}
```

## 7. 인터페이스 크기

### 권장: 3-5개 메서드

```csharp
// ❌ Bad (너무 큼)
public interface IDataService
{
    void Save();
    void Delete();
    void Update();
    void Create();
    void Search();
    void Export();
    void Import();
    void Validate();
    void GetMetadata();
    void SetMetadata();
    // ... 20개 메서드
}

// ✅ Good (분리)
public interface IDataRepository
{
    void Save(Entity entity);
    void Delete(int id);
    Entity GetById(int id);
}

public interface IDataExporter
{
    void Export(List<Entity> items);
    void Import(Stream data);
}

public interface IDataValidator
{
    bool Validate(Entity entity);
    ValidationResult GetValidationResult(Entity entity);
}
```

## 8. 복잡성 (Cyclomatic Complexity)

### 메서드당 권장: 10 이하

```csharp
// ❌ Bad (높은 복잡성)
public string GetStatus(int status)
{
    if (status == 1) return "Active";
    else if (status == 2) return "Inactive";
    else if (status == 3) return "Pending";
    else if (status == 4) return "Archived";
    else if (status == 5) return "Deleted";
    else if (status == 6) return "Suspended";
    // ... 더 많은 조건
    else return "Unknown";
}

// ✅ Good (Switch 또는 Dictionary)
public string GetStatus(int status)
{
    return status switch
    {
        1 => "Active",
        2 => "Inactive",
        3 => "Pending",
        4 => "Archived",
        5 => "Deleted",
        6 => "Suspended",
        _ => "Unknown"
    };
}

// ✅ Good (Dictionary)
private static readonly Dictionary<int, string> StatusMap = new()
{
    { 1, "Active" },
    { 2, "Inactive" },
    { 3, "Pending" },
    { 4, "Archived" },
    { 5, "Deleted" },
    { 6, "Suspended" }
};

public string GetStatus(int status)
{
    return StatusMap.TryGetValue(status, out var result) ? result : "Unknown";
}
```

## 9. 파일 구조

### 파일당 하나의 public 타입

```
// ✅ Good
BenchmarkRegistry.cs
├── public class BenchmarkRegistry { }

BenchmarkConfigurations.cs
├── public class BenchmarkConfigurations { }

// ❌ Bad
BenchmarkService.cs
├── public class BenchmarkRegistry { }
├── public class BenchmarkConfigurations { }
├── public interface IBenchmark { }
└── public class Helper { }
```

### 파일명 = public 클래스명

```csharp
// ✅ Good
// File: Entity.cs
public class Entity { }

// File: IRepository.cs
public interface IRepository { }

// ❌ Bad
// File: Models.cs
public class Entity { }
public class User { }

// File: Service.cs
public class EntityService { }
```

## 10. 네임스페이스 조직

### 논리적 그룹핑

```csharp
// ✅ Good
namespace MyApp.Performance.Benchmarks
{
    public class ListVsDictionaryBenchmark { }
}

namespace MyApp.Performance.Configuration
{
    public class BenchmarkConfigurations { }
}

// ❌ Bad (일관성 없음)
namespace MyApp
{
    public class ListVsDictionaryBenchmark { }
}

namespace MyApplication.Benchmarks
{
    public class BenchmarkRegistry { }
}
```

## 체크리스트

- [ ] 클래스 멤버 순서가 const → 필드 → 속성 → 생성자 → 메서드 순인가?
- [ ] 메서드는 50줄 이하인가?
- [ ] 메서드 파라미터는 3개 이하인가? (아니면 Value Object로?)
- [ ] 클래스는 200줄 이하인가?
- [ ] 상속 깊이는 3단계 이하인가?
- [ ] 인터페이스는 3-5개 메서드인가?
- [ ] 순환 복잡도는 10 이하인가?
- [ ] 파일당 하나의 public 타입인가?
- [ ] 파일명이 public 클래스명과 일치하는가?

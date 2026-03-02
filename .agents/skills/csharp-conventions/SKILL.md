---
name: csharp-conventions
description: "C# 코딩 컨벤션 검사 및 개선 제안. Microsoft 공식 가이드 + 포프 코딩 스탠다드 기반"
---

# C# Coding Conventions Checker

Microsoft 공식 코딩 스타일, 식별자 이름 규칙, 개발자 포프 코딩 스탠다드를 기반으로 C# 코드의 컨벤션 준수 여부를 검사합니다.

## Overview

제공된 C# 코드를 분석하여:
- 명명 규칙 위반 검출
- 코드 스타일 문제 식별
- 구조적 개선 사항 제안
- 구체적인 수정 방법 제시

## Severity Levels

| Level | Name | Description |
|-------|------|-------------|
| **P0** | Critical | 명백한 컨벤션 위반 (명명 규칙, 접근 제한자) |
| **P1** | High | 구조적 문제 (메서드 길이, 책임 분산) |
| **P2** | Medium | 스타일 개선 사항 (주석, 코드 정렬) |
| **P3** | Low | 제안 사항 (추가 개선) |

## Workflow

### 1) 코드 분석 대상 확인

- 현재 파일의 C# 코드 확인
- 파일명과 클래스명 일치 확인
- 대략적인 코드 구조 파악

### 2) 명명 규칙 검사

`references/naming-conventions.md` 참고:
- 클래스/인터페이스/메서드/속성: **PascalCase**
- 지역 변수/파라미터: **camelCase**
- private 필드: **_camelCase** (언더스코어 접두사)
- 상수: **PascalCase** 또는 **UPPER_SNAKE_CASE**
- Boolean: **is/has/can/should** 접두사

### 3) 코드 스타일 검사

`references/code-style-rules.md` 참고:
- 명시적 접근 제한자 (public, private, protected)
- LINQ 사용의 적절성
- 예외 처리의 구체성
- 한 줄 주석의 명확성

### 4) 구조 검사

`references/structure-guidelines.md` 참고:
- 클래스 멤버 순서 (const → 필드 → 속성 → 생성자 → 메서드)
- 파일당 하나의 public 타입
- 메서드 길이 (50줄 이상 주의)
- 파라미터 개수 (3개 이상이면 객체화)

### 5) 체크리스트 검사

`references/checklist.md` 참고:
- XML 주석 (public 멤버)
- 코드 주석 품질 (Why 설명)
- 메서드 책임 (SRP)
- 최신 C# 기능 활용

### 6) Output Format

```markdown
## C# Convention Review

**File**: path/to/file.cs
**Lines**: X

---

## Findings

### P0 - Critical
1. **[Line X]** 명명 규칙 위반
   - Issue: ...
   - Fix: ...
   - Example:
     ❌ Bad:  `public class benchmark_registry`
     ✅ Good: `public class BenchmarkRegistry`

### P1 - High
2. (계속 번호 매기기)

### P2 - Medium
3. ...

### P3 - Low
...

---

## Summary

| Category | Count | Details |
|----------|-------|---------|
| Naming | 2 | camelCase 오류 2건 |
| Structure | 1 | 메서드 길이 초과 1건 |
| Style | 0 | - |

---

## Recommendations

1. 우선순위: P0 → P1 → P2 → P3
2. 실행 계획: [구체적 수정 순서]
3. 자동화 가능 항목: [EditorConfig, Roslyn 분석기 추천]
```

**Inline comments** (파일별 상세 지적):
```
::code-comment{file="path/to/file.cs" line="42" severity="P0"}
명명 규칙: private 필드는 _camelCase를 사용하세요.
::
```

### 7) Next Steps Confirmation

검사 완료 후 사용자에게 다음 선택지 제시:

```markdown
---

## Next Steps

**검사 완료**: P0 X건, P1 X건, P2 X건, P3 X건

**어떻게 진행하시겠습니까?**

1. **모두 수정** - 모든 문제 해결
2. **P0/P1만** - 심각한 문제만 해결
3. **특정 항목만** - 원하는 항목 선택
4. **검사만** - 검사 완료 (수정 없음)

선택하거나 구체적인 지시를 입력하세요.
```

**중요**: 사용자의 명확한 확인 없이 수정하지 않습니다 (검사 우선).

## Resources

### references/

| File | Purpose |
|------|---------|
| `naming-conventions.md` | 명명 규칙 (PascalCase, camelCase 등) |
| `code-style-rules.md` | 코드 스타일 (접근제한자, LINQ, 예외처리) |
| `structure-guidelines.md` | 구조 지침 (멤버 순서, 메서드 길이) |
| `checklist.md` | 종합 체크리스트 |

## 사용 예시

### 사용자 요청 예시

```
현재 파일이 C# 컨벤션을 따르는지 확인해줄 수 있을까?
```

```
이 코드를 컨벤션에 맞게 리팩토링해줘
```

```
어느 부분이 가장 문제인지 알려줄 수 있을까?
```

### 스킬 응답 예시

검사 요청 시:
1. 현재 파일 또는 IDE 선택 코드 분석
2. 컨벤션 위반 사항 나열 (심각도별)
3. Good/Bad 예시 제시
4. 수정 제안 제시
5. 자동화 도구 추천 (EditorConfig, Roslyn)

## Integration with Project

이 프로젝트의 C# 코드 표준:

- **참고 파일**: `.agents/skills/csharp-conventions/references/`
- **적용 대상**: `/PerformanceTests/CSharp/` 및 전체 C# 프로젝트
- **CI/CD 연계**: EditorConfig + Roslyn 분석기 활용 권장

## Links

- [Microsoft C# Coding Conventions](https://learn.microsoft.com/ko-kr/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [Microsoft Identifier Naming](https://learn.microsoft.com/ko-kr/dotnet/csharp/fundamentals/coding-style/identifier-names)
- [Pope Kim Coding Standards - C#](https://docs.popekim.com/en/coding-standards/csharp)
- [Pope Kim Coding Standards - C++](https://docs.popekim.com/en/coding-standards/cpp)

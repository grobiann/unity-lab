# Tetris Game - 개발 사양

## 프로젝트 규칙

- 모든 새 파일은 `Assets/AIGenerated/` 폴더 하위에 생성할 것
- Unity MCP를 적극 활용하여 씬/오브젝트/스크립트 생성

---

## 게임 개요

- 장르: 클래식 테트리스 (싱글플레이)
- 뷰: 2D 정면 고정 카메라
- 해상도: 1080 x 1920 (세로 모드) 또는 720 x 1280

---

## 게임 규칙

### 보드

- 크기: 10열 × 20행
- 블록 하나의 크기: 1 Unity Unit

### 테트로미노 (7종)

| 이름 | 모양 | 색상 |
| ---- | ---- | ---- |
| I | ████ | 하늘색 |
| O | ██ / ██ | 노란색 |
| T | ███ / \_█\_ | 보라색 |
| S | \_██ / ██\_ | 초록색 |
| Z | ██\_ / \_██ | 빨간색 |
| J | █\_\_ / ███ | 파란색 |
| L | \_\_█ / ███ | 주황색 |

### 이동 및 조작

- 좌/우 이동: 방향키 ← →
- 소프트 드롭 (빠르게 내리기): 방향키 ↓
- 하드 드롭 (즉시 떨어뜨리기): 스페이스바
- 회전 (시계 방향): 위 방향키 또는 X
- 회전 (반시계 방향): Z
- 홀드: C 또는 Shift

### 물리 규칙

- 낙하 속도: 레벨에 따라 증가 (레벨 1 = 1초/칸, 레벨 10 = 0.1초/칸)
- 벽 킥(Wall Kick): SRS(Super Rotation System) 적용
- 락 딜레이: 바닥에 닿은 후 0.5초 내 이동/회전 가능

### 라인 클리어

- 1줄: 100점 × 레벨
- 2줄: 300점 × 레벨
- 3줄: 500점 × 레벨
- 테트리스(4줄): 800점 × 레벨
- T-Spin: 추가 보너스 점수

### 레벨 시스템

- 10줄 클리어마다 레벨 업
- 최대 레벨: 15

---

## 기술 아키텍처

### 씬 구성

```text
Assets/AIGenerated/Scenes/
├── MainMenu.unity       # 타이틀, 시작 버튼
├── GameScene.unity      # 메인 게임
└── GameOver.unity       # 게임 오버 화면
```

### 스크립트 구성

```text
Assets/AIGenerated/Scripts/
├── Core/
│   ├── Board.cs             # 보드 상태 관리 (2D 배열)
│   ├── Tetromino.cs         # 테트로미노 정의 (모양, 색상)
│   ├── Piece.cs             # 현재 떨어지는 블록 제어
│   └── GameManager.cs       # 게임 상태, 점수, 레벨
├── UI/
│   ├── UIManager.cs         # 점수/레벨/라인 UI 업데이트
│   └── NextPieceDisplay.cs  # 다음 블록 미리보기
└── Audio/
    └── AudioManager.cs      # 배경음, 효과음
```

### 프리팹 구성

```text
Assets/AIGenerated/Prefabs/
├── Block.prefab             # 단일 블록 (SpriteRenderer)
└── Ghost.prefab             # 고스트(미리보기) 블록 (반투명)
```

### 주요 컴포넌트 설계

#### Board.cs

- `bool[,] grid` (10×20) — 점유 상태
- `Color[,] colorGrid` — 색상 상태
- `SpawnPiece()` — 새 블록 스폰
- `IsValidPosition()` — 유효 위치 검사
- `PlacePiece()` — 블록 고정
- `ClearLines()` — 완성 줄 제거 및 점수 계산

#### Piece.cs

- `Move(Vector2Int direction)` — 이동
- `Rotate(int direction)` — SRS 회전
- `HardDrop()` — 즉시 낙하
- `UpdateGhost()` — 고스트 블록 위치 갱신
- `Lock()` — 블록 고정 처리

#### GameManager.cs (Singleton)

- `int score`, `int level`, `int lines`
- `Tetromino holdPiece`, `Tetromino[] nextQueue` (3개 미리보기)
- `GameState` Enum: Idle / Playing / Paused / GameOver

---

## UI 레이아웃

```text
┌─────────────────────────┐
│  HOLD      SCORE        │
│  [블록]    000000        │
│            LEVEL  05    │
│  ┌────────────┐  NEXT   │
│  │            │  [블록1]│
│  │   BOARD    │  [블록2]│
│  │  10 × 20   │  [블록3]│
│  │            │         │
│  └────────────┘         │
└─────────────────────────┘
```

---

## 개발 순서 (권장)

1. **GameScene 기본 구성** — 카메라, 보드 배경, 격자선
2. **Board + Piece 핵심 로직** — 블록 생성, 이동, 회전, 고정
3. **라인 클리어** — 완성 줄 제거 및 위 블록 내리기
4. **점수 / 레벨 시스템**
5. **홀드 / 넥스트 큐**
6. **고스트 블록**
7. **UI 연동** (점수, 레벨, 라인 수)
8. **게임 오버 / 재시작**
9. **메인 메뉴 씬**
10. **사운드 (옵션)**

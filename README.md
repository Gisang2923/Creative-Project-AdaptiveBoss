[README.md](https://github.com/user-attachments/files/35655799/README.md)
<div align="center">

# THE LAST OATH

**플레이어가 보스를 학습한 뒤, 보스도 플레이어를 학습한다면?**

Unity 기반 1인 제작 2D 검술 액션 게임  
반복 도전과 성장, 그리고 플레이어의 습관에 대응하는 **규칙 기반 적응형 보스 AI**

[프로젝트 상세 포트폴리오](https://www.notion.so/400ea028cbd181cb8af7c2741e949e97) · [개발 브랜치](https://github.com/Gisang2923/Creative-Project-AdaptiveBoss/tree/feature/presentation)

</div>

---

## 1. Project Overview

> **이미 공략법을 익힌 보스에게, 어떻게 다시 생각하고 도전할 이유를 만들 수 있을까?**

`THE LAST OATH`는 보스의 정해진 패턴을 반복 학습하는 액션 게임에서 출발했습니다. 첫 승리로 전투가 끝나는 대신, 이후에는 보스가 플레이어의 반복 행동을 관찰하고 대응하기 시작합니다.

핵심 목표는 보스의 패턴을 단순히 추가하는 것이 아니라, **플레이어의 반복 행동을 분석해 보스의 의사결정에 반영하는 전투 시스템**을 만드는 것입니다.

| 항목 | 내용 |
| --- | --- |
| 장르 | 2D 검술 액션 / 보스전 중심 |
| 개발 형태 | 1인 프로젝트 (게임 기획·프로그래밍·시스템 통합) |
| 엔진 | Unity **6000.3.12f1** |
| 언어 | C# |
| 주요 기술 | Unity Input System, URP 2D, TextMesh Pro |
| 주요 구성 | 검술 전투 · 진행 상태 관리 · 플레이어 행동 분석 · 적응형 보스 · 전투 로그 |

## 2. System Architecture

보스의 의사결정은 **플레이어 행동 기록 → 상황별 습관 분석 → 대응 후보 선택 → 실제 전투 결과 기록**의 흐름으로 구성됩니다.

```text
Player Input / Combat
        │
        ▼
    CombatLogger ──────────────┐
        │                      │
        ▼                      │
  PlayerBehaviorModel          │
  (Contextual Habit Scores)    │
        │                      │
        ▼                      │
 BossAdaptiveDecisionSource    │
  (Policy + Response Pool)     │
        │                      │
        ▼                      │
    Boss Action ──> Combat Result / Adaptive Events
                               │
                               └──> Next Decisions
```

| 시스템 | 주요 구현 | 역할 |
| --- | --- | --- |
| 플레이어 행동 모델 | `PlayerBehaviorModel.cs` | 상황별 행동 기록을 기반으로 습관 점수 계산 |
| 보스 적응 판단 | `BossAdaptiveDecisionSource.cs` | 임계값·정책·Response Pool을 이용한 대응 선택 |
| 전투 기록 | `CombatLogger.cs` | 전투 행동, 반응 타이밍, 적응 이벤트, 결과 기록 |
| 게임 진행 | `GameProgression.cs`, `GamePhase.cs` | 진행 단계 및 성장 상태 관리 |
| 전투 연출 | `AdaptivePresentationController.cs` | 적응 성공 시 연출 이벤트 연결 |

보스의 적응형 판단은 **`Act2Adaptive` 단계에서 활성화**됩니다. `GamePhase`는 `FirstEncounter`, `Act1`, `Act1Cleared`, `Act2Adaptive`, `Completed`로 구분되어 진행 상태를 관리합니다.

## 3. Gameplay Systems

### Sword Combat

- 기본 3연타, 이동·회피·대시, 패링·카운터, 차지 공격, 회복을 결합한 전투.
- **Perfect Dodge / Perfect Parry** 성공 시 `Precision Stack` 획득.
- 최대 **5스택** 도달 시 강화 공격을 사용할 수 있도록 구성.
- 공격의 위력뿐 아니라 적절한 타이밍에 위험을 넘기는 판단을 보상하도록 설계.

### Progression & Stat Management

- `GameProgression`에서 진행 단계, 사망 횟수, 의지 회복 단계, 성장 포인트를 관리합니다.
- 의지 회복은 **4단계**이며, 각 단계에서 플레이어 능력 및 화면 제한을 다르게 적용합니다.
- 의지 4단계 이후에는 성장 포인트로 **공격력·체력 각각 최대 5레벨**까지 강화할 수 있습니다.
- 진행 상태 변경 이벤트를 통해 런타임 플레이어 능력치와 UI를 갱신합니다.

### Rule-based Adaptive Boss AI

이 프로젝트의 적응형 AI는 **생성형 AI나 신경망 학습 모델이 아닌, 게임 내부에서 동작하는 규칙 기반 의사결정 시스템**입니다. 플레이어의 행동을 모방하지 않고, 반복되는 행동에 맞는 대응을 선택합니다.

```text
Player Actions
    ↓
Contextual Behavior Tracking
    ↓
Habit Detection (samples / thresholds)
    ↓
Persistent Adaptive Policy
    ↓
Response Pool Selection
    ↓
Boss Action → Player Reaction Tracking
                    ↓
              Follow-up Adaptation
```

핵심 설계 원칙은 다음과 같습니다.

- **현재 입력을 즉시 읽고 무조건 반격하지 않음:** 상황별로 축적된 플레이어 행동 기록을 바탕으로 습관을 판단합니다.
- **습관 하나에 정답 하나를 강요하지 않음:** 조건을 만족하는 여러 대응 후보 중 선택해 패턴 고착을 줄입니다.
- **2차 적응:** 보스의 적응 행동 이후 플레이어가 공격·접근·거리 유지를 선택하는지 다시 관찰합니다.
- **대응은 실패할 수 있어야 함:** 플레이어가 습관을 바꾸면 보스의 판단도 빗나갈 수 있도록 설계합니다.
- **변화의 인지성:** 시각 연출 및 대사 등을 통해 보스가 다른 방식으로 대응한다는 사실을 전달합니다.

### Combat Logging

`CombatLogger`는 전투 세션과 행동 데이터를 기록합니다. 주요 기록 대상에는 보스 행동, 플레이어 대응, 거리·타이밍, 적응형 정책/대응 이벤트, 전투 결과 등이 포함됩니다. 기록은 Unity의 `Application.persistentDataPath` 아래 `CombatLogs` 폴더에 JSON 형식으로 저장됩니다.

로그는 **일반 보스와 적응형 보스의 행동 구성 차이**를 비교하고, 실제 플레이에서 의도한 규칙이 작동하는지 점검하는 데 사용합니다. 로그 수집 기능과 플레이 테스트 결과는 서로 구분해 관리합니다.

## 4. Project Structure

```text
Assets/
└── _Project/
    ├── Scripts/
    │   ├── AI/           # 플레이어 행동 모델 · 전투 로그
    │   ├── Boss/         # 보스 행동 · 적응형 의사결정
    │   ├── Player/       # 플레이어 전투 · 성장 · 입력
    │   ├── Combat/       # 피해 · 히트 판정 · 전투 연출
    │   ├── Core/         # 게임 진행 · 씬 전환 · 컷신
    │   ├── Afterlife/    # NPC 대화 · 의지 회복 · 성장 UI
    │   └── UI/           # 전투 HUD · 타이틀 화면
    ├── Scenes/
    │   ├── TitleScreen.unity
    │   ├── BossBattle.unity
    │   └── AfterLife.unity
    ├── Audio/
    └── Art/
```

## 5. Getting Started

### 개발 환경

1. 이 저장소를 클론합니다.
2. **Unity Hub**에서 프로젝트 폴더를 엽니다.
3. 프로젝트에 기록된 Unity Editor 버전 **6000.3.12f1** 사용을 권장합니다.
4. `Assets/_Project/Scenes/TitleScreen.unity`를 열고 Play를 실행합니다.

```bash
git clone https://github.com/Gisang2923/Creative-Project-AdaptiveBoss.git
```

> **브랜치 안내:** 기본 브랜치는 `main`이며, 최근 게임 진행·연출 구현은 [`feature/presentation`](https://github.com/Gisang2923/Creative-Project-AdaptiveBoss/tree/feature/presentation) 브랜치에 있습니다. 해당 구현을 확인하려면 아래와 같이 브랜치를 전환하세요.

```bash
git switch feature/presentation
```

### 기본 조작 — 현재 `PlayerControls.inputactions` 기준

| 동작 | 키 |
| --- | --- |
| 이동 | 방향키 |
| 점프 | `Space` |
| 기본 공격 | `A` |
| 패링/카운터 | `S` |
| 대시 | `D` |
| 차지 공격 | `F` |
| 회복 | `H` |
| NPC 상호작용 | `E` |

> 조작 및 UI는 개발 중 조정될 수 있습니다. 실제 인게임 입력 설정을 우선합니다.

## 6. Engineering Notes

- **판정과 대응의 분리:** 플레이어의 현재 입력에 무조건 반응하는 방식 대신, 누적된 행동의 맥락과 습관 점수로 보스의 대응 조건을 평가합니다.
- **Response Pool:** 특정 습관에 대한 단일 정답 패턴을 고정하지 않고 여러 대응 행동 중 선택합니다.
- **후속 적응:** 적응 행동 이후 플레이어의 반응도 기록하여 다음 판단에 반영합니다.
- **관측 가능성:** 전투 로그와 디버그 정보를 사용해 어떤 습관이 감지되었고 어떤 대응이 선택되었는지 추적할 수 있도록 구성했습니다.

ChatGPT, Claude, Codex 등은 개발 보조 도구로 활용하며, **게임 실행 중 보스의 판단은 Unity 내 C# 규칙 기반 시스템이 수행합니다.**

---

**THE LAST OATH** — Context-aware, rule-based adaptive boss combat.

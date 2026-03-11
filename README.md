# Unity Random Handler

한국어 / English

---

## 🌐 한국어

### 📢 소개
Unity 프로젝트에서 랜덤 관련 작업을 **조금 더 쉽게** 처리하기 위해 만든 유틸리티 스크립트 모음입니다.  
제가 실제로 필요했던 기능 위주로 작성해서 기능이 많지는 않지만, 현재 템플릿 구조를 기준으로 원하는 기능을 쉽게 추가할 수 있습니다.

### 🚧 설치
1. 이 레포지토리를 클론합니다.
2. `Script` 폴더의 스크립트들을 본인 Unity 프로젝트에 복사합니다.

### 📜 포함된 스크립트
- `RandomHandler.cs` : 기본 랜덤 헬퍼 (확률/범위/문자열/Enum 등)
- `ArrayRandomExtension.cs` : 배열/Span 랜덤 확장 메서드
- `ListRandomExtension.cs` : List 랜덤 확장 메서드
- `WeightedTable.cs` : 가중치 기반 랜덤 선택 테이블

### 🚀 간단 사용법

#### 1) RandomHandler
```csharp
// 30% 확률 체크
bool success = RandomHandler.IsRandomChance(0.3);

// 1~9 범위 랜덤 int (max는 제외)
int value = RandomHandler.Range(1, 10);
```

#### 2) ArrayRandomExtension
```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

// 배열 섞기
numbers.Shuffle();

// 랜덤 요소 하나 가져오기
int randomNumber = numbers.GetRandomElement();
```

#### 3) ListRandomExtension
```csharp
using System.Collections.Generic;

List<string> names = new List<string> { "A", "B", "C", "D" };

// 랜덤 요소 가져오고 리스트에서 제거
string picked = names.GetRandomPop();

// 랜덤 부분집합 가져오기
List<string> subset = names.GetRandomSubset(2);
```

#### 4) WeightedTable
```csharp
var lootTable = new WeightedTable<string>(new (string item, float weight)[]
{
    ("Common", 70f),
    ("Rare", 25f),
    ("Legendary", 5f)
});

string result = lootTable.GetRandomItem();
```

### ⚙️ 참고사항
- 현재 코드는 최소 기능 중심입니다.
- 같은 패턴(Extension/Helper/Table)을 따라 원하는 랜덤 기능을 추가해 사용하면 됩니다.

---

## 🌐 English

### 📢 Overview
This is a small set of random utility scripts for Unity to make random-related tasks **easier to use**.  
It only contains features I personally needed, so it is intentionally lightweight. You can extend it easily by following the current script templates.

### 🚧 Installation
1. Clone this repository.
2. Copy scripts in the `Script` folder into your Unity project.

### 📜 Included Scripts
- `RandomHandler.cs` : Core random helpers (chance/range/string/enum)
- `ArrayRandomExtension.cs` : Random extensions for arrays/spans
- `ListRandomExtension.cs` : Random extensions for lists
- `WeightedTable.cs` : Weighted random selection table

### 🚀 Quick Usage

#### 1) RandomHandler
```csharp
// 30% chance check
bool success = RandomHandler.IsRandomChance(0.3);

// Random int in range 1~9 (max is exclusive)
int value = RandomHandler.Range(1, 10);
```

#### 2) ArrayRandomExtension
```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

// Shuffle array
numbers.Shuffle();

// Get one random element
int randomNumber = numbers.GetRandomElement();
```

#### 3) ListRandomExtension
```csharp
using System.Collections.Generic;

List<string> names = new List<string> { "A", "B", "C", "D" };

// Get random element and remove it from list
string picked = names.GetRandomPop();

// Get random subset
List<string> subset = names.GetRandomSubset(2);
```

#### 4) WeightedTable
```csharp
var lootTable = new WeightedTable<string>(new (string item, float weight)[]
{
    ("Common", 70f),
    ("Rare", 25f),
    ("Legendary", 5f)
});

string result = lootTable.GetRandomItem();
```

### ⚙️ Notes
- The project is intentionally minimal.
- Add your own features by following the same Extension/Helper/Table patterns.

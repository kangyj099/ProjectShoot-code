# ProjectShoot 코드 모음

Unity 6로 만든 2D 종스크롤 슈팅 게임으로, 2026년 4월부터 10월까지 팀 프로젝트로 개발했다.

이 레포는 실행되는 프로젝트가 아니라 읽기용 코드 모음이다. 원본 프로젝트에서 레포 소유자가 직접 작성한 스크립트만 골라 담았다. 각 파일 맨 위 주석에 원본 경로가 있다. 코드는 원본 그대로이며, 일부는 원본 프로젝트의 다른 코드(`CommonDefine`의 enum, `GameSceneManager`, `SkillHandler`)에 의존한다.

## 사용 기술

- Unity 6 (6000.3)
- C#
- UniTask
- Input System

## 폴더

폴더 번호는 포트폴리오 문서의 장 번호와 같다.

- `0_Foundation`: 오브젝트 구조와 기본 컴포넌트. `BaseObject`에서 플레이어와 몬스터 오브젝트로 이어지는 상속 구조, Controller, `ObjectData`, `Health`, `Movement`, 입력 관리(`InputActionManager`)가 있다.
- `1_BehaviourPattern`: 몬스터 행동 패턴. 패턴 SO와 시퀀스, 스텝, 이를 실행하는 `BehaviourPatternRunner`, 패턴 편집 창 `BehaviourPatternEditorWindow`가 있다.
- `2_WaveSpawn`: 데이터 기반 웨이브 소환. 스테이지 웨이브 SO, 몬스터 그룹 SO, 소환 대형, 소환 위치 그룹, `MonsterSpawnRunner`, 커스텀 인스펙터가 있다.
- `3_Collision`: 충돌 이벤트 전달 구조. `CollisionEntity`, Sender와 Receiver와 Context 인터페이스, `HitInfo`, 대미지 이벤트 구현(`DamageSender`, `DamageCollCtx`)이 있다.
- `4_AssetLoaderPool`: 에셋 로더 인터페이스와 오브젝트 풀. `IAssetLoader`, `ResourcesLoader`, `Pool`, `PoolManager`, `ObjectSpawner`가 있다.

## 구현 내용

### 제작 방향

콘텐츠 제작자가 Unity 에디터 안에서 필요한 요소를 골라 조합하고 편집까지 끝낼 수 있게 만드는 것을 목표로 했습니다. 몬스터의 행동, 웨이브 구성, 소환 대형은 ScriptableObject 에셋으로 만들었습니다. 에셋마다 편집 창이나 인스펙터 기능도 만들었습니다.

### 오브젝트 구조

> 상태는 `BaseObject`가, 행동은 Controller가 맡도록 역할 분할

게임에 나오는 모든 오브젝트는 `BaseObject`를 상속합니다. 플레이어와 몬스터처럼 스스로 움직이고 공격하는 오브젝트는 `BaseObject` 아래의 추상 클래스 `ActorObject`를 상속합니다.

오브젝트마다 다른 설정값은 ScriptableObject인 `ObjectData`에 담습니다. 소환할 때는 `ObjectData`에 연결된 프리팹으로 오브젝트를 만든 뒤 `SetData`로 설정값을 넣습니다. 프리팹을 구분하는 `ObjectID` 컴포넌트는 임포트한 프리팹에 없으면 자동으로 붙습니다. ID 값은 새로 만든 GUID입니다.

행동은 Controller가 맡습니다. 플레이어는 입력으로, 몬스터는 행동 패턴으로 움직입니다. 입력은 `InputActionManager`가 Input System의 액션을 이벤트로 바꿔 Controller에 전달합니다.

HP가 0이 되면 Controller가 `Health`의 사망 이벤트를 받아 오브젝트의 `Release()`를 부릅니다. `Release()`는 오브젝트 종류마다 구현이 다릅니다. 풀 오브젝트는 풀로 돌아가고, 일반 오브젝트는 파괴됩니다.

---

### 행동 패턴과 편집 툴

몬스터의 행동은 ScriptableObject인 행동 패턴 에셋으로 정의합니다. 행동의 가장 작은 단위가 스텝이고, 스텝을 차례로 이은 것이 시퀀스, 시퀀스를 묶은 것이 패턴입니다. 몬스터의 Controller는 소환될 때 패턴 에셋을 받아 실행합니다.

스텝은 대기, 지점 이동, 방향 이동, 공격 켜기와 끄기 네 종류입니다. 시퀀스는 스텝 목록을 `[SerializeReference]`로 직렬화해서, `IBehaviourStep`을 구현한 서로 다른 종류의 스텝을 한 목록에 담습니다. 실행 시점은 스텝마다 Update와 FixedUpdate 중 하나로 정합니다. 지점 이동 스텝은 FixedUpdate에서 실행합니다.

패턴 에셋은 같은 패턴을 쓰는 몬스터들이 함께 읽는 데이터입니다. 그래서 몇 번째 스텝을 실행하고 있는지, 스텝을 시작한 지 얼마나 지났는지 같은 실행 상태는 몬스터마다 하나씩 가진 `BehaviourPatternRunner`에 둡니다. 몬스터의 이동과 공격 함수도 Runner가 델리게이트로 연결받습니다. 스텝은 `Movement`나 `SkillHandler`를 직접 참조하지 않고, Runner에 연결된 함수를 부릅니다.

패턴 에셋은 편집 창(`Tools/행동패턴 편집기`)에서 편집합니다. 에셋을 고르면 기본 시퀀스에 스텝을 추가, 삭제, 교체할 수 있습니다. 스텝 순서는 드래그로 바꿉니다. 시퀀스가 없는 패턴에는 기본 시퀀스를 새로 만들 수 있습니다. 스텝의 입력 칸은 리플렉션으로 필드를 읽어 타입에 맞게 그리므로, 스텝 종류마다 편집 화면을 따로 만들지 않았습니다.

---

### 데이터 기반 웨이브 소환

> 스테이지별로 몬스터가 언제, 어디서, 어떤 대형으로 나오는지 SO에셋에 정의해서 등록

스테이지의 웨이브 목록은 ScriptableObject인 `StageMonsterWavesSO`에 담습니다. 웨이브마다 등장 시간, 나올 몬스터 그룹, 몬스터들이 따를 행동 패턴, 소환 대형과 대형 각도를 정합니다.

스테이지가 시작되고 다음 웨이브의 등장 시간이 지나면 `MonsterSpawnRunner`가 웨이브를 소환합니다. 소환 위치는 무작위로 고른 위치 그룹 안에서 Transform 하나를 다시 무작위로 골라 정합니다. 몬스터는 소환 위치를 중심으로, 대형 각도만큼 회전한 대형의 각 자리에 놓입니다. 한 웨이브의 몬스터는 모두 비활성 상태로 소환한 뒤 한꺼번에 활성화합니다.

웨이브 데이터 인스펙터에는 웨이브를 등장 시간순으로 정렬하는 버튼을, 대형 인스펙터에는 자식 오브젝트의 위치로 대형 자리를 채우는 버튼을 두었습니다. 대형의 자리 번호와 소환 위치 그룹은 씬 뷰에 기즈모로 그립니다. 웨이브 데이터를 수정하면 음수인 등장 시간을 0으로 고치고 경고합니다. 몬스터 수가 대형 자리 수보다 많을 때도 경고합니다.

---

### 충돌 이벤트 전달 구조

> 충돌로 생기는 효과를 보내는 쪽(Sender), 효과의 내용(Context), 받는 쪽(Receiver)으로 나눴습니다.

모든 오브젝트는 `BaseObject`가 만드는 `CollisionEntity`를 하나씩 가집니다. 상대에게 주는 효과는 Sender로, 받는 효과는 Receiver로 `CollisionEntity`에 등록합니다.

충돌이 일어나면 부딪힌 두 오브젝트의 Entity가 각각 등록된 Sender마다 Context를 만들어 상대 Entity로 보냅니다. Context를 받은 Entity는 충돌 종류가 같은 Receiver에게 Context를 넘깁니다.
* 대미지 처리 예시
    공격자의 `DamageSender`가 `DamageCollCtx`만들어 피격자에게 전달
    피격자의 `Health`가 DamageCollCtx를 받아 HP 감소 처리

---

### 오브젝트 풀

> 프리팹 단위로 풀 생성

오브젝트 풀은 Unity의 `ObjectPool<T>`를 감싼 `Pool<T>`로 만들었습니다. `PoolManager`는 프리팹마다 풀을 하나씩 관리합니다. `Pool<T>`의 `T`는 프리팹에 붙은 컴포넌트 타입이라 프리팹마다 다릅니다. 그래서 처음 요청받은 프리팹의 풀은 런타임에 읽은 컴포넌트 타입으로 `MakeGenericType`을 써서 만듭니다.

`ObjectSpawner`는 `ObjectData`로 풀 오브젝트나 일반 오브젝트를 만듭니다. 풀 오브젝트는 `IPoolable`인터페이스를 구현합니다. `IPoolable`을 통해 자기가 소속된 풀에 대한 정보를 가지고있습니다. `Return()`을 부르면 속한 풀로 돌아가고, 풀이 없으면 파괴됩니다.

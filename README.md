# ProjectShoot 코드 모음

Unity 6로 만든 2D 종스크롤 슈팅 게임으로, 2026년 4월부터 10월까지 팀 프로젝트로 개발했다.

이 레포는 실행되는 프로젝트가 아니라 읽기용 코드 모음이다. 원본 프로젝트에서 레포 소유자가 직접 작성한 스크립트만 골라 담았다. 각 파일 맨 위 주석에 원본 경로가 있다. 코드는 원본 그대로이며, 일부는 원본 프로젝트의 다른 코드(`CommonDefine`의 enum, `GameSceneManager`, `SkillHandler`)에 의존한다.

## 폴더

폴더 번호는 포트폴리오 문서의 장 번호와 같다.

- `0_Foundation`: 오브젝트 구조와 기본 컴포넌트. `BaseObject`에서 플레이어와 몬스터 오브젝트로 이어지는 상속 구조, Controller, `ObjectData`, `Health`, `Movement`, 입력 관리(`InputActionManager`)가 있다.
- `1_BehaviourPattern`: 몬스터 행동 패턴. 패턴 SO와 시퀀스, 스텝, 이를 실행하는 `BehaviourPatternRunner`, 패턴 편집 창 `BehaviourPatternEditorWindow`가 있다.
- `2_WaveSpawn`: 데이터 기반 웨이브 소환. 스테이지 웨이브 SO, 몬스터 그룹 SO, 소환 대형, 소환 위치 그룹, `MonsterSpawnRunner`, 커스텀 인스펙터가 있다.
- `3_Collision`: 충돌 이벤트 전달 구조. `CollisionEntity`, Sender와 Receiver와 Context 인터페이스, `HitInfo`, 대미지 이벤트 구현(`DamageSender`, `DamageCollCtx`)이 있다.
- `4_AssetLoaderPool`: 에셋 로더 인터페이스와 오브젝트 풀. `IAssetLoader`, `ResourcesLoader`, `Pool`, `PoolManager`, `ObjectSpawner`가 있다.

## 사용 기술

- Unity 6 (6000.3)
- C#
- UniTask
- Input System

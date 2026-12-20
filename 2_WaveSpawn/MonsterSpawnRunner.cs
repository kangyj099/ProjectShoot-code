// 원본: Assets/Script/Game/Spawn/MonsterSpawnRunner.cs
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;


public class MonsterSpawnRunner : MonoBehaviour
{
    // 몬스터를 스폰할 스폰 위치 그룹을 선택함
    // 스폰 위치 그룹 안에 있는 Transform중 랜덤한 하나 선택해 스폰 몬스터의 초기 위치, 각도를 세팅함
    public SpawnTransformGroups SpawnTransformGroups { get; private set; }
    private ObjectSpawner objectSpawner;
    public StageMonsterWavesSO MonsterWavesData { get; private set; }
    List<MonsterWave> MonsterWaves => MonsterWavesData.monsterWaves;

    // stage 세팅하고 나서 지난 시간(tick, 초단위) MonsterWave.triggerTime 비교값
    float stageRunTick = 0.0f;
    // 다음 소환할 Wave 번호
    int nextWaveIndex = 0;


    public void SetStage(Stage stage)
    {
        SpawnTransformGroups = stage.MonsterSpawnTransformGroups;
        MonsterWavesData = stage.MonsterWavesData;
        stageRunTick = 0.0f;
        nextWaveIndex = 0;
        Debug.Log($"몬스터 스포너 시작: {SpawnTransformGroups.GroupCount}개의 스폰 위치 그룹이 설정됨");
    }

    void Start()
    {
        objectSpawner = GameSceneManager.Instance.Spawner;
    }

    void Update()
    {
        stageRunTick += Time.deltaTime;

        // 웨이브 소환
        if (nextWaveIndex < MonsterWaves.Count)
        {
            var nextWave = MonsterWaves[nextWaveIndex];
            if (stageRunTick >= nextWave.triggerTime)
            {
                Debug.Log($"몬스터 웨이브 소환: {nextWaveIndex}번째 웨이브, triggerTime={nextWave.triggerTime}");
                SpawnMonsterWave(nextWave.monsterGroup, nextWave.pattern, nextWave.formation, nextWave.formationAngle).Forget();
                nextWaveIndex++;
            }
        }
    }

    public async UniTaskVoid SpawnMonsterWave(MonsterGroupSO monsterGroup, BehaviourPatternSO behaviourPattern, SpawnFormation spawnFormation, float formationAngle)
    {
        int posGroupIndex = Random.Range(0, SpawnTransformGroups.GroupCount);
        Transform spawnTransform = SpawnTransformGroups.GetRandomTransform(posGroupIndex);
        if (spawnTransform == null)
        {
            Debug.LogError($"몬스터 {monsterGroup.name} 스폰 실패: 몬스터 스폰 위치 그룹 {posGroupIndex}에 유효한 스폰 위치가 없음");
            return;
        }

        // 그룹 내 몬스터 모두 소환 후 동시에 active
        List<MonsterObject> monsters = new List<MonsterObject>(monsterGroup.monsterList.Count);


        // TODO. spawnFormation의 pos를 formationRotation만큼 회전시켜서 소환해야 함.
        // 소환 몬스터 바라보는 방향을 포메이션 기준 Y-방향
        for (int i = 0; i < monsterGroup.monsterList.Count; i++)
        {
            var monsterData = monsterGroup.monsterList[i];
            Vector3 position = spawnTransform.position + spawnFormation.GetPosition(i, formationAngle);

            //몹 비활성화로 담아두기
            var monster = await SpawnMonster(monsterData, position, formationAngle, behaviourPattern);
            monsters.Add(monster);
            monster.gameObject.SetActive(false);
        }

        // 모든 몬스터 소환 후 동시에 활성화
        foreach (var monster in monsters)
        {
            monster.gameObject.SetActive(true);
        }
    }

    public async UniTask<MonsterObject> SpawnMonster(MonsterObjectData monsterPrefab, Vector3 position, float angle = 0, BehaviourPatternSO behaviourPattern = null)
    {
        var rot = Quaternion.Euler(0, 0, 180 + angle);  // 포메이션 기준 Y-방향 바라보기

        var monster = await objectSpawner.SpawnPoolObject(monsterPrefab, position, rot) as MonsterObject;
        if (behaviourPattern != null)
        {
            monster.Controller.SetBehaviourPattern(behaviourPattern);
        }
        return monster;
    }

    public async UniTask<MonsterObject> SpawnNonPoolMonster(MonsterObjectData monsterPrefab, Vector3 position, Quaternion? rotation = null, BehaviourPatternSO behaviourPattern = null)
    {
        if (rotation == null)
        {
            rotation = Quaternion.identity;
        }

        var monster = await objectSpawner.SpawnObject(monsterPrefab, position, rotation.Value, null) as MonsterObject;
        if (behaviourPattern != null)
        {
            monster.Controller.SetBehaviourPattern(behaviourPattern);
        }
        return monster;
    }
}

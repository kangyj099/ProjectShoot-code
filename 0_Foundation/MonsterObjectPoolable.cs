// 원본: Assets/Script/Game/Object/Actors/Monster/MonsterObjectPoolable.cs
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class MonsterObjectPoolable : MonsterObject, IPoolable
{
    public override ObjectType GetObjectType() => ObjectType.None;

    public IPool Pool { get; set; }

    // BaseObject 추상 메서드 구현
    public override void SetData(ObjectData data)
    {
        base.SetData(data);
    }

    public override void Release()
    {
        Controller.SetBehaviourPattern(null);
        this.Return();
    }

    // IPooledObject 인터페이스 구현
    public void OnGet()
    {
        gameObject.SetActive(true);
    }
    public void OnReturn()
    {
        gameObject.SetActive(false);
    }

    protected override void InitCollisionEntity()
    {
        base.InitCollisionEntity();
    }
}
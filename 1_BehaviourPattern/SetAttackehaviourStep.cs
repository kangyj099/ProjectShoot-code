// 원본: Assets/Script/Game/Data/BehaviourPattern/Steps/SetAttackehaviourStep.cs
using Unity.VisualScripting;
using UnityEngine;

public class SetAttackehaviourStep : BehaviourStep
{
    public override string Name => "공격 켜기/끄기";
    public override BehaviourType Type => BehaviourType.SetAttack;
    public override bool IsFixedStep => false;

    /// <summary>
    /// 공격 켤지 끌지.
    /// true: 공격 켜기. false: 공격 끄기
    /// </summary>
    [SerializeField] private bool IsAttackOn = false;

    public override void Start(BehaviourPatternRunner runner)
    {
        runner.SetAttack(IsAttackOn);
    }

    public override bool CheckStepComplete(BehaviourPatternRunner runner)
    {
        return true;
    }
}

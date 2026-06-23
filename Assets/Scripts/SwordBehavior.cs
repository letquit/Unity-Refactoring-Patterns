using UnityEngine;

/// <summary>
/// 剑类武器的具体行为实现，继承 WeaponBase 以获得 IWeapon 接口的默认适配。
/// 作为策略模式中的具体策略，将"近战挥砍"的攻击语义封装为独立可替换单元。
/// WeaponController 仅通过 IWeapon.Use() 调用此方法，完全 unaware 于具体武器类型。
/// </summary>
public class SwordBehavior : WeaponBase
{
    /// <summary>
    /// 剑的基础伤害值，作为序列化字段可在 Inspector 中按实例调整。
    /// 实际伤害计算通常会在此基础上叠加角色属性、暴击、元素加成等修饰层，
    /// 此处仅保留基础值以维持单一职责——复杂公式应由独立的 DamageCalculator 处理。
    /// </summary>
    public float damage = 10f;

    /// <summary>
    /// 角色动画控制器引用，用于触发剑专属的攻击动画。
    /// ⚠️ 注意：当前 Use() 方法中未使用此字段，属于待完成的集成点。
    /// 生产环境中应通过 WeaponController 统一播放动画（如前文所示），
    /// 而非由各武器自行持有动画控制器引用，以避免表现层逻辑分散。
    /// </summary>
    public HeroAnimationController heroAnimationController;

    /// <summary>
    /// 执行剑的攻击行为，重写基类模板方法。
    /// 当前为占位实现，仅输出调试日志；完整版本应包含：
    /// 1. 伤害检测（Physics.OverlapSphere / 射线检测）
    /// 2. 伤害应用（通过 IDamageable 接口通知目标）
    /// 3. 视觉/音效反馈（VFX、SFX 触发）
    /// target 参数对剑而言通常为玩家自身变换（NonTargetedState 传入），
    /// 表示以玩家位置为中心执行范围检测，而非指向特定目标。
    /// </summary>
    /// <param name="target">攻击参考变换，剑类武器用作范围检测的原点</param>
    public override void Use(Transform target)
    {
        // 占位实现：验证调用链路是否通畅
        // 生产代码应替换为完整的攻击逻辑链
        Debug.Log("Swing Sword! Damage: " + damage);
    }
}
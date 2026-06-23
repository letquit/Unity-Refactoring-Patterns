using UnityEngine;

/// <summary>
/// 法杖类武器的具体行为实现，作为策略模式的"上下文（Context）"角色。
/// 与 Sword/Bow 的核心区别：Use() 不包含任何伤害判定或效果生成逻辑，
/// 而是将执行权完全委托给 config.attackStrategy，使同一把法杖可通过更换策略资产
/// 切换为单体火球、AOE冰霜、持续治疗等完全不同的攻击模式，无需修改本类代码。
/// </summary>
public class StaffBehavior : WeaponBase
{
    /// <summary>
    /// 法术基础伤害值，作为策略执行的输入参数之一。
    /// ⚠️ 当前未传递给 attackStrategy.Execute()，策略无法获知伤害数值。
    /// Execute 签名应扩展为包含 damage、owner 等上下文信息，
    /// 否则所有法术造成的效果完全相同，damage 字段沦为装饰。
    /// </summary>
    public float damage = 5f;

    /// <summary>
    /// 法术视觉特效预制体，作为表现层资源传递给策略。
    /// 策略负责在正确的位置/时机实例化此特效，StaffBehavior 不关心特效如何播放。
    /// ⚠️ 缺少空检查：若未赋值且策略尝试 Instantiate，将抛出异常中断施法。
    /// </summary>
    public GameObject spellEffectPrefab;

    /// <summary>
    /// 角色动画控制器引用。
    /// ⚠️ 与前两个武器子类相同的问题：WeaponController 已通过 AnimationHash 统一驱动动画，
    /// 此字段若非用于法杖专属的特殊动画覆盖（如施法手势混合树），应移除以消除冗余依赖。
    /// </summary>
    public HeroAnimationController heroAnimationController;

    /// <summary>
    /// 执行法术攻击：将目标位置与特效资源委托给配置的策略对象。
    /// target 对法杖而言通常是瞄准标记变换（TargetedState）或地面射线命中点，
    /// 策略根据 target.position 决定法术生效的空间坐标。
    /// </summary>
    /// <param name="target">法术释放的目标参考变换，提供空间坐标</param>
    public override void Use(Transform target)
    {
        Debug.Log("Cast Spell! Damage: " + damage);

        // 空安全检查：attackStrategy 是可选配置，未赋值时静默跳过而非崩溃
        // 但应在编辑器 OnValidate 或 Initialize 中警告缺失，避免运行时静默失败难以排查
        if (config.attackStrategy)
        {
            // ⚠️ 关键缺陷：Execute 仅接收位置和特效预制体，丢失了以下关键上下文：
            //   - damage: 策略无法计算实际伤害
            //   - owner/caster: 无法判定击杀归属、友军/敌军过滤
            //   - range: 无法校验目标是否在有效射程内
            // 建议重构 IAttackStrategy.Execute 签名为富上下文对象
            config.attackStrategy.Execute(target.position, spellEffectPrefab);
        }
    }
}
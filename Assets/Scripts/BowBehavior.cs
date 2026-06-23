using UnityEngine;

/// <summary>
/// 弓类武器的具体行为实现，继承 WeaponBase 以获得 IWeapon 接口的默认适配。
/// 作为远程武器策略，核心职责是"发射投射物"而非"直接造成伤害"——
/// 伤害判定完全委托给箭矢预制体自身的碰撞/触发逻辑，实现发射器与命中效果的时空解耦。
/// </summary>
public class BowBehavior : WeaponBase
{
    /// <summary>
    /// 弓的基础伤害值，通常作为箭矢伤害的乘数或基准传递。
    /// ⚠️ 当前 Use() 中仅用于日志输出，未实际传递给箭矢实例。
    /// 生产环境中应通过 IProjectile.Initialize(damage, owner) 注入，
    /// 使箭矢携带正确的伤害数据与归属信息（用于击杀判定、经验分配等）。
    /// </summary>
    public float damage = 7f;

    /// <summary>
    /// 箭矢预制体引用，由 Instantiate 在发射时克隆为运行时实体。
    /// 预制体应包含 Rigidbody/Collider、飞行脚本、VFX 及销毁逻辑。
    /// ⚠️ 缺少空检查：若 Inspector 中未赋值，Instantiate 将抛出异常中断攻击流程。
    /// </summary>
    public GameObject arrowPrefab;

    /// <summary>
    /// 角色动画控制器引用，用于触发拉弓/释放动画。
    /// ⚠️ 与 SwordBehavior 相同的问题：WeaponController 已统一处理动画播放，
    /// 此字段若非用于武器级特殊动画覆盖（如蓄力阶段独立动画层），应移除以避免职责分散。
    /// </summary>
    public HeroAnimationController heroAnimationController;

    /// <summary>
    /// 执行弓的攻击行为：在武器前方生成箭矢实体。
    /// target 参数对弓而言通常是瞄准标记变换（TargetedState）或玩家自身（NonTargetedState），
    /// 但当前实现忽略了 target，固定沿 transform.forward 发射——
    /// 这意味着弓的朝向完全依赖角色骨骼/武器挂载点的旋转，而非瞄准方向。
    /// </summary>
    /// <param name="target">瞄准参考变换，当前未使用，预留用于未来瞄准方向计算</param>
    public override void Use(Transform target)
    {
        // 占位日志 + 基础投射物生成
        // 生产代码应：1.校验 arrowPrefab 非空 2.传递 damage/owner 给箭矢 3.应用瞄准方向
        Debug.Log("Shoot Arrow! Damage: " + damage);

        // 在武器正前方偏移位置生成箭矢，避免与弓模型重叠导致初始碰撞误触发
        // Quaternion.identity 表示世界坐标零旋转——⚠️ 这通常不正确，
        // 箭矢应继承发射方向的旋转（Quaternion.LookRotation(direction)）以正确朝向飞行路径
        Instantiate(arrowPrefab, transform.position + transform.forward, Quaternion.identity);
    }
}
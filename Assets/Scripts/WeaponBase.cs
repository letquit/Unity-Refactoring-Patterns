using UnityEngine;

/// <summary>
/// 武器核心契约，定义所有武器必须实现的完整生命周期方法。
/// WeaponController 仅依赖此接口进行多态调用，完全不感知具体武器类型。
/// 四个方法对应武器的四个关键阶段：配置注入 → 装备激活 → 使用执行 → 卸载清理。
/// </summary>
public interface IWeapon
{
    /// <summary>
    /// 预计算的动画状态机哈希值，避免运行时字符串查找的性能开销。
    /// 由 WeaponController 在 Use() 中读取并传递给 Animator.Play(int)。
    /// </summary>
    int AnimationHash { get; }

    /// <summary>
    /// 注入武器配置数据，完成武器实例的数据绑定。
    /// 由 WeaponFactory 在创建武器后立即调用，将纯数据与运行时行为解耦。
    /// </summary>
    void Initialize(WeaponConfig weaponConfig);

    /// <summary>
    /// 装备时的初始化逻辑，如激活碰撞体、注册输入监听等。
    /// 在武器挂载到角色后、首次使用前调用。
    /// </summary>
    void Equip();

    /// <summary>
    /// 执行武器攻击/使用行为的核心入口，由当前 IWeaponState 在适当时机调用。
    /// target 参数的语义取决于当前状态：NonTargetedState 传入玩家自身变换，
    /// TargetedState 传入瞄准标记变换。
    /// </summary>
    void Use(Transform target);

    /// <summary>
    /// 卸载时的清理逻辑，如停用碰撞体、取消协程、释放资源等。
    /// 在切换武器或销毁前调用，确保无残留状态。
    /// </summary>
    void Unequip();
}

/// <summary>
/// 武器模板基类，为 IWeapon 接口提供合理的默认实现。
/// 采用模板方法模式：Equip/Unequip/Initialize 提供可重写的通用骨架，
/// Use() 保持抽象强制子类实现差异化攻击逻辑。
/// 继承 MonoBehaviour 以支持 Unity 组件系统（序列化、协程、物理查询等）。
/// </summary>
public abstract class WeaponBase : MonoBehaviour, IWeapon
{
    /// <summary>
    /// 武器运行时配置引用，由 Initialize() 注入。
    /// protected 访问级别允许子类读取配置数据（如伤害倍率、攻击范围），
    /// 同时阻止外部直接修改，维护数据封装性。
    /// </summary>
    protected WeaponConfig config;

    /// <summary>
    /// 从配置中的动画名称字符串实时计算哈希值。
    /// ⚠️ 性能注意：Animator.StringToHash 每次调用都会重新计算，
    /// 生产环境中应在 Initialize() 中缓存结果到私有字段，
    /// 此处为简洁写法，高频调用场景需优化。
    /// </summary>
    public int AnimationHash => Animator.StringToHash(config?.animationName);

    /// <summary>
    /// 默认初始化实现：仅存储配置引用。
    /// virtual 允许子类扩展（如解析额外配置字段、初始化内部缓存），
    /// 但必须通过 base.Initialize() 保留基础数据绑定。
    /// </summary>
    public virtual void Initialize(WeaponConfig weaponConfig)
    {
        config = weaponConfig;
    }

    /// <summary>
    /// 默认装备行为：输出调试日志。
    /// 子类可重写以添加碰撞体激活、音效播放等逻辑，
    /// 建议调用 base.Equip() 保留日志以便调试追踪。
    /// </summary>
    public virtual void Equip()
    {
        Debug.Log($"{config.weaponName} equipped.");
    }

    /// <summary>
    /// 抽象使用方法的强制契约：每种武器必须有独特的攻击实现。
    /// 不提供默认实现，防止误用基类的空行为导致静默失败。
    /// </summary>
    public abstract void Use(Transform target);

    /// <summary>
    /// 默认卸载行为：输出调试日志。
    /// 子类可重写以添加资源释放、状态重置等清理逻辑。
    /// </summary>
    public virtual void Unequip()
    {
        Debug.Log($"{config.weaponName} unequipped.");
    }
}
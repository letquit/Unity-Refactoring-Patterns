using UnityEngine;

/// <summary>
/// 武器类型枚举，用于在 Inspector 中提供友好的下拉选择，
/// 同时作为工厂模式或策略选择时的轻量级标识符。
/// ⚠️ 注意：新增武器类型时需同步修改此枚举及所有依赖它的 switch/if 分支，
/// 若类型频繁扩展，建议改用 ScriptableObject 标签系统或地址键替代硬编码枚举。
/// </summary>
public enum WeaponType { Sword, Bow, Staff }

/// <summary>
/// 武器配置数据资产，通过 CreateAssetMenu 支持在 Project 窗口右键创建。
/// 作为纯数据容器，不包含任何运行时行为逻辑，仅持有序列化字段。
/// 同一份配置可被多个武器实例共享引用，修改后所有引用自动同步更新。
/// </summary>
[CreateAssetMenu(fileName = "WeaponConfig", menuName = "Items/WeaponConfig")]
public class WeaponConfig : ScriptableObject
{
    /// <summary>
    /// 武器显示名称，用于 UI 展示、调试日志及本地化键值。
    /// 建议后续接入 Localization Table Key 而非直接存储显示文本。
    /// </summary>
    public string weaponName;

    /// <summary>
    /// 基础伤害数值，作为伤害计算的基准值。
    /// 实际生效伤害应由独立的 DamageCalculator 结合角色属性、Buff 等动态计算，
    /// 此处仅保留策划可直接配置的原始数值。
    /// </summary>
    public float damage;

    /// <summary>
    /// 武器分类标识，用于 UI 筛选、装备槽位限制或成就判定等元逻辑。
    /// 不应在攻击逻辑中用作行为分支判断——行为差异应由 attackStrategy 驱动。
    /// </summary>
    public WeaponType weaponType;

    /// <summary>
    /// 武器有效射程/攻击范围，单位与世界坐标系一致。
    /// 近战武器表示碰撞检测半径，远程武器表示弹道最大飞行距离。
    /// </summary>
    public float range;

    /// <summary>
    /// 武器预制体引用，由 WeaponFactory 在 Instantiate 时作为模板使用。
    /// 包含 Mesh、Collider、VFX 挂载点等视觉与物理组件。
    /// </summary>
    public GameObject prefab;

    /// <summary>
    /// UI 图标精灵，用于背包、快捷栏、商店等界面展示。
    /// </summary>
    public Sprite icon;

    /// <summary>
    /// 动画状态机中的状态名称字符串，运行时由 WeaponBase 转换为哈希值。
    /// ⚠️ 重构风险：重命名 Animator 状态时此字符串不会自动同步，
    /// 建议使用 [AnimatorStateName] 自定义 Drawer 或常量类集中管理。
    /// </summary>
    public string animationName;

    /// <summary>
    /// 攻击策略引用，决定武器的伤害判定方式（单体/AOE/投射物等）。
    /// 这是策略模式的数据层入口：WeaponController 根据此字段选择具体 IAttackStrategy，
    /// 使同一把武器可通过更换策略资产改变攻击行为而无需修改代码。
    /// </summary>
    public AttackStrategy attackStrategy;
}
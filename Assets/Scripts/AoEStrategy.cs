using UnityEngine;

/// <summary>
/// 攻击策略的抽象基类，继承自 ScriptableObject 以支持编辑器内创建、复用与拖拽配置。
/// 作为策略模式的"抽象策略"角色，定义了所有攻击行为的统一执行契约。
/// WeaponBase/StaffBehavior 仅依赖此抽象类型，运行时通过多态调用具体策略，
/// 使同一把武器可通过更换策略资产切换攻击模式，无需修改任何代码。
/// </summary>
public abstract class AttackStrategy : ScriptableObject
{
    /// <summary>
    /// 执行攻击的核心接口方法。
    /// </summary>
    /// <param name="targetPosition">攻击生效的世界坐标，由武器行为根据瞄准/射线检测传入</param>
    /// <param name="spellEffectPrefab">法术视觉表现预制体，由武器配置提供，策略负责实例化与管理生命周期</param>
    public abstract void Execute(Vector3 targetPosition, GameObject spellEffectPrefab);
}

/// <summary>
/// AOE（Area of Effect）范围攻击策略的具体实现。
/// 通过 [CreateAssetMenu] 注册到 Unity 编辑器菜单，设计师可在项目中直接创建此策略资产，
/// 调整参数后拖拽赋值给 StaffBehavior.config.attackStrategy，完成无代码的法术配置。
/// </summary>
[CreateAssetMenu(fileName = "AoEStrategy", menuName = "Spell Strategies/AoE")]
public class AoEStrategy : AttackStrategy
{
    /// <summary>
    /// 执行 AOE 攻击：在目标位置生成法术特效，并根据特效类型智能管理生命周期。
    /// 优先使用传入的预制体；若未配置则自动生成调试用默认效果，确保策略在任何配置下均可运行。
    /// </summary>
    /// <param name="targetPosition">AOE 中心点世界坐标</param>
    /// <param name="spellEffectPrefab">AOE 特效预制体，通常包含 ParticleSystem + 音效 + 碰撞检测</param>
    public override void Execute(Vector3 targetPosition, GameObject spellEffectPrefab)
    {
        // 防御性实例化：预制体为空时回退到程序化生成的默认效果
        // 保证策略在开发/测试阶段即使缺少美术资源也不会中断执行流程
        GameObject effect = spellEffectPrefab != null
            ? Instantiate(spellEffectPrefab, targetPosition, Quaternion.identity)
            : CreateDefaultEffect(targetPosition);

        // 尝试获取粒子系统组件，根据其实际播放时长精确控制销毁时机
        // 避免硬编码延迟导致的特效提前消失或残留过久
        ParticleSystem ps = effect.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
            // main.duration 是粒子系统主模块的循环周期时长
            // 配合 Stop Action = Destroy 可实现更精准的自毁，此处用 Destroy 兜底
            Destroy(effect, ps.main.duration);
        }
        else
        {
            // 非粒子系统特效（如 Mesh 动画、Shader 溶解）使用固定安全超时
            // 5秒足以覆盖大多数非粒子 AOE 表现的完整播放周期
            Destroy(effect, 5f);
        }
    }

    /// <summary>
    /// 程序化生成调试用 AOE 占位效果。
    /// 创建一个扁平半透明紫色球体作为范围指示器，移除 Collider 避免干扰物理检测，
    /// 使用 URP Lit 材质确保在 Universal Render Pipeline 下正确渲染透明效果。
    /// 仅在 spellEffectPrefab 未配置时调用，生产环境中应始终提供正式预制体。
    /// </summary>
    /// <param name="position">AOE 中心点世界坐标</param>
    /// <returns>生成的临时调试 GameObject，调用方负责其生命周期管理</returns>
    private static GameObject CreateDefaultEffect(Vector3 position)
    {
        // 创建基础球体图元作为 AOE 范围可视化载体
        GameObject effect = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        
        // Y轴偏移 0.5 使球体底部贴合地面，而非中心点对齐地面
        // 配合下方缩放形成贴地圆盘状范围指示
        effect.transform.position = position + Vector3.up * 0.5f;
        
        // 压扁为扁平圆盘形态：XZ 方向扩展至 3 单位直径，Y 方向压缩至 0.1 厚度
        // 直观表达 AOE 的水平覆盖范围与垂直影响高度
        effect.transform.localScale = new Vector3(3f, 0.1f, 3f);
        
        // 移除 CreatePrimitive 自动添加的 MeshCollider
        // 防止调试占位体被射线检测/物理碰撞误识别为有效目标
        Object.Destroy(effect.GetComponent<Collider>());

        // 创建 URP Lit 材质并设置半透明紫色
        // Alpha=0.6 提供足够的可见度同时不遮挡场景内容
        // Shader.Find 在构建时可能被剥离，生产环境应改用序列化材质引用
        var renderer = effect.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"))
        {
            color = new Color(0.3f, 0.1f, 0.8f, 0.6f)
        };

        return effect;
    }
}
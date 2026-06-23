using System;
using UnityEngine;

/// <summary>
/// 法术实体（投射物/AOE区域/持续效果）的自治生命周期组件。
/// 与武器行为类完全解耦：不持有伤害数值、不引用发射者、不参与攻击策略决策。
/// 仅负责两件事：超时自毁 + 碰撞响应，确保法术实体不会永久残留在场景中。
/// ⚠️ 当前仅为原型实现，生产环境需补充伤害传递、归属判定及对象池集成。
/// </summary>
public class SpellBehavior : MonoBehaviour
{
    /// <summary>
    /// 法术实体的最大存活时间（秒），从 Start 开始计时。
    /// 用于兜底清理未命中任何目标的投射物或持续时间固定的 AOE 区域。
    /// ⚠️ 使用 Destroy(gameObject, delay) 而非协程/定时器，
    /// 优势是零 GC 分配且由 Unity 原生调度；劣势是延迟期间对象仍参与物理/渲染更新。
    /// </summary>
    public float destructionTime = 3f;

    /// <summary>
    /// 实体激活时启动超时自毁计时器。
    /// 选择 Start 而非 Awake 是为了确保所有初始化完成后才开始计时，
    /// 避免在对象池复用场景中因 Awake 过早触发导致计时异常。
    /// </summary>
    private void Start()
    {
        // Unity 原生延迟销毁，内部由引擎定时器驱动，无协程开销
        // 若对象在 delay 结束前被手动 Destroy，此调用自动失效，不会重复销毁
        Destroy(gameObject, destructionTime);
    }

    /// <summary>
    /// 物理碰撞触发时的即时响应：记录命中信息并立即销毁自身。
    /// ⚠️ 关键缺陷清单：
    ///   1. 仅打印日志，未对 collision.gameObject 造成任何伤害
    ///   2. 未区分有效目标（敌人）与无效碰撞体（地面/墙壁/友军）
    ///   3. 未传递发射者归属，无法支持击杀统计/经验分配
    ///   4. Destroy 后立即退出，但同帧内其他 OnCollisionEnter 可能仍被触发
    ///      （Unity 物理回调顺序不确定），需在销毁前标记 _isConsumed 防重入
    /// </summary>
    /// <param name="collision">Unity 物理引擎提供的碰撞信息，包含接触点、相对速度等</param>
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Spell hit: " + collision.gameObject.name);

        // 立即销毁，覆盖 Start 中设置的延迟销毁
        // Unity 保证同一对象多次 Destroy 调用安全，不会产生异常
        Destroy(gameObject);
    }
}
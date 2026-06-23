using System;
using UnityEngine;

/// <summary>
/// 箭矢投射物的自治生命周期与碰撞响应组件。
/// 作为 BowBehavior.Instantiate() 的终端产物，独立于武器系统运行。
/// ⚠️ 与 SpellBehavior 结构重复度 >90%，强烈建议合并为统一的 ProjectileBehavior，
/// 通过配置或策略区分"物理穿透/反弹"与"法术触发/持续"等差异化行为。
/// </summary>
public class ArrowBehavior : MonoBehaviour
{
    /// <summary>
    /// 箭矢最大飞行时间（秒），超时未命中则自动销毁。
    /// 5f 对大多数场景偏长，远距离未命中的箭矢会长时间占用物理/渲染资源。
    /// ⚠️ 应由 BowBehavior 或 IProjectile.Initialize() 运行时注入，
    /// 而非预制体硬编码，以支持不同弓型/蓄力等级对应不同射程。
    /// </summary>
    public float destructionTime = 5f;

    /// <summary>
    /// 激活时启动超时自毁计时器。
    /// 兜底机制：确保射向天空/空旷区域的箭矢不会永久残留。
    /// </summary>
    private void Start()
    {
        Destroy(gameObject, destructionTime);
    }

    /// <summary>
    /// 物理碰撞时的即时响应。
    /// ⚠️ 与 SpellBehavior 相同的缺陷清单 + 箭矢特有遗漏：
    ///   1. 无伤害传递（damage 从未从 BowBehavior 流入）
    ///   2. 无归属判定（击杀/经验无法追溯到射手）
    ///   3. 无防重入守卫（同帧多碰撞体触发重复回调）
    ///   4. 无目标过滤（地面/墙壁/友军均触发相同逻辑）
    ///   5. ❗ 箭矢特有：无物理反馈（嵌入表面/弹跳/断裂动画）
    ///      直接 Destroy 导致箭矢"穿过"目标后消失，视觉穿帮
    ///   6. ❗ 箭矢特有：无 Rigidbody 状态切换
    ///      命中后应设为 kinematic 或冻结约束，否则嵌入目标的箭矢
    ///      仍受重力/碰撞影响，产生抖动或穿透
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Arrow hit: " + collision.gameObject.name);
        Destroy(gameObject);
    }
}
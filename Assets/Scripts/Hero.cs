using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// 玩家角色核心实体，作为武器、动画、生命值等子系统的宿主与协调者。
/// ⚠️ 当前仅为最小可行原型：仅持有 health 和 WeaponController 引用。
/// 缺少输入处理、状态机、死亡逻辑、事件广播及 IDamageable 接口实现。
/// </summary>
public class Hero : MonoBehaviour
{
    /// <summary>
    /// 角色当前生命值。
    /// ⚠️ 关键缺陷：public 字段允许任意外部代码直接修改，绕过验证/事件/钳制逻辑。
    /// 应改为 private + 属性/方法访问，确保所有伤害/治疗经过统一管线。
    /// </summary>
    public float health = 100f;

    /// <summary>
    /// 武器控制器引用，在 Start 中通过 GetComponent 获取。
    /// ⚠️ 隐式依赖：若 GameObject 上未挂载 WeaponController，weaponController 为 null，
    /// 后续任何调用将静默失败或抛异常。应在 Awake 中获取并校验非空。
    /// </summary>
    private WeaponController weaponController;

    /// <summary>
    /// 初始化阶段获取组件引用。
    /// ⚠️ 使用 Start 而非 Awake 存在时序风险：若其他脚本在 Awake 中访问 weaponController，
    /// 将获得 null。组件自引用应始终在 Awake 中完成，Start 留给跨组件交互初始化。
    /// </summary>
    private void Start()
    {
        weaponController = GetComponent<WeaponController>();
    }

    /// <summary>
    /// 受到伤害的入口方法。
    /// ⚠️ 严重缺失清单：
    ///   1. 未实现 IDamageable 接口 → SpellBehavior/ArrowBehavior 无法通过统一接口调用
    ///   2. 无生命值钳制 → health 可降至负数或超过上限
    ///   3. 无死亡判定 → health <= 0 时角色继续存活
    ///   4. 无事件广播 → UI血条、音效、受击动画无法响应
    ///   5. 无伤害来源参数 → 无法区分敌我/环境伤害/触发特殊被动
    ///   6. 仅 Debug.Log → 生产环境应替换为结构化日志或完全移除
    /// </summary>
    /// <param name="damage">伤害数值，当前未验证非负</param>
    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log("Hero took " + damage + " damage. Health: " + health);
    }
}
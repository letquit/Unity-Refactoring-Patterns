using System;
using System.Collections.Generic;
using UnityEngine;
// 显式别名避免 System.Object 与 UnityEngine.Object 的命名冲突
// Instantiate/Destroy 等 Unity API 必须使用 UnityEngine.Object 版本
using Object = UnityEngine.Object;

/// <summary>
/// 武器运行时实例化工厂，封装从配置到可交互实体的完整创建流程。
/// 非 MonoBehaviour 纯 C# 类，无 Unity 生命周期依赖，便于单元测试与跨系统复用。
/// 核心职责：实例化预制体 → 确保 IWeapon 组件存在 → 注入配置数据。
/// </summary>
public class WeaponFactory
{
    /// <summary>
    /// 武器类型到行为组件类型的静态映射表，作为预制体未预挂组件时的兜底机制。
    /// readonly 防止运行时意外修改；static 确保全局唯一且零实例开销。
    /// ⚠️ 新增武器类型时需同步更新此字典，否则该类型武器将无法自动装配行为组件。
    /// </summary>
    private static readonly Dictionary<WeaponType, Type> WeaponBehaviorMap = new()
    {
        { WeaponType.Sword, typeof(SwordBehavior) },
        { WeaponType.Bow,   typeof(BowBehavior) },
        { WeaponType.Staff, typeof(StaffBehavior) },
    };

    /// <summary>
    /// 根据配置创建完整的武器运行时实例。
    /// 返回 GameObject 而非 IWeapon，因为调用方通常需要操作 Transform、层级、激活状态等
    /// Unity 对象级能力；IWeapon 接口仅用于内部初始化，不对外暴露行为契约。
    /// </summary>
    /// <param name="config">武器配置数据资产，必须非空且包含有效预制体引用</param>
    /// <returns>已初始化完毕、可直接挂载到角色或场景中的武器 GameObject</returns>
    public GameObject CreateWeapon(WeaponConfig config)
    {
        // 前置条件校验：在创建流程最早期拦截非法输入
        // 比 NullReferenceException 提供更明确的错误定位与修复指引
        Preconditions.CheckNotNull(config, "WeaponConfig is null");
        Preconditions.CheckNotNull(config.prefab, $"WeaponConfig '{config?.weaponName}' has null prefab");

        // 第一步：从预制体克隆运行时实例
        // Instantiate 会递归复制所有子对象与组件，保留原始层级结构
        GameObject weaponInstance = Object.Instantiate(config.prefab);

        // 第二步：尝试从预制体上获取已有的 IWeapon 实现
        // GetComponent(typeof(IWeapon)) 支持接口查询，无需知道具体实现类
        // 这允许策划在预制体上直接预挂任意武器行为组件，工厂尊重其选择
        var weapon = weaponInstance.GetComponent(typeof(IWeapon)) as IWeapon;

        // 第三步：若预制体未预挂行为组件，则通过类型映射动态添加
        // 双重回退策略：预制体优先（美术/策划可控）→ 映射兜底（程序保障）
        // 避免强制要求预制体必须预挂组件，降低资源制作门槛
        if (weapon == null && WeaponBehaviorMap.TryGetValue(config.weaponType, out var behaviorType))
        {
            weapon = weaponInstance.AddComponent(behaviorType) as IWeapon;
        }

        // 第四步：注入配置数据，完成武器实例的初始化
        // ?. 安全调用：若前两步均未获得有效 IWeapon（映射缺失或 AddComponent 失败），
        // 不会抛出异常，但返回的 GameObject 将处于未初始化状态——需在文档中明确此契约
        weapon?.Initialize(config);

        return weaponInstance;
    }
}
using UnityEngine;

/// <summary>
/// 武器输入状态契约，定义鼠标交互生命周期中三个标准阶段的统一接口。
/// 所有方法均通过参数接收上下文（控制器与玩家变换），状态对象自身不持有外部引用，
/// 避免循环依赖，同时使状态实例具备跨控制器复用的潜力。
/// </summary>
public interface IWeaponState
{
    /// <summary>
    /// 鼠标左键按下时的即时响应入口。
    /// 非指向性状态在此直接触发攻击；指向性状态仅激活瞄准标记进入预备阶段。
    /// </summary>
    void OnMouseDown(WeaponController controller, Transform playerTransform);

    /// <summary>
    /// 鼠标左键抬起时的确认响应入口。
    /// 指向性状态在此提交瞄准位置并执行攻击；非指向性状态无操作。
    /// </summary>
    void OnMouseUp(WeaponController controller, Transform playerTransform);

    /// <summary>
    /// 每帧持续调用的更新入口，用于处理需要连续采样的行为（如瞄准跟随）。
    /// 非指向性状态为空实现，编译器内联后零运行时开销。
    /// </summary>
    void OnUpdate(WeaponController controller, Transform playerTransform);
}

/// <summary>
/// 非指向性武器状态：按下即释放，无瞄准过程。
/// 适用于近战挥砍、瞬发法术等即时生效的攻击类型。
/// 空方法体是状态模式的必要组成部分，用多态分发替代运行时类型检查，
/// "什么都不做"本身就是一种明确且合法的行为语义，而非代码遗漏。
/// </summary>
public class NonTargetedState : IWeaponState
{
    public void OnMouseDown(WeaponController controller, Transform playerTransform)
    {
        // 按下瞬间立即执行武器使用，传入玩家自身变换表示无方向性攻击
        controller.Use(playerTransform);
    }

    public void OnMouseUp(WeaponController controller, Transform playerTransform)
    {
        // 非指向性武器不响应抬起事件，空方法体表达明确的"无行为"语义
    }

    public void OnUpdate(WeaponController controller, Transform playerTransform)
    {
        // 非指向性武器无需每帧更新，避免不必要的物理查询或计算开销
    }
}

/// <summary>
/// 指向性武器状态：按下激活瞄准标记 → 拖拽调整落点 → 抬起确认攻击。
/// 将瞄准 UI 的生命周期与输入语义绑定在同一状态对象内，
/// 确保标记的显示/隐藏与攻击的蓄力/释放始终同步，杜绝视觉与逻辑脱节。
/// </summary>
public class TargetedState : IWeaponState
{
    /// <summary>
    /// 瞄准标记的运行时实例，随状态对象存活。
    /// 构造时创建但默认隐藏，仅在鼠标按下后激活，抬起后隐藏并提交位置。
    /// </summary>
    private GameObject targetMarker;

    /// <summary>
    /// 通过构造函数注入标记预制体，状态类不直接引用 Resources 或 Addressables。
    /// 资源依赖由 WeaponController 在创建状态时提供，保持状态类的纯逻辑特性。
    /// </summary>
    public TargetedState(GameObject markerPrefab)
    {
        targetMarker = Object.Instantiate(markerPrefab);
        targetMarker.SetActive(false);
    }

    public void OnMouseDown(WeaponController controller, Transform playerTransform)
    {
        // 按下时激活瞄准标记，进入瞄准预备阶段
        // 此时不触发攻击，仅建立视觉反馈让玩家确认已进入瞄准模式
        targetMarker.SetActive(true);
    }

    public void OnMouseUp(WeaponController controller, Transform playerTransform)
    {
        // 抬起时先隐藏标记，再以标记当前位置作为攻击目标提交
        // 顺序关键：先隐藏再 Use，避免攻击特效与瞄准标记重叠产生视觉瑕疵
        targetMarker.SetActive(false);
        controller.Use(targetMarker.transform);
    }

    public void OnUpdate(WeaponController controller, Transform playerTransform)
    {
        // 仅在瞄准标记激活期间执行射线检测
        // 未按下鼠标时完全跳过物理查询，避免每帧无效的 Raycast 性能损耗
        if (targetMarker.activeSelf)
        {
            UpdateTargetMarker();
        }
    }

    /// <summary>
    /// 从主摄像机向鼠标屏幕位置发射射线，命中 Ground 层时将标记对齐到交点。
    /// LayerMask 限制检测范围，防止标记吸附到角色、敌人等非地形物体上。
    /// 标记朝向固定为 Z 轴朝前、Y 轴朝上，确保贴花/指示器始终正对地面法线。
    /// </summary>
    private void UpdateTargetMarker()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Ground")))
        {
            targetMarker.transform.position = hit.point;
            targetMarker.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
        }
    }
}
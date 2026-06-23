using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 武器系统控制器，负责协调武器生命周期、输入响应、状态切换与动画播放。
/// 采用状态模式处理瞄准/非瞄准行为差异，策略模式封装攻击类型，
/// 工厂模式解耦武器实例化过程，自身仅承担编排职责。
/// </summary>
public class WeaponController : MonoBehaviour
{
    /// <summary>
    /// 当前已装备武器的 GameObject 引用，用于生命周期管理（销毁旧武器）。
    /// </summary>
    private GameObject currentWeapon;

    /// <summary>
    /// 武器挂载点，通常位于角色骨骼的右手节点上。
    /// 新装备的武器会自动对齐到此变换的本地坐标系原点。
    /// </summary>
    public Transform mountPoint;

    /// <summary>
    /// 瞄准标记预制体，仅在 TargetedState 状态下实例化使用。
    /// 作为状态对象的构造依赖注入，避免状态内部硬编码资源路径。
    /// </summary>
    public GameObject targetMarkerPrefab;

    /// <summary>
    /// 当前武器接口的运行时引用，从已装备武器对象上动态获取。
    /// 通过接口调用实现攻击行为的完全多态，控制器无需知晓具体武器类型。
    /// </summary>
    private IWeapon weapon;

    /// <summary>
    /// 当前输入处理状态，决定鼠标按下/抬起/持续按住时的行为语义。
    /// 初始化为 NonTargetedState，装备武器时根据攻击策略动态切换。
    /// </summary>
    private IWeaponState currentState = new NonTargetedState();

    /// <summary>
    /// 角色动画控制器引用，用于将武器攻击动作映射到对应的动画状态。
    /// </summary>
    private HeroAnimationController heroAnimationController;

    /// <summary>
    /// 武器工厂实例，封装武器 prefab 实例化与初始化逻辑。
    /// 将创建细节从控制器中完全剥离，支持未来扩展为对象池或异步加载。
    /// </summary>
    private WeaponFactory factory = new();

    private void Start()
    {
        // 从自身组件获取动画控制器，建立武器行为与角色表现的关联
        heroAnimationController = GetComponent<HeroAnimationController>();
    }

    private void Update()
    {
        // UI 交互优先：当指针悬停在 UGUI 元素上时屏蔽武器输入
        // 防止点击按钮时误触发攻击，是 EventSystem 集成的标准实践
        if (EventSystem.current.IsPointerOverGameObject()) return;

        // 将原始输入事件委托给当前状态对象处理
        // 状态模式使同一输入在不同状态下产生完全不同的行为语义
        if (Input.GetMouseButtonDown(0))
        {
            currentState.OnMouseDown(this, transform);
        }

        if (Input.GetMouseButtonUp(0))
        {
            currentState.OnMouseUp(this, transform);
        }

        // 每帧持续更新，用于处理蓄力、瞄准跟随等连续性行为
        currentState.OnUpdate(this, transform);
    }

    /// <summary>
    /// 执行武器使用动作，由当前状态对象在适当时机调用。
    /// 同时触发武器逻辑与角色动画，保证 gameplay 与表现层的同步。
    /// </summary>
    /// <param name="target">攻击目标变换，非指向性武器可传入 null</param>
    public void Use(Transform target)
    {
        // 未装备武器时静默忽略，避免空引用异常
        if (weapon == null) return;

        // 通过接口多态调用具体武器的使用逻辑
        weapon.Use(target);

        // 安全调用动画播放，使用 AnimationHash 避免字符串匹配的运行时开销
        heroAnimationController?.PlayAnimation(weapon.AnimationHash);
    }

    /// <summary>
    /// 装备指定配置的武器，完成旧武器销毁、状态切换、新武器创建与挂载的完整流程。
    /// 根据攻击策略类型自动选择匹配的输入状态，实现策略与状态的联动。
    /// </summary>
    /// <param name="config">武器配置数据，包含 prefab、攻击策略及动画信息</param>
    public void EquipWeapon(WeaponConfig config)
    {
        // 销毁旧武器实例，确保场景中同时只存在一把已装备武器
        if (currentWeapon != null)
        {
            Destroy(currentWeapon);
        }

        // 策略-状态联动：AoE 攻击需要瞄准标记，因此切换到 TargetedState
        // 其他攻击类型使用默认的 NonTargetedState（即时释放）
        // 此处 instanceof 检查是策略模式与状态模式之间的桥接点
        currentState = config.attackStrategy is AoEStrategy
            ? new TargetedState(targetMarkerPrefab)
            : new NonTargetedState();

        // 通过工厂创建武器实例，控制器不参与具体的实例化细节
        currentWeapon = factory.CreateWeapon(config);

        // 从新武器对象上提取 IWeapon 接口引用
        // 使用 GetComponent(typeof(IWeapon)) 兼容接口类型的组件查找
        weapon = currentWeapon.GetComponent(typeof(IWeapon)) as IWeapon;

        // 将新武器挂载到指定节点并重置本地变换
        // 确保武器相对于角色手部的位置和朝向始终一致
        currentWeapon.transform.SetParent(mountPoint);
        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;
    }
}
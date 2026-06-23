using System;
using UnityEngine;

/// <summary>
/// 英雄角色的程序化动画控制器。
/// 绕过 Animator State Machine 的过渡连线，通过代码驱动 CrossFade 实现确定性动画播放。
/// 核心机制：启动动画时创建一次性倒计时器，时长 = 动画片段长度 - 混合时间，
/// 计时结束时自动平滑过渡回战斗待机状态，确保每次攻击/技能的动画节奏完全可控。
/// </summary>
public class HeroAnimationController : MonoBehaviour
{
    /// <summary>
    /// 角色动画器引用，在 Start 中通过 GetComponentInChildren 获取。
    /// 使用 Children 搜索是因为 Animator 通常挂载在模型子对象上，
    /// 而本组件挂载在角色根节点，两者层级分离是标准实践。
    /// </summary>
    private Animator animator;

    /// <summary>
    /// 战斗待机动画的状态哈希值，作为所有程序化动画播放完毕后的默认回归目标。
    /// 在字段初始化阶段计算而非运行时重复调用 StringToHash，避免每帧字符串比较开销。
    /// ⚠️ 硬编码动画名称意味着重命名动画时需同步修改此处，
    /// 生产环境建议改为 [SerializeField] 由 Inspector 配置或使用常量类集中管理。
    /// </summary>
    private int idleAnimationHash = Animator.StringToHash("Idle_Battle_SwordAndShield");

    /// <summary>
    /// 当前正在运行的动画倒计时器实例。
    /// 每次调用 PlayAnimation 都会创建新实例并覆盖旧引用，
    /// 旧计时器因失去引用且无外部持有将被 GC 回收，天然支持"新动画打断旧动画"语义。
    /// </summary>
    private CountdownTimer timer;

    /// <summary>
    /// CrossFade 混合过渡时间（秒）。
    /// 决定动画切换时的平滑程度：过短导致动作突变，过长导致响应迟滞。
    /// 0.2f 是大多数第三人称角色动作游戏的经验值，平衡了流畅性与操作手感。
    /// </summary>
    private float crossfadeTime = 0.2f;

    /// <summary>
    /// 初始化阶段获取 Animator 组件引用。
    /// </summary>
    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    /// <summary>
    /// 通过动画名称字符串触发程序化动画播放（便捷重载）。
    /// 内部转换为哈希后委托给核心方法，对外提供人类可读的调用接口。
    /// ⚠️ 每次调用都会执行 StringToHash，高频调用场景应缓存哈希值。
    /// </summary>
    /// <param name="animationName">Animator Controller 中定义的动画状态名称</param>
    public void PlayAnimation(string animationName)
    {
        PlayAnimation(Animator.StringToHash(animationName));
    }

    /// <summary>
    /// 通过状态哈希触发程序化动画播放的核心方法。
    /// 执行流程：
    ///   1. 查询目标动画片段的实际时长
    ///   2. 创建倒计时器，持续时间 = 片段时长 - 混合时间
    ///      （预留混合时间确保动画播完主体动作后再开始过渡，避免尾部被截断）
    ///   3. 绑定计时器事件：开始时 CrossFade 到目标动画，结束时 CrossFade 回待机
    ///   4. 启动计时器
    /// </summary>
    /// <param name="animationHash">目标动画状态的哈希值</param>
    public void PlayAnimation(int animationHash)
    {
        // 计算有效播放时长：总时长减去混合时间，保证动画主体完整播放
        // 若 GetAnimationClipLength 返回 0（未找到片段），计时器立即触发 OnTimerStop，
        // 直接回归待机状态，不会产生异常或卡死
        timer = new CountdownTimer(GetAnimationClipLength(animationHash) - crossfadeTime);

        // 计时器启动瞬间：立即开始向目标动画的平滑过渡
        timer.OnTimerStart += () => animator.CrossFade(animationHash, crossfadeTime);

        // 计时器结束瞬间：自动回归战斗待机状态
        // 这构成了一个完整的"触发→播放→复位"闭环，无需外部手动管理回归时机
        timer.OnTimerStop += () => animator.CrossFade(idleAnimationHash, crossfadeTime);

        timer.Start();
    }

    /// <summary>
    /// 根据状态哈希查找对应动画片段的时长。
    /// 遍历 RuntimeAnimatorController 中的所有剪辑，通过名称哈希匹配目标片段。
    /// 使用 Preconditions 进行防御性校验，确保 Animator 及其控制器已正确配置，
    /// 在开发阶段快速暴露配置遗漏而非运行时静默失败。
    /// </summary>
    /// <param name="animationHash">目标动画状态的哈希值</param>
    /// <returns>匹配到的动画片段时长；未找到时返回 0f</returns>
    private float GetAnimationClipLength(int animationHash)
    {
        // 前置条件校验：确保 animator 和 controller 非空
        // Preconditions 是项目自定义工具类，等价于 if(x==null) throw new ArgumentNullException
        Preconditions.CheckNotNull(animator, "animator");
        Preconditions.CheckNotNull(animator.runtimeAnimatorController, "animator.runtimeAnimatorController");

        // 线性搜索所有动画剪辑，通过名称哈希比对定位目标片段
        // ⚠️ O(n) 复杂度，对于大型项目（数百个剪辑）应考虑构建 Dictionary<int, float> 缓存
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (Animator.StringToHash(clip.name) == animationHash)
            {
                return clip.length;
            }
        }

        // 未找到匹配片段时返回 0，调用方需处理此边界情况
        return 0f;
    }
}
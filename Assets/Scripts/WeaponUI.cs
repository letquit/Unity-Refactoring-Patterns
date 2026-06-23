using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 武器选择界面控制器，负责根据配置数据动态生成武器按钮并绑定装备逻辑。
/// 作为表现层组件，将 UI 交互委托给 WeaponController 处理，实现显示与业务逻辑的分离。
/// </summary>
public class WeaponUI : MonoBehaviour
{
    /// <summary>
    /// 武器控制器引用，用于响应按钮点击时执行装备操作。
    /// 支持外部注入；若未赋值则在运行时自动从场景中查找。
    /// </summary>
    public WeaponController weaponController;

    /// <summary>
    /// 按钮实例化后的父级容器，通常对应一个带有 LayoutGroup 的 RectTransform。
    /// </summary>
    public Transform buttonContainer;

    /// <summary>
    /// 武器按钮预制体模板，包含 Button 组件及子级 TextMeshProUGUI 文本标签。
    /// </summary>
    public Button buttonPrefab;

    /// <summary>
    /// 当前界面需要展示的武器配置列表，驱动按钮的动态生成。
    /// </summary>
    public List<WeaponConfig> weaponConfigs;

    private void Start()
    {
        // 当未在 Inspector 中手动指定控制器时，回退到场景全局查找
        if (weaponController == null)
            weaponController = FindAnyObjectByType<WeaponController>();

        // 遍历所有武器配置，为每个配置创建对应的交互按钮
        foreach (var config in weaponConfigs)
        {
            CreateWeaponButton(config);
        }
    }

    /// <summary>
    /// 根据单个武器配置实例化按钮、设置显示文本并注册点击回调。
    /// 使用闭包捕获当前迭代的 config 引用，确保每个按钮绑定正确的装备目标。
    /// </summary>
    /// <param name="config">要展示的武器配置数据</param>
    private void CreateWeaponButton(WeaponConfig config)
    {
        // 在指定容器下实例化按钮预制体，自动继承容器的布局规则
        Button button = Instantiate(buttonPrefab, buttonContainer);

        // 获取按钮子级文本组件并设置为武器名称
        button.GetComponentInChildren<TextMeshProUGUI>().text = config.weaponName;

        // 注册点击事件，将装备请求转发至武器控制器
        // 闭包在此处安全捕获 config，因为 foreach 循环变量在每次迭代中独立
        button.onClick.AddListener(() => weaponController.EquipWeapon(config));
    }
}
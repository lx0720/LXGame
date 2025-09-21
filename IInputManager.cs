using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// 输入管理器接。    
    /// </summary>
    internal interface IInputManager
    {
        /// <summary>
        /// 输入是否启用
        /// </summary>
        bool InputEnabled { get; set; }
        
        /// <summary>
        /// 是否允许重复绑定
        /// </summary>
        bool AllowDuplicateBindings { get; set; }
        
        /// <summary>
        /// 输入灵敏。        /// </summary>
        float InputSensitivity { get; set; }
        
        /// <summary>
        /// 死区阈。        /// </summary>
        float DeadZone { get; set; }
        
        /// <summary>
        /// 所有输入绑。        /// </summary>
        IReadOnlyList<InputBinding> AllBindings { get; }
        
        /// <summary>
        /// 输入事件
        /// </summary>
        event EventHandler<InputEventArgs> InputEvent;
        
        /// <summary>
        /// 配置变更事件
        /// </summary>
        event EventHandler<InputConfigChangedEventArgs> ConfigChanged;

        /// <summary>
        /// 初始化输入管理器
        /// </summary>
        void Initialize();
        
        // /// <summary>
        // /// 关闭输入管理。        // /// </summary>
        // void Shutdown();
        
        /// <summary>
        /// 更新输入检。        /// </summary>
        void Update();

        /// <summary>
        /// 添加输入绑定
        /// </summary>
        /// <param name="binding">输入绑定</param>
        /// <returns>是否添加成功</returns>
        bool AddBinding(InputBinding binding);
        
        /// <summary>
        /// 移除输入绑定
        /// </summary>
        /// <param name="bindingId">绑定ID</param>
        /// <returns>是否移除成功</returns>
        bool RemoveBinding(string bindingId);
        
        /// <summary>
        /// 移除指定动作的所有绑。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>移除的绑定数。/returns>
        int RemoveBindings(InputAction action);
        
        /// <summary>
        /// 修改输入绑定
        /// </summary>
        /// <param name="bindingId">绑定ID</param>
        /// <param name="newBinding">新的绑定信息</param>
        /// <returns>是否修改成功</returns>
        bool ModifyBinding(string bindingId, InputBinding newBinding);
        
        /// <summary>
        /// 获取输入绑定
        /// </summary>
        /// <param name="bindingId">绑定ID</param>
        /// <returns>输入绑定，未找到返回null</returns>
        InputBinding GetBinding(string bindingId);
        
        /// <summary>
        /// 获取指定动作的所有绑。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>绑定列表</returns>
        List<InputBinding> GetBindings(InputAction action);
        
        /// <summary>
        /// 获取指定键位的所有绑定
        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>绑定列表</returns>
        List<InputBinding> GetBindings(KeyCode keyCode);
        
        /// <summary>
        /// 获取指定鼠标按键的所有绑定
        /// </summary>
        /// <param name="mouseButton">鼠标按键</param>
        /// <returns>绑定列表</returns>
        List<InputBinding> GetBindings(int mouseButton);

        /// <summary>
        /// 检查动作是否被触发
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否被触。/returns>
        bool IsActionTriggered(InputAction action);
        
        /// <summary>
        /// 检查动作是否正在按。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否正在按住</returns>
        bool IsActionHeld(InputAction action);
        
        /// <summary>
        /// 检查动作是否被释放
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否被释。/returns>
        bool IsActionReleased(InputAction action);
        
        /// <summary>
        /// 获取轴输入。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>轴。/returns>
        float GetAxisValue(InputAction action);
        
        /// <summary>
        /// 获取原始轴输入。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>原始轴。/returns>
        float GetRawAxisValue(InputAction action);
        
        /// <summary>
        /// 获取向量输入值（如WASD移动。        /// </summary>
        /// <param name="horizontalAction">水平动作</param>
        /// <param name="verticalAction">垂直动作</param>
        /// <returns>向量。/returns>
        Vector2 GetVectorValue(InputAction horizontalAction, InputAction verticalAction);

        /// <summary>
        /// 开始键位重绑定
        /// </summary>
        /// <param name="action">要重绑定的动。/param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="onCancel">取消回调</param>
        void StartRebinding(InputAction action, Action<InputBinding> onComplete, Action onCancel = null);
        
        /// <summary>
        /// 取消键位重绑。        /// </summary>
        void CancelRebinding();
        
        /// <summary>
        /// 是否正在重绑。        /// </summary>
        bool IsRebinding { get; }
        
        /// <summary>
        /// 当前重绑定的动作
        /// </summary>
        InputAction? CurrentRebindingAction { get; }

        /// <summary>
        /// 保存输入配置
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否保存成功</returns>
        bool SaveConfig(string filePath = null);
        
        /// <summary>
        /// 加载输入配置
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否加载成功</returns>
        bool LoadConfig(string filePath = null);
        
        /// <summary>
        /// 重置为默认配。        /// </summary>
        void ResetToDefault();
        
        /// <summary>
        /// 导出配置为JSON
        /// </summary>
        /// <returns>JSON字符。/returns>
        string ExportConfigToJson();
        
        /// <summary>
        /// 从JSON导入配置
        /// </summary>
        /// <param name="json">JSON字符。/param>
        /// <returns>是否导入成功</returns>
        bool ImportConfigFromJson(string json);

        /// <summary>
        /// 启用输入动作。        /// </summary>
        /// <param name="category">动作分类</param>
        void EnableActionCategory(string category);
        
        /// <summary>
        /// 禁用输入动作。        /// </summary>
        /// <param name="category">动作分类</param>
        void DisableActionCategory(string category);
        
        /// <summary>
        /// 检查动作组是否启用
        /// </summary>
        /// <param name="category">动作分类</param>
        /// <returns>是否启用</returns>
        bool IsActionCategoryEnabled(string category);
        
        /// <summary>
        /// 获取所有启用的动作。        /// </summary>
        /// <returns>启用的动作组列表</returns>
        List<string> GetEnabledActionCategories();

        /// <summary>
        /// 设置输入过滤。        /// </summary>
        /// <param name="filter">过滤器函。/param>
        void SetInputFilter(Func<InputAction, bool> filter);
        
        /// <summary>
        /// 清除输入过滤。        /// </summary>
        void ClearInputFilter();
        
        /// <summary>
        /// 添加输入拦截。        /// </summary>
        /// <param name="interceptor">拦截器函。/param>
        void AddInputInterceptor(Func<InputEventArgs, bool> interceptor);
        
        /// <summary>
        /// 移除输入拦截。        /// </summary>
        /// <param name="interceptor">拦截器函。/param>
        void RemoveInputInterceptor(Func<InputEventArgs, bool> interceptor);
        
        /// <summary>
        /// 清除所有输入拦截器
        /// </summary>
        void ClearInputInterceptors();

        /// <summary>
        /// 获取输入统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        InputStatistics GetStatistics();
        
        /// <summary>
        /// 重置输入统计
        /// </summary>
        void ResetStatistics();
    }

    /// <summary>
    /// 输入统计信息
    /// </summary>
    [Serializable]
    public class InputStatistics
    {
        /// <summary>
        /// 总输入次。        /// </summary>
        public int TotalInputCount;
        
        /// <summary>
        /// 按键输入次数
        /// </summary>
        public int KeyInputCount;
        
        /// <summary>
        /// 鼠标输入次数
        /// </summary>
        public int MouseInputCount;
        
        /// <summary>
        /// 手柄输入次数
        /// </summary>
        public int GamepadInputCount;
        
        /// <summary>
        /// 轴输入次。        /// </summary>
        public int AxisInputCount;
        
        /// <summary>
        /// 最后输入时。        /// </summary>
        public float LastInputTime;
        
        /// <summary>
        /// 平均输入间隔
        /// </summary>
        public float AverageInputInterval;
        
        /// <summary>
        /// 最常用的输入动。        /// </summary>
        public InputAction MostUsedAction;
        
        /// <summary>
        /// 最常用动作的使用次。        /// </summary>
        public int MostUsedActionCount;

        /// <summary>
        /// 重置统计信息
        /// </summary>
        public void Reset()
        {
            TotalInputCount = 0;
            KeyInputCount = 0;
            MouseInputCount = 0;
            GamepadInputCount = 0;
            AxisInputCount = 0;
            LastInputTime = 0f;
            AverageInputInterval = 0f;
            MostUsedAction = InputAction.None;
            MostUsedActionCount = 0;
        }
    }
}

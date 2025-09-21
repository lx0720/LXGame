using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// 输入辅助工具。    /// </summary>
    public static class InputHelper
    {
        private static InputComponent s_InputComponent;
        
        /// <summary>
        /// 输入组件
        /// </summary>
        public static InputComponent InputComponent
        {
            get
            {
                if (s_InputComponent == null)
                {
                    s_InputComponent = UnityEngine.Object.FindObjectOfType<InputComponent>();
                }
                return s_InputComponent;
            }
        }
        
        /// <summary>
        /// 输入管理。        
        /// </summary>
        public static IInputManager InputManager
        {
            get
            {
                return InputComponent?.InputManager;
            }
        }
        
        /// <summary>
        /// 输入是否启用
        /// </summary>
        public static bool InputEnabled
        {
            get { return InputComponent?.InputEnabled ?? false; }
            set { if (InputComponent != null) InputComponent.InputEnabled = value; }
        }
        
        /// <summary>
        /// 是否正在重绑。        /// </summary>
        public static bool IsRebinding
        {
            get { return InputComponent?.IsRebinding ?? false; }
        }

        #region 动作检测
        /// <summary>
        /// 检查动作是否被触发（按下瞬间）
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否被触。/returns>
        public static bool IsActionTriggered(InputAction action)
        {
            return InputComponent?.IsActionTriggered(action) ?? false;
        }
        
        /// <summary>
        /// 检查动作是否正在按。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否正在按住</returns>
        public static bool IsActionHeld(InputAction action)
        {
            return InputComponent?.IsActionHeld(action) ?? false;
        }
        
        /// <summary>
        /// 检查动作是否被释放（松开瞬间。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否被释。/returns>
        public static bool IsActionReleased(InputAction action)
        {
            return InputComponent?.IsActionReleased(action) ?? false;
        }
        
        /// <summary>
        /// 获取轴输入。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>轴。/returns>
        public static float GetAxisValue(InputAction action)
        {
            return InputComponent?.GetAxisValue(action) ?? 0f;
        }
        
        /// <summary>
        /// 获取原始轴输入。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>原始轴。/returns>
        public static float GetRawAxisValue(InputAction action)
        {
            return InputComponent?.GetRawAxisValue(action) ?? 0f;
        }
        
        /// <summary>
        /// 获取向量输入。        /// </summary>
        /// <param name="horizontalAction">水平动作</param>
        /// <param name="verticalAction">垂直动作</param>
        /// <returns>向量。/returns>
        public static Vector2 GetVectorValue(InputAction horizontalAction, InputAction verticalAction)
        {
            return InputComponent?.GetVectorValue(horizontalAction, verticalAction) ?? Vector2.zero;
        }
        
        #endregion
        
        #region 常用输入检。       
        /// <summary>
        /// 获取移动输入向量
        /// </summary>
        /// <returns>移动向量</returns>
        public static Vector2 GetMoveVector()
        {
            return InputComponent?.GetMoveVector() ?? Vector2.zero;
        }
        
        /// <summary>
        /// 获取WASD移动输入向量
        /// </summary>
        /// <returns>移动向量</returns>
        public static Vector2 GetWASDVector()
        {
            return InputComponent?.GetWASDVector() ?? Vector2.zero;
        }
        
        /// <summary>
        /// 检查是否按下确认键
        /// </summary>
        /// <returns>是否按下确认。/returns>
        public static bool IsConfirmPressed()
        {
            return IsActionTriggered(InputAction.Confirm);
        }
        
        /// <summary>
        /// 检查是否按下取消键
        /// </summary>
        /// <returns>是否按下取消。/returns>
        public static bool IsCancelPressed()
        {
            return IsActionTriggered(InputAction.Cancel);
        }
        
        /// <summary>
        /// 检查是否按下攻击键
        /// </summary>
        /// <returns>是否按下攻击。/returns>
        public static bool IsAttackPressed()
        {
            return IsActionTriggered(InputAction.PrimaryAttack);
        }
        
        /// <summary>
        /// 检查是否按下跳跃键
        /// </summary>
        /// <returns>是否按下跳跃。/returns>
        public static bool IsJumpPressed()
        {
            return IsActionTriggered(InputAction.Jump);
        }
        
        /// <summary>
        /// 检查是否按住奔跑键
        /// </summary>
        /// <returns>是否按住奔跑。/returns>
        public static bool IsRunHeld()
        {
            return IsActionHeld(InputAction.Sprint);
        }
        
        /// <summary>
        /// 检查是否按下交互键
        /// </summary>
        /// <returns>是否按下交互。/returns>
        public static bool IsInteractPressed()
        {
            return IsActionTriggered(InputAction.Interact);
        }
        
        /// <summary>
        /// 检查是否按下菜单键
        /// </summary>
        /// <returns>是否按下菜单。/returns>
        public static bool IsMenuPressed()
        {
            return IsActionTriggered(InputAction.OpenMenu);
        }
        
        /// <summary>
        /// 检查是否按下背包键
        /// </summary>
        /// <returns>是否按下背包。/returns>
        public static bool IsInventoryPressed()
        {
            return IsActionTriggered(InputAction.OpenInventory);
        }
        
        /// <summary>
        /// 检查快捷键是否被按。        /// </summary>
        /// <param name="hotkeyNumber">快捷键编号（1-9。/param>
        /// <returns>是否被按。/returns>
        public static bool IsHotkeyPressed(int hotkeyNumber)
        {
            if (hotkeyNumber < 1 || hotkeyNumber > 9)
                return false;
                
            var action = (InputAction)Enum.Parse(typeof(InputAction), $"Hotkey{hotkeyNumber}");
            return IsActionTriggered(action);
        }
        
        #endregion
        
        #region 绑定管理
        
        /// <summary>
        /// 添加键盘绑定
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="keyCode">键位</param>
        /// <param name="modifiers">修饰键</param>
        /// <returns>是否添加成功</returns>
        public static bool AddKeyboardBinding(InputAction action, KeyCode keyCode, ModifierKeys modifiers = ModifierKeys.None)
        {
            var binding = InputBinding.CreateKeyboardBinding(
                action,
                keyCode,
                modifiers);
                
            return InputComponent?.AddBinding(binding) ?? false;
        }
        
        /// <summary>
        /// 添加鼠标绑定
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="mouseButton">鼠标按键</param>
        /// <returns>是否添加成功</returns>
        public static bool AddMouseBinding(InputAction action, int mouseButton)
        {
            var binding = InputBinding.CreateMouseButtonBinding(
                action,
                mouseButton);
                
            return InputComponent?.AddBinding(binding) ?? false;
        }
        
        /// <summary>
        /// 移除动作的所有绑定。
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>移除的绑定数量</returns>
        public static int RemoveAllBindings(InputAction action)
        {
            return InputManager?.RemoveBindings(action) ?? 0;
        }
        
        /// <summary>
        /// 获取动作的绑定显示文本。
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>绑定显示文本</returns>
        public static string GetActionBindingText(InputAction action)
        {
            var bindings = InputComponent?.GetBindings(action);
            if (bindings == null || bindings.Count == 0)
                return "未绑定";
                
            return string.Join(", ", bindings.Select(b => b.GetDisplayText()));
        }
        
        /// <summary>
        /// 获取动作的第一个绑定显示文。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>绑定显示文本</returns>
        public static string GetActionPrimaryBindingText(InputAction action)
        {
            var bindings = InputComponent?.GetBindings(action);
            if (bindings == null || bindings.Count == 0)
                return "未绑。;
                
            return bindings[0].GetDisplayText();
        }
        
        #endregion
        
        #region 重绑。       
        /// <summary>
        /// 开始重绑定动作
        /// </summary>
        /// <param name="action">要重绑定的动。/param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="onCancel">取消回调</param>
        public static void StartRebinding(InputAction action, Action<InputBinding> onComplete, Action onCancel = null)
        {
            InputComponent?.StartRebinding(action, onComplete, onCancel);
        }
        
        /// <summary>
        /// 取消重绑。        /// </summary>
        public static void CancelRebinding()
        {
            InputComponent?.CancelRebinding();
        }
        
        /// <summary>
        /// 重绑定动作的主要绑定
        /// </summary>
        /// <param name="action">要重绑定的动。/param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="onCancel">取消回调</param>
        public static void RebindPrimaryBinding(InputAction action, Action<bool> onComplete = null, Action onCancel = null)
        {
            // 移除现有的主要绑。            
            var existingBindings = InputComponent?.GetBindings(action);
            if (existingBindings != null && existingBindings.Count > 0)
            {
                InputComponent.RemoveBinding(existingBindings[0].id);
            }
            
            // 开始重绑定
            StartRebinding(action, (newBinding) =>
            {
                bool success = InputComponent?.AddBinding(newBinding) ?? false;
                onComplete?.Invoke(success);
            }, onCancel);
        }
        
        #endregion
        
        #region 配置管理
        
        /// <summary>
        /// 保存输入配置
        /// </summary>
        /// <returns>是否保存成功</returns>
        public static bool SaveConfig()
        {
            return InputComponent?.SaveConfig() ?? false;
        }
        
        /// <summary>
        /// 加载输入配置
        /// </summary>
        /// <returns>是否加载成功</returns>
        public static bool LoadConfig()
        {
            return InputComponent?.LoadConfig() ?? false;
        }
        
        /// <summary>
        /// 重置为默认配。        /// </summary>
        public static void ResetToDefault()
        {
            InputComponent?.ResetToDefault();
        }
        
        /// <summary>
        /// 导出配置为JSON
        /// </summary>
        /// <returns>JSON字符。/returns>
        public static string ExportConfigToJson()
        {
            return InputManager?.ExportConfigToJson() ?? string.Empty;
        }
        
        /// <summary>
        /// 从JSON导入配置
        /// </summary>
        /// <param name="json">JSON字符。/param>
        /// <returns>是否导入成功</returns>
        public static bool ImportConfigFromJson(string json)
        {
            return InputManager?.ImportConfigFromJson(json) ?? false;
        }
        
        #endregion
        
        #region 动作组管。       
        /// <summary>
        /// 启用输入动作。        /// </summary>
        /// <param name="category">动作分类</param>
        public static void EnableActionCategory(string category)
        {
            InputComponent?.EnableActionCategory(category);
        }
        
        /// <summary>
        /// 禁用输入动作分类。
        /// </summary>
        /// <param name="category">动作分类</param>
        public static void DisableActionCategory(string category)
        {
            InputComponent?.DisableActionCategory(category);
        }
        
        /// <summary>
        /// 检查动作组是否启用
        /// </summary>
        /// <param name="category">动作分类</param>
        /// <returns>是否启用</returns>
        public static bool IsActionCategoryEnabled(string category)
        {
            return InputComponent?.IsActionCategoryEnabled(category) ?? false;
        }
        
        /// <summary>
        /// 启用游戏输入
        /// </summary>
        public static void EnableGameplayInput()
        {
            EnableActionCategory("Movement");
            EnableActionCategory("Combat");
            EnableActionCategory("Interaction");
        }
        
        /// <summary>
        /// 禁用游戏输入
        /// </summary>
        public static void DisableGameplayInput()
        {
            DisableActionCategory("Movement");
            DisableActionCategory("Combat");
            DisableActionCategory("Interaction");
        }
        
        /// <summary>
        /// 启用UI输入
        /// </summary>
        public static void EnableUIInput()
        {
            EnableActionCategory("UI");
        }
        
        /// <summary>
        /// 禁用UI输入
        /// </summary>
        public static void DisableUIInput()
        {
            DisableActionCategory("UI");
        }
        
        #endregion
        
        #region 过滤器和拦截。       
        /// <summary>
        /// 设置输入过滤。        /// </summary>
        /// <param name="filter">过滤器函。/param>
        public static void SetInputFilter(Func<InputAction, bool> filter)
        {
            InputComponent?.SetInputFilter(filter);
        }
        
        /// <summary>
        /// 清除输入过滤。        /// </summary>
        public static void ClearInputFilter()
        {
            InputComponent?.ClearInputFilter();
        }
        
        /// <summary>
        /// 添加输入拦截。        /// </summary>
        /// <param name="interceptor">拦截器函。/param>
        public static void AddInputInterceptor(Func<InputEventArgs, bool> interceptor)
        {
            InputComponent?.AddInputInterceptor(interceptor);
        }
        
        /// <summary>
        /// 移除输入拦截。        /// </summary>
        /// <param name="interceptor">拦截器函。/param>
        public static void RemoveInputInterceptor(Func<InputEventArgs, bool> interceptor)
        {
            InputComponent?.RemoveInputInterceptor(interceptor);
        }
        
        /// <summary>
        /// 清除所有输入拦截器
        /// </summary>
        public static void ClearInputInterceptors()
        {
            InputComponent?.ClearInputInterceptors();
        }
        
        #endregion
        
        #region 统计信息
        
        /// <summary>
        /// 获取输入统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        public static InputStatistics GetStatistics()
        {
            return InputComponent?.GetStatistics();
        }
        
        /// <summary>
        /// 重置输入统计
        /// </summary>
        public static void ResetStatistics()
        {
            InputComponent?.ResetStatistics();
        }
        
        #endregion
        
        #region 实用工具
        
        /// <summary>
        /// 检查是否有任何输入
        /// </summary>
        /// <returns>是否有输。/returns>
        public static bool HasAnyInput()
        {
            return Input.anyKey || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2);
        }
        
        /// <summary>
        /// 获取当前按下的键。        /// </summary>
        /// <returns>按下的键位列。/returns>
        public static List<KeyCode> GetPressedKeys()
        {
            var pressedKeys = new List<KeyCode>();
            
            foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKey(keyCode))
                {
                    pressedKeys.Add(keyCode);
                }
            }
            
            return pressedKeys;
        }
        
        /// <summary>
        /// 获取当前按下的鼠标按。        /// </summary>
        /// <returns>按下的鼠标按键列。/returns>
        public static List<int> GetPressedMouseButtons()
        {
            var pressedButtons = new List<int>();
            
            for (int i = 0; i < 3; i++)
            {
                if (Input.GetMouseButton(i))
                {
                    pressedButtons.Add(i);
                }
            }
            
            return pressedButtons;
        }
        
        /// <summary>
        /// 检查修饰键是否按下
        /// </summary>
        /// <param name="modifiers">修饰。/param>
        /// <returns>是否按下</returns>
        public static bool IsModifierPressed(ModifierKeys modifiers)
        {
            bool result = true;
            
            if ((modifiers & ModifierKeys.Ctrl) != 0)
                result &= Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
                
            if ((modifiers & ModifierKeys.Alt) != 0)
                result &= Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
                
            if ((modifiers & ModifierKeys.Shift) != 0)
                result &= Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                
            return result;
        }
        
        /// <summary>
        /// 获取键位的显示名。        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>显示名称</returns>
        public static string GetKeyDisplayName(KeyCode keyCode)
        {
            switch (keyCode)
            {
                case KeyCode.LeftArrow: return "左箭。;
                case KeyCode.RightArrow: return "右箭。;
                case KeyCode.UpArrow: return "上箭。;
                case KeyCode.DownArrow: return "下箭。;
                case KeyCode.LeftControl: return "Left Ctrl";
                case KeyCode.RightControl: return "Right Ctrl";
                case KeyCode.LeftShift: return "Left Shift";
                case KeyCode.RightShift: return "Right Shift";
                case KeyCode.LeftAlt: return "Left Alt";
                case KeyCode.RightAlt: return "Right Alt";
                case KeyCode.Space: return "Space";
                case KeyCode.Return: return "Enter";
                case KeyCode.Escape: return "Esc";
                case KeyCode.Backspace: return "Backspace";
                case KeyCode.Tab: return "Tab";
                case KeyCode.CapsLock: return "Caps Lock";
                default: return keyCode.ToString();
            }
        }
        
        /// <summary>
        /// 获取鼠标按键的显示名。        /// </summary>
        /// <param name="mouseButton">鼠标按键</param>
        /// <returns>显示名称</returns>
        public static string GetMouseButtonDisplayName(int mouseButton)
        {
            switch (mouseButton)
            {
                case 0: return "左键";
                case 1: return "右键";
                case 2: return "中键";
                default: return $"鼠标{mouseButton}";
            }
        }
        
        #endregion
    }
}

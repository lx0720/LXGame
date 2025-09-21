using System;
using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// 修饰键枚举。
    /// </summary>
    [Flags]
    public enum ModifierKeys : byte
    {
        /// <summary>
        /// 无修饰键
        /// </summary>
        None = 0,
        
        /// <summary>
        /// Ctrl键。
        /// </summary>
        Ctrl = 1,
        
        /// <summary>
        /// Alt键。
        /// </summary>
        Alt = 2,
        
        /// <summary>
        /// Shift键。
        /// </summary>
        Shift = 4
    }
    /// <summary>
    /// 输入类型枚举
    /// </summary>
    public enum InputType : byte
    {
        /// <summary>
        /// 键盘按键
        /// </summary>
        Keyboard,
        
        /// <summary>
        /// 鼠标按键
        /// </summary>
        Mouse,
        
        /// <summary>
        /// 鼠标轴（移动、滚轮）
        /// </summary>
        MouseAxis,
        
        /// <summary>
        /// 手柄按键
        /// </summary>
        Gamepad,
        
        /// <summary>
        /// 手柄轴。
        /// </summary>
        GamepadAxis,
        
        /// <summary>
        /// 组合键。
        /// </summary>
        Combination
    }

    /// <summary>
    /// 输入状态枚举。
    /// </summary>
    public enum InputState : byte
    {
        /// <summary>
        /// 按下瞬间
        /// </summary>
        Down,
        
        /// <summary>
        /// 持续按住
        /// </summary>
        Hold,
        
        /// <summary>
        /// 释放瞬间
        /// </summary>
        Up,
        
        /// <summary>
        /// 轴值变化。
        /// </summary>
        Axis
    }

    /// <summary>
    /// 输入键位绑定数据
    /// </summary>
    [Serializable]
    public class InputBinding
    {
        [Header("基本信息")]
        /// <summary>
        /// 绑定ID
        /// </summary>
        public string id;
        
        /// <summary>
        /// 输入动作
        /// </summary>
        public InputAction inputAction;
        
        /// <summary>
        /// 输入类型
        /// </summary>
        public InputType inputType;
        
        /// <summary>
        /// 输入状态。
        /// </summary>
        public InputState inputState;
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool enabled = true;

        [Header("键盘输入")]
        /// <summary>
        /// 主键位。
        /// </summary>
        public KeyCode primaryKey = KeyCode.None;
        
        /// <summary>
        /// 备用键位
        /// </summary>
        public KeyCode secondaryKey = KeyCode.None;

        [Header("鼠标输入")]
        /// <summary>
        /// 鼠标按键（0=左键，1=右键，2=中键）。
        /// </summary>
        public int mouseButton = -1;
        
        /// <summary>
        /// 鼠标轴名称。
        /// </summary>
        public string mouseAxis = "";

        [Header("手柄输入")]
        /// <summary>
        /// 手柄按键名称
        /// </summary>
        public string gamepadButton = "";
        
        /// <summary>
        /// 手柄轴名称。
        /// </summary>
        public string gamepadAxis = "";

        [Header("组合键")]
        /// <summary>
        /// 修饰键（Ctrl、Alt、Shift等）
        /// </summary>
        public KeyCode[] modifierKeys = new KeyCode[0];

        [Header("轴设置")]
        /// <summary>
        /// 轴灵敏度
        /// </summary>
        [Range(0.1f, 10f)]
        public float sensitivity = 1f;
        
        /// <summary>
        /// 死区大小
        /// </summary>
        [Range(0f, 1f)]
        public float deadZone = 0.1f;
        
        /// <summary>
        /// 是否反转轴。
        /// </summary>
        public bool invertAxis = false;

        [Header("其他设置")]
        /// <summary>
        /// 描述信息
        /// </summary>
        public string description = "";
        
        /// <summary>
        /// 优先级（数值越大优先级越高）。
        /// </summary>
        public int priority = 0;

        /// <summary>
        /// 构造函数。
        /// </summary>
        public InputBinding()
        {
            id = Guid.NewGuid().ToString();
        }

        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="inputAction">输入动作</param>
        /// <param name="inputType">输入类型</param>
        /// <param name="inputState">输入状态</param>
        public InputBinding(InputAction inputAction, InputType inputType, InputState inputState)
        {
            id = Guid.NewGuid().ToString();
            this.inputAction = inputAction;
            this.inputType = inputType;
            this.inputState = inputState;
        }

        /// <summary>
        /// 创建键盘绑定
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="key">按键</param>
        /// <param name="state">输入状态</param>
        /// <returns>输入绑定</returns>
        public static InputBinding CreateKeyBinding(InputAction action, KeyCode key, InputState state = InputState.Down)
        {
            var binding = new InputBinding(action, InputType.Keyboard, state)
            {
                primaryKey = key
            };
            return binding;
        }

        /// <summary>
        /// 创建键盘绑定（带修饰键）
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="key">按键</param>
        /// <param name="modifiers">修饰键</param>
        /// <param name="state">输入状态</param>
        /// <returns>输入绑定</returns>
        public static InputBinding CreateKeyboardBinding(InputAction action, KeyCode key, ModifierKeys modifiers = ModifierKeys.None, InputState state = InputState.Down)
        {
            var binding = new InputBinding(action, InputType.Keyboard, state)
            {
                primaryKey = key,
                modifierKeys = ConvertModifierKeysToKeyCodeArray(modifiers)
            };
            return binding;
        }

        /// <summary>
        /// 将ModifierKeys枚举转换为KeyCode数组
        /// </summary>
        /// <param name="modifiers">修饰键枚举</param>
        /// <returns>KeyCode数组</returns>
        private static KeyCode[] ConvertModifierKeysToKeyCodeArray(ModifierKeys modifiers)
        {
            var keys = new System.Collections.Generic.List<KeyCode>();
            
            if ((modifiers & ModifierKeys.Ctrl) != 0)
                keys.Add(KeyCode.LeftControl);
            if ((modifiers & ModifierKeys.Alt) != 0)
                keys.Add(KeyCode.LeftAlt);
            if ((modifiers & ModifierKeys.Shift) != 0)
                keys.Add(KeyCode.LeftShift);
                
            return keys.ToArray();
        }

        /// <summary>
        /// 创建鼠标按键绑定
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="mouseButton">鼠标按键</param>
        /// <param name="state">输入状态</param>
        /// <returns>输入绑定</returns>
        public static InputBinding CreateMouseButtonBinding(InputAction action, int mouseButton, InputState state = InputState.Down)
        {
            var binding = new InputBinding(action, InputType.Mouse, state)
            {
                mouseButton = mouseButton
            };
            return binding;
        }

        /// <summary>
        /// 创建鼠标轴绑定。
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="axisName">轴名称</param>
        /// <param name="sensitivity">灵敏度</param>
        /// <returns>输入绑定</returns>
        public static InputBinding CreateMouseAxisBinding(InputAction action, string axisName, float sensitivity = 1f)
        {
            var binding = new InputBinding(action, InputType.MouseAxis, InputState.Axis)
            {
                mouseAxis = axisName,
                sensitivity = sensitivity
            };
            return binding;
        }

        /// <summary>
        /// 创建组合键绑定。
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="mainKey">主键</param>
        /// <param name="modifiers">修饰键</param>
        /// <param name="state">输入状态</param>
        /// <returns>输入绑定</returns>
        public static InputBinding CreateCombinationBinding(InputAction action, KeyCode mainKey, KeyCode[] modifiers, InputState state = InputState.Down)
        {
            var binding = new InputBinding(action, InputType.Combination, state)
            {
                primaryKey = mainKey,
                modifierKeys = modifiers ?? new KeyCode[0]
            };
            return binding;
        }

        /// <summary>
        /// 检查绑定是否有效。
        /// </summary>
        /// <returns>是否有效</returns>
        public bool IsValid()
        {
            if (!enabled || inputAction == InputAction.None)
                return false;

            return inputType switch
            {
                InputType.Keyboard => primaryKey != KeyCode.None,
                InputType.Mouse => mouseButton >= 0,
                InputType.MouseAxis => !string.IsNullOrEmpty(mouseAxis),
                InputType.Gamepad => !string.IsNullOrEmpty(gamepadButton),
                InputType.GamepadAxis => !string.IsNullOrEmpty(gamepadAxis),
                InputType.Combination => primaryKey != KeyCode.None,
                _ => false
            };
        }

        /// <summary>
        /// 获取绑定的显示文本。
        /// </summary>
        /// <returns>显示文本</returns>
        public string GetDisplayText()
        {
            if (!IsValid())
                return "未绑定";

            return inputType switch
            {
                InputType.Keyboard => GetKeyDisplayText(primaryKey),
                InputType.Mouse => GetMouseButtonDisplayText(mouseButton),
                InputType.MouseAxis => $"鼠标{mouseAxis}",
                InputType.Gamepad => $"手柄{gamepadButton}",
                InputType.GamepadAxis => $"手柄{gamepadAxis}",
                InputType.Combination => GetCombinationDisplayText(),
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取按键显示文本
        /// </summary>
        /// <param name="key">按键</param>
        /// <returns>显示文本</returns>
        private string GetKeyDisplayText(KeyCode key)
        {
            return key switch
            {
                KeyCode.LeftControl => "左Ctrl",
                KeyCode.RightControl => "右Ctrl",
                KeyCode.LeftAlt => "左Alt",
                KeyCode.RightAlt => "右Alt",
                KeyCode.LeftShift => "左Shift",
                KeyCode.RightShift => "右Shift",
                KeyCode.Space => "空格",
                KeyCode.Return => "回车",
                KeyCode.Escape => "Esc",
                KeyCode.Tab => "Tab",
                KeyCode.Backspace => "退格",
                KeyCode.Delete => "删除",
                _ => key.ToString()
            };
        }

        /// <summary>
        /// 获取鼠标按键显示文本
        /// </summary>
        /// <param name="button">鼠标按键</param>
        /// <returns>显示文本</returns>
        private string GetMouseButtonDisplayText(int button)
        {
            return button switch
            {
                0 => "鼠标左键",
                1 => "鼠标右键",
                2 => "鼠标中键",
                _ => $"鼠标按键{button}"
            };
        }

        /// <summary>
        /// 获取组合键显示文本。
        /// </summary>
        /// <returns>显示文本</returns>
        private string GetCombinationDisplayText()
        {
            var result = "";
            
            foreach (var modifier in modifierKeys)
            {
                if (modifier != KeyCode.None)
                {
                    result += GetKeyDisplayText(modifier) + "+";
                }
            }
            
            result += GetKeyDisplayText(primaryKey);
            return result;
        }

        /// <summary>
        /// 复制绑定
        /// </summary>
        /// <returns>新的绑定副本</returns>
        public InputBinding Clone()
        {
            var clone = new InputBinding
            {
                inputAction = inputAction,
                inputType = inputType,
                inputState = inputState,
                enabled = enabled,
                primaryKey = primaryKey,
                secondaryKey = secondaryKey,
                mouseButton = mouseButton,
                mouseAxis = mouseAxis,
                gamepadButton = gamepadButton,
                gamepadAxis = gamepadAxis,
                modifierKeys = (KeyCode[])modifierKeys.Clone(),
                sensitivity = sensitivity,
                deadZone = deadZone,
                invertAxis = invertAxis,
                description = description,
                priority = priority
            };
            return clone;
        }
    }
}

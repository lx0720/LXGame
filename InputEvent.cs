using System;
using UnityEngine;
using GameFramework.Event;
using GameFramework;

namespace GameFramework
{
    /// <summary>
    /// 输入事件基类
    /// </summary>
    public abstract class InputEventArgs : GameEventArgs
    {
        /// <summary>
        /// 输入动作
        /// </summary>
        public InputAction Action { get; protected set; }
        
        /// <summary>
        /// 输入状。        /// </summary>
        public InputState State { get; protected set; }
        
        /// <summary>
        /// 事件时间。        /// </summary>
        public float Timestamp { get; protected set; }

        /// <summary>
        /// 初始化输入事件参。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="state">输入状。/param>
        protected void Initialize(InputAction action, InputState state)
        {
            Action = action;
            State = state;
            Timestamp = Time.time;
        }
    }

    /// <summary>
    /// 按键输入事件参数
    /// </summary>
    public sealed class KeyInputEventArgs : InputEventArgs
    {
        /// <summary>
        /// 按键。        /// </summary>
        public KeyCode KeyCode { get; private set; }
        
        /// <summary>
        /// 按键输入事件编号。        /// </summary>
        public static readonly int EventId = typeof(KeyInputEventArgs).GetHashCode();
        
        /// <summary>
        /// 修饰键状。        /// </summary>
        public bool IsCtrlPressed { get; private set; }
        public bool IsAltPressed { get; private set; }
        public bool IsShiftPressed { get; private set; }

        /// <summary>
        /// 获取按键输入事件编号
        /// </summary>
        public override int Id
        {
            get
            {
                return EventId;
            }
        }

        /// <summary>
        /// 创建按键输入事件参数
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="state">输入状。/param>
        /// <param name="keyCode">按键。/param>
        /// <param name="isCtrlPressed">Ctrl是否按下</param>
        /// <param name="isAltPressed">Alt是否按下</param>
        /// <param name="isShiftPressed">Shift是否按下</param>
        /// <returns>按键输入事件参数</returns>
        public static KeyInputEventArgs Create(InputAction action, InputState state, KeyCode keyCode, 
            bool isCtrlPressed = false, bool isAltPressed = false, bool isShiftPressed = false)
        {
            var eventArgs = ReferencePool.Acquire<KeyInputEventArgs>();
            eventArgs.Initialize(action, state);
            eventArgs.KeyCode = keyCode;
            eventArgs.IsCtrlPressed = isCtrlPressed;
            eventArgs.IsAltPressed = isAltPressed;
            eventArgs.IsShiftPressed = isShiftPressed;
            return eventArgs;
        }

        /// <summary>
        /// 清理事件参数
        /// </summary>
        public override void Clear()
        {
            Action = InputAction.None;
            State = InputState.Down;
            Timestamp = 0f;
            KeyCode = KeyCode.None;
            IsCtrlPressed = false;
            IsAltPressed = false;
            IsShiftPressed = false;
        }
    }

    /// <summary>
    /// 鼠标按键输入事件参数
    /// </summary>
    public sealed class MouseButtonInputEventArgs : InputEventArgs
    {
        /// <summary>
        /// 鼠标按键。=左键。=右键。=中键。        /// </summary>
        public int MouseButton { get; private set; }
        
        /// <summary>
        /// 鼠标屏幕位置
        /// </summary>
        public Vector2 MousePosition { get; private set; }
        
        /// <summary>
        /// 鼠标世界位置
        /// </summary>
        public Vector3 WorldPosition { get; private set; }
        
        /// <summary>
        /// 鼠标按键输入事件编号。        /// </summary>
        public static readonly int EventId = typeof(MouseButtonInputEventArgs).GetHashCode();

        /// <summary>
        /// 获取鼠标按键输入事件编号。        /// </summary>
        public override int Id
        {
            get
            {
                return EventId;
            }
        }

        /// <summary>
        /// 创建鼠标按键输入事件参数
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="state">输入状。/param>
        /// <param name="mouseButton">鼠标按键</param>
        /// <param name="mousePosition">鼠标位置</param>
        /// <param name="worldPosition">世界位置</param>
        /// <returns>鼠标按键输入事件参数</returns>
        public static MouseButtonInputEventArgs Create(InputAction action, InputState state, int mouseButton, 
            Vector2 mousePosition, Vector3 worldPosition = default)
        {
            var eventArgs = ReferencePool.Acquire<MouseButtonInputEventArgs>();
            eventArgs.Initialize(action, state);
            eventArgs.MouseButton = mouseButton;
            eventArgs.MousePosition = mousePosition;
            eventArgs.WorldPosition = worldPosition;
            return eventArgs;
        }

        /// <summary>
        /// 清理事件参数
        /// </summary>
        public override void Clear()
        {
            Action = InputAction.None;
            State = InputState.Down;
            Timestamp = 0f;
            MouseButton = -1;
            MousePosition = Vector2.zero;
            WorldPosition = Vector3.zero;
        }
    }

    /// <summary>
    /// 轴输入事件参。    /// </summary>
    public sealed class AxisInputEventArgs : InputEventArgs
    {
        /// <summary>
        /// 轴名。        /// </summary>
        public string AxisName { get; private set; }
        
        /// <summary>
        /// 轴。        /// </summary>
        public float AxisValue { get; private set; }
        
        /// <summary>
        /// 原始轴值（未处理灵敏度和死区）
        /// </summary>
        public float RawAxisValue { get; private set; }
        
        /// <summary>
        /// 轴值变化量
        /// </summary>
        public float DeltaValue { get; private set; }
        
        
        /// <summary>
        /// 轴输入事件参数编号。        /// </summary>
        public static readonly int EventId = typeof(AxisInputEventArgs).GetHashCode();

        /// <summary>
        /// 获取轴输入事件参数编号。        /// </summary>
        public override int Id
        {
            get
            {
                return EventId;
            }
        }

        /// <summary>
        /// 创建轴输入事件参。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="axisName">轴名。/param>
        /// <param name="axisValue">轴。/param>
        /// <param name="rawAxisValue">原始轴。/param>
        /// <param name="deltaValue">变化。/param>
        /// <returns>轴输入事件参。/returns>
        public static AxisInputEventArgs Create(InputAction action, string axisName, float axisValue, 
            float rawAxisValue, float deltaValue)
        {
            var eventArgs = ReferencePool.Acquire<AxisInputEventArgs>();
            eventArgs.Initialize(action, InputState.Axis);
            eventArgs.AxisName = axisName;
            eventArgs.AxisValue = axisValue;
            eventArgs.RawAxisValue = rawAxisValue;
            eventArgs.DeltaValue = deltaValue;
            return eventArgs;
        }

        /// <summary>
        /// 清理事件参数
        /// </summary>
        public override void Clear()
        {
            Action = InputAction.None;
            State = InputState.Axis;
            Timestamp = 0f;
            AxisName = string.Empty;
            AxisValue = 0f;
            RawAxisValue = 0f;
            DeltaValue = 0f;
        }
    }

    /// <summary>
    /// 手柄输入事件参数
    /// </summary>
    public sealed class GamepadInputEventArgs : InputEventArgs
    {
        /// <summary>
        /// 手柄ID
        /// </summary>
        public int GamepadId { get; private set; }
        
        /// <summary>
        /// 按键名称
        /// </summary>
        public string ButtonName { get; private set; }
        
        /// <summary>
        /// 轴名。        /// </summary>
        public string AxisName { get; private set; }
        
        /// <summary>
        /// 轴。        /// </summary>
        public float AxisValue { get; private set; }
        
        /// <summary>
        /// 手柄输入事件参数编号。        /// </summary>
        public static readonly int EventId = typeof(GamepadInputEventArgs).GetHashCode();

        /// <summary>
        /// 获取手柄输入事件参数编号。        /// </summary>
        public override int Id
        {
            get
            {
                return EventId;
            }
        }

        /// <summary>
        /// 创建手柄按键输入事件参数
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="state">输入状。/param>
        /// <param name="gamepadId">手柄ID</param>
        /// <param name="buttonName">按键名称</param>
        /// <returns>手柄输入事件参数</returns>
        public static GamepadInputEventArgs CreateButton(InputAction action, InputState state, int gamepadId, string buttonName)
        {
            var eventArgs = ReferencePool.Acquire<GamepadInputEventArgs>();
            eventArgs.Initialize(action, state);
            eventArgs.GamepadId = gamepadId;
            eventArgs.ButtonName = buttonName;
            eventArgs.AxisName = string.Empty;
            eventArgs.AxisValue = 0f;
            return eventArgs;
        }

        /// <summary>
        /// 创建手柄轴输入事件参。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <param name="gamepadId">手柄ID</param>
        /// <param name="axisName">轴名。/param>
        /// <param name="axisValue">轴。/param>
        /// <returns>手柄输入事件参数</returns>
        public static GamepadInputEventArgs CreateAxis(InputAction action, int gamepadId, string axisName, float axisValue)
        {
            var eventArgs = ReferencePool.Acquire<GamepadInputEventArgs>();
            eventArgs.Initialize(action, InputState.Axis);
            eventArgs.GamepadId = gamepadId;
            eventArgs.ButtonName = string.Empty;
            eventArgs.AxisName = axisName;
            eventArgs.AxisValue = axisValue;
            return eventArgs;
        }

        /// <summary>
        /// 清理事件参数
        /// </summary>
        public override void Clear()
        {
            Action = InputAction.None;
            State = InputState.Down;
            Timestamp = 0f;
            GamepadId = -1;
            ButtonName = string.Empty;
            AxisName = string.Empty;
            AxisValue = 0f;
        }
    }

    /// <summary>
    /// 输入配置变更事件参数
    /// </summary>
    public sealed class InputConfigChangedEventArgs : InputEventArgs
    {
        /// <summary>
        /// 变更类型
        /// </summary>
        public enum ChangeType
        {
            /// <summary>
            /// 绑定添加
            /// </summary>
            BindingAdded,
            
            /// <summary>
            /// 绑定移除
            /// </summary>
            BindingRemoved,
            
            /// <summary>
            /// 绑定修改
            /// </summary>
            BindingModified,
            
            /// <summary>
            /// 配置重置
            /// </summary>
            ConfigReset,
            
            /// <summary>
            /// 配置加载
            /// </summary>
            ConfigLoaded
        }

        /// <summary>
        /// 变更类型
        /// </summary>
        public ChangeType Type { get; private set; }
        
        /// <summary>
        /// 相关绑定
        /// </summary>
        public InputBinding Binding { get; private set; }
        
        /// <summary>
        /// 输入配置变更事件参数编号。        /// </summary>
        public static readonly int EventId = typeof(InputConfigChangedEventArgs).GetHashCode();

        /// <summary>
        /// 获取输入配置变更事件参数编号。        /// </summary>
        public override int Id
        {
            get
            {
                return EventId;
            }
        }
        
        

        /// <summary>
        /// 创建输入配置变更事件参数
        /// </summary>
        /// <param name="type">变更类型</param>
        /// <param name="binding">相关绑定</param>
        /// <returns>输入配置变更事件参数</returns>
        public static InputConfigChangedEventArgs Create(ChangeType type, InputBinding binding = null)
        {
            var eventArgs = ReferencePool.Acquire<InputConfigChangedEventArgs>();
            eventArgs.Initialize(InputAction.None, InputState.Down);
            eventArgs.Type = type;
            eventArgs.Binding = binding;
            return eventArgs;
        }

        /// <summary>
        /// 清理事件参数
        /// </summary>
        public override void Clear()
        {
            Action = InputAction.None;
            State = InputState.Down;
            Timestamp = 0f;
            Type = ChangeType.BindingAdded;
            Binding = null;
        }
    }
}

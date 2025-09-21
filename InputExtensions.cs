using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// 输入系统扩展方法
    /// </summary>
    public static class InputExtensions
    {
        #region InputAction 扩展
        
        /// <summary>
        /// 检查动作是否为移动相关
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否为移动动。/returns>
        public static bool IsMovementAction(this InputAction action)
        {
            return action == InputAction.MoveForward ||
                   action == InputAction.MoveBackward ||
                   action == InputAction.MoveLeft ||
                   action == InputAction.MoveRight ||
                   action == InputAction.MoveHorizontal ||
                   action == InputAction.MoveVertical ||
                   action == InputAction.Jump ||
                   action == InputAction.Sprint ||
                   action == InputAction.Crouch;
        }
        
        /// <summary>
        /// 检查动作是否为战斗相关
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否为战斗动作</returns>
        public static bool IsCombatAction(this InputAction action)
        {
            return action == InputAction.PrimaryAttack ||
                   action == InputAction.SecondaryAttack ||
                   action == InputAction.Block ||
                   action == InputAction.Reload ||
                   action == InputAction.Aim;
        }
        
        /// <summary>
        /// 检查动作是否为UI相关
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否为UI动作</returns>
        public static bool IsUIAction(this InputAction action)
        {
            return action == InputAction.Confirm ||
                   action == InputAction.Cancel ||
                   action == InputAction.Pause ||
                   action == InputAction.OpenMenu ||
                   action == InputAction.OpenInventory ||
                   action == InputAction.OpenMap ||
                   action == InputAction.OpenSettings;
        }
        
        /// <summary>
        /// 检查动作是否为快捷。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否为快捷键</returns>
        public static bool IsHotkeyAction(this InputAction action)
        {
            return action >= InputAction.Hotkey1 && action <= InputAction.Hotkey0;
        }
        
        /// <summary>
        /// 获取快捷键编。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>快捷键编号，如果不是快捷键返。1</returns>
        public static int GetHotkeyNumber(this InputAction action)
        {
            if (!action.IsHotkeyAction())
                return -1;
                
            if (action == InputAction.Hotkey0)
                return 0;
            return (int)action - (int)InputAction.Hotkey1 + 1;
        }
        
        /// <summary>
        /// 检查动作是否需要持续按。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否需要持续按。/returns>
        public static bool RequiresContinuousInput(this InputAction action)
        {
            return action == InputAction.MoveForward ||
                   action == InputAction.MoveBackward ||
                   action == InputAction.MoveLeft ||
                   action == InputAction.MoveRight ||
                   action == InputAction.MoveHorizontal ||
                   action == InputAction.MoveVertical ||
                   action == InputAction.Sprint ||
                   action == InputAction.Crouch ||
                   action == InputAction.Block ||
                   action == InputAction.CameraZoomIn ||
                   action == InputAction.CameraZoomOut;
        }
        
        /// <summary>
        /// 获取动作的优先级
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>优先级（数值越大优先级越高。/returns>
        public static int GetPriority(this InputAction action)
        {
            if (action.IsUIAction()) return 100;
            if (action.IsCombatAction()) return 90;
            if (action.IsMovementAction()) return 80;
            if (action.IsHotkeyAction()) return 70;
            return 50;
        }
        
        #endregion
        
        #region InputBinding 扩展
        
        /// <summary>
        /// 比较两个KeyCode数组是否相等
        /// </summary>
        /// <param name="array1">第一个数。/param>
        /// <param name="array2">第二个数。/param>
        /// <returns>是否相等</returns>
        private static bool ArraysEqual(KeyCode[] array1, KeyCode[] array2)
        {
            if (array1 == null && array2 == null) return true;
            if (array1 == null || array2 == null) return false;
            if (array1.Length != array2.Length) return false;
            
            for (int i = 0; i < array1.Length; i++)
            {
                if (array1[i] != array2[i]) return false;
            }
            return true;
        }
        
        /// <summary>
        /// 检查绑定是否与另一个绑定冲。        /// </summary>
        /// <param name="binding">当前绑定</param>
        /// <param name="other">另一个绑。/param>
        /// <returns>是否冲突</returns>
        public static bool ConflictsWith(this InputBinding binding, InputBinding other)
        {
            if (binding.inputType != other.inputType)
                return false;
                
            if (binding.inputAction == other.inputAction)
                return false; // 同一个动作的多个绑定不算冲突
                
            switch (binding.inputType)
            {
                case InputType.Keyboard:
                    return binding.primaryKey == other.primaryKey && 
                           ArraysEqual(binding.modifierKeys, other.modifierKeys);
                    
                case InputType.Mouse:
                    return binding.mouseButton == other.mouseButton;
                    
                case InputType.Gamepad:
                    return binding.gamepadButton == other.gamepadButton;
                    
                default:
                    return false;
            }
        }
        
        /// <summary>
        /// 获取绑定的简短描。        /// </summary>
        /// <param name="binding">输入绑定</param>
        /// <returns>简短描。/returns>
        public static string GetShortDescription(this InputBinding binding)
        {
            switch (binding.inputType)
            {
                case InputType.Keyboard:
                    var modifierText = binding.modifierKeys.Length > 0 ? $"{string.Join("+", binding.modifierKeys)}+" : "";
                    return $"{modifierText}{binding.primaryKey}";
                    
                case InputType.Mouse:
                    return $"Mouse{binding.mouseButton}";
                    
                case InputType.Gamepad:
                    return binding.gamepadButton;
                    
                default:
                    return "Unknown";
            }
        }
        
        /// <summary>
        /// 检查绑定是否为轴输。        /// </summary>
        /// <param name="binding">输入绑定</param>
        /// <returns>是否为轴输入</returns>
        public static bool IsAxisInput(this InputBinding binding)
        {
            return binding.inputType == InputType.GamepadAxis ||
                   (binding.inputType == InputType.MouseAxis) ||
                   (binding.inputType == InputType.Gamepad && binding.gamepadAxis != "") ||
                   binding.inputAction.RequiresContinuousInput();
        }
        
        /// <summary>
        /// 克隆绑定
        /// </summary>
        /// <param name="binding">要克隆的绑定</param>
        /// <returns>克隆的绑。/returns>
        public static InputBinding Clone(this InputBinding binding)
        {
            return new InputBinding
            {
                id = Guid.NewGuid().ToString(),
                inputAction = binding.inputAction,
                inputType = binding.inputType,
                inputState = binding.inputState,
                enabled = binding.enabled,
                primaryKey = binding.primaryKey,
                secondaryKey = binding.secondaryKey,
                mouseButton = binding.mouseButton,
                mouseAxis = binding.mouseAxis,
                gamepadButton = binding.gamepadButton,
                gamepadAxis = binding.gamepadAxis,
                modifierKeys = (KeyCode[])binding.modifierKeys.Clone(),
                sensitivity = binding.sensitivity,
                deadZone = binding.deadZone
            };
        }
        
        #endregion
        
        #region InputConfig 扩展
        
        /// <summary>
        /// 获取动作的所有绑。        /// </summary>
        /// <param name="config">输入配置</param>
        /// <param name="action">输入动作</param>
        /// <returns>绑定列表</returns>
        public static List<InputBinding> GetBindingsForAction(this InputConfig config, InputAction action)
        {
            return config.Bindings?.Where(b => b.inputAction == action).ToList() ?? new List<InputBinding>();
        }
        
        /// <summary>
        /// 获取分类的所有绑。        /// </summary>
        /// <param name="config">输入配置</param>
        /// <param name="category">分类名称</param>
        /// <returns>绑定列表</returns>
        public static List<InputBinding> GetBindingsForCategory(this InputConfig config, string category)
        {
            return config.Bindings?.Where(b => b.inputAction.GetCategory() == category).ToList() ?? new List<InputBinding>();
        }
        
        /// <summary>
        /// 检查配置是否有冲突的绑。        /// </summary>
        /// <param name="config">输入配置</param>
        /// <returns>冲突的绑定对</returns>
        public static List<(InputBinding, InputBinding)> GetConflictingBindings(this InputConfig config)
        {
            var conflicts = new List<(InputBinding, InputBinding)>();
            
            if (config.Bindings == null)
                return conflicts;
                
            for (int i = 0; i < config.Bindings.Count; i++)
            {
                for (int j = i + 1; j < config.Bindings.Count; j++)
                {
                    if (config.Bindings[i].ConflictsWith(config.Bindings[j]))
                    {
                        conflicts.Add((config.Bindings[i], config.Bindings[j]));
                    }
                }
            }
            
            return conflicts;
        }
        
        /// <summary>
        /// 移除动作的所有绑。        /// </summary>
        /// <param name="config">输入配置</param>
        /// <param name="action">输入动作</param>
        /// <returns>移除的绑定数。/returns>
        public static int RemoveBindingsForAction(this InputConfig config, InputAction action)
        {
            if (config.Bindings == null)
                return 0;
                
            int removedCount = 0;
            for (int i = config.Bindings.Count - 1; i >= 0; i--)
            {
                if (config.Bindings[i].inputAction == action)
                {
                    config.Bindings.RemoveAt(i);
                    removedCount++;
                }
            }
            
            return removedCount;
        }
        
        /// <summary>
        /// 添加或替换绑。        /// </summary>
        /// <param name="config">输入配置</param>
        /// <param name="binding">要添加的绑定</param>
        /// <param name="replaceExisting">是否替换现有绑定</param>
        public static void AddOrReplaceBinding(this InputConfig config, InputBinding binding, bool replaceExisting = false)
        {
            if (config.Bindings == null)
                config.Bindings = new List<InputBinding>();
                
            if (replaceExisting)
            {
                config.RemoveBindingsForAction(binding.inputAction);
            }
            
            config.Bindings.Add(binding);
            config.LastModifiedTime = DateTime.Now.ToString();
        }
        
        /// <summary>
        /// 合并配置
        /// </summary>
        /// <param name="config">目标配置</param>
        /// <param name="other">要合并的配置</param>
        /// <param name="overrideExisting">是否覆盖现有设置</param>
        public static void MergeWith(this InputConfig config, InputConfig other, bool overrideExisting = false)
        {
            if (other == null)
                return;
                
            // 合并全局设置
            if (other.GlobalSettings != null && (config.GlobalSettings == null || overrideExisting))
            {
                config.GlobalSettings = other.GlobalSettings;
            }
            
            // 合并分类设置
            if (other.CategorySettings != null)
            {
                if (config.CategorySettings == null)
                    config.CategorySettings = new List<ActionCategorySettings>();
                    
                foreach (var setting in other.CategorySettings)
                {
                    var existingSetting = config.CategorySettings.FirstOrDefault(s => s.Category == setting.Category);
                    if (existingSetting == null || overrideExisting)
                    {
                        if (existingSetting != null)
                            config.CategorySettings.Remove(existingSetting);
                        config.CategorySettings.Add(setting);
                    }
                }
            }
            
            // 合并绑定
            if (other.Bindings != null)
            {
                if (config.Bindings == null)
                    config.Bindings = new List<InputBinding>();
                    
                foreach (var binding in other.Bindings)
                {
                    if (overrideExisting)
                    {
                        config.RemoveBindingsForAction(binding.inputAction);
                    }
                    
                    config.Bindings.Add(binding.Clone());
                }
            }
            
            config.LastModifiedTime = DateTime.Now.ToString();
        }
        
        /// <summary>
        /// 优化配置（移除重复和无效绑定。        /// </summary>
        /// <param name="config">输入配置</param>
        public static void Optimize(this InputConfig config)
        {
            if (config.Bindings == null)
                return;
                
            // 移除无效绑定
            config.Bindings.RemoveAll(b => !b.IsValid());
            
            // 移除重复绑定
            var uniqueBindings = new List<InputBinding>();
            var seenBindings = new HashSet<string>();
            
            foreach (var binding in config.Bindings)
            {
                var key = $"{binding.inputAction}_{binding.inputType}_{binding.GetShortDescription()}";
                if (!seenBindings.Contains(key))
                {
                    seenBindings.Add(key);
                    uniqueBindings.Add(binding);
                }
            }
            
            config.Bindings = uniqueBindings;
            config.LastModifiedTime = DateTime.Now.ToString();
        }
        
        #endregion
        
        #region Vector2 扩展
        
        /// <summary>
        /// 应用死区
        /// </summary>
        /// <param name="vector">输入向量</param>
        /// <param name="deadzone">死区大小</param>
        /// <returns>应用死区后的向量</returns>
        public static Vector2 ApplyDeadzone(this Vector2 vector, float deadzone)
        {
            if (vector.magnitude < deadzone)
                return Vector2.zero;
                
            return vector.normalized * ((vector.magnitude - deadzone) / (1f - deadzone));
        }
        
        /// <summary>
        /// 应用灵敏。        /// </summary>
        /// <param name="vector">输入向量</param>
        /// <param name="sensitivity">灵敏。/param>
        /// <returns>应用灵敏度后的向。/returns>
        public static Vector2 ApplySensitivity(this Vector2 vector, float sensitivity)
        {
            return vector * sensitivity;
        }
        
        /// <summary>
        /// 平滑输入
        /// </summary>
        /// <param name="current">当前。/param>
        /// <param name="target">目标。/param>
        /// <param name="smoothing">平滑因子</param>
        /// <returns>平滑后的。/returns>
        public static Vector2 SmoothInput(this Vector2 current, Vector2 target, float smoothing)
        {
            return Vector2.Lerp(current, target, smoothing);
        }
        
        /// <summary>
        /// 限制向量长度
        /// </summary>
        /// <param name="vector">输入向量</param>
        /// <param name="maxLength">最大长。/param>
        /// <returns>限制后的向量</returns>
        public static Vector2 ClampMagnitude(this Vector2 vector, float maxLength)
        {
            return Vector2.ClampMagnitude(vector, maxLength);
        }
        
        /// <summary>
        /// 检查向量是否在死区。        /// </summary>
        /// <param name="vector">输入向量</param>
        /// <param name="deadzone">死区大小</param>
        /// <returns>是否在死区内</returns>
        public static bool IsInDeadzone(this Vector2 vector, float deadzone)
        {
            return vector.magnitude <= deadzone;
        }
        
        #endregion
        
        #region KeyCode 扩展
        
        /// <summary>
        /// 检查键位是否为修饰。        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>是否为修饰键</returns>
        public static bool IsModifierKey(this KeyCode keyCode)
        {
            return keyCode == KeyCode.LeftControl ||
                   keyCode == KeyCode.RightControl ||
                   keyCode == KeyCode.LeftShift ||
                   keyCode == KeyCode.RightShift ||
                   keyCode == KeyCode.LeftAlt ||
                   keyCode == KeyCode.RightAlt ||
                   keyCode == KeyCode.LeftCommand ||
                   keyCode == KeyCode.RightCommand;
        }
        
        /// <summary>
        /// 检查键位是否为数字。        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>是否为数字键</returns>
        public static bool IsNumericKey(this KeyCode keyCode)
        {
            return keyCode >= KeyCode.Alpha0 && keyCode <= KeyCode.Alpha9;
        }
        
        /// <summary>
        /// 检查键位是否为字母。        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>是否为字母键</returns>
        public static bool IsAlphaKey(this KeyCode keyCode)
        {
            return keyCode >= KeyCode.A && keyCode <= KeyCode.Z;
        }
        
        /// <summary>
        /// 检查键位是否为功能。        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>是否为功能键</returns>
        public static bool IsFunctionKey(this KeyCode keyCode)
        {
            return keyCode >= KeyCode.F1 && keyCode <= KeyCode.F15;
        }
        
        /// <summary>
        /// 检查键位是否为方向。        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>是否为方向键</returns>
        public static bool IsArrowKey(this KeyCode keyCode)
        {
            return keyCode == KeyCode.UpArrow ||
                   keyCode == KeyCode.DownArrow ||
                   keyCode == KeyCode.LeftArrow ||
                   keyCode == KeyCode.RightArrow;
        }
        
        /// <summary>
        /// 获取数字键的数。        /// </summary>
        /// <param name="keyCode">键位</param>
        /// <returns>数值，如果不是数字键返。1</returns>
        public static int GetNumericValue(this KeyCode keyCode)
        {
            if (!keyCode.IsNumericKey())
                return -1;
                
            return (int)keyCode - (int)KeyCode.Alpha0;
        }
        
        #endregion
        
        #region ModifierKeys 扩展方法

        /// <summary>
        /// 检查修饰键是否包含指定的修饰键
        /// </summary>
        /// <param name="modifiers">修饰键</param>
        /// <param name="key">要检查的修饰。/param>
        /// <returns>是否包含</returns>
        public static bool HasModifier(this ModifierKeys modifiers, ModifierKeys key)
        {
            return (modifiers & key) != 0;
        }

        /// <summary>
        /// 添加修饰。        /// </summary>
        /// <param name="modifiers">修饰。/param>
        /// <param name="key">要添加的修饰。/param>
        /// <returns>新的修饰键组。/returns>
        public static ModifierKeys AddModifier(this ModifierKeys modifiers, ModifierKeys key)
        {
            return modifiers | key;
        }

        /// <summary>
        /// 移除修饰。        /// </summary>
        /// <param name="modifiers">修饰。/param>
        /// <param name="key">要移除的修饰。/param>
        /// <returns>新的修饰键组。/returns>
        public static ModifierKeys RemoveModifier(this ModifierKeys modifiers, ModifierKeys key)
        {
            return modifiers & ~key;
        }

        /// <summary>
        /// 获取修饰键的显示文本
        /// </summary>
        /// <param name="modifiers">修饰。/param>
        /// <returns>显示文本</returns>
        public static string GetDisplayText(this ModifierKeys modifiers)
        {
            if (modifiers == ModifierKeys.None)
                return "无";

            var result = "";
            if (modifiers.HasModifier(ModifierKeys.Ctrl))
            {
                result += "Ctrl";
            }
            if (modifiers.HasModifier(ModifierKeys.Alt))
            {
                if (result.Length > 0) result += "+";
                result += "Alt";
            }
            if (modifiers.HasModifier(ModifierKeys.Shift))
            {
                if (result.Length > 0) result += "+";
                result += "Shift";
            }
            return result;
        }

        #endregion
    }
}

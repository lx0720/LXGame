using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// 默认输入配置
    /// </summary>
    public static class DefaultInputConfig
    {
        /// <summary>
        /// 创建默认输入配置
        /// </summary>
        /// <returns>默认配置</returns>
        public static InputConfig CreateDefault()
        {
            var config = new InputConfig
            {
                ConfigName = "默认配置",
                Version = "1.0.0",
                LastModifiedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                GlobalSettings = CreateDefaultGlobalSettings(),
                CategorySettings = CreateDefaultCategorySettings(),
                Bindings = CreateDefaultBindings()
            };
            
            return config;
        }
        
        /// <summary>
        /// 创建默认全局设置
        /// </summary>
        /// <returns>全局设置</returns>
        private static GlobalInputSettings CreateDefaultGlobalSettings()
        {
            return new GlobalInputSettings
            {
                InputSensitivity = 1.0f,
                DeadZone = 0.2f,
                AllowDuplicateBindings = false,
                DoubleClickInterval = 0.3f,
                HoldTime = 0.5f,
                EnableGamepadVibration = true,
                GamepadVibrationStrength = 1.0f
            };
        }
        
        /// <summary>
        /// 创建默认动作分类设置
        /// </summary>
        /// <returns>分类设置列表</returns>
        private static List<ActionCategorySettings> CreateDefaultCategorySettings()
        {
            var settings = new List<ActionCategorySettings>();
            
            // 移动分类
            settings.Add(new ActionCategorySettings
            {
                Category = "Movement",
                Enabled = true,
                Priority = 100,
                Description = "角色移动相关的输入动作。"
            });
            
            // 战斗分类
            settings.Add(new ActionCategorySettings
            {
                Category = "Combat",
                Enabled = true,
                Priority = 90,
                Description = "战斗相关的输入动作。"
            });
            
            // 交互分类
            settings.Add(new ActionCategorySettings
            {
                Category = "Interaction",
                Enabled = true,
                Priority = 80,
                Description = "与环境和物体交互的输入动作。"
            });
            
            // UI分类
            settings.Add(new ActionCategorySettings
            {
                Category = "UI",
                Enabled = true,
                Priority = 70,
                Description = "用户界面相关的输入动作。"
            });
            
            // 相机分类
            settings.Add(new ActionCategorySettings
            {
                Category = "Camera",
                Enabled = true,
                Priority = 60,
                Description = "相机控制相关的输入动作。"
            });
            
            // 快捷键分类            
            settings.Add(new ActionCategorySettings
            {
                Category = "Hotkeys",
                Enabled = true,
                Priority = 50,
                Description = "快捷键相关的输入动作。"
            });
            
            // 自定义分类           
            settings.Add(new ActionCategorySettings
            {
                Category = "Custom",
                Enabled = true,
                Priority = 10,
                Description = "用户自定义的输入动作"
            });
            
            return settings;
        }
        
        /// <summary>
        /// 创建默认键位绑定
        /// </summary>
        /// <returns>绑定列表</returns>
        private static List<InputBinding> CreateDefaultBindings()
        {
            var bindings = new List<InputBinding>();
            
            // 移动相关
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveForward, KeyCode.W));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveBackward, KeyCode.S));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveLeft, KeyCode.A));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveRight, KeyCode.D));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveForward, KeyCode.UpArrow));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveBackward, KeyCode.DownArrow));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveLeft, KeyCode.LeftArrow));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.MoveRight, KeyCode.RightArrow));
            
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Jump, KeyCode.Space));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Sprint, KeyCode.LeftShift));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Crouch, KeyCode.LeftControl));
            
            // 战斗相关
            bindings.Add(InputBinding.CreateMouseButtonBinding(InputAction.PrimaryAttack, 0));
            bindings.Add(InputBinding.CreateMouseButtonBinding(InputAction.SecondaryAttack, 1));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Block, KeyCode.Mouse1));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Reload, KeyCode.R));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.WeaponSwitch, KeyCode.Q));
            
            // 交互相关
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Interact, KeyCode.E));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Interact, KeyCode.F));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.PickUp, KeyCode.E));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.UseItem, KeyCode.Mouse2));
            
            // UI相关
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Confirm, KeyCode.Return));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Confirm, KeyCode.Space));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Cancel, KeyCode.Escape));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Cancel, KeyCode.Backspace));
            
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateUp, KeyCode.W));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateDown, KeyCode.S));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateLeft, KeyCode.A));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateRight, KeyCode.D));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateUp, KeyCode.UpArrow));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateDown, KeyCode.DownArrow));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateLeft, KeyCode.LeftArrow));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.NavigateRight, KeyCode.RightArrow));
            
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.OpenMenu, KeyCode.Escape));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.OpenInventory, KeyCode.Tab));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.OpenInventory, KeyCode.I));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.OpenMap, KeyCode.M));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.OpenSettings, KeyCode.O));
            
            // 相机相关
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.CameraZoomIn, KeyCode.Plus));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.CameraZoomOut, KeyCode.Minus));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.CameraReset, KeyCode.Home));
            
            // 快捷。           
            for (int i = 1; i <= 9; i++)
            {
                var action = (InputAction)Enum.Parse(typeof(InputAction), $"Hotkey{i}");
                var keyCode = (KeyCode)Enum.Parse(typeof(KeyCode), $"Alpha{i}");
                bindings.Add(InputBinding.CreateKeyboardBinding(action, keyCode));
            }
            
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Hotkey0, KeyCode.Alpha0));
            
            // 功能。            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.QuickSave, KeyCode.F5));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.QuickLoad, KeyCode.F9));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Screenshot, KeyCode.F12));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Console, KeyCode.BackQuote));
            
            // 自定义动作示。            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Custom1, KeyCode.F1));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Custom2, KeyCode.F2));
            bindings.Add(InputBinding.CreateKeyboardBinding(InputAction.Custom3, KeyCode.F3));
            
            return bindings;
        }
        
        /// <summary>
        /// 创建FPS游戏配置
        /// </summary>
        /// <returns>FPS配置</returns>
        public static InputConfig CreateFPSConfig()
        {
            var config = CreateDefault();
            config.ConfigName = "FPS配置";
            config.LastModifiedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            
            // 修改一些FPS特有的设。            
            config.GlobalSettings.InputSensitivity = 2.0f;
            config.GlobalSettings.GamepadVibrationStrength = 1.5f;
            
            // 添加FPS特有的绑。            
            var fpsBindings = new List<InputBinding>
            {
                InputBinding.CreateKeyboardBinding(InputAction.SecondaryAttack, KeyCode.Mouse1),
                InputBinding.CreateKeyboardBinding(InputAction.UseItem, KeyCode.G),
                InputBinding.CreateKeyboardBinding(InputAction.Block, KeyCode.V),
                InputBinding.CreateKeyboardBinding(InputAction.Custom1, KeyCode.T)
            };
            
            config.Bindings.AddRange(fpsBindings);
            
            return config;
        }
        
        /// <summary>
        /// 创建RPG游戏配置
        /// </summary>
        /// <returns>RPG配置</returns>
        public static InputConfig CreateRPGConfig()
        {
            var config = CreateDefault();
            config.ConfigName = "RPG配置";
            config.LastModifiedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            
            // 修改一些RPG特有的设。            
            config.GlobalSettings.InputSensitivity = 1.2f;
            config.GlobalSettings.HoldTime = 0.8f;
            
            // 添加RPG特有的绑。            
            var rpgBindings = new List<InputBinding>
            {
                InputBinding.CreateKeyboardBinding(InputAction.PrimaryAttack, KeyCode.Mouse1),
                InputBinding.CreateKeyboardBinding(InputAction.Custom1, KeyCode.C),
                InputBinding.CreateKeyboardBinding(InputAction.Custom2, KeyCode.B),
                InputBinding.CreateKeyboardBinding(InputAction.Custom3, KeyCode.J),
                InputBinding.CreateKeyboardBinding(InputAction.Sprint, KeyCode.Numlock)
            };
            
            config.Bindings.AddRange(rpgBindings);
            
            return config;
        }
        
        /// <summary>
        /// 创建策略游戏配置
        /// </summary>
        /// <returns>策略游戏配置</returns>
        public static InputConfig CreateStrategyConfig()
        {
            var config = CreateDefault();
            config.ConfigName = "策略游戏配置";
            config.LastModifiedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            
            // 修改策略游戏特有的设。            
            config.GlobalSettings.InputSensitivity = 1.5f;
            config.GlobalSettings.DoubleClickInterval = 0.25f;
            
            // 禁用一些不需要的动作分类
            config.CategorySettings.FirstOrDefault(s => s.Category == "Combat").Enabled = false;
            
            // 添加策略游戏特有的绑。            
            var strategyBindings = new List<InputBinding>
            {
                InputBinding.CreateKeyboardBinding(InputAction.Custom1, KeyCode.A, ModifierKeys.Ctrl),
                InputBinding.CreateKeyboardBinding(InputAction.Hotkey1, KeyCode.Alpha1, ModifierKeys.Ctrl),
                InputBinding.CreateKeyboardBinding(InputAction.Hotkey2, KeyCode.Alpha2, ModifierKeys.Ctrl),
                InputBinding.CreateKeyboardBinding(InputAction.Custom2, KeyCode.Space),
                InputBinding.CreateKeyboardBinding(InputAction.Custom3, KeyCode.Plus)
            };
            
            config.Bindings.AddRange(strategyBindings);
            
            return config;
        }
        
        /// <summary>
        /// 获取所有预设配置
        /// </summary>
        /// <returns>预设配置字典</returns>
        public static Dictionary<string, Func<InputConfig>> GetPresetConfigs()
        {
            return new Dictionary<string, Func<InputConfig>>
            {
                { "默认配置", CreateDefault },
                { "FPS配置", CreateFPSConfig },
                { "RPG配置", CreateRPGConfig },
                { "策略游戏配置", CreateStrategyConfig }
            };
        }
        
        /// <summary>
        /// 验证配置完整。        /// </summary>
        /// <param name="config">要验证的配置</param>
        /// <returns>验证结果</returns>
        public static ConfigValidationResult ValidateConfig(InputConfig config)
        {
            var result = new ConfigValidationResult { IsValid = true };
            
            if (config == null)
            {
                result.IsValid = false;
                result.Errors.Add("配置为空");
                return result;
            }
            
            // 检查基本信。            if (string.IsNullOrEmpty(config.ConfigName))
            {
                result.Warnings.Add("配置名称为空");
            }
            
            if (string.IsNullOrEmpty(config.Version))
            {
                result.Warnings.Add("配置版本为空");
            }
            
            // 检查全局设置
            if (config.GlobalSettings == null)
            {
                result.IsValid = false;
                result.Errors.Add("全局设置为空");
            }
            else
            {
                if (config.GlobalSettings.InputSensitivity <= 0)
                {
                    result.Warnings.Add("输入灵敏度应大于0");
                }
                
                if (config.GlobalSettings.DeadZone < 0 || config.GlobalSettings.DeadZone > 1)
                {
                    result.Warnings.Add("手柄死区应在0-1之间");
                }
            }
            
            // 检查绑定
            if (config.Bindings == null || config.Bindings.Count == 0)
            {
                result.Warnings.Add("没有输入绑定");
            }
            else
            {
                var bindingIds = new HashSet<string>();
                foreach (var binding in config.Bindings)
                {
                    if (string.IsNullOrEmpty(binding.id))
                    {
                        result.Errors.Add("存在空的绑定ID");
                        result.IsValid = false;
                    }
                    else if (bindingIds.Contains(binding.id))
                    {
                        result.Errors.Add($"重复的绑定ID: {binding.id}");
                        result.IsValid = false;
                    }
                    else
                    {
                        bindingIds.Add(binding.id);
                    }
                    
                    if (!binding.IsValid())
                    {
                        result.Warnings.Add($"无效的绑。 {binding.id}");
                    }
                }
            }
            
            // 检查动作分类设。           if (config.ActionCategorySettings == null)
            {
                result.Warnings.Add("动作分类设置为空");
            }
            
            return result;
        }
    }
}

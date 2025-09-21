using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// 输入配置
    /// </summary>
    [Serializable]
    public class InputConfig
    {
        /// <summary>
        /// 配置版本
        /// </summary>
        [SerializeField]
        private string m_Version = "1.0.0";
        
        /// <summary>
        /// 配置名称
        /// </summary>
        [SerializeField]
        private string m_ConfigName = "Default";
        
        /// <summary>
        /// 创建时间
        /// </summary>
        [SerializeField]
        private string m_CreatedTime;
        
        /// <summary>
        /// 最后修改时。        /// </summary>
        [SerializeField]
        private string m_LastModifiedTime;
        
        /// <summary>
        /// 输入绑定列表
        /// </summary>
        [SerializeField]
        private List<InputBinding> m_Bindings = new List<InputBinding>();
        
        /// <summary>
        /// 全局设置
        /// </summary>
        [SerializeField]
        private GlobalInputSettings m_GlobalSettings = new GlobalInputSettings();
        
        /// <summary>
        /// 动作组设。        /// </summary>
        [SerializeField]
        private List<ActionCategorySettings> m_CategorySettings = new List<ActionCategorySettings>();

        /// <summary>
        /// 配置版本
        /// </summary>
        public string Version
        {
            get { return m_Version; }
            set { m_Version = value; UpdateModifiedTime(); }
        }
        
        /// <summary>
        /// 配置名称
        /// </summary>
        public string ConfigName
        {
            get { return m_ConfigName; }
            set { m_ConfigName = value; UpdateModifiedTime(); }
        }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreatedTime
        {
            get { return m_CreatedTime; }
        }
        
        /// <summary>
        /// 最后修改时。        /// </summary>
        public string LastModifiedTime
        {
            get { return m_LastModifiedTime; }
            set { m_LastModifiedTime = value; }
        }
        
        /// <summary>
        /// 输入绑定列表
        /// </summary>
        public List<InputBinding> Bindings
        {
            get { return m_Bindings; }
            set { m_Bindings = value ?? new List<InputBinding>(); }
        }
        
        /// <summary>
        /// 全局设置
        /// </summary>
        public GlobalInputSettings GlobalSettings
        {
            get { return m_GlobalSettings; }
            set { m_GlobalSettings = value; UpdateModifiedTime(); }
        }
        
        /// <summary>
        /// 动作组设。        /// </summary>
        public List<ActionCategorySettings> CategorySettings
        {
            get { return m_CategorySettings; }
            set { m_CategorySettings = value ?? new List<ActionCategorySettings>(); }
        }

        /// <summary>
        /// 构造函。        /// </summary>
        public InputConfig()
        {
            m_CreatedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            UpdateModifiedTime();
        }
        
        /// <summary>
        /// 构造函。        /// </summary>
        /// <param name="configName">配置名称</param>
        public InputConfig(string configName) : this()
        {
            m_ConfigName = configName;
        }

        /// <summary>
        /// 添加输入绑定
        /// </summary>
        /// <param name="binding">输入绑定</param>
        public void AddBinding(InputBinding binding)
        {
            if (binding == null)
                return;
                
            m_Bindings.Add(binding);
            UpdateModifiedTime();
        }
        
        /// <summary>
        /// 移除输入绑定
        /// </summary>
        /// <param name="bindingId">绑定ID</param>
        /// <returns>是否移除成功</returns>
        public bool RemoveBinding(string bindingId)
        {
            var binding = m_Bindings.FirstOrDefault(b => b.id == bindingId);
            if (binding != null)
            {
                m_Bindings.Remove(binding);
                UpdateModifiedTime();
                return true;
            }
            return false;
        }
        
        /// <summary>
        /// 获取输入绑定
        /// </summary>
        /// <param name="bindingId">绑定ID</param>
        /// <returns>输入绑定</returns>
        public InputBinding GetBinding(string bindingId)
        {
            return m_Bindings.FirstOrDefault(b => b.id == bindingId);
        }
        
        /// <summary>
        /// 获取指定动作的绑。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>绑定列表</returns>
        public List<InputBinding> GetBindings(InputAction action)
        {
            return m_Bindings.Where(b => b.inputAction == action).ToList();
        }
        
        /// <summary>
        /// 清空所有绑。        /// </summary>
        public void ClearBindings()
        {
            m_Bindings.Clear();
            UpdateModifiedTime();
        }
        
        /// <summary>
        /// 获取动作组设。        /// </summary>
        /// <param name="category">动作分类</param>
        /// <returns>动作组设。/returns>
        public ActionCategorySettings GetCategorySettings(string category)
        {
            return m_CategorySettings.FirstOrDefault(s => s.Category == category);
        }
        
        /// <summary>
        /// 设置动作组启用状。        /// </summary>
        /// <param name="category">动作分类</param>
        /// <param name="enabled">是否启用</param>
        public void SetCategoryEnabled(string category, bool enabled)
        {
            var settings = GetCategorySettings(category);
            if (settings == null)
            {
                settings = new ActionCategorySettings { Category = category, Enabled = enabled };
                m_CategorySettings.Add(settings);
            }
            else
            {
                settings.Enabled = enabled;
            }
            UpdateModifiedTime();
        }
        
        /// <summary>
        /// 检查动作组是否启用
        /// </summary>
        /// <param name="category">动作分类</param>
        /// <returns>是否启用</returns>
        public bool IsCategoryEnabled(string category)
        {
            var settings = GetCategorySettings(category);
            return settings?.Enabled ?? true; // 默认启用
        }
        
        /// <summary>
        /// 验证配置有效。        /// </summary>
        /// <returns>验证结果</returns>
        public ConfigValidationResult Validate()
        {
            var result = new ConfigValidationResult();
            
            // 检查重复绑。            
            var duplicateGroups = m_Bindings
                .Where(b => b.inputType == InputType.Keyboard)
                .GroupBy(b => new { b.primaryKey, ModifierKeysString = string.Join("+", b.modifierKeys ?? new KeyCode[0]) })
                .Where(g => g.Count() > 1)
                .ToList();
                
            foreach (var group in duplicateGroups)
            {
                var modifierText = string.IsNullOrEmpty(group.Key.ModifierKeysString) ? "" : group.Key.ModifierKeysString + "+";
                result.Warnings.Add($"发现重复的键位绑。 {modifierText}{group.Key.primaryKey}");
            }
            
            // 检查无效绑。            
            var invalidBindings = m_Bindings.Where(b => !b.IsValid()).ToList();
            foreach (var binding in invalidBindings)
            {
                result.Errors.Add($"无效的绑。 {binding.id}");
            }
            
            // 检查必要动作是否有绑定
            var requiredActions = new[] { InputAction.Confirm, InputAction.Cancel };
            foreach (var action in requiredActions)
            {
                if (!m_Bindings.Any(b => b.inputAction == action))
                {
                    result.Warnings.Add($"缺少必要动作的绑。 {action}");
                }
            }
            
            result.IsValid = result.Errors.Count == 0;
            return result;
        }
        
        /// <summary>
        /// 创建默认配置
        /// </summary>
        /// <returns>默认配置</returns>
        public static InputConfig CreateDefault()
        {
            var config = new InputConfig("Default");
            
            // 添加默认绑定
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.MoveForward, KeyCode.W));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.MoveBackward, KeyCode.S));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.MoveLeft, KeyCode.A));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.MoveRight, KeyCode.D));
            
            config.AddBinding(InputBinding.CreateMouseButtonBinding(InputAction.PrimaryAttack, 0)); // 左键
            config.AddBinding(InputBinding.CreateMouseButtonBinding(InputAction.SecondaryAttack, 1)); // 右键
            
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.Interact, KeyCode.E));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.Jump, KeyCode.Space));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.Sprint, KeyCode.LeftShift));
            
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.OpenInventory, KeyCode.I));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.OpenMenu, KeyCode.Escape));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.Confirm, KeyCode.Return));
            config.AddBinding(InputBinding.CreateKeyboardBinding(InputAction.Cancel, KeyCode.Escape));
            
            // 快捷键绑定
            for (int i = 1; i <= 9; i++)
            {
                var keyCode = (KeyCode)Enum.Parse(typeof(KeyCode), $"Alpha{i}");
                var action = (InputAction)Enum.Parse(typeof(InputAction), $"Hotkey{i}");
                config.AddBinding(InputBinding.CreateKeyboardBinding(action, keyCode));
            }
            
            return config;
        }
        
        /// <summary>
        /// 克隆配置
        /// </summary>
        /// <returns>克隆的配。/returns>
        public InputConfig Clone()
        {
            var json = JsonUtility.ToJson(this);
            var clone = JsonUtility.FromJson<InputConfig>(json);
            clone.m_CreatedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            clone.UpdateModifiedTime();
            return clone;
        }
        
        /// <summary>
        /// 更新修改时间
        /// </summary>
        private void UpdateModifiedTime()
        {
            m_LastModifiedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }

    /// <summary>
    /// 全局输入设置
    /// </summary>
    [Serializable]
    public class GlobalInputSettings
    {
        /// <summary>
        /// 输入灵敏度
        /// </summary>
        [SerializeField]
        private float m_InputSensitivity = 1.0f;
        
        /// <summary>
        /// 死区阈值
        /// </summary>
        [SerializeField]
        private float m_DeadZone = 0.1f;
        
        /// <summary>
        /// 是否允许重复绑定
        /// </summary>
        [SerializeField]
        private bool m_AllowDuplicateBindings = false;
        
        /// <summary>
        /// 双击检测时间间。        /// </summary>
        [SerializeField]
        private float m_DoubleClickInterval = 0.3f;
        
        /// <summary>
        /// 长按检测时。        /// </summary>
        [SerializeField]
        private float m_HoldTime = 0.5f;
        
        /// <summary>
        /// 是否启用手柄振动
        /// </summary>
        [SerializeField]
        private bool m_EnableGamepadVibration = true;
        
        /// <summary>
        /// 手柄振动强度
        /// </summary>
        [SerializeField]
        private float m_GamepadVibrationStrength = 1.0f;

        public float InputSensitivity { get => m_InputSensitivity; set => m_InputSensitivity = Mathf.Clamp(value, 0.1f, 5.0f); }
        public float DeadZone { get => m_DeadZone; set => m_DeadZone = Mathf.Clamp01(value); }
        public bool AllowDuplicateBindings { get => m_AllowDuplicateBindings; set => m_AllowDuplicateBindings = value; }
        public float DoubleClickInterval { get => m_DoubleClickInterval; set => m_DoubleClickInterval = Mathf.Clamp(value, 0.1f, 1.0f); }
        public float HoldTime { get => m_HoldTime; set => m_HoldTime = Mathf.Clamp(value, 0.1f, 2.0f); }
        public bool EnableGamepadVibration { get => m_EnableGamepadVibration; set => m_EnableGamepadVibration = value; }
        public float GamepadVibrationStrength { get => m_GamepadVibrationStrength; set => m_GamepadVibrationStrength = Mathf.Clamp01(value); }
    }

    /// <summary>
    /// 动作组设置。
    /// </summary>
    [Serializable]
    public class ActionCategorySettings
    {
        /// <summary>
        /// 动作分类
        /// </summary>
        [SerializeField]
        private string m_Category;
        
        /// <summary>
        /// 是否启用
        /// </summary>
        [SerializeField]
        private bool m_Enabled = true;
        
        /// <summary>
        /// 优先。        /// </summary>
        [SerializeField]
        private int m_Priority = 0;
        
        /// <summary>
        /// 描述
        /// </summary>
        [SerializeField]
        private string m_Description;

        public string Category { get => m_Category; set => m_Category = value; }
        public bool Enabled { get => m_Enabled; set => m_Enabled = value; }
        public int Priority { get => m_Priority; set => m_Priority = value; }
        public string Description { get => m_Description; set => m_Description = value; }
    }

    /// <summary>
    /// 配置验证结果
    /// </summary>
    public class ConfigValidationResult
    {
        /// <summary>
        /// 是否有效
        /// </summary>
        public bool IsValid { get; set; } = true;
        
        /// <summary>
        /// 错误列表
        /// </summary>
        public List<string> Errors { get; set; } = new List<string>();
        
        /// <summary>
        /// 警告列表
        /// </summary>
        public List<string> Warnings { get; set; } = new List<string>();
        
        /// <summary>
        /// 信息列表
        /// </summary>
        public List<string> Infos { get; set; } = new List<string>();
    }
}

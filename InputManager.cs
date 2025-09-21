using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;
using GameFramework;
using GameFramework.Event;
using UnityGameFramework.Runtime;

namespace GameFramework
{
    /// <summary>
    /// 输入管理器。
    /// </summary>
    internal sealed class InputManager : GameFrameworkModule, IInputManager
    {
        private const string DefaultConfigFileName = "InputConfig.json";
        private const float RebindingTimeout = 10f;

        private InputConfig m_Config;
        private Dictionary<string, InputBinding> m_BindingDict;
        private Dictionary<InputAction, List<InputBinding>> m_ActionBindings;
        private HashSet<string> m_EnabledCategories;
        private InputStatistics m_Statistics;

        // 输入状态跟。        
        private Dictionary<InputAction, bool> m_ActionStates;
        private Dictionary<InputAction, bool> m_PreviousActionStates;
        private Dictionary<InputAction, float> m_ActionValues;
        private Dictionary<InputAction, float> m_PreviousActionValues;

        // 重绑定相。           
        private bool m_IsRebinding;
        private InputAction? m_CurrentRebindingAction;
        private Action<InputBinding> m_RebindingCompleteCallback;
        private Action m_RebindingCancelCallback;
        private float m_RebindingStartTime;

        // 过滤器和拦截。        
        private Func<InputAction, bool> m_InputFilter;
        private List<Func<InputEventArgs, bool>> m_InputInterceptors;

        // 事件
        public event EventHandler<InputEventArgs> InputEvent;
        public event EventHandler<InputConfigChangedEventArgs> ConfigChanged;

        // 属。        
        public bool InputEnabled { get; set; } = true;
        public bool AllowDuplicateBindings { get; set; } = false;
        public float InputSensitivity { get; set; } = 1.0f;
        public float DeadZone { get; set; } = 0.1f;
        public IReadOnlyList<InputBinding> AllBindings => m_Config?.Bindings ?? new List<InputBinding>();
        public bool IsRebinding => m_IsRebinding;
        public InputAction? CurrentRebindingAction => m_CurrentRebindingAction;

        /// <summary>
        /// 获取游戏框架模块优先。        /// </summary>
        internal override int Priority => 10;

        /// <summary>
        /// 初始化输入管理器
        /// </summary>
        public void Initialize()
        {
            m_BindingDict = new Dictionary<string, InputBinding>();
            m_ActionBindings = new Dictionary<InputAction, List<InputBinding>>();
            m_EnabledCategories = new HashSet<string>();
            m_Statistics = new InputStatistics();
            m_ActionStates = new Dictionary<InputAction, bool>();
            m_PreviousActionStates = new Dictionary<InputAction, bool>();
            m_ActionValues = new Dictionary<InputAction, float>();
            m_PreviousActionValues = new Dictionary<InputAction, float>();
            m_InputInterceptors = new List<Func<InputEventArgs, bool>>();

            // 加载配置或创建默认配。            
            if (!LoadConfig())
            {
                m_Config = InputConfig.CreateDefault();
                RebuildBindingMaps();
                SaveConfig();
            }

            // 启用所有动作组
            foreach (var category in GetAllCategories())
            {
                EnableActionCategory(category);
            }

            Log.Info("Input Manager initialized with {0} bindings.", m_Config.Bindings.Count);
        }

        /// <summary>
        /// 关闭输入管理。        /// </summary>
        internal override void Shutdown()
        {
            SaveConfig();

            m_BindingDict?.Clear();
            m_ActionBindings?.Clear();
            m_EnabledCategories?.Clear();
            m_ActionStates?.Clear();
            m_PreviousActionStates?.Clear();
            m_ActionValues?.Clear();
            m_PreviousActionValues?.Clear();
            m_InputInterceptors?.Clear();

            InputEvent = null;
            ConfigChanged = null;

            Log.Info("Input Manager shutdown.");
        }



        /// <summary>
        /// 游戏框架模块轮询
        /// </summary>
        /// <param name="elapseSeconds">逻辑流逝时。/param>
        /// <param name="realElapseSeconds">真实流逝时。/param>
        internal override void Update(float elapseSeconds, float realElapseSeconds)
        {
            Update();
        }

        /// <summary>
        /// 更新输入检。        /// </summary>
        public void Update()
        {
            if (!InputEnabled)
                return;

            // 处理重绑定超。            
            if (m_IsRebinding && Time.time - m_RebindingStartTime > RebindingTimeout)
            {
                CancelRebinding();
            }

            // 更新前一帧状。           
            UpdatePreviousStates();

            // 检测输。            
            DetectKeyboardInput();
            DetectMouseInput();
            DetectGamepadInput();
            DetectAxisInput();

            // 处理重绑定输。            
            if (m_IsRebinding)
            {
                ProcessRebindingInput();
            }
        }

        /// <summary>
        /// 添加输入绑定
        /// </summary>
        public bool AddBinding(InputBinding binding)
        {
            if (binding == null || !binding.IsValid())
                return false;

            // 检查重复绑。            
            if (!AllowDuplicateBindings && HasConflictingBinding(binding))
                return false;

            m_Config.AddBinding(binding);
            RebuildBindingMaps();

            OnConfigChanged(InputConfigChangedEventArgs.Create(
                InputConfigChangedEventArgs.ChangeType.BindingAdded, binding));

            return true;
        }

        /// <summary>
        /// 移除输入绑定
        /// </summary>
        public bool RemoveBinding(string bindingId)
        {
            var binding = GetBinding(bindingId);
            if (binding == null)
                return false;

            if (m_Config.RemoveBinding(bindingId))
            {
                RebuildBindingMaps();
                OnConfigChanged(InputConfigChangedEventArgs.Create(
                    InputConfigChangedEventArgs.ChangeType.BindingRemoved, binding));
                return true;
            }

            return false;
        }

        /// <summary>
        /// 移除指定动作的所有绑。       
        /// </summary>
        public int RemoveBindings(InputAction action)
        {
            var bindings = GetBindings(action);
            int removedCount = 0;

            foreach (var binding in bindings)
            {
                if (RemoveBinding(binding.id))
                    removedCount++;
            }

            return removedCount;
        }

        /// <summary>
        /// 修改输入绑定
        /// </summary>
        public bool ModifyBinding(string bindingId, InputBinding newBinding)
        {
            if (newBinding == null || !newBinding.IsValid())
                return false;

            var oldBinding = GetBinding(bindingId);
            if (oldBinding == null)
                return false;

            // 检查重复绑。            
            if (!AllowDuplicateBindings && HasConflictingBinding(newBinding, bindingId))
            return false;

            // 更新绑定
            var index = m_Config.Bindings.IndexOf(oldBinding);
            if (index >= 0)
            {
                newBinding.id = bindingId; // 保持相同的ID
                m_Config.Bindings[index] = newBinding;
                RebuildBindingMaps();

                OnConfigChanged(InputConfigChangedEventArgs.Create(
                    InputConfigChangedEventArgs.ChangeType.BindingModified, newBinding));

                return true;
            }

            return false;
        }

        /// <summary>
        /// 获取输入绑定
        /// </summary>
        public InputBinding GetBinding(string bindingId)
        {
            m_BindingDict.TryGetValue(bindingId, out var binding);
            return binding;
        }

        /// <summary>
        /// 获取指定动作的所有绑。        /// </summary>
        public List<InputBinding> GetBindings(InputAction action)
        {
            m_ActionBindings.TryGetValue(action, out var bindings);
            return bindings ?? new List<InputBinding>();
        }

        /// <summary>
        /// 获取指定键位的所有绑。        /// </summary>
        public List<InputBinding> GetBindings(KeyCode keyCode)
        {
            if (m_Config?.Bindings == null)
                return new List<InputBinding>();
                
            return m_Config.Bindings
                .Where(b => b.inputType == InputType.Keyboard && b.primaryKey == keyCode)
                .ToList();
        }

        /// <summary>
        /// 获取指定鼠标按键的所有绑。        /// </summary>
        public List<InputBinding> GetBindings(int mouseButton)
        {
            if (m_Config?.Bindings == null)
                return new List<InputBinding>();
                
            return m_Config.Bindings
                .Where(b => b.inputType == InputType.Mouse && b.mouseButton == mouseButton)
                .ToList();
        }

        /// <summary>
        /// 检查动作是否被触发
        /// </summary>
        public bool IsActionTriggered(InputAction action)
        {
            if (!IsActionEnabled(action))
                return false;

            m_ActionStates.TryGetValue(action, out var current);
            m_PreviousActionStates.TryGetValue(action, out var previous);

            return current && !previous;
        }

        /// <summary>
        /// 检查动作是否正在按。        /// </summary>
        public bool IsActionHeld(InputAction action)
        {
            if (!IsActionEnabled(action))
                return false;

            m_ActionStates.TryGetValue(action, out var state);
            return state;
        }

        /// <summary>
        /// 检查动作是否被释放
        /// </summary>
        public bool IsActionReleased(InputAction action)
        {
            if (!IsActionEnabled(action))
                return false;

            m_ActionStates.TryGetValue(action, out var current);
            m_PreviousActionStates.TryGetValue(action, out var previous);

            return !current && previous;
        }

        /// <summary>
        /// 获取轴输入。        /// </summary>
        public float GetAxisValue(InputAction action)
        {
            if (!IsActionEnabled(action))
                return 0f;

            m_ActionValues.TryGetValue(action, out var value);
            return Mathf.Abs(value) < DeadZone ? 0f : value * InputSensitivity;
        }

        /// <summary>
        /// 获取原始轴输入。        /// </summary>
        public float GetRawAxisValue(InputAction action)
        {
            if (!IsActionEnabled(action))
                return 0f;

            m_ActionValues.TryGetValue(action, out var value);
            return value;
        }

        /// <summary>
        /// 获取向量输入。        /// </summary>
        public Vector2 GetVectorValue(InputAction horizontalAction, InputAction verticalAction)
        {
            var x = GetAxisValue(horizontalAction);
            var y = GetAxisValue(verticalAction);
            return new Vector2(x, y);
        }

        /// <summary>
        /// 开始键位重绑定
        /// </summary>
        public void StartRebinding(InputAction action, Action<InputBinding> onComplete, Action onCancel = null)
        {
            if (m_IsRebinding)
                CancelRebinding();

            m_IsRebinding = true;
            m_CurrentRebindingAction = action;
            m_RebindingCompleteCallback = onComplete;
            m_RebindingCancelCallback = onCancel;
            m_RebindingStartTime = Time.time;

            Log.Info("Started rebinding for action: {0}", action);
        }

        /// <summary>
        /// 取消键位重绑。        /// </summary>
        public void CancelRebinding()
        {
            if (!m_IsRebinding)
                return;

            m_IsRebinding = false;
            m_CurrentRebindingAction = null;

            var cancelCallback = m_RebindingCancelCallback;
            m_RebindingCompleteCallback = null;
            m_RebindingCancelCallback = null;

            cancelCallback?.Invoke();

            Log.Info("Rebinding cancelled.");
        }

        /// <summary>
        /// 保存输入配置
        /// </summary>
        public bool SaveConfig(string filePath = null)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    filePath = Path.Combine(Application.persistentDataPath, DefaultConfigFileName);

                var json = JsonUtility.ToJson(m_Config, true);
                File.WriteAllText(filePath, json);

                Log.Info("Input config saved to: {0}", filePath);
                return true;
            }
            catch (Exception e)
            {
                Log.Error("Failed to save input config: {0}", e.Message);
                return false;
            }
        }

        /// <summary>
        /// 加载输入配置
        /// </summary>
        public bool LoadConfig(string filePath = null)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    filePath = Path.Combine(Application.persistentDataPath, DefaultConfigFileName);

                if (!File.Exists(filePath))
                    return false;

                var json = File.ReadAllText(filePath);
                m_Config = JsonUtility.FromJson<InputConfig>(json);

                if (m_Config == null)
                    return false;

                // 验证配置
                var validation = m_Config.Validate();
                if (!validation.IsValid)
                {
                    Log.Warning("Loaded config has validation errors: {0}", string.Join(", ", validation.Errors));
                }

                RebuildBindingMaps();
                ApplyGlobalSettings();

                OnConfigChanged(InputConfigChangedEventArgs.Create(
                    InputConfigChangedEventArgs.ChangeType.ConfigLoaded));

                Log.Info("Input config loaded from: {0}", filePath);
                return true;
            }
            catch (Exception e)
            {
                Log.Error("Failed to load input config: {0}", e.Message);
                return false;
            }
        }

        /// <summary>
        /// 重置为默认配。        /// </summary>
        public void ResetToDefault()
        {
            m_Config = InputConfig.CreateDefault();
            RebuildBindingMaps();
            ApplyGlobalSettings();

            OnConfigChanged(InputConfigChangedEventArgs.Create(
                InputConfigChangedEventArgs.ChangeType.ConfigReset));

            Log.Info("Input config reset to default.");
        }

        /// <summary>
        /// 导出配置为JSON
        /// </summary>
        public string ExportConfigToJson()
        {
            return JsonUtility.ToJson(m_Config, true);
        }

        /// <summary>
        /// 从JSON导入配置
        /// </summary>
        public bool ImportConfigFromJson(string json)
        {
            try
            {
                var config = JsonUtility.FromJson<InputConfig>(json);
                if (config == null)
                    return false;

                var validation = config.Validate();
                if (!validation.IsValid)
                {
                    Log.Warning("Imported config has validation errors: {0}", string.Join(", ", validation.Errors));
                }

                m_Config = config;
                RebuildBindingMaps();
                ApplyGlobalSettings();

                OnConfigChanged(InputConfigChangedEventArgs.Create(
                    InputConfigChangedEventArgs.ChangeType.ConfigLoaded));

                return true;
            }
            catch (Exception e)
            {
                Log.Error("Failed to import config from JSON: {0}", e.Message);
                return false;
            }
        }

        /// <summary>
        /// 启用输入动作。        /// </summary>
        public void EnableActionCategory(string category)
        {
            if (m_EnabledCategories.Add(category))
            {
                m_Config.SetCategoryEnabled(category, true);
                Log.Debug("Enabled action category: {0}", category);
            }
        }

        /// <summary>
        /// 禁用输入动作。        /// </summary>
        public void DisableActionCategory(string category)
        {
            if (m_EnabledCategories.Remove(category))
            {
                m_Config.SetCategoryEnabled(category, false);
                Log.Debug("Disabled action category: {0}", category);
            }
        }

        /// <summary>
        /// 检查动作组是否启用
        /// </summary>
        public bool IsActionCategoryEnabled(string category)
        {
            return m_EnabledCategories.Contains(category);
        }

        /// <summary>
        /// 获取所有启用的动作。        /// </summary>
        public List<string> GetEnabledActionCategories()
        {
            return m_EnabledCategories.ToList();
        }

        /// <summary>
        /// 设置输入过滤。        /// </summary>
        public void SetInputFilter(Func<InputAction, bool> filter)
        {
            m_InputFilter = filter;
        }

        /// <summary>
        /// 清除输入过滤。        /// </summary>
        public void ClearInputFilter()
        {
            m_InputFilter = null;
        }

        /// <summary>
        /// 添加输入拦截。        /// </summary>
        public void AddInputInterceptor(Func<InputEventArgs, bool> interceptor)
        {
            if (interceptor != null && !m_InputInterceptors.Contains(interceptor))
            {
                m_InputInterceptors.Add(interceptor);
            }
        }

        /// <summary>
        /// 移除输入拦截。        /// </summary>
        public void RemoveInputInterceptor(Func<InputEventArgs, bool> interceptor)
        {
            m_InputInterceptors.Remove(interceptor);
        }

        /// <summary>
        /// 清除所有输入拦截器
        /// </summary>
        public void ClearInputInterceptors()
        {
            m_InputInterceptors.Clear();
        }

        /// <summary>
        /// 获取输入统计信息
        /// </summary>
        public InputStatistics GetStatistics()
        {
            return m_Statistics;
        }

        /// <summary>
        /// 重置输入统计
        /// </summary>
        public void ResetStatistics()
        {
            m_Statistics.Reset();
        }

        // 私有方法

        private void RebuildBindingMaps()
        {
            m_BindingDict.Clear();
            m_ActionBindings.Clear();

            foreach (var binding in m_Config.Bindings)
            {
                m_BindingDict[binding.id] = binding;

                if (!m_ActionBindings.ContainsKey(binding.inputAction))
                    m_ActionBindings[binding.inputAction] = new List<InputBinding>();

                m_ActionBindings[binding.inputAction].Add(binding);
            }
        }

        private void ApplyGlobalSettings()
        {
            var settings = m_Config.GlobalSettings;
            InputSensitivity = settings.InputSensitivity;
            DeadZone = settings.DeadZone;
            AllowDuplicateBindings = settings.AllowDuplicateBindings;
        }

        private bool HasConflictingBinding(InputBinding binding, string excludeBindingId = null)
        {
            return m_Config.Bindings.Any(b =>
                b.id != excludeBindingId &&
                b.inputType == binding.inputType &&
                b.primaryKey == binding.primaryKey &&
                b.mouseButton == binding.mouseButton &&
                ArraysEqual(b.modifierKeys, binding.modifierKeys));
        }

        private bool ArraysEqual(KeyCode[] array1, KeyCode[] array2)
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

        private bool IsActionEnabled(InputAction action)
        {
            if (m_InputFilter != null && !m_InputFilter(action))
                return false;

            var category = action.GetCategory();
            return IsActionCategoryEnabled(category);
        }

        private List<string> GetAllCategories()
        {
            return Enum.GetValues(typeof(InputAction))
                .Cast<InputAction>()
                .Select(a => a.GetCategory())
                .Distinct()
                .ToList();
        }

        private void UpdatePreviousStates()
        {
            m_PreviousActionStates.Clear();
            foreach (var kvp in m_ActionStates)
            {
                m_PreviousActionStates[kvp.Key] = kvp.Value;
            }

            m_PreviousActionValues.Clear();
            foreach (var kvp in m_ActionValues)
            {
                m_PreviousActionValues[kvp.Key] = kvp.Value;
            }
        }

        private void DetectKeyboardInput()
        {
            foreach (var binding in m_Config.Bindings.Where(b => b.inputType == InputType.Keyboard))
            {
                if (!IsActionEnabled(binding.inputAction))
                    continue;

                bool isPressed = Input.GetKey(binding.primaryKey);
                bool wasPressed = m_PreviousActionStates.GetValueOrDefault(binding.inputAction);

                // 检查修饰键
                if (binding.modifierKeys != null && binding.modifierKeys.Length > 0)
                {
                    bool modifierPressed = CheckModifierKeys(binding.modifierKeys);
                    isPressed = isPressed && modifierPressed;
                }

                m_ActionStates[binding.inputAction] = isPressed;

                // 触发事件
                if (isPressed && !wasPressed)
                {
                    OnInputEvent(KeyInputEventArgs.Create(binding.inputAction, InputState.Down, binding.primaryKey,
                        Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl),
                        Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt),
                        Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)));
                }
                else if (!isPressed && wasPressed)
                {
                    OnInputEvent(KeyInputEventArgs.Create(binding.inputAction, InputState.Up, binding.primaryKey));
                }
                else if (isPressed)
                {
                    OnInputEvent(KeyInputEventArgs.Create(binding.inputAction, InputState.Hold, binding.primaryKey));
                }
            }
        }

        private void DetectMouseInput()
        {
            foreach (var binding in m_Config.Bindings.Where(b => b.inputType == InputType.Mouse))
            {
                if (!IsActionEnabled(binding.inputAction))
                    continue;

                bool isPressed = Input.GetMouseButton(binding.mouseButton);
                bool wasPressed = m_PreviousActionStates.GetValueOrDefault(binding.inputAction);

                m_ActionStates[binding.inputAction] = isPressed;

                // 触发事件
                if (isPressed && !wasPressed)
                {
                    OnInputEvent(MouseButtonInputEventArgs.Create(binding.inputAction, InputState.Down,
                        binding.mouseButton, Input.mousePosition));
                }
                else if (!isPressed && wasPressed)
                {
                    OnInputEvent(MouseButtonInputEventArgs.Create(binding.inputAction, InputState.Up,
                        binding.mouseButton, Input.mousePosition));
                }
                else if (isPressed)
                {
                    OnInputEvent(MouseButtonInputEventArgs.Create(binding.inputAction, InputState.Hold,
                        binding.mouseButton, Input.mousePosition));
                }
            }
        }

        private void DetectGamepadInput()
        {
            // 手柄输入检测实。            // 这里可以根据需要实现具体的手柄输入检测逻辑
        }

        private void DetectAxisInput()
        {
            // 确保字典已初始化
            if (m_ActionValues == null || m_PreviousActionValues == null)
                return;
                
            // 轴输入检测实现
            var horizontalValue = Input.GetAxis("Horizontal");
            var verticalValue = Input.GetAxis("Vertical");

            m_ActionValues[InputAction.MoveHorizontal] = horizontalValue;
            m_ActionValues[InputAction.MoveVertical] = verticalValue;

            // 触发轴事件
            if (Mathf.Abs(horizontalValue) > DeadZone)
            {
                OnInputEvent(AxisInputEventArgs.Create(InputAction.MoveHorizontal, "Horizontal",
                    horizontalValue, Input.GetAxisRaw("Horizontal"),
                    horizontalValue - m_PreviousActionValues.GetValueOrDefault(InputAction.MoveHorizontal)));
            }

            if (Mathf.Abs(verticalValue) > DeadZone)
            {
                OnInputEvent(AxisInputEventArgs.Create(InputAction.MoveVertical, "Vertical",
                    verticalValue, Input.GetAxisRaw("Vertical"),
                    verticalValue - m_PreviousActionValues.GetValueOrDefault(InputAction.MoveVertical)));
            }
        }

        private bool CheckModifierKeys(KeyCode[] modifierKeys)
        {
            if (modifierKeys == null || modifierKeys.Length == 0)
                return true;

            foreach (var modifierKey in modifierKeys)
            {
                if (!Input.GetKey(modifierKey))
                    return false;
            }

            return true;
        }

        private void ProcessRebindingInput()
        {
            if (!m_CurrentRebindingAction.HasValue)
                return;

            // 检测键盘输。            
            foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(keyCode))
                {
                    if (keyCode == KeyCode.Escape)
                    {
                        CancelRebinding();
                        return;
                    }

                    var newBinding = InputBinding.CreateKeyboardBinding(
                        m_CurrentRebindingAction.Value,
                        keyCode);
                    newBinding.id = Guid.NewGuid().ToString();

                    CompleteRebinding(newBinding);
                    return;
                }
            }

            // 检测鼠标输。            
            for (int i = 0; i < 3; i++)
            {
                if (Input.GetMouseButtonDown(i))
                {
                    var newBinding = InputBinding.CreateMouseButtonBinding(
                        m_CurrentRebindingAction.Value,
                        i);

                    CompleteRebinding(newBinding);
                    return;
                }
            }
        }

        private void CompleteRebinding(InputBinding newBinding)
        {
            m_IsRebinding = false;
            m_CurrentRebindingAction = null;

            var completeCallback = m_RebindingCompleteCallback;
            m_RebindingCompleteCallback = null;
            m_RebindingCancelCallback = null;

            completeCallback?.Invoke(newBinding);

            Log.Info("Rebinding completed: {0} -> {1}", newBinding.inputAction, newBinding.GetShortDescription());
        }

        private void OnInputEvent(InputEventArgs eventArgs)
        {
            if (eventArgs == null)
                return;

            // 应用拦截。            
            foreach (var interceptor in m_InputInterceptors)
            {
                if (interceptor(eventArgs))
                    return; // 被拦。            }

                // 更新统计信息
                UpdateStatistics(eventArgs);

                // 触发事件
                InputEvent?.Invoke(this, eventArgs);
            }
        }

        private void OnConfigChanged(InputConfigChangedEventArgs eventArgs)
            {
                ConfigChanged?.Invoke(this, eventArgs);
            }

            private void UpdateStatistics(InputEventArgs eventArgs)
            {
                m_Statistics.TotalInputCount++;
                m_Statistics.LastInputTime = Time.time;

                switch (eventArgs)
                {
                    case KeyInputEventArgs _:
                        m_Statistics.KeyInputCount++;
                        break;
                    case MouseButtonInputEventArgs _:
                        m_Statistics.MouseInputCount++;
                        break;
                    case GamepadInputEventArgs _:
                        m_Statistics.GamepadInputCount++;
                        break;
                    case AxisInputEventArgs _:
                        m_Statistics.AxisInputCount++;
                        break;
                }

                // 更新最常用动作
                // 这里可以实现更复杂的统计逻辑
            }
    }

    }

    /// <summary>
    /// 字典扩展方法
    /// </summary>
    public static class DictionaryExtensions
    {
        public static TValue GetValueOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue = default)
        {
            return dictionary.TryGetValue(key, out var value) ? value : defaultValue;
        }
    }

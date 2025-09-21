using UnityEngine;
using GameFramework;
using UnityGameFramework.Runtime;

namespace GameFramework
{
    /// <summary>
    /// 输入组件
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Star Force/Input")]
    public sealed class InputComponent : GameFrameworkComponent
    {
        [SerializeField]
        private bool m_EnableInputOnStart = true;
        
        [SerializeField]
        private float m_InputSensitivity = 1.0f;
        
        [SerializeField]
        private float m_DeadZone = 0.1f;
        
        [SerializeField]
        private bool m_AllowDuplicateBindings = false;
        
        [SerializeField]
        private string m_ConfigFileName = "InputConfig.json";
        
        [SerializeField]
        private bool m_LoadConfigOnStart = true;
        
        [SerializeField]
        private bool m_SaveConfigOnQuit = true;
        
        [SerializeField]
        private bool m_ResetToDefaultIfLoadFails = true;
        
        [SerializeField]
        private bool m_EnableDebugLog = false;
        
        private IInputManager m_InputManager;
        
        /// <summary>
        /// 输入管理器
        /// </summary>
        internal IInputManager InputManager
        {
            get
            {
                return m_InputManager;
            }
        }
        
        /// <summary>
        /// 输入是否启用
        /// </summary>
        public bool InputEnabled
        {
            get
            {
                return m_InputManager?.InputEnabled ?? false;
            }
            set
            {
                if (m_InputManager != null)
                {
                    m_InputManager.InputEnabled = value;
                }
            }
        }
        
        /// <summary>
        /// 输入灵敏。        /// </summary>
        public float InputSensitivity
        {
            get
            {
                return m_InputManager?.InputSensitivity ?? m_InputSensitivity;
            }
            set
            {
                m_InputSensitivity = value;
                if (m_InputManager != null)
                {
                    m_InputManager.InputSensitivity = value;
                }
            }
        }
        
        /// <summary>
        /// 死区阈。        /// </summary>
        public float DeadZone
        {
            get
            {
                return m_InputManager?.DeadZone ?? m_DeadZone;
            }
            set
            {
                m_DeadZone = value;
                if (m_InputManager != null)
                {
                    m_InputManager.DeadZone = value;
                }
            }
        }
        
        /// <summary>
        /// 是否允许重复绑定
        /// </summary>
        public bool AllowDuplicateBindings
        {
            get
            {
                return m_InputManager?.AllowDuplicateBindings ?? m_AllowDuplicateBindings;
            }
            set
            {
                m_AllowDuplicateBindings = value;
                if (m_InputManager != null)
                {
                    m_InputManager.AllowDuplicateBindings = value;
                }
            }
        }
        
        /// <summary>
        /// 是否正在重绑。        /// </summary>
        public bool IsRebinding
        {
            get
            {
                return m_InputManager?.IsRebinding ?? false;
            }
        }
        
        /// <summary>
        /// 当前重绑定的动作
        /// </summary>
        public InputAction? CurrentRebindingAction
        {
            get
            {
                return m_InputManager?.CurrentRebindingAction;
            }
        }

        protected override void Awake()
        {
            base.Awake();
            
            m_InputManager = GameFrameworkEntry.GetModule<InputManager>();
            if (m_InputManager == null)
            {
                Log.Fatal("Input manager is invalid.");
                return;
            }
        }
        
        private void Start()
        {
            // 应用初始设置
            m_InputManager.InputSensitivity = m_InputSensitivity;
            m_InputManager.DeadZone = m_DeadZone;
            m_InputManager.AllowDuplicateBindings = m_AllowDuplicateBindings;
            
            // 加载配置
            if (m_LoadConfigOnStart)
            {
                if (!m_InputManager.LoadConfig(m_ConfigFileName))
                {
                    if (m_ResetToDefaultIfLoadFails)
                    {
                        Log.Warning("Failed to load input config, using default settings.");
                        m_InputManager.ResetToDefault();
                    }
                }
            }
            
            // 启用输入
            if (m_EnableInputOnStart)
            {
                m_InputManager.InputEnabled = true;
            }
            
            // 订阅事件
            if (m_EnableDebugLog)
            {
                m_InputManager.InputEvent += OnInputEvent;
                m_InputManager.ConfigChanged += OnConfigChanged;
            }
            
            Log.Info("Input component started.");
        }
        
        private void OnApplicationQuit()
        {
            if (m_SaveConfigOnQuit && m_InputManager != null)
            {
                m_InputManager.SaveConfig(m_ConfigFileName);
            }
        }
        
        private void OnApplicationPause(bool pauseStatus)
        {
            if (m_InputManager != null)
            {
                m_InputManager.InputEnabled = !pauseStatus;
            }
        }
        
        private void OnApplicationFocus(bool hasFocus)
        {
            if (m_InputManager != null)
            {
                m_InputManager.InputEnabled = hasFocus;
            }
        }
        
        private void OnDestroy()
        {
            if (m_InputManager != null)
            {
                m_InputManager.InputEvent -= OnInputEvent;
                m_InputManager.ConfigChanged -= OnConfigChanged;
            }
        }
        
        /// <summary>
        /// 检查动作是否被触发
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否被触。/returns>
        public bool IsActionTriggered(InputAction action)
        {
            return m_InputManager?.IsActionTriggered(action) ?? false;
        }
        
        /// <summary>
        /// 检查动作是否正在按。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否正在按住</returns>
        public bool IsActionHeld(InputAction action)
        {
            return m_InputManager?.IsActionHeld(action) ?? false;
        }
        
        /// <summary>
        /// 检查动作是否被释放
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>是否被释。/returns>
        public bool IsActionReleased(InputAction action)
        {
            return m_InputManager?.IsActionReleased(action) ?? false;
        }
        
        /// <summary>
        /// 获取轴输入。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>轴。/returns>
        public float GetAxisValue(InputAction action)
        {
            return m_InputManager?.GetAxisValue(action) ?? 0f;
        }
        
        /// <summary>
        /// 获取原始轴输入。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>原始轴。/returns>
        public float GetRawAxisValue(InputAction action)
        {
            return m_InputManager?.GetRawAxisValue(action) ?? 0f;
        }
        
        /// <summary>
        /// 获取向量输入。        /// </summary>
        /// <param name="horizontalAction">水平动作</param>
        /// <param name="verticalAction">垂直动作</param>
        /// <returns>向量。/returns>
        public Vector2 GetVectorValue(InputAction horizontalAction, InputAction verticalAction)
        {
            return m_InputManager?.GetVectorValue(horizontalAction, verticalAction) ?? Vector2.zero;
        }
        
        /// <summary>
        /// 获取移动输入向量
        /// </summary>
        /// <returns>移动向量</returns>
        public Vector2 GetMoveVector()
        {
            return GetVectorValue(InputAction.MoveLeft, InputAction.MoveForward);
        }
        
        /// <summary>
        /// 获取WASD移动输入向量
        /// </summary>
        /// <returns>移动向量</returns>
        public Vector2 GetWASDVector()
        {
            float horizontal = 0f;
            float vertical = 0f;
            
            if (IsActionHeld(InputAction.MoveLeft))
                horizontal -= 1f;
            if (IsActionHeld(InputAction.MoveRight))
                horizontal += 1f;
            if (IsActionHeld(InputAction.MoveBackward))
                vertical -= 1f;
            if (IsActionHeld(InputAction.MoveForward))
                vertical += 1f;
                
            return new Vector2(horizontal, vertical).normalized;
        }
        
        /// <summary>
        /// 添加输入绑定
        /// </summary>
        /// <param name="binding">输入绑定</param>
        /// <returns>是否添加成功</returns>
        public bool AddBinding(InputBinding binding)
        {
            return m_InputManager?.AddBinding(binding) ?? false;
        }
        
        /// <summary>
        /// 移除输入绑定
        /// </summary>
        /// <param name="bindingId">绑定ID</param>
        /// <returns>是否移除成功</returns>
        public bool RemoveBinding(string bindingId)
        {
            return m_InputManager?.RemoveBinding(bindingId) ?? false;
        }
        
        /// <summary>
        /// 获取输入绑定
        /// </summary>
        /// <param name="bindingId">绑定ID</param>
        /// <returns>输入绑定</returns>
        public InputBinding GetBinding(string bindingId)
        {
            return m_InputManager?.GetBinding(bindingId);
        }
        
        /// <summary>
        /// 获取指定动作的所有绑。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>绑定列表</returns>
        public System.Collections.Generic.List<InputBinding> GetBindings(InputAction action)
        {
            return m_InputManager?.GetBindings(action) ?? new System.Collections.Generic.List<InputBinding>();
        }
        
        /// <summary>
        /// 开始键位重绑定
        /// </summary>
        /// <param name="action">要重绑定的动。/param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="onCancel">取消回调</param>
        public void StartRebinding(InputAction action, System.Action<InputBinding> onComplete, System.Action onCancel = null)
        {
            m_InputManager?.StartRebinding(action, onComplete, onCancel);
        }
        
        /// <summary>
        /// 取消键位重绑。        /// </summary>
        public void CancelRebinding()
        {
            m_InputManager?.CancelRebinding();
        }
        
        /// <summary>
        /// 保存输入配置
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否保存成功</returns>
        public bool SaveConfig(string filePath = null)
        {
            return m_InputManager?.SaveConfig(filePath ?? m_ConfigFileName) ?? false;
        }
        
        /// <summary>
        /// 加载输入配置
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否加载成功</returns>
        public bool LoadConfig(string filePath = null)
        {
            return m_InputManager?.LoadConfig(filePath ?? m_ConfigFileName) ?? false;
        }
        
        /// <summary>
        /// 重置为默认配。        /// </summary>
        public void ResetToDefault()
        {
            m_InputManager?.ResetToDefault();
        }
        
        /// <summary>
        /// 启用输入动作。        /// </summary>
        /// <param name="category">动作分类</param>
        public void EnableActionCategory(string category)
        {
            m_InputManager?.EnableActionCategory(category);
        }
        
        /// <summary>
        /// 禁用输入动作。        /// </summary>
        /// <param name="category">动作分类</param>
        public void DisableActionCategory(string category)
        {
            m_InputManager?.DisableActionCategory(category);
        }
        
        /// <summary>
        /// 检查动作组是否启用
        /// </summary>
        /// <param name="category">动作分类</param>
        /// <returns>是否启用</returns>
        public bool IsActionCategoryEnabled(string category)
        {
            return m_InputManager?.IsActionCategoryEnabled(category) ?? false;
        }
        
        /// <summary>
        /// 获取输入统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        public InputStatistics GetStatistics()
        {
            return m_InputManager?.GetStatistics();
        }
        
        /// <summary>
        /// 重置输入统计
        /// </summary>
        public void ResetStatistics()
        {
            m_InputManager?.ResetStatistics();
        }
        
        /// <summary>
        /// 设置输入过滤。        /// </summary>
        /// <param name="filter">过滤器函。/param>
        public void SetInputFilter(System.Func<InputAction, bool> filter)
        {
            m_InputManager?.SetInputFilter(filter);
        }
        
        /// <summary>
        /// 清除输入过滤。        /// </summary>
        public void ClearInputFilter()
        {
            m_InputManager?.ClearInputFilter();
        }
        
        /// <summary>
        /// 添加输入拦截。        /// </summary>
        /// <param name="interceptor">拦截器函。/param>
        public void AddInputInterceptor(System.Func<InputEventArgs, bool> interceptor)
        {
            m_InputManager?.AddInputInterceptor(interceptor);
        }
        
        /// <summary>
        /// 移除输入拦截。        /// </summary>
        /// <param name="interceptor">拦截器函。/param>
        public void RemoveInputInterceptor(System.Func<InputEventArgs, bool> interceptor)
        {
            m_InputManager?.RemoveInputInterceptor(interceptor);
        }
        
        /// <summary>
        /// 清除所有输入拦截器
        /// </summary>
        public void ClearInputInterceptors()
        {
            m_InputManager?.ClearInputInterceptors();
        }
        
        private void OnInputEvent(object sender, InputEventArgs e)
        {
            if (m_EnableDebugLog)
            {
                Log.Debug("Input Event: {0} - {1} - {2}", e.Action, e.State, e.Timestamp);
            }
        }
        
        private void OnConfigChanged(object sender, InputConfigChangedEventArgs e)
        {
            if (m_EnableDebugLog)
            {
                Log.Debug("Input Config Changed: {0}", e.Type);
            }
        }
    }
}

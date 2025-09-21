using System;

namespace GameFramework
{
    /// <summary>
    /// 输入动作类型枚举
    /// </summary>
    public enum InputAction : byte
    {
        /// <summary>
        /// 无动。        /// </summary>
        None = 0,

        // 移动相关
        /// <summary>
        /// 向前移动
        /// </summary>
        MoveForward = 1,
        
        /// <summary>
        /// 向后移动
        /// </summary>
        MoveBackward = 2,
        
        /// <summary>
        /// 向左移动
        /// </summary>
        MoveLeft = 3,
        
        /// <summary>
        /// 向右移动
        /// </summary>
        MoveRight = 4,
        
        /// <summary>
        /// 跳跃
        /// </summary>
        Jump = 5,
        
        /// <summary>
        /// 冲刺
        /// </summary>
        Sprint = 6,
        
        /// <summary>
        /// 蹲下
        /// </summary>
        Crouch = 7,
        
        /// <summary>
        /// 水平移动。        /// </summary>
        MoveHorizontal = 8,
        
        /// <summary>
        /// 垂直移动。        /// </summary>
        MoveVertical = 9,

        // 战斗相关
        /// <summary>
        /// 主要攻击
        /// </summary>
        PrimaryAttack = 10,
        
        /// <summary>
        /// 次要攻击
        /// </summary>
        SecondaryAttack = 11,
        
        /// <summary>
        /// 重装弹药
        /// </summary>
        Reload = 12,
        
        /// <summary>
        /// 瞄准
        /// </summary>
        Aim = 13,
        
        /// <summary>
        /// 格挡
        /// </summary>
        Block = 14,
        
        /// <summary>
        /// 武器切换
        /// </summary>
        WeaponSwitch = 15,

        // 交互相关
        /// <summary>
        /// 交互/使用
        /// </summary>
        Interact = 20,
        
        /// <summary>
        /// 拾取物品
        /// </summary>
        PickUp = 21,
        
        /// <summary>
        /// 丢弃物品
        /// </summary>
        Drop = 22,
        
        /// <summary>
        /// 使用物品
        /// </summary>
        UseItem = 23,

        // UI相关
        /// <summary>
        /// 打开菜单
        /// </summary>
        OpenMenu = 30,
        
        /// <summary>
        /// 打开背包
        /// </summary>
        OpenInventory = 31,
        
        /// <summary>
        /// 打开地图
        /// </summary>
        OpenMap = 32,
        
        /// <summary>
        /// 确认
        /// </summary>
        Confirm = 33,
        
        /// <summary>
        /// 取消
        /// </summary>
        Cancel = 34,
        
        /// <summary>
        /// 暂停游戏
        /// </summary>
        Pause = 35,
        
        /// <summary>
        /// 打开设置
        /// </summary>
        OpenSettings = 36,
        
        /// <summary>
        /// 向上导航
        /// </summary>
        NavigateUp = 37,
        
        /// <summary>
        /// 向下导航
        /// </summary>
        NavigateDown = 38,
        
        /// <summary>
        /// 向左导航
        /// </summary>
        NavigateLeft = 39,
        
        /// <summary>
        /// 向右导航
        /// </summary>
        NavigateRight = 40,

        // 相机控制
        /// <summary>
        /// 相机水平旋转
        /// </summary>
        CameraHorizontal = 45,
        
        /// <summary>
        /// 相机垂直旋转
        /// </summary>
        CameraVertical = 46,
        
        /// <summary>
        /// 相机缩放
        /// </summary>
        CameraZoom = 47,
        
        /// <summary>
        /// 相机放大
        /// </summary>
        CameraZoomIn = 48,
        
        /// <summary>
        /// 相机缩小
        /// </summary>
        CameraZoomOut = 49,
        
        /// <summary>
        /// 相机重置
        /// </summary>
        CameraReset = 50,

        // 快捷。        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey1 = 55,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey2 = 56,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey3 = 57,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey4 = 58,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey5 = 59,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey6 = 60,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey7 = 61,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey8 = 62,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey9 = 63,
        
        /// <summary>
        /// 快捷。
        /// </summary>
        Hotkey0 = 64,
        
        // 功能。        /// <summary>
        /// 快速保。        /// </summary>
        QuickSave = 65,
        
        /// <summary>
        /// 快速加。        /// </summary>
        QuickLoad = 66,
        
        /// <summary>
        /// 截图
        /// </summary>
        Screenshot = 67,
        
        /// <summary>
        /// 控制。        /// </summary>
        Console = 68,

        // 自定义动作（可扩展）
        /// <summary>
        /// 自定义动。
        /// </summary>
        Custom1 = 100,
        
        /// <summary>
        /// 自定义动。
        /// </summary>
        Custom2 = 101,
        
        /// <summary>
        /// 自定义动。
        /// </summary>
        Custom3 = 102,
        
        /// <summary>
        /// 自定义动。
        /// </summary>
        Custom4 = 103,
        
        /// <summary>
        /// 自定义动。
        /// </summary>
        Custom5 = 104,
    }

    /// <summary>
    /// 输入动作扩展方法
    /// </summary>
    public static class InputActionExtensions
    {
        /// <summary>
        /// 获取输入动作的显示名。        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>显示名称</returns>
        public static string GetDisplayName(this InputAction action)
        {
            return action switch
            {
                InputAction.MoveForward => "向前移动",
                InputAction.MoveBackward => "向后移动",
                InputAction.MoveLeft => "向左移动",
                InputAction.MoveRight => "向右移动",
                InputAction.MoveHorizontal => "水平移动",
                InputAction.MoveVertical => "垂直移动",
                InputAction.Jump => "跳跃",
                InputAction.Sprint => "冲刺",
                InputAction.Crouch => "蹲下",
                InputAction.PrimaryAttack => "主要攻击",
                InputAction.SecondaryAttack => "次要攻击",
                InputAction.Reload => "重装弹药",
                InputAction.Aim => "瞄准",
                InputAction.Block => "格挡",
                InputAction.WeaponSwitch => "武器切换",
                InputAction.Interact => "交互",
                InputAction.PickUp => "拾取",
                InputAction.Drop => "丢弃",
                InputAction.UseItem => "使用物品",
                InputAction.OpenMenu => "打开菜单",
                InputAction.OpenInventory => "打开背包",
                InputAction.OpenMap => "打开地图",
                InputAction.Confirm => "确认",
                InputAction.Cancel => "取消",
                InputAction.Pause => "暂停",
                InputAction.OpenSettings => "打开设置",
                InputAction.NavigateUp => "向上导航",
                InputAction.NavigateDown => "向下导航",
                InputAction.NavigateLeft => "向左导航",
                InputAction.NavigateRight => "向右导航",
                InputAction.CameraHorizontal => "相机水平",
                InputAction.CameraVertical => "相机垂直",
                InputAction.CameraZoom => "相机缩放",
                InputAction.CameraZoomIn => "相机放大",
                InputAction.CameraZoomOut => "相机缩小",
                InputAction.CameraReset => "相机重置",
                InputAction.Hotkey1 => "快捷键1",
                InputAction.Hotkey2 => "快捷键2",
                InputAction.Hotkey3 => "快捷键3",
                InputAction.Hotkey4 => "快捷键4",
                InputAction.Hotkey5 => "快捷键5",
                InputAction.Hotkey6 => "快捷键6",
                InputAction.Hotkey7 => "快捷键7",
                InputAction.Hotkey8 => "快捷键8",
                InputAction.Hotkey9 => "快捷键9",
                InputAction.Hotkey0 => "快捷键0",
                InputAction.QuickSave => "快速保存",
                InputAction.QuickLoad => "快速加载",
                InputAction.Screenshot => "截图",
                InputAction.Console => "控制台",
                _ => action.ToString()
            };
        }

        /// <summary>
        /// 获取输入动作的分类
        /// </summary>
        /// <param name="action">输入动作</param>
        /// <returns>分类名称</returns>
        public static string GetCategory(this InputAction action)
        {
            return action switch
            {
                >= InputAction.MoveForward and <= InputAction.MoveVertical => "移动",
                >= InputAction.PrimaryAttack and <= InputAction.WeaponSwitch => "战斗",
                >= InputAction.Interact and <= InputAction.UseItem => "交互",
                >= InputAction.OpenMenu and <= InputAction.NavigateRight => "界面",
                >= InputAction.CameraHorizontal and <= InputAction.CameraReset => "相机",
                >= InputAction.Hotkey1 and <= InputAction.Hotkey0 => "快捷键",
                >= InputAction.QuickSave and <= InputAction.Console => "功能",
                >= InputAction.Custom1 and <= InputAction.Custom5 => "自定义",
                _ => "其他"
            };
        }
    }
}

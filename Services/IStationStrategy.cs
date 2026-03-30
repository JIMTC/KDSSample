using System;
using KDSSample.Controls;

namespace KDSSample.Services
{
    /// <summary>
    /// Strategy Pattern: 定義前台/後台站點的操作行為差異
    /// - BackendStationStrategy : 鍵盤操作，進入 inline edit 模式
    /// - FrontendStationStrategy: 觸碰螢幕，卡片內直接點選品項 + Print/Complete 按鈕
    /// </summary>
    public interface IStationStrategy
    {
        /// <summary>是否為鍵盤操作模式（Backend = true, Frontend = false）</summary>
        bool IsKeyboardMode { get; }

        /// <summary>對每張剛建立的 OrderCardControl 進行模式專屬設定</summary>
        void ConfigureCard(OrderCardControl card, Action<int> onPrint, Action<int> onComplete);
    }
}

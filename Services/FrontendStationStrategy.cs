using System;
using KDSSample.Controls;

namespace KDSSample.Services
{
    /// <summary>前台站點策略：觸碰螢幕，啟用卡片觸碰模式與 Print/Complete 按鈕</summary>
    public class FrontendStationStrategy : IStationStrategy
    {
        public bool IsKeyboardMode => false;

        public void ConfigureCard(OrderCardControl card, Action<int> onPrint, Action<int> onComplete)
        {
            card.EnableFrontendMode();
            card.PrintRequested    += (_, __) => onPrint(card.HomeIndex);
            card.CompleteRequested += (_, __) => onComplete(card.HomeIndex);
        }
    }
}

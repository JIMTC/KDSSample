using System;
using KDSSample.Controls;

namespace KDSSample.Services
{
    /// <summary>後台站點策略：鍵盤驅動，不在卡片上顯示觸碰按鈕</summary>
    public class BackendStationStrategy : IStationStrategy
    {
        public bool IsKeyboardMode => true;

        public void ConfigureCard(OrderCardControl card, Action<int> onPrint, Action<int> onComplete)
        {
            // Backend 仰賴鍵盤與 inline edit，卡片本身無需額外設定
        }
    }
}

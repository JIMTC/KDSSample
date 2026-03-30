using System.Drawing;

namespace KDSSample.Presentation.ViewModels
{
    public class OrderItemViewModel
    {
        public string ProductName { get; set; }

        public string Modifiers { get; set; }

        public string StatusMarker { get; set; }

        public bool IsPrintableDone { get; set; }

        public Color TextColor { get; set; }

        public Color ModifierColor { get; set; }

        public bool IsStrikethrough { get; set; }
    }
}

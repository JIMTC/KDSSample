using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KDSSample.Controls
{
    public enum ToastNotificationKind
    {
        Success,
        Error
    }

    public enum ToastNotificationTheme
    {
        Light,
        Dark
    }

    public class ToastNotificationControl : Control
    {
        private const int MinToastWidth = 300;
        private const int MaxToastWidth = 640;
        private const int ToastHeight = 52;
        private const int CornerRadius = 12;
        private const int IconSize = 20;
        private const int HorizontalPadding = 16;
        private const int IconTextGap = 12;
        private const int ShadowOffset = 3;
        private const int ContentHorizontalInset = 4;
        private const int TextSafetyPadding = 2;

        private string _messageText = string.Empty;
        private ToastNotificationKind _notificationKind = ToastNotificationKind.Success;
        private ToastNotificationTheme _notificationTheme = ToastNotificationTheme.Light;

        public ToastNotificationControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(58, 58, 58);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Size = new Size(MinToastWidth, ToastHeight);
            Visible = false;
            TabStop = false;
        }

        public string MessageText
        {
            get => _messageText;
            set
            {
                var nextValue = value ?? string.Empty;
                if (string.Equals(_messageText, nextValue, StringComparison.Ordinal))
                {
                    return;
                }

                _messageText = nextValue;
                UpdateToastSize();
                Invalidate();
            }
        }

        public ToastNotificationKind NotificationKind
        {
            get => _notificationKind;
            set
            {
                if (_notificationKind == value)
                {
                    return;
                }

                _notificationKind = value;
                Invalidate();
            }
        }

        public ToastNotificationTheme NotificationTheme
        {
            get => _notificationTheme;
            set
            {
                if (_notificationTheme == value)
                {
                    return;
                }

                _notificationTheme = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var palette = ResolvePalette();

            var shadowBounds = new Rectangle(2, ShadowOffset, Width - 4, Height - ShadowOffset - 2);
            var toastBounds = new Rectangle(0, 0, Width - 4, Height - ShadowOffset - 1);

            using (var shadowPath = CreateRoundedRectangle(shadowBounds, CornerRadius))
            using (var toastPath = CreateRoundedRectangle(toastBounds, CornerRadius))
            using (var shadowBrush = new SolidBrush(palette.ShadowColor))
            using (var toastBrush = new SolidBrush(palette.BackgroundColor))
            using (var borderPen = new Pen(palette.BorderColor))
            {
                e.Graphics.FillPath(shadowBrush, shadowPath);
                e.Graphics.FillPath(toastBrush, toastPath);
                e.Graphics.DrawPath(borderPen, toastPath);
            }

            var contentY = toastBounds.Top + (toastBounds.Height - IconSize) / 2;
            var iconBounds = new Rectangle(toastBounds.Left + HorizontalPadding, contentY, IconSize, IconSize);
            DrawStatusIcon(e.Graphics, iconBounds, palette);

            var textLeft = iconBounds.Right + IconTextGap;
            var textBounds = new Rectangle(textLeft, toastBounds.Top, toastBounds.Right - textLeft - HorizontalPadding, toastBounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                _messageText,
                Font,
                textBounds,
                palette.TextColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void UpdateToastSize()
        {
            var text = string.IsNullOrWhiteSpace(_messageText) ? " " : _messageText;
            var maxTextWidth = Math.Max(
                1,
                MaxToastWidth - ContentHorizontalInset - HorizontalPadding - IconSize - IconTextGap - HorizontalPadding - TextSafetyPadding);

            var measured = TextRenderer.MeasureText(
                text,
                Font,
                new Size(maxTextWidth, ToastHeight),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

            var width = ContentHorizontalInset + HorizontalPadding + IconSize + IconTextGap + measured.Width + HorizontalPadding + TextSafetyPadding;
            Width = Math.Max(MinToastWidth, Math.Min(MaxToastWidth, width));
            Height = ToastHeight;
        }

        private void DrawStatusIcon(Graphics graphics, Rectangle bounds, ToastPalette palette)
        {
            using (var fillBrush = new SolidBrush(palette.IconFillColor))
            using (var borderPen = new Pen(palette.IconBorderColor, 1.4f))
            using (var symbolPen = new Pen(palette.IconSymbolColor, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            })
            {
                graphics.FillEllipse(fillBrush, bounds);
                graphics.DrawEllipse(borderPen, bounds);

                if (_notificationKind == ToastNotificationKind.Success)
                {
                    var p1 = new Point(bounds.Left + 5, bounds.Top + 10);
                    var p2 = new Point(bounds.Left + 9, bounds.Top + 14);
                    var p3 = new Point(bounds.Left + 15, bounds.Top + 7);
                    graphics.DrawLines(symbolPen, new[] { p1, p2, p3 });
                    return;
                }

                graphics.DrawLine(symbolPen, bounds.Left + 6, bounds.Top + 6, bounds.Right - 6, bounds.Bottom - 6);
                graphics.DrawLine(symbolPen, bounds.Right - 6, bounds.Top + 6, bounds.Left + 6, bounds.Bottom - 6);
            }
        }

        private ToastPalette ResolvePalette()
        {
            if (_notificationTheme == ToastNotificationTheme.Dark)
            {
                if (_notificationKind == ToastNotificationKind.Error)
                {
                    return new ToastPalette(
                        Color.FromArgb(49, 52, 56),
                        Color.FromArgb(49, 52, 56),
                        Color.FromArgb(60, 64, 68),
                        Color.White,
                        Color.FromArgb(255, 228, 225),
                        Color.FromArgb(255, 129, 112),
                        Color.FromArgb(255, 114, 96),
                        Color.FromArgb(22, 0, 0, 0));
                }

                return new ToastPalette(
                    Color.FromArgb(49, 52, 56),
                    Color.FromArgb(49, 52, 56),
                    Color.FromArgb(60, 64, 68),
                    Color.White,
                    Color.FromArgb(211, 245, 226),
                    Color.FromArgb(84, 196, 124),
                    Color.FromArgb(49, 173, 95),
                    Color.FromArgb(22, 0, 0, 0));
            }

            if (_notificationKind == ToastNotificationKind.Error)
            {
                return new ToastPalette(
                    Color.White,
                    Color.White,
                    Color.FromArgb(228, 232, 236),
                    Color.FromArgb(58, 58, 58),
                    Color.FromArgb(255, 238, 235),
                    Color.FromArgb(244, 122, 103),
                    Color.FromArgb(229, 95, 76),
                    Color.FromArgb(28, 0, 0, 0));
            }

            return new ToastPalette(
                Color.White,
                Color.White,
                Color.FromArgb(228, 232, 236),
                Color.FromArgb(58, 58, 58),
                Color.FromArgb(211, 245, 226),
                Color.FromArgb(84, 196, 124),
                Color.FromArgb(49, 173, 95),
                Color.FromArgb(28, 0, 0, 0));
        }

        private sealed class ToastPalette
        {
            public ToastPalette(
                Color backgroundColor,
                Color surfaceColor,
                Color borderColor,
                Color textColor,
                Color iconFillColor,
                Color iconBorderColor,
                Color iconSymbolColor,
                Color shadowColor)
            {
                BackgroundColor = backgroundColor;
                SurfaceColor = surfaceColor;
                BorderColor = borderColor;
                TextColor = textColor;
                IconFillColor = iconFillColor;
                IconBorderColor = iconBorderColor;
                IconSymbolColor = iconSymbolColor;
                ShadowColor = shadowColor;
            }

            public Color BackgroundColor { get; }

            public Color SurfaceColor { get; }

            public Color BorderColor { get; }

            public Color TextColor { get; }

            public Color IconFillColor { get; }

            public Color IconBorderColor { get; }

            public Color IconSymbolColor { get; }

            public Color ShadowColor { get; }
        }

        private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            var diameter = radius * 2;

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
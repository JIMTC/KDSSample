using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace KDSSample.Controls
{
    /// <summary>
    /// 專為 OrderCardControl 列印按鈕設計的自繪按鈕。
    /// 完全自行繪製，不繼承 MaterialButton，因此不會出現 Material 的藍色焦點框。
    /// </summary>
    public class PrintButton : Control
    {
        // ── 私有狀態 ──────────────────────────────────────────────────────
        private Color _surfaceColor = Color.FromArgb(244, 245, 247);
        private Color _surfaceHoverColor = Color.Empty;
        private Color _outlineColor = Color.FromArgb(202, 209, 215);
        private Color _outlineHoverColor = Color.Empty;
        private Color _contentColor = Color.FromArgb(112, 112, 112);
        private Color _contentHoverColor = Color.Empty;
        private Color _iconColor = Color.Empty;
        private Color _iconHoverColor = Color.Empty;
        private int _outlineRadius = 8;
        private int _outlineWidth = 1;
        private int _contentGap = 4;
        private Image _icon;
        private bool _isHovered;
        private bool _isPressed;

        // ── 屬性 ──────────────────────────────────────────────────────────
        public Color SurfaceColor
        {
            get => _surfaceColor;
            set { if (_surfaceColor == value) return; _surfaceColor = value; Invalidate(); }
        }

        public Color SurfaceHoverColor
        {
            get => _surfaceHoverColor;
            set { if (_surfaceHoverColor == value) return; _surfaceHoverColor = value; Invalidate(); }
        }

        public Color OutlineColor
        {
            get => _outlineColor;
            set { if (_outlineColor == value) return; _outlineColor = value; Invalidate(); }
        }

        public Color OutlineHoverColor
        {
            get => _outlineHoverColor;
            set { if (_outlineHoverColor == value) return; _outlineHoverColor = value; Invalidate(); }
        }

        public Color ContentColor
        {
            get => _contentColor;
            set { if (_contentColor == value) return; _contentColor = value; Invalidate(); }
        }

        public Color ContentHoverColor
        {
            get => _contentHoverColor;
            set { if (_contentHoverColor == value) return; _contentHoverColor = value; Invalidate(); }
        }

        public Color IconColor
        {
            get => _iconColor;
            set { if (_iconColor == value) return; _iconColor = value; Invalidate(); }
        }

        public Color IconHoverColor
        {
            get => _iconHoverColor;
            set { if (_iconHoverColor == value) return; _iconHoverColor = value; Invalidate(); }
        }

        public int OutlineRadius
        {
            get => _outlineRadius;
            set { var v = value < 0 ? 0 : value; if (_outlineRadius == v) return; _outlineRadius = v; UpdateRegion(); Invalidate(); }
        }

        public int OutlineWidth
        {
            get => _outlineWidth;
            set { var v = value < 1 ? 1 : value; if (_outlineWidth == v) return; _outlineWidth = v; Invalidate(); }
        }

        public int ContentGap
        {
            get => _contentGap;
            set { var v = value < 0 ? 0 : value; if (_contentGap == v) return; _contentGap = v; Invalidate(); }
        }

        public Image Icon
        {
            get => _icon;
            set { if (_icon == value) return; _icon = value; Invalidate(); }
        }

        // ── 建構子 ────────────────────────────────────────────────────────
        public PrintButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.DoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            TabStop = false;
            Cursor = Cursors.Hand;
        }

        // ── 事件覆寫 ──────────────────────────────────────────────────────
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRegion();
        }

        // 不處理鍵盤焦點，完全阻止預設焦點框
        protected override bool IsInputKey(Keys keyData) => false;
        protected override void OnGotFocus(EventArgs e) { /* 刻意不呼叫 base，避免繪製焦點框 */ }
        protected override void OnLostFocus(EventArgs e) { /* 刻意不呼叫 base */ }

        // ── 繪製 ──────────────────────────────────────────────────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // 決定本次使用的顏色
            var surfaceColor = (_isHovered && !_surfaceHoverColor.IsEmpty) ? _surfaceHoverColor : _surfaceColor;
            var contentColor = (_isHovered && !_contentHoverColor.IsEmpty) ? _contentHoverColor : _contentColor;
            var iconColor    = (_isHovered && !_iconHoverColor.IsEmpty)    ? _iconHoverColor    : _iconColor;
            var outlineColor = (_isHovered && !_outlineHoverColor.IsEmpty) ? _outlineHoverColor : _outlineColor;

            // 輕微下壓效果
            if (_isPressed)
                surfaceColor = ControlPaint.Dark(surfaceColor, 0.05f);

            // 填充背景（與 Region 相同的路徑，完全覆蓋 Region 內所有像素）
            var surfaceRect = new Rectangle(0, 0, Width, Height);
            using (var path = CreateRoundedPath(surfaceRect, _outlineRadius))
            using (var brush = new SolidBrush(surfaceColor))
            {
                g.FillPath(brush, path);
            }

            // 繪製圖示與文字
            DrawContent(g, contentColor, iconColor.IsEmpty ? contentColor : iconColor);

            // 繪製外框
            DrawOutline(g, outlineColor);
        }

        private void DrawContent(Graphics g, Color contentColor, Color iconColor)
        {
            var displayText = Text ?? string.Empty;
            var hasText = !string.IsNullOrWhiteSpace(displayText);
            var hasIcon = _icon != null;

            const int iconSize = 18;
            var iconWidth = hasIcon ? iconSize : 0;
            var gap = hasIcon && hasText ? _contentGap : 0;
            var textSize = hasText
                ? TextRenderer.MeasureText(g, displayText, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding)
                : Size.Empty;

            var contentWidth = iconWidth + gap + textSize.Width;
            var startX = Math.Max(0, (Width - contentWidth) / 2);

            if (hasIcon)
            {
                var iconY = Math.Max(0, (Height - iconSize) / 2);
                var iconRect = new Rectangle(startX, iconY, iconSize, iconSize);
                DrawIconWithTint(g, _icon, iconRect, iconColor);
                startX += iconSize + gap;
            }

            if (hasText)
            {
                var textRect = new Rectangle(startX, 0, Math.Max(0, Width - startX), Height);
                TextRenderer.DrawText(g, displayText, Font, textRect, contentColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
        }

        private void DrawOutline(Graphics g, Color outlineColor)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // 路徑與 Region 完全相同；使用 Inset 讓筆觸完全在路徑內側，
            // 不會超出 Region 邊界，右側不再被裁切，左側也不留白。
            var rect = new RectangleF(0, 0, Width - 1, Height - 1);
            float d = Math.Min(_outlineRadius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0) d = 1f;

            using (var path = new GraphicsPath())
            {
                path.StartFigure();
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                using (var pen = new Pen(outlineColor, _outlineWidth))
                {
                    pen.Alignment = PenAlignment.Inset;
                    pen.LineJoin = LineJoin.Round;
                    g.DrawPath(pen, path);
                }
            }
        }

        private static void DrawIconWithTint(Graphics g, Image icon, Rectangle targetRect, Color tintColor)
        {
            float r = tintColor.R / 255f, gr = tintColor.G / 255f, b = tintColor.B / 255f;
            var matrix = new ColorMatrix(new float[][]
            {
                new float[] { 0,  0,  0, 0, 0 },
                new float[] { 0,  0,  0, 0, 0 },
                new float[] { 0,  0,  0, 0, 0 },
                new float[] { 0,  0,  0, 1, 0 },
                new float[] { r, gr,  b, 0, 1 }
            });
            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(matrix);
                g.DrawImage(icon, targetRect, 0, 0, icon.Width, icon.Height, GraphicsUnit.Pixel, attributes);
            }
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0)
            {
                Region = null;
                return;
            }
            using (var path = CreateRoundedPath(new Rectangle(0, 0, Width - 1, Height - 1), _outlineRadius))
            {
                Region = new Region(path);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            var d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d - 1, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d - 1, rect.Bottom - d - 1, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d - 1, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

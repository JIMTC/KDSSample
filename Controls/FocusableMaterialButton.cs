using MaterialSkin.Controls;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace KDSSample.Controls
{
    [DesignerCategory("Code")]
    public class FocusableMaterialButton : MaterialButton
    {
        private bool _keyboardFocusFrame;
        private bool _keepOutlineWhenDisabled;
        private bool _customOutlineEnabled;
        private int _customOutlineRadius = 8;
        private int _customOutlineWidth = 1;
        private Color _customOutlineColor = Color.FromArgb(255, 255, 255);
        private bool _customSurfaceEnabled;
        private Color _customSurfaceColor = Color.White;
        private Color _customSurfaceHoverColor = Color.Empty;
        private Color _customOutlineHoverColor = Color.Empty;
        private Color _customContentColor = Color.FromArgb(112, 112, 112);
        private Color _customContentHoverColor = Color.Empty;
        private Color _customIconColor = Color.Empty;
        private Color _customIconHoverColor = Color.Empty;
        private bool _isHovered;
        private int _customContentGap = 4;

        public bool KeyboardFocusFrame
        {
            get => _keyboardFocusFrame;
            set
            {
                if (_keyboardFocusFrame == value)
                {
                    return;
                }

                _keyboardFocusFrame = value;
                Invalidate();
            }
        }

        public bool KeepOutlineWhenDisabled
        {
            get => _keepOutlineWhenDisabled;
            set
            {
                if (_keepOutlineWhenDisabled == value)
                {
                    return;
                }

                _keepOutlineWhenDisabled = value;
                Invalidate();
            }
        }

        public bool CustomOutlineEnabled
        {
            get => _customOutlineEnabled;
            set
            {
                if (_customOutlineEnabled == value)
                {
                    return;
                }

                _customOutlineEnabled = value;
                UpdateRoundedRegion();
                Invalidate();
            }
        }

        public int CustomOutlineRadius
        {
            get => _customOutlineRadius;
            set
            {
                var sanitized = value < 0 ? 0 : value;
                if (_customOutlineRadius == sanitized)
                {
                    return;
                }

                _customOutlineRadius = sanitized;
                UpdateRoundedRegion();
                Invalidate();
            }
        }

        public int CustomOutlineWidth
        {
            get => _customOutlineWidth;
            set
            {
                var sanitized = value < 1 ? 1 : value;
                if (_customOutlineWidth == sanitized)
                {
                    return;
                }

                _customOutlineWidth = sanitized;
                Invalidate();
            }
        }

        public Color CustomOutlineColor
        {
            get => _customOutlineColor;
            set
            {
                if (_customOutlineColor == value)
                {
                    return;
                }

                _customOutlineColor = value;
                Invalidate();
            }
        }

        public bool CustomSurfaceEnabled
        {
            get => _customSurfaceEnabled;
            set
            {
                if (_customSurfaceEnabled == value)
                {
                    return;
                }

                _customSurfaceEnabled = value;
                Invalidate();
            }
        }

        public Color CustomSurfaceColor
        {
            get => _customSurfaceColor;
            set
            {
                if (_customSurfaceColor == value)
                {
                    return;
                }

                _customSurfaceColor = value;
                Invalidate();
            }
        }

        public Color CustomContentColor
        {
            get => _customContentColor;
            set
            {
                if (_customContentColor == value)
                {
                    return;
                }

                _customContentColor = value;
                Invalidate();
            }
        }

        public Color CustomIconColor
        {
            get => _customIconColor;
            set
            {
                if (_customIconColor == value)
                {
                    return;
                }

                _customIconColor = value;
                Invalidate();
            }
        }

        /// <summary>Custom surface 模式下，滑鼠移入時的背景色。Color.Empty 表示不套用。</summary>
        public Color CustomSurfaceHoverColor
        {
            get => _customSurfaceHoverColor;
            set { if (_customSurfaceHoverColor == value) return; _customSurfaceHoverColor = value; Invalidate(); }
        }

        /// <summary>Custom surface 模式下，滑鼠移入時的邊框色。Color.Empty 表示不套用。</summary>
        public Color CustomOutlineHoverColor
        {
            get => _customOutlineHoverColor;
            set { if (_customOutlineHoverColor == value) return; _customOutlineHoverColor = value; Invalidate(); }
        }

        /// <summary>Custom surface 模式下，滑鼠移入時的文字/圖示色。Color.Empty 表示不套用。</summary>
        public Color CustomContentHoverColor
        {
            get => _customContentHoverColor;
            set { if (_customContentHoverColor == value) return; _customContentHoverColor = value; Invalidate(); }
        }

        public Color CustomIconHoverColor
        {
            get => _customIconHoverColor;
            set { if (_customIconHoverColor == value) return; _customIconHoverColor = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (_customSurfaceEnabled)
            {
                _isHovered = true;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_customSurfaceEnabled)
            {
                _isHovered = false;
                Invalidate();
            }
        }

        public int CustomContentGap
        {
            get => _customContentGap;
            set
            {
                var sanitized = value < 0 ? 0 : value;
                if (_customContentGap == sanitized)
                {
                    return;
                }

                _customContentGap = sanitized;
                Invalidate();
            }
        }

        protected override void OnSizeChanged(System.EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRoundedRegion();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            if (_customSurfaceEnabled)
            {
                DrawCustomButton(pevent.Graphics);
                return;
            }

            base.OnPaint(pevent);

            if (_customOutlineEnabled && Width >= 8 && Height >= 8)
            {
                pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var outlineInset = Math.Max(1, _customOutlineWidth);
                var outlineRect = new Rectangle(0, 0, Width - 1, Height - 1);
                using (var path = CreateRoundedPath(outlineRect, _customOutlineRadius))
                using (var pen = new Pen(_customOutlineColor, outlineInset))
                {
                    pevent.Graphics.DrawPath(pen, path);
                }
            }

            if (!Enabled && _keepOutlineWhenDisabled && Type == MaterialButtonType.Outlined && Width >= 8 && Height >= 8)
            {
                pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var outlineRect = new Rectangle(1, 1, Width - 3, Height - 3);
                using (var path = CreateRoundedPath(outlineRect, 6))
                using (var pen = new Pen(Color.FromArgb(95, 102, 108), 1f))
                {
                    pevent.Graphics.DrawPath(pen, path);
                }
            }

            if (!_keyboardFocusFrame || Width < 8 || Height < 8)
            {
                return;
            }

            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var focusRect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var path = CreateRoundedPath(focusRect, 6))
            using (var pen = new Pen(Color.White, 5f))
            {
                //pen.Alignment = PenAlignment.Inset;
                pevent.Graphics.DrawPath(pen, path);
            }
        }

        private void DrawCustomButton(Graphics g)
        {
            if (Width < 8 || Height < 8)
            {
                return;
            }

            DrawCustomSurfaceAndContent(g);

            if (_customOutlineEnabled)
            {
                var outlineColor = (_isHovered && !_customOutlineHoverColor.IsEmpty)
                    ? _customOutlineHoverColor
                    : _customOutlineColor;
                DrawCustomOutline(g, outlineColor);
            }

            if (!Enabled && _keepOutlineWhenDisabled)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var outlineRect = new Rectangle(1, 1, Width - 3, Height - 3);
                using (var path = CreateRoundedPath(outlineRect, Math.Max(0, _customOutlineRadius - 2)))
                using (var pen = new Pen(Color.FromArgb(255, 255, 255), 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            if (_keyboardFocusFrame)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var focusRect = new Rectangle(1, 1, Width - 3, Height - 3);
                using (var path = CreateRoundedPath(focusRect, Math.Max(0, _customOutlineRadius - 2)))
                using (var pen = new Pen(Color.White, 5f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        private void DrawCustomOutline(Graphics g, Color? overrideColor = null)
        {
            var outlineColor = overrideColor ?? _customOutlineColor;
            // --- 核心優化設定 ---
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // 關鍵修正：HighQuality 能確保線條對齊像素中心，解決右/下邊緣模糊
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // --- 計算優化 ---
            // 增加 offset 確保右側與下方不會因為靠近 Region 邊界而被裁切或造成視覺模糊
            float offset = 1.5f;
            RectangleF surfaceRect = new RectangleF(
                offset + (_customOutlineWidth / 2f),
                offset + (_customOutlineWidth / 2f),
                // 額外減去 1 像素寬高，避開邊界死角
                this.Width - (offset * 2) - _customOutlineWidth - 0.5f,
                this.Height - (offset * 2) - _customOutlineWidth - 0.5f
            );

            // 確保直徑不超過矩形大小
            float d = Math.Min(_customOutlineRadius * 2f, Math.Min(surfaceRect.Width, surfaceRect.Height));

            // 如果半徑計算出來小於 1，則不繪製圓角避免報錯
            if (d <= 0) d = 1f;

            using (var path = new GraphicsPath())
            {
                path.StartFigure();
                // 左上
                path.AddArc(surfaceRect.X, surfaceRect.Y, d, d, 180, 90);
                // 右上
                path.AddArc(surfaceRect.Right - d, surfaceRect.Y, d, d, 270, 90);
                // 右下
                path.AddArc(surfaceRect.Right - d, surfaceRect.Bottom - d, d, d, 0, 90);
                // 左下
                path.AddArc(surfaceRect.X, surfaceRect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                // --- 繪製優化 ---
                using (var pen = new Pen(outlineColor, _customOutlineWidth))
                {
                    // 使用 Center 對齊配合 HighQuality 偏移，能得到最紮實的結果
                    pen.Alignment = PenAlignment.Center;
                    pen.LineJoin = LineJoin.Round;

                    g.DrawPath(pen, path);
                }
            }
        }
        private void DrawCustomSurfaceAndContent(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 決定本次繪製使用的顏色（hover 優先）
            var surfaceColor = (_isHovered && !_customSurfaceHoverColor.IsEmpty) ? _customSurfaceHoverColor : _customSurfaceColor;
            var contentColor = (_isHovered && !_customContentHoverColor.IsEmpty) ? _customContentHoverColor : _customContentColor;
            var iconColor    = (_isHovered && !_customIconHoverColor.IsEmpty)    ? _customIconHoverColor    : _customIconColor;

            var inset = Math.Max(1, _customOutlineWidth);
            var surfaceRect = new Rectangle(inset, inset, Width - 1 - inset * 2, Height - 1 - inset * 2);
            using (var surfacePath = CreateRoundedPath(surfaceRect, Math.Max(0, _customOutlineRadius - inset)))
            using (var surfaceBrush = new SolidBrush(surfaceColor))
            {
                g.FillPath(surfaceBrush, surfacePath);
            }

            var iconImage = Icon;
            var hasIcon = iconImage != null;
            var displayText = Text ?? string.Empty;
            var hasText = !string.IsNullOrWhiteSpace(displayText);

            var iconSize = 18;
            var iconWidth = hasIcon ? iconSize : 0;
            var gap = hasIcon && hasText ? _customContentGap : 0;
            var textSize = hasText
                ? TextRenderer.MeasureText(g, displayText, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding)
                : Size.Empty;

            var contentWidth = iconWidth + gap + textSize.Width;
            var startX = Math.Max(0, (Width - contentWidth) / 2);

            if (hasIcon)
            {
                var iconY = Math.Max(0, (Height - iconSize) / 2);
                var iconRect = new Rectangle(startX, iconY, iconSize, iconSize);
                var tintColor = iconColor.IsEmpty ? contentColor : iconColor;
                DrawIconWithTint(g, iconImage, iconRect, tintColor);
                startX += iconSize + gap;
            }

            if (hasText)
            {
                var textRect = new Rectangle(startX, 0, Math.Max(0, Width - startX), Height);
                TextRenderer.DrawText(g, displayText, Font, textRect, contentColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
        }

        private static void DrawIconWithTint(Graphics g, Image icon, Rectangle targetRect, Color tintColor)
        {
            using (var attributes = new ImageAttributes())
            {
                float r = tintColor.R / 255f, g1 = tintColor.G / 255f, b = tintColor.B / 255f;

                var matrix = new ColorMatrix(new float[][] {
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 1, 0}, // 保持 Alpha 通道
                new float[] {r, g1, b, 0, 1} // 設定偏移量 (Offset)
                });

                attributes.SetColorMatrix(matrix);
                g.DrawImage(icon, targetRect, 0, 0, icon.Width, icon.Height, GraphicsUnit.Pixel, attributes);
            }
        }

        private void UpdateRoundedRegion()
        {
            if (!_customOutlineEnabled || Width <= 0 || Height <= 0)
            {
                Region = null;
                return;
            }

            using (var path = CreateRoundedPath(new Rectangle(0, 0, Width - 1, Height - 1), _customOutlineRadius))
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

/*
        // 在 FocusableMaterialButton 類別內加入
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            // 當滑鼠進入時，啟用自定義表面並設定顏色
            this.CustomSurfaceEnabled = true;
            this.CustomSurfaceColor = Color.FromArgb(30, 144, 255);
            this.CustomOutlineColor = Color.FromArgb(30, 144, 255);
            this.CustomContentColor = Color.White;
            this.CustomIconColor = Color.White;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            // 當滑鼠離開時，恢復原狀（或關閉自定義表面以使用 Material 原生樣式）
            this.CustomSurfaceColor = Color.White;
            this.CustomOutlineColor = Color.FromArgb(202, 209, 215);
            this.CustomContentColor = Color.FromArgb(112, 112, 112);
            this.CustomIconColor = Color.FromArgb(112, 112, 112);
            // 如果你希望離開後完全回到原生樣式，可以設為 false
            // this.CustomSurfaceEnabled = false; 
        }
        */
    }
}
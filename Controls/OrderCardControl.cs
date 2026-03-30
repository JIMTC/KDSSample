using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using KDSSample.Application.DTOs;
using KDSSample.Application.Ports;
using KDSSample.Domain;
using MaterialSkin.Controls;

namespace KDSSample.Controls
{
    public class OrderCardControl : UserControl
    {
        // ── 色彩常數 ──────────────────────────────────────────────────────
        private static readonly Color TakeoutColor = Color.FromArgb(70, 140, 220);
        private static readonly Color DineInColor = Color.FromArgb(220, 80, 140);
        private static readonly Color TimeBadgeBg = Color.FromArgb(50, 50, 50);
        private static readonly Color ItemTextColor = Color.WhiteSmoke;
        private static readonly Color ModifierTextColor = Color.FromArgb(155, 155, 155);
        private static readonly Color AllergyColor = Color.FromArgb(255, 100, 80);
        private static readonly Color CircleDoneColor = Color.FromArgb(50, 195, 80);

        // ── 字型常數 ──────────────────────────────────────────────────────
        private static readonly Font TitleFont = new Font("Segoe UI", 15F, FontStyle.Bold);
        private static readonly Font BadgeFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Font ItemFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        private static readonly Font ModFont = new Font("Segoe UI", 7.5F, FontStyle.Regular);
        private static readonly Font ItemStrikeFont = new Font("Segoe UI", 9F, FontStyle.Strikeout);
        private static readonly Font ModStrikeFont = new Font("Segoe UI", 7.5F, FontStyle.Strikeout);
        private static readonly Font ButtonFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private const int HeaderBaseHeight = 50;
        private const int HeaderWithInfoHeight = 86;
        private const int InfoStripInsetX = 8;
        private const int ListRowInsetX = 4;
        private const int ListRowInnerPaddingLeft = 10;
        private const int ListRowInnerPaddingRight = 8;
        private const int ActionPanelHeight = 64;
        private const int ActionButtonWidth = 300;
        private const int ActionButtonHeight = 48;
        private const int ActionButtonGap = 4;
        private const int PrintButtonWidth = 328;

        // ── 子控制項 ──────────────────────────────────────────────────────
        private readonly Panel _headerPanel;
        private readonly Label _titleLabel;
        private readonly Panel _itemsPanel;
        private readonly Panel _actionPanel;
        private readonly FlowLayoutPanel _actionButtonLayout;
        private readonly PrintButton _printButton;
        private readonly FocusableMaterialButton _deleteButton;
        private readonly FocusableMaterialButton _returnButton;

        // ── 狀態 ──────────────────────────────────────────────────────────
        private OrderCardDto _boundOrder;
        private bool _selected;
        private Color _slaBadgeColor = TimeBadgeBg;
        private string _elapsedText = "--:--";
        private bool _isEditing;
        private int _focusedItemIndex;
        private bool _frontendMode;
        private bool _completedMode;
        private bool _returnButtonFocused;
        //private bool _returnButtonHovered;
        private IMenuTextLocalizer _localizer;
        private Color _cardBackgroundColor = Color.FromArgb(44, 44, 45);
        private Color _cardBorderColor = Color.FromArgb(78, 78, 79);
        private Color _titleBackgroundColor = Color.FromArgb(44, 44, 45);
        private Color _rowOddColor = Color.FromArgb(48, 50, 53);
        private Color _rowEvenColor = Color.FromArgb(44, 44, 45);
        private Color _itemTextColorTheme = Color.WhiteSmoke;
        private Color _modifierTextColorTheme = Color.FromArgb(155, 155, 155);
        private Color _pendingCircleColor = Color.FromArgb(200, 200, 200);
        private Color _selectedBorderColor = Color.FromArgb(255, 255, 255);
        private Color _actionPanelBackgroundColor = Color.FromArgb(239, 241, 244);
        private Color _actionPanelBorderColor = Color.FromArgb(212, 216, 220);
        private Color _headerDividerColor = Color.FromArgb(120, 120, 122);

        // ── 事件 ──────────────────────────────────────────────────────────
        public event EventHandler PrintRequested;
        public event EventHandler CompleteRequested;
        public event EventHandler ReturnRequested;
        public event Action<int> ItemToggleRequested;

        public int HomeIndex { get; set; }

        public OrderCardDto BoundOrder => _boundOrder;

        public IMenuTextLocalizer Localizer
        {
            get => _localizer;
            set
            {
                _localizer = value;
                if (value != null)
                {
                    _printButton.Text = value.LocalizeUi("Btn.Print");
                    _deleteButton.Text = value.LocalizeUi("Btn.Delete");
                    _headerPanel.Invalidate();
                }
            }
        }

        public bool Selected
        {
            get => _selected;
            set
            {
                if (_selected == value) return;
                _selected = value;
                _actionPanel?.Invalidate();
                Invalidate();
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                if (_isEditing == value) return;
                _isEditing = value;
                _itemsPanel.Invalidate();
                Invalidate();
            }
        }

        public int FocusedItemIndex
        {
            get => _focusedItemIndex;
            set
            {
                if (_focusedItemIndex == value) return;
                _focusedItemIndex = value;
                _itemsPanel.Invalidate();
            }
        }

        public bool CompletedMode
        {
            get => _completedMode;
            set
            {
                if (_completedMode == value) return;
                _completedMode = value;
                _headerPanel.Height = HeaderWithInfoHeight;
                _itemsPanel.Visible = !value;
                _returnButton.Visible = value;
                //_returnButtonHovered = false;
                _returnButtonFocused = false;
                LayoutReturnButton();
                Invalidate();
            }
        }

        public bool ReturnButtonFocused
        {
            get => _returnButtonFocused;
            set
            {
                if (_returnButtonFocused == value) return;
                _returnButtonFocused = value;
                UpdateReturnButtonFocusVisual();
                Invalidate();
            }
        }

        /// <summary>由 Form1 SLA 計時器呼叫，更新經過時間標籤與背景色。</summary>
        public void UpdateSlaDisplay(Color slaColor, TimeSpan elapsed)
        {
            _slaBadgeColor = slaColor;
            var totalSec = Math.Max(0, (int)elapsed.TotalSeconds);
            var h = totalSec / 3600;
            var m = (totalSec % 3600) / 60;
            var s = totalSec % 60;
            _elapsedText = h > 0 ? $"{h}:{m:D2}:{s:D2}" : $"{m:D2}:{s:D2}";
            _headerPanel.Invalidate();
        }

        // ── 建構子 ────────────────────────────────────────────────────────
        public OrderCardControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            UpdateStyles();
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Margin = new Padding(8);
            Padding = new Padding(4);

            // Header（標題列）
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = HeaderWithInfoHeight,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 6, 8, 0)
            };
            _headerPanel.Paint += OnHeaderPanelPaint;
            _titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = HeaderBaseHeight,
                Font = TitleFont,
                ForeColor = TakeoutColor,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            _returnButton = new FocusableMaterialButton
            {
                Icon = Properties.Resources.undo,
                Text = "",
                Size = new Size(48, 48),
                AutoSize = false,
                Type = MaterialButton.MaterialButtonType.Outlined,
                HighEmphasis = false,
                DrawShadows = false,
                UseAccentColor = false,
                Cursor = Cursors.Hand,
                Visible = false,
                Padding = new Padding(12),
                CustomOutlineEnabled = true,
                CustomSurfaceEnabled = true,
                CustomOutlineRadius = 8,
                CustomOutlineWidth = 1,
                CustomSurfaceColor = Color.White,
                CustomOutlineColor = Color.FromArgb(202, 209, 215),
                CustomContentColor = Color.FromArgb(112, 112, 112),
                CustomIconColor = Color.FromArgb(112, 112, 112),
                CustomSurfaceHoverColor = Color.FromArgb(30, 144, 255),
                CustomOutlineHoverColor = Color.FromArgb(30, 144, 255),
                CustomContentHoverColor = Color.White,
                CustomIconHoverColor = Color.White,
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _returnButton.Click += (_, __) => ReturnRequested?.Invoke(this, EventArgs.Empty);
            _returnButton.GotFocus += (_, __) =>
            {
                _returnButtonFocused = true;
                UpdateReturnButtonFocusVisual();
            };
            _returnButton.LostFocus += (_, __) =>
            {
                _returnButtonFocused = false;
                UpdateReturnButtonFocusVisual();
            };
            _headerPanel.Controls.Add(_titleLabel);
            _headerPanel.Controls.Add(_returnButton);
            _returnButton.BringToFront();
            UpdateReturnButtonFocusVisual();
            LayoutReturnButton();

            // Action panel（Frontend 觸碰按鈕）
            _deleteButton = new FocusableMaterialButton
            {
                Text = "Delete",
                Icon = Properties.Resources.delete,
                AutoSize = false,
                Size = new Size(ActionButtonWidth, ActionButtonHeight),
                Type = MaterialButton.MaterialButtonType.Outlined,
                HighEmphasis = false,
                DrawShadows = false,
                UseAccentColor = false,
                CharacterCasing = MaterialButton.CharacterCasingEnum.Normal,
                Cursor = Cursors.Hand,
                Margin = new Padding(0),
                Padding = new Padding(14, 12, 14, 12),
                BackColor = Color.White,
                CustomOutlineEnabled = true,
                CustomSurfaceEnabled = true,
                CustomOutlineRadius = 8,
                CustomOutlineWidth = 1,
                CustomOutlineColor = Color.FromArgb(202, 209, 215),
                TabStop = false
            };
            _deleteButton.Click += (_, __) => CompleteRequested?.Invoke(this, EventArgs.Empty);

            _printButton = new PrintButton
            {
                Text = "Print",
                Icon = Properties.Resources.hardware_printer,
                Size = new Size(PrintButtonWidth, ActionButtonHeight),
                Font = ButtonFont,
                Cursor = Cursors.Hand,
                Margin = new Padding(ActionButtonGap, 0, 0, 0),
                BackColor = Color.FromArgb(244, 245, 247),
                SurfaceColor = Color.FromArgb(244, 245, 247),
                OutlineColor = Color.FromArgb(202, 209, 215),
                OutlineRadius = 8,
                OutlineWidth = 1,
                ContentColor = Color.FromArgb(112, 112, 112),
                TabStop = false,
                Visible = false
            };
            _printButton.Click += (_, __) => PrintRequested?.Invoke(this, EventArgs.Empty);

            _actionButtonLayout = new FlowLayoutPanel
            {
                Dock = DockStyle.None,
                AutoSize = false,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Padding = new Padding(0),
                Margin = new Padding(0),
                Size = new Size(PrintButtonWidth, ActionButtonHeight)
            };
            _actionButtonLayout.Controls.Add(_deleteButton);
            _actionButtonLayout.Controls.Add(_printButton);

            _actionPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = ActionPanelHeight,
                BackColor = Color.Transparent,
                Visible = false,
                Padding = new Padding(8, 6, 8, 6)
            };
            _actionPanel.Paint += OnActionPanelPaint;
            _actionPanel.SizeChanged += (_, __) => LayoutActionButtons();
            _actionPanel.Controls.Add(_actionButtonLayout);
            SetActionButtonsVisible(false);
            LayoutActionButtons();

            // Items panel（品項清單）
            _itemsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            _itemsPanel.Paint += OnItemsPanelPaint;
            _itemsPanel.MouseClick += OnItemsPanelMouseClick;

            // Dock 順序：最後加入的 Bottom 在最外層底部
            Controls.Add(_itemsPanel);      // Fill
            Controls.Add(_headerPanel);     // Top（最上方）
            Controls.Add(_actionPanel);     // Bottom
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutReturnButton();
            LayoutActionButtons();
            _itemsPanel.Invalidate();
            Invalidate();
        }

        private void LayoutReturnButton()
        {
            if (_returnButton == null || _headerPanel == null) return;

            var x = Math.Max(0, _headerPanel.ClientSize.Width - _headerPanel.Padding.Right - _returnButton.Width - 10);
            var y = Math.Max(0, (_headerPanel.Height - _returnButton.Height) / 2 + 8);
            _returnButton.Location = new Point(x, y);
        }

        private void LayoutActionButtons()
        {
            if (_actionPanel == null || _actionButtonLayout == null) return;

            // deleteButton 可見時：delete + print 並排（delete 用 ActionButtonWidth，print 用 PrintButtonWidth）
            // deleteButton 隱藏時：只有 print，用 PrintButtonWidth 置中
            var totalWidth = _deleteButton.Visible
                ? (ActionButtonWidth + ActionButtonGap + PrintButtonWidth)
                : PrintButtonWidth;
            var x = Math.Max(0, (_actionPanel.ClientSize.Width - totalWidth) / 2);
            var y = Math.Max(0, (_actionPanel.ClientSize.Height - ActionButtonHeight) / 2);
            _actionButtonLayout.Bounds = new Rectangle(x, y, totalWidth, ActionButtonHeight);
        }

        private void UpdateReturnButtonFocusVisual()
        {
            if (_returnButton == null) return;

            // frontend 使用 custom surface（避免 MaterialSkin 原生渲染干擾）
            _returnButton.CustomSurfaceEnabled = _frontendMode;

            if (!_frontendMode)
            {
                // backend mode：keyboard focus 切換 MaterialSkin 原生樣式
                _returnButton.HighEmphasis = _returnButtonFocused;
                _returnButton.UseAccentColor = _returnButtonFocused;
                _returnButton.Type = _returnButtonFocused
                    ? MaterialButton.MaterialButtonType.Contained
                    : MaterialButton.MaterialButtonType.Outlined;
            }

            _returnButton.Invalidate();
        }

        private void OnActionPanelPaint(object sender, PaintEventArgs e)
        {
            var inset = _selected ? 4 : 1;
            var right = Math.Max(inset, _actionPanel.Width - inset);
            using (var pen = new Pen(_actionPanelBorderColor, 1f))
            {
                e.Graphics.DrawLine(pen, inset, 0, right, 0);
            }
        }

        private static void ApplyActionButtonTheme(FocusableMaterialButton button, Color textColor, Color backgroundColor)
        {
            button.ForeColor = textColor;
            button.BackColor = backgroundColor;
            button.CustomSurfaceColor = backgroundColor;
            button.CustomContentColor = textColor;
            button.CustomIconColor = textColor;
            button.CustomContentGap = 4;
            button.Invalidate();
        }

        private static void ApplyPrintButtonTheme(PrintButton button, Color textColor, Color backgroundColor)
        {
            button.BackColor = backgroundColor;
            button.SurfaceColor = backgroundColor;
            button.ContentColor = textColor;
            button.IconColor = textColor;
            button.ContentGap = 4;
            button.Invalidate();
        }



        private void SetActionButtonsVisible(bool visible)
        {
            _deleteButton.Visible = visible;
            _printButton.Visible = visible;
        }

        // ── 公開 API ──────────────────────────────────────────────────────

        /// <summary>由 FrontendStationStrategy 呼叫以啟用觸碰模式。</summary>
        public void EnableFrontendMode()
        {
            _frontendMode = true;
            _actionPanel.Visible = true;
            _deleteButton.Visible = false;
            _printButton.Visible = true;
            _itemsPanel.Cursor = Cursors.Hand;
            LayoutActionButtons();
        }

        public void Bind(OrderCardDto order)
        {
            _boundOrder = order;
            _titleLabel.Text = order.OrderId;
            _titleLabel.ForeColor = order.OrderType == OrderType.Takeout ? TakeoutColor : DineInColor;

            _slaBadgeColor = TimeBadgeBg;
            _elapsedText = "00:00";

            _headerPanel.Invalidate();
            _itemsPanel.Invalidate();
        }

        public void SetStationTheme(bool isKeyboardMode)
        {
            _actionPanel.Visible = !isKeyboardMode;

            if (isKeyboardMode)
            {
                // Backend
                _cardBackgroundColor = Color.FromArgb(44, 44, 45);  // #2C2C2D
                _cardBorderColor = Color.FromArgb(78, 78, 79);       // #4E4E4F
                _titleBackgroundColor = Color.FromArgb(44, 44, 45);  // #2C2C2D
                _rowOddColor = Color.FromArgb(48, 50, 53);           // #303235
                _rowEvenColor = Color.FromArgb(44, 44, 45);          // #2C2C2D
                _itemTextColorTheme = Color.WhiteSmoke;
                _modifierTextColorTheme = Color.FromArgb(155, 155, 155);
                _pendingCircleColor = Color.FromArgb(200, 200, 200);
                _selectedBorderColor = Color.FromArgb(255, 255, 255);
            }
            else
            {
                // Frontend
                _cardBackgroundColor = Color.FromArgb(244, 245, 247); // #F4F5F7
                _cardBorderColor = Color.FromArgb(202, 209, 215);     // #CAD1D7
                _titleBackgroundColor = Color.White;                   // #FFFFFF
                _rowOddColor = Color.FromArgb(244, 245, 247);          // #F4F5F7
                _rowEvenColor = Color.White;                           // #FFFFFF
                _itemTextColorTheme = Color.FromArgb(35, 35, 35);
                _modifierTextColorTheme = Color.FromArgb(95, 95, 95);
                _pendingCircleColor = Color.FromArgb(120, 120, 120);
                _selectedBorderColor = Color.FromArgb(255, 255, 255);
            }

            if (isKeyboardMode)
            {
                _actionPanelBackgroundColor = Color.FromArgb(52, 52, 54);
                _actionPanelBorderColor = Color.FromArgb(86, 86, 88);
                _headerDividerColor = Color.FromArgb(120, 120, 122);
            }
            else
            {
                _actionPanelBackgroundColor = Color.FromArgb(239, 241, 244);
                _actionPanelBorderColor = Color.FromArgb(212, 216, 220);
                _headerDividerColor = Color.FromArgb(166, 173, 179);
            }

            ApplyActionButtonTheme(_deleteButton, Color.FromArgb(239, 61, 61), Color.White);
            ApplyPrintButtonTheme(_printButton, Color.FromArgb(112, 112, 112), Color.White);
            // 確保 frontend 模式下使用自訂表面繪製，預設為白底；
            // backend 則維持標題欄顏色（不使用 custom surface）。
            if (isKeyboardMode)
            {
                _returnButton.BackColor = _titleBackgroundColor;
                _returnButton.CustomSurfaceColor = _titleBackgroundColor;
                _returnButton.CustomOutlineColor = _cardBorderColor;
                _returnButton.CustomContentColor = Color.FromArgb(200, 200, 200);
                _returnButton.CustomIconColor = Color.FromArgb(200, 200, 200);
            }
            else
            {
                _returnButton.BackColor = Color.White;
                _returnButton.CustomSurfaceColor = Color.White;
                _returnButton.CustomOutlineColor = Color.FromArgb(202, 209, 215);
                _returnButton.CustomContentColor = Color.FromArgb(112, 112, 112);
                _returnButton.CustomIconColor = Color.FromArgb(112, 112, 112);
            }

            // 啟用/停用 custom surface 繪製（frontend: true, backend: false）
            _returnButton.CustomSurfaceEnabled = !isKeyboardMode;

            _returnButton.Invalidate();

            _headerPanel.BackColor = Color.Transparent;
            _itemsPanel.BackColor = Color.Transparent;
            Invalidate();
            _itemsPanel.Invalidate();
            _headerPanel.Invalidate();
        }

        // ── 繪製 Info Strip（3 個 Badge）─────────────────────────────────
        private void OnHeaderPanelPaint(object sender, PaintEventArgs e)
        {
            if (_boundOrder == null) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var badgeY = _titleLabel.Bottom + 2;
            var badgeH = Math.Max(20, _headerPanel.Height - badgeY - 10);
            // Keep info strip width exactly aligned with list row width.
            var stripX = InfoStripInsetX;
            var stripW = Math.Max(1, _itemsPanel.Width - (InfoStripInsetX * 2));
            var leftPadding = stripX;
            var rightPadding = InfoStripInsetX;
            var x = leftPadding;
            var innerRight = Math.Max(leftPadding, stripX + stripW - rightPadding);
            var minSpacing = 6;

            // Ensure all badges are clipped inside info strip so nothing can overflow visually.
            var state = g.Save();
            g.SetClip(new Rectangle(stripX, badgeY, stripW, badgeH));

            // Badge 1：訂單類型
            var takeoutLabel = _localizer?.LocalizeUi("Badge.Takeout") ?? "Takeout";
            var dineinLabel = _localizer?.LocalizeUi("Badge.DineIn") ?? "Dine-in";
            var typeName = _boundOrder.OrderType == OrderType.Takeout ? takeoutLabel : dineinLabel;
            var typeColor = _boundOrder.OrderType == OrderType.Takeout ? TakeoutColor : DineInColor;
            var typeBg = Color.FromArgb(40, typeColor.R, typeColor.G, typeColor.B);
            x += DrawBadge(g, typeName, x, badgeY, badgeH, typeColor, typeBg) + 8;

            // Completed mode: only show order type badge, hide created-time and elapsed badges.
            if (_completedMode)
            {
                g.Restore(state);
                DrawHeaderDivider(g);
                return;
            }

            // Badge 2：進單時間
            var timeStr = _boundOrder.CreatedAt.ToString("hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US")) + " →";
            var elapsedWidth = MeasureBadgeWidth(_elapsedText);
            var timeWidth = MeasureBadgeWidth(timeStr);
            var elapsedX = innerRight - elapsedWidth;
            var timeX = elapsedX - minSpacing - timeWidth;

            // 空間不足時，優先顯示右側 elapsed badge，避免超出邊界。
            if (timeX >= x + minSpacing)
            {
                DrawBadge(g, timeStr, timeX, badgeY, badgeH, Color.White, TimeBadgeBg);
            }

            // Badge 3：已過時間（SLA 顏色）
            DrawBadge(g, _elapsedText, elapsedX, badgeY, badgeH, Color.White, _slaBadgeColor);

            g.Restore(state);
            DrawHeaderDivider(g);
        }

        private void DrawHeaderDivider(Graphics g)
        {
            using (var pen = new Pen(_headerDividerColor, 1f) { DashStyle = DashStyle.Dash })
            {
                var y = Math.Max(0, _headerPanel.Height - 1);
                var left = ListRowInsetX;
                var right = Math.Max(left, _headerPanel.Width - ListRowInsetX - 1);
                g.DrawLine(pen, left, y, right, y);
            }
        }

        private static int MeasureBadgeWidth(string text)
        {
            var textSize = TextRenderer.MeasureText(text, BadgeFont);
            return textSize.Width + 18;
        }

        private static int DrawBadge(Graphics g, string text, int x, int y, int h, Color textColor, Color bgColor)
        {
            var textSize = TextRenderer.MeasureText(text, BadgeFont);
            var w = textSize.Width + 18;
            var rect = new Rectangle(x, y, w, h);

            using (var bgBrush = new SolidBrush(bgColor))
            using (var path = CreateRoundedRect(rect, 6))
            {
                g.FillPath(bgBrush, path);
            }

            TextRenderer.DrawText(g, text, BadgeFont, rect, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            return w;
        }

        private static GraphicsPath CreateRoundedRect(Rectangle rect, int r)
        {
            var d = r * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath CreateTopRoundedRect(Rectangle rect, int r)
        {
            var d = r * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();
            return path;
        }

        // ── 品項清單 ──────────────────────────────────────────────────────
        private void OnItemsPanelMouseClick(object sender, MouseEventArgs e)
        {
            if (!_frontendMode || _boundOrder == null) return;

            const int itemH = 44;
            const int startY = 0;
            var index = (e.Y - startY) / itemH;

            if (index < 0 || index >= _boundOrder.Items.Count) return;

            var item = _boundOrder.Items[index];
            if (item.ItemStatus == ItemStatus.Printed || item.ItemStatus == ItemStatus.Deleted) return;

            ItemToggleRequested?.Invoke(index);
        }

        private void OnItemsPanelPaint(object sender, PaintEventArgs e)
        {
            if (_boundOrder == null) return;

            const int itemH = 44;
            const int circleS = 20;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var y = 0;
            var rowX = ListRowInsetX;
            var rowW = Math.Max(0, _itemsPanel.Width - (ListRowInsetX * 2));

            for (var i = 0; i < _boundOrder.Items.Count; i++)
            {
                var item = _boundOrder.Items[i];
                if (y + itemH > _itemsPanel.Height) break;
                var isDeleted = item.ItemStatus == ItemStatus.Deleted;

                // 單數列（1, 3, 5…）淺黑底
                var rowColor = i % 2 == 0 ? _rowOddColor : _rowEvenColor;
                using (var rowBrush = new SolidBrush(rowColor))
                    g.FillRectangle(rowBrush, rowX, y, rowW, itemH);

                // 鍵盤焦點高亮
                if (_isEditing && i == _focusedItemIndex)
                {
                    var focusRect = new Rectangle(rowX + 2, y, Math.Max(0, rowW - 4), itemH - 2);
                    using (var fillBrush = new SolidBrush(Color.FromArgb(40, 80, 160, 255)))
                        g.FillRectangle(fillBrush, focusRect);
                    using (var pen = new Pen(Color.FromArgb(100, 120, 200, 255), 1))
                        g.DrawRectangle(pen, focusRect);
                }

                // 圓形圖示
                var circleTop = y + (itemH - circleS) / 2;
                var contentLeft = rowX + ListRowInnerPaddingLeft;
                var contentRight = rowX + rowW - ListRowInnerPaddingRight;
                var circleRect = new Rectangle(contentLeft, circleTop, circleS, circleS);
                DrawItemCircle(g, item.ItemStatus, circleRect);

                var quantityText = "x" + (item.Quantity > 0 ? item.Quantity : 1);
                var quantityRect = new Rectangle(contentRight - 34, y + 4, 34, itemH / 2 - 2);
                var quantityColor = item.ItemStatus == ItemStatus.Printed || isDeleted ? Color.Gray : _itemTextColorTheme;
                TextRenderer.DrawText(g, quantityText, isDeleted ? ItemStrikeFont : ItemFont, quantityRect, quantityColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                // 品項名稱（上半行）
                var nameColor = item.ItemStatus == ItemStatus.Printed || isDeleted ? Color.Gray : _itemTextColorTheme;
                var nameRect = new Rectangle(contentLeft + circleS + 8, y + 4, Math.Max(0, quantityRect.Left - (contentLeft + circleS + 12)), itemH / 2 - 2);
                TextRenderer.DrawText(g, item.ProductName, isDeleted ? ItemStrikeFont : ItemFont, nameRect, nameColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                // 修飾語（下半行）
                if (!string.IsNullOrWhiteSpace(item.Modifiers))
                {
                    var modRect = new Rectangle(nameRect.X, y + itemH / 2 + 2, nameRect.Width, itemH / 2 - 4);
                    var isAllergy = item.Modifiers.TrimStart().StartsWith("[");
                    var modColor = item.ItemStatus == ItemStatus.Printed || isDeleted
                        ? Color.Gray
                        : (isAllergy ? AllergyColor : _modifierTextColorTheme);
                    TextRenderer.DrawText(g, item.Modifiers, isDeleted ? ModStrikeFont : ModFont, modRect, modColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }

                y += itemH;
            }
        }

        // ── 圓形 / 打勾繪製 ───────────────────────────────────────────────
        private void DrawItemCircle(Graphics g, ItemStatus status, Rectangle rect)
        {
            switch (status)
            {
                case ItemStatus.Done:
                    using (var brush = new SolidBrush(CircleDoneColor))
                        g.FillEllipse(brush, rect);
                    DrawCheckmark(g, rect, Color.White);
                    break;

                case ItemStatus.Printed:
                    var printedFillColor = Color.FromArgb(104, 109, 113);
                    var printedBorderColor = Color.FromArgb(156, 163, 170);
                    using (var brush = new SolidBrush(printedFillColor))
                        g.FillEllipse(brush, rect);
                    using (var pen = new Pen(printedBorderColor, 1.5f))
                        g.DrawEllipse(pen, rect);
                    DrawCheckmark(g, rect, printedBorderColor);
                    break;

                case ItemStatus.Deleted:
                    using (var pen = new Pen(Color.Gray, 1.5f))
                        g.DrawEllipse(pen, rect);
                    break;

                default: // Pending
                    using (var pen = new Pen(_pendingCircleColor, 1.5f))
                        g.DrawEllipse(pen, rect);
                    break;
            }
        }

        private static void DrawCheckmark(Graphics g, Rectangle rect, Color color)
        {
            var cx = rect.X + rect.Width / 2f;
            var cy = rect.Y + rect.Height / 2f;
            var r = rect.Width / 2f;

            var p1 = new PointF(cx - r * 0.40f, cy);
            var p2 = new PointF(cx - r * 0.05f, cy + r * 0.38f);
            var p3 = new PointF(cx + r * 0.42f, cy - r * 0.32f);

            using (var pen = new Pen(color, 2.0f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLines(pen, new[] { p1, p2, p3 });
        }

        // ── 卡片邊框 ──────────────────────────────────────────────────────
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // 先讓 base 填充透明背景（顯示父 Panel 的暗色底），再疊上圓角卡片色
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var cardRect = new Rectangle(1, 1, Width - 2, Height - 2);
            if (cardRect.Width <= 0 || cardRect.Height <= 0)
            {
                return;
            }

            using (var path = CreateRoundedRect(new Rectangle(1, 1, Width - 2, Height - 2), 10))
            using (var brush = new SolidBrush(_cardBackgroundColor))
                e.Graphics.FillPath(brush, path);

            // Paint action panel background on the card surface so child controls don't overpaint selected border.
            if (_actionPanel != null && _actionPanel.Visible)
            {
                var actionRect = _actionPanel.Bounds;
                if (actionRect.Width > 0 && actionRect.Height > 0)
                {
                    using (var actionBrush = new SolidBrush(_actionPanelBackgroundColor))
                        e.Graphics.FillRectangle(actionBrush, actionRect);
                }
            }

            // Draw title area with the same top corner radius to prevent blurry layered corners.
            var titleRect = new Rectangle(cardRect.X, cardRect.Y, cardRect.Width, _headerPanel.Bottom - cardRect.Y);
            if (titleRect.Height > 0)
            {
                using (var titlePath = CreateTopRoundedRect(titleRect, 10))
                using (var titleBrush = new SolidBrush(_titleBackgroundColor))
                    e.Graphics.FillPath(titleBrush, titlePath);
            }

            // In completed mode, draw simple item list with circles and text
            if (_completedMode && _boundOrder != null)
            {
                DrawCompletedModeContent(e.Graphics);
            }
        }

        private void DrawCompletedModeContent(Graphics g)
        {
            const int itemH = 44;
            var bottom = ClientRectangle.Bottom - Padding.Bottom;
            if (_actionPanel.Visible)
            {
                bottom -= _actionPanel.Height;
            }

            var contentRect = Rectangle.FromLTRB(
                Padding.Left,
                _headerPanel.Bottom,
                ClientRectangle.Right - Padding.Right,
                bottom);

            if (contentRect.Width <= 0 || contentRect.Height <= 0)
            {
                return;
            }

            var y = contentRect.Top;
            var rowX = contentRect.Left + ListRowInsetX;
            var rowW = Math.Max(0, contentRect.Width - (ListRowInsetX * 2));

            for (var i = 0; i < _boundOrder.Items.Count; i++)
            {
                var item = _boundOrder.Items[i];
                if (y + itemH > contentRect.Bottom) break;
                var isDeleted = item.ItemStatus == ItemStatus.Deleted;

                // Row background
                var rowColor = i % 2 == 0 ? _rowOddColor : _rowEvenColor;
                using (var rowBrush = new SolidBrush(rowColor))
                    g.FillRectangle(rowBrush, rowX, y, rowW, itemH);

                var contentLeft = rowX + ListRowInnerPaddingLeft;
                var contentRight = rowX + rowW - ListRowInnerPaddingRight;

                // Quantity on the right
                var quantityText = "x" + (item.Quantity > 0 ? item.Quantity : 1);
                var quantityRect = new Rectangle(contentRight - 34, y + 4, 34, itemH / 2 - 2);
                var textColor = isDeleted ? Color.Gray : _itemTextColorTheme;
                var modifierColor = isDeleted ? Color.Gray : _modifierTextColorTheme;
                TextRenderer.DrawText(g, quantityText, isDeleted ? ItemStrikeFont : ItemFont, quantityRect, textColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                // Product name (top row) - no circle, text starts directly
                var nameRect = new Rectangle(contentLeft, y + 4, Math.Max(0, quantityRect.Left - contentLeft - 4), itemH / 2 - 2);
                TextRenderer.DrawText(g, item.ProductName, isDeleted ? ItemStrikeFont : ItemFont, nameRect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                // Modifiers (bottom row)
                if (!string.IsNullOrWhiteSpace(item.Modifiers))
                {
                    var modRect = new Rectangle(contentLeft, y + itemH / 2 + 2, nameRect.Width, itemH / 2 - 4);
                    var isAllergy = item.Modifiers.TrimStart().StartsWith("[");
                    var modColor = isDeleted ? Color.Gray : (isAllergy ? AllergyColor : modifierColor);
                    TextRenderer.DrawText(g, item.Modifiers, isDeleted ? ModStrikeFont : ModFont, modRect, modColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }

                y += itemH;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var penColor = _selected ? _selectedBorderColor : _cardBorderColor;
            var penWidth = _selected ? 8 : 1;
            using (var borderPen = new Pen(penColor, penWidth))
            {
                borderPen.Alignment = PenAlignment.Center;
                var half = penWidth / 2;
                var rect = new Rectangle(half, half, ClientSize.Width - penWidth, ClientSize.Height - penWidth);
                using (var borderPath = CreateRoundedRect(rect, 10))
                    e.Graphics.DrawPath(borderPen, borderPath);
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using KDSSample.Application;
using KDSSample.Application.DTOs;
using KDSSample.Application.Ports;
using KDSSample.Controls;
using KDSSample.Domain;
using KDSSample.Presentation.ViewModels;
using KDSSample.Services;
using MaterialSkin;
using MaterialSkin.Controls;

namespace KDSSample
{
    public partial class Form1 : Form
    {
        private enum ViewMode
        {
            Home,
            Completed,
            OrderDetail
        }

        private enum FocusTarget
        {
            HomeButton,
            CompletedButton,
            PageLeftButton,
            PageRightButton,
            PageMenuButton,
            OrderList,
            CompletedReturnButton
        }

        private const int HomeCapacity = 10;
        private const int HomeColumns = 5;
        private const int CardsPerPage = 10;
        private const int HeaderButtonHeight = 48;
        private const int HeaderCenterButtonsWidth = 242;
        private const int HeaderOrderButtonWidth = 102;
        private const int HeaderCompletedButtonWidth = 140;
        private const int HeaderRightButtonSize = 48;
        private const int RestoreToastDurationMs = 1500;
        private const int RestoreToastTopSpacing = 16;
        private const int VK_A = 0x41;
        private const int VK_B = 0x42;
        private const int VK_C = 0x43;
        private const int VK_D = 0x44;
        private const int VK_E = 0x45;
        private const int VK_F = 0x46;
        private const int VK_Z = 0x5A;
        private const string RemapDeviceId = "USB\\VID_0F39&PID_0203\\5&2BA6BF56&0&4";

        private readonly IOrderRepository _orderRepository = new OrderJsonLoader();
        private readonly IOrderSourceQuery _orderSourceQuery = new AppSettingsOrderSourceQuery();
        private readonly OrderSlaColorService _slaColorService = new OrderSlaColorService();
        private readonly OrderDomainService _orderDomainService = new OrderDomainService();
        private readonly Timer _slaRefreshTimer = new Timer();
        private readonly Timer _restoreToastTimer = new Timer();
        private readonly List<OrderItemViewModel> _detailItems = new List<OrderItemViewModel>();

        private readonly Dictionary<int, Keys> _deviceKeyMapping = new Dictionary<int, Keys>
        {
            // Requested mapping table for specified device.
            { (int)Keys.D1, Keys.D1 },
            { (int)Keys.D2, Keys.D2 },
            { (int)Keys.D3, Keys.D3 },
            { (int)Keys.D4, Keys.D4 },
            { (int)Keys.D5, Keys.D5 },
            { (int)Keys.D6, Keys.D6 },
            { (int)Keys.D7, Keys.D7 },
            { (int)Keys.D8, Keys.D8 },
            { (int)Keys.D9, Keys.D9 },
            { (int)Keys.D0, Keys.D0 },
            { VK_A, Keys.Up },
            { VK_B, Keys.Down },
            { VK_C, Keys.Left },
            { VK_D, Keys.Right },
            { VK_E, Keys.Home },
            { VK_F, Keys.End },
            { VK_Z, Keys.Enter }
        };
        private readonly HashSet<Keys> _suppressedLegacyKeys = new HashSet<Keys>();
        // Device name may be empty on some HID keyboard emulators; only these keys use fallback targeting.
        private readonly HashSet<int> _letterRemapSourceKeys = new HashSet<int>
        {
            VK_A,
            VK_B,
            VK_C,
            VK_D,
            VK_E,
            VK_F,
            VK_Z
        };

        private ViewMode _currentView = ViewMode.Home;
        private FocusTarget _currentFocus = FocusTarget.OrderList;
        private int _selectedHomeIndex;
        private int _selectedCompletedIndex;
        private int _selectedItemIndex;
        private int _homePageIndex;
        private int _completedPageIndex;
        private bool _runtimeInitialized;
        private bool _suppressInitialHighlight = false;
        private ToastNotificationControl _restoreToast;
        private LoadingOverlayControl _loadingOverlay;
        private readonly Timer _loadingTimer = new Timer();

        private IStationStrategy _strategy = new BackendStationStrategy();
        private readonly OrderLogService _logService = new OrderLogService();
        private readonly SelectedMenuPrintService _selectedMenuPrintService = new SelectedMenuPrintService();
        private readonly RawInputKeyboardRemapper _rawInputRemapper;
        private readonly KeyboardNavigationService _keyboardNavigation = new KeyboardNavigationService();
        private readonly KitchenOrderApplicationService _orderAppService;
        private readonly IMenuTextLocalizer _menuTextLocalizer = new FileMenuTextLocalizer();

        private bool IsFrontendMode => !_strategy.IsKeyboardMode;
        private Color ThemePageBackground => IsFrontendMode ? Color.FromArgb(223, 227, 231) : Color.Black;
        private Color ThemeCardAreaBackground => IsFrontendMode ? Color.FromArgb(223, 227, 231) : Color.Black;
        private Color ThemeHeaderButtonText => IsFrontendMode ? Color.FromArgb(75, 80, 86) : Color.FromArgb(170, 170, 170);
        private Color ThemeHeaderDivider => IsFrontendMode ? Color.FromArgb(202, 209, 215) : Color.FromArgb(85, 89, 93);

        protected override CreateParams CreateParams
        {
            get
            {
                const int WsExComposited = 0x02000000;
                var cp = base.CreateParams;
                if (!SystemInformation.TerminalServerSession)
                {
                    cp.ExStyle |= WsExComposited;
                }

                return cp;
            }
        }

        public Form1()
        {
            _rawInputRemapper = new RawInputKeyboardRemapper(RemapDeviceId, _deviceKeyMapping, _letterRemapSourceKeys);
            _orderAppService = new KitchenOrderApplicationService(_orderDomainService, HomeCapacity, _menuTextLocalizer);
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            InitializeMaterialSkin();
            ApplyUiLocalization();
            this.DoubleBuffered = true;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            InitializeRuntime();
        }

        private void InitializeMaterialSkin()
        {
            var skinManager = MaterialSkinManager.Instance;
            skinManager.Theme = MaterialSkinManager.Themes.DARK;
            skinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue800,
                Primary.Blue200, Accent.LightBlue400,
                TextShade.WHITE);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _rawInputRemapper.Register(Handle);
        }

        private void ApplyUiLocalization()
        {
            this.Text = _menuTextLocalizer.LocalizeUi("Window.Title");
            _modeLabel.Text = _menuTextLocalizer.LocalizeUi("Label.StationMode");
            _homeButton.Text = LocalizeUiOrDefault("Btn.Order", "Order");
            _completedButton.Text = LocalizeUiOrDefault("Btn.Completed", "Completed");
            _detailHint.Text = _menuTextLocalizer.LocalizeUi("Label.DetailHint");
            _printButton.Text = _menuTextLocalizer.LocalizeUi("Btn.PrintSelectedDoneItems");
        }

        private string LocalizeUiOrDefault(string key, string fallback)
        {
            var value = _menuTextLocalizer.LocalizeUi(key);
            return string.Equals(value, key, StringComparison.OrdinalIgnoreCase) ? fallback : value;
        }

        private void InitializeRuntime()
        {
            if (_runtimeInitialized)
            {
                return;
            }

            _runtimeInitialized = true;
            var source = _orderSourceQuery.GetOrderSource();
            _strategy = source == OrderSource.Frontend
                ? (IStationStrategy)new FrontendStationStrategy()
                : new BackendStationStrategy();

            BuildLayout();
            LoadDemoState();
        }

        private void BuildLayout()
        {
            LoadLogoImage();
            ApplyStationTheme();
            ApplyNavButtonsStyle();
            ApplyHeaderButtonIcons();
            _topBar.Paint += (_, e) =>
            {
                using (var pen = new Pen(ThemeHeaderDivider, 1))
                    e.Graphics.DrawLine(pen, 0, _topBar.Height - 1, _topBar.Width, _topBar.Height - 1);
            };
            LayoutTopBarControls();
            EnableDoubleBuffer(_homePanel);
            EnableDoubleBuffer(_completedCardsPanel);
            EnableDoubleBuffer(_completedPanel);
            EnableDoubleBuffer(_detailPanel);
            InitializeRestoreToast();

            if (_strategy.IsKeyboardMode)
            {
                KeyPreview = true;
                KeyDown += OnFormKeyDown;
            }

            _homeButton.Click += (_, __) => NavigateToButton(FocusTarget.HomeButton);
            _completedButton.Click += (_, __) => NavigateToButton(FocusTarget.CompletedButton);
            _logoLabel.Click += (_, __) => LoadDemoState();
            _pageLeftButton.Click += (_, __) => ChangePage(-1);
            _pageRightButton.Click += (_, __) => ChangePage(1);
            _pageMenuButton.Click += (_, __) => LoadDemoState();
            _itemsList.DrawItem += OnItemsListDrawItem;
            _itemsList.DoubleClick += (_, __) => ToggleSelectedItemDone();
            _printButton.Click += (_, __) => PrintSelectedDoneItems();

            Resize += OnFormResize;
            OnFormResize(this, EventArgs.Empty);

            _slaRefreshTimer.Interval = 3000;
            _slaRefreshTimer.Tick += (_, __) => ApplyHomeCardSlaColors();
            _slaRefreshTimer.Start();

            // Hide station mode switch in UI and keep current workflow fixed to Light mode behavior.
            _modeLabel.Visible = false;
            _printButton.Visible = true;
            _itemsList.SelectionMode = SelectionMode.MultiExtended;
            _homePanel.AutoScroll = false;
            UpdatePageIndicator();
            InitializeLoadingOverlay();
        }

        private void InitializeLoadingOverlay()
        {
            _loadingOverlay = new LoadingOverlayControl();
            Controls.Add(_loadingOverlay);
            _loadingOverlay.Bounds = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
            _loadingOverlay.Visible = false;

            _loadingTimer.Interval = 2000;
            _loadingTimer.Tick += (_, __) =>
            {
                _loadingTimer.Stop();
                _loadingOverlay.Visible = false;
            };

            Shown += OnFormShownShowOverlay;
        }

        private void OnFormShownShowOverlay(object sender, EventArgs e)
        {
            Shown -= OnFormShownShowOverlay;
            _loadingOverlay.Bounds = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
            _loadingOverlay.CaptureBackground(this);
            _loadingOverlay.BringToFront();
            _loadingOverlay.Visible = true;
            _loadingTimer.Start();
        }

        private void ApplyHeaderButtonIcons()
        {
            _pageLeftButton.Text = string.Empty;
            _pageRightButton.Text = string.Empty;
            _pageMenuButton.Text = string.Empty;

            _pageLeftButton.Icon = Properties.Resources.arrow_left;
            _pageRightButton.Icon = Properties.Resources.arrow_right;
            _pageMenuButton.Icon = Properties.Resources.reset_to_default;
        }

        private static void EnableDoubleBuffer(Control control)
        {
            if (control == null)
            {
                return;
            }

            var doubleBufferedProperty = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (doubleBufferedProperty != null)
            {
                doubleBufferedProperty.SetValue(control, true, null);
            }
        }

        private void LoadLogoImage()
        {
            try
            {
                _logoLabel.Image = Properties.Resources.Advantech;
            }
            catch { }
        }

        private void OnFormResize(object sender, EventArgs e)
        {
            ApplyNavButtonsStyle();
            LayoutTopBarControls();
            ResizeCardsInPanel(_homePanel);
            ResizeCardsInPanel(_completedCardsPanel);
            PositionRestoreToast();
            UpdatePageIndicator();
            if (_loadingOverlay != null)
                _loadingOverlay.Bounds = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
        }

        private void InitializeRestoreToast()
        {
            if (_restoreToast != null)
            {
                return;
            }

            _restoreToast = new ToastNotificationControl();
            Controls.Add(_restoreToast);
            _restoreToast.BringToFront();

            _restoreToastTimer.Interval = RestoreToastDurationMs;
            _restoreToastTimer.Tick += (_, __) => HideRestoreToast();

            PositionRestoreToast();
        }

        private void PositionRestoreToast()
        {
            if (_restoreToast == null)
            {
                return;
            }

            var x = Math.Max(0, (ClientSize.Width - _restoreToast.Width) / 2);
            var y = _topBar.Bottom + RestoreToastTopSpacing;
            _restoreToast.Location = new Point(x, y);
        }

        private void ShowRestoreToast(string orderId)
        {
            var messageFormat = LocalizeUiOrDefault("Msg.OrderRestored", "{0} Restored");
            var displayOrderId = string.IsNullOrWhiteSpace(orderId) ? "Order" : orderId;
            ShowToast(
                string.Format(messageFormat, displayOrderId),
                ToastNotificationKind.Success,
                ToastNotificationTheme.Light);
        }

        private void ShowPrintSuccessToast(string orderId)
        {
            var messageFormat = LocalizeUiOrDefault("Msg.OrderTicketPrinted", "{0} Ticket Printed");
            var displayOrderId = string.IsNullOrWhiteSpace(orderId) ? "Order" : orderId;
            ShowToast(
                string.Format(messageFormat, displayOrderId),
                ToastNotificationKind.Success,
                ToastNotificationTheme.Dark);
        }

        private void ShowPrintErrorToast(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            ShowToast(message, ToastNotificationKind.Error, ToastNotificationTheme.Dark);
        }

        private void ShowToast(string message, ToastNotificationKind kind, ToastNotificationTheme theme)
        {
            if (_restoreToast == null)
            {
                return;
            }

            _restoreToast.NotificationKind = kind;
            _restoreToast.NotificationTheme = theme;
            _restoreToast.MessageText = message;
            PositionRestoreToast();
            _restoreToast.Visible = true;
            _restoreToast.BringToFront();

            _restoreToastTimer.Stop();
            _restoreToastTimer.Start();
        }

        private void HideRestoreToast()
        {
            _restoreToastTimer.Stop();
            if (_restoreToast == null)
            {
                return;
            }

            _restoreToast.Visible = false;
        }

        private void ApplyStationTheme()
        {
            BackColor = ThemePageBackground;
            _topBar.BackColor = ThemePageBackground;
            _homePanel.BackColor = ThemeCardAreaBackground;
            _completedPanel.BackColor = ThemeCardAreaBackground;
            _completedCardsPanel.BackColor = ThemeCardAreaBackground;
            _detailPanel.BackColor = ThemeCardAreaBackground;

            // MaterialButton handles its own theming via MaterialSkinManager.
            // Just update page info label / divider colors.
            _pageInfoLabel.BackColor = ThemePageBackground;
            _pageInfoLabel.ForeColor = ThemeHeaderButtonText;
            _pageDividerLabel.BackColor = ThemePageBackground;
            _pageDividerLabel.ForeColor = ThemeHeaderDivider;
        }

        private void LayoutTopBarControls()
        {
            var centerX = Math.Max(12, (_topBar.ClientSize.Width - HeaderCenterButtonsWidth) / 2);
            var buttonY = Math.Max(0, (_topBar.ClientSize.Height - HeaderButtonHeight) / 2);

            _homeButton.SetBounds(centerX, buttonY, HeaderOrderButtonWidth, HeaderButtonHeight);
            _completedButton.SetBounds(centerX + HeaderOrderButtonWidth, buttonY, HeaderCompletedButtonWidth, HeaderButtonHeight);

            var rightMargin = 12;
            var menuX = _topBar.ClientSize.Width - rightMargin - HeaderRightButtonSize;
            var dividerWidth = 14;
            var spacing = 8;
            var rightX = menuX - spacing - HeaderRightButtonSize - dividerWidth;
            var pageWidth = Math.Max(110, TextRenderer.MeasureText(_pageInfoLabel.Text ?? "Page 1 of 1", _pageInfoLabel.Font).Width + 12);
            var pageX = rightX - spacing - pageWidth;
            var leftX = pageX - spacing - HeaderRightButtonSize;

            _pageLeftButton.SetBounds(leftX, buttonY, HeaderRightButtonSize, HeaderRightButtonSize);
            _pageInfoLabel.SetBounds(pageX, buttonY, pageWidth, HeaderRightButtonSize);
            _pageRightButton.SetBounds(rightX, buttonY, HeaderRightButtonSize, HeaderRightButtonSize);
            _pageDividerLabel.SetBounds(rightX + HeaderRightButtonSize, buttonY, dividerWidth, HeaderRightButtonSize);
            _pageMenuButton.SetBounds(menuX, buttonY, HeaderRightButtonSize, HeaderRightButtonSize);
        }

        private void UpdatePageIndicator()
        {
            var totalPages = GetTotalPagesForCurrentView();
            var pageIndex = ClampPageIndexForCurrentView();
            _pageInfoLabel.Text = string.Format("Page {0} of {1}", pageIndex + 1, totalPages);
            _pageLeftButton.Enabled = true;
            _pageRightButton.Enabled = true;
            LayoutTopBarControls();
        }

        private void ChangePage(int delta)
        {
            if (_currentView == ViewMode.OrderDetail)
            {
                return;
            }

            var totalPages = GetTotalPagesForCurrentView();
            var pageIndex = GetCurrentPageIndex();
            var nextPage = Math.Max(0, Math.Min(totalPages - 1, pageIndex + delta));
            if (nextPage == pageIndex)
            {
                return;
            }

            SetCurrentPageIndex(nextPage);
            if (_currentView == ViewMode.Home)
            {
                RebuildHomeCards();
                var pageStart = _homePageIndex * CardsPerPage;
                _selectedHomeIndex = _orderAppService.HomeOrderCount > pageStart
                    ? pageStart
                    : Math.Max(0, _orderAppService.HomeOrderCount - 1);
                RefreshSelectionAndInvalidateButtons();
            }
            else
            {
                ScrollToCurrentPage();
            }

            UpdatePageIndicator();
        }

        private int GetCurrentCardCountForPaging()
        {
            if (_currentView == ViewMode.Completed)
            {
                return _completedCardsPanel.Controls.Count;
            }

            return _orderAppService.HomeOrderCount;
        }

        private int GetTotalPagesForCurrentView()
        {
            var count = GetCurrentCardCountForPaging();
            return Math.Max(1, (int)Math.Ceiling(count / (double)CardsPerPage));
        }

        private int GetCurrentPageIndex()
        {
            return _currentView == ViewMode.Completed ? _completedPageIndex : _homePageIndex;
        }

        private void SetCurrentPageIndex(int pageIndex)
        {
            if (_currentView == ViewMode.Completed)
            {
                _completedPageIndex = pageIndex;
                return;
            }

            _homePageIndex = pageIndex;
        }

        private int ClampPageIndexForCurrentView()
        {
            var maxPage = GetTotalPagesForCurrentView() - 1;
            if (_currentView == ViewMode.Completed)
            {
                _completedPageIndex = Math.Max(0, Math.Min(_completedPageIndex, maxPage));
                return _completedPageIndex;
            }

            _homePageIndex = Math.Max(0, Math.Min(_homePageIndex, maxPage));
            return _homePageIndex;
        }

        private void ScrollToCurrentPage()
        {
            if (_currentView == ViewMode.Home)
            {
                return;
            }

            var panel = (ScrollableControl)_completedCardsPanel;
            var count = panel.Controls.Count;
            if (count == 0)
            {
                return;
            }

            var pageIndex = ClampPageIndexForCurrentView();
            var startIndex = Math.Min(count - 1, pageIndex * CardsPerPage);
            if (startIndex <= 0)
            {
                panel.AutoScrollPosition = new Point(0, 0);
                return;
            }

            panel.ScrollControlIntoView(panel.Controls[startIndex]);
        }

        private void ApplyNavButtonsStyle()
        {
            // MaterialButton handles its own rounded shape; no Region manipulation needed.
        }

        private void LoadDemoState()
        {
            var source = _orderSourceQuery.GetOrderSource();
            var incoming = _orderRepository.LoadOrders(source);

            _orderAppService.Initialize(incoming);
            _selectedHomeIndex = 0;
            _selectedItemIndex = 0;
            _homePageIndex = 0;
            _completedPageIndex = 0;
            _currentView = ViewMode.Home;
            _currentFocus = FocusTarget.OrderList;
            _suppressInitialHighlight = false;
            RebuildHomeCards();
            ShowHome();  // Initialize to Home view
        }

        private void ApplyHomeCardSlaColors()
        {
            var now = DateTime.Now;
            var homeCards = _orderAppService.GetHomeCards();
            for (var i = 0; i < _homePanel.Controls.Count; i++)
            {
                if (!(_homePanel.Controls[i] is OrderCardControl card))
                {
                    continue;
                }

                if (card.HomeIndex < 0 || card.HomeIndex >= homeCards.Count)
                {
                    continue;
                }

                var order = homeCards[card.HomeIndex];
                var color = _slaColorService.ResolveCardColor(order.CreatedAt, order.CompletedAt, now);
                var elapsed = now - order.CreatedAt;
                card.UpdateSlaDisplay(color, elapsed);
            }
        }

        private void ApplyHomeCardSlaColorAt(int index)
        {
            if (index < 0 || index >= _orderAppService.HomeOrderCount)
            {
                return;
            }

            if (!_orderAppService.TryGetHomeCard(index, out var cardData))
            {
                return;
            }

            OrderCardControl card = null;
            foreach (Control control in _homePanel.Controls)
            {
                if (control is OrderCardControl homeCard && homeCard.HomeIndex == index)
                {
                    card = homeCard;
                    break;
                }
            }

            if (card == null)
            {
                return;
            }

            var now = DateTime.Now;
            var color = _slaColorService.ResolveCardColor(cardData.CreatedAt, cardData.CompletedAt, now);
            var elapsed = now - cardData.CreatedAt;
            card.UpdateSlaDisplay(color, elapsed);
        }

        private void RefreshHomeCardAt(int index)
        {
            if (index < 0 || index >= _orderAppService.HomeOrderCount)
            {
                return;
            }

            if (!_orderAppService.TryGetHomeCard(index, out var cardData))
            {
                return;
            }

            OrderCardControl card = null;
            foreach (Control control in _homePanel.Controls)
            {
                if (control is OrderCardControl homeCard && homeCard.HomeIndex == index)
                {
                    card = homeCard;
                    break;
                }
            }

            if (card == null)
            {
                return;
            }

            card.Bind(cardData);
            card.IsEditing = _currentView == ViewMode.OrderDetail && index == _selectedHomeIndex;
            card.FocusedItemIndex = _selectedItemIndex;
            ApplyHomeCardSlaColorAt(index);
        }

        private void ShowHome()
        {
            _currentView = ViewMode.Home;
            _homePanel.Visible = true;
            _completedPanel.Visible = false;
            _detailPanel.Visible = false;

            _completedButton.Visible = true;
            _homeButton.Visible = true;

            // Active = contained (filled), inactive = outlined
            _homeButton.Type = MaterialButton.MaterialButtonType.Contained;
            _homeButton.HighEmphasis = true;
            _homeButton.UseAccentColor = true;
            _completedButton.Type = MaterialButton.MaterialButtonType.Outlined;
            _completedButton.HighEmphasis = false;
            _completedButton.UseAccentColor = false;
            _homeButton.ForeColor = Color.White;
            _completedButton.ForeColor = ThemeHeaderButtonText;

            _homePanel.AutoScrollPosition = new Point(0, 0);
            RefreshSelectionAndInvalidateButtons();
            ScrollToCurrentPage();
            UpdatePageIndicator();
            Focus();
        }

        private void ShowCompleted()
        {
            _currentView = ViewMode.Completed;
            _homePanel.Visible = false;
            _completedPanel.Visible = true;
            _detailPanel.Visible = false;

            _homeButton.Visible = true;
            _completedButton.Visible = true;

            // Active = contained (filled), inactive = outlined
            _completedButton.Type = MaterialButton.MaterialButtonType.Contained;
            _completedButton.HighEmphasis = true;
            _completedButton.UseAccentColor = true;
            _homeButton.Type = MaterialButton.MaterialButtonType.Outlined;
            _homeButton.HighEmphasis = false;
            _homeButton.UseAccentColor = false;
            _completedButton.ForeColor = Color.White;
            _homeButton.ForeColor = ThemeHeaderButtonText;

            RebuildCompletedCards();
            _completedCardsPanel.AutoScrollPosition = new Point(0, 0);

            // In keyboard mode, do not auto-highlight completed cards.
            if (_strategy.IsKeyboardMode)
            {
                _currentFocus = FocusTarget.CompletedButton;
                _selectedCompletedIndex = -1;
                ClearCompletedCardSelection();
            }
            else
            {
                _currentFocus = FocusTarget.OrderList;
            }

            InvalidateFocusButtons();
            ScrollToCurrentPage();
            UpdatePageIndicator();
            Focus();
        }

        private void NavigateToButton(FocusTarget target)
        {
            switch (target)
            {
                case FocusTarget.HomeButton:
                    ShowHome();
                    break;
                case FocusTarget.CompletedButton:
                    ShowCompleted();
                    break;
            }
            // Set focus AFTER ShowHome/ShowCompleted to ensure it's not overwritten
            _currentFocus = target;
            InvalidateFocusButtons();
        }

        private void EnterInlineEdit()
        {
            if (_selectedHomeIndex < 0 || _selectedHomeIndex >= _orderAppService.HomeOrderCount)
            {
                return;
            }

            // Enter detail mode with an initialized list so Up/Down works immediately.
            _currentView = ViewMode.OrderDetail;
            _currentFocus = FocusTarget.OrderList;
            _selectedItemIndex = 0;
            RefreshDetailItems();
            if (_detailItems.Count == 0)
            {
                _selectedItemIndex = -1;
            }

            RefreshSelection();
        }

        private void ExitInlineEdit()
        {
            _selectedItemIndex = 0;

            // End exit rule: if all items are green (Done), move to Completed;
            // otherwise, return to Home and keep blue focus on the same card.
            if (TryCompleteCurrentOrderOnExit())
            {
                return;
            }

            ShowHomeWithOrderListFocus();
        }

        private bool TryCompleteCurrentOrderOnExit()
        {
            if (!_orderAppService.TryCompleteOnDetailExit(_selectedHomeIndex, out var nextSelectedHomeIndex))
            {
                return false;
            }

            ExecuteCompleteOrder(_selectedHomeIndex, nextSelectedHomeIndex);
            return true;
        }

        private void ExecuteCompleteOrder(int completedIndex)
        {
            if (!_orderAppService.TryCompleteOrder(completedIndex, out var nextSelectedHomeIndex))
            {
                return;
            }

            ExecuteCompleteOrder(completedIndex, nextSelectedHomeIndex);
        }

        private void ExecuteCompleteOrder(int completedIndex, int nextSelectedHomeIndex)
        {
            _selectedHomeIndex = nextSelectedHomeIndex;
            _selectedItemIndex = 0;
            if (_orderAppService.HomeOrderCount == 0)
            {
                RebuildHomeCards();
                ShowCompleted();
                return;
            }

            RefreshHomeCardsFrom(Math.Max(0, completedIndex));

            ShowHome();
        }

        private void HandleFrontendPrint(int homeIndex)
        {
            if (homeIndex < 0 || homeIndex >= _orderAppService.HomeOrderCount)
            {
                return;
            }

            _selectedHomeIndex = homeIndex;
            _selectedItemIndex = 0;
            RefreshDetailItems();

            _itemsList.ClearSelected();
            for (var i = 0; i < _detailItems.Count; i++)
            {
                if (_detailItems[i].IsPrintableDone)
                {
                    _itemsList.SetSelected(i, true);
                }
            }

            PrintSelectedDoneItems();
        }

        private void HandleFrontendComplete(int homeIndex)
        {
            if (homeIndex < 0 || homeIndex >= _orderAppService.HomeOrderCount)
            {
                return;
            }

            _selectedHomeIndex = homeIndex;
            _selectedItemIndex = 0;
            ExecuteCompleteOrder(homeIndex);
        }

        private void ShowHomeWithOrderListFocus()
        {
            _currentView = ViewMode.Home;
            _homePanel.Visible = true;
            _completedPanel.Visible = false;
            _detailPanel.Visible = false;

            _completedButton.Visible = true;
            _homeButton.Visible = true;
            _currentFocus = FocusTarget.OrderList;
            _suppressInitialHighlight = false;

            RefreshSelectionAndInvalidateButtons();
            UpdatePageIndicator();
            ScrollToCurrentPage();
            if (_selectedHomeIndex >= 0 && _selectedHomeIndex < _homePanel.Controls.Count)
            {
                _homePanel.ScrollControlIntoView(_homePanel.Controls[_selectedHomeIndex]);
            }
            Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            var keyCode = keyData & Keys.KeyCode;
            // RawInput remap injects a new key path; suppress one original legacy key to prevent double actions.
            if (_suppressedLegacyKeys.Contains(keyCode))
            {
                _suppressedLegacyKeys.Remove(keyCode);
                return true;
            }

            if (!_strategy.IsKeyboardMode)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            var e = new KeyEventArgs(keyCode);
            OnFormKeyDown(this, e);

            if (e.Handled || e.SuppressKeyPress)
            {
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void RefreshDetailItems()
        {
            _itemsList.Items.Clear();
            _detailItems.Clear();

            if (_selectedHomeIndex < 0 || _selectedHomeIndex >= _orderAppService.HomeOrderCount)
            {
                return;
            }

            if (!_orderAppService.TryGetHomeCard(_selectedHomeIndex, out var homeCard))
            {
                return;
            }

            var detail = _orderAppService.GetOrderDetail(_selectedHomeIndex);
            for (var i = 0; i < detail.Items.Count; i++)
            {
                var viewModel = MapToItemViewModel(detail.Items[i]);
                _detailItems.Add(viewModel);
            }

            foreach (var item in _detailItems)
            {
                _itemsList.Items.Add(BuildItemText(item));
            }

            if (_detailItems.Count > 0)
            {
                _selectedItemIndex = Math.Max(0, Math.Min(_selectedItemIndex, _detailItems.Count - 1));
                _itemsList.SelectedIndex = _selectedItemIndex;
            }

            _printButton.Enabled = true;
        }

        private static string BuildItemText(OrderItemViewModel item)
        {
            return string.Format("[{0}] {1}  {2}", item.StatusMarker, item.ProductName, item.Modifiers);
        }

        private static OrderItemViewModel MapToItemViewModel(OrderItemDto item)
        {
            var marker = "◌";
            var textColor = Color.Gray;
            var isStrikethrough = false;

            switch (item.ItemStatus)
            {
                case ItemStatus.Pending:
                    marker = "○";
                    textColor = Color.White;
                    break;
                case ItemStatus.Done:
                    marker = "●";
                    textColor = Color.LimeGreen;
                    break;
                case ItemStatus.Printed:
                    marker = "◌";
                    textColor = Color.Gray;
                    break;
                case ItemStatus.Deleted:
                    marker = "○";
                    textColor = Color.Gray;
                    isStrikethrough = true;
                    break;
            }

            return new OrderItemViewModel
            {
                ProductName = item.ProductName,
                Modifiers = item.Modifiers,
                StatusMarker = marker,
                IsPrintableDone = item.IsPrintableDone,
                TextColor = textColor,
                ModifierColor = item.ItemStatus == ItemStatus.Printed || item.ItemStatus == ItemStatus.Deleted ? Color.Gray : Color.Red,
                IsStrikethrough = isStrikethrough
            };
        }

        private void OnItemsListDrawItem(object sender, DrawItemEventArgs e)
        {
            if (_detailItems.Count == 0)
            {
                return;
            }

            if (e.Index < 0 || e.Index >= _detailItems.Count)
            {
                return;
            }

            var isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var bgBrush = new SolidBrush(isSelected ? Color.FromArgb(45, 60, 75) : _itemsList.BackColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            if (isSelected)
            {
                var borderRect = e.Bounds;
                borderRect.Width -= 1;
                borderRect.Height -= 1;
                using (var borderPen = new Pen(Color.LightSkyBlue, 2))
                {
                    e.Graphics.DrawRectangle(borderPen, borderRect);
                }
            }

            var item = _detailItems[e.Index];
            var textBounds = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);

            var prefix = string.Format("[{0}] {1}", item.StatusMarker, item.ProductName);
            var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

            var textFont = _itemsList.Font;
            Font strikeFont = null;
            if (item.IsStrikethrough)
            {
                strikeFont = new Font(_itemsList.Font, _itemsList.Font.Style | FontStyle.Strikeout);
                textFont = strikeFont;
            }

            TextRenderer.DrawText(e.Graphics, prefix, textFont, textBounds, item.TextColor, flags);

            if (!string.IsNullOrWhiteSpace(item.Modifiers))
            {
                var prefixWithSpace = prefix + "  ";
                var prefixWidth = TextRenderer.MeasureText(e.Graphics, prefixWithSpace, textFont, new Size(int.MaxValue, int.MaxValue), flags).Width;
                var modifierBounds = new Rectangle(textBounds.X + prefixWidth, textBounds.Y, Math.Max(0, textBounds.Width - prefixWidth), textBounds.Height);
                if (modifierBounds.Width > 0)
                {
                    TextRenderer.DrawText(e.Graphics, item.Modifiers, textFont, modifierBounds, item.ModifierColor, flags);
                }
            }

            strikeFont?.Dispose();

            e.DrawFocusRectangle();
        }

        private void ToggleSelectedItemDone()
        {
            if (!_orderAppService.TryToggleItemDone(_selectedHomeIndex, _selectedItemIndex, out var normalizedItemIndex))
            {
                return;
            }

            _selectedItemIndex = normalizedItemIndex;

            RefreshDetailItems();
            RefreshHomeCardAt(_selectedHomeIndex);
            CheckAndCompleteCurrentOrder();
        }

        private void PrintSelectedDoneItems()
        {
            if (_selectedHomeIndex < 0 || _selectedHomeIndex >= _orderAppService.HomeOrderCount)
            {
                return;
            }

            var targets = new List<int>();
            foreach (int index in _itemsList.SelectedIndices)
            {
                targets.Add(index);
            }

            if (targets.Count == 0)
            {
                ShowPrintErrorToast(_menuTextLocalizer.LocalizeUi("Msg.SelectItemsToPrint"));
                return;
            }

            var detail = _orderAppService.GetOrderDetail(_selectedHomeIndex);
            var printableIndices = targets
                .Where(index => index >= 0 && index < detail.Items.Count)
                .Where(index => detail.Items[index].IsPrintableDone)
                .Distinct()
                .OrderBy(index => index)
                .ToList();

            if (printableIndices.Count == 0)
            {
                _detailHint.Text = _menuTextLocalizer.LocalizeUi("Msg.NoDoneItemSelected");
                ShowPrintErrorToast(LocalizeUiOrDefault("Msg.TicketAlreadyPrinted", "This ticket has already been printed."));
                return;
            }

            try
            {
                var printableItems = printableIndices
                    .Select(index => detail.Items[index])
                    .ToList();

                _selectedMenuPrintService.PrintSelectedItems(detail.OrderId, printableItems);
            }
            catch (Exception ex)
            {
                var failMessage = LocalizeUiOrDefault("Msg.PrintFailed", "列印失敗");
                ShowPrintErrorToast(string.Format("{0}: {1}", failMessage, ex.Message));
                return;
            }

            var printResult = _orderAppService.PrintDoneItemsWithResult(_selectedHomeIndex, printableIndices);
            var printedCount = printResult.PrintedCount;

            if (printResult.PrintedCount > 0)
            {
                _logService.LogPrint(printResult.OrderId, printResult.PrintedItemNames);
            }

            _detailHint.Text = printedCount > 0
                ? string.Format(_menuTextLocalizer.LocalizeUi("Msg.PrintedLabels"), printedCount)
                : _menuTextLocalizer.LocalizeUi("Msg.NoDoneItemSelected");

            if (printedCount > 0)
            {
                ShowPrintSuccessToast(printResult.OrderId);
            }
            else
            {
                ShowPrintErrorToast(LocalizeUiOrDefault("Msg.TicketAlreadyPrinted", "This ticket has already been printed."));
            }

            RefreshDetailItems();
            RefreshHomeCardAt(_selectedHomeIndex);
            CheckAndCompleteCurrentOrder();
        }

        private void DeleteSelectedItem()
        {
            if (!_orderAppService.TryDeleteItem(_selectedHomeIndex, ref _selectedItemIndex))
            {
                return;
            }

            RefreshDetailItems();
            RefreshHomeCardAt(_selectedHomeIndex);
            CheckAndCompleteCurrentOrder();
        }

        private void CheckAndCompleteCurrentOrder()
        {
            if (!_orderAppService.IsCurrentOrderReadyToComplete(_selectedHomeIndex, true))
            {
                return;
            }
            ExecuteCompleteOrder(_selectedHomeIndex);
        }

        private void RebuildHomeCards()
        {
            _homePanel.SuspendLayout();
            _homePanel.Controls.Clear();

            var homeCards = _orderAppService.GetHomeCards();
            var totalCount = homeCards.Count;
            var maxPage = Math.Max(0, (int)Math.Ceiling(totalCount / (double)CardsPerPage) - 1);
            _homePageIndex = Math.Max(0, Math.Min(_homePageIndex, maxPage));
            var startIndex = _homePageIndex * CardsPerPage;
            var endExclusive = Math.Min(totalCount, startIndex + CardsPerPage);

            for (var absoluteIndex = startIndex; absoluteIndex < endExclusive; absoluteIndex++)
            {
                var card = new OrderCardControl();
                card.HomeIndex = absoluteIndex;
                card.SetStationTheme(_strategy.IsKeyboardMode);
                card.Localizer = _menuTextLocalizer;
                card.Bind(homeCards[absoluteIndex]);
                card.Selected = _strategy.IsKeyboardMode && absoluteIndex == _selectedHomeIndex;
                card.Click += (_, __) =>
                {
                    _suppressInitialHighlight = false;
                    _currentFocus = FocusTarget.OrderList;
                    _selectedHomeIndex = card.HomeIndex;
                    RefreshSelection();
                };

                foreach (Control child in card.Controls)
                {
                    child.Click += (_, __) =>
                    {
                        _suppressInitialHighlight = false;
                        _currentFocus = FocusTarget.OrderList;
                        _selectedHomeIndex = card.HomeIndex;
                        RefreshSelection();
                    };
                }

                _strategy.ConfigureCard(card, HandleFrontendPrint, HandleFrontendComplete);
                card.ItemToggleRequested += itemIndex => HandleFrontendItemToggle(card.HomeIndex, itemIndex);

                _homePanel.Controls.Add(card);
            }

            ResizeCardsInPanel(_homePanel);
            _homePanel.ResumeLayout();
            RefreshSelection();
            ApplyHomeCardSlaColors();
            UpdatePageIndicator();
        }

        private void RefreshHomeCardsFrom(int startIndex)
        {
            RebuildHomeCards();
        }

        private OrderCardControl CreateHomeCard(int homeIndex)
        {
            var card = new OrderCardControl();
            card.HomeIndex = homeIndex;
            card.SetStationTheme(_strategy.IsKeyboardMode);
            card.Localizer = _menuTextLocalizer;
            card.Click += (_, __) =>
            {
                _suppressInitialHighlight = false;
                _currentFocus = FocusTarget.OrderList;
                _selectedHomeIndex = card.HomeIndex;
                RefreshSelection();
            };

            foreach (Control child in card.Controls)
            {
                child.Click += (_, __) =>
                {
                    _suppressInitialHighlight = false;
                    _currentFocus = FocusTarget.OrderList;
                    _selectedHomeIndex = card.HomeIndex;
                    RefreshSelection();
                };
            }

            _strategy.ConfigureCard(card, HandleFrontendPrint, HandleFrontendComplete);
            card.ItemToggleRequested += itemIndex => HandleFrontendItemToggle(card.HomeIndex, itemIndex);

            return card;
        }

        private void RebuildCompletedCards()
        {
            _completedCardsPanel.SuspendLayout();
            _completedCardsPanel.Controls.Clear();
            _selectedCompletedIndex = -1;

            var completed = _orderAppService.GetCompletedCards();
            for (var i = 0; i < completed.Count; i++)
            {
                var cardIndex = i;
                var card = new OrderCardControl();
                card.SetStationTheme(_strategy.IsKeyboardMode);
                card.Localizer = _menuTextLocalizer;
                card.Bind(completed[i]);
                card.Selected = false;
                card.IsEditing = false;
                card.FocusedItemIndex = -1;
                card.CompletedMode = true;
                card.ReturnButtonFocused = false;

                // Frontend mode: click to return
                if (!_strategy.IsKeyboardMode)
                {
                    card.ReturnRequested += (_, __) =>
                    {
                        _selectedCompletedIndex = cardIndex;
                        ReturnCompletedOrder();
                    };
                }
                // Backend mode: return button will be handled by keyboard navigation
                else
                {
                    card.ReturnRequested += (_, __) => ReturnCompletedOrder();
                }

                _completedCardsPanel.Controls.Add(card);
            }

            ResizeCardsInPanel(_completedCardsPanel);
            _completedCardsPanel.ResumeLayout();
            UpdatePageIndicator();
        }

        private void ResizeCardsInPanel(Control panel)
        {
            var availableWidth = Math.Max(0, panel.ClientSize.Width - panel.Padding.Horizontal);
            var availableHeight = Math.Max(0, panel.ClientSize.Height - panel.Padding.Vertical);
            var cardWidth = Math.Max(220, availableWidth / HomeColumns - 17);
            var cardHeight = Math.Max(180, availableHeight / 2 - 17);

            foreach (Control control in panel.Controls)
            {
                control.Width = cardWidth;
                control.Height = cardHeight;
            }
        }

        private void RefreshSelection()
        {
            var shouldHighlightOrder = _strategy.IsKeyboardMode &&
                !_suppressInitialHighlight &&
                (_currentFocus == FocusTarget.OrderList || _currentView == ViewMode.OrderDetail);

            for (var i = 0; i < _homePanel.Controls.Count; i++)
            {
                if (_homePanel.Controls[i] is OrderCardControl card)
                {
                    var isCurrent = card.HomeIndex == _selectedHomeIndex;
                    card.Selected = shouldHighlightOrder && isCurrent;
                    card.IsEditing = _currentView == ViewMode.OrderDetail && isCurrent;
                    card.FocusedItemIndex = _selectedItemIndex;
                }
            }
        }

        private void MoveHomeSelection(int dx, int dy)
        {
            var pageCount = _homePanel.Controls.Count;
            if (pageCount == 0)
            {
                _selectedHomeIndex = 0;
                _currentFocus = FocusTarget.OrderList;
                RefreshSelection();
                return;
            }

            var pageStart = _homePageIndex * CardsPerPage;
            var localSelected = _selectedHomeIndex - pageStart;
            if (localSelected < 0 || localSelected >= pageCount)
            {
                localSelected = 0;
            }

            var delta = dx + dy * HomeColumns;
            var nextLocal = localSelected + delta;
            if (nextLocal < 0)
            {
                nextLocal = 0;
            }
            else if (nextLocal >= pageCount)
            {
                nextLocal = pageCount - 1;
            }

            _selectedHomeIndex = pageStart + nextLocal;
            _currentFocus = FocusTarget.OrderList;
            RefreshSelection();
        }

        private void OnFormKeyDown(object sender, KeyEventArgs e)
        {
            if (_currentView == ViewMode.OrderDetail)
            {
                HandleDetailKeys(e);
                return;
            }

            if (_suppressInitialHighlight)
            {
                _suppressInitialHighlight = false;
                RefreshSelectionAndInvalidateButtons();
            }

            // 如果處於鍵盤模式且目前為 Completed 視圖，但沒有任何完成卡牌，則忽略大部分鍵盤按下。
            // 允許 Left/Right 鍵繼續處理，以便使用者能切回 Order view（例如移動 header 焦點）。
            if (_strategy.IsKeyboardMode && _currentView == ViewMode.Completed && _completedCardsPanel.Controls.Count == 0)
            {
                if (e.KeyCode != Keys.Left && e.KeyCode != Keys.Right && e.KeyCode != Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
            }

            // Completed view: handle return button focus separately
            if (_currentView == ViewMode.Completed && _currentFocus == FocusTarget.CompletedReturnButton)
            {
                HandleCompletedReturnButtonKeys(e);
                return;
            }

            // Handle button navigation (when focus is on any header button)
            if (_currentFocus != FocusTarget.OrderList)
            {
                HandleButtonKeys(e);
                return;
            }

            if (_currentView == ViewMode.Home)
            {
                HandleHomeKeys(e);
                return;
            }

            if (_currentView == ViewMode.Completed)
            {
                HandleCompletedKeys(e);
                return;
            }
        }

        private void HandleCompletedKeys(KeyEventArgs e)
        {
            // Focus is on order list
            switch (e.KeyCode)
            {
                case Keys.Home:
                    _keyboardNavigation.HandleHomeKeyInCompletedView(
                        _strategy.IsKeyboardMode,
                        _currentView == ViewMode.Completed,
                        () => NavigateToButton(FocusTarget.HomeButton),
                        ShowHome,
                        FocusOrderListFirst);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Up:
                case Keys.Left:
                    if (_selectedCompletedIndex == 0)
                    {
                        _currentFocus = FocusTarget.CompletedButton;
                        ClearCompletedCardSelection();
                        InvalidateFocusButtons();
                    }
                    else
                    {
                        MoveCompletedSelection(-1, 0);
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Down:
                case Keys.Right:
                    MoveCompletedSelection(1, 0);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.End:
                    _currentFocus = FocusTarget.CompletedButton;
                    ClearCompletedCardSelection();
                    InvalidateFocusButtons();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Enter:
                    // Enter on completed card returns it directly to order list.
                    ReturnCompletedOrder();
                    _currentFocus = FocusTarget.OrderList;
                    MarkCompletedReturnButtonFocused(false);
                    if (_completedCardsPanel.Controls.Count > 0)
                    {
                        if (_selectedCompletedIndex < 0)
                        {
                            _selectedCompletedIndex = 0;
                        }

                        MarkCompletedCardFocused();
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void HandleCompletedReturnButtonKeys(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Home:
                    _keyboardNavigation.HandleHomeKeyInCompletedView(
                        _strategy.IsKeyboardMode,
                        _currentView == ViewMode.Completed,
                        () => NavigateToButton(FocusTarget.HomeButton),
                        ShowHome,
                        FocusOrderListFirst);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Up:
                case Keys.Left:
                    // Back to card selection
                    _currentFocus = FocusTarget.OrderList;
                    MarkCompletedReturnButtonFocused(false);
                    MarkCompletedCardFocused();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Down:
                case Keys.Right:
                case Keys.End:
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Enter:
                    ReturnCompletedOrder();
                    _currentFocus = FocusTarget.OrderList;
                    MarkCompletedReturnButtonFocused(false);
                    if (_completedCardsPanel.Controls.Count > 0)
                    {
                        MarkCompletedCardFocused();
                    }
                    else
                    {
                        ShowHome();
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void FocusCompletedListFirst()
        {
            _currentFocus = FocusTarget.OrderList;
            if (_completedCardsPanel.Controls.Count > 0)
            {
                _selectedCompletedIndex = 0;
                MarkCompletedCardFocused();
            }
            InvalidateFocusButtons();
        }

        private void ClearCompletedCardSelection()
        {
            _selectedCompletedIndex = -1;
            for (int i = 0; i < _completedCardsPanel.Controls.Count; i++)
            {
                var card = _completedCardsPanel.Controls[i] as OrderCardControl;
                if (card != null)
                {
                    card.Selected = false;
                    card.ReturnButtonFocused = false;
                }
            }
        }

        private void MoveCompletedSelection(int dx, int dy)
        {
            var count = _completedCardsPanel.Controls.Count;
            if (count == 0) return;

            if (_selectedCompletedIndex < 0)
            {
                _selectedCompletedIndex = 0;
                MarkCompletedCardFocused();
                return;
            }

            _selectedCompletedIndex = (_selectedCompletedIndex + dx) % count;
            if (_selectedCompletedIndex < 0)
                _selectedCompletedIndex = count - 1;

            MarkCompletedCardFocused();
        }

        private void MarkCompletedCardFocused()
        {
            for (int i = 0; i < _completedCardsPanel.Controls.Count; i++)
            {
                var card = _completedCardsPanel.Controls[i] as OrderCardControl;
                if (card != null)
                {
                    card.Selected = (i == _selectedCompletedIndex);
                    card.ReturnButtonFocused = false;
                }
            }
        }

        private void MarkCompletedReturnButtonFocused(bool focused)
        {
            for (int i = 0; i < _completedCardsPanel.Controls.Count; i++)
            {
                var card = _completedCardsPanel.Controls[i] as OrderCardControl;
                if (card != null)
                {
                    card.ReturnButtonFocused = focused && (i == _selectedCompletedIndex);
                }
            }
        }

        private void ReturnCompletedOrder()
        {
            if (_selectedCompletedIndex < 0 || _selectedCompletedIndex >= _completedCardsPanel.Controls.Count)
                return;

            var card = _completedCardsPanel.Controls[_selectedCompletedIndex] as OrderCardControl;
            if (card?.BoundOrder == null) return;
            var restoredOrderId = card.BoundOrder.OrderId;

            _orderAppService.ReturnCompletedOrder(_selectedCompletedIndex);
            RebuildHomeCards();
            RebuildCompletedCards();
            if (_completedCardsPanel.Controls.Count > 0)
            {
                _selectedCompletedIndex = Math.Min(_selectedCompletedIndex, _completedCardsPanel.Controls.Count - 1);
                MarkCompletedCardFocused();
            }
            else
            {
                ShowHome();
            }

            ShowRestoreToast(restoredOrderId);
        }

        private void HandleButtonKeys(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Home:
                    if (_currentView == ViewMode.Completed)
                    {
                        _keyboardNavigation.HandleHomeKeyInCompletedView(
                            _strategy.IsKeyboardMode,
                            _currentView == ViewMode.Completed,
                            () => NavigateToButton(FocusTarget.HomeButton),
                            ShowHome,
                            FocusOrderListFirst);
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        return;
                    }
                    break;
                case Keys.Right:
                    MoveHeaderFocusRight();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                case Keys.Left:
                    MoveHeaderFocusLeft();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                case Keys.Down:
                    if (_currentView == ViewMode.Home)
                    {
                        FocusOrderListFirst();
                    }
                    else if (_currentView == ViewMode.Completed)
                    {
                        FocusCompletedListFirst();
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                case Keys.Enter:
                    if (_currentView == ViewMode.Completed && _currentFocus == FocusTarget.CompletedButton)
                    {
                        FocusCompletedListFirst();
                    }
                    else
                    {
                        ActivateCurrentHeaderButton();
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
            }

            if (_keyboardNavigation.TryMapOrderHotKey(e.KeyCode, out var mappedIndex))
            {
                EnsureHomeView();
                ApplyOrderHotKeySelection(mappedIndex);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void MoveHeaderFocusRight()
        {
            switch (_currentFocus)
            {
                case FocusTarget.HomeButton:
                    _currentFocus = FocusTarget.CompletedButton;
                    break;
                case FocusTarget.CompletedButton:
                    _currentFocus = FocusTarget.PageLeftButton;
                    break;
                case FocusTarget.PageLeftButton:
                    _currentFocus = FocusTarget.PageRightButton;
                    break;
                case FocusTarget.PageRightButton:
                    _currentFocus = FocusTarget.PageMenuButton;
                    break;
                case FocusTarget.PageMenuButton:
                    if (_currentView == ViewMode.Home)
                    {
                        FocusOrderListFirst();
                    }
                    return;
            }
            InvalidateFocusButtons();
        }

        private void MoveHeaderFocusLeft()
        {
            switch (_currentFocus)
            {
                case FocusTarget.CompletedButton:
                    _currentFocus = FocusTarget.HomeButton;
                    break;
                case FocusTarget.PageLeftButton:
                    _currentFocus = FocusTarget.CompletedButton;
                    break;
                case FocusTarget.PageRightButton:
                    _currentFocus = FocusTarget.PageLeftButton;
                    break;
                case FocusTarget.PageMenuButton:
                    _currentFocus = FocusTarget.PageRightButton;
                    break;
                case FocusTarget.HomeButton:
                    return;
            }
            InvalidateFocusButtons();
        }

        private void ActivateCurrentHeaderButton()
        {
            switch (_currentFocus)
            {
                case FocusTarget.HomeButton:
                    NavigateToButton(FocusTarget.HomeButton);
                    break;
                case FocusTarget.CompletedButton:
                    NavigateToButton(FocusTarget.CompletedButton);
                    break;
                case FocusTarget.PageLeftButton:
                    ChangePage(-1);
                    break;
                case FocusTarget.PageRightButton:
                    ChangePage(1);
                    break;
                case FocusTarget.PageMenuButton:
                    LoadDemoState();
                    break;
            }
        }

        private void HandleHomeKeys(KeyEventArgs e)
        {
            if (!TryGetLocalHomeSelection(out var localSelected))
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Left || e.KeyCode == Keys.Home || e.KeyCode == Keys.End)
                {
                    _currentFocus = FocusTarget.HomeButton;
                    RefreshSelectionAndInvalidateButtons();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                return;
            }

            var isFirstCardOnPage = localSelected == 0;
            var isTopRow = localSelected >= 0 && localSelected < HomeColumns;

            // UP from top row → Home button (Order)
            if (e.KeyCode == Keys.Up && isTopRow)
            {
                _currentFocus = FocusTarget.HomeButton;
                RefreshSelectionAndInvalidateButtons();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            // LEFT from first card on page → Page Menu (#)
            if (e.KeyCode == Keys.Left && isFirstCardOnPage)
            {
                _currentFocus = FocusTarget.PageMenuButton;
                RefreshSelectionAndInvalidateButtons();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (_keyboardNavigation.TryMapOrderHotKey(e.KeyCode, out var mappedIndex))
            {
                ApplyOrderHotKeySelection(mappedIndex);
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Left:
                    MoveHomeSelection(-1, 0);
                    e.Handled = true;
                    break;
                case Keys.Right:
                    MoveHomeSelection(1, 0);
                    e.Handled = true;
                    break;
                case Keys.Up:
                    MoveHomeSelection(0, -1);
                    e.Handled = true;
                    break;
                case Keys.Down:
                    MoveHomeSelection(0, 1);
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    HandleKeyboardDeleteOnHome();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
                case Keys.Enter:
                    EnterInlineEdit();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
                case Keys.End:
                case Keys.Home:
                    _currentFocus = FocusTarget.HomeButton;
                    RefreshSelectionAndInvalidateButtons();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void FocusHomeButton()
        {
            _currentFocus = FocusTarget.HomeButton;
            InvalidateFocusButtons();
        }

        private void FocusCompletedButton()
        {
            _currentFocus = FocusTarget.CompletedButton;
            RefreshSelectionAndInvalidateButtons();
        }

        private void FocusOrderListFirst()
        {
            _currentFocus = FocusTarget.OrderList;
            if (_homePanel.Controls.Count > 0)
            {
                _selectedHomeIndex = (_homePanel.Controls[0] as OrderCardControl)?.HomeIndex ?? (_homePageIndex * CardsPerPage);
                RefreshSelection();
            }

            InvalidateFocusButtons();
        }

        private bool TryGetLocalHomeSelection(out int localSelected)
        {
            localSelected = -1;
            var pageCount = _homePanel.Controls.Count;
            if (pageCount == 0)
            {
                return false;
            }

            var pageStart = _homePageIndex * CardsPerPage;
            localSelected = _selectedHomeIndex - pageStart;
            if (localSelected < 0 || localSelected >= pageCount)
            {
                // Keep keyboard navigation anchored to the first visible card of current page.
                _selectedHomeIndex = (_homePanel.Controls[0] as OrderCardControl)?.HomeIndex ?? pageStart;
                localSelected = 0;
            }

            return true;
        }

        private void EnsureHomeView()
        {
            if (_currentView != ViewMode.Home)
            {
                ShowHome();
            }
        }

        private void ApplyOrderHotKeySelection(int mappedIndex)
        {
            _currentFocus = FocusTarget.OrderList;
            var pageStart = _homePageIndex * CardsPerPage;
            var absoluteIndex = pageStart + mappedIndex;
            if (mappedIndex >= 0 && mappedIndex < CardsPerPage && absoluteIndex < _orderAppService.HomeOrderCount)
            {
                _selectedHomeIndex = absoluteIndex;
            }

            RefreshSelectionAndInvalidateButtons();
        }

        private void InvalidateFocusButtons()
        {
            _homeButton.KeyboardFocusFrame = _currentFocus == FocusTarget.HomeButton;
            _completedButton.KeyboardFocusFrame = _currentFocus == FocusTarget.CompletedButton;
            _pageLeftButton.KeyboardFocusFrame = _currentFocus == FocusTarget.PageLeftButton;
            _pageRightButton.KeyboardFocusFrame = _currentFocus == FocusTarget.PageRightButton;
            _pageMenuButton.KeyboardFocusFrame = _currentFocus == FocusTarget.PageMenuButton;

            _homeButton.Invalidate();
            _completedButton.Invalidate();
            _pageLeftButton.Invalidate();
            _pageRightButton.Invalidate();
            _pageMenuButton.Invalidate();
        }

        private void RefreshSelectionAndInvalidateButtons()
        {
            RefreshSelection();
            InvalidateFocusButtons();
        }

        private void DeleteSelectedOrderFromHome()
        {
            var count = _orderAppService.HomeOrderCount;
            if (count == 0 || _selectedHomeIndex < 0 || _selectedHomeIndex >= count)
            {
                return;
            }

            if (!_orderAppService.TryDeleteOrderFromHome(_selectedHomeIndex, out var nextSelectedHomeIndex))
            {
                return;
            }

            var newCount = _orderAppService.HomeOrderCount;
            if (newCount == 0)
            {
                _selectedHomeIndex = 0;
                ShowHome();
                return;
            }

            _selectedHomeIndex = Math.Max(0, Math.Min(nextSelectedHomeIndex, newCount - 1));
            _currentFocus = FocusTarget.OrderList;
            RebuildHomeCards();
        }

        private void HandleDetailKeys(KeyEventArgs e)
        {
            var hasSelectedOrder = _selectedHomeIndex >= 0 && _selectedHomeIndex < _orderAppService.HomeOrderCount;
            var hasItems = hasSelectedOrder && _detailItems.Count > 0;

            _keyboardNavigation.HandleDetailKeys(
                e,
                hasSelectedOrder,
                hasItems,
                MoveDetailSelectionUp,
                MoveDetailSelectionDown,
                ToggleSelectedItemDone,
                ExitInlineEdit,
                DeleteSelectedItem,
                PrintSelectedDoneItems);
        }

        private void HandleKeyboardDeleteOnHome()
        {
            // Keyboard mode DEL on card layer should not remove order cards.
        }

        private void MoveDetailSelectionUp()
        {
            _selectedItemIndex = Math.Max(0, _selectedItemIndex - 1);
            RefreshSelection();
        }

        private void MoveDetailSelectionDown()
        {
            var max = _detailItems.Count - 1;
            _selectedItemIndex = Math.Min(max, _selectedItemIndex + 1);
            RefreshSelection();
        }

        private void HandleFrontendItemToggle(int homeIndex, int itemIndex)
        {
            if (_strategy.IsKeyboardMode)
            {
                return;
            }

            if (!_orderAppService.TryToggleItemDone(homeIndex, itemIndex, out _))
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                RefreshHomeCardAt(homeIndex);
                if (_selectedHomeIndex == homeIndex)
                {
                    RefreshDetailItems();
                    CheckAndCompleteCurrentOrder();
                }
            }));
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == RawInputKeyboardRemapper.WmInput &&
                _rawInputRemapper.TryMapInput(m.LParam, out var sourceKey, out var mappedKey))
            {
                _suppressedLegacyKeys.Add(sourceKey);
                var e = new KeyEventArgs(mappedKey);
                OnFormKeyDown(this, e);
            }

            base.WndProc(ref m);
        }
    }
}

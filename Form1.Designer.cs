namespace KDSSample
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this._topBar = new System.Windows.Forms.Panel();
            this._pageMenuButton = new KDSSample.Controls.FocusableMaterialButton();
            this._pageDividerLabel = new System.Windows.Forms.Label();
            this._pageRightButton = new KDSSample.Controls.FocusableMaterialButton();
            this._pageInfoLabel = new System.Windows.Forms.Label();
            this._pageLeftButton = new KDSSample.Controls.FocusableMaterialButton();
            this._logoLabel = new System.Windows.Forms.PictureBox();
            this._modeLabel = new System.Windows.Forms.Label();
            this._completedButton = new KDSSample.Controls.FocusableMaterialButton();
            this._homeButton = new KDSSample.Controls.FocusableMaterialButton();
            this._completedPanel = new System.Windows.Forms.Panel();
            this._completedCardsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._detailPanel = new System.Windows.Forms.Panel();
            this._itemsList = new System.Windows.Forms.ListBox();
            this._detailHint = new System.Windows.Forms.Label();
            this._printButton = new MaterialSkin.Controls.MaterialButton();
            this._detailTitle = new System.Windows.Forms.Label();
            this._homePanel = new System.Windows.Forms.FlowLayoutPanel();
            this._topBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._logoLabel)).BeginInit();
            this._completedPanel.SuspendLayout();
            this._detailPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _topBar
            // 
            this._topBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this._topBar.Controls.Add(this._pageMenuButton);
            this._topBar.Controls.Add(this._pageDividerLabel);
            this._topBar.Controls.Add(this._pageRightButton);
            this._topBar.Controls.Add(this._pageInfoLabel);
            this._topBar.Controls.Add(this._pageLeftButton);
            this._topBar.Controls.Add(this._logoLabel);
            this._topBar.Controls.Add(this._modeLabel);
            this._topBar.Controls.Add(this._completedButton);
            this._topBar.Controls.Add(this._homeButton);
            this._topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._topBar.Location = new System.Drawing.Point(0, 0);
            this._topBar.Name = "_topBar";
            this._topBar.Padding = new System.Windows.Forms.Padding(12, 24, 12, 24);
            this._topBar.Size = new System.Drawing.Size(1920, 96);
            this._topBar.TabIndex = 0;
            // 
            // _pageMenuButton
            // 
            this._pageMenuButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._pageMenuButton.AutoSize = false;
            this._pageMenuButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._pageMenuButton.CharacterCasing = MaterialSkin.Controls.MaterialButton.CharacterCasingEnum.Normal;
            this._pageMenuButton.CustomContentColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this._pageMenuButton.CustomContentGap = 4;
            this._pageMenuButton.CustomIconColor = System.Drawing.Color.Empty;
            this._pageMenuButton.CustomOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(209)))), ((int)(((byte)(215)))));
            this._pageMenuButton.CustomOutlineEnabled = false;
            this._pageMenuButton.CustomOutlineRadius = 8;
            this._pageMenuButton.CustomOutlineWidth = 1;
            this._pageMenuButton.CustomSurfaceColor = System.Drawing.Color.White;
            this._pageMenuButton.CustomSurfaceEnabled = false;
            this._pageMenuButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this._pageMenuButton.Depth = 0;
            this._pageMenuButton.DrawShadows = false;
            this._pageMenuButton.HighEmphasis = false;
            this._pageMenuButton.Icon = null;
            this._pageMenuButton.KeepOutlineWhenDisabled = false;
            this._pageMenuButton.KeyboardFocusFrame = false;
            this._pageMenuButton.Location = new System.Drawing.Point(1878, 24);
            this._pageMenuButton.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._pageMenuButton.MouseState = MaterialSkin.MouseState.HOVER;
            this._pageMenuButton.Name = "_pageMenuButton";
            this._pageMenuButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this._pageMenuButton.Size = new System.Drawing.Size(48, 48);
            this._pageMenuButton.TabIndex = 8;
            this._pageMenuButton.Text = "#";
            this._pageMenuButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this._pageMenuButton.UseAccentColor = false;
            // 
            // _pageDividerLabel
            // 
            this._pageDividerLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._pageDividerLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this._pageDividerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this._pageDividerLabel.Location = new System.Drawing.Point(1858, 24);
            this._pageDividerLabel.Name = "_pageDividerLabel";
            this._pageDividerLabel.Size = new System.Drawing.Size(14, 48);
            this._pageDividerLabel.TabIndex = 7;
            this._pageDividerLabel.Text = "|";
            this._pageDividerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _pageRightButton
            // 
            this._pageRightButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._pageRightButton.AutoSize = false;
            this._pageRightButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._pageRightButton.CharacterCasing = MaterialSkin.Controls.MaterialButton.CharacterCasingEnum.Normal;
            this._pageRightButton.CustomContentColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this._pageRightButton.CustomContentGap = 4;
            this._pageRightButton.CustomIconColor = System.Drawing.Color.Empty;
            this._pageRightButton.CustomOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(209)))), ((int)(((byte)(215)))));
            this._pageRightButton.CustomOutlineEnabled = false;
            this._pageRightButton.CustomOutlineRadius = 8;
            this._pageRightButton.CustomOutlineWidth = 1;
            this._pageRightButton.CustomSurfaceColor = System.Drawing.Color.White;
            this._pageRightButton.CustomSurfaceEnabled = false;
            this._pageRightButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this._pageRightButton.Depth = 0;
            this._pageRightButton.DrawShadows = false;
            this._pageRightButton.HighEmphasis = false;
            this._pageRightButton.Icon = null;
            this._pageRightButton.KeepOutlineWhenDisabled = false;
            this._pageRightButton.KeyboardFocusFrame = false;
            this._pageRightButton.Location = new System.Drawing.Point(1802, 24);
            this._pageRightButton.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._pageRightButton.MouseState = MaterialSkin.MouseState.HOVER;
            this._pageRightButton.Name = "_pageRightButton";
            this._pageRightButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this._pageRightButton.Size = new System.Drawing.Size(48, 48);
            this._pageRightButton.TabIndex = 6;
            this._pageRightButton.Text = ">";
            this._pageRightButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this._pageRightButton.UseAccentColor = false;
            // 
            // _pageInfoLabel
            // 
            this._pageInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._pageInfoLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this._pageInfoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this._pageInfoLabel.Location = new System.Drawing.Point(1684, 24);
            this._pageInfoLabel.Name = "_pageInfoLabel";
            this._pageInfoLabel.Size = new System.Drawing.Size(110, 48);
            this._pageInfoLabel.TabIndex = 5;
            this._pageInfoLabel.Text = "Page 1 of 1";
            this._pageInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _pageLeftButton
            // 
            this._pageLeftButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._pageLeftButton.AutoSize = false;
            this._pageLeftButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._pageLeftButton.CharacterCasing = MaterialSkin.Controls.MaterialButton.CharacterCasingEnum.Normal;
            this._pageLeftButton.CustomContentColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this._pageLeftButton.CustomContentGap = 4;
            this._pageLeftButton.CustomIconColor = System.Drawing.Color.Empty;
            this._pageLeftButton.CustomOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(209)))), ((int)(((byte)(215)))));
            this._pageLeftButton.CustomOutlineEnabled = false;
            this._pageLeftButton.CustomOutlineRadius = 8;
            this._pageLeftButton.CustomOutlineWidth = 1;
            this._pageLeftButton.CustomSurfaceColor = System.Drawing.Color.White;
            this._pageLeftButton.CustomSurfaceEnabled = false;
            this._pageLeftButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this._pageLeftButton.Depth = 0;
            this._pageLeftButton.DrawShadows = false;
            this._pageLeftButton.HighEmphasis = false;
            this._pageLeftButton.Icon = null;
            this._pageLeftButton.KeepOutlineWhenDisabled = false;
            this._pageLeftButton.KeyboardFocusFrame = false;
            this._pageLeftButton.Location = new System.Drawing.Point(1628, 24);
            this._pageLeftButton.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._pageLeftButton.MouseState = MaterialSkin.MouseState.HOVER;
            this._pageLeftButton.Name = "_pageLeftButton";
            this._pageLeftButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this._pageLeftButton.Size = new System.Drawing.Size(48, 48);
            this._pageLeftButton.TabIndex = 4;
            this._pageLeftButton.Text = "<";
            this._pageLeftButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this._pageLeftButton.UseAccentColor = false;
            // 
            // _logoLabel
            // 
            this._logoLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._logoLabel.Location = new System.Drawing.Point(16, 24);
            this._logoLabel.Name = "_logoLabel";
            this._logoLabel.Size = new System.Drawing.Size(235, 48);
            this._logoLabel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._logoLabel.TabIndex = 3;
            this._logoLabel.TabStop = false;
            // 
            // _modeLabel
            // 
            this._modeLabel.AutoSize = true;
            this._modeLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._modeLabel.ForeColor = System.Drawing.Color.LightGray;
            this._modeLabel.Location = new System.Drawing.Point(270, 40);
            this._modeLabel.Name = "_modeLabel";
            this._modeLabel.Size = new System.Drawing.Size(143, 12);
            this._modeLabel.TabIndex = 2;
            this._modeLabel.Text = "Station: Light (Touch + Print)";
            // 
            // _completedButton
            // 
            this._completedButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this._completedButton.AutoSize = false;
            this._completedButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._completedButton.CharacterCasing = MaterialSkin.Controls.MaterialButton.CharacterCasingEnum.Normal;
            this._completedButton.CustomContentColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this._completedButton.CustomContentGap = 4;
            this._completedButton.CustomIconColor = System.Drawing.Color.Empty;
            this._completedButton.CustomOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(209)))), ((int)(((byte)(215)))));
            this._completedButton.CustomOutlineEnabled = false;
            this._completedButton.CustomOutlineRadius = 8;
            this._completedButton.CustomOutlineWidth = 1;
            this._completedButton.CustomSurfaceColor = System.Drawing.Color.White;
            this._completedButton.CustomSurfaceEnabled = false;
            this._completedButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this._completedButton.Depth = 0;
            this._completedButton.DrawShadows = false;
            this._completedButton.ForeColor = System.Drawing.Color.White;
            this._completedButton.HighEmphasis = false;
            this._completedButton.Icon = null;
            this._completedButton.KeepOutlineWhenDisabled = false;
            this._completedButton.KeyboardFocusFrame = false;
            this._completedButton.Location = new System.Drawing.Point(939, 24);
            this._completedButton.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._completedButton.MouseState = MaterialSkin.MouseState.HOVER;
            this._completedButton.Name = "_completedButton";
            this._completedButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this._completedButton.Size = new System.Drawing.Size(140, 48);
            this._completedButton.TabIndex = 1;
            this._completedButton.Text = "Completed";
            this._completedButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this._completedButton.UseAccentColor = false;
            // 
            // _homeButton
            // 
            this._homeButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this._homeButton.AutoSize = false;
            this._homeButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._homeButton.CharacterCasing = MaterialSkin.Controls.MaterialButton.CharacterCasingEnum.Normal;
            this._homeButton.CustomContentColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this._homeButton.CustomContentGap = 4;
            this._homeButton.CustomIconColor = System.Drawing.Color.Empty;
            this._homeButton.CustomOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(209)))), ((int)(((byte)(215)))));
            this._homeButton.CustomOutlineEnabled = false;
            this._homeButton.CustomOutlineRadius = 8;
            this._homeButton.CustomOutlineWidth = 1;
            this._homeButton.CustomSurfaceColor = System.Drawing.Color.White;
            this._homeButton.CustomSurfaceEnabled = false;
            this._homeButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this._homeButton.Depth = 0;
            this._homeButton.DrawShadows = false;
            this._homeButton.ForeColor = System.Drawing.Color.White;
            this._homeButton.HighEmphasis = true;
            this._homeButton.Icon = null;
            this._homeButton.KeepOutlineWhenDisabled = false;
            this._homeButton.KeyboardFocusFrame = false;
            this._homeButton.Location = new System.Drawing.Point(837, 24);
            this._homeButton.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._homeButton.MouseState = MaterialSkin.MouseState.HOVER;
            this._homeButton.Name = "_homeButton";
            this._homeButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this._homeButton.Size = new System.Drawing.Size(102, 48);
            this._homeButton.TabIndex = 0;
            this._homeButton.Text = "Order";
            this._homeButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this._homeButton.UseAccentColor = true;
            // 
            // _completedPanel
            // 
            this._completedPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this._completedPanel.Controls.Add(this._completedCardsPanel);
            this._completedPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._completedPanel.Location = new System.Drawing.Point(0, 96);
            this._completedPanel.Name = "_completedPanel";
            this._completedPanel.Padding = new System.Windows.Forms.Padding(16);
            this._completedPanel.Size = new System.Drawing.Size(1920, 965);
            this._completedPanel.TabIndex = 2;
            // 
            // _completedCardsPanel
            // 
            this._completedCardsPanel.AutoScroll = true;
            this._completedCardsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this._completedCardsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._completedCardsPanel.Location = new System.Drawing.Point(16, 16);
            this._completedCardsPanel.Name = "_completedCardsPanel";
            this._completedCardsPanel.Padding = new System.Windows.Forms.Padding(16);
            this._completedCardsPanel.Size = new System.Drawing.Size(1888, 933);
            this._completedCardsPanel.TabIndex = 0;
            // 
            // _detailPanel
            // 
            this._detailPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(16)))), ((int)(((byte)(19)))));
            this._detailPanel.Controls.Add(this._itemsList);
            this._detailPanel.Controls.Add(this._detailHint);
            this._detailPanel.Controls.Add(this._printButton);
            this._detailPanel.Controls.Add(this._detailTitle);
            this._detailPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._detailPanel.Location = new System.Drawing.Point(0, 96);
            this._detailPanel.Name = "_detailPanel";
            this._detailPanel.Padding = new System.Windows.Forms.Padding(16);
            this._detailPanel.Size = new System.Drawing.Size(1920, 965);
            this._detailPanel.TabIndex = 3;
            // 
            // _itemsList
            // 
            this._itemsList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(40)))));
            this._itemsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this._itemsList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this._itemsList.Font = new System.Drawing.Font("Consolas", 12F);
            this._itemsList.ForeColor = System.Drawing.Color.White;
            this._itemsList.FormattingEnabled = true;
            this._itemsList.ItemHeight = 19;
            this._itemsList.Location = new System.Drawing.Point(16, 60);
            this._itemsList.Name = "_itemsList";
            this._itemsList.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this._itemsList.Size = new System.Drawing.Size(1888, 813);
            this._itemsList.TabIndex = 0;
            // 
            // _detailHint
            // 
            this._detailHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._detailHint.ForeColor = System.Drawing.Color.LightGray;
            this._detailHint.Location = new System.Drawing.Point(16, 873);
            this._detailHint.Name = "_detailHint";
            this._detailHint.Size = new System.Drawing.Size(1888, 34);
            this._detailHint.TabIndex = 1;
            this._detailHint.Text = "Arrow: item move | Enter: Done | Del: mark deleted | End: Back | P/Print: selecte" +
    "d done items";
            this._detailHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _printButton
            // 
            this._printButton.AutoSize = false;
            this._printButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._printButton.CharacterCasing = MaterialSkin.Controls.MaterialButton.CharacterCasingEnum.Normal;
            this._printButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this._printButton.Depth = 0;
            this._printButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._printButton.DrawShadows = false;
            this._printButton.HighEmphasis = true;
            this._printButton.Icon = null;
            this._printButton.Location = new System.Drawing.Point(16, 907);
            this._printButton.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._printButton.MouseState = MaterialSkin.MouseState.HOVER;
            this._printButton.Name = "_printButton";
            this._printButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this._printButton.Size = new System.Drawing.Size(1888, 42);
            this._printButton.TabIndex = 2;
            this._printButton.Text = "Print Selected Done Items";
            this._printButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this._printButton.UseAccentColor = true;
            // 
            // _detailTitle
            // 
            this._detailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._detailTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._detailTitle.ForeColor = System.Drawing.Color.White;
            this._detailTitle.Location = new System.Drawing.Point(16, 16);
            this._detailTitle.Name = "_detailTitle";
            this._detailTitle.Size = new System.Drawing.Size(1888, 44);
            this._detailTitle.TabIndex = 3;
            this._detailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _homePanel
            // 
            this._homePanel.AutoScroll = true;
            this._homePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this._homePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._homePanel.Location = new System.Drawing.Point(0, 96);
            this._homePanel.Name = "_homePanel";
            this._homePanel.Padding = new System.Windows.Forms.Padding(16);
            this._homePanel.Size = new System.Drawing.Size(1920, 965);
            this._homePanel.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(1920, 1061);
            this.Controls.Add(this._homePanel);
            this.Controls.Add(this._completedPanel);
            this.Controls.Add(this._detailPanel);
            this.Controls.Add(this._topBar);
            this.MinimumSize = new System.Drawing.Size(1280, 800);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KDS Sample";
            this._topBar.ResumeLayout(false);
            this._topBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._logoLabel)).EndInit();
            this._completedPanel.ResumeLayout(false);
            this._detailPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel _topBar;
        private KDSSample.Controls.FocusableMaterialButton _homeButton;
        private KDSSample.Controls.FocusableMaterialButton _completedButton;
        private System.Windows.Forms.Label _modeLabel;
        private System.Windows.Forms.PictureBox _logoLabel;
        private System.Windows.Forms.Panel _completedPanel;
        private System.Windows.Forms.FlowLayoutPanel _completedCardsPanel;
        private System.Windows.Forms.Panel _detailPanel;
        private System.Windows.Forms.Label _detailTitle;
        private System.Windows.Forms.ListBox _itemsList;
        private MaterialSkin.Controls.MaterialButton _printButton;
        private System.Windows.Forms.Label _detailHint;
        private System.Windows.Forms.FlowLayoutPanel _homePanel;
        private KDSSample.Controls.FocusableMaterialButton _pageLeftButton;
        private System.Windows.Forms.Label _pageInfoLabel;
        private KDSSample.Controls.FocusableMaterialButton _pageRightButton;
        private System.Windows.Forms.Label _pageDividerLabel;
        private KDSSample.Controls.FocusableMaterialButton _pageMenuButton;
    }
}


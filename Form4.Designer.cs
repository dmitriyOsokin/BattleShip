namespace SeaBattleApp
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel _rootLayout;
        private System.Windows.Forms.TableLayoutPanel _headerLayout;
        private System.Windows.Forms.TableLayoutPanel _contentLayout;
        private System.Windows.Forms.TableLayoutPanel _footerLayout;
        private System.Windows.Forms.FlowLayoutPanel _titlePanel;
        private System.Windows.Forms.TableLayoutPanel _playerCard;
        private System.Windows.Forms.TableLayoutPanel _enemyCard;
        private System.Windows.Forms.FlowLayoutPanel _playerCaption;
        private System.Windows.Forms.FlowLayoutPanel _enemyCaption;
        private System.Windows.Forms.FlowLayoutPanel _controlsPanel;
        private System.Windows.Forms.Label _titleLabel;
        private System.Windows.Forms.Label _subtitleLabel;
        private System.Windows.Forms.Label _roundLabel;
        private System.Windows.Forms.Label _status;
        private System.Windows.Forms.Label _playerHeading;
        private System.Windows.Forms.Label _playerDescription;
        private System.Windows.Forms.Label _enemyHeading;
        private System.Windows.Forms.Label _enemyDescription;
        private System.Windows.Forms.Label _controlsHeading;
        private System.Windows.Forms.Label _fleetPickerHeading;
        private System.Windows.Forms.Label _orientationLabel;
        private System.Windows.Forms.Label _fleetLabel;
        private System.Windows.Forms.Label _helpLabel;
        private System.Windows.Forms.FlowLayoutPanel _shipPicker;
        private System.Windows.Forms.Button _autoPlaceButton;
        private System.Windows.Forms.Button _manualPlaceButton;
        private System.Windows.Forms.Button _rotateButton;
        private System.Windows.Forms.Button _startButton;
        private System.Windows.Forms.Button _resetButton;
        private System.Windows.Forms.Button _menuButton;
        private System.Windows.Forms.PictureBox _playerSurface;
        private System.Windows.Forms.PictureBox _enemySurface;

        private System.Windows.Forms.Button _ship5;
        private System.Windows.Forms.Button _ship4;
        private System.Windows.Forms.Button _ship3;
        private System.Windows.Forms.Button _ship2;
        private System.Windows.Forms.Button _ship1;
        private System.Windows.Forms.Button _mineButton;
        private System.Windows.Forms.Timer _autoPlacementTimer;
        private System.Windows.Forms.Timer _turnTimer;

        /// <summary>Освобождает компоненты окна и вызывает очистку базовой формы.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>Создаёт оба поля, панель управления, счётчики и таймеры игры.</summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.components = new System.ComponentModel.Container();
            this._rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this._headerLayout = new System.Windows.Forms.TableLayoutPanel();
            this._contentLayout = new System.Windows.Forms.TableLayoutPanel();
            this._footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this._titlePanel = new System.Windows.Forms.FlowLayoutPanel();
            this._titleLabel = new System.Windows.Forms.Label();
            this._subtitleLabel = new System.Windows.Forms.Label();
            this._roundLabel = new System.Windows.Forms.Label();
            this._status = new System.Windows.Forms.Label();
            this._playerCard = new System.Windows.Forms.TableLayoutPanel();
            this._enemyCard = new System.Windows.Forms.TableLayoutPanel();
            this._playerCaption = new System.Windows.Forms.FlowLayoutPanel();
            this._enemyCaption = new System.Windows.Forms.FlowLayoutPanel();
            this._playerHeading = new System.Windows.Forms.Label();
            this._playerDescription = new System.Windows.Forms.Label();
            this._enemyHeading = new System.Windows.Forms.Label();
            this._enemyDescription = new System.Windows.Forms.Label();
            this._playerSurface = new System.Windows.Forms.PictureBox();
            this._enemySurface = new System.Windows.Forms.PictureBox();
            this._controlsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._controlsHeading = new System.Windows.Forms.Label();
            this._autoPlaceButton = new System.Windows.Forms.Button();
            this._manualPlaceButton = new System.Windows.Forms.Button();
            this._rotateButton = new System.Windows.Forms.Button();
            this._orientationLabel = new System.Windows.Forms.Label();
            this._shipPicker = new System.Windows.Forms.FlowLayoutPanel();
            this._fleetPickerHeading = new System.Windows.Forms.Label();
            this._startButton = new System.Windows.Forms.Button();
            this._resetButton = new System.Windows.Forms.Button();
            this._menuButton = new System.Windows.Forms.Button();
            this._fleetLabel = new System.Windows.Forms.Label();
            this._helpLabel = new System.Windows.Forms.Label();
            this._ship5 = new System.Windows.Forms.Button();
            this._ship4 = new System.Windows.Forms.Button();
            this._ship3 = new System.Windows.Forms.Button();
            this._ship2 = new System.Windows.Forms.Button();
            this._ship1 = new System.Windows.Forms.Button();
            this._mineButton = new System.Windows.Forms.Button();
            this._autoPlacementTimer = new System.Windows.Forms.Timer(this.components);
            this._turnTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this._playerSurface)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemySurface)).BeginInit();
            this._shipPicker.SuspendLayout();
            this._rootLayout.SuspendLayout();
            this._headerLayout.SuspendLayout();
            this._titlePanel.SuspendLayout();
            this._contentLayout.SuspendLayout();
            this._playerCard.SuspendLayout();
            this._enemyCard.SuspendLayout();
            this._playerCaption.SuspendLayout();
            this._enemyCaption.SuspendLayout();
            this._controlsPanel.SuspendLayout();
            this._footerLayout.SuspendLayout();
            this.SuspendLayout();
            //
            // _rootLayout
            //
            this._rootLayout.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this._rootLayout.ColumnCount = 1;
            this._rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Controls.Add(this._headerLayout, 0, 0);
            this._rootLayout.Controls.Add(this._contentLayout, 0, 1);
            this._rootLayout.Controls.Add(this._footerLayout, 0, 2);
            this._rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rootLayout.Padding = new System.Windows.Forms.Padding(22, 16, 22, 18);
            this._rootLayout.RowCount = 3;
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this._rootLayout.Name = "_rootLayout";
            //
            // _headerLayout
            //
            this._headerLayout.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this._headerLayout.ColumnCount = 3;
            this._headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this._headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this._headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this._headerLayout.Controls.Add(this._titlePanel, 0, 0);
            this._headerLayout.Controls.Add(this._roundLabel, 1, 0);
            this._headerLayout.Controls.Add(this._status, 2, 0);
            this._headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._headerLayout.Name = "_headerLayout";
            this._headerLayout.RowCount = 1;
            this._headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // _titlePanel
            //
            this._titlePanel.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this._titlePanel.Controls.Add(this._titleLabel);
            this._titlePanel.Controls.Add(this._subtitleLabel);
            this._titlePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._titlePanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._titlePanel.Margin = new System.Windows.Forms.Padding(0);
            this._titlePanel.Padding = new System.Windows.Forms.Padding(4, 1, 0, 0);
            this._titlePanel.WrapContents = false;
            this._titlePanel.Name = "_titlePanel";
            //
            // _titleLabel
            //
            this._titleLabel.AutoSize = true;
            this._titleLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._titleLabel.ForeColor = System.Drawing.Color.White;
            this._titleLabel.Text = "МОРСКОЙ БОЙ";
            this._titleLabel.Name = "_titleLabel";
            //
            // _subtitleLabel
            //
            this._subtitleLabel.AutoSize = true;
            this._subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(117, 160, 177);
            this._subtitleLabel.Text = "Северный флот";
            this._subtitleLabel.Name = "_subtitleLabel";
            //
            // _roundLabel
            //
            this._roundLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._roundLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._roundLabel.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this._roundLabel.Text = "ПОДГОТОВКА";
            this._roundLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._roundLabel.Name = "_roundLabel";
            //
            // _status
            //
            this._status.Dock = System.Windows.Forms.DockStyle.Fill;
            this._status.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._status.ForeColor = System.Drawing.Color.FromArgb(207, 221, 224);
            this._status.Text = "Выбери способ расстановки флота.";
            this._status.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._status.Name = "_status";
            //
            // _contentLayout
            //
            this._contentLayout.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this._contentLayout.ColumnCount = 3;
            this._contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 212F));
            this._contentLayout.Controls.Add(this._playerCard, 0, 0);
            this._contentLayout.Controls.Add(this._enemyCard, 1, 0);
            this._contentLayout.Controls.Add(this._controlsPanel, 2, 0);
            this._contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._contentLayout.Name = "_contentLayout";
            this._contentLayout.RowCount = 1;
            this._contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // _playerCard
            //
            this._playerCard.BackColor = System.Drawing.Color.FromArgb(15, 37, 52);
            this._playerCard.ColumnCount = 1;
            this._playerCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._playerCard.Controls.Add(this._playerCaption, 0, 0);
            this._playerCard.Controls.Add(this._playerSurface, 0, 1);
            this._playerCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._playerCard.Margin = new System.Windows.Forms.Padding(7);
            this._playerCard.Padding = new System.Windows.Forms.Padding(10);
            this._playerCard.RowCount = 2;
            this._playerCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this._playerCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._playerCard.Name = "_playerCard";
            //
            // _playerCaption
            //
            this._playerCaption.BackColor = System.Drawing.Color.FromArgb(15, 37, 52);
            this._playerCaption.Controls.Add(this._playerHeading);
            this._playerCaption.Controls.Add(this._playerDescription);
            this._playerCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._playerCaption.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._playerCaption.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._playerCaption.WrapContents = false;
            this._playerCaption.Name = "_playerCaption";
            //
            // _playerHeading
            //
            this._playerHeading.AutoSize = true;
            this._playerHeading.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._playerHeading.ForeColor = System.Drawing.Color.White;
            this._playerHeading.Text = "01  ·  МОЁ ПОЛЕ";
            this._playerHeading.Name = "_playerHeading";
            //
            // _playerDescription
            //
            this._playerDescription.AutoSize = true;
            this._playerDescription.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._playerDescription.ForeColor = System.Drawing.Color.FromArgb(125, 164, 178);
            this._playerDescription.Text = "Позиции флота и выстрелы противника";
            this._playerDescription.Name = "_playerDescription";
            //
            // _playerSurface
            //
            this._playerSurface.BackColor = System.Drawing.Color.FromArgb(13, 45, 65);
            this._playerSurface.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_playerSurface.BackgroundImage")));
            this._playerSurface.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this._playerSurface.TabStop = false;
            this._playerSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this._playerSurface.Margin = new System.Windows.Forms.Padding(12);
            this._playerSurface.MinimumSize = new System.Drawing.Size(260, 260);
            this._playerSurface.Name = "_playerSurface";
            //
            // _enemyCard
            //
            this._enemyCard.BackColor = System.Drawing.Color.FromArgb(15, 37, 52);
            this._enemyCard.ColumnCount = 1;
            this._enemyCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._enemyCard.Controls.Add(this._enemyCaption, 0, 0);
            this._enemyCard.Controls.Add(this._enemySurface, 0, 1);
            this._enemyCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._enemyCard.Margin = new System.Windows.Forms.Padding(7);
            this._enemyCard.Padding = new System.Windows.Forms.Padding(10);
            this._enemyCard.RowCount = 2;
            this._enemyCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this._enemyCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._enemyCard.Name = "_enemyCard";
            //
            // _enemyCaption
            //
            this._enemyCaption.BackColor = System.Drawing.Color.FromArgb(15, 37, 52);
            this._enemyCaption.Controls.Add(this._enemyHeading);
            this._enemyCaption.Controls.Add(this._enemyDescription);
            this._enemyCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._enemyCaption.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._enemyCaption.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._enemyCaption.WrapContents = false;
            this._enemyCaption.Name = "_enemyCaption";
            //
            // _enemyHeading
            //
            this._enemyHeading.AutoSize = true;
            this._enemyHeading.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._enemyHeading.ForeColor = System.Drawing.Color.White;
            this._enemyHeading.Text = "02  ·  ПРОТИВНИК";
            this._enemyHeading.Name = "_enemyHeading";
            //
            // _enemyDescription
            //
            this._enemyDescription.AutoSize = true;
            this._enemyDescription.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._enemyDescription.ForeColor = System.Drawing.Color.FromArgb(125, 164, 178);
            this._enemyDescription.Text = "Здесь отмечаются твои выстрелы";
            this._enemyDescription.Name = "_enemyDescription";
            //
            // _enemySurface
            //
            this._enemySurface.BackColor = System.Drawing.Color.FromArgb(13, 45, 65);
            this._enemySurface.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_enemySurface.BackgroundImage")));
            this._enemySurface.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this._enemySurface.TabStop = false;
            this._enemySurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this._enemySurface.Margin = new System.Windows.Forms.Padding(12);
            this._enemySurface.MinimumSize = new System.Drawing.Size(260, 260);
            this._enemySurface.Name = "_enemySurface";
            //
            // _controlsPanel
            //
            this._controlsPanel.AutoScroll = true;
            this._controlsPanel.BackColor = System.Drawing.Color.FromArgb(15, 37, 52);
            this._controlsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._controlsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._controlsPanel.Margin = new System.Windows.Forms.Padding(8, 7, 0, 7);
            this._controlsPanel.Padding = new System.Windows.Forms.Padding(12);
            this._controlsPanel.WrapContents = false;
            this._controlsPanel.Controls.Add(this._controlsHeading);
            this._controlsPanel.Controls.Add(this._autoPlaceButton);
            this._controlsPanel.Controls.Add(this._manualPlaceButton);
            this._controlsPanel.Controls.Add(this._rotateButton);
            this._controlsPanel.Controls.Add(this._orientationLabel);
            this._controlsPanel.Controls.Add(this._fleetPickerHeading);
            this._controlsPanel.Controls.Add(this._shipPicker);
            this._controlsPanel.Controls.Add(this._startButton);
            this._controlsPanel.Controls.Add(this._resetButton);
            this._controlsPanel.Controls.Add(this._menuButton);
            this._controlsPanel.Name = "_controlsPanel";
            //
            // action buttons and setup panel
            //
            this._controlsHeading.AutoSize = true;
            this._controlsHeading.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._controlsHeading.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this._controlsHeading.Text = "УПРАВЛЕНИЕ";
            this._controlsHeading.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this._controlsHeading.Name = "_controlsHeading";
            this._autoPlaceButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this._autoPlaceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._autoPlaceButton.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this._autoPlaceButton.ForeColor = System.Drawing.Color.White;
            this._autoPlaceButton.Margin = new System.Windows.Forms.Padding(0, 3, 0, 5);
            this._autoPlaceButton.Size = new System.Drawing.Size(162, 36);
            this._autoPlaceButton.Text = "Авторасстановка";
            this._autoPlaceButton.UseVisualStyleBackColor = false;
            this._autoPlaceButton.TabIndex = 0;
            this._autoPlaceButton.FlatAppearance.BorderSize = 0;
            this._autoPlaceButton.BackColor = System.Drawing.Color.Transparent;
            this._autoPlaceButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_autoPlaceButton.BackgroundImage")));
            this._autoPlaceButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._autoPlaceButton.Name = "_autoPlaceButton";
            this._manualPlaceButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this._manualPlaceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._manualPlaceButton.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this._manualPlaceButton.ForeColor = System.Drawing.Color.White;
            this._manualPlaceButton.Margin = new System.Windows.Forms.Padding(0, 3, 0, 5);
            this._manualPlaceButton.Size = new System.Drawing.Size(162, 36);
            this._manualPlaceButton.Text = "Ручная расстановка";
            this._manualPlaceButton.UseVisualStyleBackColor = false;
            this._manualPlaceButton.TabIndex = 1;
            this._manualPlaceButton.FlatAppearance.BorderSize = 0;
            this._manualPlaceButton.BackColor = System.Drawing.Color.Transparent;
            this._manualPlaceButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_manualPlaceButton.BackgroundImage")));
            this._manualPlaceButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._manualPlaceButton.Name = "_manualPlaceButton";
            this._rotateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this._rotateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._rotateButton.Enabled = false;
            this._rotateButton.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this._rotateButton.ForeColor = System.Drawing.Color.White;
            this._rotateButton.Margin = new System.Windows.Forms.Padding(0, 3, 0, 5);
            this._rotateButton.Size = new System.Drawing.Size(162, 36);
            this._rotateButton.Text = "Повернуть  ·  R";
            this._rotateButton.UseVisualStyleBackColor = false;
            this._rotateButton.TabIndex = 2;
            this._rotateButton.FlatAppearance.BorderSize = 0;
            this._rotateButton.BackColor = System.Drawing.Color.Transparent;
            this._rotateButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_rotateButton.BackgroundImage")));
            this._rotateButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._rotateButton.Name = "_rotateButton";
            this._orientationLabel.AutoSize = true;
            this._orientationLabel.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._orientationLabel.ForeColor = System.Drawing.Color.FromArgb(125, 164, 178);
            this._orientationLabel.Text = "Поворот при расстановке";
            this._orientationLabel.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this._orientationLabel.Name = "_orientationLabel";
            this._shipPicker.AutoScroll = false;
            this._shipPicker.BackColor = System.Drawing.Color.FromArgb(15, 37, 52);
            this._shipPicker.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this._shipPicker.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this._shipPicker.Size = new System.Drawing.Size(162, 114);
            this._shipPicker.WrapContents = true;
            this._shipPicker.Controls.Add(this._ship5);
            this._ship5.Cursor = System.Windows.Forms.Cursors.Hand;
            this._ship5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._ship5.FlatAppearance.BorderSize = 0;
            this._ship5.UseVisualStyleBackColor = false;
            this._ship5.ForeColor = System.Drawing.Color.White;
            this._ship5.BackColor = System.Drawing.Color.Transparent;
            this._ship5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_ship5.BackgroundImage")));
            this._ship5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._ship5.Name = "_ship5";
            this._ship5.Enabled = false;
            this._ship5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._ship5.Size = new System.Drawing.Size(77, 32);
            this._ship5.Margin = new System.Windows.Forms.Padding(0, 0, 4, 5);
            this._ship5.TabIndex = 0;
            this._ship5.Visible = false;
            this._shipPicker.Controls.Add(this._ship4);
            this._ship4.Cursor = System.Windows.Forms.Cursors.Hand;
            this._ship4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._ship4.FlatAppearance.BorderSize = 0;
            this._ship4.UseVisualStyleBackColor = false;
            this._ship4.ForeColor = System.Drawing.Color.White;
            this._ship4.BackColor = System.Drawing.Color.Transparent;
            this._ship4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_ship4.BackgroundImage")));
            this._ship4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._ship4.Name = "_ship4";
            this._ship4.Enabled = false;
            this._ship4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._ship4.Size = new System.Drawing.Size(77, 32);
            this._ship4.Margin = new System.Windows.Forms.Padding(0, 0, 4, 5);
            this._ship4.TabIndex = 1;
            this._ship4.Text = "4 кл.   × 1";
            this._shipPicker.Controls.Add(this._ship3);
            this._ship3.Cursor = System.Windows.Forms.Cursors.Hand;
            this._ship3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._ship3.FlatAppearance.BorderSize = 0;
            this._ship3.UseVisualStyleBackColor = false;
            this._ship3.ForeColor = System.Drawing.Color.White;
            this._ship3.BackColor = System.Drawing.Color.Transparent;
            this._ship3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_ship3.BackgroundImage")));
            this._ship3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._ship3.Name = "_ship3";
            this._ship3.Enabled = false;
            this._ship3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._ship3.Size = new System.Drawing.Size(77, 32);
            this._ship3.Margin = new System.Windows.Forms.Padding(0, 0, 4, 5);
            this._ship3.TabIndex = 2;
            this._ship3.Text = "3 кл.   × 2";
            this._shipPicker.Controls.Add(this._ship2);
            this._ship2.Cursor = System.Windows.Forms.Cursors.Hand;
            this._ship2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._ship2.FlatAppearance.BorderSize = 0;
            this._ship2.UseVisualStyleBackColor = false;
            this._ship2.ForeColor = System.Drawing.Color.White;
            this._ship2.BackColor = System.Drawing.Color.Transparent;
            this._ship2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_ship2.BackgroundImage")));
            this._ship2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._ship2.Name = "_ship2";
            this._ship2.Enabled = false;
            this._ship2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._ship2.Size = new System.Drawing.Size(77, 32);
            this._ship2.Margin = new System.Windows.Forms.Padding(0, 0, 4, 5);
            this._ship2.TabIndex = 3;
            this._ship2.Text = "2 кл.   × 3";
            this._shipPicker.Controls.Add(this._ship1);
            this._ship1.Cursor = System.Windows.Forms.Cursors.Hand;
            this._ship1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._ship1.FlatAppearance.BorderSize = 0;
            this._ship1.UseVisualStyleBackColor = false;
            this._ship1.ForeColor = System.Drawing.Color.White;
            this._ship1.BackColor = System.Drawing.Color.Transparent;
            this._ship1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_ship1.BackgroundImage")));
            this._ship1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._ship1.Name = "_ship1";
            this._ship1.Enabled = false;
            this._ship1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._ship1.Size = new System.Drawing.Size(77, 32);
            this._ship1.Margin = new System.Windows.Forms.Padding(0, 0, 4, 5);
            this._ship1.TabIndex = 4;
            this._ship1.Text = "1 кл.   × 4";
            this._shipPicker.Controls.Add(this._mineButton);
            this._mineButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this._mineButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._mineButton.FlatAppearance.BorderSize = 0;
            this._mineButton.UseVisualStyleBackColor = false;
            this._mineButton.ForeColor = System.Drawing.Color.White;
            this._mineButton.BackColor = System.Drawing.Color.Transparent;
            this._mineButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_mineButton.BackgroundImage")));
            this._mineButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._mineButton.Name = "_mineButton";
            this._mineButton.Enabled = false;
            this._mineButton.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._mineButton.Size = new System.Drawing.Size(77, 32);
            this._mineButton.Margin = new System.Windows.Forms.Padding(0, 0, 4, 5);
            this._mineButton.TabIndex = 5;
            this._mineButton.Text = "Без мин";
            this._shipPicker.TabIndex = 3;
            this._shipPicker.Name = "_shipPicker";
            this._fleetPickerHeading.AutoSize = true;
            this._fleetPickerHeading.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._fleetPickerHeading.ForeColor = System.Drawing.Color.FromArgb(125, 164, 178);
            this._fleetPickerHeading.Text = "ОСТАЛОСЬ РАЗМЕСТИТЬ";
            this._fleetPickerHeading.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this._fleetPickerHeading.Name = "_fleetPickerHeading";
            this._startButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this._startButton.Enabled = false;
            this._startButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._startButton.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this._startButton.ForeColor = System.Drawing.Color.White;
            this._startButton.Margin = new System.Windows.Forms.Padding(0, 3, 0, 5);
            this._startButton.Size = new System.Drawing.Size(162, 36);
            this._startButton.Text = "Начать сражение";
            this._startButton.UseVisualStyleBackColor = false;
            this._startButton.TabIndex = 4;
            this._startButton.FlatAppearance.BorderSize = 0;
            this._startButton.BackColor = System.Drawing.Color.Transparent;
            this._startButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_startButton.BackgroundImage")));
            this._startButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._startButton.Name = "_startButton";
            this._resetButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this._resetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._resetButton.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this._resetButton.ForeColor = System.Drawing.Color.White;
            this._resetButton.Margin = new System.Windows.Forms.Padding(0, 3, 0, 5);
            this._resetButton.Size = new System.Drawing.Size(162, 36);
            this._resetButton.Text = "Новая игра";
            this._resetButton.UseVisualStyleBackColor = false;
            this._resetButton.TabIndex = 5;
            this._resetButton.FlatAppearance.BorderSize = 0;
            this._resetButton.BackColor = System.Drawing.Color.Transparent;
            this._resetButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_resetButton.BackgroundImage")));
            this._resetButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._resetButton.Name = "_resetButton";
            this._menuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this._menuButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._menuButton.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this._menuButton.ForeColor = System.Drawing.Color.White;
            this._menuButton.Margin = new System.Windows.Forms.Padding(0, 3, 0, 5);
            this._menuButton.Size = new System.Drawing.Size(162, 36);
            this._menuButton.Text = "В меню";
            this._menuButton.UseVisualStyleBackColor = false;
            this._menuButton.TabIndex = 6;
            this._menuButton.FlatAppearance.BorderSize = 0;
            this._menuButton.BackColor = System.Drawing.Color.Transparent;
            this._menuButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("_menuButton.BackgroundImage")));
            this._menuButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this._menuButton.Name = "_menuButton";
            //
            // _footerLayout
            //
            this._footerLayout.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this._footerLayout.ColumnCount = 2;
            this._footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this._footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this._footerLayout.Controls.Add(this._fleetLabel, 0, 0);
            this._footerLayout.Controls.Add(this._helpLabel, 1, 0);
            this._footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._footerLayout.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this._footerLayout.Name = "_footerLayout";
            this._footerLayout.RowCount = 1;
            this._footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._fleetLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._fleetLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._fleetLabel.ForeColor = System.Drawing.Color.FromArgb(125, 164, 178);
            this._fleetLabel.Text = "Поле  12 × 12     •     Корабли  0/10     •     Без мин";
            this._fleetLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._fleetLabel.Name = "_fleetLabel";
            this._helpLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._helpLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._helpLabel.ForeColor = System.Drawing.Color.FromArgb(125, 164, 178);
            this._helpLabel.Text = "Корабли не должны касаться друг друга";
            this._helpLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._helpLabel.Name = "_helpLabel";
            //
            // Form4
            //
            this._autoPlacementTimer.Interval = 220;
            this._turnTimer.Interval = 1000;
            this.Name = "Form4";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this.ClientSize = new System.Drawing.Size(1280, 740);
            this.Controls.Add(this._rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(235, 244, 245);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1020, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Морской бой — Северный флот";
            ((System.ComponentModel.ISupportInitialize)(this._playerSurface)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemySurface)).EndInit();
            this._shipPicker.ResumeLayout(false);
            this._rootLayout.ResumeLayout(false);
            this._headerLayout.ResumeLayout(false);
            this._titlePanel.ResumeLayout(false);
            this._titlePanel.PerformLayout();
            this._contentLayout.ResumeLayout(false);
            this._playerCard.ResumeLayout(false);
            this._enemyCard.ResumeLayout(false);
            this._playerCaption.ResumeLayout(false);
            this._playerCaption.PerformLayout();
            this._enemyCaption.ResumeLayout(false);
            this._enemyCaption.PerformLayout();
            this._controlsPanel.ResumeLayout(false);
            this._controlsPanel.PerformLayout();
            this._footerLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}

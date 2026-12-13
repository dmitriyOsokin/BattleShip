namespace SeaBattleApp
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel lineTop;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.ComboBox cmbSize;
        private System.Windows.Forms.Label lblDiff;
        private System.Windows.Forms.ComboBox cmbDiff;
        private System.Windows.Forms.CheckBox chkMines;
        private System.Windows.Forms.Label lblVol;
        private System.Windows.Forms.Label lblVolumeValue;
        private System.Windows.Forms.TrackBar trkVol;
        private System.Windows.Forms.Panel lineFoot;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        /// <summary>Освобождает компоненты окна и вызывает очистку базовой формы.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>Создаёт списки настроек, ползунок громкости и кнопки окна.</summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lineTop = new System.Windows.Forms.Panel();
            this.lblSize = new System.Windows.Forms.Label();
            this.cmbSize = new System.Windows.Forms.ComboBox();
            this.lblDiff = new System.Windows.Forms.Label();
            this.cmbDiff = new System.Windows.Forms.ComboBox();
            this.chkMines = new System.Windows.Forms.CheckBox();
            this.lblVol = new System.Windows.Forms.Label();
            this.lblVolumeValue = new System.Windows.Forms.Label();
            this.trkVol = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.trkVol)).BeginInit();
            this.lineFoot = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.lblTitle.Location = new System.Drawing.Point(36, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(448, 58);
            this.lblTitle.Text = "Настройки";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lineTop
            this.lineTop.Location = new System.Drawing.Point(40, 90);
            this.lineTop.Name = "lineTop";
            this.lineTop.Size = new System.Drawing.Size(440, 1);
            this.lineTop.BackColor = System.Drawing.Color.FromArgb(38, 78, 96);
            // lblSize
            this.lblSize.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblSize.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblSize.Location = new System.Drawing.Point(38, 113);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(199, 34);
            this.lblSize.Text = "Размер поля";
            this.lblSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cmbSize
            this.cmbSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSize.FormattingEnabled = true;
            this.cmbSize.Items.AddRange(new object[] { "12 × 12", "17 × 17" });
            this.cmbSize.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.cmbSize.ForeColor = System.Drawing.Color.FromArgb(8, 34, 49);
            this.cmbSize.Location = new System.Drawing.Point(252, 115);
            this.cmbSize.Name = "cmbSize";
            this.cmbSize.Size = new System.Drawing.Size(225, 32);
            this.cmbSize.TabIndex = 0;
            this.cmbSize.BackColor = System.Drawing.Color.White;
            // lblDiff
            this.lblDiff.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblDiff.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblDiff.Location = new System.Drawing.Point(38, 168);
            this.lblDiff.Name = "lblDiff";
            this.lblDiff.Size = new System.Drawing.Size(199, 34);
            this.lblDiff.Text = "Сложность бота";
            this.lblDiff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cmbDiff
            this.cmbDiff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiff.FormattingEnabled = true;
            this.cmbDiff.Items.AddRange(new object[] { "Легко", "Средне", "Сложно" });
            this.cmbDiff.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.cmbDiff.ForeColor = System.Drawing.Color.FromArgb(8, 34, 49);
            this.cmbDiff.Location = new System.Drawing.Point(252, 170);
            this.cmbDiff.Name = "cmbDiff";
            this.cmbDiff.Size = new System.Drawing.Size(225, 32);
            this.cmbDiff.TabIndex = 1;
            this.cmbDiff.BackColor = System.Drawing.Color.White;
            // chkMines
            this.chkMines.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.chkMines.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.chkMines.Location = new System.Drawing.Point(42, 218);
            this.chkMines.Name = "chkMines";
            this.chkMines.Size = new System.Drawing.Size(430, 34);
            this.chkMines.TabIndex = 2;
            this.chkMines.Text = "  Морские мины";
            // lblVol
            this.lblVol.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblVol.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblVol.Location = new System.Drawing.Point(38, 269);
            this.lblVol.Name = "lblVol";
            this.lblVol.Size = new System.Drawing.Size(332, 28);
            this.lblVol.Text = "Громкость музыки и эффектов";
            this.lblVol.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblVolumeValue
            this.lblVolumeValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVolumeValue.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblVolumeValue.Location = new System.Drawing.Point(366, 268);
            this.lblVolumeValue.Name = "lblVolumeValue";
            this.lblVolumeValue.Size = new System.Drawing.Size(112, 28);
            this.lblVolumeValue.Text = "50 %";
            this.lblVolumeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // trkVol
            this.trkVol.Location = new System.Drawing.Point(32, 307);
            this.trkVol.Name = "trkVol";
            this.trkVol.Size = new System.Drawing.Size(455, 45);
            this.trkVol.TabIndex = 3;
            this.trkVol.Maximum = 100;
            this.trkVol.TickFrequency = 10;
            this.trkVol.LargeChange = 10;
            this.trkVol.Value = 50;
            // lineFoot
            this.lineFoot.Location = new System.Drawing.Point(40, 372);
            this.lineFoot.Name = "lineFoot";
            this.lineFoot.Size = new System.Drawing.Size(440, 1);
            this.lineFoot.BackColor = System.Drawing.Color.FromArgb(38, 78, 96);
            // btnSave
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.btnSave.Location = new System.Drawing.Point(40, 394);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(212, 54);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "СОХРАНИТЬ";
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Tag = "Selected";
            // btnCancel
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.btnCancel.Location = new System.Drawing.Point(268, 394);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCancel.BackgroundImage")));
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(212, 54);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "ОТМЕНА";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // Form2
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this.ClientSize = new System.Drawing.Size(520, 484);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lineTop);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.cmbSize);
            this.Controls.Add(this.lblDiff);
            this.Controls.Add(this.cmbDiff);
            this.Controls.Add(this.chkMines);
            this.Controls.Add(this.lblVol);
            this.Controls.Add(this.lblVolumeValue);
            this.Controls.Add(this.trkVol);
            this.Controls.Add(this.lineFoot);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Морской бой — Настройки";
            ((System.ComponentModel.ISupportInitialize)(this.trkVol)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

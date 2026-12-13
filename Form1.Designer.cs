namespace SeaBattleApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel lineLeft;
        private System.Windows.Forms.Panel lineRight;
        private System.Windows.Forms.Label lblFleet;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSettings;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel lineFoot;
        private System.Windows.Forms.Label lblHelp;

        /// <summary>Освобождает компоненты окна и вызывает очистку базовой формы.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>Создаёт заголовок, строку настроек и кнопки главного меню.</summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.components = new System.ComponentModel.Container();
            this.lineLeft = new System.Windows.Forms.Panel();
            this.lineRight = new System.Windows.Forms.Panel();
            this.lblFleet = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSettings = new System.Windows.Forms.Label();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lineFoot = new System.Windows.Forms.Panel();
            this.lblHelp = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // lineLeft
            this.lineLeft.Location = new System.Drawing.Point(86, 71);
            this.lineLeft.Name = "lineLeft";
            this.lineLeft.Size = new System.Drawing.Size(212, 1);
            this.lineLeft.BackColor = System.Drawing.Color.FromArgb(38, 78, 96);
            // lineRight
            this.lineRight.Location = new System.Drawing.Point(522, 71);
            this.lineRight.Name = "lineRight";
            this.lineRight.Size = new System.Drawing.Size(212, 1);
            this.lineRight.BackColor = System.Drawing.Color.FromArgb(38, 78, 96);
            // lblFleet
            this.lblFleet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFleet.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblFleet.Location = new System.Drawing.Point(298, 52);
            this.lblFleet.Name = "lblFleet";
            this.lblFleet.Size = new System.Drawing.Size(224, 38);
            this.lblFleet.Text = "С Е В Е Р Н Ы Й   Ф Л О Т";
            this.lblFleet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 42F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.lblTitle.Location = new System.Drawing.Point(36, 91);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(748, 98);
            this.lblTitle.Text = "МОРСКОЙ БОЙ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblSettings
            this.lblSettings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblSettings.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblSettings.Location = new System.Drawing.Point(28, 188);
            this.lblSettings.Name = "lblSettings";
            this.lblSettings.Size = new System.Drawing.Size(764, 36);
            this.lblSettings.Text = "12 × 12      •      Средне      •      Без мин";
            this.lblSettings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // btnPlay
            this.btnPlay.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnPlay.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.btnPlay.Location = new System.Drawing.Point(242, 259);
            this.btnPlay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay.FlatAppearance.BorderSize = 0;
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.BackColor = System.Drawing.Color.Transparent;
            this.btnPlay.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPlay.BackgroundImage")));
            this.btnPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(336, 60);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "НАЧАТЬ СРАЖЕНИЕ";
            this.btnPlay.Tag = "Selected";
            // btnSettings
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.btnSettings.Location = new System.Drawing.Point(242, 334);
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.BackColor = System.Drawing.Color.Transparent;
            this.btnSettings.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSettings.BackgroundImage")));
            this.btnSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(336, 56);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.Text = "НАСТРОЙКИ";
            // btnExit
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.btnExit.Location = new System.Drawing.Point(242, 402);
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnExit.BackgroundImage")));
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(336, 56);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "ВЫХОД";
            // lineFoot
            this.lineFoot.Location = new System.Drawing.Point(86, 499);
            this.lineFoot.Name = "lineFoot";
            this.lineFoot.Size = new System.Drawing.Size(648, 1);
            this.lineFoot.BackColor = System.Drawing.Color.FromArgb(38, 78, 96);
            // lblHelp
            this.lblHelp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblHelp.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblHelp.Location = new System.Drawing.Point(40, 510);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(740, 32);
            this.lblHelp.Text = "Расставь флот и первым потопи все корабли противника.";
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // Form1
            this.AcceptButton = this.btnPlay;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this.ClientSize = new System.Drawing.Size(820, 570);
            this.Controls.Add(this.lineLeft);
            this.Controls.Add(this.lineRight);
            this.Controls.Add(this.lblFleet);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSettings);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lineFoot);
            this.Controls.Add(this.lblHelp);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Морской бой — Северный флот";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

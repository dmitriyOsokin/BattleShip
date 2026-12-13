namespace SeaBattleApp
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel lineTop;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblPlayer;
        private System.Windows.Forms.Label lblEnemy;
        private System.Windows.Forms.Panel lineBottom;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnOk;

        /// <summary>Освобождает компоненты окна и вызывает очистку базовой формы.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>Создаёт надписи для итогов боя и кнопки выбора следующего действия.</summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.components = new System.ComponentModel.Container();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lineTop = new System.Windows.Forms.Panel();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblPlayer = new System.Windows.Forms.Label();
            this.lblEnemy = new System.Windows.Forms.Label();
            this.lineBottom = new System.Windows.Forms.Panel();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblResult
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblResult.Location = new System.Drawing.Point(25, 24);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(490, 30);
            this.lblResult.Text = "И Т О Г И   С Р А Ж Е Н И Я";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 31F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblTitle.Location = new System.Drawing.Point(16, 56);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(508, 74);
            this.lblTitle.Text = "ПОБЕДА";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lineTop
            this.lineTop.Location = new System.Drawing.Point(44, 143);
            this.lineTop.Name = "lineTop";
            this.lineTop.Size = new System.Drawing.Size(452, 1);
            this.lineTop.BackColor = System.Drawing.Color.FromArgb(38, 78, 96);
            // lblStats
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.lblStats.Location = new System.Drawing.Point(22, 163);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(496, 35);
            this.lblStats.Text = "Всего выстрелов за бой   0";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblPlayer
            this.lblPlayer.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblPlayer.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblPlayer.Location = new System.Drawing.Point(22, 206);
            this.lblPlayer.Name = "lblPlayer";
            this.lblPlayer.Size = new System.Drawing.Size(496, 32);
            this.lblPlayer.Text = "Твои корабли в строю   0";
            this.lblPlayer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblEnemy
            this.lblEnemy.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblEnemy.ForeColor = System.Drawing.Color.FromArgb(155, 193, 207);
            this.lblEnemy.Location = new System.Drawing.Point(22, 242);
            this.lblEnemy.Name = "lblEnemy";
            this.lblEnemy.Size = new System.Drawing.Size(496, 32);
            this.lblEnemy.Text = "Корабли противника в строю   0";
            this.lblEnemy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lineBottom
            this.lineBottom.Location = new System.Drawing.Point(44, 297);
            this.lineBottom.Name = "lineBottom";
            this.lineBottom.Size = new System.Drawing.Size(452, 1);
            this.lineBottom.BackColor = System.Drawing.Color.FromArgb(38, 78, 96);
            // btnRetry
            this.btnRetry.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRetry.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.btnRetry.Location = new System.Drawing.Point(44, 321);
            this.btnRetry.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetry.FlatAppearance.BorderSize = 0;
            this.btnRetry.UseVisualStyleBackColor = false;
            this.btnRetry.BackColor = System.Drawing.Color.Transparent;
            this.btnRetry.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRetry.BackgroundImage")));
            this.btnRetry.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(218, 54);
            this.btnRetry.TabIndex = 0;
            this.btnRetry.Text = "СЫГРАТЬ ЕЩЁ";
            this.btnRetry.DialogResult = System.Windows.Forms.DialogResult.Retry;
            this.btnRetry.Tag = "Selected";
            // btnOk
            this.btnOk.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOk.ForeColor = System.Drawing.Color.FromArgb(242, 249, 253);
            this.btnOk.Location = new System.Drawing.Point(278, 321);
            this.btnOk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.BackColor = System.Drawing.Color.Transparent;
            this.btnOk.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnOk.BackgroundImage")));
            this.btnOk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(218, 54);
            this.btnOk.TabIndex = 1;
            this.btnOk.Text = "В МЕНЮ";
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // Form3
            this.AcceptButton = this.btnRetry;
            this.CancelButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(7, 23, 35);
            this.ClientSize = new System.Drawing.Size(540, 414);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lineTop);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.lblPlayer);
            this.Controls.Add(this.lblEnemy);
            this.Controls.Add(this.lineBottom);
            this.Controls.Add(this.btnRetry);
            this.Controls.Add(this.btnOk);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Морской бой — Итоги";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

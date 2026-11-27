namespace YMH219_KeyEventLogger
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnStart = new Button();
            btnStop = new Button();
            btnClear = new Button();
            btnSave = new Button();
            lblStatus = new Label();
            lstRecords = new ListBox();
            lblStats = new Label();
            lblInfo = new Label();
            txtTest = new TextBox();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(110, 34);
            btnStart.TabIndex = 0;
            btnStart.Text = "Başlat";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(130, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(110, 34);
            btnStop.TabIndex = 1;
            btnStop.Text = "Durdur";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(248, 12);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 34);
            btnClear.TabIndex = 2;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(366, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 34);
            btnSave.TabIndex = 3;
            btnSave.Text = "Kaydet(.text)";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.Gray;
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(510, 12);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(240, 34);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "KAYIT KAPALI";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lstRecords
            // 
            lstRecords.FormattingEnabled = true;
            lstRecords.IntegralHeight = false;
            lstRecords.Location = new Point(12, 60);
            lstRecords.Name = "lstRecords";
            lstRecords.Size = new Size(500, 340);
            lstRecords.TabIndex = 5;
            // 
            // lblStats
            // 
            lblStats.BorderStyle = BorderStyle.FixedSingle;
            lblStats.Location = new Point(524, 60);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(226, 340);
            lblStats.TabIndex = 6;
            lblStats.Text = "İstatistik";
            // 
            // lblInfo
            // 
            lblInfo.Location = new Point(12, 408);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(738, 22);
            lblInfo.TabIndex = 7;
            lblInfo.Text = "Aşağıdaki kutuya yazarak deneyebilirsin. Kayıtlar yalnızca bu pencere aktifken alınır.";
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTest
            // 
            txtTest.Location = new Point(12, 434);
            txtTest.Multiline = true;
            txtTest.Name = "txtTest";
            txtTest.ScrollBars = ScrollBars.Vertical;
            txtTest.Size = new Size(738, 100);
            txtTest.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(762, 573);
            Controls.Add(txtTest);
            Controls.Add(lblInfo);
            Controls.Add(lblStats);
            Controls.Add(lstRecords);
            Controls.Add(lblStatus);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Event Logger - YMH219";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnStop;
        private Button btnClear;
        private Button btnSave;
        private Label lblStatus;
        private ListBox lstRecords;
        private Label lblStats;
        private Label lblInfo;
        private TextBox txtTest;
    }
}

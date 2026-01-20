namespace Management
{
    partial class Transmission
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            chkUnprocessed = new CheckBox();
            chkProcessed = new CheckBox();
            chkRcv = new CheckBox();
            chkSnd = new CheckBox();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            btnSearch = new Button();
            btnClear = new Button();
            dgvTransmission = new DataGridView();
            colProcessedAt = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colFileName = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colMessage = new DataGridViewTextBoxColumn();
            btnRefresh = new Button();
            btnClose = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransmission).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkUnprocessed);
            groupBox1.Controls.Add(chkProcessed);
            groupBox1.Controls.Add(chkRcv);
            groupBox1.Controls.Add(chkSnd);
            groupBox1.Controls.Add(dtpTo);
            groupBox1.Controls.Add(dtpFrom);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(44, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(367, 145);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "検索条件";
            // 
            // chkUnprocessed
            // 
            chkUnprocessed.AutoSize = true;
            chkUnprocessed.Checked = true;
            chkUnprocessed.CheckState = CheckState.Checked;
            chkUnprocessed.Location = new Point(186, 111);
            chkUnprocessed.Name = "chkUnprocessed";
            chkUnprocessed.Size = new Size(71, 19);
            chkUnprocessed.TabIndex = 2;
            chkUnprocessed.Text = "再送待ち";
            chkUnprocessed.UseVisualStyleBackColor = true;
            // 
            // chkProcessed
            // 
            chkProcessed.AutoSize = true;
            chkProcessed.Checked = true;
            chkProcessed.CheckState = CheckState.Checked;
            chkProcessed.Location = new Point(98, 111);
            chkProcessed.Name = "chkProcessed";
            chkProcessed.Size = new Size(73, 19);
            chkProcessed.TabIndex = 2;
            chkProcessed.Text = "処理済み";
            chkProcessed.UseVisualStyleBackColor = true;
            // 
            // chkRcv
            // 
            chkRcv.AutoSize = true;
            chkRcv.Checked = true;
            chkRcv.CheckState = CheckState.Checked;
            chkRcv.Location = new Point(164, 68);
            chkRcv.Name = "chkRcv";
            chkRcv.Size = new Size(50, 19);
            chkRcv.TabIndex = 2;
            chkRcv.Text = "受信";
            chkRcv.UseVisualStyleBackColor = true;
            // 
            // chkSnd
            // 
            chkSnd.AutoSize = true;
            chkSnd.Checked = true;
            chkSnd.CheckState = CheckState.Checked;
            chkSnd.Location = new Point(98, 68);
            chkSnd.Name = "chkSnd";
            chkSnd.Size = new Size(50, 19);
            chkSnd.TabIndex = 2;
            chkSnd.Text = "送信";
            chkSnd.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "yyyy/MM";
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(211, 25);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(81, 23);
            dtpTo.TabIndex = 1;
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "yyyy/MM";
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(98, 25);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(82, 23);
            dtpFrom.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(186, 31);
            label2.Name = "label2";
            label2.Size = new Size(19, 15);
            label2.TabIndex = 0;
            label2.Text = "～";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 115);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 0;
            label4.Text = "ステータス";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 72);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 0;
            label3.Text = "分類";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 31);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "期間";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(477, 122);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 59);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "検索";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(628, 122);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 59);
            btnClear.TabIndex = 1;
            btnClear.Text = "条件クリア";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvTransmission
            // 
            dgvTransmission.AllowUserToAddRows = false;
            dgvTransmission.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransmission.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransmission.Columns.AddRange(new DataGridViewColumn[] { colProcessedAt, colCategory, colFileName, colStatus, colMessage });
            dgvTransmission.Location = new Point(44, 204);
            dgvTransmission.Name = "dgvTransmission";
            dgvTransmission.ScrollBars = ScrollBars.Vertical;
            dgvTransmission.Size = new Size(679, 250);
            dgvTransmission.TabIndex = 2;
            // 
            // colProcessedAt
            // 
            colProcessedAt.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colProcessedAt.HeaderText = "処理日時";
            colProcessedAt.Name = "colProcessedAt";
            colProcessedAt.Width = 80;
            // 
            // colCategory
            // 
            colCategory.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colCategory.HeaderText = "分類";
            colCategory.Name = "colCategory";
            colCategory.Width = 56;
            // 
            // colFileName
            // 
            colFileName.HeaderText = "ファイル名";
            colFileName.Name = "colFileName";
            // 
            // colStatus
            // 
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colStatus.HeaderText = "ステータス";
            colStatus.Name = "colStatus";
            colStatus.Width = 76;
            // 
            // colMessage
            // 
            colMessage.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMessage.HeaderText = "出力メッセージ";
            colMessage.Name = "colMessage";
            // 
            // btnRefresh
            // 
            btnRefresh.Enabled = false;
            btnRefresh.Location = new Point(487, 473);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 38);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "更新";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(639, 473);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 38);
            btnClose.TabIndex = 1;
            btnClose.Text = "閉じる";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // Transmission
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(766, 528);
            Controls.Add(dgvTransmission);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Transmission";
            Text = "送受信管理";
            Load += Transmission_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransmission).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpFrom;
        private Label label1;
        private DateTimePicker dtpTo;
        private Label label2;
        private CheckBox chkUnprocessed;
        private CheckBox chkProcessed;
        private CheckBox chkRcv;
        private CheckBox chkSnd;
        private Label label4;
        private Label label3;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvTransmission;
        private Button btnRefresh;
        private Button btnClose;
        private DataGridViewTextBoxColumn colProcessedAt;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colFileName;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colMessage;
    }
}
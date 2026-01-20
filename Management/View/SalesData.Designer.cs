namespace Management
{
    partial class SalesData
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
            txtItemName = new TextBox();
            txtItemNumber = new TextBox();
            chkOtherItems = new CheckBox();
            chkDailyNecessities = new CheckBox();
            chkDevice = new CheckBox();
            chkFood = new CheckBox();
            label5 = new Label();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnSearch = new Button();
            btnClear = new Button();
            dgvSales = new DataGridView();
            colSaleDate = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colItemNo = new DataGridViewTextBoxColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colDiscount = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            btnSend = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtItemName);
            groupBox1.Controls.Add(txtItemNumber);
            groupBox1.Controls.Add(chkOtherItems);
            groupBox1.Controls.Add(chkDailyNecessities);
            groupBox1.Controls.Add(chkDevice);
            groupBox1.Controls.Add(chkFood);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(dtpTo);
            groupBox1.Controls.Add(dtpFrom);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(34, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(422, 181);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "検索条件";
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(108, 140);
            txtItemName.MaxLength = 30;
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(198, 23);
            txtItemName.TabIndex = 4;
            // 
            // txtItemNumber
            // 
            txtItemNumber.ImeMode = ImeMode.Disable;
            txtItemNumber.Location = new Point(108, 105);
            txtItemNumber.MaxLength = 5;
            txtItemNumber.Name = "txtItemNumber";
            txtItemNumber.Size = new Size(198, 23);
            txtItemNumber.TabIndex = 4;
            txtItemNumber.Enter += txtItemNumber_Enter;
            txtItemNumber.KeyPress += txtItemNumber_KeyPress;
            // 
            // chkOtherItems
            // 
            chkOtherItems.AutoSize = true;
            chkOtherItems.Checked = true;
            chkOtherItems.CheckState = CheckState.Checked;
            chkOtherItems.Location = new Point(312, 70);
            chkOtherItems.Name = "chkOtherItems";
            chkOtherItems.Size = new Size(81, 19);
            chkOtherItems.TabIndex = 3;
            chkOtherItems.Text = "その他用品";
            chkOtherItems.UseVisualStyleBackColor = true;
            // 
            // chkDailyNecessities
            // 
            chkDailyNecessities.AutoSize = true;
            chkDailyNecessities.Checked = true;
            chkDailyNecessities.CheckState = CheckState.Checked;
            chkDailyNecessities.Location = new Point(232, 70);
            chkDailyNecessities.Name = "chkDailyNecessities";
            chkDailyNecessities.Size = new Size(74, 19);
            chkDailyNecessities.TabIndex = 3;
            chkDailyNecessities.Text = "生活用品";
            chkDailyNecessities.UseVisualStyleBackColor = true;
            // 
            // chkDevice
            // 
            chkDevice.AutoSize = true;
            chkDevice.Checked = true;
            chkDevice.CheckState = CheckState.Checked;
            chkDevice.Location = new Point(176, 70);
            chkDevice.Name = "chkDevice";
            chkDevice.Size = new Size(50, 19);
            chkDevice.TabIndex = 3;
            chkDevice.Text = "機器";
            chkDevice.UseVisualStyleBackColor = true;
            // 
            // chkFood
            // 
            chkFood.AutoSize = true;
            chkFood.Checked = true;
            chkFood.CheckState = CheckState.Checked;
            chkFood.Location = new Point(108, 70);
            chkFood.Name = "chkFood";
            chkFood.Size = new Size(62, 19);
            chkFood.TabIndex = 3;
            chkFood.Text = "食料品";
            chkFood.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(219, 38);
            label5.Name = "label5";
            label5.Size = new Size(19, 15);
            label5.TabIndex = 2;
            label5.Text = "～";
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "yyyy/MM";
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(246, 32);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(106, 23);
            dtpTo.TabIndex = 1;
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "yyyy/MM";
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(108, 32);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(103, 23);
            dtpFrom.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 146);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 0;
            label4.Text = "商品名";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 109);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 0;
            label3.Text = "商品番号";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 72);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 0;
            label2.Text = "商品分類";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 34);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "期間";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(509, 139);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 72);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "検索";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(632, 139);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 72);
            btnClear.TabIndex = 1;
            btnClear.Text = "条件クリア";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { colSaleDate, colCategory, colItemNo, colItemName, colQuantity, colDiscount, colTotal });
            dgvSales.Location = new Point(33, 232);
            dgvSales.Name = "dgvSales";
            dgvSales.RowTemplate.Height = 22;
            dgvSales.ScrollBars = ScrollBars.Vertical;
            dgvSales.Size = new Size(674, 250);
            dgvSales.TabIndex = 2;
            // 
            // colSaleDate
            // 
            colSaleDate.HeaderText = "販売日時";
            colSaleDate.Name = "colSaleDate";
            // 
            // colCategory
            // 
            colCategory.HeaderText = "分類";
            colCategory.Name = "colCategory";
            // 
            // colItemNo
            // 
            colItemNo.HeaderText = "商品番号";
            colItemNo.Name = "colItemNo";
            // 
            // colItemName
            // 
            colItemName.HeaderText = "商品名";
            colItemName.Name = "colItemName";
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "売上数量";
            colQuantity.Name = "colQuantity";
            // 
            // colDiscount
            // 
            colDiscount.HeaderText = "割引適用額";
            colDiscount.Name = "colDiscount";
            // 
            // colTotal
            // 
            colTotal.HeaderText = "売上額";
            colTotal.Name = "colTotal";
            // 
            // btnSend
            // 
            btnSend.Enabled = false;
            btnSend.Location = new Point(33, 512);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(132, 40);
            btnSend.TabIndex = 1;
            btnSend.Text = "売上データ送信";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Enabled = false;
            btnRefresh.Location = new Point(509, 512);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 40);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "更新";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(632, 512);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "閉じる";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SalesData
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(740, 577);
            Controls.Add(dgvSales);
            Controls.Add(btnClear);
            Controls.Add(btnSend);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SalesData";
            Text = "売上管理";
            Load += SalesData_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private CheckBox chkDevice;
        private CheckBox chkFood;
        private Label label5;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private Label label4;
        private TextBox txtItemName;
        private TextBox txtItemNumber;
        private CheckBox chkOtherItems;
        private CheckBox chkDailyNecessities;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvSales;
        private Button btnSend;
        private Button btnRefresh;
        private Button btnClose;
        private DataGridViewTextBoxColumn colSaleDate;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colItemNo;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colDiscount;
        private DataGridViewTextBoxColumn colTotal;
    }
}
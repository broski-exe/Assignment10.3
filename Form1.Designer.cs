namespace Assignment10._3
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
            btnAdd = new Button();
            btnSelect = new Button();
            btnSubmit = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblCarManage = new Label();
            label2 = new Label();
            lblMake = new Label();
            label4 = new Label();
            label5 = new Label();
            carGrid = new DataGridView();
            txtVIN = new TextBox();
            txtPrice = new TextBox();
            txtModel = new TextBox();
            lblYear = new Label();
            txtMake = new TextBox();
            txtYear = new TextBox();
            ((System.ComponentModel.ISupportInitialize)carGrid).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(111, 308);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(116, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(323, 308);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(116, 29);
            btnSelect.TabIndex = 2;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(111, 368);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(116, 29);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(323, 368);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(116, 29);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(498, 335);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(116, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblCarManage
            // 
            lblCarManage.AutoSize = true;
            lblCarManage.Location = new Point(268, 33);
            lblCarManage.Name = "lblCarManage";
            lblCarManage.Size = new Size(96, 20);
            lblCarManage.TabIndex = 6;
            lblCarManage.Text = "Car Inventory";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(685, 76);
            label2.Name = "label2";
            label2.Size = new Size(59, 20);
            label2.TabIndex = 7;
            label2.Text = "Car VIN";
            // 
            // lblMake
            // 
            lblMake.AutoSize = true;
            lblMake.Location = new Point(685, 124);
            lblMake.Name = "lblMake";
            lblMake.Size = new Size(71, 20);
            lblMake.TabIndex = 8;
            lblMake.Text = "Car Make";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(685, 172);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 9;
            label4.Text = "Car Model";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(696, 259);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 9;
            label5.Text = "Car Price";
            // 
            // carGrid
            // 
            carGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            carGrid.Location = new Point(25, 69);
            carGrid.Name = "carGrid";
            carGrid.RowHeadersWidth = 51;
            carGrid.Size = new Size(609, 210);
            carGrid.TabIndex = 10;
            // 
            // txtVIN
            // 
            txtVIN.Location = new Point(862, 69);
            txtVIN.Name = "txtVIN";
            txtVIN.Size = new Size(125, 27);
            txtVIN.TabIndex = 11;
            txtVIN.Validating += txtVIN_Validating;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(862, 259);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 27);
            txtPrice.TabIndex = 13;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(862, 165);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(125, 27);
            txtModel.TabIndex = 14;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(696, 216);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(37, 20);
            lblYear.TabIndex = 15;
            lblYear.Text = "Year";
            // 
            // txtMake
            // 
            txtMake.Location = new Point(862, 117);
            txtMake.Name = "txtMake";
            txtMake.Size = new Size(125, 27);
            txtMake.TabIndex = 12;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(862, 216);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(125, 27);
            txtYear.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1037, 450);
            Controls.Add(txtYear);
            Controls.Add(lblYear);
            Controls.Add(txtModel);
            Controls.Add(txtPrice);
            Controls.Add(txtMake);
            Controls.Add(txtVIN);
            Controls.Add(carGrid);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblMake);
            Controls.Add(label2);
            Controls.Add(lblCarManage);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSubmit);
            Controls.Add(btnSelect);
            Controls.Add(btnAdd);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)carGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnSelect;
        private Button btnSubmit;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblCarManage;
        private Label label2;
        private Label lblMake;
        private Label label4;
        private Label label5;
        private DataGridView carGrid;
        private TextBox txtVIN;
        private TextBox txtPrice;
        private TextBox txtModel;
        private Label lblYear;
        private TextBox txtMake;
        private TextBox txtYear;
    }
}

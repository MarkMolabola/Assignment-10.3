namespace Assignment_10._3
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
            splitContainer1 = new SplitContainer();
            flowLayoutPanel9 = new FlowLayoutPanel();
            btnDelete = new Button();
            flowLayoutPanel8 = new FlowLayoutPanel();
            btnUpdate = new Button();
            btnSelect = new Button();
            flowLayoutPanel7 = new FlowLayoutPanel();
            btnAdd = new Button();
            btnSubmit = new Button();
            flowLayoutPanel6 = new FlowLayoutPanel();
            Model = new Label();
            txtModel = new TextBox();
            flowLayoutPanel5 = new FlowLayoutPanel();
            price = new Label();
            txtPrice = new TextBox();
            flowLayoutPanel4 = new FlowLayoutPanel();
            Make = new Label();
            comboBox1 = new ComboBox();
            flowLayoutPanel3 = new FlowLayoutPanel();
            label3 = new Label();
            txtVIN = new TextBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            label2 = new Label();
            txtCarID = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            flowLayoutPanel9.SuspendLayout();
            flowLayoutPanel8.SuspendLayout();
            flowLayoutPanel7.SuspendLayout();
            flowLayoutPanel6.SuspendLayout();
            flowLayoutPanel5.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel9);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel8);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel7);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel6);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel5);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel4);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel3);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel2);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Size = new Size(851, 526);
            splitContainer1.SplitterDistance = 283;
            splitContainer1.TabIndex = 0;
            // 
            // flowLayoutPanel9
            // 
            flowLayoutPanel9.Controls.Add(btnDelete);
            flowLayoutPanel9.Dock = DockStyle.Top;
            flowLayoutPanel9.Location = new Point(0, 295);
            flowLayoutPanel9.Name = "flowLayoutPanel9";
            flowLayoutPanel9.Size = new Size(283, 34);
            flowLayoutPanel9.TabIndex = 8;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(3, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(137, 23);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // flowLayoutPanel8
            // 
            flowLayoutPanel8.Controls.Add(btnUpdate);
            flowLayoutPanel8.Controls.Add(btnSelect);
            flowLayoutPanel8.Dock = DockStyle.Top;
            flowLayoutPanel8.Location = new Point(0, 261);
            flowLayoutPanel8.Name = "flowLayoutPanel8";
            flowLayoutPanel8.Size = new Size(283, 34);
            flowLayoutPanel8.TabIndex = 7;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(3, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(137, 23);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(146, 3);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(122, 23);
            btnSelect.TabIndex = 1;
            btnSelect.Text = "Select to Update";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // flowLayoutPanel7
            // 
            flowLayoutPanel7.Controls.Add(btnAdd);
            flowLayoutPanel7.Controls.Add(btnSubmit);
            flowLayoutPanel7.Dock = DockStyle.Top;
            flowLayoutPanel7.Location = new Point(0, 227);
            flowLayoutPanel7.Name = "flowLayoutPanel7";
            flowLayoutPanel7.Size = new Size(283, 34);
            flowLayoutPanel7.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(137, 23);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(146, 3);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(122, 23);
            btnSubmit.TabIndex = 1;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click_1;
            // 
            // flowLayoutPanel6
            // 
            flowLayoutPanel6.Controls.Add(Model);
            flowLayoutPanel6.Controls.Add(txtModel);
            flowLayoutPanel6.Dock = DockStyle.Top;
            flowLayoutPanel6.Location = new Point(0, 190);
            flowLayoutPanel6.Name = "flowLayoutPanel6";
            flowLayoutPanel6.Size = new Size(283, 37);
            flowLayoutPanel6.TabIndex = 5;
            // 
            // Model
            // 
            Model.AutoSize = true;
            Model.Location = new Point(3, 0);
            Model.Name = "Model";
            Model.Size = new Size(41, 15);
            Model.TabIndex = 0;
            Model.Text = "Model";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(50, 3);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(145, 23);
            txtModel.TabIndex = 1;
            // 
            // flowLayoutPanel5
            // 
            flowLayoutPanel5.Controls.Add(price);
            flowLayoutPanel5.Controls.Add(txtPrice);
            flowLayoutPanel5.Dock = DockStyle.Top;
            flowLayoutPanel5.Location = new Point(0, 153);
            flowLayoutPanel5.Name = "flowLayoutPanel5";
            flowLayoutPanel5.Size = new Size(283, 37);
            flowLayoutPanel5.TabIndex = 4;
            // 
            // price
            // 
            price.AutoSize = true;
            price.Location = new Point(3, 0);
            price.Name = "price";
            price.Size = new Size(33, 15);
            price.TabIndex = 0;
            price.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(42, 3);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(145, 23);
            txtPrice.TabIndex = 1;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.Controls.Add(Make);
            flowLayoutPanel4.Controls.Add(comboBox1);
            flowLayoutPanel4.Dock = DockStyle.Top;
            flowLayoutPanel4.Location = new Point(0, 116);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Size = new Size(283, 37);
            flowLayoutPanel4.TabIndex = 3;
            // 
            // Make
            // 
            Make.AutoSize = true;
            Make.Location = new Point(3, 0);
            Make.Name = "Make";
            Make.Size = new Size(36, 15);
            Make.TabIndex = 0;
            Make.Text = "Make";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(45, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 1;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Controls.Add(label3);
            flowLayoutPanel3.Controls.Add(txtVIN);
            flowLayoutPanel3.Dock = DockStyle.Top;
            flowLayoutPanel3.Location = new Point(0, 79);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(283, 37);
            flowLayoutPanel3.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 0;
            label3.Text = "VIN";
            // 
            // txtVIN
            // 
            txtVIN.Dock = DockStyle.Right;
            txtVIN.Location = new Point(35, 3);
            txtVIN.Name = "txtVIN";
            txtVIN.Size = new Size(145, 23);
            txtVIN.TabIndex = 1;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(label2);
            flowLayoutPanel2.Controls.Add(txtCarID);
            flowLayoutPanel2.Dock = DockStyle.Top;
            flowLayoutPanel2.Location = new Point(0, 42);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(283, 37);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Car ID";
            // 
            // txtCarID
            // 
            txtCarID.Dock = DockStyle.Right;
            txtCarID.Location = new Point(48, 3);
            txtCarID.Name = "txtCarID";
            txtCarID.Size = new Size(145, 23);
            txtCarID.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(283, 42);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(274, 30);
            label1.TabIndex = 0;
            label1.Text = "Car Management System ";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(564, 526);
            dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(851, 526);
            Controls.Add(splitContainer1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            flowLayoutPanel9.ResumeLayout(false);
            flowLayoutPanel8.ResumeLayout(false);
            flowLayoutPanel7.ResumeLayout(false);
            flowLayoutPanel6.ResumeLayout(false);
            flowLayoutPanel6.PerformLayout();
            flowLayoutPanel5.ResumeLayout(false);
            flowLayoutPanel5.PerformLayout();
            flowLayoutPanel4.ResumeLayout(false);
            flowLayoutPanel4.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private DataGridView dataGridView1;
        private FlowLayoutPanel flowLayoutPanel5;
        private Label price;
        private TextBox txtPrice;
        private FlowLayoutPanel flowLayoutPanel4;
        private Label Make;
        private FlowLayoutPanel flowLayoutPanel3;
        private Label label3;
        private TextBox txtVIN;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label2;
        private TextBox txtCarID;
        private ComboBox comboBox1;
        private FlowLayoutPanel flowLayoutPanel6;
        private Label Model;
        private TextBox txtModel;
        private FlowLayoutPanel flowLayoutPanel9;
        private Button btnDelete;
        private FlowLayoutPanel flowLayoutPanel8;
        private Button btnUpdate;
        private Button btnSelect;
        private FlowLayoutPanel flowLayoutPanel7;
        private Button btnAdd;
        private Button btnSubmit;
    }
}

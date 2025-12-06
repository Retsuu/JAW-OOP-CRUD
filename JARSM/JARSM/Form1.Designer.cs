namespace JARSM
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
            txtVehicleType = new TextBox();
            txtTotalAmount = new TextBox();
            txtIssues = new TextBox();
            txtName = new TextBox();
            splitContainer1 = new SplitContainer();
            label5 = new Label();
            txtAddress = new TextBox();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dtpSchedule = new DateTimePicker();
            cmbPayment = new ComboBox();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            pictureBox1 = new PictureBox();
            pictureBox3 = new PictureBox();
            cmbMechanic = new ComboBox();
            txtSearch = new TextBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // txtVehicleType
            // 
            txtVehicleType.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtVehicleType.Location = new Point(12, 84);
            txtVehicleType.Name = "txtVehicleType";
            txtVehicleType.Size = new Size(200, 26);
            txtVehicleType.TabIndex = 0;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtTotalAmount.Location = new Point(152, 302);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(100, 26);
            txtTotalAmount.TabIndex = 1;
            // 
            // txtIssues
            // 
            txtIssues.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtIssues.Location = new Point(12, 135);
            txtIssues.Name = "txtIssues";
            txtIssues.Size = new Size(200, 26);
            txtIssues.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtName.Location = new Point(12, 33);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 26);
            txtName.TabIndex = 3;
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(1, 77);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(txtAddress);
            splitContainer1.Panel1.Controls.Add(btnDelete);
            splitContainer1.Panel1.Controls.Add(btnUpdate);
            splitContainer1.Panel1.Controls.Add(btnAdd);
            splitContainer1.Panel1.Controls.Add(label6);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(dtpSchedule);
            splitContainer1.Panel1.Controls.Add(cmbPayment);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(txtName);
            splitContainer1.Panel1.Controls.Add(txtVehicleType);
            splitContainer1.Panel1.Controls.Add(txtIssues);
            splitContainer1.Panel1.Controls.Add(txtTotalAmount);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Size = new Size(918, 371);
            splitContainer1.SplitterDistance = 306;
            splitContainer1.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.Location = new Point(12, 215);
            label5.Name = "label5";
            label5.Size = new Size(84, 19);
            label5.TabIndex = 16;
            label5.Text = "ADDRESS";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtAddress.Location = new Point(11, 237);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(200, 26);
            txtAddress.TabIndex = 15;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold);
            btnDelete.Location = new Point(174, 338);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += button3_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold);
            btnUpdate.Location = new Point(93, 338);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += button2_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold);
            btnAdd.Location = new Point(12, 338);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.Location = new Point(11, 305);
            label6.Name = "label6";
            label6.Size = new Size(135, 19);
            label6.TabIndex = 11;
            label6.Text = "TOTAL AMOUNT";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.Location = new Point(11, 164);
            label4.Name = "label4";
            label4.Size = new Size(157, 19);
            label4.TabIndex = 9;
            label4.Text = "REPAIR SCHEDULE";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.Location = new Point(11, 113);
            label3.Name = "label3";
            label3.Size = new Size(138, 19);
            label3.TabIndex = 8;
            label3.Text = "ISSUE/PROBLEM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.Location = new Point(11, 62);
            label2.Name = "label2";
            label2.Size = new Size(122, 19);
            label2.TabIndex = 7;
            label2.Text = "VEHICLE TYPE";
            label2.Click += label2_Click;
            // 
            // dtpSchedule
            // 
            dtpSchedule.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            dtpSchedule.Location = new Point(11, 186);
            dtpSchedule.Name = "dtpSchedule";
            dtpSchedule.Size = new Size(200, 26);
            dtpSchedule.TabIndex = 6;
            // 
            // cmbPayment
            // 
            cmbPayment.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            cmbPayment.FormattingEnabled = true;
            cmbPayment.Items.AddRange(new object[] { "CREDIT CARD", "GCASH", "CASH", "PALAWAN PAY", "MAYA" });
            cmbPayment.Location = new Point(11, 269);
            cmbPayment.Name = "cmbPayment";
            cmbPayment.Size = new Size(181, 27);
            cmbPayment.TabIndex = 5;
            cmbPayment.Text = "PAYMENT METHOD";
            cmbPayment.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(58, 19);
            label1.TabIndex = 4;
            label1.Text = "NAME";
            label1.Click += label1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(602, 365);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_search_50;
            pictureBox1.Location = new Point(885, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(31, 23);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.icons8_car_service_64;
            pictureBox3.Location = new Point(1, 2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(96, 69);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // cmbMechanic
            // 
            cmbMechanic.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbMechanic.FormattingEnabled = true;
            cmbMechanic.Items.AddRange(new object[] { "Jimmy neutron", "Albert einstein", "jade arwin ceasar just once", "jayrex bustillo", "kevin maghinay  palma/junix4short" });
            cmbMechanic.Location = new Point(314, 51);
            cmbMechanic.Name = "cmbMechanic";
            cmbMechanic.Size = new Size(164, 23);
            cmbMechanic.TabIndex = 8;
            cmbMechanic.Text = "AVAILABLE MECHANIC";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(743, 51);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(136, 23);
            txtSearch.TabIndex = 12;
            txtSearch.Text = "search here...";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(103, 9);
            label7.Name = "label7";
            label7.Size = new Size(555, 31);
            label7.TabIndex = 13;
            label7.Text = "JAW AUTO REPAIR SHOP MANAGEMENT";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(919, 450);
            Controls.Add(label7);
            Controls.Add(txtSearch);
            Controls.Add(cmbMechanic);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox1);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtVehicleType;
        private TextBox txtTotalAmount;
        private TextBox txtIssues;
        private TextBox txtName;
        private SplitContainer splitContainer1;
        private Label label2;
        private DateTimePicker dtpSchedule;
        private ComboBox cmbPayment;
        private Label label1;
        private DataGridView dataGridView1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private Label label6;
        private Label label4;
        private Label label3;
        private ComboBox cmbMechanic;
        private TextBox txtSearch;
        private Label label7;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private TextBox txtAddress;
        private Label label5;
    }
}

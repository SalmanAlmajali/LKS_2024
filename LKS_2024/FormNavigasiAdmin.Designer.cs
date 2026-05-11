namespace LKS_2024
{
    partial class FormNavigasiAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNavigasiAdmin));
            label1 = new Label();
            lblWelcome = new Label();
            btnKelolaUser = new Button();
            btnKelolaLaporan = new Button();
            btnLogout = new Button();
            panelKonten = new Panel();
            btnNext = new Button();
            btnPrev = new Button();
            lblPage = new Label();
            dgvLog = new DataGridView();
            btnFilter = new Button();
            dtpEnd = new DateTimePicker();
            dtpStart = new DateTimePicker();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            btnLogActivity = new Button();
            label2 = new Label();
            panelKonten.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(305, 30);
            label1.Name = "label1";
            label1.Size = new Size(155, 31);
            label1.TabIndex = 0;
            label1.Text = "LOG ACTIVITY";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(300, 56);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(0, 20);
            lblWelcome.TabIndex = 1;
            // 
            // btnKelolaUser
            // 
            btnKelolaUser.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKelolaUser.Location = new Point(51, 236);
            btnKelolaUser.Name = "btnKelolaUser";
            btnKelolaUser.Size = new Size(189, 57);
            btnKelolaUser.TabIndex = 2;
            btnKelolaUser.Text = "Kelola User";
            btnKelolaUser.UseVisualStyleBackColor = true;
            btnKelolaUser.Click += btnKelolaUser_Click;
            // 
            // btnKelolaLaporan
            // 
            btnKelolaLaporan.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKelolaLaporan.Location = new Point(51, 299);
            btnKelolaLaporan.Name = "btnKelolaLaporan";
            btnKelolaLaporan.Size = new Size(189, 61);
            btnKelolaLaporan.TabIndex = 3;
            btnKelolaLaporan.Text = "Kelola Laporan";
            btnKelolaLaporan.UseVisualStyleBackColor = true;
            btnKelolaLaporan.Click += btnKelolaLaporan_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Crimson;
            btnLogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(87, 439);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 42);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelKonten
            // 
            panelKonten.Controls.Add(btnNext);
            panelKonten.Controls.Add(btnPrev);
            panelKonten.Controls.Add(lblPage);
            panelKonten.Controls.Add(dgvLog);
            panelKonten.Controls.Add(btnFilter);
            panelKonten.Controls.Add(dtpEnd);
            panelKonten.Controls.Add(dtpStart);
            panelKonten.Controls.Add(label5);
            panelKonten.Controls.Add(label4);
            panelKonten.Controls.Add(label3);
            panelKonten.Controls.Add(panel1);
            panelKonten.Controls.Add(label1);
            panelKonten.Location = new Point(-7, 0);
            panelKonten.Name = "panelKonten";
            panelKonten.Size = new Size(892, 527);
            panelKonten.TabIndex = 5;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(610, 239);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 29);
            btnNext.TabIndex = 15;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(500, 239);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(75, 29);
            btnPrev.TabIndex = 14;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Location = new Point(581, 243);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(17, 20);
            lblPage.TabIndex = 13;
            lblPage.Text = "1";
            // 
            // dgvLog
            // 
            dgvLog.BackgroundColor = SystemColors.ActiveCaption;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.GridColor = SystemColors.ActiveCaption;
            dgvLog.Location = new Point(318, 274);
            dgvLog.Name = "dgvLog";
            dgvLog.RowHeadersWidth = 51;
            dgvLog.Size = new Size(554, 202);
            dgvLog.TabIndex = 12;
            // 
            // btnFilter
            // 
            btnFilter.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFilter.ForeColor = SystemColors.MenuHighlight;
            btnFilter.Location = new Point(654, 123);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(146, 47);
            btnFilter.TabIndex = 11;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "";
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(483, 143);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(126, 27);
            dtpEnd.TabIndex = 10;
            // 
            // dtpStart
            // 
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(305, 143);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(126, 27);
            dtpStart.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(483, 116);
            label5.Name = "label5";
            label5.Size = new Size(115, 20);
            label5.TabIndex = 8;
            label5.Text = "Sampai Tanggal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(305, 116);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 7;
            label4.Text = "Dari Tanggal";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ButtonHighlight;
            label3.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(305, 9);
            label3.Name = "label3";
            label3.Size = new Size(121, 17);
            label3.TabIndex = 6;
            label3.Text = "Pages / Dashboard";
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnLogActivity);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnKelolaUser);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnKelolaLaporan);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(283, 521);
            panel1.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(82, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(132, 129);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // btnLogActivity
            // 
            btnLogActivity.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogActivity.Location = new Point(51, 366);
            btnLogActivity.Name = "btnLogActivity";
            btnLogActivity.Size = new Size(189, 57);
            btnLogActivity.TabIndex = 13;
            btnLogActivity.Text = "Log Activity";
            btnLogActivity.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(87, 172);
            label2.Name = "label2";
            label2.Size = new Size(127, 46);
            label2.TabIndex = 6;
            label2.Text = "Admin";
            // 
            // FormNavigasiAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(888, 526);
            Controls.Add(panelKonten);
            Controls.Add(lblWelcome);
            Name = "FormNavigasiAdmin";
            Text = "FormNavigasiAdmin";
            Load += FormNavigasiAdmin_Load;
            panelKonten.ResumeLayout(false);
            panelKonten.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblWelcome;
        private Button btnKelolaUser;
        private Button btnKelolaLaporan;
        private Button btnLogout;
        private Panel panelKonten;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label4;
        private Button btnFilter;
        private DateTimePicker dtpEnd;
        private DateTimePicker dtpStart;
        private DataGridView dgvLog;
        private Button btnLogActivity;
        private PictureBox pictureBox1;
        private Label lblPage;
        private Button btnNext;
        private Button btnPrev;
    }
}
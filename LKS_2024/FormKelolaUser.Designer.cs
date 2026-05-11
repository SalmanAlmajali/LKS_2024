namespace LKS_2024
{
    partial class FormKelolaUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKelolaUser));
            dgvUser = new DataGridView();
            txtTelepon = new TextBox();
            txtNama = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            cbTipeUser = new ComboBox();
            btnTambah = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            btnLogout = new Button();
            label1 = new Label();
            btnKelolaLaporan = new Button();
            btnLogActivity = new Button();
            btnKelolaUser = new Button();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            txtSearch = new TextBox();
            btnNext = new Button();
            lblPage = new Label();
            btnPrev = new Button();
            txtAlamat = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUser).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // dgvUser
            // 
            dgvUser.BackgroundColor = SystemColors.ActiveCaption;
            dgvUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUser.GridColor = SystemColors.HighlightText;
            dgvUser.Location = new Point(19, 332);
            dgvUser.Name = "dgvUser";
            dgvUser.RowHeadersWidth = 51;
            dgvUser.Size = new Size(643, 195);
            dgvUser.TabIndex = 0;
            dgvUser.CellClick += dgvUser_CellClick;
            // 
            // txtTelepon
            // 
            txtTelepon.Location = new Point(43, 223);
            txtTelepon.Name = "txtTelepon";
            txtTelepon.Size = new Size(274, 27);
            txtTelepon.TabIndex = 1;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(43, 162);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(274, 27);
            txtNama.TabIndex = 2;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(363, 109);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(236, 27);
            txtUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(363, 162);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(236, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // cbTipeUser
            // 
            cbTipeUser.FormattingEnabled = true;
            cbTipeUser.Items.AddRange(new object[] { "Admin", "Gudang", "Kasir" });
            cbTipeUser.Location = new Point(43, 108);
            cbTipeUser.Name = "cbTipeUser";
            cbTipeUser.Size = new Size(274, 28);
            cbTipeUser.TabIndex = 5;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.LightCoral;
            btnTambah.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = SystemColors.InfoText;
            btnTambah.Image = (Image)resources.GetObject("btnTambah.Image");
            btnTambah.ImageAlign = ContentAlignment.MiddleLeft;
            btnTambah.Location = new Point(335, 212);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(106, 45);
            btnTambah.TabIndex = 6;
            btnTambah.Text = "Tambah";
            btnTambah.TextAlign = ContentAlignment.MiddleRight;
            btnTambah.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnUbah
            // 
            btnUbah.BackColor = Color.LightYellow;
            btnUbah.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUbah.ForeColor = SystemColors.InfoText;
            btnUbah.Image = (Image)resources.GetObject("btnUbah.Image");
            btnUbah.Location = new Point(447, 213);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(90, 44);
            btnUbah.TabIndex = 7;
            btnUbah.Text = "Ubah";
            btnUbah.TextAlign = ContentAlignment.MiddleRight;
            btnUbah.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUbah.UseVisualStyleBackColor = false;
            btnUbah.Click += btnUbah_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.MediumPurple;
            btnHapus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.Image = (Image)resources.GetObject("btnHapus.Image");
            btnHapus.Location = new Point(543, 212);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(108, 45);
            btnHapus.TabIndex = 8;
            btnHapus.Text = "Hapus";
            btnHapus.TextAlign = ContentAlignment.MiddleRight;
            btnHapus.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnKelolaLaporan);
            panel1.Controls.Add(btnLogActivity);
            panel1.Controls.Add(btnKelolaUser);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(259, 536);
            panel1.TabIndex = 10;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(67, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(129, 127);
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Crimson;
            btnLogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(77, 474);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 41);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(77, 176);
            label1.Name = "label1";
            label1.Size = new Size(112, 41);
            label1.TabIndex = 10;
            label1.Text = "Admin";
            // 
            // btnKelolaLaporan
            // 
            btnKelolaLaporan.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKelolaLaporan.Location = new Point(50, 321);
            btnKelolaLaporan.Name = "btnKelolaLaporan";
            btnKelolaLaporan.Size = new Size(162, 53);
            btnKelolaLaporan.TabIndex = 11;
            btnKelolaLaporan.Text = "Kelola Laporan";
            btnKelolaLaporan.UseVisualStyleBackColor = true;
            btnKelolaLaporan.Click += btnKelolaLaporan_Click;
            // 
            // btnLogActivity
            // 
            btnLogActivity.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogActivity.Location = new Point(50, 380);
            btnLogActivity.Name = "btnLogActivity";
            btnLogActivity.Size = new Size(162, 56);
            btnLogActivity.TabIndex = 12;
            btnLogActivity.Text = "Log Activity";
            btnLogActivity.UseVisualStyleBackColor = true;
            btnLogActivity.Click += btnLogActivity_Click;
            // 
            // btnKelolaUser
            // 
            btnKelolaUser.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKelolaUser.Location = new Point(50, 253);
            btnKelolaUser.Name = "btnKelolaUser";
            btnKelolaUser.Size = new Size(162, 58);
            btnKelolaUser.TabIndex = 10;
            btnKelolaUser.Text = "Kelola User";
            btnKelolaUser.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(btnNext);
            panel2.Controls.Add(lblPage);
            panel2.Controls.Add(btnPrev);
            panel2.Controls.Add(txtAlamat);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(dgvUser);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtNama);
            panel2.Controls.Add(txtUsername);
            panel2.Controls.Add(txtTelepon);
            panel2.Controls.Add(cbTipeUser);
            panel2.Controls.Add(txtPassword);
            panel2.Controls.Add(btnHapus);
            panel2.Controls.Add(btnTambah);
            panel2.Controls.Add(btnUbah);
            panel2.Location = new Point(268, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(672, 536);
            panel2.TabIndex = 11;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(593, 280);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(41, 31);
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = SystemColors.Control;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(477, 288);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(110, 20);
            txtSearch.TabIndex = 23;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(428, 284);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(34, 29);
            btnNext.TabIndex = 22;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Location = new Point(394, 287);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(17, 20);
            lblPage.TabIndex = 21;
            lblPage.Text = "1";
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(344, 282);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(34, 29);
            btnPrev.TabIndex = 20;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = true;
            // 
            // txtAlamat
            // 
            txtAlamat.Location = new Point(43, 284);
            txtAlamat.Name = "txtAlamat";
            txtAlamat.Size = new Size(274, 27);
            txtAlamat.TabIndex = 18;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(43, 261);
            label9.Name = "label9";
            label9.Size = new Size(57, 20);
            label9.TabIndex = 17;
            label9.Text = "Alamat";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(43, 197);
            label8.Name = "label8";
            label8.Size = new Size(62, 20);
            label8.TabIndex = 16;
            label8.Text = "Telepon";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(363, 139);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 15;
            label7.Text = "Password";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(363, 85);
            label6.Name = "label6";
            label6.Size = new Size(78, 20);
            label6.TabIndex = 14;
            label6.Text = "UserName";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(43, 139);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 13;
            label5.Text = "Nama";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 85);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 12;
            label4.Text = "Tipe User";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 38);
            label3.Name = "label3";
            label3.Size = new Size(153, 31);
            label3.TabIndex = 11;
            label3.Text = "KELOLA USER";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 6);
            label2.Name = "label2";
            label2.Size = new Size(134, 20);
            label2.TabIndex = 10;
            label2.Text = "Pages / Dashboard";
            // 
            // FormKelolaUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 542);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormKelolaUser";
            Text = "FormKelolaUser";
            Load += FormKelolaUser_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUser).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUser;
        private TextBox txtTelepon;
        private TextBox txtNama;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cbTipeUser;
        private Button btnTambah;
        private Button btnUbah;
        private Button btnHapus;
        private Panel panel1;
        private Panel panel2;
        private Button btnKelolaLaporan;
        private Button btnLogActivity;
        private Button btnKelolaUser;
        private Label label1;
        private Button btnLogout;
        private Label label2;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label8;
        private TextBox txtAlamat;
        private Label label9;
        private PictureBox pictureBox1;
        private Button btnNext;
        private Label lblPage;
        private Button btnPrev;
        private TextBox txtSearch;
        private PictureBox pictureBox2;
    }
}
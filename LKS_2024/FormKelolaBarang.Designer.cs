namespace LKS_2024
{
    partial class FormKelolaBarang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKelolaBarang));
            Menu = new Panel();
            label11 = new Label();
            btnLogout = new Button();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            input = new Panel();
            txtSearch = new TextBox();
            pictureBox2 = new PictureBox();
            btnPrev = new Button();
            lblPage = new Label();
            btnNext = new Button();
            dgvBarang = new DataGridView();
            label10 = new Label();
            label9 = new Label();
            btnHapus = new Button();
            btnEdit = new Button();
            btnTambah = new Button();
            txtHarga = new TextBox();
            dtpExpired = new DateTimePicker();
            cbSatuan = new ComboBox();
            txtNamaBarang = new TextBox();
            nmrJumlah = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtKodeBarang = new TextBox();
            Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            input.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBarang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmrJumlah).BeginInit();
            SuspendLayout();
            // 
            // Menu
            // 
            Menu.BackColor = Color.SteelBlue;
            Menu.Controls.Add(label11);
            Menu.Controls.Add(btnLogout);
            Menu.Controls.Add(label2);
            Menu.Controls.Add(label1);
            Menu.Controls.Add(pictureBox1);
            Menu.Dock = DockStyle.Left;
            Menu.Location = new Point(0, 0);
            Menu.Name = "Menu";
            Menu.Size = new Size(263, 570);
            Menu.TabIndex = 0;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Rockwell", 15F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ButtonHighlight;
            label11.Location = new Point(68, 375);
            label11.Name = "label11";
            label11.Size = new Size(123, 30);
            label11.TabIndex = 3;
            label11.Text = "BARANG";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.LightBlue;
            btnLogout.Location = new Point(56, 460);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(138, 50);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Rockwell", 15F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(68, 327);
            label2.Name = "label2";
            label2.Size = new Size(126, 30);
            label2.TabIndex = 2;
            label2.Text = "KELOLA ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Rockwell", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(43, 35);
            label1.Name = "label1";
            label1.Size = new Size(177, 42);
            label1.TabIndex = 1;
            label1.Text = "GUDANG";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.SteelBlue;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(68, 123);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(126, 129);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // input
            // 
            input.AutoScroll = true;
            input.BackColor = SystemColors.ButtonHighlight;
            input.Controls.Add(txtSearch);
            input.Controls.Add(pictureBox2);
            input.Controls.Add(btnPrev);
            input.Controls.Add(lblPage);
            input.Controls.Add(btnNext);
            input.Controls.Add(dgvBarang);
            input.Controls.Add(label10);
            input.Controls.Add(label9);
            input.Controls.Add(btnHapus);
            input.Controls.Add(btnEdit);
            input.Controls.Add(btnTambah);
            input.Controls.Add(txtHarga);
            input.Controls.Add(dtpExpired);
            input.Controls.Add(cbSatuan);
            input.Controls.Add(txtNamaBarang);
            input.Controls.Add(nmrJumlah);
            input.Controls.Add(label8);
            input.Controls.Add(label7);
            input.Controls.Add(label6);
            input.Controls.Add(label5);
            input.Controls.Add(label4);
            input.Controls.Add(label3);
            input.Controls.Add(txtKodeBarang);
            input.Dock = DockStyle.Fill;
            input.Location = new Point(263, 0);
            input.Name = "input";
            input.Size = new Size(796, 570);
            input.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(627, 327);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(110, 20);
            txtSearch.TabIndex = 24;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(743, 320);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(41, 31);
            pictureBox2.TabIndex = 23;
            pictureBox2.TabStop = false;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(514, 258);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(75, 29);
            btnPrev.TabIndex = 22;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Location = new Point(610, 262);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(17, 20);
            lblPage.TabIndex = 21;
            lblPage.Text = "1";
            // 
            // btnNext
            // 
            btnNext.Location = new Point(651, 258);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 29);
            btnNext.TabIndex = 20;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // dgvBarang
            // 
            dgvBarang.BackgroundColor = SystemColors.ActiveCaption;
            dgvBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBarang.Location = new Point(17, 357);
            dgvBarang.Name = "dgvBarang";
            dgvBarang.RowHeadersWidth = 51;
            dgvBarang.Size = new Size(767, 199);
            dgvBarang.TabIndex = 19;
            dgvBarang.CellClick += dgvBarang_CellClick;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(6, 35);
            label10.Name = "label10";
            label10.Size = new Size(189, 31);
            label10.TabIndex = 18;
            label10.Text = "KELOLA BARANG";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 9);
            label9.Name = "label9";
            label9.Size = new Size(134, 20);
            label9.TabIndex = 17;
            label9.Text = "Pages / Dashboard";
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.Salmon;
            btnHapus.Image = (Image)resources.GetObject("btnHapus.Image");
            btnHapus.Location = new Point(558, 156);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(111, 50);
            btnHapus.TabIndex = 15;
            btnHapus.Text = "Hapus";
            btnHapus.TextAlign = ContentAlignment.MiddleRight;
            btnHapus.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.LightGoldenrodYellow;
            btnEdit.Image = (Image)resources.GetObject("btnEdit.Image");
            btnEdit.Location = new Point(639, 80);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(111, 50);
            btnEdit.TabIndex = 14;
            btnEdit.Text = "Edit";
            btnEdit.TextAlign = ContentAlignment.MiddleRight;
            btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.MediumSpringGreen;
            btnTambah.Image = (Image)resources.GetObject("btnTambah.Image");
            btnTambah.Location = new Point(469, 75);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(111, 55);
            btnTambah.TabIndex = 13;
            btnTambah.Text = "Tambah";
            btnTambah.TextAlign = ContentAlignment.MiddleRight;
            btnTambah.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // txtHarga
            // 
            txtHarga.Location = new Point(136, 307);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(275, 27);
            txtHarga.TabIndex = 12;
            // 
            // dtpExpired
            // 
            dtpExpired.Location = new Point(136, 260);
            dtpExpired.Name = "dtpExpired";
            dtpExpired.Size = new Size(275, 27);
            dtpExpired.TabIndex = 11;
            // 
            // cbSatuan
            // 
            cbSatuan.FormattingEnabled = true;
            cbSatuan.Location = new Point(136, 209);
            cbSatuan.Name = "cbSatuan";
            cbSatuan.Size = new Size(275, 28);
            cbSatuan.TabIndex = 10;
            // 
            // txtNamaBarang
            // 
            txtNamaBarang.Location = new Point(136, 168);
            txtNamaBarang.Name = "txtNamaBarang";
            txtNamaBarang.Size = new Size(275, 27);
            txtNamaBarang.TabIndex = 9;
            // 
            // nmrJumlah
            // 
            nmrJumlah.Location = new Point(136, 123);
            nmrJumlah.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nmrJumlah.Name = "nmrJumlah";
            nmrJumlah.Size = new Size(275, 27);
            nmrJumlah.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 310);
            label8.Name = "label8";
            label8.Size = new Size(99, 20);
            label8.TabIndex = 6;
            label8.Text = "Harga Satuan";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 260);
            label7.Name = "label7";
            label7.Size = new Size(95, 20);
            label7.TabIndex = 5;
            label7.Text = "Expired Data";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 212);
            label6.Name = "label6";
            label6.Size = new Size(54, 20);
            label6.TabIndex = 4;
            label6.Text = "Satuan";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 168);
            label5.Name = "label5";
            label5.Size = new Size(100, 20);
            label5.TabIndex = 3;
            label5.Text = "Nama Barang";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 123);
            label4.Name = "label4";
            label4.Size = new Size(106, 20);
            label4.TabIndex = 2;
            label4.Text = "Jumlah Barang";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 80);
            label3.Name = "label3";
            label3.Size = new Size(95, 20);
            label3.TabIndex = 1;
            label3.Text = "Kode Barang";
            // 
            // txtKodeBarang
            // 
            txtKodeBarang.Location = new Point(136, 77);
            txtKodeBarang.Name = "txtKodeBarang";
            txtKodeBarang.Size = new Size(275, 27);
            txtKodeBarang.TabIndex = 0;
            // 
            // FormKelolaBarang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 570);
            Controls.Add(input);
            Controls.Add(Menu);
            Name = "FormKelolaBarang";
            Text = "FormKelolaBarang";
            Load += FormKelolaBarang_Load;
            Menu.ResumeLayout(false);
            Menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            input.ResumeLayout(false);
            input.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBarang).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmrJumlah).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel Menu;
        private Panel input;
        private TextBox txtKodeBarang;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Button btnLogout;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private NumericUpDown nmrJumlah;
        private TextBox txtHarga;
        private DateTimePicker dtpExpired;
        private ComboBox cbSatuan;
        private TextBox txtNamaBarang;
        private Button btnHapus;
        private Button btnEdit;
        private Button btnTambah;
        private Label label9;
        private Label label10;
        private Label label11;
        private DataGridView dgvBarang;
        private Button btnNext;
        private Label lblPage;
        private Button btnPrev;
        private PictureBox pictureBox2;
        private TextBox txtSearch;
    }
}
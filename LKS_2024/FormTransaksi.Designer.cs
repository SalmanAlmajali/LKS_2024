namespace LKS_2024
{
    partial class FormTransaksi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTransaksi));
            panel1 = new Panel();
            btnLogout = new Button();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            lblJumlahKembalian = new Label();
            txtKembalianUang = new TextBox();
            txtCash = new TextBox();
            label10 = new Label();
            btnBayar = new Button();
            txtDisc = new TextBox();
            label9 = new Label();
            label1 = new Label();
            label2 = new Label();
            btnSimpan = new Button();
            btnPrint = new Button();
            txtJumlahBayar = new TextBox();
            lblTotalSemua = new Label();
            btnReset = new Button();
            btnTambah = new Button();
            dgvKeranjang = new DataGridView();
            txtTotalHarga = new TextBox();
            nmrQuantitas = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            txtHargaSatuan = new TextBox();
            txtNamaPelanggan = new TextBox();
            label5 = new Label();
            txtTelepon = new TextBox();
            label4 = new Label();
            cbPilihMenu = new ComboBox();
            label3 = new Label();
            lblNamaKasir = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmrQuantitas).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(262, 563);
            panel1.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(84, 493);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 45);
            btnLogout.TabIndex = 20;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(-47, -32);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(312, 609);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonHighlight;
            panel2.Controls.Add(lblNamaKasir);
            panel2.Controls.Add(lblJumlahKembalian);
            panel2.Controls.Add(txtKembalianUang);
            panel2.Controls.Add(txtCash);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(btnBayar);
            panel2.Controls.Add(txtDisc);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnSimpan);
            panel2.Controls.Add(btnPrint);
            panel2.Controls.Add(txtJumlahBayar);
            panel2.Controls.Add(lblTotalSemua);
            panel2.Controls.Add(btnReset);
            panel2.Controls.Add(btnTambah);
            panel2.Controls.Add(dgvKeranjang);
            panel2.Controls.Add(txtTotalHarga);
            panel2.Controls.Add(nmrQuantitas);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtHargaSatuan);
            panel2.Controls.Add(txtNamaPelanggan);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtTelepon);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(cbPilihMenu);
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(268, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(785, 560);
            panel2.TabIndex = 1;
            // 
            // lblJumlahKembalian
            // 
            lblJumlahKembalian.AutoSize = true;
            lblJumlahKembalian.Location = new Point(18, 524);
            lblJumlahKembalian.Name = "lblJumlahKembalian";
            lblJumlahKembalian.Size = new Size(138, 20);
            lblJumlahKembalian.TabIndex = 29;
            lblJumlahKembalian.Text = "Jumlah Kembaliaan";
            // 
            // txtKembalianUang
            // 
            txtKembalianUang.Location = new Point(162, 521);
            txtKembalianUang.Name = "txtKembalianUang";
            txtKembalianUang.Size = new Size(125, 27);
            txtKembalianUang.TabIndex = 28;
            // 
            // txtCash
            // 
            txtCash.Location = new Point(77, 436);
            txtCash.Name = "txtCash";
            txtCash.Size = new Size(210, 27);
            txtCash.TabIndex = 27;
            txtCash.TextChanged += txtCash_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = SystemColors.GradientInactiveCaption;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(18, 432);
            label10.Name = "label10";
            label10.Size = new Size(53, 28);
            label10.TabIndex = 26;
            label10.Text = "Cash";
            // 
            // btnBayar
            // 
            btnBayar.BackColor = Color.PaleGreen;
            btnBayar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBayar.ForeColor = SystemColors.ControlText;
            btnBayar.ImageAlign = ContentAlignment.BottomRight;
            btnBayar.Location = new Point(18, 469);
            btnBayar.Name = "btnBayar";
            btnBayar.Size = new Size(269, 42);
            btnBayar.TabIndex = 25;
            btnBayar.Text = "Bayar";
            btnBayar.UseVisualStyleBackColor = false;
            btnBayar.Click += btnBayar_Click;
            // 
            // txtDisc
            // 
            txtDisc.Location = new Point(646, 465);
            txtDisc.Name = "txtDisc";
            txtDisc.Size = new Size(119, 27);
            txtDisc.TabIndex = 23;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(575, 465);
            label9.Name = "label9";
            label9.Size = new Size(37, 20);
            label9.TabIndex = 22;
            label9.Text = "Disc";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 29);
            label1.Name = "label1";
            label1.Size = new Size(199, 31);
            label1.TabIndex = 21;
            label1.Text = "FORM TRANSAKSI";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 9);
            label2.Name = "label2";
            label2.Size = new Size(134, 20);
            label2.TabIndex = 20;
            label2.Text = "Pages / Dashboard";
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(671, 514);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(94, 29);
            btnSimpan.TabIndex = 19;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(571, 514);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(94, 29);
            btnPrint.TabIndex = 18;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            // 
            // txtJumlahBayar
            // 
            txtJumlahBayar.Location = new Point(646, 432);
            txtJumlahBayar.Name = "txtJumlahBayar";
            txtJumlahBayar.Size = new Size(119, 27);
            txtJumlahBayar.TabIndex = 16;
            txtJumlahBayar.TextChanged += txtJumlahBayar_TextChanged;
            // 
            // lblTotalSemua
            // 
            lblTotalSemua.AutoSize = true;
            lblTotalSemua.Location = new Point(549, 432);
            lblTotalSemua.Name = "lblTotalSemua";
            lblTotalSemua.Size = new Size(91, 20);
            lblTotalSemua.TabIndex = 15;
            lblTotalSemua.Text = "Total Semua";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(619, 154);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 14;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(619, 91);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(94, 29);
            btnTambah.TabIndex = 13;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // dgvKeranjang
            // 
            dgvKeranjang.AllowUserToAddRows = false;
            dgvKeranjang.BackgroundColor = SystemColors.ActiveCaption;
            dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKeranjang.Location = new Point(15, 249);
            dgvKeranjang.Name = "dgvKeranjang";
            dgvKeranjang.RowHeadersWidth = 51;
            dgvKeranjang.Size = new Size(758, 180);
            dgvKeranjang.TabIndex = 12;
            // 
            // txtTotalHarga
            // 
            txtTotalHarga.Location = new Point(316, 207);
            txtTotalHarga.Name = "txtTotalHarga";
            txtTotalHarga.Size = new Size(209, 27);
            txtTotalHarga.TabIndex = 11;
            // 
            // nmrQuantitas
            // 
            nmrQuantitas.Location = new Point(316, 146);
            nmrQuantitas.Name = "nmrQuantitas";
            nmrQuantitas.ReadOnly = true;
            nmrQuantitas.Size = new Size(209, 27);
            nmrQuantitas.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(316, 184);
            label8.Name = "label8";
            label8.Size = new Size(91, 20);
            label8.TabIndex = 9;
            label8.Text = "Total Harga ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(316, 123);
            label7.Name = "label7";
            label7.Size = new Size(72, 20);
            label7.TabIndex = 8;
            label7.Text = "Quantitas";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(316, 66);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 7;
            label6.Text = "Harga Satuan";
            // 
            // txtHargaSatuan
            // 
            txtHargaSatuan.Location = new Point(316, 91);
            txtHargaSatuan.Name = "txtHargaSatuan";
            txtHargaSatuan.Size = new Size(209, 27);
            txtHargaSatuan.TabIndex = 6;
            // 
            // txtNamaPelanggan
            // 
            txtNamaPelanggan.Location = new Point(18, 207);
            txtNamaPelanggan.Name = "txtNamaPelanggan";
            txtNamaPelanggan.Size = new Size(232, 27);
            txtNamaPelanggan.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 184);
            label5.Name = "label5";
            label5.Size = new Size(122, 20);
            label5.TabIndex = 4;
            label5.Text = "Nama Pelanggan";
            // 
            // txtTelepon
            // 
            txtTelepon.Location = new Point(18, 146);
            txtTelepon.Name = "txtTelepon";
            txtTelepon.Size = new Size(232, 27);
            txtTelepon.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 123);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 2;
            label4.Text = "Telepon";
            // 
            // cbPilihMenu
            // 
            cbPilihMenu.FormattingEnabled = true;
            cbPilihMenu.Location = new Point(18, 91);
            cbPilihMenu.Name = "cbPilihMenu";
            cbPilihMenu.Size = new Size(232, 28);
            cbPilihMenu.TabIndex = 1;
            cbPilihMenu.SelectedIndexChanged += cbPilihMenu_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 68);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 0;
            label3.Text = "Pilih Menu";
            // 
            // lblNamaKasir
            // 
            lblNamaKasir.AutoSize = true;
            lblNamaKasir.Location = new Point(475, 37);
            lblNamaKasir.Name = "lblNamaKasir";
            lblNamaKasir.Size = new Size(58, 20);
            lblNamaKasir.TabIndex = 30;
            lblNamaKasir.Text = "label11";
            // 
            // FormTransaksi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 560);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormTransaksi";
            Text = "FormTransaksi";
            Load += FormTransaksi_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmrQuantitas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label4;
        private ComboBox cbPilihMenu;
        private Label label3;
        private Label label6;
        private TextBox txtHargaSatuan;
        private TextBox txtNamaPelanggan;
        private Label label5;
        private TextBox txtTelepon;
        private NumericUpDown nmrQuantitas;
        private Label label8;
        private Label label7;
        private TextBox txtTotalHarga;
        private DataGridView dgvKeranjang;
        private TextBox txtJumlahBayar;
        private Label lblTotalSemua;
        private Button btnReset;
        private Button btnTambah;
        private Button btnSimpan;
        private Button btnPrint;
        private Button btnLogout;
        private Label label2;
        private Label label1;
        private TextBox txtDisc;
        private Label label9;
        private Button btnBayar;
        private TextBox txtCash;
        private Label label10;
        private TextBox txtKembalianUang;
        private Label lblJumlahKembalian;
        private Label lblNamaKasir;
    }
}
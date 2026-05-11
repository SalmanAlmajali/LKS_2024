namespace LKS_2024
{
    // 1. Ganti nama class menjadi FormLaporan agar tidak bentrok dengan nama tombol
    partial class FormLaporan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLaporan));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dtpAwal = new DateTimePicker();
            dtpAkhir = new DateTimePicker();
            dgvLaporan = new DataGridView();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            btnLogout = new Button();
            btnLogActivity = new Button();
            btnKelolaLaporan = new Button();
            btnKelolaUser = new Button();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnFilter = new Button();
            btnGenerate = new Button();
            btnPrev = new Button();
            lblPage = new Label();
            btnNext = new Button();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)dgvLaporan).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // dtpAwal
            // 
            dtpAwal.Format = DateTimePickerFormat.Short;
            dtpAwal.Location = new Point(663, 80);
            dtpAwal.Name = "dtpAwal";
            dtpAwal.Size = new Size(130, 27);
            dtpAwal.TabIndex = 0;
            // 
            // dtpAkhir
            // 
            dtpAkhir.Format = DateTimePickerFormat.Short;
            dtpAkhir.Location = new Point(799, 80);
            dtpAkhir.Name = "dtpAkhir";
            dtpAkhir.Size = new Size(130, 27);
            dtpAkhir.TabIndex = 1;
            // 
            // dgvLaporan
            // 
            dgvLaporan.BackgroundColor = SystemColors.ActiveCaption;
            dgvLaporan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLaporan.GridColor = SystemColors.GradientActiveCaption;
            dgvLaporan.Location = new Point(290, 124);
            dgvLaporan.Name = "dgvLaporan";
            dgvLaporan.RowHeadersWidth = 51;
            dgvLaporan.Size = new Size(748, 140);
            dgvLaporan.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnLogActivity);
            panel1.Controls.Add(btnKelolaLaporan);
            panel1.Controls.Add(btnKelolaUser);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(276, 513);
            panel1.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(78, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(129, 127);
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Crimson;
            btnLogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(93, 458);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 42);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnLogActivity
            // 
            btnLogActivity.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogActivity.Location = new Point(44, 371);
            btnLogActivity.Name = "btnLogActivity";
            btnLogActivity.Size = new Size(189, 57);
            btnLogActivity.TabIndex = 14;
            btnLogActivity.Text = "Log Activity";
            btnLogActivity.UseVisualStyleBackColor = true;
            btnLogActivity.Click += btnLogActivity_Click;
            // 
            // btnKelolaLaporan
            // 
            btnKelolaLaporan.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKelolaLaporan.Location = new Point(44, 294);
            btnKelolaLaporan.Name = "btnKelolaLaporan";
            btnKelolaLaporan.Size = new Size(189, 61);
            btnKelolaLaporan.TabIndex = 8;
            btnKelolaLaporan.Text = "Kelola Laporan";
            btnKelolaLaporan.UseVisualStyleBackColor = true;
            // 
            // btnKelolaUser
            // 
            btnKelolaUser.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKelolaUser.Location = new Point(44, 219);
            btnKelolaUser.Name = "btnKelolaUser";
            btnKelolaUser.Size = new Size(189, 57);
            btnKelolaUser.TabIndex = 6;
            btnKelolaUser.Text = "Kelola User";
            btnKelolaUser.UseVisualStyleBackColor = true;
            btnKelolaUser.Click += btnKelolaUser_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(78, 160);
            label2.Name = "label2";
            label2.Size = new Size(127, 46);
            label2.TabIndex = 7;
            label2.Text = "Admin";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ButtonHighlight;
            label3.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(282, 9);
            label3.Name = "label3";
            label3.Size = new Size(121, 17);
            label3.TabIndex = 7;
            label3.Text = "Pages / Dashboard";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(282, 36);
            label1.Name = "label1";
            label1.Size = new Size(247, 31);
            label1.TabIndex = 8;
            label1.Text = "LAPORAN PENJUALAN";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(663, 57);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 9;
            label4.Text = "Dari Tanggal";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(799, 57);
            label5.Name = "label5";
            label5.Size = new Size(115, 20);
            label5.TabIndex = 10;
            label5.Text = "Sampai Tanggal";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(944, 62);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(94, 45);
            btnFilter.TabIndex = 11;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(600, 270);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(94, 32);
            btnGenerate.TabIndex = 12;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(399, 81);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(75, 29);
            btnPrev.TabIndex = 15;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = true;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Location = new Point(480, 87);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(17, 20);
            lblPage.TabIndex = 16;
            lblPage.Text = "1";
            // 
            // btnNext
            // 
            btnNext.Location = new Point(503, 81);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 29);
            btnNext.TabIndex = 17;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // chart1
            // 
            chart1.BackColor = SystemColors.Control;
            chartArea2.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart1.Legends.Add(legend2);
            chart1.Location = new Point(310, 308);
            chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(708, 205);
            chart1.TabIndex = 18;
            chart1.Text = "chart1";
            // 
            // FormLaporan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 512);
            Controls.Add(chart1);
            Controls.Add(btnNext);
            Controls.Add(lblPage);
            Controls.Add(btnPrev);
            Controls.Add(btnGenerate);
            Controls.Add(btnFilter);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(dgvLaporan);
            Controls.Add(dtpAkhir);
            Controls.Add(dtpAwal);
            Name = "FormLaporan";
            Text = "Laporan Transaksi";
            Load += FormLaporan_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLaporan).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpAwal;
        private DateTimePicker dtpAkhir;
        private DataGridView dgvLaporan;
        private Panel panel1;
        private Label label2;
        private Button btnKelolaUser;
        private Button btnKelolaLaporan;
        private Button btnLogActivity;
        private Button btnLogout;
        private Label label3;
        private Label label1;
        private Label label4;
        private Label label5;
        private Button btnFilter;
        private Button btnGenerate;
        private PictureBox pictureBox1;
        private Button btnPrev;
        private Label lblPage;
        private Button btnNext;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}
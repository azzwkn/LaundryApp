namespace LaundryApp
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
            cmbPelanggan = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cmbJenis = new ComboBox();
            label3 = new Label();
            txtBerat = new TextBox();
            btnTambah = new Button();
            dgvTransaksi = new DataGridView();
            btnHapus = new Button();
            btnUpdate = new Button();
            btnKembali = new Button();
            label4 = new Label();
            cmbStatus = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTransaksi).BeginInit();
            SuspendLayout();
            // 
            // cmbPelanggan
            // 
            cmbPelanggan.BackColor = SystemColors.InactiveCaption;
            cmbPelanggan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbPelanggan.ForeColor = SystemColors.ControlText;
            cmbPelanggan.FormattingEnabled = true;
            cmbPelanggan.Location = new Point(423, 87);
            cmbPelanggan.Name = "cmbPelanggan";
            cmbPelanggan.Size = new Size(182, 36);
            cmbPelanggan.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(289, 87);
            label1.Name = "label1";
            label1.Size = new Size(128, 30);
            label1.TabIndex = 1;
            label1.Text = "Pelanggan:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(256, 129);
            label2.Name = "label2";
            label2.Size = new Size(161, 30);
            label2.TabIndex = 2;
            label2.Text = "Jenis Laundry:";
            // 
            // cmbJenis
            // 
            cmbJenis.BackColor = SystemColors.InactiveCaption;
            cmbJenis.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbJenis.ForeColor = SystemColors.ControlText;
            cmbJenis.FormattingEnabled = true;
            cmbJenis.Location = new Point(423, 129);
            cmbJenis.Name = "cmbJenis";
            cmbJenis.Size = new Size(215, 36);
            cmbJenis.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(342, 171);
            label3.Name = "label3";
            label3.Size = new Size(75, 30);
            label3.TabIndex = 4;
            label3.Text = "Berat:";
            // 
            // txtBerat
            // 
            txtBerat.BackColor = SystemColors.InactiveCaption;
            txtBerat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBerat.ForeColor = SystemColors.ControlText;
            txtBerat.Location = new Point(423, 171);
            txtBerat.Name = "txtBerat";
            txtBerat.Size = new Size(110, 34);
            txtBerat.TabIndex = 5;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = SystemColors.ActiveCaption;
            btnTambah.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = SystemColors.ButtonHighlight;
            btnTambah.Location = new Point(194, 264);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(140, 42);
            btnTambah.TabIndex = 6;
            btnTambah.Text = "TAMBAH";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // dgvTransaksi
            // 
            dgvTransaksi.BackgroundColor = SystemColors.ActiveCaption;
            dgvTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransaksi.GridColor = SystemColors.InactiveCaptionText;
            dgvTransaksi.Location = new Point(12, 312);
            dgvTransaksi.Name = "dgvTransaksi";
            dgvTransaksi.RowHeadersWidth = 62;
            dgvTransaksi.Size = new Size(925, 213);
            dgvTransaksi.TabIndex = 8;
            dgvTransaksi.CellClick += dgvTransaksi_CellClick;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = SystemColors.ActiveCaption;
            btnHapus.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = SystemColors.ButtonHighlight;
            btnHapus.Location = new Point(502, 264);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(117, 42);
            btnHapus.TabIndex = 7;
            btnHapus.Text = "HAPUS";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.ActiveCaption;
            btnUpdate.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(355, 264);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(124, 42);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnKembali
            // 
            btnKembali.BackColor = SystemColors.ActiveCaption;
            btnKembali.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKembali.ForeColor = SystemColors.ButtonHighlight;
            btnKembali.Location = new Point(641, 264);
            btnKembali.Name = "btnKembali";
            btnKembali.Size = new Size(139, 42);
            btnKembali.TabIndex = 10;
            btnKembali.Text = "KEMBALI";
            btnKembali.UseVisualStyleBackColor = false;
            btnKembali.Click += btnKembali_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(334, 211);
            label4.Name = "label4";
            label4.Size = new Size(83, 30);
            label4.TabIndex = 11;
            label4.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = SystemColors.InactiveCaption;
            cmbStatus.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(423, 211);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(182, 36);
            cmbStatus.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(298, 24);
            label5.Name = "label5";
            label5.Size = new Size(380, 43);
            label5.TabIndex = 13;
            label5.Text = "TRANSAKSI LAUNDRY";
            // 
            // FormTransaksi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(948, 537);
            Controls.Add(label5);
            Controls.Add(cmbStatus);
            Controls.Add(label4);
            Controls.Add(btnKembali);
            Controls.Add(btnUpdate);
            Controls.Add(dgvTransaksi);
            Controls.Add(btnHapus);
            Controls.Add(btnTambah);
            Controls.Add(txtBerat);
            Controls.Add(label3);
            Controls.Add(cmbJenis);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbPelanggan);
            Name = "FormTransaksi";
            Text = "FormTransaksi";
            Load += FormTransaksi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTransaksi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPelanggan;
        private Label label1;
        private Label label2;
        private ComboBox cmbJenis;
        private Label label3;
        private TextBox txtBerat;
        private Button btnTambah;
        private DataGridView dgvTransaksi;
        private Button btnHapus;
        private Button btnUpdate;
        private Button btnKembali;
        private Label label4;
        private ComboBox cmbStatus;
        private Label label5;
    }
}
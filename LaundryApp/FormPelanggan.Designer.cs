namespace LaundryApp
{
    partial class FormPelanggan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPelanggan));
            label1 = new Label();
            label2 = new Label();
            txtNama = new TextBox();
            txtNoHp = new TextBox();
            btnTambah = new Button();
            dgvPelanggan = new DataGridView();
            btnLanjut = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPelanggan).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(335, 98);
            label1.Name = "label1";
            label1.Size = new Size(80, 30);
            label1.TabIndex = 0;
            label1.Text = "Nama:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(329, 144);
            label2.Name = "label2";
            label2.Size = new Size(86, 30);
            label2.TabIndex = 1;
            label2.Text = "No HP:";
            // 
            // txtNama
            // 
            txtNama.BackColor = SystemColors.InactiveCaption;
            txtNama.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNama.ForeColor = Color.Black;
            txtNama.Location = new Point(443, 98);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(150, 34);
            txtNama.TabIndex = 2;
            // 
            // txtNoHp
            // 
            txtNoHp.BackColor = SystemColors.InactiveCaption;
            txtNoHp.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNoHp.ForeColor = Color.Black;
            txtNoHp.Location = new Point(443, 144);
            txtNoHp.Name = "txtNoHp";
            txtNoHp.Size = new Size(150, 34);
            txtNoHp.TabIndex = 3;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = SystemColors.ActiveCaption;
            btnTambah.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(348, 196);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(139, 49);
            btnTambah.TabIndex = 4;
            btnTambah.Text = "TAMBAH";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // dgvPelanggan
            // 
            dgvPelanggan.BackgroundColor = SystemColors.ActiveCaption;
            dgvPelanggan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPelanggan.GridColor = SystemColors.InactiveCaptionText;
            dgvPelanggan.Location = new Point(231, 261);
            dgvPelanggan.Name = "dgvPelanggan";
            dgvPelanggan.RowHeadersWidth = 62;
            dgvPelanggan.Size = new Size(513, 248);
            dgvPelanggan.TabIndex = 6;
            dgvPelanggan.CellContentClick += dgvPelanggan_CellContentClick;
            // 
            // btnLanjut
            // 
            btnLanjut.BackColor = SystemColors.ActiveCaption;
            btnLanjut.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLanjut.ForeColor = SystemColors.ButtonHighlight;
            btnLanjut.Location = new Point(502, 196);
            btnLanjut.Name = "btnLanjut";
            btnLanjut.Size = new Size(117, 49);
            btnLanjut.TabIndex = 7;
            btnLanjut.Text = "LANJUT";
            btnLanjut.UseVisualStyleBackColor = false;
            btnLanjut.Click += btnLanjut_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(329, 40);
            label3.Name = "label3";
            label3.Size = new Size(315, 43);
            label3.TabIndex = 8;
            label3.Text = "DATA PELANGGAN";
            // 
            // FormPelanggan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(949, 538);
            Controls.Add(label3);
            Controls.Add(btnLanjut);
            Controls.Add(dgvPelanggan);
            Controls.Add(btnTambah);
            Controls.Add(txtNoHp);
            Controls.Add(txtNama);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormPelanggan";
            Text = "FormPelanggan";
            Load += FormPelanggan_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPelanggan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNama;
        private TextBox txtNoHp;
        private Button btnTambah;
        private DataGridView dgvPelanggan;
        private Button btnLanjut;
        private Label label3;
    }
}
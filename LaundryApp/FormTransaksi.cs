using Npgsql;
using System.Data;

namespace LaundryApp
{
    public partial class FormTransaksi : Form
    {
        int id; 

        public FormTransaksi()
        {
            InitializeComponent();
        }

        private void FormTransaksi_Load(object sender, EventArgs e)
        {
            LoadPelanggan();
            LoadJenisLaundry();
            LoadTransaksi();
        }

        void LoadPelanggan()
        {
            using var conn = DbConnection.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand("SELECT * FROM pelanggan", conn);

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            cmbPelanggan.DisplayMember = "nama";
            cmbPelanggan.ValueMember = "id";
            cmbPelanggan.DataSource = dt;
        }

        void LoadJenisLaundry()
        {
            cmbJenis.Items.Clear();
            cmbJenis.Items.Add("Cuci Kering");
            cmbJenis.Items.Add("Cuci Setrika");
            cmbJenis.Items.Add("Setrika");

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Diproses");
            cmbStatus.Items.Add("Selesai");
        }

        void LoadTransaksi()
        {
            using var conn = DbConnection.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand(@"
                SELECT t.id, p.nama, t.jenis_laundry, t.berat_kg, t.total_harga, t.status
                FROM transaksi_laundry t
                JOIN pelanggan p ON p.id = t.pelanggan_id
                ORDER BY t.id", conn);

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            dgvTransaksi.DataSource = dt;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBerat.Text) || cmbPelanggan.SelectedValue == null || string.IsNullOrEmpty(cmbJenis.Text))
            {
                MessageBox.Show("Semua inputan wajib diisi!");
                return;
            }

            int harga = 0;
            if (cmbJenis.Text == "Cuci Kering") harga = 7000;
            else if (cmbJenis.Text == "Cuci Setrika") harga = 10000;
            else harga = 5000;

            int berat = int.Parse(txtBerat.Text);
            int total = harga * berat;

            using var conn = DbConnection.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand(@"INSERT INTO transaksi_laundry (pelanggan_id, jenis_laundry, berat_kg, total_harga) 
                                          VALUES (@p, @j, @b, @t)", conn);

            cmd.Parameters.AddWithValue("@p", cmbPelanggan.SelectedValue);
            cmd.Parameters.AddWithValue("@j", cmbJenis.Text);
            cmd.Parameters.AddWithValue("@b", berat);
            cmd.Parameters.AddWithValue("@t", total);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Transaksi baru berhasil ditambahkan!");

            LoadTransaksi();
            txtBerat.Clear();
        }

        private void dgvTransaksi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvTransaksi.Rows[e.RowIndex].Cells[0].Value);

                cmbPelanggan.Text = dgvTransaksi.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbJenis.Text = dgvTransaksi.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtBerat.Text = dgvTransaksi.Rows[e.RowIndex].Cells[3].Value.ToString();

                if (dgvTransaksi.Rows[e.RowIndex].Cells[5].Value != null)
                {
                    cmbStatus.Text = dgvTransaksi.Rows[e.RowIndex].Cells[5].Value.ToString();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Pilih transaksi dari tabel terlebih dahulu!");
                return;
            }

            using var conn = DbConnection.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand("UPDATE transaksi_laundry SET status=@status WHERE id=@id", conn);

            cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Status transaksi berhasil diperbarui!");

            LoadTransaksi();
            id = 0; 
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Pilih transaksi dari tabel yang ingin dihapus terlebih dahulu!");
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus transaksi ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No) return;

            using var conn = DbConnection.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand("DELETE FROM transaksi_laundry WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Transaksi berhasil dihapus!");

            LoadTransaksi();
            id = 0; 
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            Form formPelanggan = Application.OpenForms["FormPelanggan"];
            if (formPelanggan != null)
            {
                formPelanggan.Show();
            }
            else
            {
                FormPelanggan baru = new FormPelanggan();
                baru.Show();
            }
            this.Close();
        }
    }
}
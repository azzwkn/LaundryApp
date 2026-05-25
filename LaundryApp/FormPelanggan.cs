using Npgsql;
using System.Data;

namespace LaundryApp
{
    public partial class FormPelanggan : Form
    {
        int id;

        public FormPelanggan()
        {
            InitializeComponent();
        }

        private void FormPelanggan_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            using var conn = DbConnection.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand("SELECT * FROM pelanggan ORDER BY id", conn);

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            dgvPelanggan.DataSource = dt;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using var conn = DbConnection.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand(
                "INSERT INTO pelanggan(nama,no_hp) VALUES (@n,@h)", conn);

            cmd.Parameters.AddWithValue("n", txtNama.Text);
            cmd.Parameters.AddWithValue("h", txtNoHp.Text);

            cmd.ExecuteNonQuery();

            LoadData();

            txtNama.Clear();
            txtNoHp.Clear();
        }

        private void dgvPelanggan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvPelanggan.Rows[e.RowIndex].Cells[0].Value);
            }
        }


        private void btnLanjut_Click(object sender, EventArgs e)
        {
            FormTransaksi formTransaksi = new FormTransaksi();

            formTransaksi.Show();

            this.Hide();
        }
    }
}
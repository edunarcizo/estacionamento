using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace estacionamento
{
    public partial class FrmListarVagas : Form
    {
        public FrmListarVagas()
        {
            InitializeComponent();
            CarregarVagas();
        }

        private void FrmListarVagas_Load(object sender, EventArgs e)
        {

        }

        private void CarregarVagas()
        {
            var conn = new Conexao().GetConexao();
            conn.Open();
            
            string sql = "SELECT IdVaga, Numero, Status FROM Vagas";
            MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvVagas.DataSource = dt;
            conn.Close();
        }

        

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAtualizar_Click_1(object sender, EventArgs e)
        {
            CarregarVagas();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace estacionamento
{
    public partial class FrmListarVeiculo : Form
    {
        public FrmListarVeiculo()
        {
            InitializeComponent();
        }

        private void CarregarVeiculos()
        {
            var conn = new Conexao().GetConexao();
            conn.Open();

            string sql = "SELECT v.IdVeiculo, v.Placa, v.Modelo, v.Cor, g.Numero AS Vaga, v.DataEntrada, v.DataSaida " +
                         "FROM Veiculos v JOIN Vagas g ON v.IdVaga = g.IdVaga";
            MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvVeiculos.DataSource = dt;
            conn.Close();
        }


        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void RegistrarSaida(int idVeiculo, int idVaga)
        {
            var conn = new Conexao().GetConexao();
            conn.Open();

            string sql = "UPDATE Veiculos SET DataSaida=NOW() WHERE IdVeiculo=@id";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idVeiculo);
            cmd.ExecuteNonQuery();

            string sqlVaga = "UPDATE Vagas SET Status='Livre' WHERE IdVaga=@idVaga";
            MySqlCommand cmdVaga = new MySqlCommand(sqlVaga, conn);
            cmdVaga.Parameters.AddWithValue("@idVaga", idVaga);
            cmdVaga.ExecuteNonQuery();

            conn.Close();
        }

        private void btnAtualizar_Click_1(object sender, EventArgs e)
        {
            CarregarVeiculos();
        }

        private void btnSaida_Click_1(object sender, EventArgs e)
        {
            if (dgvVeiculos.SelectedRows.Count > 0)
            {
                int idVeiculo = Convert.ToInt32(dgvVeiculos.SelectedRows[0].Cells["IdVeiculo"].Value);
                int vaga = Convert.ToInt32(dgvVeiculos.SelectedRows[0].Cells["Vaga"].Value);

                RegistrarSaida(idVeiculo, vaga);
            }
        }
    }
}

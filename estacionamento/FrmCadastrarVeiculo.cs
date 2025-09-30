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
    public partial class FrmCadastrarVeiculo : Form
    {
        public FrmCadastrarVeiculo()
        {
            InitializeComponent();
            CarregarVagasLivres();
        }

        private void FrmCadastrarVeiculo_Load(object sender, EventArgs e)
        {
            var conn = new Conexao().GetConexao();
            conn.Open();
            string sql = "SELECT IdVaga, Numero FROM Vagas WHERE Status='Livre'";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbVaga.DataSource = dt;
            cmbVaga.DisplayMember = "Numero";   
            cmbVaga.ValueMember = "IdVaga";

            conn.Close();
        }
        private void CarregarVagasLivres()
        {
            var conn = new Conexao().GetConexao();
            conn.Open();
            string sql = "SELECT IdVaga, Numero FROM Vagas WHERE Status='Livre'";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbVaga.Items.Add(new
                {
                    Id = dr.GetInt32("IdVaga"),
                    Texto = "Vaga " + dr.GetInt32("Numero")
                });
            }

            cmbVaga.DisplayMember = "Texto";
            cmbVaga.ValueMember = "Id";

            conn.Close();
        }

        

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void CadastrarVeiculo(string placa, string modelo, string cor, int idVaga)
        {
            var conn = new Conexao().GetConexao();
            conn.Open();

            string sql = "INSERT INTO Veiculos (Placa, Modelo, Cor, IdVaga, DataEntrada) " +
                         "VALUES (@placa, @modelo, @cor, @idVaga, NOW())";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@placa", placa);
            cmd.Parameters.AddWithValue("@modelo", modelo);
            cmd.Parameters.AddWithValue("@cor", cor);
            cmd.Parameters.AddWithValue("@idVaga", idVaga);
            cmd.ExecuteNonQuery();


            string sqlVaga = "UPDATE Vagas SET Status='Ocupada' WHERE IdVaga=@idVaga";
            MySqlCommand cmdVaga = new MySqlCommand(sqlVaga, conn);
            cmdVaga.Parameters.AddWithValue("@idVaga", idVaga);
            cmdVaga.ExecuteNonQuery();
            
            
                MessageBox.Show("Veículo cadastrado com sucesso!");
            

            conn.Close();
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            try
            {

                string placa = txtPlaca.Text;
                string modelo = txtModelo.Text;
                string cor = txtCor.Text;
                int idVaga = Convert.ToInt32(cmbVaga.SelectedValue);
                CadastrarVeiculo(placa, modelo, cor, idVaga);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar veículo: " + ex.Message);
            }
        }
    }
}

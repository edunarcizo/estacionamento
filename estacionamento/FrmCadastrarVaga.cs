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
    public partial class FrmCadastrarVaga : Form
    {
        public FrmCadastrarVaga()
        {
            InitializeComponent();
        }

        

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void CadastrarVaga(int numero)
        {
            var conn = new Conexao().GetConexao();
            conn.Open();
            string sql = "INSERT INTO Vagas (Numero, Status) VALUES (@numero, 'Livre')";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@numero", numero);
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            try
            {
                int numero = int.Parse(txtNumero.Text);

                CadastrarVaga(numero);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar vaga: " + ex.Message);
            }
        }
    }
}

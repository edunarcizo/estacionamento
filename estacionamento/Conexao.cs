using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estacionamento
{
    public class Conexao
    {
        private MySqlConnection conexao;

        public Conexao()
        {
            string conn = "server=localhost;database=estacionamento;user=root;password=''";
            conexao = new MySqlConnection(conn);
        }

        public MySqlConnection GetConexao()
        {
            return conexao;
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

            conn.Close();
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
    }
}

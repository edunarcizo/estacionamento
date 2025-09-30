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
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }


        private void btnCadastrarVaga_Click_1(object sender, EventArgs e)
        {
            FrmCadastrarVaga f = new FrmCadastrarVaga();
            f.Show();
        }

        private void btnCadastrarVeiculo_Click(object sender, EventArgs e)
        {
            FrmCadastrarVeiculo f = new FrmCadastrarVeiculo();
            f.Show();
        }

        private void btnListarVeiculos_Click(object sender, EventArgs e)
        {
            FrmListarVeiculo f = new FrmListarVeiculo();
            f.Show();
        }

        private void btnListarVagas_Click(object sender, EventArgs e)
        {
            FrmListarVagas f = new FrmListarVagas();
            f.Show();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
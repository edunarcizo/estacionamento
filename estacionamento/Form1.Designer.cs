namespace estacionamento
{
    partial class FormMain
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnCadastrarVaga = new System.Windows.Forms.Button();
            this.btnCadastrarVeiculo = new System.Windows.Forms.Button();
            this.btnListarVeiculos = new System.Windows.Forms.Button();
            this.btnListarVagas = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(290, 136);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(138, 13);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "SIstema de estacionamento";
            // 
            // btnCadastrarVaga
            // 
            this.btnCadastrarVaga.AutoSize = true;
            this.btnCadastrarVaga.Location = new System.Drawing.Point(110, 175);
            this.btnCadastrarVaga.Name = "btnCadastrarVaga";
            this.btnCadastrarVaga.Size = new System.Drawing.Size(89, 23);
            this.btnCadastrarVaga.TabIndex = 1;
            this.btnCadastrarVaga.Text = "Cadastrar vaga";
            this.btnCadastrarVaga.UseVisualStyleBackColor = true;
            this.btnCadastrarVaga.Click += new System.EventHandler(this.btnCadastrarVaga_Click_1);
            // 
            // btnCadastrarVeiculo
            // 
            this.btnCadastrarVeiculo.AutoSize = true;
            this.btnCadastrarVeiculo.Location = new System.Drawing.Point(241, 175);
            this.btnCadastrarVeiculo.Name = "btnCadastrarVeiculo";
            this.btnCadastrarVeiculo.Size = new System.Drawing.Size(101, 23);
            this.btnCadastrarVeiculo.TabIndex = 2;
            this.btnCadastrarVeiculo.Text = "Cadastrar veículo";
            this.btnCadastrarVeiculo.UseVisualStyleBackColor = true;
            this.btnCadastrarVeiculo.Click += new System.EventHandler(this.btnCadastrarVeiculo_Click);
            // 
            // btnListarVeiculos
            // 
            this.btnListarVeiculos.AutoSize = true;
            this.btnListarVeiculos.Location = new System.Drawing.Point(387, 175);
            this.btnListarVeiculos.Name = "btnListarVeiculos";
            this.btnListarVeiculos.Size = new System.Drawing.Size(86, 23);
            this.btnListarVeiculos.TabIndex = 3;
            this.btnListarVeiculos.Text = "Listar veículos";
            this.btnListarVeiculos.UseVisualStyleBackColor = true;
            this.btnListarVeiculos.Click += new System.EventHandler(this.btnListarVeiculos_Click);
            // 
            // btnListarVagas
            // 
            this.btnListarVagas.AutoSize = true;
            this.btnListarVagas.Location = new System.Drawing.Point(524, 174);
            this.btnListarVagas.Name = "btnListarVagas";
            this.btnListarVagas.Size = new System.Drawing.Size(75, 23);
            this.btnListarVagas.TabIndex = 4;
            this.btnListarVagas.Text = "Listar vagas";
            this.btnListarVagas.UseVisualStyleBackColor = true;
            this.btnListarVagas.Click += new System.EventHandler(this.btnListarVagas_Click);
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(325, 225);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(75, 23);
            this.btnSair.TabIndex = 5;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnListarVagas);
            this.Controls.Add(this.btnListarVeiculos);
            this.Controls.Add(this.btnCadastrarVeiculo);
            this.Controls.Add(this.btnCadastrarVaga);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Estacionamento";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnCadastrarVaga;
        private System.Windows.Forms.Button btnCadastrarVeiculo;
        private System.Windows.Forms.Button btnListarVeiculos;
        private System.Windows.Forms.Button btnListarVagas;
        private System.Windows.Forms.Button btnSair;
    }
}


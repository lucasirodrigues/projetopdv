namespace Sistema
{
    partial class frm_cadastroClientes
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txt_endereco = new TextBox();
            txt_cep = new TextBox();
            txt_contato = new TextBox();
            txt_telefone = new TextBox();
            txt_celular = new TextBox();
            txt_obs = new TextBox();
            txt_cidade = new TextBox();
            label10 = new Label();
            txt_nome = new TextBox();
            txt_ID = new TextBox();
            txt_email = new TextBox();
            dgv_dados = new DataGridView();
            label11 = new Label();
            btn_inserir = new Button();
            btn_atualizar = new Button();
            btn_selecionar = new Button();
            btn_salvar = new Button();
            btn_sair = new Button();
            btn_excluir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_dados).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 19);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 51);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 1;
            label2.Text = "Endereço";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 84);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 2;
            label3.Text = "CEP";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 123);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 3;
            label4.Text = "E-mail";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(189, 84);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 4;
            label5.Text = "Cidade";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 193);
            label6.Name = "label6";
            label6.Size = new Size(50, 15);
            label6.TabIndex = 5;
            label6.Text = "Contato";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 161);
            label7.Name = "label7";
            label7.Size = new Size(51, 15);
            label7.TabIndex = 6;
            label7.Text = "Telefone";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(344, 161);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 7;
            label8.Text = "Celular";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(344, 190);
            label9.Name = "label9";
            label9.Size = new Size(28, 15);
            label9.TabIndex = 8;
            label9.Text = "Obs";
            label9.Click += label9_Click;
            // 
            // txt_endereco
            // 
            txt_endereco.Location = new Point(83, 48);
            txt_endereco.Name = "txt_endereco";
            txt_endereco.Size = new Size(563, 23);
            txt_endereco.TabIndex = 3;
            // 
            // txt_cep
            // 
            txt_cep.Location = new Point(83, 81);
            txt_cep.Name = "txt_cep";
            txt_cep.Size = new Size(100, 23);
            txt_cep.TabIndex = 4;
            // 
            // txt_contato
            // 
            txt_contato.Location = new Point(83, 187);
            txt_contato.Name = "txt_contato";
            txt_contato.Size = new Size(252, 23);
            txt_contato.TabIndex = 9;
            // 
            // txt_telefone
            // 
            txt_telefone.Location = new Point(83, 158);
            txt_telefone.Name = "txt_telefone";
            txt_telefone.Size = new Size(252, 23);
            txt_telefone.TabIndex = 7;
            // 
            // txt_celular
            // 
            txt_celular.Location = new Point(394, 158);
            txt_celular.Name = "txt_celular";
            txt_celular.Size = new Size(252, 23);
            txt_celular.TabIndex = 8;
            // 
            // txt_obs
            // 
            txt_obs.Location = new Point(394, 187);
            txt_obs.Name = "txt_obs";
            txt_obs.Size = new Size(252, 23);
            txt_obs.TabIndex = 10;
            txt_obs.TextChanged += txt_obs_TextChanged;
            // 
            // txt_cidade
            // 
            txt_cidade.Location = new Point(239, 81);
            txt_cidade.Name = "txt_cidade";
            txt_cidade.Size = new Size(407, 23);
            txt_cidade.TabIndex = 5;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(189, 19);
            label10.Name = "label10";
            label10.Size = new Size(40, 15);
            label10.TabIndex = 16;
            label10.Text = "Nome";
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(239, 16);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(407, 23);
            txt_nome.TabIndex = 2;
            // 
            // txt_ID
            // 
            txt_ID.Location = new Point(83, 16);
            txt_ID.Name = "txt_ID";
            txt_ID.Size = new Size(100, 23);
            txt_ID.TabIndex = 1;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(83, 120);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(563, 23);
            txt_email.TabIndex = 6;
            // 
            // dgv_dados
            // 
            dgv_dados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_dados.Location = new Point(21, 250);
            dgv_dados.Name = "dgv_dados";
            dgv_dados.Size = new Size(625, 213);
            dgv_dados.TabIndex = 20;
            dgv_dados.CellContentClick += dgv_dados_CellContentClick;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(22, 222);
            label11.Name = "label11";
            label11.Size = new Size(49, 15);
            label11.TabIndex = 21;
            label11.Text = "Clientes";
            // 
            // btn_inserir
            // 
            btn_inserir.Location = new Point(21, 469);
            btn_inserir.Name = "btn_inserir";
            btn_inserir.Size = new Size(75, 34);
            btn_inserir.TabIndex = 22;
            btn_inserir.Text = "Inserir";
            btn_inserir.UseVisualStyleBackColor = true;
            // 
            // btn_atualizar
            // 
            btn_atualizar.Location = new Point(183, 469);
            btn_atualizar.Name = "btn_atualizar";
            btn_atualizar.Size = new Size(75, 34);
            btn_atualizar.TabIndex = 23;
            btn_atualizar.Text = "Atualizar";
            btn_atualizar.UseVisualStyleBackColor = true;
            // 
            // btn_selecionar
            // 
            btn_selecionar.Location = new Point(102, 469);
            btn_selecionar.Name = "btn_selecionar";
            btn_selecionar.Size = new Size(75, 34);
            btn_selecionar.TabIndex = 24;
            btn_selecionar.Text = "Selecionar";
            btn_selecionar.UseVisualStyleBackColor = true;
            // 
            // btn_salvar
            // 
            btn_salvar.Location = new Point(264, 469);
            btn_salvar.Name = "btn_salvar";
            btn_salvar.Size = new Size(75, 34);
            btn_salvar.TabIndex = 25;
            btn_salvar.Text = "Salvar";
            btn_salvar.UseVisualStyleBackColor = true;
            // 
            // btn_sair
            // 
            btn_sair.Location = new Point(571, 469);
            btn_sair.Name = "btn_sair";
            btn_sair.Size = new Size(75, 34);
            btn_sair.TabIndex = 26;
            btn_sair.Text = "Sair";
            btn_sair.UseVisualStyleBackColor = true;
            // 
            // btn_excluir
            // 
            btn_excluir.Location = new Point(490, 469);
            btn_excluir.Name = "btn_excluir";
            btn_excluir.Size = new Size(75, 34);
            btn_excluir.TabIndex = 27;
            btn_excluir.Text = "Excluir";
            btn_excluir.UseVisualStyleBackColor = true;
            // 
            // frm_cadastroClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(669, 514);
            Controls.Add(btn_excluir);
            Controls.Add(btn_sair);
            Controls.Add(btn_salvar);
            Controls.Add(btn_selecionar);
            Controls.Add(btn_atualizar);
            Controls.Add(btn_inserir);
            Controls.Add(label11);
            Controls.Add(dgv_dados);
            Controls.Add(txt_email);
            Controls.Add(txt_ID);
            Controls.Add(txt_nome);
            Controls.Add(label10);
            Controls.Add(txt_cidade);
            Controls.Add(txt_obs);
            Controls.Add(txt_celular);
            Controls.Add(txt_telefone);
            Controls.Add(txt_contato);
            Controls.Add(txt_cep);
            Controls.Add(txt_endereco);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frm_cadastroClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Clientes";
            ((System.ComponentModel.ISupportInitialize)dgv_dados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txt_endereco;
        private TextBox txt_cep;
        private TextBox txt_contato;
        private TextBox txt_telefone;
        private TextBox txt_celular;
        private TextBox txt_obs;
        private TextBox txt_cidade;
        private Label label10;
        private TextBox txt_nome;
        private TextBox txt_ID;
        private TextBox txt_email;
        private DataGridView dgv_dados;
        private Label label11;
        private Button btn_inserir;
        private Button btn_atualizar;
        private Button btn_selecionar;
        private Button btn_salvar;
        private Button btn_sair;
        private Button btn_excluir;
    }
}
namespace Sistema
{
    partial class frm_usuarios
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txt_nome = new TextBox();
            txt_usuario = new TextBox();
            txt_senha = new TextBox();
            txt_confirmarSenha = new TextBox();
            txt_email = new TextBox();
            btn_salvar = new Button();
            btn_cancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.usuarios2;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(86, 83);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(124, 12);
            label1.Name = "label1";
            label1.Size = new Size(218, 30);
            label1.TabIndex = 1;
            label1.Text = "Cadastros de Usuários";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 115);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 2;
            label2.Text = "Nome ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 156);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 3;
            label3.Text = "Usuario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(171, 156);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 4;
            label4.Text = "E-mail";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 201);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 5;
            label5.Text = "Senha";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(171, 201);
            label6.Name = "label6";
            label6.Size = new Size(96, 15);
            label6.TabIndex = 6;
            label6.Text = "Confirmar Senha";
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(61, 107);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(321, 23);
            txt_nome.TabIndex = 7;
            // 
            // txt_usuario
            // 
            txt_usuario.Location = new Point(61, 148);
            txt_usuario.Name = "txt_usuario";
            txt_usuario.Size = new Size(100, 23);
            txt_usuario.TabIndex = 8;
            // 
            // txt_senha
            // 
            txt_senha.Location = new Point(61, 193);
            txt_senha.Name = "txt_senha";
            txt_senha.Size = new Size(100, 23);
            txt_senha.TabIndex = 9;
            // 
            // txt_confirmarSenha
            // 
            txt_confirmarSenha.Location = new Point(282, 193);
            txt_confirmarSenha.Name = "txt_confirmarSenha";
            txt_confirmarSenha.Size = new Size(100, 23);
            txt_confirmarSenha.TabIndex = 10;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(218, 148);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(164, 23);
            txt_email.TabIndex = 11;
            // 
            // btn_salvar
            // 
            btn_salvar.Location = new Point(61, 256);
            btn_salvar.Name = "btn_salvar";
            btn_salvar.Size = new Size(95, 41);
            btn_salvar.TabIndex = 12;
            btn_salvar.Text = "Salvar";
            btn_salvar.UseVisualStyleBackColor = true;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(218, 256);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(95, 41);
            btn_cancelar.TabIndex = 13;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.UseVisualStyleBackColor = true;
            // 
            // frn_usuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(397, 325);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_salvar);
            Controls.Add(txt_email);
            Controls.Add(txt_confirmarSenha);
            Controls.Add(txt_senha);
            Controls.Add(txt_usuario);
            Controls.Add(txt_nome);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frn_usuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Usuários";
            Load += frn_usuarios_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txt_nome;
        private TextBox txt_usuario;
        private TextBox txt_senha;
        private TextBox txt_confirmarSenha;
        private TextBox txt_email;
        private Button btn_salvar;
        private Button btn_cancelar;
    }
}
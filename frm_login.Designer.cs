
namespace Sistema
{
    partial class frm_login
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
            btn_entrar = new Button();
            btn_sair = new Button();
            txt_usuario = new TextBox();
            txt_senha = new TextBox();
            btn_cadastrar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 60);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "Usúario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 120);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 1;
            label2.Text = "Senha";
            // 
            // btn_entrar
            // 
            btn_entrar.Location = new Point(36, 177);
            btn_entrar.Name = "btn_entrar";
            btn_entrar.Size = new Size(72, 25);
            btn_entrar.TabIndex = 2;
            btn_entrar.Text = "Entrar";
            btn_entrar.UseVisualStyleBackColor = true;
            btn_entrar.Click += btn_entrar_Click;
            btn_entrar.KeyDown += txt_senha_KeyDown;
            // 
            // btn_sair
            // 
            btn_sair.Location = new Point(117, 177);
            btn_sair.Name = "btn_sair";
            btn_sair.Size = new Size(72, 25);
            btn_sair.TabIndex = 3;
            btn_sair.Text = "Sair";
            btn_sair.UseVisualStyleBackColor = true;
            btn_sair.Click += btn_sair_Click;
            // 
            // txt_usuario
            // 
            txt_usuario.Location = new Point(89, 57);
            txt_usuario.Name = "txt_usuario";
            txt_usuario.Size = new Size(100, 23);
            txt_usuario.TabIndex = 0;
            txt_usuario.TextChanged += txt_usuario_TextChanged;
            // 
            // txt_senha
            // 
            txt_senha.Location = new Point(89, 117);
            txt_senha.Name = "txt_senha";
            txt_senha.Size = new Size(100, 23);
            txt_senha.TabIndex = 1;
            txt_senha.TextChanged += txt_senha_TextChanged;
            txt_senha.KeyDown += txt_senha_KeyDown;
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.Location = new Point(36, 222);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(153, 25);
            btn_cadastrar.TabIndex = 4;
            btn_cadastrar.Text = "Cadastre-se";
            btn_cadastrar.UseVisualStyleBackColor = true;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // frm_login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(223, 284);
            Controls.Add(btn_cadastrar);
            Controls.Add(txt_senha);
            Controls.Add(txt_usuario);
            Controls.Add(btn_sair);
            Controls.Add(btn_entrar);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frm_login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += frm_login_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label label1;
        private Label label2;
        private Button btn_entrar;
        private Button btn_sair;
        private TextBox txt_usuario;
        private TextBox txt_senha;
        private Button btn_cadastrar;
    }
}
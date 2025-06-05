namespace Sistema
{
    partial class frm_categoria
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
            dgv_dados = new DataGridView();
            btn_cancelar = new Button();
            btn_excluir = new Button();
            btn_cadastrar = new Button();
            btn_novo = new Button();
            txt_categoria = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_dados).BeginInit();
            SuspendLayout();
            // 
            // dgv_dados
            // 
            dgv_dados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_dados.Location = new Point(20, 120);
            dgv_dados.Name = "dgv_dados";
            dgv_dados.Size = new Size(583, 213);
            dgv_dados.TabIndex = 21;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(263, 73);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(75, 23);
            btn_cancelar.TabIndex = 20;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.UseVisualStyleBackColor = true;
            // 
            // btn_excluir
            // 
            btn_excluir.Location = new Point(182, 73);
            btn_excluir.Name = "btn_excluir";
            btn_excluir.Size = new Size(75, 23);
            btn_excluir.TabIndex = 19;
            btn_excluir.Text = "Excluir";
            btn_excluir.UseVisualStyleBackColor = true;
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.Location = new Point(101, 73);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(75, 23);
            btn_cadastrar.TabIndex = 18;
            btn_cadastrar.Text = "Cadastrar";
            btn_cadastrar.UseVisualStyleBackColor = true;
            // 
            // btn_novo
            // 
            btn_novo.Location = new Point(20, 73);
            btn_novo.Name = "btn_novo";
            btn_novo.Size = new Size(75, 23);
            btn_novo.TabIndex = 17;
            btn_novo.Text = "Novo";
            btn_novo.UseVisualStyleBackColor = true;
            // 
            // txt_categoria
            // 
            txt_categoria.Location = new Point(84, 17);
            txt_categoria.Name = "txt_categoria";
            txt_categoria.Size = new Size(100, 23);
            txt_categoria.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 11;
            label1.Text = "Categoria";
            label1.Click += label1_Click;
            // 
            // frm_categoria
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(614, 345);
            Controls.Add(dgv_dados);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_excluir);
            Controls.Add(btn_cadastrar);
            Controls.Add(btn_novo);
            Controls.Add(txt_categoria);
            Controls.Add(label1);
            Name = "frm_categoria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Categoria";
            ((System.ComponentModel.ISupportInitialize)dgv_dados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_dados;
        private Button btn_cancelar;
        private Button btn_excluir;
        private Button btn_cadastrar;
        private Button btn_novo;
        private TextBox txt_categoria;
        private Label label1;
    }
}
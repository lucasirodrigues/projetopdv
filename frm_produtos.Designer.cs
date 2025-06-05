
namespace Sistema
{
    partial class frm_produtos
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
            txt_descricao = new TextBox();
            txt_valor = new TextBox();
            cb_categoria = new ComboBox();
            btn_novo = new Button();
            btn_cadastrar = new Button();
            btn_excluir = new Button();
            btn_cancelar = new Button();
            dgv_dados = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv_dados).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "Descrição";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(410, 26);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 1;
            label2.Text = "Categoria";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(225, 26);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 2;
            label3.Text = "Valor";
            // 
            // txt_descricao
            // 
            txt_descricao.Location = new Point(76, 23);
            txt_descricao.Name = "txt_descricao";
            txt_descricao.Size = new Size(100, 23);
            txt_descricao.TabIndex = 3;
            // 
            // txt_valor
            // 
            txt_valor.Location = new Point(264, 23);
            txt_valor.Name = "txt_valor";
            txt_valor.Size = new Size(100, 23);
            txt_valor.TabIndex = 4;
            // 
            // cb_categoria
            // 
            cb_categoria.FormattingEnabled = true;
            cb_categoria.Location = new Point(474, 23);
            cb_categoria.Name = "cb_categoria";
            cb_categoria.Size = new Size(121, 23);
            cb_categoria.TabIndex = 5;
            cb_categoria.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btn_novo
            // 
            btn_novo.Location = new Point(12, 79);
            btn_novo.Name = "btn_novo";
            btn_novo.Size = new Size(75, 23);
            btn_novo.TabIndex = 6;
            btn_novo.Text = "Novo";
            btn_novo.UseVisualStyleBackColor = true;
            btn_novo.Click += btn_novo_Click;
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.Location = new Point(93, 79);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(75, 23);
            btn_cadastrar.TabIndex = 7;
            btn_cadastrar.Text = "Cadastrar";
            btn_cadastrar.UseVisualStyleBackColor = true;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // btn_excluir
            // 
            btn_excluir.Location = new Point(174, 79);
            btn_excluir.Name = "btn_excluir";
            btn_excluir.Size = new Size(75, 23);
            btn_excluir.TabIndex = 8;
            btn_excluir.Text = "Excluir";
            btn_excluir.UseVisualStyleBackColor = true;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(255, 79);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(75, 23);
            btn_cancelar.TabIndex = 9;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.UseVisualStyleBackColor = true;
            // 
            // dgv_dados
            // 
            dgv_dados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_dados.Location = new Point(12, 126);
            dgv_dados.Name = "dgv_dados";
            dgv_dados.Size = new Size(583, 213);
            dgv_dados.TabIndex = 10;
            // 
            // frm_produtos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(607, 351);
            Controls.Add(dgv_dados);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_excluir);
            Controls.Add(btn_cadastrar);
            Controls.Add(btn_novo);
            Controls.Add(cb_categoria);
            Controls.Add(txt_valor);
            Controls.Add(txt_descricao);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frm_produtos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Produtos";
            Load += frm_produtos_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_dados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txt_descricao;
        private TextBox txt_valor;
        private ComboBox cb_categoria;
        private Button btn_novo;
        private Button btn_cadastrar;
        private Button btn_excluir;
        private Button btn_cancelar;
        private DataGridView dgv_dados;
    }
}
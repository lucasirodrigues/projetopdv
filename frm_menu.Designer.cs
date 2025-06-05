
namespace Sistema
{
    partial class frm_menu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem = new ToolStripMenuItem();
            categoriasToolStripMenuItem = new ToolStripMenuItem();
            consultasToolStripMenuItem = new ToolStripMenuItem();
            vendasToolStripMenuItem = new ToolStripMenuItem();
            relatóriosToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem1 = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            btn_produtos = new Button();
            btn_categoria = new Button();
            btn_usuario = new Button();
            btn_cliente = new Button();
            btn_consultar_produtos = new Button();
            btn_vendas = new Button();
            btn_relatorio = new Button();
            btn_sair = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, consultasToolStripMenuItem, vendasToolStripMenuItem, relatóriosToolStripMenuItem, sairToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(411, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { produtosToolStripMenuItem, categoriasToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // produtosToolStripMenuItem
            // 
            produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            produtosToolStripMenuItem.Size = new Size(180, 22);
            produtosToolStripMenuItem.Text = "Produtos";
            produtosToolStripMenuItem.Click += produtosToolStripMenuItem_Click;
            // 
            // categoriasToolStripMenuItem
            // 
            categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            categoriasToolStripMenuItem.Size = new Size(180, 22);
            categoriasToolStripMenuItem.Text = "Categorias";
            categoriasToolStripMenuItem.Click += categoriasToolStripMenuItem_Click_1;
            // 
            // consultasToolStripMenuItem
            // 
            consultasToolStripMenuItem.Name = "consultasToolStripMenuItem";
            consultasToolStripMenuItem.Size = new Size(71, 20);
            consultasToolStripMenuItem.Text = "Consultas";
            // 
            // vendasToolStripMenuItem
            // 
            vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            vendasToolStripMenuItem.Size = new Size(56, 20);
            vendasToolStripMenuItem.Text = "Vendas";
            // 
            // relatóriosToolStripMenuItem
            // 
            relatóriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { produtosToolStripMenuItem1 });
            relatóriosToolStripMenuItem.Name = "relatóriosToolStripMenuItem";
            relatóriosToolStripMenuItem.Size = new Size(71, 20);
            relatóriosToolStripMenuItem.Text = "Relatórios";
            // 
            // produtosToolStripMenuItem1
            // 
            produtosToolStripMenuItem1.Name = "produtosToolStripMenuItem1";
            produtosToolStripMenuItem1.Size = new Size(122, 22);
            produtosToolStripMenuItem1.Text = "Produtos";
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(38, 20);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // btn_produtos
            // 
            btn_produtos.FlatStyle = FlatStyle.Popup;
            btn_produtos.Image = Properties.Resources.produtos;
            btn_produtos.ImageAlign = ContentAlignment.TopCenter;
            btn_produtos.Location = new Point(12, 27);
            btn_produtos.Name = "btn_produtos";
            btn_produtos.Size = new Size(92, 84);
            btn_produtos.TabIndex = 1;
            btn_produtos.Text = "Cadastrar Produtos";
            btn_produtos.TextAlign = ContentAlignment.BottomCenter;
            btn_produtos.UseVisualStyleBackColor = true;
            btn_produtos.Click += btn_produtos_Click;
            // 
            // btn_categoria
            // 
            btn_categoria.FlatStyle = FlatStyle.Popup;
            btn_categoria.Image = Properties.Resources.categorias;
            btn_categoria.ImageAlign = ContentAlignment.TopCenter;
            btn_categoria.Location = new Point(110, 27);
            btn_categoria.Name = "btn_categoria";
            btn_categoria.Size = new Size(95, 84);
            btn_categoria.TabIndex = 2;
            btn_categoria.Text = "Cadastrar Categorias";
            btn_categoria.TextAlign = ContentAlignment.BottomCenter;
            btn_categoria.UseVisualStyleBackColor = true;
            btn_categoria.Click += btn_categoria_Click;
            // 
            // btn_usuario
            // 
            btn_usuario.FlatStyle = FlatStyle.Popup;
            btn_usuario.Image = Properties.Resources.usuarios;
            btn_usuario.ImageAlign = ContentAlignment.TopCenter;
            btn_usuario.Location = new Point(211, 27);
            btn_usuario.Name = "btn_usuario";
            btn_usuario.Size = new Size(92, 84);
            btn_usuario.TabIndex = 3;
            btn_usuario.Text = "Cadastrar Usuários";
            btn_usuario.TextAlign = ContentAlignment.BottomCenter;
            btn_usuario.UseVisualStyleBackColor = true;
            btn_usuario.Click += btn_usuario_Click;
            // 
            // btn_cliente
            // 
            btn_cliente.FlatStyle = FlatStyle.Popup;
            btn_cliente.Image = Properties.Resources.clientes;
            btn_cliente.ImageAlign = ContentAlignment.TopCenter;
            btn_cliente.Location = new Point(309, 27);
            btn_cliente.Name = "btn_cliente";
            btn_cliente.Size = new Size(92, 84);
            btn_cliente.TabIndex = 4;
            btn_cliente.Text = "Cadastrar Clientes";
            btn_cliente.TextAlign = ContentAlignment.BottomCenter;
            btn_cliente.UseVisualStyleBackColor = true;
            btn_cliente.Click += btn_cliente_Click;
            // 
            // btn_consultar_produtos
            // 
            btn_consultar_produtos.FlatStyle = FlatStyle.Popup;
            btn_consultar_produtos.Image = Properties.Resources.produtos2;
            btn_consultar_produtos.ImageAlign = ContentAlignment.TopCenter;
            btn_consultar_produtos.Location = new Point(12, 132);
            btn_consultar_produtos.Name = "btn_consultar_produtos";
            btn_consultar_produtos.Size = new Size(92, 84);
            btn_consultar_produtos.TabIndex = 5;
            btn_consultar_produtos.Text = "Consultar Produtos";
            btn_consultar_produtos.TextAlign = ContentAlignment.BottomCenter;
            btn_consultar_produtos.UseVisualStyleBackColor = true;
            btn_consultar_produtos.Click += btn_consultar_produtos_Click;
            // 
            // btn_vendas
            // 
            btn_vendas.FlatStyle = FlatStyle.Popup;
            btn_vendas.Image = Properties.Resources.vendas;
            btn_vendas.ImageAlign = ContentAlignment.TopCenter;
            btn_vendas.Location = new Point(110, 132);
            btn_vendas.Name = "btn_vendas";
            btn_vendas.Size = new Size(92, 84);
            btn_vendas.TabIndex = 6;
            btn_vendas.Text = "Cadastro de Vendas";
            btn_vendas.TextAlign = ContentAlignment.BottomCenter;
            btn_vendas.UseVisualStyleBackColor = true;
            btn_vendas.Click += btn_vendas_Click;
            // 
            // btn_relatorio
            // 
            btn_relatorio.FlatStyle = FlatStyle.Popup;
            btn_relatorio.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_relatorio.Image = Properties.Resources.relatorio;
            btn_relatorio.ImageAlign = ContentAlignment.TopCenter;
            btn_relatorio.Location = new Point(208, 132);
            btn_relatorio.Name = "btn_relatorio";
            btn_relatorio.Size = new Size(92, 84);
            btn_relatorio.TabIndex = 7;
            btn_relatorio.Text = "Relatório de Produtos";
            btn_relatorio.TextAlign = ContentAlignment.BottomCenter;
            btn_relatorio.UseVisualStyleBackColor = true;
            btn_relatorio.Click += btn_relatorio_Click;
            // 
            // btn_sair
            // 
            btn_sair.FlatStyle = FlatStyle.Popup;
            btn_sair.Image = Properties.Resources.sair;
            btn_sair.ImageAlign = ContentAlignment.TopCenter;
            btn_sair.Location = new Point(309, 132);
            btn_sair.Name = "btn_sair";
            btn_sair.Size = new Size(92, 84);
            btn_sair.TabIndex = 8;
            btn_sair.Text = "Sair do Sistema";
            btn_sair.TextAlign = ContentAlignment.BottomCenter;
            btn_sair.UseVisualStyleBackColor = true;
            btn_sair.Click += btn_sair_Click;
            // 
            // frm_menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(411, 226);
            Controls.Add(btn_sair);
            Controls.Add(btn_relatorio);
            Controls.Add(btn_vendas);
            Controls.Add(btn_consultar_produtos);
            Controls.Add(btn_cliente);
            Controls.Add(btn_usuario);
            Controls.Add(btn_categoria);
            Controls.Add(btn_produtos);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frm_menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Principal";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem;
        private ToolStripMenuItem categoriasToolStripMenuItem;
        private ToolStripMenuItem consultasToolStripMenuItem;
        private ToolStripMenuItem vendasToolStripMenuItem;
        private ToolStripMenuItem relatóriosToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem1;
        private ToolStripMenuItem sairToolStripMenuItem;
        private Button btn_produtos;
        private Button btn_categoria;
        private Button btn_usuario;
        private Button btn_cliente;
        private Button btn_consultar_produtos;
        private Button btn_vendas;
        private Button btn_relatorio;
        private Button btn_sair;
    }
}

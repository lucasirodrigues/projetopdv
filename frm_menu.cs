namespace Sistema
{
    public partial class frm_menu : Form
    {
        public frm_menu()
        {
            InitializeComponent();
        }

        private void btn_produtos_Click(object sender, EventArgs e)
        {
            frm_produtos frm = new frm_produtos();
            frm.Show();

        }

        private void btn_categoria_Click(object sender, EventArgs e)
        {
            frm_categoria frm = new frm_categoria();
            frm.Show();
        }

        private void btn_usuario_Click(object sender, EventArgs e)
        {
            frm_usuarios frm = new frm_usuarios();
            frm.Show();
        }

        private void btn_relatorio_Click(object sender, EventArgs e)
        {

        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Environment.Exit(0); // Finaliza o programa com código de saída 0
        }

        private void btn_cliente_Click(object sender, EventArgs e)
        {
            frm_cadastroClientes frm = new frm_cadastroClientes();
            frm.Show();
        }

        private void btn_consultar_produtos_Click(object sender, EventArgs e)
        {

        }

        private void btn_vendas_Click(object sender, EventArgs e)
        {

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0); // Finaliza o programa com código de saída 0
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_produtos frm = new frm_produtos();
            frm.Show();
        }
        
        private void categoriasToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frm_categoria frm = new frm_categoria();
            frm.Show();
        }
    }
}

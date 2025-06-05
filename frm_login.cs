using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema
{
    public partial class frm_login : Form
    {
        public frm_login()
        {
            InitializeComponent();
        }

        private void frm_login_Load(object sender, EventArgs e)
        {

        }

        private void txt_usuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_entrar_Click(object sender, EventArgs e)
        {
            Login(); // Chamando a função Login ao clicar no botão
        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Environment.Exit(0); // Finaliza o programa com código de saída 0
        }

        private void txt_senha_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_senha_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifica se a tecla "Enter" foi pressionada
            if (e.KeyCode == Keys.Enter)
            {
                Login(); // Chamando a função Login ao pressionar Enter
            }
        }

        private void Login()
        {
            if ((txt_usuario.Text == "admin") && (txt_senha.Text == "123"))
            {
                frm_menu frm = new frm_menu();
                this.Hide();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Usuário e/ou Senha Incorretos",
                    "Falha ao Acessar !",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txt_senha.Text = String.Empty;
                txt_senha.Focus();
            }
        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            frm_usuarios frm = new frm_usuarios();
            frm.Show();
        }
    }
}

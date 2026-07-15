using System;
using System.Windows.Forms;

namespace TAXILOT_VLIDATION_windowsForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(senha))
            {
                lblErro.Text = "Por favor, preencha todos os campos.";
                lblErro.Visible = true;
                return;
            }

            try
            {
                // Tenta autenticar na base de dados
                bool success = DatabaseHelper.Login(login, senha);

                if (success)
                {
                    lblErro.Visible = false;
                    
                    // Esconde a tela de login
                    this.Hide();

                    // Abre a tela CentralValidacoes
                    CentralValidacoes central = new CentralValidacoes();
                    
                    // Garante que o aplicativo feche quando a central for fechada
                    central.FormClosed += (s, args) => this.Close();
                    
                    central.Show();
                }
                else
                {
                    lblErro.Text = "Usuário ou senha incorretos.";
                    lblErro.Visible = true;
                    txtSenha.Clear();
                    txtSenha.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro de ligação à base de dados:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

namespace Estruturas
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnTestar_Click(object sender, EventArgs e)
        {
            string usuario = "caroldark";
            string senha = "Tente123@";

            if (usuario == txtUsuario.Text & senha == txtSenha.Text)
            {
                frmCadastro cadastro = new frmCadastro();
                cadastro.FormBorderStyle = FormBorderStyle.None;
                cadastro.Bounds = Screen.PrimaryScreen.Bounds;
                cadastro.TopMost = true;
                cadastro.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!!", "Verificação",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
                );
                txtUsuario.Focus();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtSenha.Clear();
            txtUsuario.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            int numero = 1;

            while (numero <= 7)
            {
                lsbMostra.Items.Add("Tentativa de contato = " + numero + "x");
                numero++;
            }
            
        }

        private void btnDoWhile_Click(object sender, EventArgs e)
        {

            int numero = 1;

            do
            {
                if (numero == 1)
                    lsbMostra.Items.Add("Oii!");
                else if (numero == 2)
                    lsbMostra.Items.Add("Tudo bem!");
                else if (numero == 3)
                    lsbMostra.Items.Add("Como você está?");
                else if (numero == 4)
                    lsbMostra.Items.Add("Volte sempre!");
                else if (numero == 5)
                    lsbMostra.Items.Add("Tchauu!");

                numero++;
                
            } while (numero <= 5);

        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();
            for (int numero = 1; numero <= 50; numero++)
            {
                int resultado = numero * numero;

                lsbMostra.Items.Add("Triplo de " + numero + " = " + resultado);
            }
        }

        private void btnForEach_Click(object sender, EventArgs e)
        {
            // Array ou vetor é uma estrutura de dados que armazena
            // valores que podem ser acessados por uma posição
            // séries[0] = "Dark", série[1] = "Flash",.....
            string[] séries = ["Dark", "Flash", "Anne With Ane", "Supergirl"];

            lsbMostra.Items.Clear();
            // lsbMostra.Items.Add(séries[0]);
            // lsbMostra.Items.Add(séries[1]);

            foreach (string coisas in séries)
            {
                lsbMostra.Items.Add(coisas);
            }
        }

        private void btnBreak_Click(object sender, EventArgs e)
        {
            int numero = 1;

            lsbMostra.Items.Clear();
            while (true)
            {
                lsbMostra.Items.Add("Opção " + numero);

                if (numero == 5)
                {
                    lsbMostra.Items.Add("Programa encerrado!");
                    break;
                }

                numero++;
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            int cont = 9;
            lsbMostra.Items.Clear();
            double fatorial = 1;

            while (cont <= 9 & cont >= 1)
            {
                fatorial *= cont;
                cont--;

                if (cont == 2)
                {
                    continue;
                }
                lsbMostra.Items.Add(fatorial.ToString());
            }
        }

        private void lsbMostra_SelectedIndexChanged(object sender, EventArgs e)
        {
            lsbMostra.BackColor = Color.Pink;
            lsbMostra.ForeColor = Color.Black;
        }
    }
}

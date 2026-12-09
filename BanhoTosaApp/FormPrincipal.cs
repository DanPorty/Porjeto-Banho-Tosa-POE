using BanhoTosaApp.Cadastros;
using BanhoTosaApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace BanhoTosaApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                e.Cancel = true;
            }
        }

        private void donoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroDono cadastroDono = ConfigureDI.ServiceProvider.GetService<CadastroDono>();
            cadastroDono.MdiParent = this;
            cadastroDono.Show();
        }

        private void petToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroPet cadastroPet = ConfigureDI.ServiceProvider.GetService<CadastroPet>();
            cadastroPet.MdiParent = this;
            cadastroPet.Show();
        }

        private void servicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroServico cadastroServico = ConfigureDI.ServiceProvider.GetService<CadastroServico>();
            cadastroServico.MdiParent = this;
            cadastroServico.Show();
        }

        private void agendamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroAgendamento cadastroAgendamento = ConfigureDI.ServiceProvider.GetService<CadastroAgendamento>();
            cadastroAgendamento.MdiParent = this;
            cadastroAgendamento.Show();
        }

        private void pagamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroPagamento cadastroPagamento = ConfigureDI.ServiceProvider.GetService<CadastroPagamento>();
            cadastroPagamento.MdiParent = this;
            cadastroPagamento.Show();
        }
    }
}

using BanhoTosaApp.Base;
using BanhoTosaApp.Models;
using BanhoTosaDomain.Classes;
using BanhoTosaService.Base;
using BanhoTosaService.Validators;
using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BanhoTosaApp.Cadastros
{
    public partial class CadastroDono : CadastroBase
    {
        private readonly IBaseService<Dono> _donoService;
        private List<DonoViewModel> _donos;

        public CadastroDono(IBaseService<Dono> donoService)
        {
            _donoService = donoService;
            InitializeComponent();
            nudQntServicos.Enabled = false;
        }

        private void PreencheObjeto(Dono dono)
        {
            dono.Nome = txtNome.Text;
            dono.CPF = SomenteNumeros(txtCPF);
            dono.Telefone = SomenteNumeros(txtTelefone);

            // Quantidade de serviços só é alterada manualmente na edição do Dono.
            // No cadastro novo começa em 0 e aumenta quando um serviço é agendado para ele.
            if (IsEditMode)
                dono.QntServicos = (int)nudQntServicos.Value;
        }

        // A máscara fica visível na tela; para gravar, lê apenas os dígitos.
        private static string SomenteNumeros(MaterialMaskedTextBox campo)
        {
            campo.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            var numeros = campo.Text;
            campo.TextMaskFormat = MaskFormat.IncludeLiterals;
            return numeros;
        }

        private void PreencheTela(Dono dono)
        {
            txtNome.Text = dono.Nome;
            txtCPF.Text = dono.CPF;
            txtTelefone.Text = dono.Telefone;
            nudQntServicos.Value = dono.QntServicos;
            nudQntServicos.Enabled = true;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var dono = _donoService.ReadById<Dono>(id);
                    PreencheObjeto(dono);
                    _donoService.Update<Dono, Dono, DonoValidator>(dono);
                }
                else
                {
                    var dono = new Dono();
                    PreencheObjeto(dono);
                    _donoService.Create<Dono, Dono, DonoValidator>(dono);
                }

                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Novo()
        {
            base.Novo();
            nudQntServicos.Value = 0;
            nudQntServicos.Enabled = false;
        }

        protected override void Deletar(int id)
        {
            try
            {
                _donoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _donos = _donoService.ReadAll<DonoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _donos;
            dataGridViewConsulta.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var dono = _donoService.ReadById<Dono>(id);

            txtId.Text = dono.Id.ToString();
            PreencheTela(dono);
        }
    }
}

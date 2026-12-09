using BanhoTosaApp.Base;
using BanhoTosaApp.Models;
using BanhoTosaDomain.Classes;
using BanhoTosaService.Base;
using BanhoTosaService.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BanhoTosaApp.Cadastros
{
    public partial class CadastroServico : CadastroBase
    {
        private readonly IBaseService<Servico> _servicoService;
        private List<ServicoViewModel> _servicos;

        public CadastroServico(IBaseService<Servico> servicoService)
        {
            _servicoService = servicoService;
            InitializeComponent();
            CarregaComboTarefas();
        }

        private void CarregaComboTarefas()
        {
            cmbTarefa.DataSource = Enum.GetValues(typeof(Tarefa));
            cmbTarefa.SelectedIndex = -1;
        }

        private void PreencheObjeto(Servico servico)
        {
            // Sem tarefa selecionada fica um valor inválido, e o ServicoValidator avisa o usuário.
            servico.Tarefa = cmbTarefa.SelectedItem is Tarefa tarefa ? tarefa : (Tarefa)(-1);
            servico.Valor = (double)nudValor.Value;
        }

        private void PreencheTela(Servico servico)
        {
            cmbTarefa.SelectedItem = servico.Tarefa;
            nudValor.Value = (decimal)servico.Valor;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var servico = _servicoService.ReadById<Servico>(id);
                    PreencheObjeto(servico);
                    _servicoService.Update<Servico, Servico, ServicoValidator>(servico);
                }
                else
                {
                    var servico = new Servico();
                    PreencheObjeto(servico);
                    _servicoService.Create<Servico, Servico, ServicoValidator>(servico);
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
            cmbTarefa.SelectedIndex = -1;
            nudValor.Value = 0;
        }

        protected override void Deletar(int id)
        {
            try
            {
                _servicoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _servicos = _servicoService.ReadAll<ServicoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _servicos;

            if (dataGridViewConsulta.Columns["Valor"] is not null)
                dataGridViewConsulta.Columns["Valor"].DefaultCellStyle.Format = "C2";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var servico = _servicoService.ReadById<Servico>(id);

            txtId.Text = servico.Id.ToString();
            PreencheTela(servico);
        }
    }
}

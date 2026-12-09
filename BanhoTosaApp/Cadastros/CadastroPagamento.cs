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
    public partial class CadastroPagamento : CadastroBase
    {
        private const int StatusCancelado = 3; // índice de "Cancelado" em AgendamentoViewModel.StatusNomes

        private readonly IBaseService<Pagamento> _pagamentoService;
        private readonly IBaseService<Agendamento> _agendamentoService;
        private readonly IBaseService<Dono> _donoService;
        private readonly IBaseService<Pet> _petService;
        private readonly IBaseService<Servico> _servicoService;
        private readonly IBaseService<DescontoServico> _descontoService;
        private List<PagamentoViewModel> _pagamentos;
        private List<AgendamentoViewModel> _agendamentos;

        public CadastroPagamento(
            IBaseService<Pagamento> pagamentoService,
            IBaseService<Agendamento> agendamentoService,
            IBaseService<Dono> donoService,
            IBaseService<Pet> petService,
            IBaseService<Servico> servicoService,
            IBaseService<DescontoServico> descontoService)
        {
            _pagamentoService = pagamentoService;
            _agendamentoService = agendamentoService;
            _donoService = donoService;
            _petService = petService;
            _servicoService = servicoService;
            _descontoService = descontoService;
            InitializeComponent();
            CarregaCombos();
            LimpaTela();
        }

        private void CarregaCombos(int? incluirAgendamentoId = null)
        {
            // O repositório não faz Include: carregar as entidades relacionadas antes deixa o EF
            // ligar Pagamento.Agendamento -> Pet -> Dono, Servico e DescontoServico.
            _donoService.ReadAll<DonoViewModel>().ToList();
            _petService.ReadAll<PetViewModel>().ToList();
            _servicoService.ReadAll<ServicoViewModel>().ToList();
            _descontoService.ReadAll<DescontoServicoViewModel>().ToList();

            // Pagamento x Agendamento é 1 para 1: só aparecem agendamentos sem pagamento
            // (e não cancelados). Na edição, o agendamento do próprio pagamento é incluído.
            var agendamentosComPagamento = _pagamentoService.ReadAll<PagamentoViewModel>()
                .Select(p => p.AgendamentoId)
                .ToHashSet();
            _agendamentos = _agendamentoService.ReadAll<AgendamentoViewModel>()
                .Where(a => a.Id == incluirAgendamentoId
                         || (!agendamentosComPagamento.Contains(a.Id) && a.Status != StatusCancelado))
                .OrderBy(a => a.Data)
                .ToList();

            // Sem DisplayMember/ValueMember: o combo mostra o ToString() do ViewModel.
            cmbAgendamento.DataSource = null;
            cmbAgendamento.DataSource = _agendamentos;
            cmbAgendamento.SelectedIndex = -1;
        }

        private void LimpaTela()
        {
            cmbAgendamento.Enabled = true;
            cmbAgendamento.SelectedIndex = -1;
            cmbMetodoPag.SelectedIndex = -1;
            chkFoiPago.Checked = false;
            nudValorTotal.Value = 0;
            lblResumo.Text = "Selecione um agendamento para calcular o valor.";
        }

        // Valor total = valor do serviço menos o desconto do agendamento.
        private static double CalculaValorTotal(Agendamento agendamento)
        {
            var valorServico = agendamento.Servico?.Valor ?? 0;
            var porcentagem = agendamento.DescontoServico?.Porcentagem ?? 0;
            return Math.Round(valorServico * (1 - porcentagem / 100), 2);
        }

        private void MostraResumo(Agendamento agendamento, double valorTotal)
        {
            var valorServico = agendamento.Servico?.Valor ?? 0;
            var desconto = agendamento.DescontoServico;
            var textoDesconto = desconto == null ? "sem desconto" : $"{desconto.Porcentagem}% ({desconto.Tipo})";
            lblResumo.Text = $"Serviço: {valorServico:C2}  |  Desconto: {textoDesconto}  |  Total: {valorTotal:C2}";
            nudValorTotal.Value = (decimal)valorTotal;
        }

        private void cmbAgendamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsEditMode)
                return;

            if (cmbAgendamento.SelectedItem is AgendamentoViewModel vm)
            {
                var agendamento = _agendamentoService.ReadById<Agendamento>(vm.Id);
                MostraResumo(agendamento, CalculaValorTotal(agendamento));
            }
            else
            {
                nudValorTotal.Value = 0;
                lblResumo.Text = "Selecione um agendamento para calcular o valor.";
            }
        }

        private void PreencheObjeto(Pagamento pagamento)
        {
            pagamento.MetodoPag = cmbMetodoPag.SelectedItem?.ToString() ?? string.Empty;
            pagamento.FoiPago = chkFoiPago.Checked;

            // Agendamento e valor só são definidos no pagamento novo; na edição ficam como estão.
            if (!IsEditMode)
            {
                pagamento.Agendamento = cmbAgendamento.SelectedItem is AgendamentoViewModel vm
                    ? _agendamentoService.ReadById<Agendamento>(vm.Id)
                    : null;
                pagamento.ValorTotal = pagamento.Agendamento == null ? 0 : CalculaValorTotal(pagamento.Agendamento);
            }
        }

        private void PreencheTela(Pagamento pagamento)
        {
            cmbAgendamento.SelectedItem = _agendamentos.FirstOrDefault(a => a.Id == pagamento.Agendamento?.Id);
            cmbAgendamento.Enabled = false;
            cmbMetodoPag.SelectedItem = pagamento.MetodoPag;
            chkFoiPago.Checked = pagamento.FoiPago;
            if (pagamento.Agendamento != null)
                MostraResumo(pagamento.Agendamento, pagamento.ValorTotal);
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var pagamento = _pagamentoService.ReadById<Pagamento>(id);
                    PreencheObjeto(pagamento);
                    _pagamentoService.Update<Pagamento, Pagamento, PagamentoValidator>(pagamento);
                }
                else
                {
                    var pagamento = new Pagamento();
                    PreencheObjeto(pagamento);
                    _pagamentoService.Create<Pagamento, Pagamento, PagamentoValidator>(pagamento);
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
            // Recarrega para incluir agendamentos criados depois que a tela foi aberta.
            CarregaCombos();
            LimpaTela();
        }

        protected override void Deletar(int id)
        {
            try
            {
                _pagamentoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            CarregaCombos();
            _pagamentos = _pagamentoService.ReadAll<PagamentoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _pagamentos;

            if (dataGridViewConsulta.Columns["AgendamentoId"] is not null)
                dataGridViewConsulta.Columns["AgendamentoId"].Visible = false;
            if (dataGridViewConsulta.Columns["ValorTotal"] is not null)
                dataGridViewConsulta.Columns["ValorTotal"].DefaultCellStyle.Format = "C2";
            if (dataGridViewConsulta.Columns["AgendamentoData"] is not null)
                dataGridViewConsulta.Columns["AgendamentoData"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            var titulos = new Dictionary<string, string>
            {
                ["ValorTotal"] = "Total",
                ["MetodoPag"] = "Método",
                ["FoiPago"] = "Pago",
                ["AgendamentoData"] = "Agendamento",
                ["PetNome"] = "Pet",
                ["DonoNome"] = "Dono",
                ["ServicoTarefa"] = "Serviço",
            };
            foreach (var titulo in titulos)
                if (dataGridViewConsulta.Columns[titulo.Key] is not null)
                    dataGridViewConsulta.Columns[titulo.Key].HeaderText = titulo.Value;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var pagamento = _pagamentoService.ReadById<Pagamento>(id);

            // Inclui no combo o agendamento deste pagamento (ele já tem pagamento, por isso some da lista).
            CarregaCombos(pagamento.Agendamento?.Id);
            txtId.Text = pagamento.Id.ToString();
            PreencheTela(pagamento);
        }
    }
}

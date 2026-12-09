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
    public partial class CadastroAgendamento : CadastroBase
    {
        private readonly IBaseService<Agendamento> _agendamentoService;
        private readonly IBaseService<Pet> _petService;
        private readonly IBaseService<Servico> _servicoService;
        private readonly IBaseService<Dono> _donoService;
        private readonly IBaseService<DescontoServico> _descontoService;
        private List<AgendamentoViewModel> _agendamentos;
        private List<PetViewModel> _pets;
        private List<ServicoViewModel> _servicos;

        public CadastroAgendamento(
            IBaseService<Agendamento> agendamentoService,
            IBaseService<Pet> petService,
            IBaseService<Servico> servicoService,
            IBaseService<Dono> donoService,
            IBaseService<DescontoServico> descontoService)
        {
            _agendamentoService = agendamentoService;
            _petService = petService;
            _servicoService = servicoService;
            _donoService = donoService;
            _descontoService = descontoService;
            InitializeComponent();
            CarregaCombos();
            LimpaTela();
        }

        private void CarregaCombos()
        {
            // O repositório não faz Include: carregar Donos e Descontos antes deixa o EF
            // ligar Pet.Dono e Agendamento.DescontoServico (usados no combo e no grid).
            _donoService.ReadAll<DonoViewModel>().ToList();
            _descontoService.ReadAll<DescontoServicoViewModel>().ToList();

            // Sem DisplayMember/ValueMember: o combo mostra o ToString() do ViewModel
            // ("Boris (Bruno Lara)", "Banho - R$ 50,00") e o Id vem do item selecionado.
            _pets = _petService.ReadAll<PetViewModel>().ToList();
            cmbPet.DataSource = null;
            cmbPet.DataSource = _pets;
            cmbPet.SelectedIndex = -1;

            _servicos = _servicoService.ReadAll<ServicoViewModel>().ToList();
            cmbServico.DataSource = null;
            cmbServico.DataSource = _servicos;
            cmbServico.SelectedIndex = -1;

            if (cmbStatus.Items.Count == 0)
                cmbStatus.Items.AddRange(AgendamentoViewModel.StatusNomes);

            if (cmbDesconto.DataSource == null)
                cmbDesconto.DataSource = Enum.GetValues(typeof(Tipo));
        }

        private void LimpaTela()
        {
            cmbPet.SelectedIndex = -1;
            cmbServico.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
            cmbDesconto.SelectedItem = Tipo.SemDesconto;
            nudPorcentagem.Value = 0;
            dtpData.Value = DateTime.Today;
            dtpHora.Value = DateTime.Today.AddHours(DateTime.Now.Hour + 1);
        }

        // Regra de desconto pela quantidade de serviços do dono (antes deste agendamento):
        //  - 0 serviços (primeiro serviço)        -> PrimeiraVisita, 30%
        //  - será o 10º, 20º, 30º... serviço      -> DescontoDecimal, 10%
        //  - demais                               -> SemDesconto
        private const double PorcentagemPrimeiraVisita = 30;
        private const double PorcentagemDescontoDecimal = 10;

        private static (Tipo Tipo, double Porcentagem) CalculaDesconto(int qntServicosDoDono)
        {
            if (qntServicosDoDono == 0)
                return (Tipo.PrimeiraVisita, PorcentagemPrimeiraVisita);

            if ((qntServicosDoDono + 1) % 10 == 0)
                return (Tipo.DescontoDecimal, PorcentagemDescontoDecimal);

            return (Tipo.SemDesconto, 0);
        }

        // Ao escolher o pet num agendamento novo, mostra o desconto que será aplicado.
        // Na edição o desconto já gravado é mantido.
        private void cmbPet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsEditMode)
                return;

            var desconto = (Tipo.SemDesconto, 0d);
            if (cmbPet.SelectedItem is PetViewModel pet)
            {
                var dono = _donoService.ReadById<Dono>(pet.DonoId);
                if (dono != null)
                    desconto = CalculaDesconto(dono.QntServicos);
            }

            cmbDesconto.SelectedItem = desconto.Item1;
            nudPorcentagem.Value = (decimal)desconto.Item2;
        }

        private void PreencheObjeto(Agendamento agendamento)
        {
            agendamento.Pet = cmbPet.SelectedItem is PetViewModel pet ? _petService.ReadById<Pet>(pet.Id) : null;
            agendamento.Servico = cmbServico.SelectedItem is ServicoViewModel servico ? _servicoService.ReadById<Servico>(servico.Id) : null;
            agendamento.Data = dtpData.Value.Date;
            agendamento.Data += dtpHora.Value.TimeOfDay;
            agendamento.Status = Math.Max(cmbStatus.SelectedIndex, 0);

            // O desconto é calculado só no agendamento novo, com a quantidade atual do dono.
            if (!IsEditMode && agendamento.Pet?.Dono != null)
            {
                var (tipo, porcentagem) = CalculaDesconto(agendamento.Pet.Dono.QntServicos);
                agendamento.DescontoServico = ObtemDesconto(tipo, porcentagem);
            }
        }

        // DescontoServico não tem tela própria: reaproveita um desconto igual já cadastrado
        // ou cria um novo. "SemDesconto" deixa o agendamento sem desconto (é opcional no banco).
        private DescontoServico ObtemDesconto(Tipo tipo, double porcentagem)
        {
            if (tipo == Tipo.SemDesconto)
                return null;

            var existente = _descontoService.ReadAll<DescontoServico>()
                .FirstOrDefault(d => d.Tipo == tipo && d.Porcentagem == porcentagem);
            if (existente != null)
                return existente;

            var novo = new DescontoServico { Tipo = tipo, Porcentagem = porcentagem };
            _descontoService.Create<DescontoServico, DescontoServico, DescontoServicoValidator>(novo);
            return novo;
        }

        private void PreencheTela(Agendamento agendamento)
        {
            cmbPet.SelectedItem = _pets.FirstOrDefault(p => p.Id == agendamento.Pet?.Id);
            cmbServico.SelectedItem = _servicos.FirstOrDefault(s => s.Id == agendamento.Servico?.Id);
            dtpData.Value = agendamento.Data.Date;
            dtpHora.Value = DateTime.Today.Add(agendamento.Data.TimeOfDay);
            cmbStatus.SelectedIndex = agendamento.Status >= 0 && agendamento.Status < cmbStatus.Items.Count ? agendamento.Status : 0;
            cmbDesconto.SelectedItem = agendamento.DescontoServico?.Tipo ?? Tipo.SemDesconto;
            nudPorcentagem.Value = (decimal)(agendamento.DescontoServico?.Porcentagem ?? 0);
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var agendamento = _agendamentoService.ReadById<Agendamento>(id);
                    PreencheObjeto(agendamento);
                    _agendamentoService.Update<Agendamento, Agendamento, AgendamentoValidator>(agendamento);
                }
                else
                {
                    var agendamento = new Agendamento();
                    PreencheObjeto(agendamento);
                    _agendamentoService.Create<Agendamento, Agendamento, AgendamentoValidator>(agendamento);
                    SomaServicoAoDono(agendamento);
                }

                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Regra do projeto: cada serviço agendado soma 1 na quantidade de serviços do dono do pet.
        private void SomaServicoAoDono(Agendamento agendamento)
        {
            var dono = agendamento.Pet?.Dono;
            if (dono == null)
                return;

            dono.QntServicos++;
            _donoService.Update<Dono, Dono, DonoValidator>(dono);
        }

        protected override void Novo()
        {
            base.Novo();
            // Recarrega para incluir pets e serviços cadastrados depois que a tela foi aberta.
            CarregaCombos();
            LimpaTela();
        }

        protected override void Deletar(int id)
        {
            try
            {
                _agendamentoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            CarregaCombos();
            _agendamentos = _agendamentoService.ReadAll<AgendamentoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _agendamentos;

            foreach (var coluna in new[] { "PetId", "ServicoId", "DescontoServicoId", "Status" })
                if (dataGridViewConsulta.Columns[coluna] is not null)
                    dataGridViewConsulta.Columns[coluna].Visible = false;

            if (dataGridViewConsulta.Columns["Data"] is not null)
                dataGridViewConsulta.Columns["Data"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            var titulos = new Dictionary<string, string>
            {
                ["StatusDescricao"] = "Status",
                ["PetNome"] = "Pet",
                ["DonoNome"] = "Dono",
                ["ServicoTarefa"] = "Serviço",
                ["PorcentagemDesconto"] = "Desc. %",
                ["TipoDesconto"] = "Desconto",
            };
            foreach (var titulo in titulos)
                if (dataGridViewConsulta.Columns[titulo.Key] is not null)
                    dataGridViewConsulta.Columns[titulo.Key].HeaderText = titulo.Value;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var agendamento = _agendamentoService.ReadById<Agendamento>(id);

            txtId.Text = agendamento.Id.ToString();
            PreencheTela(agendamento);
        }
    }
}

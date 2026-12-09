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
    public partial class CadastroPet : CadastroBase
    {
        private readonly IBaseService<Pet> _petService;
        private readonly IBaseService<Dono> _donoService;
        private List<DonoViewModel> _donos;
        private List<PetViewModel> _pets;

        public CadastroPet(IBaseService<Pet> petService, IBaseService<Dono> donoService)
        {
            _petService = petService;
            _donoService = donoService;
            InitializeComponent();
            CarregaComboPortes();
            CarregaComboDonos();
        }

        private void CarregaComboPortes()
        {
            cmbPorte.DataSource = Enum.GetValues(typeof(Porte));
            cmbPorte.SelectedIndex = -1;
        }

        private void CarregaComboDonos()
        {
            cmbDono.DisplayMember = nameof(DonoViewModel.Nome);
            cmbDono.ValueMember = nameof(DonoViewModel.Id);
            _donos = _donoService.ReadAll<DonoViewModel>().ToList();
            cmbDono.DataSource = null;
            cmbDono.DataSource = _donos;
            cmbDono.SelectedIndex = -1;
        }

        private void PreencheObjeto(Pet pet)
        {
            pet.Nome = txtNome.Text;
            pet.Especie = txtEspecie.Text;
            // Sem porte selecionado fica um valor inválido, e o PetValidator avisa o usuário.
            pet.Porte = cmbPorte.SelectedItem is Porte porte ? porte : (Porte)(-1);
            pet.Dono = cmbDono.SelectedValue is int donoId ? _donoService.ReadById<Dono>(donoId) : null;
        }

        private void PreencheTela(Pet pet)
        {
            txtNome.Text = pet.Nome;
            txtEspecie.Text = pet.Especie;
            cmbPorte.SelectedItem = pet.Porte;
            cmbDono.SelectedItem = _donos.FirstOrDefault(d => d.Id == pet.Dono?.Id);
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var pet = _petService.ReadById<Pet>(id);
                    PreencheObjeto(pet);
                    _petService.Update<Pet, Pet, PetValidator>(pet);
                }
                else
                {
                    var pet = new Pet();
                    PreencheObjeto(pet);
                    _petService.Create<Pet, Pet, PetValidator>(pet);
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
            // Recarrega os donos para incluir os cadastrados depois que a tela foi aberta.
            CarregaComboDonos();
            cmbPorte.SelectedIndex = -1;
        }

        protected override void Deletar(int id)
        {
            try
            {
                _petService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _pets = _petService.ReadAll<PetViewModel>().ToList();
            dataGridViewConsulta.DataSource = _pets;

            if (dataGridViewConsulta.Columns["DonoId"] is not null)
                dataGridViewConsulta.Columns["DonoId"].Visible = false;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var pet = _petService.ReadById<Pet>(id);

            txtId.Text = pet.Id.ToString();
            PreencheTela(pet);
        }
    }
}


using BanhoTosaDomain.Classes;

namespace BanhoTosaApp.Models
{
    public class AgendamentoViewModel
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public int Status { get; set; }
        public int PetId { get; set; }
        public string PetNome { get; set; } = string.Empty;
        public int ServicoId { get; set; }
        public Tarefa ServicoTarefa { get; set; }
        public int? DescontoServicoId { get; set; }
        public double PorcentagemDesconto { get; set; }
        public Tipo TipoDesconto { get; set; }
    }
}

using BanhoTosaDomain.Classes;

namespace BanhoTosaApp.Models
{
    public class AgendamentoViewModel
    {
        // Significado do campo Status (int) do Agendamento: o índice nesta lista.
        public static readonly string[] StatusNomes = { "Agendado", "Em andamento", "Concluído", "Cancelado" };

        public int Id { get; set; }
        public DateTime Data { get; set; }
        public int Status { get; set; }
        public string StatusDescricao => Status >= 0 && Status < StatusNomes.Length ? StatusNomes[Status] : Status.ToString();
        public int PetId { get; set; }
        public string PetNome { get; set; } = string.Empty;
        public string DonoNome { get; set; } = string.Empty;
        public int ServicoId { get; set; }
        public Tarefa ServicoTarefa { get; set; }
        public int? DescontoServicoId { get; set; }
        public double PorcentagemDesconto { get; set; }
        public Tipo? TipoDesconto { get; set; }

        // Texto mostrado na lista do MaterialComboBox (ele usa ToString()).
        public override string ToString() => $"#{Id} - {Data:dd/MM/yyyy HH:mm} - {PetNome} ({ServicoTarefa})";
    }
}

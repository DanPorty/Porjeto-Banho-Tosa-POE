
namespace BanhoTosaApp.Models
{
    public class PagamentoViewModel
    {
        public int Id { get; set; }
        public double ValorTotal { get; set; }
        public string MetodoPag { get; set; } = string.Empty;
        public bool FoiPago { get; set; }
        public int AgendamentoId { get; set; }
        public DateTime AgendamentoData { get; set; }
    }
}

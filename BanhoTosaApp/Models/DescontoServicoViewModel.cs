
using BanhoTosaDomain.Classes;

namespace BanhoTosaApp.Models
{
    public class DescontoServicoViewModel
    {
        public int Id { get; set; }
        public double Porcentagem { get; set; }
        public Tipo Tipo { get; set; }
    }
}

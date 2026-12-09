
using BanhoTosaDomain.Classes;

namespace BanhoTosaApp.Models
{
    public class ServicoViewModel
    {
        public int Id { get; set; }
        public Tarefa Tarefa { get; set; }
        public double Valor { get; set; }

        // texto do combo
        public override string ToString() => $"{Tarefa} - {Valor:C2}";
    }
}

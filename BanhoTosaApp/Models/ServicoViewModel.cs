
using BanhoTosaDomain.Classes;

namespace BanhoTosaApp.Models
{
    public class ServicoViewModel
    {
        public int Id { get; set; }
        public Tarefa Tarefa { get; set; }
        public double Valor { get; set; }

        // Texto mostrado na lista do MaterialComboBox (ele usa ToString()).
        public override string ToString() => $"{Tarefa} - {Valor:C2}";
    }
}


namespace BanhoTosaApp.Models
{
    public class DonoViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public int QntServicos { get; set; }

        // texto do combo
        public override string ToString() => Nome;
    }
}

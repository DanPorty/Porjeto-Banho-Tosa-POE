
namespace BanhoTosaApp.Models
{
    public class DonoViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public int QntServicos { get; set; }

        // O MaterialComboBox desenha a lista aberta usando ToString() (ignora o DisplayMember).
        public override string ToString() => Nome;
    }
}

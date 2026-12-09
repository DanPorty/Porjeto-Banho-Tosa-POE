
using BanhoTosaDomain.Classes;

namespace BanhoTosaApp.Models
{
    public class PetViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public Porte Porte { get; set; }
        public int DonoId { get; set; }
        public string DonoNome { get; set; } = string.Empty;

        // texto do combo
        public override string ToString() => $"{Nome} ({DonoNome})";
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain 
{
    public class Dono : BaseEntity
    {
        public string Nome { get; set; }

        public char CPF { get; set; }

        public char Telefone { get; set; }

        public int QntServicos { get; set; }

        public Pet Pet { get; set; }
    }
}
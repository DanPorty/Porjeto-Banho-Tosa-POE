
using BanhoTosaDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain.Classes
{
    public class Dono : BaseEntity
    {
        public string Nome { get; set; }

        public string CPF { get; set; }

        public string Telefone { get; set; }

        public int QntServicos { get; set; }

        public List<Pet> Pets { get; set; }
    }
}

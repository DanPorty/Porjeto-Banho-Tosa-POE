
using BanhoTosaDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain.Classes
{
    public class Pet : BaseEntity
    {
        public string Nome { get; set; }

        public string Especie { get; set; }

        public Porte Porte { get; set; }

        public Dono Dono { get; set; }

        public List<Agendamento> Agendamentos { get; set; }
    }
}

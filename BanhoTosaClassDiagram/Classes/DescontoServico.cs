
using BanhoTosaDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain.Classes
{
    public class DescontoServico : BaseEntity
    {
        public double Porcentagem { get; set; }

        public Tipo Tipo { get; set; }

        public List<Agendamento> Agendamentos { get; set; }
    }
}

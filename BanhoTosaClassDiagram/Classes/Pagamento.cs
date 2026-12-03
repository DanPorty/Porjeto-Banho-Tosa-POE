
using BanhoTosaDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain.Classes
{
    public class Pagamento : BaseEntity
    {
        public double ValorTotal { get; set; }

        public string MetodoPag { get; set; }

        public bool FoiPago { get; set; }

        public Agendamento Agendamento { get; set; }
    }
}

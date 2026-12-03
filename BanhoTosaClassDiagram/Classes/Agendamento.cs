
using BanhoTosaDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain.Classes
{
    public class Agendamento : BaseEntity
    {
        public DateTime Data { get; set; }

        public int Status { get; set; }

        public Pet Pet { get; set; }

        public Servico Servico { get; set; }

        public Pagamento Pagamento { get; set; }

        public DescontoServico DescontoServico { get; set; }
    }
}

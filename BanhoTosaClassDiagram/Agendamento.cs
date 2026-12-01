using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain
{
    public class Agendamento : BaseEntity
    {
        public DateTime Data { get; set; }

        public int Status { get; set; }

        public Pagamento Pagamento { get; set; }

        public DescontoServico DescontoServico { get; set; }
    }
}
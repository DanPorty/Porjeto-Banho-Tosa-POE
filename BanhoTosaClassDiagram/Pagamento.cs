using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain
{
    public class Pagamento
    {
        public double ValorTotal { get; set; }

        public string MetodoPag { get; set; }

        public bool FoiPago { get; set; }
    }
}
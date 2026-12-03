
using BanhoTosaDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BanhoTosaDomain.Classes
{
    public class Servico : BaseEntity
    {
        public Tarefa Tarefa { get; set; }

        public double Valor { get; set; }

        public List<Agendamento> Agendamentos { get; set; }
    }
}

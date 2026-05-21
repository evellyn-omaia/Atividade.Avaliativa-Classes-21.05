using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Pedido
    {
        public double ValorTotal { get; set; }

        public Pedido(double valor)
        {
            ValorTotal = valor;
        }

        public virtual double CalcularEntrega()
        {
            return 0;
        }
    }
}
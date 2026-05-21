using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
     public class PedidoInternacional : Pedido
    {
        public PedidoInternacional(double valor)
            : base(valor)
        {
        }

        public override double CalcularEntrega()
        {
            return 50;
        }
    }
}
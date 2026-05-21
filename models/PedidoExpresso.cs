using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class PedidoExpresso : Pedido
    {
        public PedidoExpresso(double valor)
            : base(valor)
        {
        }

        public override double CalcularEntrega()
        {
            return 25;
        }
    }
}
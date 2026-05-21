using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class ContaPoupanca : Contas
    {

        public double Rendimento { get; set; }
        public double TotalRendimentos { get; set; }

                public ContaPoupanca()
        {
            Rendimento = 2;
            TotalRendimentos = 0;
        }

        public override void Depositar(double valorDepositar)
        {
            base.Depositar(valorDepositar);

            double lucro = valorDepositar * (Rendimento / 100);

            base.Depositar(lucro);

            TotalRendimentos += lucro;

            Console.WriteLine($"Rendimento automático: R${lucro}");
        }


         public void MostrarRendimentos()
        {
            Console.WriteLine("");
            Console.WriteLine("//// RENDIMENTOS ////");

            Console.WriteLine($"Total ganho: R${TotalRendimentos}");
        }
    }
}
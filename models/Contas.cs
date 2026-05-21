using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Contas
    {
        public int Numero { get; set; }
        public string Titular { get; set; }
        protected double Saldo { get; set; }


        public void ExibirSaldo()
        {
            Console.WriteLine("");
            Console.WriteLine("//// DADOS DA CONTA ////");
            Console.WriteLine($"Número: {Numero}");
            Console.WriteLine($"Titular: {Titular}");
            Console.WriteLine($"Saldo: R${Saldo}");
        }

        public virtual void Sacar(double valorSacar)
        {
            Saldo -= valorSacar;
        }

        public virtual void Depositar(double valorDepositar)
        {
            Saldo += valorDepositar;
        }
    }
}
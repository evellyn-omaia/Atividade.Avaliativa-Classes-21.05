using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class ContaCorrente : Contas
    {
        public double Taxa { get; set; }
        public override void Sacar(double valorSacar)
        {
            if (valorSacar <= Saldo)
            {
                Saldo -= valorSacar+ Taxa;
                Console.WriteLine("Saque realizado!");
                Console.WriteLine($"Taxa de saque: R${Taxa}");

            }
            else
            {
                Console.WriteLine("Não foi possivel realizar o saque!");
                Console.WriteLine("Saldo insuficiente.");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Professor : Pessoa
    {
        public decimal Salario { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine("Olá, meu nome é " + Nome + " eu sou professor(a)" + " é o valor do meu salario é R$" + Salario);
        }
    }
}
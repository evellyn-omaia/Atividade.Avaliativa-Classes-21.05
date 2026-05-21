using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Diretor : Professor
    {
        public override void Apresentar()
        {
            Console.WriteLine("Olá, meu nome é " + Nome + " eu sou diretor(a)" + " é o valor do meu salario é R$" + Salario);
        }
    }
}
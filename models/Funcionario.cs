using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Funcionario
    {
        public string Nome { get; set; }

        public  double Salario { get; set; }

        public virtual void Apresentar()
        {
            Console.WriteLine("Olá, meu nome é " + Nome + " e o meu salario é R$");
        }
    }
}
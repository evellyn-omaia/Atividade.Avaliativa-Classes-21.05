using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Aluno : Pessoa
    {
        public double Nota { get; set; }
        public override void Apresentar()
        {
           Console.WriteLine("Olá meu nome é: "+ Nome + " eu sou aluno(a) e a minha idade é " + Idade + " e a minha nota é " + Nota);
        }
    }
}
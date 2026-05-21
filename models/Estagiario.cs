using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Estagiario : Funcionario
    {
         public override void Apresentar()
        {
             Console.WriteLine($"Olá, meu nome é  {Nome} sou estagiario(a) e o meu salario é R$ {Salario + (Salario * 0.005)}");
        }
    }
}
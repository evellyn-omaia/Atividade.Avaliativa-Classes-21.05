using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Guerreiro : Personagem
    {
        public string Espada { get; set; }

        public Guerreiro()
        {
            Espada = "Espada de Ferro";
            Dano = 35;
        }

        public void Atacar()
        {
            Console.WriteLine("");
            Console.WriteLine($"{Nome} atacou com a {Espada}!");
            Console.WriteLine($"Dano causado: {Dano}");
        }

        public override void MostrarStatus()
        {
            base.MostrarStatus();

            Console.WriteLine($"Espada: {Espada}");
        }
    }
}
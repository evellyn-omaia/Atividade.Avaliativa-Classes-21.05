using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
    public class Arqueiro : Personagem
    {
        public string Arco { get; set; }

        public int Flechas { get; set; }

        public Arqueiro()
        {
            Arco = "Arco Longo";
            Flechas = 5;
            Dano = 25;
        }

        public void Atacar()
        {
            if (Flechas > 0)
            {
                Flechas--;

                Console.WriteLine("");
                Console.WriteLine($"{Nome} atirou uma flecha com o {Arco}!");
                Console.WriteLine($"Dano causado: {Dano}");
                Console.WriteLine($"Flechas restantes: {Flechas}");
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("Sem flechas!");
            }
        }

        public override void MostrarStatus()
        {
            base.MostrarStatus();

            Console.WriteLine($"Arco: {Arco}");
            Console.WriteLine($"Flechas: {Flechas}");
        }
    }
}
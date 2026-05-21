using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes.models
{
   public class Mago : Personagem
    {
        public int Mana { get; set; }

        public Mago()
        {
            Mana = 100;
            Dano = 45;
        }

        public void Atacar()
        {
            if (Mana >= 20)
            {
                Mana -= 20;

                Console.WriteLine("");
                Console.WriteLine($"{Nome} lançou magia!");
                Console.WriteLine($"Dano causado: {Dano}");
                Console.WriteLine($"Mana restante: {Mana}");
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("Mana insuficiente!");
            }
        }

        public override void MostrarStatus()
        {
            base.MostrarStatus();

            Console.WriteLine($"Mana: {Mana}");
        }
    }
}
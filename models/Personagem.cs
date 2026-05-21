using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_20._05_Classes
{
   public class Personagem
    {
        public string Nome { get; set; }

        private int vida;

        public int Vida
        {
            get { return vida; }

            set
            {
                if (value < 0)
                {
                    vida = 0;
                }
                else if (value > 100)
                {
                    vida = 100;
                }
                else
                {
                    vida = value;
                }
            }
        }

        public int Dano { get; set; }

        public Personagem()
        {
            Nome = "";
            Vida = 100;
            Dano = 0;
        }

        public virtual void Atacar()
        {
            Console.WriteLine($"{Nome} atacou causando {Dano} de dano!");
        }

        public virtual void MostrarStatus()
        {
            Console.WriteLine("");
            Console.WriteLine("//// PERSONAGEM ////");

            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Vida: {Vida}");
            Console.WriteLine($"Dano: {Dano}");
        }
    }
}
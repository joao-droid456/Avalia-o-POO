using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models4
{
    public class Arqueiro : Personagens
    {
        public void Atacar() {
            Ataque = 20;
            int quantidadeflexa = 100;

            Vida = 50;

            Console.WriteLine($"{Nome} tem {quantidadeflexa} de flechas sobrando, Ataca o Dragão, dando {Ataque} de Dano!");
            quantidadeflexa--;
            Console.WriteLine($"{Nome} tem {quantidadeflexa} de flechas restando!");
        }
    }
}
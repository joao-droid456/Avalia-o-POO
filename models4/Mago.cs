using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models4
{
    public class Mago : Personagens
    {
        public void Heal() {
            Vida = 90;
            Ataque = 1;
            int Mana = 30;
            Ataque += Mana;

            int cura = 30;

            int resultado = Math.Clamp(Vida - cura, 100, int.MaxValue);

            Console.WriteLine($"{Nome} usa um feitiço de cura! Seu HP é {Vida} e a cura restaura {cura} pontos! Mago fica com {resultado} de HP");
        }
    }
}
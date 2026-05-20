using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models
{
    public class Pessoas
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }

        public virtual void Apresentar() {
            Console.WriteLine($"Olá, me chamo {Nome}, tenho {Idade} anos");
        }
    }
}
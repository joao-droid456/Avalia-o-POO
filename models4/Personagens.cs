using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models4
{
    public class Personagens
    {
        public string Nome { get; set; } = string.Empty;
        protected int Vida { get; set; }
        protected double Ataque { get; set; }
    }
}
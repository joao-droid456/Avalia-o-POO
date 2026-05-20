using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models
{
    public class Aluno : Pessoas
    {
        public double NotaFinal { get; set; }

        public override void Apresentar() {
            Console.WriteLine($"Me chamo {Nome}, tenho {Idade} anos e sou um aluno de nota {NotaFinal}");
        }
    }
}
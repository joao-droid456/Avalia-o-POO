using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models
{
    public class Diretor : Professor
    {
         public override void Apresentar() {
            Console.WriteLine($"Me chamo {Nome}, tenho {Idade} anos e sou um diretor, meu salário é de {Salario}");
        }
    }
}
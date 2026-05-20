using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models2
{
    public class Funcionarios
    {
     public string Nome { get; set; } = string.Empty;  
     public double Salario { get; set; }

     public virtual void Bonus() {
        double bonus = 0.02;
        double add = Salario * bonus;
        double total = Salario + add;

        Console.WriteLine($"Olá, me chamo {Nome}, recebo {Salario} e ganhei um bonus de {add}, no total meu salário ficou {total}");
     }  
        }
    }
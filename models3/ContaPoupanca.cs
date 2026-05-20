using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models3
{
    public class ContaPoupanca : Contas
    {
         public virtual void Depositar(decimal valor) {
            Saldo = 1500;
            Saldo += valor;

            decimal rendimento = Saldo * 0.10m;
            decimal total = Saldo + rendimento;

            Console.WriteLine($"Seu Saldo: {total}, Valor Adicionado: {valor}, Seu rendimento este mes foi de: {rendimento}");
        }

         public override void Sacar(decimal valor) {
            Saldo = 1500;
            Saldo -= valor;

            Console.WriteLine($"Seu Saldo: {Saldo}, Valor retirado: {valor}");
    }
}
}
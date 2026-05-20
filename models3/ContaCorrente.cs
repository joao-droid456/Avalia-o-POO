using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models3
{
    public class ContaCorrente : Contas
    {
        public override void Sacar(decimal valor) {
            Saldo = 1500;
            Saldo -= valor;

            decimal taxa = Saldo * 0.02m;
            decimal total = Saldo - taxa;

            Console.WriteLine($"Seu Saldo: {total}, Valor retirado: {valor}, Taxa Cobrada: {taxa}");
        }
         public override void Depositar(decimal valor) {
            Saldo = 1500;
            Saldo += valor;

            Console.WriteLine($"Seu Saldo: {Saldo}, Valor Adicionado: {valor}");
        }
        }
    }

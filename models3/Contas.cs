using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models3
{
    public class Contas
    {
        public int Numero { get; set; }
        public string Titular { get; set; } = string.Empty;
        protected decimal Saldo  { get; set; }

        public virtual void Depositar(decimal valor) {
            Saldo = 1500;
            Saldo += valor;

            Console.WriteLine($"Seu Saldo: {Saldo}, Valor Adicionado: {valor}");
        }
        public virtual void Sacar(decimal valor) {
            Saldo = 1500;
            Saldo -= valor;

            Console.WriteLine($"Seu Saldo: {Saldo}, Valor retirado: {valor}");
        }
    }
}
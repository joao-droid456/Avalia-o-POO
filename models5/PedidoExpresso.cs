using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_poo_20_5.models5
{
    public class PedidoExpresso : Pedido
    {
        public void CalcularEntrega() {
            int entrega = 25;

            Console.WriteLine($"O Total de sua entrega ficou: {ValorTotal + entrega}");
        }
    }
}
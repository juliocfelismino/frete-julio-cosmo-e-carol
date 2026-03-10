using System;
using System.Collections.Generic;
using System.Text;

    class Program
    {
        static void Main(string[] args)
        {
            entrega.expresso entrega = new entrega.expresso(
                "Carlos",
                DateTime.Now,
                500,
                20
            );
            Console.WriteLine("Codigo: " + entrega.GerarCodigo());
            Console.WriteLine("Preço: " + entrega.CalcularPreco());
        }
    }



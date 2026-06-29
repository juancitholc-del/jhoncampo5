using System;
using System.Collections.Generic;
using System.Text;

namespace taxi
{
    internal class Boleto
    {
        public static void MostrarBoleta(string cliente, double km, double tarifa, double total)
        {
            Console.WriteLine("\n===== RESUMEN DEL VIAJE =====");
            Console.WriteLine("Cliente           : " + cliente);
            Console.WriteLine("Kilómetros        : " + km);
            Console.WriteLine("Tarifa por Km     : S/ " + tarifa);
            Console.WriteLine("Total a pagar     : S/ " + total);
        }

    }
}

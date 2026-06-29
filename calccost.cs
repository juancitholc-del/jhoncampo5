using System;
using System.Collections.Generic;
using System.Text;

namespace taxi
{
    internal class calccost
    {
        public static double CalcularCosto(double km, double tarifa)
        {
            return km * tarifa;
        }

       
        public static void AplicarDescuento(ref double total)
        {
            
            if (total > 100)
            {
                total = total - (total * 0.15);
            }
        }
    }
}

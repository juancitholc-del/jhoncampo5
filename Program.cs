

using taxi;

class Program
{
    static void Main(string[] args)
    {
        
        string cliente;
        double kilometros;
        double tarifaKm;
        double total;

        cabe.Cabecera();

        Console.Write("Ingrese el nombre del cliente: ");
        cliente = Console.ReadLine();

        Console.Write("Ingrese los kilómetros recorridos: ");
        kilometros = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la tarifa por kilómetro: S/ ");
        tarifaKm = Convert.ToDouble(Console.ReadLine());

        
        total =calccost. CalcularCosto(kilometros, tarifaKm);

        
        calccost.AplicarDescuento(ref total);

        
        Boleto.MostrarBoleta(cliente, kilometros, tarifaKm, total);

        Console.ReadKey();
    }
}


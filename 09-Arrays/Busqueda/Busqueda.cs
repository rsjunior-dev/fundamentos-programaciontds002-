using System;

class Program
{
    static void Main()
    {
        string[] nombres =
        {
            "Junior",
            "Raul",
            "Wilcely",
            "Hillary",
            "Ramon",
            "Duran",
            "Carlos",
            "Sofía"
        };

        Console.Write("Ingrese el nombre que desea buscar: ");
        string nombreBuscado = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < nombres.Length; i++)
        {
            if (nombres[i].ToLower() == nombreBuscado.ToLower())
            {
                Console.WriteLine($"{nombreBuscado} está en la posición {i}");
                encontrado = true;
                break;
            }
        }

        if (encontrado == false)
        {
            Console.WriteLine("El nombre no existe en el arreglo.");
        }
    }
}
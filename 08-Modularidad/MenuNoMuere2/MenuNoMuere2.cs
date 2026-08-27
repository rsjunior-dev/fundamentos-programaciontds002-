using System;

class Program
{
    static void SumarDosNumeros()
    {
        Console.Write("Ingrese el primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        int suma = num1 + num2;

        Console.WriteLine($"La suma es: {suma}");
    }


    static void VerificarPrimo()
    {
        Console.Write("Ingrese un número: ");
        int numero = int.Parse(Console.ReadLine());

        bool esPrimo = true;

        if (numero < 2)
        {
            esPrimo = false;
        }
        else
        {
            for (int i = 2; i < numero; i++)
            {
                if (numero % i == 0)
                {
                    esPrimo = false;
                    break;
                }
            }
        }

        if (esPrimo)
        {
            Console.WriteLine($"{numero} es un número primo.");
        }
        else
        {
            Console.WriteLine($"{numero} no es un número primo.");
        }
    }


    static void MostrarMenu()
    {
        Console.WriteLine("================================");
        Console.WriteLine("          MENÚ PRINCIPAL");
        Console.WriteLine("================================");
        Console.WriteLine("1. Sumar dos números");
        Console.WriteLine("2. Ver si un número es primo");
        Console.WriteLine("3. Salir");
        Console.WriteLine("================================");
    }


    static void Main()
    {
        int opcion;

        do
        {
            MostrarMenu();

            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    SumarDosNumeros();
                    break;

                case 2:
                    VerificarPrimo();
                    break;

                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine();

        } while (opcion != 3);
    }
}

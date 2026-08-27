using System;

namespace BibliotecaMate;

class Program
{
    // Factorial
    static int Factorial(int numero)
    {
        int resultado = 1;

        for (int i = 1; i <= numero; i++)
        {
            resultado = resultado * i;
        }

        return resultado;
    }


    // saber si un número es primo
    static bool EsPrimo(int numero)
    {
        if (numero < 2)
        {
            return false;
        }

        for (int i = 2; i < numero; i++)
        {
            if (numero % i == 0)
            {
                return false;
            }
        }

        return true;
    }


    // Máximo Común Divisor
    static int Mcd(int num1, int num2)
    {
        while (num2 != 0)
        {
            int residuo = num1 % num2;
            num1 = num2;
            num2 = residuo;
        }

        return num1;
    }


    // Potencia sin usar Math.Pow
    static double Potencia(double numero, int exponente)
    {
        double resultado = 1;

        for (int i = 1; i <= exponente; i++)
        {
            resultado = resultado * numero;
        }

        return resultado;
    }


    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("================================");
            Console.WriteLine("     BIBLIOTECA MATEMÁTICA");
            Console.WriteLine("================================");
            Console.WriteLine("1. Calcular factorial");
            Console.WriteLine("2. Verificar si es primo");
            Console.WriteLine("3. Calcular MCD");
            Console.WriteLine("4. Calcular potencia");
            Console.WriteLine("5. Salir");
            Console.WriteLine("================================");

            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un número: ");
                    int numeroFactorial = int.Parse(Console.ReadLine());

                    int factorial = Factorial(numeroFactorial);

                    Console.WriteLine($"El factorial de {numeroFactorial} es: {factorial}");
                    break;


                case 2:
                    Console.Write("Ingrese un número: ");
                    int numeroPrimo = int.Parse(Console.ReadLine());

                    bool primo = EsPrimo(numeroPrimo);

                    if (primo)
                    {
                        Console.WriteLine($"{numeroPrimo} es un número primo.");
                    }
                    else
                    {
                        Console.WriteLine($"{numeroPrimo} no es primo.");
                    }

                    break;


                case 3:
                    Console.Write("Ingrese el primer número: ");
                    int num1 = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese el segundo número: ");
                    int num2 = int.Parse(Console.ReadLine());

                    int resultadoMcd = Mcd(num1, num2);

                    Console.WriteLine($"El MCD de {num1} y {num2} es: {resultadoMcd}");
                    break;


                case 4:
                    Console.Write("Ingrese la base: ");
                    double baseNumero = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese el exponente: ");
                    int exponente = int.Parse(Console.ReadLine());

                    double resultadoPotencia = Potencia(baseNumero, exponente);

                    Console.WriteLine($"{baseNumero} elevado a {exponente} es: {resultadoPotencia}");
                    break;


                case 5:
                    Console.WriteLine("Saliendo de la biblioteca...");
                    break;


                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine();

        } while (opcion != 5);
    }
}
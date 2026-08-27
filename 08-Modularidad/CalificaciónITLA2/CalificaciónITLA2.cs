namespace CalificaciónITLA2;

using System;

class Program
{
    static int LeerEntero(string mensaje)
    {
        int numero;
        bool esValido;

        do
        {
            Console.Write(mensaje);
            esValido = int.TryParse(Console.ReadLine(), out numero);

            if (!esValido)
            {
                Console.WriteLine("Error. Debe ingresar un número entero válido.");
            }

        } while (!esValido);

        return numero;
    }


    static void MostrarMenu()
    {
        Console.WriteLine("================================");
        Console.WriteLine("     SISTEMA DE REGISTRO");
        Console.WriteLine("================================");
        Console.WriteLine("1. Registrar nota");
        Console.WriteLine("2. Ver última nota");
        Console.WriteLine("3. Verificar si aprobó");
        Console.WriteLine("4. Salir");
        Console.WriteLine("================================");
    }


    static int RegistrarNota()
    {
        int nota;

        do
        {
            nota = LeerEntero("Ingrese la nota (0-100): ");

            if (nota < 0 || nota > 100)
            {
                Console.WriteLine("Error: la nota debe estar entre 0 y 100.");
            }

        } while (nota < 0 || nota > 100);

        Console.WriteLine("Nota registrada correctamente.");
        return nota;
    }


    static void VerNota(int nota)
    {
        if (nota == -1)
        {
            Console.WriteLine("Todavía no hay ninguna nota registrada.");
        }
        else
        {
            Console.WriteLine($"La última nota registrada es: {nota}");
        }
    }


    static void VerificarAprobacion(int nota)
    {
        if (nota == -1)
        {
            Console.WriteLine("Primero debe registrar una nota.");
        }
        else if (nota >= 70)
        {
            Console.WriteLine($"Con {nota} puntos, el estudiante APROBÓ.");
        }
        else
        {
            Console.WriteLine($"Con {nota} puntos, el estudiante NO APROBÓ.");
        }
    }


    static void Main()
    {
        int opcion;
        int nota = -1;

        do
        {
            MostrarMenu();
            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    nota = RegistrarNota();
                    break;

                case 2:
                    VerNota(nota);
                    break;

                case 3:
                    VerificarAprobacion(nota);
                    break;

                case 4:
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine();

        } while (opcion != 4);
    }



}

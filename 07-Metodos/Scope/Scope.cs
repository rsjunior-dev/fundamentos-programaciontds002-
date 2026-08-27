namespace Scope;

class Program
{
    static void Main(string[] args)
    {
        using System;

class Program
{
    static void CrearVariable()
    {
        // Esta variable es local al método CrearVariable().
        // por lo q solo existe dentro de este método y sólo puede utlizarse dentro del mismo.

        string mensaje = "Hola, esta variable está dentro de CrearVariable";

        Console.WriteLine(mensaje);
    }

    static void Main()
    {
        CrearVariable();

        // La siguiente línea daría error si le quitamos los comentarios:
        // Console.WriteLine(mensaje);

        // ¿Por qué da error?
        //---------------------------------------------------------------
        
        // Porque la variable "mensaje" fue declarada dentro del método
        // CrearVariable(), por lo tanto su alcance (scope) termina
        // cuando estamos fuera de ese método.

        Console.WriteLine("Main no puede acceder directamente a la variable 'mensaje'.");
    }
}
    }
}

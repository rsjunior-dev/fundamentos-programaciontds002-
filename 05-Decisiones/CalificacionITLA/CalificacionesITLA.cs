namespace CalificacionITLA;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== CALIFICACIÓN ITLA ===");

        Console.Write("Ingrese la nota del estudiante (0-100): ");
        double nota = double.Parse(Console.ReadLine());

        if (nota < 0 || nota > 100)
        {
            Console.WriteLine("Error: La nota debe estar entre 0 y 100.");
        }
        else
        {
           string letra;
           string estado;

  
    if (nota >= 90)
    {
        letra = "A";
    }
    else if (nota >= 80)
    {
        letra = "B";
    }
    else if (nota >= 70)
    {
        letra = "C";
    }
    else
    {
        letra = "F";
    }



    if (nota >= 70)
    {
        estado = "APROBADO";
    }
    else
    {
        estado = "NO APROBADO";
    }



    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine($"Nota: {nota:F2}");
    Console.WriteLine($"Calificación: {letra}");
    Console.WriteLine($"Estado: {estado}");
    Console.WriteLine("================================");
}
    }
}

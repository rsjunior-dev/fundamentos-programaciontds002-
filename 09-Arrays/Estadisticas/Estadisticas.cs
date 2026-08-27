using System;

class Program
{
    static void Main()
    {
        double[] notas = new double[10];

        double suma = 0;
        double mayor;
        double menor;

      
        for (int i = 0; i < notas.Length; i++)
        {
            Console.Write($"Ingrese la nota #{i + 1}: ");
            notas[i] = double.Parse(Console.ReadLine());

            suma += notas[i];
        }

  
        double promedio = suma / notas.Length;

       
        mayor = notas[0];
        menor = notas[0];

   
        for (int i = 1; i < notas.Length; i++)
        {
            if (notas[i] > mayor)
            {
                mayor = notas[i];
            }

            if (notas[i] < menor)
            {
                menor = notas[i];
            }
        }


        int encimaDelPromedio = 0;

        for (int i = 0; i < notas.Length; i++)
        {
            if (notas[i] > promedio)
            {
                encimaDelPromedio++;
            }
        }

        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("         ESTADÍSTICAS");
        Console.WriteLine("================================");
        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Nota mayor: {mayor:F2}");
        Console.WriteLine($"Nota menor: {menor:F2}");
        Console.WriteLine($"Notas por encima del promedio: {encimaDelPromedio}");
        Console.WriteLine("================================");
    }



    
}

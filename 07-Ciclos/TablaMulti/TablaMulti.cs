namespace TablaMulti;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($@"
        ======================================
        ------- TABLA DE MULTIPLICACIÓN ------
        ======================================
        
        INGRESE EL NÚMERO A MULTIPLICAR: ");
        int num_multiplo = int.Parse(Console.ReadLine());

        Console.WriteLine($"=========================");
        for(int i = 1; i <= 12; i++)
        {
            
            int resultado = num_multiplo * i;

            Console.WriteLine($"{num_multiplo} x {i} = {resultado}");
        }

        Console.WriteLine($"=========================");
    }
}

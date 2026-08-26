namespace FichaDatos;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Escriba su nommbre");
        string nombreEstudiante = Console.ReadLine();

        Console.WriteLine("Escriba su edad");
        int Edad = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese su estatura");
        double estatura = double.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese la inicial de su apellido");
        char inicial_ap = char.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese su peso");
        float peso_est = float.Parse(Console.ReadLine());

        Console.WriteLine("¿Es estudiante activo? (true/false): ");
        bool estado_est = bool.Parse(Console.ReadLine());

        

        Console.WriteLine($@"
        ======================================
        Nombre: {nombreEstudiante}
        Edad: {Edad}
        Estatura: {estatura}
        Inicial de apellido: {inicial_ap}
        Peso: {peso_est}
        Estado Académico: {estado_est}
        ======================================");
    }
}

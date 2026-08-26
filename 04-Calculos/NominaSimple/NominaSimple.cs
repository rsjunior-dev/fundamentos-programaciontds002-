namespace NominaSimple;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========== NÓMINA SIMPLE ==========");

        Console.Write("Ingrese las horas trabajadas: ");
        double horasTrabajadas = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la tarifa por hora: ");
        double tarifaPorHora = double.Parse(Console.ReadLine());


        double salarioBruto = horasTrabajadas * tarifaPorHora;
        double descuentoAFP = salarioBruto * 0.0287;
        double descuentoSFS = salarioBruto * 0.0304;
        double salarioNeto = salarioBruto - descuentoAFP - descuentoSFS;


        Console.WriteLine();
        Console.WriteLine("====================================");
        Console.WriteLine("            NÓMINA SIMPLE");
        Console.WriteLine("====================================");

        Console.WriteLine($"Horas trabajadas: {horasTrabajadas}");
        Console.WriteLine($"Tarifa por hora: {tarifaPorHora:C}");
        Console.WriteLine("------------------------------------");
        Console.WriteLine($"Salario bruto: {salarioBruto:C}");
        Console.WriteLine($"Descuento AFP (2.87%): {descuentoAFP:C}");
        Console.WriteLine($"Descuento SFS (3.04%): {descuentoSFS:C}");
        Console.WriteLine("------------------------------------");
        Console.WriteLine($"SALARIO NETO: {salarioNeto:C}");
        Console.WriteLine("====================================");
    }
}

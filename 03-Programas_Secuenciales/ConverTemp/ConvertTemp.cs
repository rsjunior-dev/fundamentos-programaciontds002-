namespace ConverTemp;

class Program
{
    static void Main(string[] args)
    {
       Console.WriteLine("=== CONVERSOR DE TEMPERATURA ===");
       
       Console.Write("Introduzca los grados Celsius: ");
       double celsius = double.Parse(Console.ReadLine());
       
       double fahrenheit = (celsius * 9 / 5) + 32;
       double kelvin = celsius + 273.15;

       

       Console.WriteLine($@"
--------------------------------
Temperatura en Celsius: {celsius:F2} °C
Temperatura en Fahrenheit: {fahrenheit:F2} °F
Temperatura en Kelvin: {kelvin:F2} K
--------------------------------");
    }
}

namespace MenuCafe;

class Program
{
    static void Main(string[] args)
    {



Console.WriteLine("================================");
Console.WriteLine("       MENÚ DE CAFETERÍA");
Console.WriteLine("================================");
Console.WriteLine("1. Café              RD$100");
Console.WriteLine("2. Té                RD$80");
Console.WriteLine("3. Jugo              RD$120");
Console.WriteLine("4. Sándwich          RD$200");
Console.WriteLine("5. Pastelito         RD$75");
Console.WriteLine("================================");

Console.Write("Seleccione una opción (1-5): ");
int opcion = int.Parse(Console.ReadLine());

double precio = 0;
string producto = "";

switch (opcion)
{
    case 1:
        producto = "Café";
        precio = 100;
        break;

    case 2:
        producto = "Té";
        precio = 80;
        break;

    case 3:
        producto = "Jugo";
        precio = 120;
        break;

    case 4:
        producto = "Sándwich";
        precio = 200;
        break;

    case 5:
        producto = "Pastelito";
        precio = 75;
        break;

    default:
        Console.WriteLine("Error: opción inválida.");
        return;
}

Console.Write($"¿Cuántos {producto} desea?: ");
int cantidad = int.Parse(Console.ReadLine());

double total = precio * cantidad;

Console.WriteLine();
Console.WriteLine("================================");
Console.WriteLine("         RESUMEN DE COMPRA");
Console.WriteLine("================================");
Console.WriteLine($"Producto: {producto}");
Console.WriteLine($"Precio unitario: {precio:C}");
Console.WriteLine($"Cantidad: {cantidad}");
Console.WriteLine($"TOTAL: {total:C}");
Console.WriteLine("================================");
}

}

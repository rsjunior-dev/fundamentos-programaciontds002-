namespace FacturaColmado;

using System;

class Program
{

    static void Main()
    {
        string producto1 = "Arroz";
        double prod1 = 100.00;

        string producto2 = "Cartón de Leche";
        double prod2 = 250.00;

        string producto3 = "Galón de aceite";
        double prod3 = 300.00;
  
        
        Console.WriteLine("Ingrese su nombre: ");
        string nombre_cliente = Console.ReadLine();

        Console.WriteLine($@"

        =====================================
        Productos en venta: 
        -------------------------------------
        Arroz (por libra) = 100.00
        Cartón de Leche = 250.00
        Galón de aceite = 300.00
        -------------------------------------
        =====================================");

       Console.Write("¿Desea comprar Arroz? (si/no): ");
string respuesta1 = Console.ReadLine().Trim().ToLower();

int cantProducto1 = 0;

if (respuesta1 == "si")
{
    Console.Write("¿Cuántas libras de Arroz desea?: ");
    cantProducto1 = int.Parse(Console.ReadLine());
}


Console.Write("¿Desea comprar Cartón de Leche? (si/no): ");
string respuesta2 = Console.ReadLine().Trim().ToLower();

int cantProducto2 = 0;

if (respuesta2 == "si")
{
    Console.Write("¿Cuántos Cartones de Leche desea?: ");
    cantProducto2 = int.Parse(Console.ReadLine());
}


Console.Write("¿Desea comprar Galón de aceite? (si/no): ");
string respuesta3 = Console.ReadLine().Trim().ToLower();

int cantProducto3 = 0;

if (respuesta3 == "si")
{
    Console.Write("¿Cuántos Galones de aceite desea?: ");
    cantProducto3 = int.Parse(Console.ReadLine());
}

        double subtotalP1 = (prod1 * cantProducto1);
        double subtotalP2 = (prod2 * cantProducto2);
        double subtotalP3 = (prod3 * cantProducto3);

        double subtotal = (subtotalP1 + subtotalP2 + subtotalP3);
        double ITBIS = subtotal * 0.18;
        double total = ITBIS + subtotal;

        Console.WriteLine("==================================================");
        Console.WriteLine("                 FACTURA DE COLMADO");
        Console.WriteLine("==================================================");
        Console.WriteLine($"Cliente: {nombre_cliente}");
        Console.WriteLine();

        Console.WriteLine($"{"PRODUCTO",-20} {"CANTIDAD",10} {"SUBTOTAL",15}");
        Console.WriteLine("--------------------------------------------------");

        Console.WriteLine($"{producto1,-20} {cantProducto1,10} {subtotalP1,15:C}");
        Console.WriteLine($"{producto2,-20} {cantProducto2,10} {subtotalP2,15:C}");
        Console.WriteLine($"{producto3,-20} {cantProducto3,10} {subtotalP3,15:C}");

        Console.WriteLine("--------------------------------------------------");

        Console.WriteLine($"{"Subtotal:",-35} {subtotal,15:C}");
        Console.WriteLine($"{"ITBIS (18%):",-35} {ITBIS,15:C}");
        Console.WriteLine($"{"TOTAL:",-35} {total,15:C}");

        Console.WriteLine("==================================================");
        
    }
}
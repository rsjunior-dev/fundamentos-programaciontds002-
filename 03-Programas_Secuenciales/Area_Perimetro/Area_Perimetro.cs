namespace Area_Perimetro;

class Program
{
    static void Main(string[] args)
    {
        
 Console.WriteLine("=== ÁREA Y PERÍMETRO ===");

// DATOS DEL CIRCULO
Console.Write("Introduzca el radio del círculo: ");
double radio = double.Parse(Console.ReadLine());


double areaCirculo = Math.PI * Math.Pow(radio, 2);
double perimetroCirculo = 2 * Math.PI * radio;


// DATOS DEL RECTANGULO
Console.Write("\nIntroduzca la base del rectángulo: ");
double baseRectangulo = double.Parse(Console.ReadLine());

Console.Write("Introduzca la altura del rectángulo: ");
double alturaRectangulo = double.Parse(Console.ReadLine());


double areaRectangulo = baseRectangulo * alturaRectangulo;
double perimetroRectangulo = 2 * (baseRectangulo + alturaRectangulo);



Console.WriteLine($@"
--------------------------------
           CÍRCULO
--------------------------------
Área: {areaCirculo:F2}
Perímetro: {perimetroCirculo:F2}

--------------------------------
          RECTÁNGULO
--------------------------------
Área: {areaRectangulo:F2}
Perímetro: {perimetroRectangulo:F2}
--------------------------------");
    }
}

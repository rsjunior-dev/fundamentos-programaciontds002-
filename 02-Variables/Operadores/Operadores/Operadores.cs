namespace Operadores;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Introduzca el primer número ===");
        int num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("=== Introduzca el segundo número ===");
        int num2 = int.Parse(Console.ReadLine());

        int suma = num1 + num2;
        int mult = num1 * num2;
        int resta = num1 - num2;
        int divi = num1 / num2;
        double diviReal = (double)num1 / num2;
        int modulo = num1 % num2;


        // Comparaciones relacionales
        bool mayor = num1 > num2;
        bool igual = num1 == num2;
        bool diferente = num1 != num2;

        // Operaciones lógicas
        bool ambosPositivos = num1 > 0 && num2 > 0;
        bool unoPositivo = num1 > 0 || num2 > 0;


Console.WriteLine($@"
--------------------------------
 OPERADORES ARITMÉTICOS
--------------------------------
La suma es: {suma}
La resta es: {resta}
La multiplicación es: {mult}
La división entera es: {divi}
La división real es: {diviReal}
El módulo es: {modulo}

--------------------------------
 OPERADORES RELACIONALES
--------------------------------
¿{num1} > {num2}? {mayor}
¿{num1} == {num2}? {igual}
¿{num1} != {num2}? {diferente}

--------------------------------
 OPERADORES LÓGICOS
--------------------------------
¿Ambos números son positivos? {ambosPositivos}
¿Al menos uno es positivo? {unoPositivo}
--------------------------------");


    }
}

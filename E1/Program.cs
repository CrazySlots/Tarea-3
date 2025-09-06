// See https://aka.ms/new-console-template for more information

using System.Globalization;
using System.Reflection.Metadata.Ecma335;

Programa programa = new Programa();
programa.contarNumeros();

class Programa
{
    int impar = 0;
    int par = 0;
    public void contarNumeros()
    {
        int num = 0;
        while (num != -1)
        {
            Console.WriteLine(" Ingresa un numero a evaluar");
            Console.WriteLine(" Para salir ingresa -1");
            num = int.Parse(Console.ReadLine() ?? throw new ArgumentException());
            parImpar(num);
        }

        Console.WriteLine($" La cantidad de numero par es: {par}, la cantidad de numeros impar es {impar}");


    }
    public void parImpar(int n)
    {
        if (n == -1) return;
        if (n % 2 == 0)
        {
            par++;
        }
        else
        {
            impar++;
        }
    }
}
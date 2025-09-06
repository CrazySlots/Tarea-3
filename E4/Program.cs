// See https://aka.ms/new-console-template for more information
Console.WriteLine(" Ingresa un numero para conocer su tabla de multiplicar");
int num = 0;
num = int.Parse(Console.ReadLine() ?? throw new ArgumentException());

Console.WriteLine("--------------------------");
Console.WriteLine($" Es la tabla de {num}");
for (int i = 1; i < 11; i++)
{
      Console.WriteLine($" {i}* {num} = {num*i}");

}

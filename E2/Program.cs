// See https://aka.ms/new-console-template for more information
Console.WriteLine(" Ingrese un numero");
string numero = Console.ReadLine() ?? throw new ArgumentException();
char[] digitos = numero.ToCharArray();
numero = "";

for (int i = digitos.Length - 1; i >= 0; i--)
{
    numero = numero + digitos[i];
}

Console.WriteLine($" El numero al reves es: {numero} ");


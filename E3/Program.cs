// See https://aka.ms/new-console-template for more information
using System.Text.RegularExpressions;

Console.WriteLine("Ingresa una cadena de texto");
string texto = Console.ReadLine() ?? throw new ArgumentException();
char[] caracteres = texto.ToCharArray();
int contador = 0;
Regex regexVocal = new Regex("[aeiouAEIOU]");

for (int i = 0; i < caracteres.Length; i++)
{
    if (regexVocal.IsMatch(caracteres[i].ToString()))
    {
        contador++;
    }
}
Console.WriteLine($" La cantidad de vocales en el texto es: {contador} ");


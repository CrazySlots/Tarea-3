// See https://aka.ms/new-console-template for more information
Console.WriteLine(" Promedio de cursos ");

int contadorNotas = 0;
double promedio = 0;
double nota = 0;


while (nota != -1)
{
    Console.WriteLine("Ingresa una nota: ");
    nota = double.Parse(Console.ReadLine() ?? throw new ArgumentException());
    if (nota == -1)
    {
        break;
    }
    else
    {
        contadorNotas++;
        promedio = promedio + nota;
    }
}

Console.WriteLine($" El promedio de las notas es: {promedio / contadorNotas} ");


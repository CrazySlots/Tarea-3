// See https://aka.ms/new-console-template for more information
Console.WriteLine("Ingresa el numero de la serie Fibonacci que deseas ver: ");
int n = int.Parse(Console.ReadLine() ?? throw new ArgumentException());
Console.WriteLine($" El numero {n} de la serie Fibonacci es: {fibonacci(0, 1, n)} ");

int fibonacci(int n1, int n2, int n)
{
    if (n == 0)
    {
        return n1;
    }
    return fibonacci(n2, n1 + n2, n - 1);
}

// See https://aka.ms/new-console-template for more information
int opcion = 0;
while (opcion != 3)
{
    Console.WriteLine(" 1. Saludar");
    Console.WriteLine(" 2. Mostrar fecha y hora");
    Console.WriteLine(" 3. Salir");

    opcion = int.Parse(Console.ReadLine() ?? throw new ArgumentException());
    switch (opcion)
    {
        case 1:
            Console.WriteLine(" Hola, ¿como estas? ");
            break;
        case 2:
            Console.WriteLine($" La fecha y hora actual es: {DateTime.Now} ");
            break;
        case 3:
            Console.WriteLine(" Saliendo... ");
            break;
        default:
            break;
    }
    
}

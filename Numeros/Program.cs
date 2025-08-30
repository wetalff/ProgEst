// See https://aka.ms/new-console-template for more information
int num, mayor, menor;
Console.WriteLine("Ingrese numeros para determinar el mayor y el menor, digite -99 para dejar de añadir numeros: ");
num = Convert.ToInt32(Console.ReadLine());

mayor = num;
menor = num;

while (num != -99)
{
    num = Convert.ToInt32(Console.ReadLine());


    if (num == -99)
    {
        break;
    }
    if (num > mayor)
        {
            mayor = num;
        }
    if (num < menor)
    {
        menor = num;
    }
    
}
Console.WriteLine($"El menor de los numeros que me diste es: {menor}");
Console.WriteLine($"El mayor de los numeros que me diste es: {mayor}");

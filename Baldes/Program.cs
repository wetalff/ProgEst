// See https://aka.ms/new-console-template for more information


int VolumenLecheVaca, Vacas, Baldes;

Console.WriteLine("A continuacion calculare la cantidad de baldes de leche producidos en un dia solo tienes que ingresar el promedio de litros de leche ordeñados por vaca y la cantidad de vacas ordeñadas");

Console.WriteLine("Ingrese el promedio de litros ordeñados por vaca: ");
VolumenLecheVaca = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingrese el total de vacas ordeñadas: ");
Vacas = Convert.ToInt32(Console.ReadLine());

{
    Baldes = (VolumenLecheVaca * Vacas) / 20;
}

Console.WriteLine($"El total de baldes de leche producidos teniendo en cuenta que un balde son 20 litros es de: {Baldes} baldes de leche");
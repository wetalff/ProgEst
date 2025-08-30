// See https://aka.ms/new-console-template for more information

int Distancia = 40, VelocidadProm;
float TiempoTotal;

Console.WriteLine("A continuacion te calculare el tiempo en horas que te tomara viajar de Managua a Granada solo dime la velocidad promedio en km/h del bus: ");

VelocidadProm = Convert.ToInt32(Console.ReadLine());

{
    TiempoTotal = Distancia / VelocidadProm;
}

Console.WriteLine($"El tiempo en horas que te tomara viajar considerando la velocidad promedio de {VelocidadProm} km/h es de {TiempoTotal} horas");
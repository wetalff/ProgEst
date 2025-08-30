// See https://aka.ms/new-console-template for more information


int VelocidadProm, tiempo, DistanciaTotal;

Console.WriteLine("A continuacion te calculare la distancia total del viaje, solo necesito que ingreses la velocidad promedio en km/h y el tiempo en horas");

Console.WriteLine("Ingrese la velocidad promedio en km/h: ");

VelocidadProm = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingrese el tiempo recorrido en horas: ");
tiempo = Convert.ToInt32(Console.ReadLine());

{
    DistanciaTotal = VelocidadProm * tiempo;
}


Console.WriteLine($"La distancia total recorrida considerando la velocidad promedio {VelocidadProm} km/h y el tiempo {tiempo} horas  es de {DistanciaTotal} km");


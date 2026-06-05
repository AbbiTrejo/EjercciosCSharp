// Ejemplo en C# interpolación de cadenas (String)
string nombre = "Ana";
int edad = 25;
decimal saldo = 1234.56m;

string mensaje = $"Hola, {nombre}! Tienes {edad} años";
string info = $"Tu saldo actual es: ${saldo:N2}";
Console.WriteLine("Interpolación de cadenas (String)");
Console.WriteLine(mensaje);
Console.WriteLine(info);

// Ejemplo en C# Iterpolación entre datos (numérica)
// Se usa para estimar valores intermedios entree datos conocidos.
// Interpolación lineal simple.
double t1 = 10, v1 = 20; // tiempo 1, valor 1
double t2 = 12, v2 = 30; // tiempo 2, valor 2
double t = 11;           // tiempo interpolado
double v = v1 + (v2 - v1) * ((t - t1) / (t2 - t1));
Console.WriteLine("Interpolación entre datos (numérica)");
Console.WriteLine($"A las {t}:00 hay aproximadamente {v}°C");
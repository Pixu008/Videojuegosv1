Console.WriteLine("Hello, World!");
Console.Write("Hola mundo");// Soy un comentario
Console.Write("Hola mundo2");
/*
soy un bloque de comentario
*/
Console.WriteLine();
Console.WriteLine("Ingrese nombre: ");
string nombre = Console.ReadLine();
Console.WriteLine("Su nombre es: " + nombre);
int edad = 32, peso = 100;
float estatura = 1.67f;
double promedio = 1.67;
bool estarVivo = true;
char letra = 'c';
Console.WriteLine("Ingrese edad: ");
edad = int.Parse(Console.ReadLine());
Console.WriteLine("El proximo año tendrás " + (edad + 1) + " años.");
int a = 23;
double b = a;
double aa = 2.3;
int bb = (int)aa;
string h = aa.ToString("f3");//Convertir a string
Console.WriteLine("h=" + h);
bool estarVivo = int.TryParse("30", out int zz);
Console.WriteLine(estarVivo);
Console.WriteLine("zz=" + (zz + 1));
//+, -, /, *, %
edad = edad + 1;
edad += 1;
edad++;
//>, <, >=, <=, !=, ==, &&, ||, !

if (edad >= 18 && peso < 100)
{
    Console.WriteLine("Puede jugar");
}
else if (estatura < 2)
{
    Console.WriteLine("Pedir autorización");
}
else
{
    Console.WriteLine("No cumple con los requisitos");
}

int op = 2;
switch (op)
{
    case 1:
        System.Console.WriteLine("Opción 1");
        System.Console.WriteLine("Felicidades");
        break;
    case 2:
        System.Console.WriteLine("Opción 2");
        System.Console.WriteLine("Felicidades");
        break;
    default:
        System.Console.WriteLine("Opción no válida");
        break;
    default:
        System.Console.WriteLine("No selecciona una opción válida");
        System.Console.WriteLine("Adios");
        break;
}

int rarezaItem = 2;
float velocidad = rarezaItem switch
{
    1 => 1.0f,
    2 => 2.5f,
    3 => 1.5f,
    _ => 0.0f
};

for (int i = 1; i <= 10; i+=2)
{
    Console.WriteLine(i);
}

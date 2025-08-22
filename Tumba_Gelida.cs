using System.Collections;
using System.Runtime.InteropServices;

Console.WriteLine("Snowgreate");
//aprendiendo estructura de datos
string[] dias_semana = { "lunes", "martes", "miercoles", "jueves" };
Console.WriteLine(dias_semana);
//recorrer toda la lista
for (int i = 0; i < dias_semana.Length; i++)
{
    Console.WriteLine($"el dia es: {i} - {dias_semana[i]}");
}
//recorriendo con  foreach
foreach (var x in dias_semana)
{
    Console.WriteLine($"desde foreach: {x} ");
}
//imprimiendo solo un dato
Console.WriteLine($"solo un dato: {dias_semana[3]} ");

//un array vacio
int[] vacio = { };

//usando metodos de array
decimal[] precios = { 2.5m, 3.3m, 4.0m, 4.6m };
// ordenar de forma ascendente
Array.Sort(precios);
Console.Write($"ordenado: {string.Join(", ", precios)} ");

//revertir el array
Array.Reverse(precios);
Console.Write($"revertido: {string.Join(", ", precios)} ");

// listo en c#
List<decimal> notas = new List<decimal>();
foreach (var item in notas)
{
    Console.Write($"mis notas: {item} ");
}
notas.Add(6.8m);
notas.Add(4.5m);
notas.Add(5.0m);

Console.Write($"\n mis notas: {string.Join(", ", notas)} \n" );
// promedio de notas
decimal promedio = notas.Average();
Console.WriteLine($"El promedio de notas es: {promedio} ");
//CRUD C=create R=Read U=Update D=Delete
//aprendiendo diccionarios

Dictionary<string, int> estudiante = new Dictionary<string, int>();
//agregando datos 
estudiante["Julia"] = 16;
estudiante["Lucia"] = 19;
estudiante["Carla"] = 22;
//recorrer todo el diccionario
foreach (var item in estudiante)
{
    Console.WriteLine($"estudiante: {item.Key} - {item.Value} ");
}
//
if (estudiante.ContainsKey("Juan"))

{
    Console.WriteLine("Si existe");
}
else
{
    Console.WriteLine("no esxiste");
}


estudiante.Remove("Julia");
foreach (var item in estudiante)
{
    Console.WriteLine($"estudiante: {item.Key} - {item.Value} ");
}

//actualizar datos
estudiante["Carla"] = 24;
foreach (var item in estudiante)
{
    Console.WriteLine($" estudiante: {item.Key} - {item.Value} año");
}

//crando un CRUD basico
 List<Dictionary<string, object>> productos = new List<Dictionary<string, object>>();
while (true)
{
    Console.WriteLine("   programa para productos");
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Obtener todos los datos");
    Console.WriteLine("3. Actualizar un dato");
    Console.WriteLine("4. Eliminar un dato");
    Console.WriteLine("5. Salir");
    string opcion = Console.ReadLine()!;
    if (opcion == "1")
    {
        Console.WriteLine("Bienvenido a agregar producto");
        Console.WriteLine("Agregar dato: ");
        string nombre = Console.ReadLine()!;
        Console.WriteLine("agregar precio");
        decimal precio = decimal.Parse(Console.ReadLine()!);
        Console.WriteLine("Agregar cantidad");
        int cantidad = int.Parse(Console.ReadLine()!);
        var producto = new Dictionary<string, object>();
        producto["nombre"] = nombre;
        producto["precio"] = precio;
        producto["cantidad"] = cantidad;
        productos.Add(producto);
        Console.WriteLine("MISSION COMPLETE!");
    }
    else if (opcion == "2")
    {
        Console.WriteLine("Bienvenido a obtener producto");
        foreach (var item in productos)
        {
            Console.WriteLine($"nombre: {item["nombre"]} - precio: {item["precio"]} - cantidad: {item["cantidad"]}");
        }
    }
    else if (opcion == "3")
    {
        Console.WriteLine("actualizar dato");
    }
    else if (opcion == "4")
    {
        Console.WriteLine("eliminando dato");
    }
    else if (opcion == "5")
    {
        Console.WriteLine("'then the world was covered in darkness...'");
        break;
    }
    else
    {
        Console.WriteLine("waiting to something to happen?");
    }

}
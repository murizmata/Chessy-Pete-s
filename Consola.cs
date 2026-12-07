using System;

namespace Chessy_Pete_s;

static class Consola
{
    static string LeerLinea(string mensaje)
    {
        Console.Write(mensaje);
        string? texto = Console.ReadLine();

        if (texto == null)
        {
            Environment.Exit(0);
        }

        return texto!;
    }

    internal static string LeerTextoObligatorio(string mensaje)
    {
        string texto;

        do
        {
            texto = LeerLinea(mensaje).Trim();
            if (texto == "")
            {
                Console.WriteLine("Este dato es obligatorio.");
            }
        }
        while (texto == "");

        return texto;
    }

    internal static int LeerEntero(string mensaje)
    {
        int numero;

        // TryParse escribe el valor en numero si reconoce un entero.
        while (!int.TryParse(LeerLinea(mensaje), out numero))
        {
            Console.WriteLine("Introduce un número entero.");
        }

        return numero;
    }

    internal static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;

        do
        {
            opcion = LeerEntero(mensaje);
            if (opcion < minimo || opcion > maximo)
            {
                Console.WriteLine($"Selecciona una opción entre {minimo} y {maximo}.");
            }
        }
        while (opcion < minimo || opcion > maximo);

        return opcion;
    }

    internal static decimal LeerImporte(string mensaje)
    {
        decimal importe;

        while (!decimal.TryParse(LeerLinea(mensaje), out importe))
        {
            Console.WriteLine("Introduce un importe numérico.");
        }

        return importe;
    }

    internal static string Euros(decimal importe)
    {
        return importe.ToString("F2") + " €";
    }
}

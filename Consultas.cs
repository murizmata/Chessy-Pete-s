using System;
using System.Collections;
using System.Collections.Generic;

namespace Chessy_Pete_s;

static class Consultas
{
    internal static decimal SumarImportes(List<decimal> importes)
    {
        decimal suma = 0m;

        foreach (decimal importe in importes)
        {
            suma += importe;
        }

        return suma;
    }

    internal static void MostrarCaja(List<string> clientes, List<decimal> importes)
    {
        Console.WriteLine();
        Console.WriteLine("--- CAJA DEL DÍA ---");

        if (importes.Count == 0)
        {
            Console.WriteLine("Todavía no se ha realizado ningún pedido.");
            return;
        }

        decimal recaudacion = SumarImportes(importes);
        int posicionMaximo = 0;

        // La comparación estricta conserva el primer pedido si hay empate.
        for (int i = 1; i < importes.Count; i++)
        {
            if (importes[i] > importes[posicionMaximo])
            {
                posicionMaximo = i;
            }
        }

        Console.WriteLine($"Pedidos realizados: {importes.Count}");
        Console.WriteLine($"Recaudación: {Consola.Euros(recaudacion)}");
        Console.WriteLine($"Importe medio: {Consola.Euros(recaudacion / importes.Count)}");
        Console.WriteLine($"Pedido más caro: {Consola.Euros(importes[posicionMaximo])}");
        Console.WriteLine($"Cliente del pedido más caro: {clientes[posicionMaximo]}");
    }

    internal static void MostrarHistorial(
        List<string> clientes, List<decimal> importes, Dictionary<int, string> tickets)
    {
        Console.WriteLine();
        Console.WriteLine("--- HISTORIAL DE PEDIDOS COBRADOS ---");

        if (importes.Count == 0)
        {
            Console.WriteLine("El historial está vacío.");
            return;
        }

        for (int i = 0; i < importes.Count; i++)
        {
            Console.WriteLine($"#{i + 1}  {clientes[i]}  {Consola.Euros(importes[i])}");
        }

        int numero;

        do
        {
            numero = Consola.LeerEntero("Número de ticket (0 para volver): ");

            if (tickets.ContainsKey(numero))
            {
                Console.WriteLine();
                Console.WriteLine(tickets[numero]);
            }
            else if (numero != 0)
            {
                Console.WriteLine("No hay ningún ticket con ese número.");
            }
        }
        while (numero != 0);
    }

    internal static void MostrarInforme(int[,] pedidos, string[] tamanos, string[] entregas)
    {
        Console.WriteLine();
        Console.WriteLine("--- PEDIDOS COBRADOS POR TAMAÑO Y ENTREGA ---");
        Console.Write($"{"Tamaño",-12}");

        foreach (string entrega in entregas)
        {
            Console.Write($"{entrega,22}");
        }

        Console.WriteLine($"{"Total",8}");

        int[] totalesPorEntrega = new int[pedidos.GetLength(1)];
        int total = 0;

        for (int fila = 0; fila < pedidos.GetLength(0); fila++)
        {
            Console.Write($"{tamanos[fila],-12}");
            int totalFila = 0;

            for (int columna = 0; columna < pedidos.GetLength(1); columna++)
            {
                int cantidad = pedidos[fila, columna];
                Console.Write($"{cantidad,22}");
                totalFila += cantidad;
                totalesPorEntrega[columna] += cantidad;
            }

            Console.WriteLine($"{totalFila,8}");
            total += totalFila;
        }

        Console.Write($"{"Total",-12}");
        foreach (int totalEntrega in totalesPorEntrega)
        {
            Console.Write($"{totalEntrega,22}");
        }

        Console.WriteLine($"{total,8}");
    }

    // Ampliación: ficha de consulta con datos de varios tipos en un ArrayList.
    internal static void MostrarFichaUltimoPedido(List<string> clientes, List<decimal> importes)
    {
        Console.WriteLine();
        Console.WriteLine("--- FICHA DEL ÚLTIMO PEDIDO ---");

        if (importes.Count == 0)
        {
            Console.WriteLine("Todavía no se ha realizado ningún pedido.");
            return;
        }

        int ultimo = importes.Count - 1;
        ArrayList ficha = new ArrayList();
        ficha.Add(ultimo + 1);          // int
        ficha.Add(clientes[ultimo]);   // string
        ficha.Add(importes[ultimo]);   // decimal

        Console.WriteLine($"Pedido número: {ficha[0]}");
        Console.WriteLine($"Cliente: {ficha[1]}");
        Console.WriteLine($"Total: {Consola.Euros(Convert.ToDecimal(ficha[2]))}");
    }
}

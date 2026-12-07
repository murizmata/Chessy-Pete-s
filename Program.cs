using System;
using System.Collections.Generic;

namespace Chessy_Pete_s;

class Program
{
    static void Main()
    {
        List<string> clientes = new List<string>();
        List<decimal> importes = new List<decimal>();
        Dictionary<int, string> tickets = new Dictionary<int, string>();
        int[,] pedidosPorTamanoYEntrega = new int[Pedidos.Tamanos.Length, Pedidos.Entregas.Length];
        int opcion;

        do
        {
            MostrarMenu();
            opcion = Consola.LeerOpcion("Selecciona una opción: ", 0, 5);

            switch (opcion)
            {
                case 1:
                    Pedidos.RegistrarPedido(clientes, importes, tickets, pedidosPorTamanoYEntrega);
                    break;
                case 2:
                    Consultas.MostrarCaja(clientes, importes);
                    break;
                case 3:
                    Consultas.MostrarHistorial(clientes, importes, tickets);
                    break;
                case 4:
                    Consultas.MostrarInforme(pedidosPorTamanoYEntrega, Pedidos.Tamanos, Pedidos.Entregas);
                    break;
                case 5:
                    Consultas.MostrarFichaUltimoPedido(clientes, importes);
                    break;
            }
        }
        while (opcion != 0);

        Console.WriteLine();
        Console.WriteLine("Cerrando Cheesy Pete's...");
        Console.WriteLine($"Pedidos realizados: {importes.Count}");
        Console.WriteLine($"Recaudación final: {Consola.Euros(Consultas.SumarImportes(importes))}");
        Console.WriteLine("¡Hasta pronto!");
    }

    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========== CHEESY PETE'S ==========");
        Console.WriteLine("1. Crear un pedido");
        Console.WriteLine("2. Consultar la caja del día");
        Console.WriteLine("3. Ver historial y consultar tickets");
        Console.WriteLine("4. Ver pedidos por tamaño y entrega");
        Console.WriteLine("5. Ver ficha del último pedido");
        Console.WriteLine("0. Salir");
    }
}

using System;
using System.Collections.Generic;

namespace Chessy_Pete_s;

static class Pedidos
{
    // Los nombres y los precios se corresponden por posición.
    internal static readonly string[] Tamanos = { "Pequeña", "Mediana", "Grande" };
    static readonly decimal[] PreciosTamanos = { 6m, 9m, 12m };

    internal static readonly string[] Entregas = { "Recogida en local", "Reparto a domicilio" };
    static readonly decimal[] SuplementosEntregas = { 0m, 2.50m };

    static readonly Dictionary<string, decimal> PreciosExtras = new Dictionary<string, decimal>
    {
        { "Jamón", 1.50m },
        { "Champiñones", 1m },
        { "Extra de queso", 1.50m },
        { "Atún", 2m }
    };

    internal static void RegistrarPedido(
        List<string> clientes,
        List<decimal> importes,
        Dictionary<int, string> tickets,
        int[,] pedidosPorTamanoYEntrega)
    {
        Console.WriteLine();
        Console.WriteLine("--- NUEVO PEDIDO ---");
        string cliente = Consola.LeerTextoObligatorio("Nombre del cliente: ");
        int tamano = ElegirConPrecio("Tamaño de la pizza", Tamanos, PreciosTamanos);
        decimal precioBase = PreciosTamanos[tamano];
        List<string> extras = ElegirExtras(precioBase);
        int entrega = ElegirConPrecio("Forma de entrega", Entregas, SuplementosEntregas);
        decimal suplemento = SuplementosEntregas[entrega];
        string direccion = "";

        if (entrega == 1)
        {
            direccion = Consola.LeerTextoObligatorio("Dirección de entrega: ");
        }

        decimal precioExtras = CalcularPrecioExtras(extras);
        decimal subtotal = precioBase + precioExtras;
        decimal descuento = CalcularDescuento(subtotal);
        decimal total = subtotal - descuento + suplemento;
        string desglose = PrepararDesglose(precioBase, precioExtras, descuento, suplemento, total);

        Console.WriteLine();
        Console.WriteLine("--- RESUMEN DEL IMPORTE ---");
        Console.WriteLine(desglose);
        decimal entregado = Cobrar(total);

        int numero = importes.Count + 1;
        string ticket = $"========== CHEESY PETE'S - TICKET ==========\nPedido número: {numero}\n"
            + PrepararDetalle(cliente, tamano, extras, entrega, direccion)
            + "\n--------------------------------------------\n"
            + desglose
            + $"\nEntregado: {Consola.Euros(entregado)}\nCambio: {Consola.Euros(entregado - total)}";

        // Las listas, el ticket y la matriz se actualizan juntos tras el cobro.
        clientes.Add(cliente);
        importes.Add(total);
        tickets.Add(numero, ticket);
        pedidosPorTamanoYEntrega[tamano, entrega]++;

        Console.WriteLine();
        Console.WriteLine(ticket);
        Console.WriteLine("¡Gracias por comprar en Cheesy Pete's!");
    }

    static int ElegirConPrecio(string titulo, string[] opciones, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);

        for (int i = 0; i < opciones.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {opciones[i]} - {Consola.Euros(precios[i])}");
        }

        // La numeración del menú empieza en 1 y los índices empiezan en 0.
        return Consola.LeerOpcion("Selecciona una opción: ", 1, opciones.Length) - 1;
    }

    static List<string> ElegirExtras(decimal precioBase)
    {
        List<string> disponibles = new List<string>(PreciosExtras.Keys);
        List<string> elegidos = new List<string>();
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("--- INGREDIENTES ADICIONALES ---");
            Console.WriteLine("Todas las pizzas incluyen tomate y queso.");

            for (int i = 0; i < disponibles.Count; i++)
            {
                string extra = disponibles[i];
                Console.WriteLine($"{i + 1}. Añadir {extra} - {Consola.Euros(PreciosExtras[extra])}");
            }

            Console.WriteLine("-1. Quitar un ingrediente añadido");
            Console.WriteLine(" 0. Terminar selección");
            Console.WriteLine($"Ingredientes añadidos: {elegidos.Count}");
            Console.WriteLine($"Precio provisional: {Consola.Euros(precioBase + CalcularPrecioExtras(elegidos))}");
            opcion = Consola.LeerOpcion("Selecciona una opción: ", -1, disponibles.Count);

            if (opcion == -1)
            {
                QuitarExtra(elegidos);
            }
            else if (opcion > 0)
            {
                string extra = disponibles[opcion - 1];

                if (elegidos.Contains(extra))
                {
                    Console.WriteLine($"Ya has añadido {extra}.");
                }
                else
                {
                    elegidos.Add(extra);
                    Console.WriteLine($"Ingrediente añadido: {extra}.");
                }
            }
        }
        while (opcion != 0);

        return elegidos;
    }

    static void QuitarExtra(List<string> elegidos)
    {
        if (elegidos.Count == 0)
        {
            Console.WriteLine("Todavía no has añadido ingredientes.");
            return;
        }

        for (int i = 0; i < elegidos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {elegidos[i]}");
        }

        int opcion = Consola.LeerOpcion("Ingrediente que quieres quitar (0 para volver): ", 0, elegidos.Count);
        if (opcion > 0)
        {
            string extra = elegidos[opcion - 1];
            elegidos.RemoveAt(opcion - 1);
            Console.WriteLine($"Ingrediente retirado: {extra}.");
        }
    }

    static decimal CalcularPrecioExtras(List<string> elegidos)
    {
        decimal total = 0;

        foreach (string extra in elegidos)
        {
            total += PreciosExtras[extra];
        }

        return total;
    }

    static decimal CalcularDescuento(decimal subtotal)
    {
        if (subtotal >= 12m)
        {
            return subtotal * 0.10m;
        }

        return 0m;
    }

    static decimal Cobrar(decimal total)
    {
        decimal entregado;

        do
        {
            entregado = Consola.LeerImporte("Importe entregado por el cliente: ");
            if (entregado < total)
            {
                Console.WriteLine("Importe insuficiente. Introduce de nuevo el importe completo.");
            }
        }
        while (entregado < total);

        return entregado;
    }

    static string PrepararDetalle(
        string cliente, int tamano, List<string> extras, int entrega, string direccion)
    {
        string detalle = $"Cliente: {cliente}\nPizza: {Tamanos[tamano]}\nBase incluida: tomate y queso"
            + "\nIngredientes adicionales:";

        if (extras.Count == 0)
        {
            detalle += "\n  Ninguno";
        }
        else
        {
            foreach (string extra in extras)
            {
                detalle += $"\n  - {extra}";
            }
        }

        detalle += $"\nEntrega: {Entregas[entrega]}";
        if (entrega == 1)
        {
            detalle += $"\nDirección: {direccion}";
        }

        return detalle;
    }

    static string PrepararDesglose(
        decimal precioBase, decimal extras, decimal descuento, decimal suplemento, decimal total)
    {
        return $"Precio base: {Consola.Euros(precioBase)}\n"
            + $"Ingredientes: {Consola.Euros(extras)}\n"
            + $"Subtotal pizza: {Consola.Euros(precioBase + extras)}\n"
            + $"Descuento: {Consola.Euros(descuento)}\n"
            + $"Suplemento reparto: {Consola.Euros(suplemento)}\n"
            + $"TOTAL: {Consola.Euros(total)}";
    }
}

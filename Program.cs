using System;
using System.Collections;
using System.Collections.Generic;

namespace Chessy_Pete_s;

class Program
{
    #region Programa principal y menú

    static void Main()
    {
        List<string> clientes = new List<string>();
        List<decimal> importes = new List<decimal>();
        Dictionary<int, string> tickets = new Dictionary<int, string>();
        int[,] pedidosPorTamanoYEntrega = new int[Tamanos.Length, Entregas.Length];
        int opcion;

        do
        {
            MostrarMenu();
            opcion = LeerOpcion("Selecciona una opción: ", 0, 5);

            switch (opcion)
            {
                case 1:
                    RegistrarPedido(clientes, importes, tickets, pedidosPorTamanoYEntrega);
                    break;
                case 2:
                    MostrarCaja(clientes, importes);
                    break;
                case 3:
                    MostrarHistorial(clientes, importes, tickets);
                    break;
                case 4:
                    MostrarInforme(pedidosPorTamanoYEntrega, Tamanos, Entregas);
                    break;
                case 5:
                    MostrarFichaUltimoPedido(clientes, importes);
                    break;
            }
        }
        while (opcion != 0);

        Console.WriteLine();
        Console.WriteLine("Cerrando Cheesy Pete's...");
        Console.WriteLine($"Pedidos realizados: {importes.Count}");
        Console.WriteLine($"Recaudación final: {Euros(SumarImportes(importes))}");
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

    #endregion

    #region Catálogo y precios

    // Los nombres y los precios se corresponden por posición.
    // Uso una inicial mayúscula para identificar los datos fijos del catálogo.
    // Declaro estos arrays con static para que pertenezcan a la clase Program.
    // Así, Main y los demás métodos estáticos pueden consultar el mismo catálogo sin crear un objeto de Program.
    static string[] Tamanos = { "Pequeña", "Mediana", "Grande" };
    static decimal[] PreciosTamanos = { 6m, 9m, 12m };

    static string[] Entregas = { "Recogida en local", "Reparto a domicilio" };
    static decimal[] SuplementosEntregas = { 0m, 2.50m };

    static Dictionary<string, decimal> PreciosExtras = new Dictionary<string, decimal>
    {
        { "Jamón", 1.50m },
        { "Champiñones", 1m },
        { "Extra de queso", 1.50m },
        { "Atún", 2m }
    };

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

    #endregion

    #region Selección de pizza y extras

    static int ElegirConPrecio(string titulo, string[] opciones, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);

        for (int i = 0; i < opciones.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {opciones[i]} - {Euros(precios[i])}");
        }

        // La numeración del menú empieza en 1 y los índices empiezan en 0.
        return LeerOpcion("Selecciona una opción: ", 1, opciones.Length) - 1;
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
                Console.WriteLine($"{i + 1}. Añadir {extra} - {Euros(PreciosExtras[extra])}");
            }

            Console.WriteLine("-1. Quitar un ingrediente añadido");
            Console.WriteLine(" 0. Terminar selección");
            Console.WriteLine($"Ingredientes añadidos: {elegidos.Count}");
            Console.WriteLine($"Precio provisional: {Euros(precioBase + CalcularPrecioExtras(elegidos))}");
            opcion = LeerOpcion("Selecciona una opción: ", -1, disponibles.Count);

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

        int opcion = LeerOpcion("Ingrediente que quieres quitar (0 para volver): ", 0, elegidos.Count);
        if (opcion > 0)
        {
            string extra = elegidos[opcion - 1];
            elegidos.RemoveAt(opcion - 1);
            Console.WriteLine($"Ingrediente retirado: {extra}.");
        }
    }

    #endregion

    #region Registro, cobro y ticket

    static void RegistrarPedido(
        List<string> clientes,
        List<decimal> importes,
        Dictionary<int, string> tickets,
        int[,] pedidosPorTamanoYEntrega)
    {
        Console.WriteLine();
        Console.WriteLine("--- NUEVO PEDIDO ---");
        string cliente = LeerTextoObligatorio("Nombre del cliente: ");
        int tamano = ElegirConPrecio("Tamaño de la pizza", Tamanos, PreciosTamanos);
        decimal precioBase = PreciosTamanos[tamano];
        List<string> extras = ElegirExtras(precioBase);
        int entrega = ElegirConPrecio("Forma de entrega", Entregas, SuplementosEntregas);
        decimal suplemento = SuplementosEntregas[entrega];
        string direccion = "";

        if (entrega == 1)
        {
            direccion = LeerTextoObligatorio("Dirección de entrega: ");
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
            + $"\nEntregado: {Euros(entregado)}\nCambio: {Euros(entregado - total)}";

        // Solo se añaden a las listas, al diccionario y a la matriz los pedidos cobrados.
        clientes.Add(cliente);
        importes.Add(total);
        tickets.Add(numero, ticket);
        pedidosPorTamanoYEntrega[tamano, entrega]++;

        Console.WriteLine();
        Console.WriteLine(ticket);
        Console.WriteLine("¡Gracias por comprar en Cheesy Pete's!");
    }

    static decimal Cobrar(decimal total)
    {
        decimal entregado;

        do
        {
            entregado = LeerImporte("Importe entregado por el cliente: ");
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
        return $"Precio base: {Euros(precioBase)}\n"
            + $"Ingredientes: {Euros(extras)}\n"
            + $"Subtotal pizza: {Euros(precioBase + extras)}\n"
            + $"Descuento: {Euros(descuento)}\n"
            + $"Suplemento reparto: {Euros(suplemento)}\n"
            + $"TOTAL: {Euros(total)}";
    }

    #endregion

    #region Caja, historial e informes

    static decimal SumarImportes(List<decimal> importes)
    {
        decimal suma = 0m;

        foreach (decimal importe in importes)
        {
            suma += importe;
        }

        return suma;
    }

    static void MostrarCaja(List<string> clientes, List<decimal> importes)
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
        Console.WriteLine($"Recaudación: {Euros(recaudacion)}");
        Console.WriteLine($"Importe medio: {Euros(recaudacion / importes.Count)}");
        Console.WriteLine($"Pedido más caro: {Euros(importes[posicionMaximo])}");
        Console.WriteLine($"Cliente del pedido más caro: {clientes[posicionMaximo]}");
    }

    static void MostrarHistorial(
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
            Console.WriteLine($"#{i + 1}  {clientes[i]}  {Euros(importes[i])}");
        }

        int numero;

        do
        {
            numero = LeerEntero("Número de ticket (0 para volver): ");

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

    static void MostrarInforme(int[,] pedidos, string[] tamanos, string[] entregas)
    {
        const string separador = " | ";

        Console.WriteLine();
        Console.WriteLine("--- PEDIDOS COBRADOS POR TAMAÑO Y ENTREGA ---");
        Console.Write("Tamaño");

        foreach (string entrega in entregas)
        {
            Console.Write(separador + entrega);
        }

        Console.Write(separador + "Total");
        Console.WriteLine();

        int[] totalesPorEntrega = new int[pedidos.GetLength(1)];
        int total = 0;

        for (int fila = 0; fila < pedidos.GetLength(0); fila++)
        {
            Console.Write(tamanos[fila]);
            int totalFila = 0;

            for (int columna = 0; columna < pedidos.GetLength(1); columna++)
            {
                int cantidad = pedidos[fila, columna];
                Console.Write(separador + cantidad);
                totalFila += cantidad;
                totalesPorEntrega[columna] += cantidad;
            }

            Console.Write(separador + totalFila);
            Console.WriteLine();
            total += totalFila;
        }

        Console.Write("Total");
        foreach (int totalEntrega in totalesPorEntrega)
        {
            Console.Write(separador + totalEntrega);
        }

        Console.Write(separador + total);
        Console.WriteLine();
    }

    // Ampliación: ficha de consulta con datos de varios tipos en un ArrayList.
    static void MostrarFichaUltimoPedido(List<string> clientes, List<decimal> importes)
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
        Console.WriteLine($"Total: {Euros(Convert.ToDecimal(ficha[2]))}");
    }

    #endregion

    #region Lectura y validación de datos

    static string LeerLinea(string mensaje)
    {
        Console.Write(mensaje);
        string? texto = Console.ReadLine();

        if (texto == null)
        {
            return "";
        }

        return texto;
    }

    static string LeerTextoObligatorio(string mensaje)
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

    static int LeerEntero(string mensaje)
    {
        int numero;

        do
        {
            numero = int.Parse(LeerLinea(mensaje).Trim());
            //Utilizo el valor 10.000 porque es lo suficientemente grande como para validar números enteros
            if (numero < 0 || numero > 10000) 
            {
                Console.WriteLine("Introduce un número entero positivo.");
            }
        } while (numero < 0 || numero > 10000);

        return numero;
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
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

    static decimal LeerImporte(string mensaje)
    {
        decimal importe;

        do
        {
            importe = decimal.Parse(LeerLinea(mensaje).Trim());
            //Utilizo el valor 10.000 porque es lo suficientemente grande como para validar números decimales
            if (importe < 0 || importe > 10000)
            {
                Console.WriteLine("Introduce un importe numérico.");
            }
        } while (importe < 0 || importe > 10000);

        return importe;
    }

    static string Euros(decimal importe)
    {
        return importe.ToString("F2") + " €";
    }

    #endregion
}

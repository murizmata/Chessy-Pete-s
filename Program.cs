namespace Chessy_Pete_s;

using System;

class Program
{
    static void Main(string[] args)
    {
        // ============================================================
        // CHEESY PETE'S: PEDIDOS Y CAJA DEL DÍA
        // ============================================================

        // Los datos de la caja se mantienen mientras el programa está abierto.
        int pedidosRealizados = 0;
        decimal recaudacion = 0;
        decimal pedidoMasCaro = 0;
        string clientePedidoMasCaro = "";

        int opcionPrincipal = 0;

        // ============================================================
        // MENÚ PRINCIPAL
        // ============================================================

        do
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             CHEESY PETE'S");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Crear un pedido");
            Console.WriteLine("2. Consultar la caja del día");
            Console.WriteLine("0. Salir");
            Console.Write("Selecciona una opción: ");
            opcionPrincipal = int.Parse(Console.ReadLine()!);

            if (opcionPrincipal == 1)
            {
                // ====================================================
                // FASE 1. DATOS DEL CLIENTE
                // ====================================================

                Console.WriteLine();
                Console.WriteLine("--- NUEVO PEDIDO ---");

                string nombreCliente;

                do
                {
                    Console.Write("Nombre del cliente: ");
                    nombreCliente = Console.ReadLine() ?? "";

                    if (nombreCliente.Trim() == "")
                    {
                        Console.WriteLine("El nombre no puede estar vacío.");
                    }
                }
                while (nombreCliente.Trim() == "");

                // ====================================================
                // FASE 2. TAMAÑO DE LA PIZZA
                // ====================================================

                int opcionTamano;
                string tamano = "";
                decimal precioBase = 0;

                do
                {
                    Console.WriteLine();
                    Console.WriteLine("--- TAMAÑO DE LA PIZZA ---");
                    Console.WriteLine("1. Pequeña: 6,00 euros");
                    Console.WriteLine("2. Mediana: 9,00 euros");
                    Console.WriteLine("3. Grande: 12,00 euros");
                    Console.Write("Selecciona un tamaño: ");
                    opcionTamano = int.Parse(Console.ReadLine()!);

                    if (opcionTamano < 1 || opcionTamano > 3)
                    {
                        Console.WriteLine("Debes seleccionar una opción entre 1 y 3.");
                    }
                }
                while (opcionTamano < 1 || opcionTamano > 3);

                if (opcionTamano == 1)
                {
                    tamano = "Pequeña";
                    precioBase = 6m;
                }
                else if (opcionTamano == 2)
                {
                    tamano = "Mediana";
                    precioBase = 9m;
                }
                else
                {
                    tamano = "Grande";
                    precioBase = 12m;
                }

                // ====================================================
                // FASE 3. INGREDIENTES ADICIONALES
                // ====================================================

                // Estas variables se reinician para cada nuevo pedido.
                bool tieneJamon = false;
                bool tieneChampinones = false;
                bool tieneExtraQueso = false;
                bool tieneAtun = false;

                int opcionIngrediente;
                int cantidadIngredientes = 0;
                decimal precioIngredientes = 0;

                do
                {
                    Console.WriteLine();
                    Console.WriteLine("--- INGREDIENTES ADICIONALES ---");
                    Console.WriteLine("Todas las pizzas incluyen tomate y queso.");
                    Console.WriteLine("1. Jamón: 1,50 euros");
                    Console.WriteLine("2. Champiñones: 1,00 euro");
                    Console.WriteLine("3. Extra de queso: 1,50 euros");
                    Console.WriteLine("4. Atún: 2,00 euros");
                    Console.WriteLine("0. Terminar selección");
                    Console.WriteLine();
                    Console.WriteLine(
                        "Ingredientes adicionales seleccionados: " + cantidadIngredientes);
                    Console.WriteLine(
                        "Precio actual de la pizza: "
                        + (precioBase + precioIngredientes).ToString("F2")
                        + " euros");

                    Console.Write("Selecciona una opción: ");
                    opcionIngrediente = int.Parse(Console.ReadLine()!);

                    if (opcionIngrediente == 1)
                    {
                        if (tieneJamon)
                        {
                            Console.WriteLine("Ya has añadido jamón.");
                        }
                        else
                        {
                            tieneJamon = true;
                            precioIngredientes += 1.50m;
                            cantidadIngredientes++;
                            Console.WriteLine("Jamón añadido.");
                        }
                    }
                    else if (opcionIngrediente == 2)
                    {
                        if (tieneChampinones)
                        {
                            Console.WriteLine("Ya has añadido champiñones.");
                        }
                        else
                        {
                            tieneChampinones = true;
                            precioIngredientes += 1m;
                            cantidadIngredientes++;
                            Console.WriteLine("Champiñones añadidos.");
                        }
                    }
                    else if (opcionIngrediente == 3)
                    {
                        if (tieneExtraQueso)
                        {
                            Console.WriteLine("Ya has añadido extra de queso.");
                        }
                        else
                        {
                            tieneExtraQueso = true;
                            precioIngredientes += 1.50m;
                            cantidadIngredientes++;
                            Console.WriteLine("Extra de queso añadido.");
                        }
                    }
                    else if (opcionIngrediente == 4)
                    {
                        if (tieneAtun)
                        {
                            Console.WriteLine("Ya has añadido atún.");
                        }
                        else
                        {
                            tieneAtun = true;
                            precioIngredientes += 2m;
                            cantidadIngredientes++;
                            Console.WriteLine("Atún añadido.");
                        }
                    }
                    else if (opcionIngrediente != 0)
                    {
                        Console.WriteLine("Debes seleccionar una opción entre 0 y 4.");
                    }
                }
                while (opcionIngrediente != 0);

                // ====================================================
                // FASE 4. FORMA DE ENTREGA
                // ====================================================

                int opcionEntrega;
                string formaEntrega;
                string direccion = "";
                decimal suplementoReparto = 0;

                do
                {
                    Console.WriteLine();
                    Console.WriteLine("--- FORMA DE ENTREGA ---");
                    Console.WriteLine("1. Recogida en local: sin suplemento");
                    Console.WriteLine("2. Reparto a domicilio: 2,50 euros");
                    Console.Write("Selecciona una opción: ");
                    opcionEntrega = int.Parse(Console.ReadLine()!);

                    if (opcionEntrega < 1 || opcionEntrega > 2)
                    {
                        Console.WriteLine("Debes seleccionar la opción 1 o 2.");
                    }
                }
                while (opcionEntrega < 1 || opcionEntrega > 2);

                if (opcionEntrega == 1)
                {
                    formaEntrega = "Recogida en local";
                }
                else
                {
                    formaEntrega = "Reparto a domicilio";
                    suplementoReparto = 2.50m;

                    do
                    {
                        Console.Write("Dirección de entrega: ");
                        // ?? "" utiliza una cadena vacía si Console.ReadLine() devuelve null.
                        direccion = Console.ReadLine() ?? "";

                        // Trim() devuelve el texto sin espacios al principio ni al final; 
                        // al compararlo con "", comprobamos si está vacío o solo contiene espacios.
                        if (direccion.Trim() == "")
                        {
                            Console.WriteLine("La dirección no puede estar vacía.");
                        }
                    }
                    while (direccion.Trim() == "");
                }

                // ====================================================
                // FASE 5. CÁLCULO DEL IMPORTE Y DEL DESCUENTO
                // ====================================================

                decimal subtotalPizza = precioBase + precioIngredientes;
                decimal descuento = 0;

                // El descuento se calcula sobre la pizza y sus ingredientes.
                // El reparto no cuenta para alcanzar los 12 euros.
                if (subtotalPizza >= 12m)
                {
                    descuento = subtotalPizza * 0.10m;
                }

                decimal totalPedido =
                    subtotalPizza - descuento + suplementoReparto;

                // ToString("F2") muestra el número con dos decimales, redondeando si es necesario,
                //  sin modificar el valor de la variable.
                Console.WriteLine();
                Console.WriteLine("--- RESUMEN DEL IMPORTE ---");
                Console.WriteLine(
                    "Pizza e ingredientes: " + subtotalPizza.ToString("F2") + " euros");
                Console.WriteLine(
                    "Descuento: " + descuento.ToString("F2") + " euros");
                Console.WriteLine(
                    "Reparto: " + suplementoReparto.ToString("F2") + " euros");
                Console.WriteLine(
                    "TOTAL A PAGAR: " + totalPedido.ToString("F2") + " euros");

                // ====================================================
                // FASE 6. COBRO DEL PEDIDO
                // ====================================================

                decimal importeEntregado;

                do
                {
                    Console.Write("Importe entregado por el cliente: ");
                    importeEntregado = Convert.ToDecimal(Console.ReadLine());

                    if (importeEntregado < totalPedido)
                    {
                        Console.WriteLine(
                            "Importe insuficiente. Debes introducir de nuevo "
                            + "el importe completo entregado.");
                    }
                }
                while (importeEntregado < totalPedido);

                decimal cambio = importeEntregado - totalPedido;

                // ====================================================
                // FASE 7. ACTUALIZACIÓN DE LA CAJA
                // ====================================================

                // Solo se registra el pedido cuando se ha cobrado.
                pedidosRealizados++;
                recaudacion += totalPedido;

                // Si hay empate, se conserva el primer pedido de ese importe.
                if (pedidosRealizados == 1 || totalPedido > pedidoMasCaro)
                {
                    pedidoMasCaro = totalPedido;
                    clientePedidoMasCaro = nombreCliente;
                }

                // ====================================================
                // FASE 8. TICKET DEL PEDIDO
                // ====================================================

                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("          CHEESY PETE'S - TICKET");
                Console.WriteLine("========================================");
                Console.WriteLine("Pedido número: " + pedidosRealizados);
                Console.WriteLine("Cliente: " + nombreCliente);
                Console.WriteLine("Pizza: " + tamano);
                Console.WriteLine("Base incluida: tomate y queso");
                Console.WriteLine("Ingredientes adicionales:");

                if (cantidadIngredientes == 0)
                {
                    Console.WriteLine("  Ninguno");
                }
                else
                {
                    if (tieneJamon)
                    {
                        Console.WriteLine("  - Jamón");
                    }

                    if (tieneChampinones)
                    {
                        Console.WriteLine("  - Champiñones");
                    }

                    if (tieneExtraQueso)
                    {
                        Console.WriteLine("  - Extra de queso");
                    }

                    if (tieneAtun)
                    {
                        Console.WriteLine("  - Atún");
                    }
                }

                Console.WriteLine("Entrega: " + formaEntrega);

                if (opcionEntrega == 2)
                {
                    Console.WriteLine("Dirección: " + direccion);
                }

                Console.WriteLine("----------------------------------------");
                Console.WriteLine(
                    "Precio base:          " + precioBase.ToString("F2") + " euros");
                Console.WriteLine(
                    "Ingredientes:         " + precioIngredientes.ToString("F2") + " euros");
                Console.WriteLine(
                    "Subtotal pizza:       " + subtotalPizza.ToString("F2") + " euros");
                Console.WriteLine(
                    "Descuento:           -" + descuento.ToString("F2") + " euros");
                Console.WriteLine(
                    "Suplemento reparto:   " + suplementoReparto.ToString("F2") + " euros");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine(
                    "TOTAL:                " + totalPedido.ToString("F2") + " euros");
                Console.WriteLine(
                    "Entregado:            " + importeEntregado.ToString("F2") + " euros");
                Console.WriteLine(
                    "Cambio:               " + cambio.ToString("F2") + " euros");
                Console.WriteLine("========================================");
                Console.WriteLine("¡Gracias por comprar en Cheesy Pete's!");
            }
            else if (opcionPrincipal == 2)
            {
                // ====================================================
                // CONSULTA DE LAS ESTADÍSTICAS DEL DÍA
                // ====================================================

                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("             CAJA DEL DÍA");
                Console.WriteLine("========================================");

                if (pedidosRealizados == 0)
                {
                    Console.WriteLine("Todavía no se ha realizado ningún pedido.");
                }
                else
                {
                    decimal importeMedio = recaudacion / pedidosRealizados;

                    Console.WriteLine("Pedidos realizados: " + pedidosRealizados);
                    Console.WriteLine(
                        "Recaudación: " + recaudacion.ToString("F2") + " euros");
                    Console.WriteLine(
                        "Importe medio: " + importeMedio.ToString("F2") + " euros");
                    Console.WriteLine(
                        "Pedido más caro: " + pedidoMasCaro.ToString("F2") + " euros");
                    Console.WriteLine(
                        "Cliente del pedido más caro: " + clientePedidoMasCaro);
                }
            }
            else if (opcionPrincipal == 0)
            {
                Console.WriteLine();
                Console.WriteLine("Cerrando Cheesy Pete's...");
                Console.WriteLine("Pedidos realizados: " + pedidosRealizados);
                Console.WriteLine(
                    "Recaudación final: " + recaudacion.ToString("F2") + " euros");
                Console.WriteLine("¡Hasta pronto!");
            }
            else
            {
                Console.WriteLine("Opción incorrecta. Selecciona 1, 2 o 0.");
            }
        }
        while (opcionPrincipal != 0);

    }
}

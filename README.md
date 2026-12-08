# Cheesy Pete’s — Proyecto UT3

Aplicación de consola de **Introducción a la Programación de 2.º de SMR** del CI María Ana Sanz. La pizzería prepara y cobra pedidos y, en esta unidad, también permite recuperar tickets y analizar las ventas de la sesión. Cada estudiante parte del proyecto de su propio negocio de la UT2.

[Cheesy Pete’s en GitHub](https://github.com/murizmata/Chessy-Pete-s/tree/main)

## Ejecutar

Ejecuta estos comandos con el **SDK de .NET 10** y Git instalados.

```bash
git clone --branch main https://github.com/murizmata/Chessy-Pete-s.git
cd Chessy-Pete-s
dotnet run
```

Si ya tienes el repositorio clonado, ejecuta `git switch main` y `git pull origin main` desde su carpeta. También puedes abrir la rama `main` en GitHub y elegir **Code → Download ZIP**.

## Qué hace la aplicación

| Opción | Función |
| --- | --- |
| 1 | Crear y cobrar un pedido. Los extras se pueden añadir y quitar antes del cobro. |
| 2 | Consultar la caja con el número de pedidos, la recaudación, la media y el pedido más caro. En caso de empate, aparece el primero. |
| 3 | Ver los pedidos cobrados en orden y consultar su ticket por número. Introduce `0` para volver. |
| 4 | Contar los pedidos por tamaño y forma de entrega, con totales por fila y columna. |
| 5 | Ver una ficha breve del último pedido. Es la ampliación con `ArrayList`. |
| 0 | Mostrar el cierre de caja y terminar la sesión. |

El programa registra los pedidos cuando se ha completado el cobro. Al abrir la aplicación se inicia una sesión con los contadores a cero y el historial vacío.

## Precios y cobro

| Tamaño | Precio | Extra | Precio |
| --- | ---: | --- | ---: |
| Pequeña | 6,00 € | Jamón | 1,50 € |
| Mediana | 9,00 € | Champiñones | 1,00 € |
| Grande | 12,00 € | Extra de queso | 1,50 € |
|  |  | Atún | 2,00 € |

Elige **recogida en local** sin suplemento o **reparto a domicilio** por 2,50 €. En el segundo caso se pide la dirección. El 10 % de descuento se aplica al precio de la pizza más sus ingredientes si ese subtotal alcanza 12,00 €. El suplemento de reparto se añade después del descuento.

En el menú de extras, los números positivos añaden ingredientes, `-1` permite retirar uno de los elegidos y `0` termina la selección. Cada extra se cobra una vez como máximo. Tras un pago insuficiente, vuelve a introducir el importe completo. Las entradas decimales utilizan el separador regional del equipo.

## Estructuras de datos

| Estructura | Uso en el proyecto |
| --- | --- |
| `string[]` y `decimal[]` | Los tamaños, modalidades y precios tienen posiciones fijas. El mismo índice identifica el nombre y el precio de cada opción. |
| `List<string>` | Los extras de un pedido cambian al añadir o quitar. También guarda los nombres de clientes del historial. |
| `List<decimal>` | Guarda los importes finales. Cada posición corresponde al mismo pedido en la lista de clientes. |
| `Dictionary<string, decimal>` | Cada nombre de extra es una clave y su precio es el valor. El menú y el cálculo de extras se alimentan del mismo catálogo. |
| `Dictionary<int, string>` | El número de pedido es la clave y el texto del ticket es el valor. `ContainsKey` permite comprobar si existe antes de recuperarlo. |
| `int[,]` | Cada fila es un tamaño y cada columna es una forma de entrega. Una celda aumenta cuando se cobra un pedido de esa combinación. |
| `ArrayList` | La ficha rápida combina un número de pedido, un nombre y un importe en posiciones fijas. Solo se crea al consultar la ficha. |

## Métodos y archivos

Todo el código C# de la aplicación está en `Program.cs`, dentro de la clase `Program`. Los métodos estáticos se agrupan en regiones plegables.

| Región | Responsabilidad |
| --- | --- |
| Programa principal y menú | `Main` inicializa las listas, el diccionario de tickets y la matriz de la sesión. Coordina el menú y pasa esos datos a los métodos que los necesitan. |
| Catálogo y precios | Reúne las opciones y precios fijos del catálogo y calcula el importe de los extras y el descuento. |
| Selección de pizza y extras | Muestra las opciones de tamaño y entrega con su precio. Permite añadir y quitar extras. |
| Registro, cobro y ticket | Prepara el pedido y su desglose, comprueba el pago y registra el pedido cobrado con su ticket. |
| Caja, historial e informes | Muestra la caja, el historial con sus tickets, el recuento por tamaño y entrega y la ficha opcional con `ArrayList`. |
| Lectura y validación de datos | Lee y valida las entradas y da formato a los importes. |

`ElegirExtras` devuelve una lista, `CalcularDescuento` devuelve un importe y `MostrarInforme` recibe la matriz y muestra sus datos por consola.

## Prueba de una sesión

1. Cobra a **Ana** una pequeña sin extras para recoger. El total es **6,00 €**.
2. Cobra a **Leo** una mediana con jamón y extra de queso, con reparto. El subtotal alcanza 12,00 €. El descuento es 1,20 €, el total es **13,30 €** y el cambio sobre 20,00 € es **6,70 €**.
3. Cobra a **Irati** una grande sin extras para recoger. El total es **10,80 €**.
4. Consulta la caja. Debe mostrar **3 pedidos**, **30,10 €** de recaudación, **10,03 €** de media y a **Leo** con el pedido más caro.
5. En el historial, consulta el ticket **2** y luego un número inexistente, como el **99**. La aplicación muestra el ticket de Leo y un aviso para el número inexistente.
6. Comprueba el informe.

| Tamaño | Recogida | Reparto | Total |
| --- | ---: | ---: | ---: |
| Pequeña | 1 | 0 | 1 |
| Mediana | 0 | 1 | 1 |
| Grande | 1 | 0 | 1 |
| **Total** | **2** | **1** | **3** |

Prueba también a abrir las consultas al iniciar, repetir o retirar un extra, facilitar un pago insuficiente y generar dos pedidos con el mismo importe máximo.

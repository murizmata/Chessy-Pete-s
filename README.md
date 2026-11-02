# 🍕 Cheesy Pete’s

### Aplicación de consola para gestionar pedidos y controlar la caja del día

Proyecto de ejemplo de **Introducción a la Programación de 2.º de SMR**, desarrollado en **C#** en el **CI María Ana Sanz**.

Permite configurar una pizza, añadir ingredientes, elegir la entrega, cobrar el pedido y consultar las ventas de la sesión.

---

## 🎯 Objetivo didáctico

Aplicar los contenidos básicos de programación:

- Tipos de variables: `int`, `decimal`, `string` y `bool`.
- Operadores aritméticos, relacionales y lógicos.
- Condicionales: `if`, `else if` y `else`.
- Bucles `for`, `while` y `do-while`.
- Entrada y salida mediante la consola.
- Contadores, acumuladores y cálculo de máximos.

Toda la lógica está en **`Program.cs`**, dentro de `Main`, sin métodos propios adicionales, arrays, listas ni bases de datos.

## ⚙️ Requisitos

- **SDK de .NET 10**, correspondiente al destino `net10.0` del proyecto.
- **Visual Studio Code** u otro editor compatible.
- **Git**, si se desea clonar el repositorio.

Para comprobar los SDK instalados:

```bash
dotnet --list-sdks
```

## 🚀 Cómo ejecutar el proyecto

### Clonar el repositorio

```bash
git clone https://github.com/murizmata/Chessy-Pete-s.git
cd Chessy-Pete-s
```

### Ejecutar la aplicación

Desde la carpeta que contiene el archivo `.csproj`:

```bash
dotnet run
```

También puedes descargar el repositorio desde **Code → Download ZIP**, descomprimirlo y abrir la carpeta en Visual Studio Code.

## 📋 Menú principal

| Opción | Función |
|---|---|
| `1` | Crear y cobrar un nuevo pedido. |
| `2` | Consultar la caja del día. |
| `0` | Mostrar el resumen final y salir. |

El menú se repite hasta elegir la opción de salida.

## 🛒 Cómo se tramita un pedido

1. Introducir el nombre del cliente.
2. Seleccionar el tamaño de la pizza.
3. Añadir los ingredientes adicionales.
4. Elegir recogida en local o reparto a domicilio.
5. Consultar el importe y el descuento.
6. Introducir el dinero entregado.
7. Calcular el cambio y actualizar la caja.
8. Mostrar el ticket.

Cada pedido contiene **una pizza**. Se pueden tramitar varios pedidos consecutivos.

## 💶 Precios

Todas las pizzas incluyen **tomate y queso**.

### Tamaños

| Tamaño | Precio base |
|---|---:|
| Pequeña | 6,00 € |
| Mediana | 9,00 € |
| Grande | 12,00 € |

### Ingredientes adicionales

| Ingrediente | Suplemento |
|---|---:|
| Jamón | 1,50 € |
| Champiñones | 1,00 € |
| Extra de queso | 1,50 € |
| Atún | 2,00 € |

La selección de ingredientes se repite hasta introducir `0`.

Cada ingrediente puede añadirse **una sola vez**. Si se repite, la aplicación avisa y no vuelve a cobrarlo. También es posible pedir una pizza sin ingredientes adicionales.

### Forma de entrega

| Modalidad | Suplemento |
|---|---:|
| Recogida en local | 0,00 € |
| Reparto a domicilio | 2,50 € |

La dirección se solicita únicamente cuando se elige reparto.

## 🏷️ Descuento

Cuando el precio de la pizza con sus ingredientes es **igual o superior a 12 €**, se aplica un **10 % de descuento** sobre ese importe.

El suplemento de reparto:

- No cuenta para alcanzar el mínimo de 12 €.
- No recibe descuento.
- Se añade después de descontar la promoción.

**Cálculos:**

```text
Subtotal de la pizza = precio base + ingredientes
Descuento = subtotal × 0,10, si el subtotal alcanza 12 €
Total = subtotal − descuento + reparto
Cambio = dinero entregado − total
```

### Ejemplo

Pedido de una pizza mediana con jamón y extra de queso, enviada a domicilio:

| Concepto | Importe |
|---|---:|
| Pizza mediana | 9,00 € |
| Jamón | 1,50 € |
| Extra de queso | 1,50 € |
| Subtotal | 12,00 € |
| Descuento del 10 % | −1,20 € |
| Reparto | 2,50 € |
| **Total** | **13,30 €** |
| Dinero entregado | 20,00 € |
| **Cambio** | **6,70 €** |

## 🧾 Ticket

El justificante muestra:

- Número de pedido y nombre del cliente.
- Tamaño e ingredientes seleccionados.
- Forma de entrega y dirección, cuando corresponde.
- Precio base, ingredientes, subtotal, descuento y reparto.
- Total, importe entregado y cambio.

Los importes se presentan con **dos decimales**.

## 📊 Caja del día

La aplicación mantiene las siguientes estadísticas durante la sesión:

| Dato | Descripción |
|---|---|
| Pedidos realizados | Número de pedidos cobrados. |
| Recaudación | Suma de los importes finales de los pedidos. |
| Importe medio | Recaudación dividida entre los pedidos realizados. |
| Pedido más caro | Mayor importe final registrado. |
| Cliente del pedido más caro | Nombre del cliente asociado al máximo. |

Si todavía no hay pedidos, se muestra un aviso y no se calcula la media.

Si varios pedidos tienen el mismo importe máximo, se conserva el primero.

> Los datos se mantienen únicamente mientras el programa está abierto. Al cerrarlo, se pierden. No se guarda un historial de pedidos.

## ✅ Validaciones incluidas

- Opciones numéricas dentro del rango de cada menú.
- Nombre del cliente no vacío ni formado únicamente por espacios.
- Control de ingredientes repetidos.
- Dirección obligatoria para el reparto.
- Dinero entregado suficiente para pagar.
- Consulta de caja sin pedidos, evitando dividir entre cero.

Cuando el pago es insuficiente, se solicita de nuevo **el importe completo**. Los intentos no se acumulan.

### Alcance de las entradas numéricas

Esta versión supone que el usuario introduce números del tipo esperado.

Introducir letras, dejar vacía una entrada numérica o escribir un formato incompatible puede provocar una excepción. La gestión de estos casos queda fuera del alcance de este ejemplo.

El separador decimal depende de la configuración regional del equipo: puede ser coma o punto.

## 🧠 Utilidades que aparecen en el código

| Expresión | Para qué se utiliza |
|---|---|
| `int.Parse(...)` | Convertir un texto numérico en un entero. |
| `Convert.ToDecimal(...)` | Convertir la entrada en un valor decimal para el pago. |
| `ToString("F2")` | Mostrar un número con dos decimales sin modificar la variable. |
| `Trim()` | Obtener el texto sin espacios al principio ni al final. |
| `?? ""` | Usar una cadena vacía si la lectura devuelve `null`. |
| `!` después de `ReadLine()` | Suprimir el aviso de posible valor nulo; no valida la entrada. |

## 🧪 Comprobaciones propuestas

Estas pruebas permiten revisar el funcionamiento:

| Prueba | Resultado esperado |
|---|---|
| Consultar caja al iniciar | Aviso de que todavía no hay pedidos. |
| Pequeña sin extras, recogida y pago de 10 € | Total de 6,00 € y cambio de 4,00 €. |
| Mediana con jamón y extra de queso, reparto y pago de 20 € | Total de 13,30 € y cambio de 6,70 €. |
| Pequeña con atún y reparto | Total de 10,50 €, sin descuento. |
| Añadir dos veces el mismo ingrediente | Aviso; el ingrediente solo se cobra una vez. |
| Introducir un pago insuficiente | Solicita de nuevo el importe completo. |
| Crear un segundo pedido | Reinicia los datos del pedido y conserva la caja. |

## 📁 Archivos del proyecto

| Archivo | Contenido |
|---|---|
| `Program.cs` | Código de la aplicación. |
| `Chessy-Pete-s.csproj` | Configuración del proyecto de C#. |
| `README.md` | Descripción e instrucciones de uso. |

Las carpetas `bin/` y `obj/` contienen archivos generados al compilar y pueden excluirse del control de versiones mediante `.gitignore`.

---

**CI María Ana Sanz · SMR2 · Introducción a la Programación**

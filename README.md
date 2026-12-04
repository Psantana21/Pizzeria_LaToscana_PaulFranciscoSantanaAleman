
# Pizzería La Toscana

## 1. Datos del estudiante

- Nombre: Paul Francisco Santana Alemán
- Matrícula: 2026 - 1834
- Universidad: Universidad Central del Este (UCE)
- Asignatura: Programación Básica
- Profesor: Gamalier Reyes del Carmen

## 2. Descripción del programa

Pizzería La Toscana es una aplicación de escritorio
desarrollada en C# con Windows Forms y .NET Framework 4.8.

Su función es registrar pedidos de pizzas y calcular
el total a pagar según el tamaño, la cantidad,
los ingredientes extras y el tipo de entrega.

## 3. Datos de entrada

- Nombre completo del cliente.
- Número de teléfono.
- Cantidad de pizzas.
- Tamaño de la pizza.
- Ingredientes extras.
- Tipo de entrega.

### Precios de las pizzas

| Tamaño | Precio |
|---|---:|
| Personal | RD$250.00 |
| Mediana | RD$450.00 |
| Familiar | RD$700.00 |

### Ingredientes extras

| Ingrediente | Precio |
|---|---:|
| Queso extra | RD$80.00 |
| Pepperoni | RD$100.00 |
| Vegetales | RD$60.00 |

### Tipo de entrega

- Para llevar: descuento del 5%.
- A domicilio: recargo de RD$150.00.
- En el local: sin descuento ni recargo.

## 4. Proceso

1. Validar los datos del cliente.
2. Verificar que se haya seleccionado un tamaño.
3. Obtener el precio de la pizza.
4. Sumar los ingredientes extras seleccionados.
5. Multiplicar el precio por la cantidad de pizzas.
6. Aplicar el descuento o recargo correspondiente.
7. Calcular y mostrar el total a pagar.

### Fórmulas utilizadas

Subtotal = (Precio + Extras) x Cantidad

Descuento = Subtotal x 0.05 (si es para llevar)

Total = Subtotal - Descuento + Recargo

## 5. Datos de salida

- Subtotal del pedido.
- Descuento aplicado.
- Recargo por entrega.
- Total a pagar.
- Mensajes de validación.

### Caso de prueba

Se registró un pedido de cuatro pizzas personales
con queso extra y entrega a domicilio.

| Concepto | Resultado |
|---|---:|
| Cantidad | 4 |
| Precio por pizza | RD$250.00 |
| Queso extra por pizza | RD$80.00 |
| Subtotal | RD$1,320.00 |
| Descuento | RD$0.00 |
| Recargo | RD$150.00 |
| Total a pagar | RD$1,470.00 |

## 6. Controles utilizados

- Panel
- GroupBox
- Label
- TextBox
- RadioButton
- CheckBox
- NumericUpDown
- Button
- MessageBox

Los controles se encuentran organizados en diferentes
contenedores para facilitar el uso del formulario.

## 7. Funcionalidades

- Habilitar los extras al seleccionar un tamaño.
- Mostrar el resumen después de calcular el pedido.
- Validar los campos obligatorios.
- Limpiar el formulario para realizar un nuevo pedido.
- Solicitar confirmación antes de cerrar la aplicación.

## 8. Capturas de pantalla

### Interfaz inicial

Formulario con sus valores iniciales y los extras
deshabilitados.

![Interfaz inicial](capturas/interfaz.PNG)

### Cálculo del pedido

Resultado del pedido con el subtotal, descuento,
recargo y total a pagar.

![Resultado](capturas/resultado.PNG)

### Validación de datos

Mensaje que aparece cuando el usuario intenta
calcular un pedido sin completar los datos.

![Validación](capturas/validacion.PNG)

## 9. Tecnologías utilizadas

- C#
- Windows Forms
- .NET Framework 4.8
- Visual Studio Community 2026

## 10. Comentario personal

Con esta práctica aprendí a organizar los controles
mediante paneles y GroupBox, trabajar con eventos,
validar datos y utilizar estructuras condicionales
para realizar cálculos dentro de una aplicación
de Windows Forms.

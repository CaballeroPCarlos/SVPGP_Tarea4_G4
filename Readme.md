# Calculadora Básica en Visual Basic

## Descripción

Este proyecto consiste en el desarrollo de una calculadora básica capaz de realizar las cuatro operaciones matemáticas fundamentales:

* Suma
* Resta
* Multiplicación
* División

El proyecto fue desarrollado en dos versiones diferentes utilizando herramientas de Microsoft:

1. Versión en Microsoft Excel utilizando VBA (Visual Basic for Applications).
2. Versión de escritorio en Microsoft Visual Studio utilizando Windows Forms y Visual Basic.

Además, ambas versiones cuentan con validaciones para evitar errores al ingresar datos no numéricos o realizar divisiones entre cero.

---

# Versión 1: Microsoft Excel con VBA

## Descripción

La primera versión fue desarrollada en Microsoft Excel utilizando macros y Visual Basic para Aplicaciones (VBA).

La calculadora funciona mediante botones interactivos dentro de una hoja de cálculo, permitiendo al usuario ingresar dos números y seleccionar la operación matemática deseada.

## Características

* Interfaz sencilla dentro de Excel.
* Uso de macros para automatizar operaciones.
* Validación de datos numéricos.
* Manejo de errores en divisiones entre cero.
* Resultado mostrado directamente en la hoja de cálculo.

## Funcionamiento

1. El usuario ingresa dos números.
2. Selecciona una operación mediante un botón.
3. El programa valida los datos ingresados.
4. Se realiza el cálculo correspondiente.
5. El resultado se muestra en la celda asignada.

---

# Versión 2: Microsoft Visual Studio

## Descripción

La segunda versión fue desarrollada en Microsoft Visual Studio utilizando Visual Basic y Windows Forms para crear una aplicación de escritorio con interfaz gráfica.

Esta versión utiliza controles visuales como botones, cuadros de texto y etiquetas para mejorar la interacción con el usuario.

## Características

* Interfaz gráfica desarrollada con Windows Forms.
* Uso de eventos asociados a botones.
* Validación de datos mediante la función `EsNumero`.
* Procedimiento `Iniciador` para almacenar valores ingresados.
* Manejo de errores en divisiones entre cero.
* Resultados mostrados dinámicamente en pantalla.

## Funcionamiento

1. El usuario ingresa dos números en los cuadros de texto.
2. Selecciona una operación matemática.
3. El sistema valida que ambos valores sean numéricos.
4. Se ejecuta la operación correspondiente.
5. El resultado se muestra en pantalla.

---

# Tecnologías Utilizadas

* Microsoft Excel
* VBA (Visual Basic for Applications)
* Microsoft Visual Studio
* Visual Basic
* Windows Forms

---

# Validaciones Implementadas

El proyecto incorpora validaciones para mejorar el funcionamiento del programa:

* Verificación de datos numéricos.
* Prevención de divisiones entre cero.
* Mensajes de error en entradas inválidas.

---
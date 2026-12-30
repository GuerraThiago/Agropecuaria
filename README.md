# Agropecuaria: gestión de personal y liquidación de jornales

Aplicación de escritorio para registrar empleados, horas trabajadas, faltas, extras y adelantos, calcular el total a cobrar e imprimir el comprobante. Nació en mis pasantías de 2025 en una empresa agropecuaria, en un trabajo en equipo con un compañero de curso.

"Agropecuaria" es un nombre genérico. Todos los datos de este repositorio son inventados.

> **Estado: primera versión.** Funciona con datos de ejemplo, pero no está lista para usarse con datos reales. Las mejoras previstas están en [Próxima versión](#próxima-versión).

![Liquidación con datos de ejemplo](docs/capturas/04-liquidacion.png)

## El problema

Las horas y los sueldos se llevaban en papel y en una planilla de Excel que se había vuelto muy larga. La carga era lenta y se producían errores de cálculo. El sistema busca reemplazar ambos, agilizar la carga y calcular el sueldo de forma automática.

## Mi rol

- Analicé el proceso que se quería mejorar y los problemas a resolver.
- Diseñé la base de datos a partir de la información relevada.
- Definí los formularios junto con mi compañero y un profesor.
- Desarrollé el sistema en equipo con mi compañero. El cálculo del sueldo se basó en lo que pidió la empresa.

El sistema se terminó durante las pasantías; no sé si la empresa llegó a implementarlo. Esta versión agrega correcciones y mejoras posteriores.

## Funciones

| Pantalla | Qué permite |
|---|---|
| Empleados | Alta, edición, baja y búsqueda. Asigna puesto, campo y forma de cobro. |
| Campos y puestos | Alta, edición, baja y búsqueda. Cada puesto tiene su jornal. |
| Registro de horas | Jornada completa o media, horas extra, fecha y campo. |
| Faltas | Fecha, motivo y si está justificada. |
| Extras | Viático, nafta y pulverizadora. |
| Adelantos | Préstamos, adelantos y transferencias. |
| Liquidación de sueldo | Calcula el total y muestra la vista previa del comprobante, para un empleado o para todos. |

## Cómo se calcula la liquidación

```
valor hora  = jornal / 8
jornadas    = horas de jornada × valor hora
horas extra = horas extra × valor hora × 1,5
presentismo = jornadas × 5 %   (sin faltas injustificadas)
total       = jornadas + horas extra + presentismo + extras − adelantos
```

- **Período:** cada empleado cobra por quincena o por mes. La primera quincena va del 1 al 15, y la segunda, del 16 al último día del mes.
- **Jornadas:** una completa cuenta 8 horas y una media, 4.
- **Extras y adelantos:** se asignan a una quincena o al mes, para que no se cuenten dos veces.
- **Presentismo:** una falta injustificada en el período lo quita entero. El porcentaje se guarda con su fecha de vigencia.

El comprobante es interno y no reemplaza un recibo de sueldo legal.

![Vista previa del comprobante](docs/capturas/06-comprobante.png)

## Herramientas

- C# y Windows Forms, sobre .NET Framework 4.8
- SQL Server Express, con acceso por ADO.NET
- Visual Studio y SQL Server Management Studio

## Cómo ejecutarlo

1. Abre `base-de-datos/agropecuaria.sql` en SQL Server Management Studio y ejecútalo. Crea la base `Agropecuaria` con datos de ejemplo.
2. Si tu instancia no es `.\SQLEXPRESS`, cambia la conexión en `App.config`.
3. Abre `Agropecuaria.sln` en Visual Studio y ejecuta el proyecto.

Para probarlo, abre **Liquidar sueldo**, elige el 20/12/2026 y el legajo 1001. El total debe dar 88.400,00.

Se probó con SQL Server 2008 R2 Express. No se probó la impresión en papel.

## Próxima versión

- Inicio de sesión con roles y registro de cambios.
- Cierre de período: hoy la liquidación no se guarda, y cambiar un jornal modifica el cálculo de meses anteriores.
- Cuenta de base de datos con permisos limitados.
- Protección de los datos personales, que hoy se guardan sin cifrar.
- Pruebas con una versión de SQL Server con soporte.
- Pantalla para cambiar el porcentaje de presentismo.

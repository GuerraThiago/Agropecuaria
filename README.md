# Agropecuaria: gestión de personal y liquidación de jornales

Aplicación de escritorio para registrar empleados, horas trabajadas, faltas, extras y adelantos, calcular el total a cobrar e imprimir el comprobante. Nació en mis pasantías de 2025 en una empresa agropecuaria, en un trabajo en equipo con un compañero de curso.

"Agropecuaria" es un nombre genérico. Todos los datos de este repositorio son inventados.

> **Estado: versión final del proyecto.** Corrige las fallas de la primera versión, que sigue en el [historial](../../commits). Lo que falta para usarla con datos reales está en [Próxima mejora](#próxima-mejora).

![Liquidación con datos de ejemplo](docs/capturas/11-liquidacion.png)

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
| Planilla diaria | Cargar en una sola pantalla la jornada, las horas extra y las faltas de todos los empleados de un campo. |
| Empleados | Alta, edición, baja con fecha y búsqueda. Asigna puesto, campo y forma de cobro. |
| Campos y puestos | Alta, edición y búsqueda. El jornal de cada puesto se guarda con la fecha desde la que rige. |
| Registro de horas | Jornadas y horas extra de un empleado, con búsqueda por mes y año. |
| Faltas | Fecha, motivo y si está justificada. |
| Extras | Viático, nafta, pulverizadora y ajustes de períodos anteriores. |
| Adelantos | Adelantos, transferencias y préstamos, en una o más cuotas. |
| Liquidación de sueldo | Calcula, avisa qué conviene revisar, cierra el período, imprime el comprobante y exporta a Excel. |
| Configuración | Porcentaje de presentismo y años disponibles. |

![Planilla diaria con datos de ejemplo](docs/capturas/03-planilla.png)

## Cómo se calcula la liquidación

```
jornadas    = suma de cada día trabajado × jornal vigente ese día
horas extra = horas extra × (jornal / 8) × 1,5
presentismo = jornadas × 5 %   (sin faltas injustificadas)
total       = jornadas + horas extra + presentismo + extras − descuentos − saldo anterior
```

- **Período:** cada empleado cobra por quincena o por mes. La primera quincena va del 1 al 15, y la segunda, del 16 al último día del mes.
- **Jornadas:** una completa cuenta un día y una media, medio. Se admite una jornada por día, sumando todos los campos.
- **Adelantos mayores que el sueldo:** se paga cero y la diferencia pasa al período siguiente.
- **Presentismo:** una falta injustificada en el período lo quita entero. El porcentaje se guarda con su fecha de vigencia.

### Cierre del período

Mientras está en borrador, la liquidación se calcula con los datos del momento. Al cerrarla se guarda con un número y sus importes ya no cambian, aunque después cambie el jornal. La base tampoco deja modificar las jornadas, faltas, extras ni adelantos de ese período.

Una liquidación cerrada se puede anular para corregirla. Una pagada, no: la corrección se carga como ajuste en el período siguiente.

El comprobante es interno y no reemplaza un recibo de sueldo legal. El sistema no calcula aportes, aguinaldo ni vacaciones, y paga todas las horas extra con un 50 % de recargo.

![Comprobante de una liquidación cerrada](docs/capturas/13-comprobante.png)

## Herramientas

- C# y Windows Forms, sobre .NET Framework 4.8
- SQL Server Express, con acceso por ADO.NET
- Visual Studio y SQL Server Management Studio

## Cómo ejecutarlo

1. Abre `base-de-datos/agropecuaria.sql` en SQL Server Management Studio y ejecútalo. Crea la base `Agropecuaria` con datos de ejemplo.
2. Si tu instancia no es `.\SQLEXPRESS`, cambia la conexión en `App.config`.
3. Abre `Agropecuaria.sln` en Visual Studio y ejecuta el proyecto `Agropecuaria`.

Si ya tenías la base de la primera versión, haz una copia de seguridad y ejecuta `base-de-datos/actualizar-base.sql`. Conserva los datos.

Para probarlo, abre **Liquidar sueldo**, elige el 20/12/2026 y el legajo 1001. El total debe dar 88.400,00.

## Pruebas

El proyecto `Pruebas` comprueba el cálculo, las reglas de la base y las pantallas con los datos de ejemplo. Cada prueba con base se deshace al terminar.

```
Pruebas.exe                  cálculo y lectura de importes
Pruebas.exe base             además, las reglas de la base
Pruebas.exe base capturas    además, abre las pantallas y guarda sus imágenes en esa carpeta
```

GitHub las ejecuta en Windows con cada cambio.

## Próxima mejora

- Inicio de sesión con roles y registro de cambios.
- Cuenta de base de datos con permisos limitados.
- Protección de los datos personales, que hoy se guardan sin cifrar.
- Separar las pantallas del acceso a datos.

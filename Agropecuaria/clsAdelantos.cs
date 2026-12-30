using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agropecuaria
{
    class clsAdelantos
    {
        public int COD_DESCUENTOS { set; get; }
        public decimal PRESTAMOS { set; get; }
        public decimal ADELANTOS { set; get; }
        public decimal TRANSFERENCIA { set; get; }
        // Solo si es la cuota de un préstamo; 0 si no
        public int COD_PRESTAMO { set; get; }
        public DateTime FECHA { set; get; }
        public string MES { set; get; }
        public int COD_MESES { set; get; }
        // 0 = mensual, 1 = primera quincena, 2 = segunda quincena
        public int PERIODO { set; get; }
        public int COD_AÑOS { set; get; }
        public int AÑOS { set; get; }
        public int COD_EMPLEADOS { set; get; }

        // Agrega el descuento, o guarda los cambios si ya existía
        public void Guardar()
        {
            clsMetodos.EnTransaccion(() =>
            {
                var parametros = new[]
                {
                    clsMetodos.Par("@prestamo", PRESTAMOS),
                    clsMetodos.Par("@adelanto", ADELANTOS),
                    clsMetodos.Par("@transferencia", TRANSFERENCIA),
                    clsMetodos.Par("@fecha", FECHA),
                    clsMetodos.Par("@anio", COD_AÑOS),
                    clsMetodos.Par("@mes", COD_MESES),
                    clsMetodos.Par("@periodo", PERIODO),
                    clsMetodos.Par("@emp", COD_EMPLEADOS),
                    clsMetodos.Par("@cod", COD_DESCUENTOS)
                };
                if (COD_DESCUENTOS == 0)
                {
                    COD_DESCUENTOS = clsMetodos.Insertar(
                        "insert into DESCUENTOS (PRESTAMOS, ADELANTOS, TRANSFERENCIA, FECHA, COD_AÑOS, COD_MESES, PERIODO, COD_EMPLEADOS)"
                        + " values (@prestamo, @adelanto, @transferencia, @fecha, @anio, @mes, @periodo, @emp)", parametros);
                }
                else
                {
                    clsMetodos.Ejecutar(
                        "update DESCUENTOS set PRESTAMOS = @prestamo, ADELANTOS = @adelanto, TRANSFERENCIA = @transferencia, FECHA = @fecha,"
                        + " COD_AÑOS = @anio, COD_MESES = @mes, PERIODO = @periodo where COD_DESCUENTOS = @cod", parametros);
                    ActualizarPrestamo(COD_PRESTAMO);
                }
            });
        }

        // Reparte el préstamo en cuotas, una por período de pago a partir del elegido.
        // Si además hay un adelanto o una transferencia, van con la primera cuota.
        public void AltaEnCuotas(int cantidad)
        {
            clsMetodos.EnTransaccion(() =>
            {
                decimal[] cuotas = clsCalculo.Cuotas(PRESTAMOS, cantidad);
                COD_PRESTAMO = clsMetodos.Insertar("insert into PRESTAMO (COD_EMPLEADOS, FECHA, IMPORTE, CUOTAS) values (@emp, @fecha, @importe, @cuotas)",
                    clsMetodos.Par("@emp", COD_EMPLEADOS), clsMetodos.Par("@fecha", FECHA),
                    clsMetodos.Par("@importe", PRESTAMOS), clsMetodos.Par("@cuotas", cantidad));

                int año = clsMetodos.Entero(clsMetodos.GetSql("select AÑOS from AÑOS where COD_AÑOS = @cod", clsMetodos.Par("@cod", COD_AÑOS)).Rows[0][0]);
                clsPeriodo periodo = clsPeriodo.DelEmpleado(COD_EMPLEADOS, clsPeriodo.PrimerDia(año, COD_MESES, PERIODO));
                for (int i = 0; i < cantidad; i++)
                {
                    clsMetodos.AsegurarAño(periodo.Desde.Year);
                    int codigo = clsMetodos.Insertar(
                        "insert into DESCUENTOS (PRESTAMOS, ADELANTOS, TRANSFERENCIA, FECHA, COD_AÑOS, COD_MESES, PERIODO, COD_EMPLEADOS, COD_PRESTAMO, CUOTA)"
                        + " select @cuota, @adelanto, @transferencia, @fecha, COD_AÑOS, @mes, @periodo, @emp, @prestamo, @numero from AÑOS where AÑOS = @anio",
                        clsMetodos.Par("@cuota", cuotas[i]),
                        clsMetodos.Par("@adelanto", i == 0 ? ADELANTOS : 0),
                        clsMetodos.Par("@transferencia", i == 0 ? TRANSFERENCIA : 0),
                        clsMetodos.Par("@fecha", FECHA),
                        clsMetodos.Par("@mes", periodo.Desde.Month),
                        clsMetodos.Par("@periodo", periodo.Codigo),
                        clsMetodos.Par("@emp", COD_EMPLEADOS),
                        clsMetodos.Par("@prestamo", COD_PRESTAMO),
                        clsMetodos.Par("@numero", i + 1),
                        clsMetodos.Par("@anio", periodo.Desde.Year));
                    if (i == 0)
                    {
                        COD_DESCUENTOS = codigo;
                    }
                    periodo = periodo.Siguiente(COD_EMPLEADOS);
                }
            });
        }

        // Borra el descuento. Con todasLasCuotas borra también las demás cuotas que no estén en un período cerrado.
        public void Borrar(bool todasLasCuotas)
        {
            clsMetodos.EnTransaccion(() =>
            {
                if (todasLasCuotas)
                {
                    clsMetodos.Ejecutar(
                        "delete from DESCUENTOS where COD_DESCUENTOS in (select COD_DESCUENTOS from Vista_Descuentos where COD_PRESTAMO = @prestamo"
                        + " and dbo.fn_PeriodoCerrado(COD_EMPLEADOS, AÑOS, COD_MESES, PERIODO) = 0)", clsMetodos.Par("@prestamo", COD_PRESTAMO));
                }
                else
                {
                    clsMetodos.Ejecutar("delete from DESCUENTOS where COD_DESCUENTOS = @cod", clsMetodos.Par("@cod", COD_DESCUENTOS));
                }
                ActualizarPrestamo(COD_PRESTAMO);
            });
        }

        // El importe del préstamo es siempre la suma de sus cuotas. Sin cuotas, no hay préstamo.
        private static void ActualizarPrestamo(int codPrestamo)
        {
            if (codPrestamo == 0) return;
            clsMetodos.Ejecutar(
                "if exists (select 1 from DESCUENTOS where COD_PRESTAMO = @cod)"
                + " update PRESTAMO set IMPORTE = (select sum(PRESTAMOS) from DESCUENTOS where COD_PRESTAMO = @cod) where COD_PRESTAMO = @cod"
                + " else delete from PRESTAMO where COD_PRESTAMO = @cod", clsMetodos.Par("@cod", codPrestamo));
        }
    }
}

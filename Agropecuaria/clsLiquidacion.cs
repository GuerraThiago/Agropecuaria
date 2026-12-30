using System;
using System.Data;

namespace Agropecuaria
{
    // Liquidación de un empleado en un período. La usan la pantalla y el recibo impreso,
    // así los dos muestran siempre los mismos importes.
    class clsLiquidacion
    {
        const decimal HorasJornada = 8;
        const decimal RecargoHoraExtra = 1.5m;

        public clsEmpleado Empleado { get; private set; }
        public clsPeriodo Periodo { get; private set; }
        public DataTable Registros { get; private set; }
        public DataTable Extras { get; private set; }
        public DataTable Descuentos { get; private set; }

        public decimal Dias { get; private set; }
        public decimal Horas { get; private set; }
        public decimal HorasExtras { get; private set; }
        public decimal ImporteJornadas { get; private set; }
        public decimal ImporteHorasExtras { get; private set; }
        public decimal TotalExtras { get; private set; }
        public decimal TotalDescuentos { get; private set; }

        public int FaltasInjustificadas { get; private set; }
        public decimal PorcentajePresentismo { get; private set; }
        public decimal Presentismo { get; private set; }

        public decimal Sueldo { get { return ImporteJornadas + ImporteHorasExtras; } }
        public decimal Total { get { return Sueldo + Presentismo + TotalExtras - TotalDescuentos; } }

        public string PresentismoTexto
        {
            get
            {
                if (FaltasInjustificadas > 0)
                {
                    return "Presentismo: No corresponde (" + FaltasInjustificadas
                        + (FaltasInjustificadas == 1 ? " falta injustificada)" : " faltas injustificadas)");
                }
                return Dias == 0
                    ? "Presentismo: No corresponde (sin jornadas en el período)"
                    : "Presentismo: " + PorcentajePresentismo.ToString("0.##") + " % de las jornadas";
            }
        }

        public bool TieneMovimientos
        {
            get { return Registros.Rows.Count + Extras.Rows.Count + Descuentos.Rows.Count > 0; }
        }

        public clsLiquidacion(clsEmpleado empleado, DateTime fecha)
        {
            Empleado = empleado;
            Periodo = new clsPeriodo(fecha, clsPeriodo.FormaCobro(empleado.COD_EMPLEADOS, fecha.Year, fecha.Month));

            Registros = clsMetodos.GetSql(
                "select * from Vista_Registro where COD_EMPLEADOS = @emp and FECHA >= @desde and FECHA < @hasta order by FECHA",
                clsMetodos.Par("@emp", empleado.COD_EMPLEADOS),
                clsMetodos.Par("@desde", Periodo.Desde),
                clsMetodos.Par("@hasta", Periodo.HastaExclusivo));
            Extras = BuscarPorPeriodo("Vista_Extras");
            Descuentos = BuscarPorPeriodo("Vista_Descuentos");
            Calcular();
            CalcularPresentismo();
        }

        // Porcentaje sobre las jornadas del período, sin horas extra ni otros extras.
        // Una sola falta injustificada en el período lo quita entero.
        private void CalcularPresentismo()
        {
            FaltasInjustificadas = clsMetodos.Entero(clsMetodos.GetSql(
                "select count(*) from AUSENCIAS where COD_EMPLEADOS = @emp and JUSTIFICADA = 0 and FECHA >= @desde and FECHA < @hasta",
                clsMetodos.Par("@emp", Empleado.COD_EMPLEADOS),
                clsMetodos.Par("@desde", Periodo.Desde),
                clsMetodos.Par("@hasta", Periodo.HastaExclusivo)).Rows[0][0]);

            // Rige el porcentaje vigente el primer día del período
            DataTable porcentaje = clsMetodos.GetSql(
                "select top (1) PORCENTAJE from PRESENTISMO_PORCENTAJE where DESDE <= @desde order by DESDE desc",
                clsMetodos.Par("@desde", Periodo.Desde));
            PorcentajePresentismo = porcentaje.Rows.Count == 0 ? 0 : clsMetodos.Importe(porcentaje.Rows[0][0]);

            Presentismo = FaltasInjustificadas > 0 ? 0 : Redondear(ImporteJornadas * PorcentajePresentismo / 100);
        }

        // Cada extra o descuento entra en un solo período:
        // el mensual toma todo el mes, y si quedó uno "Mensual" en un mes quincenal, entra en la 2.ª quincena.
        private DataTable BuscarPorPeriodo(string vista)
        {
            return clsMetodos.GetSql(
                "select * from " + vista + " where COD_EMPLEADOS = @emp and AÑOS = @anio and COD_MESES = @mes"
                + " and (@periodo = 0 or PERIODO = @periodo or (@periodo = 2 and PERIODO = 0)) order by FECHA",
                clsMetodos.Par("@emp", Empleado.COD_EMPLEADOS),
                clsMetodos.Par("@anio", Periodo.Desde.Year),
                clsMetodos.Par("@mes", Periodo.Desde.Month),
                clsMetodos.Par("@periodo", Periodo.Codigo));
        }

        private void Calcular()
        {
            foreach (DataRow row in Registros.Rows)
            {
                // Jornada completa = 1 día; media jornada = medio día
                Dias += Convert.ToBoolean(row["JORNADA_COMPLETA"]) ? 1m : 0.5m;
                HorasExtras += clsMetodos.Importe(row["HORAS_EXTRAS"]);
            }
            Horas = Dias * HorasJornada;
            ImporteJornadas = Redondear(Dias * Empleado.JORNAL);
            ImporteHorasExtras = Redondear(HorasExtras * Empleado.JORNAL / HorasJornada * RecargoHoraExtra);

            foreach (DataRow row in Extras.Rows)
            {
                TotalExtras += clsMetodos.Importe(row["VIATICO"]) + clsMetodos.Importe(row["NAFTA"]) + clsMetodos.Importe(row["PULVERIZADORA"]);
            }
            foreach (DataRow row in Descuentos.Rows)
            {
                TotalDescuentos += clsMetodos.Importe(row["ADELANTOS"]) + clsMetodos.Importe(row["PRESTAMOS"]) + clsMetodos.Importe(row["TRANSFERENCIA"]);
            }
        }

        private static decimal Redondear(decimal importe)
        {
            return Math.Round(importe, 2, MidpointRounding.AwayFromZero);
        }
    }
}
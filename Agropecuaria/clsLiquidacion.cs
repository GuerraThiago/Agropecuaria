using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Agropecuaria
{
    // Liquidación de un empleado en un período. La usan la pantalla, el comprobante y la planilla de Excel,
    // así todos muestran los mismos importes.
    // Mientras está en borrador se calcula con los datos del momento. Al cerrarla se guarda con un número,
    // y desde entonces se leen los importes guardados: ningún cambio posterior la modifica.
    class clsLiquidacion
    {
        // Límites de horas extra de la Ley 26.727 de trabajo agrario. Solo se avisa.
        public const decimal MaxHorasExtrasMes = 30;
        public const decimal MaxHorasExtrasAño = 200;

        public clsEmpleado Empleado { get; private set; }
        public clsPeriodo Periodo { get; private set; }
        public DataTable Registros { get; private set; }
        public DataTable Extras { get; private set; }
        public DataTable Descuentos { get; private set; }

        // 0 = borrador
        public int Numero { get; private set; }
        // "" = borrador, C = cerrada, P = pagada
        public string Estado { get; private set; }
        public DateTime FechaEmision { get; private set; }
        public DateTime FechaPago { get; private set; }

        public string Puesto { get; private set; }
        public string Jornal { get; private set; }
        public int FaltasInjustificadas { get; private set; }
        public clsCalculo Cuenta { get; private set; }
        // Situaciones para revisar antes de cerrar
        public List<string> Avisos { get; private set; }
        public List<DateTime> DiasSinCargar { get; private set; }

        public bool Cerrada { get { return Numero > 0; } }
        public decimal Horas { get { return Cuenta.Dias * clsCalculo.HorasJornada; } }
        public decimal Sueldo { get { return Cuenta.ImporteJornadas + Cuenta.ImporteHorasExtras; } }

        public string EstadoTexto
        {
            get
            {
                switch (Estado)
                {
                    case "C": return "Cerrada n.º " + Numero;
                    case "P": return "Pagada el " + FechaPago.ToString("dd/MM/yyyy") + ", n.º " + Numero;
                    default: return "Borrador";
                }
            }
        }

        public string PresentismoTexto
        {
            get
            {
                if (FaltasInjustificadas > 0)
                {
                    return "Presentismo: No corresponde (" + FaltasInjustificadas
                        + (FaltasInjustificadas == 1 ? " falta injustificada)" : " faltas injustificadas)");
                }
                return Cuenta.Dias == 0
                    ? "Presentismo: No corresponde (sin jornadas en el período)"
                    : "Presentismo: " + Cuenta.PorcentajePresentismo.ToString("0.##") + " % de las jornadas";
            }
        }

        public bool TieneMovimientos
        {
            get { return Registros.Rows.Count + Extras.Rows.Count + Descuentos.Rows.Count > 0; }
        }

        public clsLiquidacion(clsEmpleado empleado, DateTime fecha)
        {
            Empleado = empleado;
            Avisos = new List<string>();
            DiasSinCargar = new List<DateTime>();
            Periodo = clsPeriodo.DelEmpleado(empleado.COD_EMPLEADOS, fecha);

            Registros = clsMetodos.GetSql(
                "select v.*, dbo.fn_Jornal(@puesto, v.FECHA) as JORNAL_DIA from Vista_Registro v"
                + " where v.COD_EMPLEADOS = @emp and v.FECHA >= @desde and v.FECHA < @hasta order by v.FECHA",
                ParametrosDePeriodo(clsMetodos.Par("@puesto", empleado.COD_PUESTO)));
            Extras = BuscarPorPeriodo("Vista_Extras");
            Descuentos = BuscarPorPeriodo("Vista_Descuentos");

            DataTable guardada = clsMetodos.GetSql(
                "select * from LIQUIDACION where COD_EMPLEADOS = @emp and DESDE = @desde and ESTADO in ('C', 'P')",
                clsMetodos.Par("@emp", empleado.COD_EMPLEADOS), clsMetodos.Par("@desde", Periodo.Desde));
            if (guardada.Rows.Count > 0)
            {
                Leer(guardada.Rows[0]);
            }
            else
            {
                Calcular();
                Revisar();
            }
        }

        private System.Data.SqlClient.SqlParameter[] ParametrosDePeriodo(params System.Data.SqlClient.SqlParameter[] otros)
        {
            var lista = new List<System.Data.SqlClient.SqlParameter>(otros);
            lista.Add(clsMetodos.Par("@emp", Empleado.COD_EMPLEADOS));
            lista.Add(clsMetodos.Par("@desde", Periodo.Desde));
            lista.Add(clsMetodos.Par("@hasta", Periodo.HastaExclusivo));
            return lista.ToArray();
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

        #region Borrador
        private void Calcular()
        {
            Estado = "";
            Puesto = Empleado.NOMBRE_PUESTO;

            List<clsDiaTrabajado> dias = new List<clsDiaTrabajado>();
            foreach (DataRow row in Registros.Rows)
            {
                dias.Add(new clsDiaTrabajado
                {
                    Fecha = Convert.ToDateTime(row["FECHA"]),
                    Completa = Convert.ToBoolean(row["JORNADA_COMPLETA"]),
                    HorasExtras = clsMetodos.Importe(row["HORAS_EXTRAS"]),
                    Jornal = clsMetodos.Importe(row["JORNAL_DIA"])
                });
            }
            Jornal = TextoJornal(dias);

            FaltasInjustificadas = clsMetodos.Entero(clsMetodos.GetSql(
                "select count(*) from AUSENCIAS where COD_EMPLEADOS = @emp and JUSTIFICADA = 0 and FECHA >= @desde and FECHA < @hasta",
                ParametrosDePeriodo()).Rows[0][0]);

            // Rige el porcentaje vigente el primer día del período
            DataTable porcentaje = clsMetodos.GetSql(
                "select top (1) PORCENTAJE from PRESENTISMO_PORCENTAJE where DESDE <= @desde order by DESDE desc",
                clsMetodos.Par("@desde", Periodo.Desde));

            // Lo que no se pudo descontar en el último período cerrado
            DataTable saldo = clsMetodos.GetSql(
                "select top (1) SALDO_SIGUIENTE from LIQUIDACION where COD_EMPLEADOS = @emp and ESTADO in ('C', 'P') and DESDE < @desde order by DESDE desc",
                clsMetodos.Par("@emp", Empleado.COD_EMPLEADOS), clsMetodos.Par("@desde", Periodo.Desde));

            Cuenta = clsCalculo.Calcular(dias,
                porcentaje.Rows.Count == 0 ? 0 : clsMetodos.Importe(porcentaje.Rows[0][0]),
                FaltasInjustificadas,
                Sumar(Extras, "VIATICO", "NAFTA", "PULVERIZADORA", "AJUSTE"),
                Sumar(Descuentos, "ADELANTOS", "PRESTAMOS", "TRANSFERENCIA"),
                saldo.Rows.Count == 0 ? 0 : clsMetodos.Importe(saldo.Rows[0][0]));
        }

        private static decimal Sumar(DataTable tabla, params string[] columnas)
        {
            decimal suma = 0;
            foreach (DataRow row in tabla.Rows)
            {
                foreach (string columna in columnas)
                {
                    suma += clsMetodos.Importe(row[columna]);
                }
            }
            return suma;
        }

        // "8.000,00", o "8.000,00 y 9.000,00 desde el 20/12" si el jornal cambió dentro del período
        private string TextoJornal(List<clsDiaTrabajado> dias)
        {
            if (dias.Count == 0)
            {
                return clsMetodos.Mostrar(Empleado.JORNAL);
            }
            StringBuilder texto = new StringBuilder(clsMetodos.Mostrar(dias[0].Jornal));
            for (int i = 1; i < dias.Count; i++)
            {
                if (dias[i].Jornal != dias[i - 1].Jornal)
                {
                    texto.Append("; desde el " + dias[i].Fecha.ToString("dd/MM") + ", " + clsMetodos.Mostrar(dias[i].Jornal));
                }
            }
            return texto.Length <= 200 ? texto.ToString() : "Varios en el período";
        }

        private void Revisar()
        {
            object pendiente = clsMetodos.GetSql("select dbo.fn_PrimerPendiente(@emp, @desde)",
                clsMetodos.Par("@emp", Empleado.COD_EMPLEADOS), clsMetodos.Par("@desde", Periodo.Desde)).Rows[0][0];
            if (pendiente != DBNull.Value)
            {
                Avisos.Add("Hay períodos anteriores sin cerrar desde el " + Convert.ToDateTime(pendiente).ToString("dd/MM/yyyy") + ". Su saldo puede cambiar este total.");
            }

            // Días sin jornada ni falta, mientras el empleado estuvo activo
            HashSet<DateTime> cargados = new HashSet<DateTime>();
            foreach (DataRow row in clsMetodos.GetSql(
                "select FECHA from REGISTRO where COD_EMPLEADOS = @emp and FECHA >= @desde and FECHA < @hasta"
                + " union select FECHA from AUSENCIAS where COD_EMPLEADOS = @emp and FECHA >= @desde and FECHA < @hasta",
                ParametrosDePeriodo()).Rows)
            {
                cargados.Add(Convert.ToDateTime(row[0]));
            }
            DateTime desde = Empleado.FECHA_INGRESO > Periodo.Desde ? Empleado.FECHA_INGRESO : Periodo.Desde;
            DateTime hasta = Empleado.FECHA_BAJA.HasValue && Empleado.FECHA_BAJA.Value < Periodo.Hasta ? Empleado.FECHA_BAJA.Value : Periodo.Hasta;
            DiasSinCargar = clsCalculo.DiasSinCargar(desde, hasta, DateTime.Today, cargados);
            if (DiasSinCargar.Count > 0)
            {
                Avisos.Add((DiasSinCargar.Count == 1 ? "Falta cargar 1 día: " : "Faltan cargar " + DiasSinCargar.Count + " días: ")
                    + string.Join(", ", DiasSinCargar.ConvertAll(d => d.ToString("dd/MM"))) + ".");
            }

            if (Cuenta.SaldoSiguiente > 0)
            {
                Avisos.Add("Los descuentos superan lo ganado. Pasan " + clsMetodos.Mostrar(Cuenta.SaldoSiguiente) + " al período siguiente.");
            }

            Avisos.AddRange(AvisosHorasExtras(Empleado.COD_EMPLEADOS, Periodo.Hasta));

            if (Periodo.Hasta > DateTime.Today)
            {
                Avisos.Add("El período todavía no terminó.");
            }
        }
        #endregion

        // Controla el total del mes y del año hasta el final del mes de esa fecha
        public static List<string> AvisosHorasExtras(int codEmpleado, DateTime fecha)
        {
            List<string> avisos = new List<string>();
            DataRow horas = clsMetodos.GetSql(
                "select isnull(sum(case when COD_MESES = @mes then HORAS_EXTRAS end), 0), isnull(sum(HORAS_EXTRAS), 0)"
                + " from REGISTRO where COD_EMPLEADOS = @emp and AÑO = @anio and COD_MESES <= @mes",
                clsMetodos.Par("@emp", codEmpleado), clsMetodos.Par("@anio", fecha.Year), clsMetodos.Par("@mes", fecha.Month)).Rows[0];
            decimal mes = clsMetodos.Importe(horas[0]);
            decimal año = clsMetodos.Importe(horas[1]);
            if (mes > MaxHorasExtrasMes)
            {
                avisos.Add("Tiene " + mes.ToString("0.##") + " horas extra en " + fecha.ToString("MM/yyyy") + "; el máximo legal es " + MaxHorasExtrasMes + " por mes.");
            }
            if (año > MaxHorasExtrasAño)
            {
                avisos.Add("Tiene " + año.ToString("0.##") + " horas extra en " + fecha.Year + "; el máximo legal es " + MaxHorasExtrasAño + " por año.");
            }
            return avisos;
        }

        #region Cierre, pago y anulación
        private void Leer(DataRow row)
        {
            Numero = Convert.ToInt32(row["NUMERO"]);
            Estado = Convert.ToString(row["ESTADO"]);
            FechaEmision = Convert.ToDateTime(row["FECHA_EMISION"]);
            FechaPago = row["FECHA_PAGO"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["FECHA_PAGO"]);
            Empleado.LEGAJO = Convert.ToInt32(row["LEGAJO"]);
            Empleado.APELLIDO = Convert.ToString(row["APELLIDO"]);
            Empleado.NOMBRE = Convert.ToString(row["NOMBRE"]);
            Puesto = Convert.ToString(row["PUESTO"]);
            Jornal = Convert.ToString(row["JORNAL"]);
            FaltasInjustificadas = Convert.ToInt32(row["FALTAS_INJUSTIFICADAS"]);
            Cuenta = new clsCalculo
            {
                Dias = clsMetodos.Importe(row["DIAS"]),
                HorasExtras = clsMetodos.Importe(row["HORAS_EXTRAS"]),
                ImporteJornadas = clsMetodos.Importe(row["IMPORTE_JORNADAS"]),
                ImporteHorasExtras = clsMetodos.Importe(row["IMPORTE_HORAS_EXTRAS"]),
                PorcentajePresentismo = clsMetodos.Importe(row["PORCENTAJE_PRESENTISMO"]),
                Presentismo = clsMetodos.Importe(row["PRESENTISMO"]),
                TotalExtras = clsMetodos.Importe(row["EXTRAS"]),
                TotalDescuentos = clsMetodos.Importe(row["DESCUENTOS"]),
                SaldoAnterior = clsMetodos.Importe(row["SALDO_ANTERIOR"]),
                Total = clsMetodos.Importe(row["TOTAL"]),
                SaldoSiguiente = clsMetodos.Importe(row["SALDO_SIGUIENTE"])
            };
        }

        // Calcula con los datos del momento y guarda la liquidación. La base rechaza el cierre si ya estaba
        // cerrada o si hay un período anterior sin cerrar.
        // Si se indica la que se mostró en pantalla y el cálculo cambió, no la cierra.
        public static int Cerrar(clsEmpleado empleado, DateTime fecha, clsLiquidacion vista = null)
        {
            int numero = 0;
            clsMetodos.EnTransaccion(() =>
            {
                clsLiquidacion liq = new clsLiquidacion(empleado, fecha);
                if (liq.Cerrada)
                {
                    throw new clsAvisoException("Ese período ya está cerrado.");
                }
                if (!liq.TieneMovimientos)
                {
                    throw new clsAvisoException("No hay movimientos para liquidar en ese período.");
                }
                if (vista != null && (vista.Cuenta.Total != liq.Cuenta.Total || vista.Cuenta.SaldoSiguiente != liq.Cuenta.SaldoSiguiente))
                {
                    throw new clsAvisoException("Los datos cambiaron mientras los revisaba. Controle el total nuevo y vuelva a cerrar.");
                }
                numero = clsMetodos.Entero(clsMetodos.GetSql("select isnull(max(NUMERO), 0) + 1 from LIQUIDACION with (updlock, holdlock)").Rows[0][0]);
                clsMetodos.Ejecutar(
                    "insert into LIQUIDACION (NUMERO, COD_EMPLEADOS, DESDE, HASTA, PERIODO, ESTADO, LEGAJO, APELLIDO, NOMBRE, PUESTO, JORNAL, DIAS,"
                    + " HORAS_EXTRAS, IMPORTE_JORNADAS, IMPORTE_HORAS_EXTRAS, FALTAS_INJUSTIFICADAS, PORCENTAJE_PRESENTISMO, PRESENTISMO,"
                    + " EXTRAS, DESCUENTOS, SALDO_ANTERIOR, TOTAL, SALDO_SIGUIENTE)"
                    + " values (@numero, @emp, @desde, @hasta, @periodo, 'C', @legajo, @apellido, @nombre, @puesto, @jornal, @dias,"
                    + " @horas, @impjornadas, @imphoras, @faltas, @porcentaje, @presentismo, @extras, @descuentos, @anterior, @total, @siguiente)",
                    clsMetodos.Par("@numero", numero),
                    clsMetodos.Par("@emp", empleado.COD_EMPLEADOS),
                    clsMetodos.Par("@desde", liq.Periodo.Desde),
                    clsMetodos.Par("@hasta", liq.Periodo.Hasta),
                    clsMetodos.Par("@periodo", liq.Periodo.Codigo),
                    clsMetodos.Par("@legajo", empleado.LEGAJO),
                    clsMetodos.Par("@apellido", empleado.APELLIDO),
                    clsMetodos.Par("@nombre", empleado.NOMBRE),
                    clsMetodos.Par("@puesto", liq.Puesto),
                    clsMetodos.Par("@jornal", liq.Jornal),
                    clsMetodos.Par("@dias", liq.Cuenta.Dias),
                    clsMetodos.Par("@horas", liq.Cuenta.HorasExtras),
                    clsMetodos.Par("@impjornadas", liq.Cuenta.ImporteJornadas),
                    clsMetodos.Par("@imphoras", liq.Cuenta.ImporteHorasExtras),
                    clsMetodos.Par("@faltas", liq.FaltasInjustificadas),
                    clsMetodos.Par("@porcentaje", liq.Cuenta.PorcentajePresentismo),
                    clsMetodos.Par("@presentismo", liq.Cuenta.Presentismo),
                    clsMetodos.Par("@extras", liq.Cuenta.TotalExtras),
                    clsMetodos.Par("@descuentos", liq.Cuenta.TotalDescuentos),
                    clsMetodos.Par("@anterior", liq.Cuenta.SaldoAnterior),
                    clsMetodos.Par("@total", liq.Cuenta.Total),
                    clsMetodos.Par("@siguiente", liq.Cuenta.SaldoSiguiente));
            });
            return numero;
        }

        // Un período pagado ya no se puede anular
        public static void Pagar(int numero, DateTime fecha)
        {
            clsMetodos.Ejecutar("update LIQUIDACION set ESTADO = 'P', FECHA_PAGO = @fecha where NUMERO = @numero",
                clsMetodos.Par("@fecha", fecha), clsMetodos.Par("@numero", numero));
        }

        // El período vuelve a quedar abierto. El número anulado se conserva y no se usa de nuevo.
        public static void Anular(int numero)
        {
            clsMetodos.Ejecutar("update LIQUIDACION set ESTADO = 'A', FECHA_PAGO = null where NUMERO = @numero", clsMetodos.Par("@numero", numero));
        }
        #endregion
    }
}

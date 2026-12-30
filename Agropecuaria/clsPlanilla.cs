using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Agropecuaria
{
    // Planilla diaria: la jornada, las horas extra y las faltas de todos los empleados de un campo en un día
    static class clsPlanilla
    {
        public const string SinCargar = "";
        public const string Completa = "C";
        public const string Media = "M";
        public const string FaltaJustificada = "FJ";
        public const string FaltaInjustificada = "FI";
        public const string MediaFaltaJustificada = "M-FJ";
        public const string MediaFaltaInjustificada = "M-FI";

        // Opciones de la columna "Jornada"
        public static DataTable Opciones()
        {
            DataTable t = new DataTable();
            t.Columns.Add("CODIGO", typeof(string));
            t.Columns.Add("NOMBRE", typeof(string));
            t.Rows.Add(SinCargar, "Sin cargar");
            t.Rows.Add(Completa, "Completa");
            t.Rows.Add(Media, "Media");
            t.Rows.Add(FaltaJustificada, "Falta justificada");
            t.Rows.Add(FaltaInjustificada, "Falta injustificada");
            t.Rows.Add(MediaFaltaJustificada, "Media y falta justificada");
            t.Rows.Add(MediaFaltaInjustificada, "Media y falta injustificada");
            return t;
        }

        // Empleados activos ese día: los que tienen ese campo como habitual o ya trabajaron allí.
        // Con todos = true se agregan los demás.
        public static DataTable Cargar(DateTime fecha, int codCampo, bool todos)
        {
            DataTable t = clsMetodos.GetSql(
                "select e.COD_EMPLEADOS, e.LEGAJO, e.APELLIDO + ', ' + e.NOMBRE as EMPLEADO,"
                + " case when r.COD_REGISTRO is null then '' when r.JORNADA_COMPLETA = 1 then 'C' else 'M' end"
                + "   + case when r.COD_REGISTRO is not null and a.COD_AUSENCIAS is not null then '-' else '' end"
                + "   + case when a.COD_AUSENCIAS is null then '' when a.JUSTIFICADA = 1 then 'FJ' else 'FI' end as JORNADA,"
                + " isnull(r.HORAS_EXTRAS, 0) as HORAS, isnull(a.MOTIVO, '') as MOTIVO,"
                + " case when dbo.fn_FechaCerrada(e.COD_EMPLEADOS, @fecha) = 1 then 'Período cerrado. ' else '' end"
                + "   + isnull((select top (1) 'También en ' + o.NOMBRE_CAMPO + case when o.JORNADA_COMPLETA = 1 then ' (completa).' else ' (media).' end"
                + "             from Vista_Registro o where o.COD_EMPLEADOS = e.COD_EMPLEADOS and o.FECHA = @fecha and o.COD_CAMPO <> @campo), '') as NOTA,"
                + " dbo.fn_FechaCerrada(e.COD_EMPLEADOS, @fecha) as CERRADO"
                + " from Vista_Empleados e"
                + " left join REGISTRO r on r.COD_EMPLEADOS = e.COD_EMPLEADOS and r.FECHA = @fecha and r.COD_CAMPO = @campo"
                + " left join AUSENCIAS a on a.COD_EMPLEADOS = e.COD_EMPLEADOS and a.FECHA = @fecha"
                + " where e.FECHA_INGRESO <= @fecha and (e.FECHA_BAJA is null or e.FECHA_BAJA >= @fecha)"
                + "   and (@todos = 1 or e.COD_CAMPO = @campo or r.COD_REGISTRO is not null)"
                + " order by e.APELLIDO, e.NOMBRE",
                clsMetodos.Par("@fecha", fecha), clsMetodos.Par("@campo", codCampo), clsMetodos.Par("@todos", todos));
            t.AcceptChanges(); // desde acá, las filas modificadas son las que cambió el usuario
            return t;
        }

        // Guarda solo las filas que cambiaron. Si una no se puede guardar, no se guarda ninguna.
        public static int Guardar(DateTime fecha, int codCampo, DataTable planilla)
        {
            int guardadas = 0;
            clsMetodos.EnTransaccion(() =>
            {
                foreach (DataRow fila in planilla.Rows)
                {
                    if (fila.RowState != DataRowState.Modified) continue;
                    try
                    {
                        GuardarFila(fecha, codCampo, fila);
                        guardadas++;
                    }
                    catch (SqlException ex)
                    {
                        throw new clsAvisoException(fila["EMPLEADO"] + ": " + clsMetodos.MensajeDeError(ex) + "\n\nNo se guardó ningún cambio.");
                    }
                }
            });
            planilla.AcceptChanges();
            return guardadas;
        }

        private static void GuardarFila(DateTime fecha, int codCampo, DataRow fila)
        {
            string jornada = Convert.ToString(fila["JORNADA"]);
            decimal horas = clsMetodos.Importe(fila["HORAS"]);
            bool trabajo = jornada.StartsWith("C") || jornada.StartsWith("M");
            bool falta = jornada.EndsWith("FJ") || jornada.EndsWith("FI");
            if (!trabajo && horas > 0)
            {
                throw new clsAvisoException(fila["EMPLEADO"] + ": para cargar horas extra, elija una jornada completa o media.\n\nNo se guardó ningún cambio.");
            }

            string motivo = Convert.ToString(fila["MOTIVO"]).Trim();
            if (!falta && motivo != "" && motivo != Convert.ToString(fila["MOTIVO", DataRowVersion.Original]))
            {
                throw new clsAvisoException(fila["EMPLEADO"] + ": escribió un motivo, pero no eligió una falta.\n\nNo se guardó ningún cambio.");
            }

            List<SqlParameter> p = new List<SqlParameter>
            {
                clsMetodos.Par("@emp", fila["COD_EMPLEADOS"]),
                clsMetodos.Par("@campo", codCampo),
                clsMetodos.Par("@fecha", fecha),
                clsMetodos.Par("@completa", jornada == Completa),
                clsMetodos.Par("@horas", horas),
                clsMetodos.Par("@justificada", jornada.EndsWith("FJ")),
                clsMetodos.Par("@motivo", motivo)
            };
            // Primero se quita lo que sobra: un día no puede tener a la vez falta y jornada completa
            string sql = "set nocount on;";
            if (!trabajo) sql += " delete from REGISTRO where COD_EMPLEADOS = @emp and FECHA = @fecha and COD_CAMPO = @campo;";
            if (!falta) sql += " delete from AUSENCIAS where COD_EMPLEADOS = @emp and FECHA = @fecha;";
            if (trabajo)
            {
                sql += " update REGISTRO set JORNADA_COMPLETA = @completa, HORAS_EXTRAS = @horas where COD_EMPLEADOS = @emp and FECHA = @fecha and COD_CAMPO = @campo;"
                    + " if @@ROWCOUNT = 0 insert into REGISTRO (COD_EMPLEADOS, COD_CAMPO, FECHA, JORNADA_COMPLETA, HORAS_EXTRAS) values (@emp, @campo, @fecha, @completa, @horas);";
            }
            if (falta)
            {
                sql += " update AUSENCIAS set JUSTIFICADA = @justificada, MOTIVO = nullif(@motivo, '') where COD_EMPLEADOS = @emp and FECHA = @fecha;"
                    + " if @@ROWCOUNT = 0 insert into AUSENCIAS (COD_EMPLEADOS, FECHA, JUSTIFICADA, MOTIVO) values (@emp, @fecha, @justificada, nullif(@motivo, ''));";
            }
            clsMetodos.Ejecutar(sql, p.ToArray());
        }
    }
}

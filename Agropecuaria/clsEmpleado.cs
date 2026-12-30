using System;
using System.Windows.Forms;

namespace Agropecuaria
{
    class clsEmpleado
    {
        public string NOMBRE { set; get; }
        public string APELLIDO { set; get; }
        public int LEGAJO { set; get; }
        public int COD_EMPLEADOS { set; get; }
        public string NOMBRE_PUESTO { set; get; }
        public decimal JORNAL { set; get; }
        public string UBICACION { set; get; }
        public string NOMBRE_CAMPO { set; get; }
        public string TELEFONO { set; get; }
        public string DNI { set; get; }
        public string DIRECCION { set; get; }
        public int COD_PUESTO { set; get; }
        // 0 = sin campo asignado
        public int COD_CAMPO { set; get; }
        // Q = quincenal, M = mensual
        public string FORMA_COBRO { set; get; }
        // true = corrige un error y rige desde este mes; false = cambio normal
        public bool CORREGIR_FORMA_COBRO { set; get; }
        public DateTime FECHA_INGRESO { set; get; }
        // Último día trabajado; null mientras está activo
        public DateTime? FECHA_BAJA { set; get; }

        #region Guardar y borrar
        // Asigna el campo habitual y la forma de cobro. Se usa dentro de la transacción de Alta y Modificar.
        const string sqlCampoYCobro =
            " if @campo = 0"
            + "   delete from INTERMEDIO where COD_EMPLEADOS = @emp;"
            + " else begin"
            + "   update INTERMEDIO set COD_CAMPO = @campo where COD_EMPLEADOS = @emp;"
            + "   if @@ROWCOUNT = 0 insert into INTERMEDIO (COD_EMPLEADOS, COD_CAMPO) values (@emp, @campo);"
            + " end;"
            + " exec dbo.usp_CambiarFormaCobro @emp, @forma, null, @corregir;"
            + " commit;";

        // Todo o nada: si algo falla, no queda un empleado a medio guardar
        public void Alta()
        {
            var t = clsMetodos.GetSql(
                "set nocount on; set xact_abort on; declare @emp int; begin tran;"
                + " insert into EMPLEADOS (NOMBRE, APELLIDO, COD_PUESTO, LEGAJO, TELEFONO, DNI, DIRECCION, FECHA_INGRESO, FECHA_BAJA)"
                + " values (@nombre, @apellido, @puesto, @legajo, @telefono, @dni, @direccion, @ingreso, @baja);"
                + " set @emp = SCOPE_IDENTITY();"
                + sqlCampoYCobro
                + " select @emp;", Parametros());
            COD_EMPLEADOS = Convert.ToInt32(t.Rows[0][0]);
        }

        public void Modificar()
        {
            var parametros = new System.Collections.Generic.List<System.Data.SqlClient.SqlParameter>(Parametros());
            parametros.Add(clsMetodos.Par("@emp", COD_EMPLEADOS));
            clsMetodos.Ejecutar(
                "set nocount on; set xact_abort on; begin tran;"
                + " update EMPLEADOS set NOMBRE = @nombre, APELLIDO = @apellido, COD_PUESTO = @puesto, LEGAJO = @legajo,"
                + " TELEFONO = @telefono, DNI = @dni, DIRECCION = @direccion,"
                + " FECHA_INGRESO = @ingreso, FECHA_BAJA = @baja where COD_EMPLEADOS = @emp;"
                + sqlCampoYCobro, parametros.ToArray());
        }

        public static void Borrar(int codEmpleado)
        {
            clsMetodos.Ejecutar(
                "set nocount on; set xact_abort on; begin tran;"
                + " delete from INTERMEDIO where COD_EMPLEADOS = @emp;"
                + " delete from FORMA_COBRO_EMPLEADO where COD_EMPLEADOS = @emp;"
                + " delete from EMPLEADOS where COD_EMPLEADOS = @emp;"
                + " commit;", clsMetodos.Par("@emp", codEmpleado));
        }

        private System.Data.SqlClient.SqlParameter[] Parametros()
        {
            return new[]
            {
                clsMetodos.Par("@nombre", NOMBRE),
                clsMetodos.Par("@apellido", APELLIDO),
                clsMetodos.Par("@puesto", COD_PUESTO),
                clsMetodos.Par("@legajo", LEGAJO),
                clsMetodos.Par("@telefono", TELEFONO),
                clsMetodos.Par("@dni", DNI),
                clsMetodos.Par("@direccion", DIRECCION),
                clsMetodos.Par("@campo", COD_CAMPO),
                clsMetodos.Par("@forma", FORMA_COBRO),
                clsMetodos.Par("@corregir", CORREGIR_FORMA_COBRO),
                clsMetodos.Par("@ingreso", FECHA_INGRESO),
                clsMetodos.Par("@baja", FECHA_BAJA)
            };
        }
        #endregion

        // Lee un empleado de una fila de Vista_Empleados
        public static clsEmpleado DesdeFila(System.Data.DataRow fila)
        {
            return new clsEmpleado
            {
                COD_EMPLEADOS = clsMetodos.Entero(fila["COD_EMPLEADOS"]),
                NOMBRE = Convert.ToString(fila["NOMBRE"]),
                APELLIDO = Convert.ToString(fila["APELLIDO"]),
                LEGAJO = clsMetodos.Entero(fila["LEGAJO"]),
                COD_PUESTO = clsMetodos.Entero(fila["COD_PUESTO"]),
                NOMBRE_PUESTO = Convert.ToString(fila["NOMBRE_PUESTO"]),
                JORNAL = clsMetodos.Importe(fila["JORNAL"]),
                COD_CAMPO = clsMetodos.Entero(fila["COD_CAMPO"]),
                NOMBRE_CAMPO = Convert.ToString(fila["NOMBRE_CAMPO"]),
                UBICACION = Convert.ToString(fila["UBICACION"]),
                TELEFONO = Convert.ToString(fila["TELEFONO"]),
                DNI = Convert.ToString(fila["DNI"]),
                DIRECCION = Convert.ToString(fila["DIRECCION"]),
                FORMA_COBRO = Convert.ToString(fila["FORMA_COBRO"]),
                FECHA_INGRESO = Convert.ToDateTime(fila["FECHA_INGRESO"]),
                FECHA_BAJA = fila["FECHA_BAJA"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(fila["FECHA_BAJA"])
            };
        }

        // Empleado de la fila seleccionada, o null si no hay ninguna
        public static clsEmpleado DesdeGrilla(DataGridView grilla)
        {
            // Uso la fila marcada: durante el evento SelectionChanged, CurrentRow puede ser todavía la anterior
            DataGridViewRow elegida = grilla.SelectedRows.Count > 0 ? grilla.SelectedRows[0] : grilla.CurrentRow;
            System.Data.DataRowView fila = elegida == null ? null : elegida.DataBoundItem as System.Data.DataRowView;
            return fila == null ? null : DesdeFila(fila.Row);
        }
    }
}
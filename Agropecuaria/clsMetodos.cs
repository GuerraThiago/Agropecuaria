using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Agropecuaria
{
    class clsMetodos
    {
        #region Acceso a la base
        // Crea un parámetro para una consulta. Los valores nunca se pegan en el texto del SQL.
        public static SqlParameter Par(string nombre, object valor)
        {
            if (valor is DateTime)
            {
                return new SqlParameter(nombre, SqlDbType.Date) { Value = ((DateTime)valor).Date };
            }
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        // Conexión compartida mientras dura EnTransaccion. Fuera de ella, cada consulta abre la suya.
        private static SqlConnection conexionActual;
        private static SqlTransaction transaccionActual;

        // Ejecuta varias operaciones como una sola: se guardan todas o ninguna.
        // Serializable: nadie puede cambiar lo que se leyó hasta que termina.
        // Con confirmar = false deshace los cambios al final (lo usan las pruebas).
        public static void EnTransaccion(Action accion, bool confirmar = true)
        {
            if (conexionActual != null)
            {
                accion(); // ya hay una transacción abierta: se suma a ella
                return;
            }
            using (SqlConnection con = new SqlConnection(clsGlobales.SqlCadConexion))
            {
                con.Open();
                using (SqlTransaction tran = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    conexionActual = con;
                    transaccionActual = tran;
                    try
                    {
                        accion(); // si falla, al salir del using se deshace todo
                        if (confirmar)
                        {
                            tran.Commit();
                        }
                    }
                    finally
                    {
                        conexionActual = null;
                        transaccionActual = null;
                    }
                }
            }
        }

        // Ejecuta una consulta y devuelve las filas. La conexión se cierra siempre, aunque haya un error.
        public static DataTable GetSql(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection propia = conexionActual == null ? new SqlConnection(clsGlobales.SqlCadConexion) : null)
            using (SqlCommand cmd = new SqlCommand(sql, propia ?? conexionActual, transaccionActual))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parametros);
                DataTable tabla = new DataTable();
                adapter.Fill(tabla);
                return tabla;
            }
        }

        // Ejecuta un insert, update o delete
        public static void Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection propia = conexionActual == null ? new SqlConnection(clsGlobales.SqlCadConexion) : null)
            using (SqlCommand cmd = new SqlCommand(sql, propia ?? conexionActual, transaccionActual))
            {
                cmd.Parameters.AddRange(parametros);
                if (propia != null)
                {
                    propia.Open();
                }
                cmd.ExecuteNonQuery();
            }
        }

        // Ejecuta un insert y devuelve el código que le asignó la base
        public static int Insertar(string sql, params SqlParameter[] parametros)
        {
            return Convert.ToInt32(GetSql("set nocount on; " + sql + "; select SCOPE_IDENTITY();", parametros).Rows[0][0]);
        }

        // Ejecuta una acción y, si falla, muestra un mensaje claro. Devuelve true si salió bien.
        public static bool Intentar(Action accion)
        {
            try
            {
                accion();
                return true;
            }
            catch (SqlException ex)
            {
                Avisar(MensajeDeError(ex));
                return false;
            }
            catch (clsAvisoException ex)
            {
                Avisar(ex.Message);
                return false;
            }
        }

        public static string MensajeDeError(SqlException ex)
        {
            foreach (SqlError error in ex.Errors)
            {
                switch (error.Number)
                {
                    case 547:
                        return error.Message.Contains("DELETE")
                            ? "No se puede eliminar: hay otros registros que lo usan."
                            : "Algún dato no es válido (un importe negativo, horas fuera de rango o un código inexistente).";
                    case 2601:
                    case 2627:
                        return "Ya existe un registro con esos datos (legajo, DNI, nombre de campo o de puesto, la misma jornada en el mismo campo o una falta el mismo día).";
                    case 515:
                        return "Falta completar un dato obligatorio.";
                    case 8152:
                        return "Alguno de los textos es demasiado largo.";
                    case 50000:
                        return error.Message;
                }
            }
            if (ex.Class >= 20 || ex.Number == 4060 || ex.Number == 18456)
            {
                return "No se pudo conectar con la base de datos. Revise que SQL Server esté iniciado y la conexión en App.config.";
            }
            return "No se pudo completar la operación en la base de datos (error " + ex.Number + ").";
        }

        public static void Avisar(string mensaje)
        {
            MessageBox.Show(mensaje, "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Pregunta de sí o no. La respuesta por defecto es No.
        public static bool Confirmar(string pregunta)
        {
            return MessageBox.Show(pregunta, "CONFIRMAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
        #endregion

        #region Conversiones
        // Convierte un valor de la grilla o de un combo; si está vacío devuelve 0
        public static int Entero(object valor)
        {
            return (valor == null || valor == DBNull.Value) ? 0 : Convert.ToInt32(valor);
        }

        public static decimal Importe(object valor)
        {
            return (valor == null || valor == DBNull.Value) ? 0 : Convert.ToDecimal(valor);
        }

        // Texto para buscar "empieza con...", tratando %, _ y [ como letras comunes
        public static string EmpiezaCon(string texto)
        {
            return texto.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
        }

        // Los importes se muestran siempre con separador de miles y dos decimales: 1.500,00
        public static string Mostrar(decimal importe)
        {
            return importe.ToString("N2", Argentina);
        }

        public static readonly CultureInfo Argentina = CultureInfo.GetCultureInfo("es-AR");

        // Interpreta un número como se escribe en Argentina: punto para los miles y coma para los decimales.
        // "1.500" es mil quinientos. Un punto seguido de una o dos cifras ("1500.50") se toma como decimal,
        // porque no puede ser un separador de miles. Todo lo dudoso se rechaza. Vacío equivale a 0.
        public static bool InterpretarDecimal(string texto, out decimal valor)
        {
            valor = 0;
            texto = (texto ?? "").Trim();
            if (texto == "")
            {
                return true;
            }
            if (Regex.IsMatch(texto, @"^-?([0-9]{1,3}(\.[0-9]{3})+|[0-9]+)(,[0-9]{1,2})?$"))
            {
                texto = texto.Replace(".", "").Replace(',', '.');
            }
            else if (!Regex.IsMatch(texto, @"^-?[0-9]+\.[0-9]{1,2}$"))
            {
                return false;
            }
            return decimal.TryParse(texto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor)
                && Math.Abs(valor) < 1000000000000m;
        }

        // Lee un número escrito por el usuario y avisa si no es válido
        public static bool LeerDecimal(string texto, string campo, out decimal valor, bool admiteNegativo = false)
        {
            if (!InterpretarDecimal(texto, out valor))
            {
                Avisar("El valor de " + campo + " no es un número válido. Escríbalo, por ejemplo, 1.500,50 o 1500,50.");
                return false;
            }
            if (valor < 0 && !admiteNegativo)
            {
                Avisar("El valor de " + campo + " no puede ser negativo.");
                return false;
            }
            return true;
        }
        #endregion

        #region Grillas
        // Muestra importes con separador de miles, alineados a la derecha
        public static void FormatoImportes(DataGridView grilla, params string[] columnas)
        {
            foreach (string columna in columnas)
            {
                grilla.Columns[columna].DefaultCellStyle.Format = "N2";
                grilla.Columns[columna].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        public static void AgregarColumna(DataGridView grilla, string dato, string titulo, int ancho)
        {
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = dato, DataPropertyName = dato, HeaderText = titulo, Width = ancho, ReadOnly = true });
        }
        #endregion

        #region Metodo que carga los combos
        // Únicas consultas permitidas para los combos
        private static readonly Dictionary<string, string> consultasCombos = new Dictionary<string, string>
        {
            { "MESES", "select COD_MESES, MES from MESES order by COD_MESES" },
            { "AÑOS", "select COD_AÑOS, AÑOS from AÑOS order by AÑOS" },
            { "CAMPO", "select COD_CAMPO, NOMBRE from CAMPO order by NOMBRE" },
            { "PUESTO_TRABAJO", "select COD_PUESTO, NOMBRE_PUESTO from PUESTO_TRABAJO order by NOMBRE_PUESTO" }
        };

        // Agrega los años que falten hasta el indicado, para poder asignarles extras o descuentos
        public static void AsegurarAño(int año)
        {
            Ejecutar("insert into AÑOS (AÑOS) select @anio where not exists (select 1 from AÑOS where AÑOS = @anio)", Par("@anio", año));
        }

        public static void CargarCombo(ComboBox myCombo, string strTabla, string strMiembro, string strValor)
        {
            DataTable myDataTable = GetSql(consultasCombos[strTabla]);
            myCombo.DisplayMember = strMiembro;
            myCombo.ValueMember = strValor;
            myCombo.DataSource = myDataTable;
        }
        #endregion
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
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

        // Ejecuta una consulta y devuelve las filas. La conexión se cierra siempre, aunque haya un error.
        public static DataTable GetSql(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection con = new SqlConnection(clsGlobales.SqlCadConexion))
            using (SqlCommand cmd = new SqlCommand(sql, con))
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
            using (SqlConnection con = new SqlConnection(clsGlobales.SqlCadConexion))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametros);
                con.Open();
                cmd.ExecuteNonQuery();
            }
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
                        return "Ya existe un registro con esos datos (legajo, DNI, la misma jornada en el mismo campo o una falta el mismo día).";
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

        // Lee un número escrito por el usuario, con coma o punto decimal. Vacío equivale a 0.
        public static bool LeerDecimal(string texto, string campo, out decimal valor)
        {
            valor = 0;
            texto = texto.Trim();
            if (texto == "")
            {
                return true;
            }
            if (decimal.TryParse(texto.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor))
            {
                return true;
            }
            Avisar("El valor de " + campo + " no es un número válido. Escríbalo sin separador de miles, por ejemplo 1500,50.");
            return false;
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
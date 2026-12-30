using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agropecuaria
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Si algo falla fuera de los controles previstos, se avisa en lugar de cerrar el programa
            Application.ThreadException += (s, e) =>
            {
                System.Data.SqlClient.SqlException errorSql = e.Exception as System.Data.SqlClient.SqlException;
                clsMetodos.Avisar(errorSql != null
                    ? clsMetodos.MensajeDeError(errorSql)
                    : "Ocurrió un error inesperado: " + e.Exception.Message);
            };
            Application.Run(new frmMenu());
        }
    }
}

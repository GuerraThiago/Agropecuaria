using System.Configuration;

namespace Agropecuaria
{
    class clsGlobales
    {
        // La conexión se configura en App.config
        public static string SqlCadConexion
        {
            get { return ConfigurationManager.ConnectionStrings["Agropecuaria"].ConnectionString; }
        }

        public static clsEmpleado EmpleadoPublico = new clsEmpleado();
    }
}
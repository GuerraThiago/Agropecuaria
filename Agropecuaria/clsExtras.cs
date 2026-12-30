using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agropecuaria
{
    class clsExtras
    {
        public int COD_EXTRAS { set; get; }
        public decimal VIATICO { set; get; }
        public decimal NAFTA { set; get; }
        public Decimal PULVERIZADORA { set; get; }
        // Corrección de un período cerrado: suma o resta
        public decimal AJUSTE { set; get; }
        public string DETALLE { set; get; }
        public DateTime FECHA { set; get; }
        public int COD_EMPLEADOS { set; get; }
        public int COD_AÑOS { set; get; }
        public int AÑOS { set; get; }
        public int COD_MESES { set; get; }
        // 0 = mensual, 1 = primera quincena, 2 = segunda quincena
        public int PERIODO { set; get; }

        // Agrega el extra, o guarda los cambios si ya existía
        public void Guardar()
        {
            var parametros = new[]
            {
                clsMetodos.Par("@viatico", VIATICO),
                clsMetodos.Par("@nafta", NAFTA),
                clsMetodos.Par("@pulverizadora", PULVERIZADORA),
                clsMetodos.Par("@ajuste", AJUSTE),
                clsMetodos.Par("@detalle", string.IsNullOrEmpty(DETALLE) ? null : DETALLE),
                clsMetodos.Par("@fecha", FECHA),
                clsMetodos.Par("@anio", COD_AÑOS),
                clsMetodos.Par("@mes", COD_MESES),
                clsMetodos.Par("@periodo", PERIODO),
                clsMetodos.Par("@emp", COD_EMPLEADOS),
                clsMetodos.Par("@cod", COD_EXTRAS)
            };
            if (COD_EXTRAS == 0)
            {
                COD_EXTRAS = clsMetodos.Insertar(
                    "insert into EXTRAS (VIATICO, NAFTA, PULVERIZADORA, AJUSTE, DETALLE, FECHA, COD_AÑOS, COD_MESES, PERIODO, COD_EMPLEADOS)"
                    + " values (@viatico, @nafta, @pulverizadora, @ajuste, @detalle, @fecha, @anio, @mes, @periodo, @emp)", parametros);
            }
            else
            {
                clsMetodos.Ejecutar(
                    "update EXTRAS set VIATICO = @viatico, NAFTA = @nafta, PULVERIZADORA = @pulverizadora, AJUSTE = @ajuste, DETALLE = @detalle,"
                    + " FECHA = @fecha, COD_AÑOS = @anio, COD_MESES = @mes, PERIODO = @periodo where COD_EXTRAS = @cod", parametros);
            }
        }
    }
}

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
        public DateTime FECHA { set; get; }
        public int COD_EMPLEADOS { set; get; }
        public int COD_AÑOS { set; get; }
        public int AÑOS { set; get; }
        public int COD_MESES { set; get; }
        // 0 = mensual, 1 = primera quincena, 2 = segunda quincena
        public int PERIODO { set; get; }

    }
}

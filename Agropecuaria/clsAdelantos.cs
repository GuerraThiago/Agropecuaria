using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agropecuaria
{
    class clsAdelantos
    {
        public int COD_DESCUENTOS { set; get; }
        public decimal PRESTAMOS { set; get; }
        public decimal ADELANTOS { set; get; }
        public decimal TRANSFERENCIA { set; get; }
        public DateTime FECHA { set; get; }
        public string MES { set; get; }
        public int COD_MESES { set; get; }
        // 0 = mensual, 1 = primera quincena, 2 = segunda quincena
        public int PERIODO { set; get; }
        public int COD_AÑOS { set; get; }
        public int AÑOS { set; get; }
        public int COD_EMPLEADOS { set; get; }
        
    }
}

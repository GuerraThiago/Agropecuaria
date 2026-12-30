using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agropecuaria
{
    class clsRegistroHoras
    {
        public int COD_REGISTRO { set; get; }
        public int COD_EMPLEADOS { set; get; }
        public int COD_CAMPO { set; get; }
        public int COD_MESES { set; get; }
        public int COD_AÑOS { set; get; }
        public int AÑOS { set; get; }
        public bool PRIMER_QUINCENA { set; get; }
        public DateTime FECHA { get; set; }
        public bool JORNADA_COMPLETA { get; set; }
        public decimal HORAS_EXTRAS { get; set; }

    }
}

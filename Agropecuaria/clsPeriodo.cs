using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Agropecuaria
{
    // Período de liquidación.
    // Primera quincena: del 1 al 15. Segunda: del 16 al último día real del mes. Mensual: el mes completo.
    class clsPeriodo
    {
        public const int Mensual = 0;
        public const int Primera = 1;
        public const int Segunda = 2;

        public int Codigo { get; private set; }
        public DateTime Desde { get; private set; }
        // Día siguiente al último: se compara con "FECHA < HastaExclusivo"
        public DateTime HastaExclusivo { get; private set; }

        public DateTime Hasta { get { return HastaExclusivo.AddDays(-1); } }

        public clsPeriodo(DateTime fecha, string formaCobro)
        {
            DateTime primero = new DateTime(fecha.Year, fecha.Month, 1);
            Codigo = Proponer(fecha, formaCobro);
            Desde = Codigo == Segunda ? primero.AddDays(15) : primero;
            HastaExclusivo = Codigo == Primera ? primero.AddDays(15) : primero.AddMonths(1);
        }

        // El período que sigue a este, con la forma de cobro que tenga el empleado en ese mes
        public clsPeriodo Siguiente(int codEmpleado)
        {
            return DelEmpleado(codEmpleado, HastaExclusivo);
        }

        public static clsPeriodo DelEmpleado(int codEmpleado, DateTime fecha)
        {
            return new clsPeriodo(fecha, FormaCobro(codEmpleado, fecha.Year, fecha.Month));
        }

        // Primer día de un período, a partir del año, el mes y el código
        public static DateTime PrimerDia(int año, int mes, int codigo)
        {
            return new DateTime(año, mes, codigo == Segunda ? 16 : 1);
        }

        // Período que corresponde a una fecha según la forma de cobro (M = mensual, Q = quincenal)
        public static int Proponer(DateTime fecha, string formaCobro)
        {
            if (formaCobro == "M")
            {
                return Mensual;
            }
            return fecha.Day <= 15 ? Primera : Segunda;
        }

        public static string Nombre(int codigo)
        {
            switch (codigo)
            {
                case Primera: return "1.ª quincena";
                case Segunda: return "2.ª quincena";
                default: return "Mensual";
            }
        }

        // Si la fecha no cae en el período elegido, pide confirmación. Devuelve false si hay que corregir.
        public static bool ConfirmarFecha(DateTime fecha, int año, int mes, int codigo)
        {
            bool coincide = fecha.Year == año && fecha.Month == mes && (codigo == Mensual || codigo == (fecha.Day <= 15 ? Primera : Segunda));
            return coincide || clsMetodos.Confirmar("La fecha es " + fecha.ToString("dd/MM/yyyy") + ", pero el período elegido es "
                + Nombre(codigo).ToLower() + " de " + mes.ToString("00") + "/" + año + ". ¿Es correcto?");
        }

        public override string ToString()
        {
            return Nombre(Codigo) + " (" + Desde.ToString("dd/MM/yyyy") + " al " + Hasta.ToString("dd/MM/yyyy") + ")";
        }

        // Forma de cobro del empleado en un mes. Rige el mes entero.
        public static string FormaCobro(int codEmpleado, int año, int mes)
        {
            DataTable t = clsMetodos.GetSql("select dbo.fn_FormaCobro(@emp, @fecha)",
                clsMetodos.Par("@emp", codEmpleado),
                clsMetodos.Par("@fecha", new DateTime(año, mes, 1)));
            return Convert.ToString(t.Rows[0][0]);
        }

        // Carga el combo de forma de cobro del empleado
        public static void CargarFormasCobro(ComboBox combo)
        {
            DataTable tabla = new DataTable();
            tabla.Columns.Add("CODIGO", typeof(string));
            tabla.Columns.Add("NOMBRE", typeof(string));
            tabla.Rows.Add("Q", "Quincenal");
            tabla.Rows.Add("M", "Mensual");
            combo.DisplayMember = "NOMBRE";
            combo.ValueMember = "CODIGO";
            combo.DataSource = tabla;
        }

        // Carga en el combo los períodos que admite el empleado en ese mes.
        // Si el registro ya tenía otro período guardado, también se ofrece para no perderlo.
        public static void CargarCombo(ComboBox combo, string formaCobro, int seleccionado, int guardado = -1)
        {
            List<int> codigos = formaCobro == "M"
                ? new List<int> { Mensual }
                : new List<int> { Primera, Segunda };
            if (guardado >= 0 && !codigos.Contains(guardado))
            {
                codigos.Add(guardado);
            }

            DataTable tabla = new DataTable();
            tabla.Columns.Add("CODIGO", typeof(int));
            tabla.Columns.Add("NOMBRE", typeof(string));
            foreach (int codigo in codigos)
            {
                tabla.Rows.Add(codigo, Nombre(codigo));
            }
            combo.DisplayMember = "NOMBRE";
            combo.ValueMember = "CODIGO";
            combo.DataSource = tabla;
            combo.SelectedValue = codigos.Contains(seleccionado) ? seleccionado : codigos[0];
        }
    }
}
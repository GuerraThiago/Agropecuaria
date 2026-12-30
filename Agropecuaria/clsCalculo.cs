using System;
using System.Collections.Generic;

namespace Agropecuaria
{
    // Un registro de trabajo: qué jornada fue y con qué jornal se paga ese día
    class clsDiaTrabajado
    {
        public DateTime Fecha;
        public bool Completa;
        public decimal HorasExtras;
        public decimal Jornal;
    }

    // Las cuentas de la liquidación, sin base de datos ni pantallas. Así se pueden probar solas.
    class clsCalculo
    {
        public const decimal HorasJornada = 8;
        public const decimal RecargoHoraExtra = 1.5m;

        public decimal Dias;
        public decimal HorasExtras;
        public decimal ImporteJornadas;
        public decimal ImporteHorasExtras;
        public decimal PorcentajePresentismo;
        public decimal Presentismo;
        public decimal TotalExtras;
        public decimal TotalDescuentos;
        public decimal SaldoAnterior;    // lo que quedó debiendo del período anterior
        public decimal Total;            // lo que se paga: nunca es negativo
        public decimal SaldoSiguiente;   // lo que no se pudo descontar y pasa al período siguiente

        public static clsCalculo Calcular(IEnumerable<clsDiaTrabajado> dias, decimal porcentajePresentismo, int faltasInjustificadas,
            decimal extras, decimal descuentos, decimal saldoAnterior)
        {
            clsCalculo c = new clsCalculo();
            foreach (clsDiaTrabajado dia in dias)
            {
                // Jornada completa = 1 día; media jornada = medio día
                decimal parte = dia.Completa ? 1m : 0.5m;
                c.Dias += parte;
                c.HorasExtras += dia.HorasExtras;
                c.ImporteJornadas += parte * dia.Jornal;
                c.ImporteHorasExtras += dia.HorasExtras * dia.Jornal / HorasJornada * RecargoHoraExtra;
            }
            c.ImporteJornadas = Redondear(c.ImporteJornadas);
            c.ImporteHorasExtras = Redondear(c.ImporteHorasExtras);

            // Porcentaje sobre las jornadas, sin horas extra ni otros extras. Una falta injustificada lo quita entero.
            c.PorcentajePresentismo = porcentajePresentismo;
            c.Presentismo = faltasInjustificadas > 0 ? 0 : Redondear(c.ImporteJornadas * porcentajePresentismo / 100);

            c.TotalExtras = extras;
            c.TotalDescuentos = descuentos;
            c.SaldoAnterior = saldoAnterior;

            decimal resultado = c.ImporteJornadas + c.ImporteHorasExtras + c.Presentismo + extras - descuentos - saldoAnterior;
            c.Total = Math.Max(resultado, 0);
            c.SaldoSiguiente = Math.Max(-resultado, 0);
            return c;
        }

        // Divide un préstamo en cuotas iguales. Los centavos que sobran van en la última.
        public static decimal[] Cuotas(decimal importe, int cantidad)
        {
            decimal[] cuotas = new decimal[cantidad];
            decimal cuota = Math.Floor(importe / cantidad * 100) / 100;
            for (int i = 0; i < cantidad; i++)
            {
                cuotas[i] = cuota;
            }
            cuotas[cantidad - 1] = importe - cuota * (cantidad - 1);
            return cuotas;
        }

        // Días de lunes a viernes, hasta hoy, que no tienen jornada ni falta
        public static List<DateTime> DiasSinCargar(DateTime desde, DateTime hasta, DateTime hoy, ICollection<DateTime> cargados)
        {
            List<DateTime> faltan = new List<DateTime>();
            for (DateTime dia = desde; dia <= hasta && dia <= hoy; dia = dia.AddDays(1))
            {
                if (dia.DayOfWeek != DayOfWeek.Saturday && dia.DayOfWeek != DayOfWeek.Sunday && !cargados.Contains(dia))
                {
                    faltan.Add(dia);
                }
            }
            return faltan;
        }

        // Un cambio de más de la mitad suele ser un error de tipeo
        public static bool CambioGrande(decimal anterior, decimal nuevo)
        {
            return anterior > 0 && (nuevo > anterior * 1.5m || nuevo < anterior * 0.5m);
        }

        private static decimal Redondear(decimal importe)
        {
            return Math.Round(importe, 2, MidpointRounding.AwayFromZero);
        }
    }
}

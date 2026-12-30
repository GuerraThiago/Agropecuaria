using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Agropecuaria
{
    // Arma documentos de texto en columnas y los muestra en vista previa.
    // Desde la vista previa el usuario decide si los manda a la impresora.
    class clsImpresion : PrintDocument
    {
        class Linea
        {
            public string[] Textos;
            public float[] Anchos;      // proporción del ancho de la hoja para cada columna
            public bool Negrita;
            public bool Raya;           // dibuja una línea arriba
            public bool UltimaDerecha;  // alinea la última columna a la derecha
            public bool SaltoPagina;
        }

        readonly List<Linea> lineas = new List<Linea>();
        int siguiente;

        private void Agregar(string[] textos, float[] anchos = null, bool negrita = false, bool raya = false, bool ultimaDerecha = false)
        {
            lineas.Add(new Linea { Textos = textos, Anchos = anchos ?? new[] { 1f }, Negrita = negrita, Raya = raya, UltimaDerecha = ultimaDerecha });
        }

        private void Texto(string texto, bool negrita = false, bool raya = false)
        {
            Agregar(new[] { texto }, null, negrita, raya);
        }

        private void Importe(string concepto, decimal importe, bool negrita = false, bool raya = false)
        {
            Agregar(new[] { concepto, importe.ToString("N2") }, new[] { 0.7f, 0.3f }, negrita, raya, true);
        }

        #region Recibos
        public static clsImpresion Recibos(List<clsLiquidacion> liquidaciones)
        {
            clsImpresion doc = new clsImpresion { DocumentName = "Comprobantes de liquidación" };
            foreach (clsLiquidacion liq in liquidaciones)
            {
                if (doc.lineas.Count > 0)
                {
                    doc.lineas.Add(new Linea { SaltoPagina = true });
                }
                doc.AgregarRecibo(liq);
            }
            return doc;
        }

        private void AgregarRecibo(clsLiquidacion liq)
        {
            clsEmpleado emp = liq.Empleado;
            float[] dos = { 0.5f, 0.5f };

            Texto("AGROPECUARIA", true);
            Texto("Comprobante interno de liquidación. No es un recibo legal de sueldo.");
            Agregar(new[] { "Empleado: " + emp.APELLIDO + ", " + emp.NOMBRE, "Legajo: " + emp.LEGAJO }, dos, false, true);
            Agregar(new[] { "Puesto: " + emp.NOMBRE_PUESTO, "Jornal: " + emp.JORNAL.ToString("N2") }, dos);
            Texto("Período: " + liq.Periodo);

            Texto("TRABAJO", true, true);
            Importe("Jornadas: " + liq.Dias.ToString("0.#") + " días (" + liq.Horas.ToString("0.##") + " horas)", liq.ImporteJornadas);
            Importe("Horas extra: " + liq.HorasExtras.ToString("0.##") + " (50 % de recargo)", liq.ImporteHorasExtras);
            Importe("Subtotal sueldo", liq.Sueldo, true);
            Importe(liq.PresentismoTexto, liq.Presentismo, true, true);

            Texto("EXTRAS", true, true);
            foreach (DataRow row in liq.Extras.Rows)
            {
                Detalle(row, "VIATICO", "Viático");
                Detalle(row, "NAFTA", "Nafta");
                Detalle(row, "PULVERIZADORA", "Pulverizadora");
            }
            Importe("Subtotal extras", liq.TotalExtras, true);

            Texto("DESCUENTOS", true, true);
            foreach (DataRow row in liq.Descuentos.Rows)
            {
                Detalle(row, "ADELANTOS", "Adelanto");
                Detalle(row, "PRESTAMOS", "Préstamo");
                Detalle(row, "TRANSFERENCIA", "Transferencia");
            }
            Importe("Subtotal descuentos", liq.TotalDescuentos, true);

            Importe("TOTAL A COBRAR", liq.Total, true, true);
            Texto("");
            Texto("");
            Texto("");
            Agregar(new[] { "Firma: ______________________________", "Aclaración: ______________________________" }, dos);
        }

        private void Detalle(DataRow row, string columna, string concepto)
        {
            decimal importe = clsMetodos.Importe(row[columna]);
            if (importe != 0)
            {
                Importe(concepto + " - " + Convert.ToDateTime(row["FECHA"]).ToString("dd/MM/yyyy"), importe);
            }
        }
        #endregion

        #region Listados
        // Imprime las columnas visibles de una grilla
        public static clsImpresion Listado(string titulo, DataGridView grilla)
        {
            clsImpresion doc = new clsImpresion { DocumentName = titulo };
            List<DataGridViewColumn> columnas = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn col in grilla.Columns)
            {
                if (col.Visible)
                {
                    columnas.Add(col);
                }
            }
            columnas.Sort((a, b) => a.DisplayIndex.CompareTo(b.DisplayIndex));

            float[] anchos = new float[columnas.Count];
            string[] encabezados = new string[columnas.Count];
            for (int i = 0; i < columnas.Count; i++)
            {
                anchos[i] = 1f / columnas.Count;
                encabezados[i] = columnas[i].HeaderText;
            }

            doc.DefaultPageSettings.Landscape = columnas.Count > 5;
            doc.Texto(titulo, true);
            doc.Agregar(encabezados, anchos, true, true);
            foreach (DataGridViewRow fila in grilla.Rows)
            {
                string[] textos = new string[columnas.Count];
                for (int i = 0; i < columnas.Count; i++)
                {
                    object valor = fila.Cells[columnas[i].Index].Value;
                    textos[i] = valor is bool ? ((bool)valor ? "Sí" : "No")
                        : valor is DateTime ? ((DateTime)valor).ToString("dd/MM/yyyy")
                        : Convert.ToString(valor);
                }
                doc.Agregar(textos, anchos);
            }
            return doc;
        }
        #endregion

        public void VistaPrevia(IWin32Window ventana)
        {
            try
            {
                using (PrintPreviewDialog vista = new PrintPreviewDialog())
                {
                    vista.Document = this;
                    vista.Width = 900;
                    vista.Height = 700;
                    vista.ShowDialog(ventana);
                }
            }
            catch (InvalidPrinterException)
            {
                clsMetodos.Avisar("No hay ninguna impresora instalada. Se necesita al menos una (por ejemplo, Microsoft Print to PDF) para ver el documento.");
            }
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            siguiente = 0; // la vista previa y la impresión recorren el documento desde el principio
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            RectangleF hoja = e.MarginBounds;
            float y = hoja.Top;

            using (Font normal = new Font("Segoe UI", 9))
            using (Font negrita = new Font("Segoe UI", 9, FontStyle.Bold))
            using (StringFormat izquierda = new StringFormat())
            using (StringFormat derecha = new StringFormat { Alignment = StringAlignment.Far })
            {
                while (siguiente < lineas.Count)
                {
                    Linea linea = lineas[siguiente];
                    if (linea.SaltoPagina)
                    {
                        siguiente++;
                        e.HasMorePages = true;
                        return;
                    }

                    Font fuente = linea.Negrita ? negrita : normal;
                    float alto = fuente.GetHeight(e.Graphics);
                    for (int i = 0; i < linea.Textos.Length; i++)
                    {
                        alto = Math.Max(alto, e.Graphics.MeasureString(linea.Textos[i], fuente, (int)(hoja.Width * linea.Anchos[i])).Height);
                    }
                    alto += linea.Raya ? 12 : 3;

                    if (y + alto > hoja.Bottom && y > hoja.Top)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    float arriba = y;
                    if (linea.Raya)
                    {
                        e.Graphics.DrawLine(Pens.Gray, hoja.Left, y + 5, hoja.Right, y + 5);
                        arriba += 9;
                    }
                    float x = hoja.Left;
                    for (int i = 0; i < linea.Textos.Length; i++)
                    {
                        float ancho = hoja.Width * linea.Anchos[i];
                        bool alaDerecha = linea.UltimaDerecha && i == linea.Textos.Length - 1;
                        e.Graphics.DrawString(linea.Textos[i], fuente, Brushes.Black, new RectangleF(x, arriba, ancho, alto), alaDerecha ? derecha : izquierda);
                        x += ancho;
                    }
                    y += alto;
                    siguiente++;
                }
            }
            e.HasMorePages = false;
        }
    }
}
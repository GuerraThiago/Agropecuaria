using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Agropecuaria.Pruebas
{
    // Abre las pantallas con los datos de ejemplo, comprueba lo que muestran y guarda una imagen de cada una
    static class Pantallas
    {
        const BindingFlags Privado = BindingFlags.Instance | BindingFlags.NonPublic;
        static string carpeta;

        public static void Recorrer(string destino)
        {
            carpeta = destino;
            Directory.CreateDirectory(carpeta);
            Application.EnableVisualStyles();
            clsGlobales.EmpleadoPublico = Programa.Emp(1001);

            Abrir(new frmMenu(), "01-menu", null);
            Abrir(new frmEmpleados(), "02-empleados", f => Programa.Igual("lista los empleados", 6, Control<DataGridView>(f, "dgvEmpleados").RowCount));
            Abrir(new frmPlanilla(), "03-planilla", Planilla);
            Abrir(new frmRegistroHoras(), "04-horas", f => Programa.Igual("muestra jornadas", true, Control<DataGridView>(f, "dgvRegistroHoras").RowCount > 0));
            Abrir(new frmExtras(), "05-extras", null);
            Abrir(new frmAdelantos(), "06-adelantos", null);
            clsGlobales.EmpleadoPublico = Programa.Emp(1002);
            Abrir(new frmAusencias(), "07-faltas", null);
            Abrir(new frmCampo(), "08-campos", null);
            Abrir(new frmPuestoTrabajo(), "09-puestos", null);
            Abrir(new frmConfiguracion(), "10-configuracion", null);

            foreach (string fecha in new[] { "10/11/2026", "20/11/2026", "10/12/2026" })
            {
                Programa.Cerrar(1001, fecha);
            }
            Abrir(new frmLiquidacionSueldo(), "11-liquidacion", f => Liquidacion(f, "20/12/2026", "88.400,00", "Borrador"));
            Abrir(new frmLiquidacionSueldo(), "12-liquidacion-cerrada", f => Liquidacion(f, "10/12/2026", null, "Cerrada n.º 3"));
            Comprobante();
        }

        static T Control<T>(Form f, string nombre) where T : class
        {
            return (T)f.GetType().GetField(nombre, Privado).GetValue(f);
        }

        static void Abrir(Form f, string nombre, Action<Form> comprobar)
        {
            using (f)
            {
                f.WindowState = FormWindowState.Normal;
                f.StartPosition = FormStartPosition.Manual;
                f.Location = new Point(0, 0);
                f.Show();
                Application.DoEvents();
                if (comprobar != null) comprobar(f);
                Application.DoEvents();
                using (Bitmap imagen = new Bitmap(f.Width, f.Height))
                {
                    f.DrawToBitmap(imagen, new Rectangle(Point.Empty, f.Size));
                    imagen.Save(Path.Combine(carpeta, nombre + ".png"), ImageFormat.Png);
                }
                Programa.Igual("abre " + nombre, true, f.Visible);
                foreach (Control c in f.Controls)
                {
                    if (c is DataGridView) Programa.Igual(nombre + ": la grilla no tapa los botones", true, c.Bottom <= Control<Panel>(f, "pan").Top);
                }
            }
        }

        // Elige la jornada y las horas en las celdas, como lo haría una persona, y guarda
        static void Planilla(Form f)
        {
            Control<DateTimePicker>(f, "dtpFecha").Value = new DateTime(2026, 11, 10);
            Control<CheckBox>(f, "chkTodos").Checked = true;
            DataGridView grilla = Control<DataGridView>(f, "dgvPlanilla");
            DataGridViewRow fila = null;
            foreach (DataGridViewRow r in grilla.Rows)
            {
                if (Convert.ToInt32(r.Cells["LEGAJO"].Value) == 1006) fila = r;
                if (Convert.ToInt32(r.Cells["LEGAJO"].Value) == 1001) Programa.Igual("la jornada se lee con su nombre", "Completa", Convert.ToString(r.Cells["JORNADA"].FormattedValue));
            }
            grilla.CurrentCell = fila.Cells["JORNADA"];
            grilla.BeginEdit(true);
            ComboBox lista = (ComboBox)grilla.EditingControl;
            lista.SelectedIndex = lista.FindStringExact("Media");
            grilla.CurrentCell = fila.Cells["HORAS"];
            grilla.BeginEdit(true);
            grilla.EditingControl.Text = "1.5";
            grilla.NotifyCurrentCellDirty(true);
            Control<Button>(f, "btnGuardar").PerformClick();
            DataRow guardada = clsPlanilla.Cargar(new DateTime(2026, 11, 10), clsMetodos.Entero(Control<ComboBox>(f, "cboCampo").SelectedValue), true).Select("LEGAJO = 1006")[0];
            Programa.Igual("la planilla guarda la jornada elegida", clsPlanilla.Media, Convert.ToString(guardada["JORNADA"]));
            Programa.Igual("y las horas escritas", 1.5m, clsMetodos.Importe(guardada["HORAS"]));
        }

        static void Liquidacion(Form f, string fecha, string total, string estado)
        {
            Control<DateTimePicker>(f, "dtpFecha").Value = DateTime.Parse(fecha);
            DataGridView grilla = Control<DataGridView>(f, "dgvEmpleados");
            foreach (DataGridViewRow fila in grilla.Rows)
            {
                if (Convert.ToInt32(((DataRowView)fila.DataBoundItem)["LEGAJO"]) == 1001)
                {
                    grilla.CurrentCell = fila.Cells["APELLIDO"];
                    break;
                }
            }
            if (total != null) Programa.Igual("total en pantalla", total, Control<TextBox>(f, "txtTotal").Text);
            Programa.Igual("estado en pantalla", estado, Control<Label>(f, "lblEstado").Text);
        }

        // Dibuja el comprobante sin necesitar una impresora
        static void Comprobante()
        {
            clsLiquidacion liq = new clsLiquidacion(Programa.Emp(1001), new DateTime(2026, 12, 10));
            using (clsImpresion doc = clsImpresion.Recibos(new List<clsLiquidacion> { liq }))
            using (Bitmap hoja = new Bitmap(850, 620))
            using (Graphics g = Graphics.FromImage(hoja))
            {
                g.Clear(Color.White);
                PrintPageEventArgs e = new PrintPageEventArgs(g, new Rectangle(80, 30, 690, 580), new Rectangle(0, 0, 850, 620), new PageSettings());
                typeof(clsImpresion).GetMethod("OnPrintPage", Privado).Invoke(doc, new object[] { e });
                hoja.Save(Path.Combine(carpeta, "13-comprobante.png"), ImageFormat.Png);
            }
        }
    }
}

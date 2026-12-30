using System;
using System.Windows.Forms;

namespace Agropecuaria
{
    // Porcentaje de presentismo y años disponibles para asignar extras y adelantos
    public partial class frmConfiguracion : Form
    {
        public frmConfiguracion()
        {
            InitializeComponent();
        }

        private void CargarDatos()
        {
            dgvPorcentajes.DataSource = clsMetodos.GetSql("select DESDE, PORCENTAJE from PRESENTISMO_PORCENTAJE order by DESDE desc");
            lstAños.DisplayMember = "AÑOS";
            lstAños.DataSource = clsMetodos.GetSql("select AÑOS from AÑOS order by AÑOS desc");
        }

        private void frmConfiguracion_Load(object sender, EventArgs e)
        {
            dgvPorcentajes.AutoGenerateColumns = false;
            clsMetodos.AgregarColumna(dgvPorcentajes, "DESDE", "RIGE DESDE", 150);
            clsMetodos.AgregarColumna(dgvPorcentajes, "PORCENTAJE", "PORCENTAJE", 150);
            clsMetodos.FormatoImportes(dgvPorcentajes, "PORCENTAJE");
            // El cambio más común es a partir del mes próximo
            DateTime proximo = DateTime.Today.AddMonths(1);
            dtpDesde.Value = new DateTime(proximo.Year, proximo.Month, 1);
            CargarDatos();
        }

        // Agrega el porcentaje desde esa fecha, o lo corrige si ya había uno con la misma
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal porcentaje;
            if (!clsMetodos.LeerDecimal(txtPorcentaje.Text, "porcentaje", out porcentaje)) return;
            if (txtPorcentaje.Text.Trim() == "" || porcentaje > 100)
            {
                clsMetodos.Avisar("Escriba un porcentaje entre 0 y 100.");
                return;
            }
            if (!clsMetodos.Intentar(() => clsMetodos.Ejecutar(
                "update PRESENTISMO_PORCENTAJE set PORCENTAJE = @porcentaje where DESDE = @desde;"
                + " if @@ROWCOUNT = 0 insert into PRESENTISMO_PORCENTAJE (DESDE, PORCENTAJE) values (@desde, @porcentaje)",
                clsMetodos.Par("@porcentaje", porcentaje), clsMetodos.Par("@desde", dtpDesde.Value)))) return;
            txtPorcentaje.Text = "";
            CargarDatos();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvPorcentajes.CurrentRow == null) return;
            if (dgvPorcentajes.RowCount == 1)
            {
                clsMetodos.Avisar("Tiene que quedar al menos un porcentaje. Para no pagar presentismo, cargue 0.");
                return;
            }
            DateTime desde = Convert.ToDateTime(dgvPorcentajes.CurrentRow.Cells["DESDE"].Value);
            if (!clsMetodos.Confirmar("¿Quitar el porcentaje que rige desde el " + desde.ToString("dd/MM/yyyy") + "?")) return;
            clsMetodos.Intentar(() => clsMetodos.Ejecutar("delete from PRESENTISMO_PORCENTAJE where DESDE = @desde", clsMetodos.Par("@desde", desde)));
            CargarDatos();
        }

        private void btnAgregarAño_Click(object sender, EventArgs e)
        {
            clsMetodos.Intentar(() => clsMetodos.AsegurarAño(clsMetodos.Entero(
                clsMetodos.GetSql("select isnull(max(AÑOS), year(getdate()) - 1) + 1 from AÑOS").Rows[0][0])));
            CargarDatos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agropecuaria
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        
        private void empleadosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmEmpleados myForm = new frmEmpleados();
            myForm.ShowDialog();
        }

        private void ingresarCampoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCampo myForm = new frmCampo();
            myForm.ShowDialog();

        }

        private void ingresarPuestoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPuestoTrabajo myForm = new frmPuestoTrabajo();
            myForm.ShowDialog();
        }

        private void salirToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void liquidarSueldoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLiquidacionSueldo myForm = new frmLiquidacionSueldo();
            myForm.ShowDialog();
        }

        private void planillaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPlanilla myForm = new frmPlanilla();
            myForm.ShowDialog();
        }

        private void configuracionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConfiguracion myForm = new frmConfiguracion();
            myForm.ShowDialog();
        }
    }
}

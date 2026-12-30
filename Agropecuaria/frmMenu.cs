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

        private void frmMenu_Load(object sender, EventArgs e)
        {

        }
        private void ingresarHoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegistroHoras myForm = new frmRegistroHoras();
            myForm.ShowDialog();
        }

        private void salirToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void liquidacionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void liquidarSueldoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLiquidacionSueldo myForm = new frmLiquidacionSueldo();
            myForm.ShowDialog();
        }

        private void extrasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExtras myform = new frmExtras();
            myform.ShowDialog();
        }

        private void descuentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdelantos myform = new frmAdelantos();
            myform.ShowDialog();
        }
    }
}

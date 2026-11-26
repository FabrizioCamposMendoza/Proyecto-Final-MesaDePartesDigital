using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_WF_EF_
{
    public partial class FrmPrincipal : Form
    {
        public bool admin = false;

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btn_registrar_Click(object sender, EventArgs e)
        {
            FrmRegistroExpedientes registro = new FrmRegistroExpedientes();

            registro.ShowDialog();
        }

        private void btn_gestionar_Click(object sender, EventArgs e)
        {
            FrmGestionExpedientes gestion = new FrmGestionExpedientes();

            gestion.ShowDialog();
        }

        private void btn_persoresgitradas_Click(object sender, EventArgs e)
        {
            PersonasRegistradas formulario = new PersonasRegistradas();
            formulario.ShowDialog();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            if (admin == true)
            {
                btn_persoresgitradas.Visible = true;
            }
            else
            {
                btn_persoresgitradas.Visible = false;
            }
        }
    }
}

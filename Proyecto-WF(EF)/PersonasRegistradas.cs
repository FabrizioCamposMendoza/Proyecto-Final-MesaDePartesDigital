using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Proyecto_WF_EF_.Form1;

namespace Proyecto_WF_EF_
{
    public partial class PersonasRegistradas : Form
    {
        public PersonasRegistradas()
        {
            InitializeComponent();
        }

        private void dgv_persoregistra_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void PersonasRegistradas_Load(object sender, EventArgs e)
        {
            string usuarios = "usuarios.dat";

            dgv_persoregistra.Rows.Clear();

            if (File.Exists(usuarios))
            {
                BinaryReader leer = new BinaryReader(File.Open(usuarios, FileMode.Open, FileAccess.Read));

                Usuario datos = new Usuario();

                while (leer.BaseStream.Position < leer.BaseStream.Length)
                {
                    datos.nombre = leer.ReadString();
                    datos.apellido = leer.ReadString();
                    datos.edad = leer.ReadString();
                    datos.usuario = leer.ReadString();
                    datos.contraseña = leer.ReadString();

                    dgv_persoregistra.Rows.Add( datos.nombre, datos.apellido, datos.edad, datos.usuario,datos.contraseña);
                }

                leer.Close();
            }
            else
            {
                MessageBox.Show("Todavía no hay usuarios registrados.");
            }
        }

        private void btn_menuvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

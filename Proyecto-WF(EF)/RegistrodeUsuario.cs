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
    public partial class RegistrodeUsuario : Form
    {
        public RegistrodeUsuario()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_registrar_Click(object sender, EventArgs e)
        {
            Usuario datos = new Usuario();

            datos.nombre = txtbox_nom.Text.Trim();
            datos.apellido = txtbox_apellido.Text.Trim();
            datos.edad = txtbox_edad.Text.Trim();
            datos.usuario = txtbox_usuario.Text.Trim();
            datos.contraseña = txtbox_contra.Text;

            string usuarios = "usuarios.dat";

            if (datos.nombre == "" || datos.apellido == "" || datos.edad == "" || datos.usuario == "" || datos.contraseña.Trim() == "")
            {
                MessageBox.Show("Complete todos los campos.");
            }
            else
            {
                BinaryWriter escribir = new BinaryWriter(File.Open(usuarios, FileMode.Append, FileAccess.Write));

                escribir.Write(datos.nombre);
                escribir.Write(datos.apellido);
                escribir.Write(datos.edad);
                escribir.Write(datos.usuario);
                escribir.Write(datos.contraseña);

                escribir.Close();

                MessageBox.Show("Usuario registrado correctamente.");

                this.Close();

            }
        }

        private void btn_volvermenu_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}

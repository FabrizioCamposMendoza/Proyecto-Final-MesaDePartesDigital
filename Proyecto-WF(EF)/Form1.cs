using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;


namespace Proyecto_WF_EF_
{
    public partial class Form1 : Form
    {

        public struct Usuario
        {
            public string nombre;
            public string apellido;
            public string edad;
            public string usuario;
            public string contraseña;
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void btn_ingresar_Click(object sender, EventArgs e)
        {
            string usuario = txtbox_usu.Text.Trim();
            string contraseña = txtbox_contra.Text;

            string archivo = "usuarios.dat";

            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show("Complete todos los campos");
            }
            else if (usuario == "admin" && contraseña == "123456")
            {
                MessageBox.Show("Bienvenido al Sistema Mesa de Partes Digital");

                FrmPrincipal principal = new FrmPrincipal();
                principal.admin = true;

                this.Hide();
                principal.ShowDialog();

                txtbox_usu.Clear();
                txtbox_contra.Clear();

                this.Show();
            }
            else if (usuario == "admin")
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
            else if (File.Exists(archivo) == true)
            {
                bool encontrado = false;

                BinaryReader leer = new BinaryReader(File.Open(archivo, FileMode.Open,FileAccess.Read));

                Usuario datos = new Usuario();

                while (leer.BaseStream.Position < leer.BaseStream.Length)
                {
                    datos.nombre = leer.ReadString();
                    datos.apellido = leer.ReadString();
                    datos.edad = leer.ReadString();
                    datos.usuario = leer.ReadString();
                    datos.contraseña = leer.ReadString();

                    if (datos.usuario == usuario && datos.contraseña == contraseña)
                    {
                        encontrado = true;
                        break;
                    }
                }

                leer.Close();

                if (encontrado == true)
                {
                    MessageBox.Show("Bienvenido al Sistema Mesa de Partes Digital");

                    FrmPrincipal principal = new FrmPrincipal();
                    principal.admin = false;

                    this.Hide();
                    principal.ShowDialog();

                    txtbox_usu.Clear();
                    txtbox_contra.Clear();

                    this.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
            else
            {
                MessageBox.Show("No hay usuarios registrados Registrese primero");
            }
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_nuevo_Click_1(object sender, EventArgs e)
        {
            RegistrodeUsuario formulario = new RegistrodeUsuario();
            formulario.ShowDialog();

        }

    }
}

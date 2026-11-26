using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Proyecto_WF_EF_.FrmRegistroExpedientes;


namespace Proyecto_WF_EF_
{
    public partial class FrmRegistroExpedientes : Form
    {

        int cantidad = 0;
        Expediente[] lista = new Expediente[100];
        string expedientes = "expedientes.dat";

        public struct Expediente
        {
            public string codigo;
            public string dni;
            public string nombre;
            public string apellido;
            public string tipo;
            public string asunto;
            public string fecha;
        }



        public FrmRegistroExpedientes()
        {
            InitializeComponent();
            lblFecha.Text = DateTime.Now.ToShortDateString();
            combobox_tipo.SelectedIndex = -1;

        }

        private void btn_registro_Click(object sender, EventArgs e)
        {
            if (txtbox_codigo.Text.Trim() == "" || txtbox_dni.Text.Trim() == "" || txtbox_nombre.Text.Trim() == "" || txtbox_apellido.Text.Trim() == "" || combobox_tipo.SelectedIndex == -1 || txtbox_asunto.Text.Trim() == "")
            {
                MessageBox.Show("Complete todos los campos obligatorios.");
                return;
            }

            string codigo = txtbox_codigo.Text.Trim();

            for (int i = 0; i < codigo.Length; i++)
            {
                if (codigo[i] < '0' || codigo[i] > '9')
                {
                    MessageBox.Show("El código solo debe contener números.");
                    return;
                }
            }

            cantidad = 0;

            if (File.Exists(expedientes))
            {
                BinaryReader leer = new BinaryReader(File.Open(expedientes, FileMode.Open, FileAccess.Read));

                Expediente datosGuardados = new Expediente();

                while (leer.BaseStream.Position < leer.BaseStream.Length)
                {
                    datosGuardados.codigo = leer.ReadString();
                    datosGuardados.dni = leer.ReadString();
                    datosGuardados.nombre = leer.ReadString();
                    datosGuardados.apellido = leer.ReadString();
                    datosGuardados.tipo = leer.ReadString();
                    datosGuardados.asunto = leer.ReadString();
                    datosGuardados.fecha = leer.ReadString();

                    if (datosGuardados.codigo == codigo)
                    {
                        leer.Close();

                        MessageBox.Show("Este código de expediente ya se encuentra registrado.");
                        return;
                    }

                    if (cantidad < 100)
                    {
                        lista[cantidad] = datosGuardados;
                    }

                    cantidad++;
                }

                leer.Close();
            }

            string dni = txtbox_dni.Text.Trim();

            if (dni.Length != 8)
            {
                MessageBox.Show("El DNI debe tener 8 dígitos.");
                return;
            }

            for (int i = 0; i < 8; i++)
            {
                if (dni[i] < '0' || dni[i] > '9')
                {
                    MessageBox.Show("El DNI solo debe contener números.");
                    return;
                }
            }

            if (cantidad < 100)
            {
                lista[cantidad].codigo = codigo;
                lista[cantidad].dni = dni;
                lista[cantidad].nombre = txtbox_nombre.Text;
                lista[cantidad].apellido = txtbox_apellido.Text;
                lista[cantidad].tipo = combobox_tipo.Text;
                lista[cantidad].asunto = txtbox_asunto.Text;
                lista[cantidad].fecha = lblFecha.Text;

                BinaryWriter escribir = new BinaryWriter(File.Open(expedientes, FileMode.Append, FileAccess.Write));

                escribir.Write(lista[cantidad].codigo);
                escribir.Write(lista[cantidad].dni);
                escribir.Write(lista[cantidad].nombre);
                escribir.Write(lista[cantidad].apellido);
                escribir.Write(lista[cantidad].tipo);
                escribir.Write(lista[cantidad].asunto);
                escribir.Write(lista[cantidad].fecha);

                escribir.Close();

                cantidad++;

                MessageBox.Show("Expediente registrado correctamente");
            }
            else
            {
                MessageBox.Show("No se pueden registrar más expedientes");
            }
        }

        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            txtbox_codigo.Clear();
            txtbox_dni.Clear();
            txtbox_nombre.Clear();
            txtbox_apellido.Clear();
            txtbox_asunto.Clear();
            combobox_tipo.SelectedIndex = -1;

        }

        private void btn_volver_Click(object sender, EventArgs e)
        {

            this.Close();


        }
    }
}

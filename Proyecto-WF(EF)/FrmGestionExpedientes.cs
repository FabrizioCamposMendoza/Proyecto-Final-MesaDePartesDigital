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
using static Proyecto_WF_EF_.FrmRegistroExpedientes;

namespace Proyecto_WF_EF_
{
    public partial class FrmGestionExpedientes : Form
    {
        public FrmGestionExpedientes()
        {
            InitializeComponent();
        }

        private void btn_mostrartodo_Click(object sender, EventArgs e)
        {
            string expedientes = "expedientes.dat";

            dgv_expedientes.Rows.Clear();

            if (File.Exists(expedientes))
            {
                BinaryReader leer = new BinaryReader(File.Open(expedientes, FileMode.Open, FileAccess.Read));

                Expediente datos = new Expediente();

                while (leer.BaseStream.Position < leer.BaseStream.Length)
                {
                    datos.codigo = leer.ReadString();
                    datos.dni = leer.ReadString();
                    datos.nombre = leer.ReadString();
                    datos.apellido = leer.ReadString();
                    datos.tipo = leer.ReadString();
                    datos.asunto = leer.ReadString();
                    datos.fecha = leer.ReadString();

                    dgv_expedientes.Rows.Add(datos.codigo, datos.dni, datos.nombre, datos.apellido,datos.tipo, datos.asunto,datos.fecha);
                }

                leer.Close();
            }
            else
            {
                MessageBox.Show("No hay expedientes registrados.");
            }

            lbl_registrados.Text = "Expedientes Registrados: " + dgv_expedientes.Rows.Count;

        }


        private void btn_buscar_Click(object sender, EventArgs e)
        {
            string codigo = txtbox_buscar.Text.Trim();
            string expedientes = "expedientes.dat";

            dgv_expedientes.Rows.Clear();

            bool encontrado = false;

            if (File.Exists(expedientes))
            {
                BinaryReader leer = new BinaryReader(File.Open(expedientes, FileMode.Open, FileAccess.Read));

                Expediente datos = new Expediente();

                while (leer.BaseStream.Position < leer.BaseStream.Length)
                {
                    datos.codigo = leer.ReadString();
                    datos.dni = leer.ReadString();
                    datos.nombre = leer.ReadString();
                    datos.apellido = leer.ReadString();
                    datos.tipo = leer.ReadString();
                    datos.asunto = leer.ReadString();
                    datos.fecha = leer.ReadString();

                    if (datos.codigo == codigo)
                    {
                        dgv_expedientes.Rows.Add(datos.codigo, datos.dni, datos.nombre, datos.apellido,datos.tipo, datos.asunto, datos.fecha);

                        encontrado = true;
                        break;
                    }
                }

                leer.Close();
            }

            lbl_registrados.Text = "Expedientes encontrados: " + dgv_expedientes.Rows.Count;

            if (encontrado == false)
            {
                MessageBox.Show("Expediente no encontrado.");
            }

        }


        private void btn_ordenar_Click(object sender, EventArgs e)
        {
            string expedientes = "expedientes.dat";

            if (File.Exists(expedientes) == false)
            {
                MessageBox.Show("No hay expedientes registrados.");
                return;
            }

            Expediente[] lista = new Expediente[100];

            int cantidad = 0;

            BinaryReader leer = new BinaryReader(File.Open(expedientes, FileMode.Open, FileAccess.Read));

            while (leer.BaseStream.Position < leer.BaseStream.Length)
            {
                if (cantidad == 100)
                {
                    leer.Close();
                    MessageBox.Show("Se superó el límite de expedientes.");
                    return;
                }

                lista[cantidad].codigo = leer.ReadString();
                lista[cantidad].dni = leer.ReadString();
                lista[cantidad].nombre = leer.ReadString();
                lista[cantidad].apellido = leer.ReadString();
                lista[cantidad].tipo = leer.ReadString();
                lista[cantidad].asunto = leer.ReadString();
                lista[cantidad].fecha = leer.ReadString();

                int numero;

                if (int.TryParse(lista[cantidad].codigo, out numero) == false)
                {
                    leer.Close();
                    MessageBox.Show("Existe un código fuera del rango permitido.");
                    return;
                }

                cantidad++;
            }

            leer.Close();

            Expediente auxiliar;

            for (int i = 0; i < cantidad - 1; i++)
            {
                for (int j = 0; j < cantidad - 1 - i; j++)
                {
                    if (int.Parse(lista[j].codigo) > int.Parse(lista[j + 1].codigo))
                    {
                        auxiliar = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = auxiliar;
                    }
                }
            }

            dgv_expedientes.Rows.Clear();

            for (int i = 0; i < cantidad; i++)
            {
                dgv_expedientes.Rows.Add(lista[i].codigo,lista[i].dni,lista[i].nombre,lista[i].apellido, lista[i].tipo,lista[i].asunto,lista[i].fecha);
            }

            lbl_registrados.Text = "Expedientes Registrados: " + cantidad;

        }

        private void btn_volver_Click(object sender, EventArgs e)
        {
            this.Close();

        }

    }
}

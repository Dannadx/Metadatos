using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoMetadatos
{
    public partial class Form1 : Form
    {
        ListaE<string> lista = new ListaE<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e) //boton para cargar la imagen
        {
            OpenFileDialog abrir = new OpenFileDialog();

            abrir.Filter = "Imagenes|*.jpg;*.png;*.jpeg"; //abriri todos los aarchivos de imagen

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(abrir.FileName);
            }
        }
        //codigo de todos los botones llamando a los metodos
        private void btnInicio_Click(object sender, EventArgs e)
        {
            //llama a metodo

            lista.InsertarALACabeza(txtNombre.Text, txtRuta.Text, txtFormato.Text, txtFecha.Text);
            lista.Mostrar(listBox1);
            //limpiar todas las textbos
            txtNombre.Clear();
            txtRuta.Clear();
            txtFormato.Clear();
            txtFecha.Clear();
            pictureBox1.Image.Dispose();
            pictureBox1.Image = null;

        }

        private void btnMedio_Click(object sender, EventArgs e)
        {
            //llamar a metodo
            lista.InsertarALACabeza(txtNombre.Text, txtRuta.Text, txtFormato.Text, txtFecha.Text);
            lista.Mostrar(listBox1);
            //limpiar
            txtNombre.Clear();
            txtRuta.Clear();
            txtFormato.Clear();
            txtFecha.Clear();
            pictureBox1.Image.Dispose();
            pictureBox1.Image = null;

        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            lista.InsertarALACabeza(txtNombre.Text, txtRuta.Text, txtFormato.Text, txtFecha.Text);
            lista.Mostrar(listBox1);
            //Limpiar todas las cajas
            txtNombre.Clear();
            txtRuta.Clear();
            txtFormato.Clear();
            txtFecha.Clear();
            pictureBox1.Image.Dispose();
            pictureBox1.Image = null;


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }
            // obtener el texto seleccionad
            string datos = listBox1.SelectedItem.ToString();
            // separar los datos
            string[] partes = datos.Split(' ');

            string nombre = partes[0];

            lista.Eliminar(nombre);
            lista.Mostrar(listBox1);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var nodo = lista.Buscar(txtBuscar.Text);//variable

            // si no esta vació y encuentra el registro
            if (nodo != null)
            {
                txtNombre.Text = nodo.Nombre;
                txtRuta.Text = nodo.Ruta;
                txtFormato.Text = nodo.Formato;
                txtFecha.Text = nodo.Fecha;

            }
            else
            {
                MessageBox.Show("Registro no encontrado");
            }
        }
    }
}

using Microsoft.Win32;
using SuperiorSalesAgency.CapaDatos;
using SuperiorSalesAgency.CapaEntidad;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperiorSalesAgency.CapaPresentacion
{
    public partial class FrmCategoria : Form
    {
        int idSeleccionado = 0; //Variable para almacenar el ID seleccionado
        public FrmCategoria()
        {
            InitializeComponent();
        }
        //Metodo para LISTAR las categorias 
        private void listarDatos()
        {
            CategoriaDAO dao = new CategoriaDAO(); //Crear objeto DAO

            DataTable dt = dao.ListaCategorias(); //Obtiene los datos 

            listView1.Items.Clear(); //Limpa el listView
            //Crea las columnas del listView
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("ID", 50);
                listView1.Columns.Add("Nombre", 120);
                listView1.Columns.Add("Descripcion", 180);
            }
            //Recorrer filas del DataTable
            foreach (DataRow fila in dt.Rows)
            {
                //Crea el Item 
                ListViewItem item = new ListViewItem(fila["IdCategoria"].ToString());
                //Agrega lso subItems
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Descripcion"].ToString());

                listView1.Items.Add(item); //Agrega el item al listView
            }
        }
        //Evento Load del formulario
        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            listarDatos();
        }
        //Evento click para GUARDAR una categoria 
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Crear objeto categoría
            Categoria obj = new Categoria(
                txtNombre.Text,
                txtDescripcion.Text
            );

            CategoriaDAO dao = new CategoriaDAO(); //Crear objeto DAO

            int resultado = dao.GuardarCategoria(obj); //Guardar los datos

            if (resultado > 0) //Verifica el resultado
            {
                MessageBox.Show("Categoria Guardada");
                listarDatos();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //Evento Click para ACTUZALIZAR la categoria  
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            //Verificar que exista un registro seleccionado
            if (idSeleccionado > 0)
            {
                //Crear objeto categoría
                Categoria obj = new Categoria(
                    txtNombre.Text,
                    txtDescripcion.Text
                );

                CategoriaDAO dao = new CategoriaDAO(); //Crear objeto DAO

                int resultado = dao.ActualizarCategoria(obj, idSeleccionado); //Actuzaliza los datos 

                if (resultado > 0)
                {
                    MessageBox.Show("Actualizado");
                    listarDatos();
                }
                else
                {
                    MessageBox.Show("Error");
                }
            }
        }

        //Evento Click para ELIMINAR una categoría 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Verificar que exista un registro seleccionado
            if (idSeleccionado > 0) 
            {
                CategoriaDAO dao = new CategoriaDAO(); //Crear objeto DAO

                int resultado = dao.EliminarCategoria(idSeleccionado); //Elimina la categoria 

                if (resultado > 0) //Verifica el  resultado
                {
                    MessageBox.Show("Eliminado");
                    listarDatos();
                }
                else
                {
                    MessageBox.Show("Error");
                }
            }
        }
        //Evento del ListView
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0) //Verifica que exista una fila seleccionada
            {
                ListViewItem item = listView1.SelectedItems[0]; //Obtene el item seleccionado

                idSeleccionado = int.Parse(item.Text); //Obtiene el ID
                //Muestra datos en los TextBox
                txtNombre.Text = item.SubItems[1].Text;
                txtDescripcion.Text = item.SubItems[2].Text;
            }
        }
        //Evento click para regresar al menu 
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}

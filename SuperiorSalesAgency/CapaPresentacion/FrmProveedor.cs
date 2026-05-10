using SuperiorSalesAgency.CapaDatos;
using SuperiorSalesAgency.CapaEntidad;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperiorSalesAgency.CapaPresentacion
{
    public partial class FrmProveedor : Form
    {
        string nitSeleccionado = "";  //Variable para almacenar el NIT seleccionado
        public FrmProveedor()
        {
            InitializeComponent();
        }
        //Método para listar los proveedores
        private void listarDatos()
        {
            ProveedorDAO dao = new ProveedorDAO();//Objeto DAO 
            DataTable dt = dao.ListaProveedores();//Obtiene los datos 

            listView1.Items.Clear(); //Limpia el ListView
            //Crea las columnas del listView
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("NIT", 100);
                listView1.Columns.Add("Nombre", 120);
                listView1.Columns.Add("Telefono", 120);
                listView1.Columns.Add("Pagina Web", 150);
            }
            //Recorre las filas del DataTable 
            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["NitProveedor"].ToString()); //Crea el item 
                //Agrega los SubItems
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Telefono"].ToString());
                item.SubItems.Add(fila["PaginaWeb"].ToString());
                //Agrega el item al ListView
                listView1.Items.Add(item);
            }
        }
        //Evento load del formulario
        private void FrmProveedor_Load(object sender, EventArgs e)
        {
            listarDatos();
        }
        //Evento Click para GUARDAR 
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Proveedor obj = new Proveedor(txtNit.Text, txtNombre.Text, txtTelefono.Text, txtPaginaWeb.Text); //Objeto Proveedor
            ProveedorDAO dao = new ProveedorDAO(); //Objeto DAO

            int resultado = dao.GuardarProveedor(obj); //Guardar los datos 
            //Verifica los resultados 
            if (resultado > 0)
            {
                MessageBox.Show("Proveedor Guardado");
                listarDatos();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //Evento Click para ACTUALIZAR 
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (nitSeleccionado != "") //Verifica si existe un registro seleccionado
            {
                Proveedor obj = new Proveedor(txtNit.Text, txtNombre.Text, txtTelefono.Text, txtPaginaWeb.Text); //CRea objeto proveedor
                ProveedorDAO dao = new ProveedorDAO(); //Objeto DAO 

                int resultado = dao.ActualizarProveedor(obj, nitSeleccionado); //Actualiza el proveedor
                //Verifica el resultado 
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
        //Evento Click para Eliminar 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (nitSeleccionado != "") //Verifica si existe un registro seleccionado 
            {
                ProveedorDAO dao = new ProveedorDAO(); //Objeto DAO 

                int resultado = dao.EliminarProveedor(nitSeleccionado); //Elimina el provedor 
                //verifica los resultados
                if (resultado > 0)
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
        //Evento al seleccionar un registro del ListView
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)  //Verifica si existe una fila seleccionado 
            {
                ListViewItem item = listView1.SelectedItems[0]; //Obtiene el item seleccionado 

                nitSeleccionado = item.Text;//Obtiene el nit
                //Muestra los datos 
                txtNit.Text = item.SubItems[0].Text;
                txtNombre.Text = item.SubItems[1].Text;
                txtTelefono.Text = item.SubItems[2].Text;
                txtPaginaWeb.Text = item.SubItems[3].Text;
            }
        }
        //Botón para regresar al menú
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}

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
    public partial class FrmDireccionProveedor : Form
    {
        int idSeleccionado = 0; //Variable para almacenar el ID seleccionado
        public FrmDireccionProveedor()
        {
            InitializeComponent();
        }
        //Evento Click del botón para regresar al menu principal 
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
        //Evento al seleccionar un registro del ListView
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0) //Verifica si exista una fila seleccionada
            {
                ListViewItem item = listView1.SelectedItems[0]; //Obtiene item seleccionado 

                idSeleccionado = Convert.ToInt32(item.SubItems[0].Text); //Obtiene el ID
                //Muestra los datos 
                cboProveedor.Text = item.SubItems[1].Text;
                txtCalle.Text = item.SubItems[2].Text;
                txtCiudad.Text = item.SubItems[3].Text;
                txtComuna.Text = item.SubItems[4].Text;
            }
        }
        //Método para cargar los proveedores en el ComboBox
        private void cargarProveedores()
        {
            DireccionProveedorDAO dao = new DireccionProveedorDAO(); //craga objeto DAO 

            cboProveedor.DataSource = dao.CargarProveedores(); //Craga los abjetos al combobox

            cboProveedor.DisplayMember = "Nombre";  //Muestra el nombre del proveedor
            cboProveedor.ValueMember = "NitProveedor";//Guarda el nit como un valor
        }
        //Método para listar las direcciones
        private void listarDatos()
        {
            DireccionProveedorDAO dao = new DireccionProveedorDAO(); //Crear objeto DAO

            DataTable dt = dao.ListaDirecciones(); //Obtiene los datos 

            listView1.Items.Clear(); //Limpia el ListView
            //Recorre las filas del DataTable
            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdDireccion"].ToString()); //Crea el item
                //Agrega el subitems
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Calle"].ToString());
                item.SubItems.Add(fila["Ciudad"].ToString());
                item.SubItems.Add(fila["Comuna"].ToString());

                listView1.Items.Add(item); //Agrega el item al listView
            }
        }
        //Evento Load del formulario
        private void FrmDireccionProveedor_Load(object sender, EventArgs e)
        {
            cargarProveedores(); //Craga los proveedores
            listarDatos(); //Lista los datos 
            //Crea las columnas del ListView
            if (listView1.Columns.Count == 0) 
            {
                listView1.Columns.Add("ID", 50);
                listView1.Columns.Add("Proveedor", 150);
                listView1.Columns.Add("Calle", 120);
                listView1.Columns.Add("Ciudad", 120);
                listView1.Columns.Add("Comuna", 120);
            }
        }
        //Evento Click del botón pra GUARDAR una dirección 
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            DireccionProveedor obj = new DireccionProveedor(cboProveedor.SelectedValue.ToString(),
            txtCalle.Text, txtCiudad.Text, txtComuna.Text); //Objeto dirección

            DireccionProveedorDAO dao = new DireccionProveedorDAO(); //Objeto DAO 

            int resultado = dao.GuardarDireccion(obj); //Guarda los datos 
            //Verfica los resultados 
            if (resultado > 0)
            {
                MessageBox.Show("Dirección Guardada");
                listarDatos();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //Evento Click del botón para ACTUALIZAR una dirección  
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            DireccionProveedor obj = new DireccionProveedor(cboProveedor.SelectedValue.ToString(),
            txtCalle.Text, txtCiudad.Text, txtComuna.Text); //Objeto Dirección 

            DireccionProveedorDAO dao = new DireccionProveedorDAO(); //Objeto DAO 

            int resultado = dao.ActualizarDireccion(obj, idSeleccionado); //Actualiza la dirección
            //Verifica los resultados 
            if (resultado > 0)
            {
                MessageBox.Show("Dirección Actualizada");
                listarDatos();
            }

        }
        //Evento Click del botón para ELIMINAR una dirección 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DireccionProveedorDAO dao = new DireccionProveedorDAO(); //Objeto DAO 

            int resultado = dao.EliminarDireccion(idSeleccionado); //Elimna una dirección 
            //Verifica los resultados 
            if (resultado > 0)
            {
                MessageBox.Show("Dirección Eliminada");
                listarDatos();
            }
        }
    }
}

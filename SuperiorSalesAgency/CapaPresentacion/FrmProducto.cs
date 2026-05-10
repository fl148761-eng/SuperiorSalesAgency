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
    public partial class FrmProducto : Form
    {
        int idSeleccionado = 0; //Variable para almacenar el ID seleccionado
        public FrmProducto()
        {
            InitializeComponent();
        }
        //Método para cargar las categorías y los proveedores
        private void cargarCombos()
        {
            ProductoDAO dao = new ProductoDAO(); //Objeto DAO 

            //Carga las Categorias
            cboCategoria.DataSource = dao.CargarCategorias();
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "IdCategoria";

            //Craga los Proveedores
            cboProveedor.DataSource = dao.CargarProveedores();
            cboProveedor.DisplayMember = "Nombre";
            cboProveedor.ValueMember = "NitProveedor";
        }
        //Método para listar productos
        private void listarDatos()
        {
            ProductoDAO dao = new ProductoDAO(); //Objeto DAO 

            DataTable dt = dao.ListaProductos(); //Obtiene los datos 

            listView1.Items.Clear(); //Limpia el ListView
            //Crea las columnas del ListView
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("ID", 50);
                listView1.Columns.Add("Categoria", 120);
                listView1.Columns.Add("Proveedor", 120);
                listView1.Columns.Add("Nombre", 120);
                listView1.Columns.Add("Precio", 80);
                listView1.Columns.Add("Stock", 80);
            }
            //Recorre las filas del DataTable 
            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdProducto"].ToString()); //Crea el Item 
                //Agrega los subItems 
                item.SubItems.Add(fila["Categoria"].ToString());
                item.SubItems.Add(fila["Proveedor"].ToString());
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Precio"].ToString());
                item.SubItems.Add(fila["Stock"].ToString());

                listView1.Items.Add(item); //Agrea el item al ListView
            }
        }
        //Evento Load del formulario
        private void FrmProducto_Load(object sender, EventArgs e)
        {
            cargarCombos(); //Carga los datos del combobox
            listarDatos(); //Lista los productos 
        }
        //Evento Click del botó para ELIMINAR un producto 
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Producto obj = new Producto(Convert.ToInt32(cboCategoria.SelectedValue), //Crea objeto Porducto 
            cboProveedor.SelectedValue.ToString(), txtNombre.Text,
            Convert.ToDecimal(txtPrecio.Text), Convert.ToInt32(txtStock.Text));

            ProductoDAO dao = new ProductoDAO(); //Objeto DAO 

            int resultado = dao.GuardarProducto(obj); //Guarda los datos 
            //Verifica los resultados 
            if (resultado > 0)
            {
                MessageBox.Show("Producto Guardado");
                listarDatos();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //Evento Click para ACTUALIZAR un producto 
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado > 0) //Verifica que exista un registro seleccionado
            {
                Producto obj = new Producto(Convert.ToInt32(cboCategoria.SelectedValue), cboProveedor.SelectedValue.ToString(),
                    txtNombre.Text,  Convert.ToDecimal(txtPrecio.Text), Convert.ToInt32(txtStock.Text)
                ); //Objeto Producto 

                ProductoDAO dao = new ProductoDAO(); //Objeto DAO 

                int resultado = dao.ActualizarProducto(obj, idSeleccionado); //Actualiza el producto 
                //Verifica el resultado 
                if (resultado > 0)
                {
                    MessageBox.Show("Producto Actualizado");
                    listarDatos();
                }
                else
                {
                    MessageBox.Show("Error");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto");
            }
        }
        //Evento Click del botón para ELIMNAR un producto 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado > 0) //Verifica si existe un registro seleccionado 
            {
                ProductoDAO dao = new ProductoDAO(); //Objeto DAO 

                int resultado = dao.EliminarProducto(idSeleccionado); //Elimna el producto 
                //Verifica el resultado 
                if (resultado > 0)
                {
                    MessageBox.Show("Producto Eliminado");
                    listarDatos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto");
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0) //Verifica que exista una fila seleccionada
            {
                ListViewItem item = listView1.SelectedItems[0]; //Obtiene el item seleccionado 

                idSeleccionado = int.Parse(item.SubItems[0].Text); //Obtiene el ID 
                //Muestra los datos 
                cboCategoria.Text = item.SubItems[1].Text;
                cboProveedor.Text = item.SubItems[2].Text;
                txtNombre.Text = item.SubItems[3].Text;
                txtPrecio.Text = item.SubItems[4].Text;
                txtStock.Text = item.SubItems[5].Text;
            }
        }
        //Botón para regresar al menú principal
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}

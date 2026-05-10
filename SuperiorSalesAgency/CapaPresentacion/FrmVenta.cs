using SuperiorSalesAgency.CapaDatos;
using SuperiorSalesAgency.CapaEntidad;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperiorSalesAgency.CapaPresentacion
{
    public partial class FrmVenta : Form
    {
        decimal totalGeneral = 0; //Variable para almacenar el total general
        public FrmVenta()
        {
            InitializeComponent();
        }
        //Método para cargar clientes en el ComboBox
        private void cargarClientes()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una Tabla temporal 

            string consulta = "SELECT NitCliente, Nombre FROM Cliente"; //Consulta SQL 

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador SQL    

            da.Fill(dt); //Llena el DataTable 
            //Muestra los datos en los ComboBox
            cboCliente.DataSource = dt;
            cboCliente.DisplayMember = "Nombre";
            cboCliente.ValueMember = "NitCliente";
        }
        //Método para cargar productos en el ComboBox
        private void cargarProductos()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion 

            DataTable dt = new DataTable(); //Crea un tabla temporal 

            string consulta = "SELECT IdProducto, Nombre, Precio FROM Producto"; //Consulta SQL 

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //adaptador sql 

            da.Fill(dt); //Llena el DataTable 
            //Muestra los datos a los comboBox
            cboProducto.DataSource = dt;
            cboProducto.DisplayMember = "Nombre";
            cboProducto.ValueMember = "IdProducto";
        }
        //Evento Load del formulario
        private void FrmVenta_Load(object sender, EventArgs e)
        {
            cargarClientes(); //Carga los clientes
            cargarProductos();//Carga los productos 

            dtpFecha.Value = DateTime.Now; //Muestra la fecha actual 
            //Configuraciones del listView
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            //Crea las columnas del ListVew
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("ID Producto", 80);
                listView1.Columns.Add("Producto", 150);
                listView1.Columns.Add("Precio", 80);
                listView1.Columns.Add("Cantidad", 80);
                listView1.Columns.Add("Subtotal", 100);
            }

        }
        //Evento al seleccionar un producto
        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProducto.SelectedIndex != -1) //Verifica que exista un producto seleccionado
            {
                DataRowView fila = (DataRowView)cboProducto.SelectedItem; //Obtiene la fila seleccionada 
                txtPrecio.Text = fila["Precio"].ToString(); //Muestra el preco del producto 
            }
        }
        //Evento para calcular el Subtotal automáticamente
        private void txtSubtotal_TextChanged(object sender, EventArgs e)
        {
            if (txtCantidad.Text != "" && txtPrecio.Text != "") //Verifica que los campos tengan datos
            {
                decimal precio = Convert.ToDecimal(txtPrecio.Text); //Comvertir datos 
                int cantidad = Convert.ToInt32(txtCantidad.Text);

                decimal subtotal = precio * cantidad; //Calcula el SubTotal 
                txtSubtotal.Text = subtotal.ToString(); //Muestra el subTotal 
            }
        }
        //Boton para Agregar un producto al detalle 
        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            decimal subtotal = Convert.ToDecimal(txtSubtotal.Text); //Obtiene el subtotal del producto 

            ListViewItem item = new ListViewItem(cboProducto.SelectedValue.ToString()); //Crea el item 
            //Agrega los SubItems 
            item.SubItems.Add(cboProducto.Text);
            item.SubItems.Add(txtPrecio.Text);
            item.SubItems.Add(txtCantidad.Text);
            item.SubItems.Add(txtSubtotal.Text);
            //Agrega el Item al ListView
            listView1.Items.Add(item);

            totalGeneral += subtotal; //Suma el subtotal al total general
            decimal descuento = 0; //Variable del descuento 
            //Verifica el descuento 
            if (txtDescuento.Text != "")
            {
                descuento = Convert.ToDecimal(txtDescuento.Text);
            }

            txtTotal.Text = (totalGeneral - descuento).ToString(); //Calcula el total final 
            //Limpian los campos 
            txtCantidad.Clear();
            txtSubtotal.Clear();
        }
        //Boton para retirar un producto del detalle 
        private void btnQuitarProducto_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0) //Verifica que exista una fila seleccionada
            {
                decimal subtotal = Convert.ToDecimal(listView1.SelectedItems[0].SubItems[4].Text); //Obtene el subtotal del producto

                totalGeneral -= subtotal; //Resta el subtotal 

                decimal descuento = 0; //Variable del descuento 
                //Verifica el descuento 
                if (txtDescuento.Text != "")
                {
                    descuento = Convert.ToDecimal(txtDescuento.Text);
                }

                txtTotal.Text = (totalGeneral - descuento).ToString(); //Actualiza el Total 

                listView1.Items.Remove(listView1.SelectedItems[0]); //Elimina el producto seleccionado 
            }
        }
        //Boton para GUARDAR la venta 
        private void btnGuardarVenta_Click(object sender, EventArgs e)
        {
            decimal descuento = 0; //Variable del descuento
            //Verifica el descuento 
            if (txtDescuento.Text != "")
            {
                descuento = Convert.ToDecimal(txtDescuento.Text);
            }
            //Objeto venta 
            Venta venta = new Venta(cboCliente.SelectedValue.ToString(), dtpFecha.Value, descuento, Convert.ToDecimal(txtTotal.Text));
            VentaDAO ventaDAO = new VentaDAO(); //Objeto DAO 

            int idVentaGenerado = ventaDAO.GuardarVenta(venta); //Guarda la venta 
            DetalleVentaDAO detalleDAO = new DetalleVentaDAO(); //objeto detalle DAO
            //Recorre los productos del ListView
            foreach (ListViewItem item in listView1.Items)
            {
                //Objeto detalle
                DetalleVenta detalle = new DetalleVenta(idVentaGenerado,
                    Convert.ToInt32(item.SubItems[0].Text),
                    Convert.ToDecimal(item.SubItems[2].Text),
                    Convert.ToInt32(item.SubItems[3].Text),
                    Convert.ToDecimal(item.SubItems[4].Text)
                );

                detalleDAO.GuardarDetalle(detalle); //Guarda el detalle 

                //Descuenta el Stock del producto 
                detalleDAO.DescontarStock(Convert.ToInt32(item.SubItems[0].Text), Convert.ToInt32(item.SubItems[3].Text));
            }

            MessageBox.Show("Venta guardada correctamente");

            listView1.Items.Clear(); //Limpia el ListView
            //Limpia los campos
            txtCantidad.Clear();
            txtPrecio.Clear();
            txtSubtotal.Clear();
            txtDescuento.Clear();
            txtTotal.Clear();

            totalGeneral = 0; //Reinicia el total general
        }
        //Evento para calcular subtotal automáticamente
        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            if (txtCantidad.Text != "" && txtPrecio.Text != "") //Verifica que los campos tengan datos
            {
                decimal precio;
                int cantidad;

                bool precioValido = decimal.TryParse(txtPrecio.Text, out precio); //Valida el precio

                bool cantidadValida = int.TryParse(txtCantidad.Text, out cantidad); //Valida la cantidad 
                //Verifica las validaciones 
                if (precioValido && cantidadValida)
                {
                    decimal subtotal = precio * cantidad; //Calcula el subTotal 
                    txtSubtotal.Text = subtotal.ToString();//Muestra el SubTotal 
                }
            }
        }
        //Boton para regresar al menú principal 
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}

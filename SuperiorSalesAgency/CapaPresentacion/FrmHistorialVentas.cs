using SuperiorSalesAgency.CapaDatos;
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
    public partial class FrmHistorialVentas : Form
    {
        int idVentaSeleccionada = 0; //Variable para almacenar el ID de la venta seleccionada
        public FrmHistorialVentas()
        {
            InitializeComponent();
        }
        //Método para listar las ventas
        private void listarVentas()
        {
            HistorialVentaDAO dao = new HistorialVentaDAO(); //Objeto DAO 

            DataTable dt = dao.ListaVentas(); //Obtiene los datos 

            listViewVentas.Items.Clear(); //Limpia el listView
            //Recorre las filas del DataTable
            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdVenta"].ToString()); //Crea el item 
                //Agrega los subitems 
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Fecha"].ToString());
                item.SubItems.Add(fila["Descuento"].ToString());
                item.SubItems.Add(fila["Total"].ToString());
                //Agrega el item al ListView
                listViewVentas.Items.Add(item);
            }
        }
        //Evento Load del formulario
        private void FrmHistorialVentas_Load(object sender, EventArgs e)
        {
            listarVentas(); //Lista de las ventas

            //Crea las columnas del listView de ventas 
            if (listViewVentas.Columns.Count == 0)
            {
                listViewVentas.Columns.Add("ID Venta", 80);
                listViewVentas.Columns.Add("Cliente", 150);
                listViewVentas.Columns.Add("Fecha", 120);
                listViewVentas.Columns.Add("Descuento", 100);
                listViewVentas.Columns.Add("Total", 100);
            }

            //Crea las columnas del listView de detalles de ventas 
            if (listViewDetalle.Columns.Count == 0)
            {
                listViewDetalle.Columns.Add("Producto", 150);
                listViewDetalle.Columns.Add("Precio", 80);
                listViewDetalle.Columns.Add("Cantidad", 80);
                listViewDetalle.Columns.Add("Subtotal", 100);
            }

        }
        //Método para mostrar el detalle de una venta
        private void mostrarDetalle(int idVenta)
        {
            HistorialVentaDAO dao = new HistorialVentaDAO(); //Objeto DAO 

            DataTable dt = dao.DetalleVenta(idVenta); //Obtene el detalle de la venta

            listViewDetalle.Items.Clear(); //Limpa el listView
            //Recorre las filas del DataTable 
            foreach (DataRow fila in dt.Rows) 
            {
                ListViewItem item = new ListViewItem(fila["Nombre"].ToString()); //CRea el item 
                //Agrega los SubItems 
                item.SubItems.Add(fila["Precio"].ToString());
                item.SubItems.Add(fila["Cantidad"].ToString());
                item.SubItems.Add(fila["Subtotal"].ToString());
                //Agrega el item al ListView
                listViewDetalle.Items.Add(item);
            }
        }
        //Evento al seleccionar una venta
        private void listViewVentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewVentas.SelectedItems.Count > 0) //Verifica si existe una fila seleccionada
            {
                ListViewItem item = listViewVentas.SelectedItems[0]; //Obtiene el item seleccionado 

                idVentaSeleccionada = Convert.ToInt32(item.SubItems[0].Text); //Obtiene el ID de la venta 

                mostrarDetalle(idVentaSeleccionada); //Muestra el detalle de la venta 
            }
        }
        //Evento Click para regresar al menú principal 
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}

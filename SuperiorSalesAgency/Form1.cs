using SuperiorSalesAgency.CapaPresentacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperiorSalesAgency
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Ayuda abrir el formulario de clientes
        private void btnCliente_Click(object sender, EventArgs e)
        {
            FrmCliente frm = new FrmCliente();
            frm.Show(); //Muestar el formulario de Clientes
            this.Hide(); //Oculta el menu principal 
        }
        //Ayuda abrir el formulario de Proveedores
        private void btnProveedor_Click(object sender, EventArgs e)
        {
            FrmProveedor frm = new FrmProveedor();
            frm.Show();
            this.Hide();
        }
        //Ayuda abrir el formulario de Categoria
        private void btnCategoria_Click(object sender, EventArgs e)
        {
            FrmCategoria frm = new FrmCategoria();
            frm.Show();
            this.Hide();
        }
        //Ayuda abrir el formulario de Porductos
        private void btnProducto_Click(object sender, EventArgs e)
        {
            FrmProducto frm = new FrmProducto();
            frm.Show();
            this.Hide();
        }
        //Ayuda abrir el formulario de Ventas
        private void button1_Click(object sender, EventArgs e)
        {
            FrmVenta frm = new FrmVenta();
            frm.Show();
            this.Hide();
        }
        //Ayuda abrir el formulario de Historial
        private void btnHistorial_Click(object sender, EventArgs e)
        {
            FrmHistorialVentas frm = new FrmHistorialVentas();
            frm.Show();
            this.Hide();
        }
        //Ayuda abrir el formulario de Direccion de Clientes
        private void button2_Click(object sender, EventArgs e)
        {
            FrmDireccionCliente frm = new FrmDireccionCliente();
            frm.Show();
            this.Hide();
        }
        //Ayuda abrir el formulario de Direccion de Proveedores
        private void btnDireccionProveedor_Click(object sender, EventArgs e)
        {
            FrmDireccionProveedor frm = new FrmDireccionProveedor();
            frm.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            FrmTelefono frm = new FrmTelefono();
            frm.Show();
            this.Hide();

        }
    }
}

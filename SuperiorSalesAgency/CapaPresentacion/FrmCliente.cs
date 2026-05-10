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
    public partial class FrmCliente : Form
    {
        string nitSeleccionado = ""; //Variable para almacenar el NIT seleccionado
        public FrmCliente()
        {
            InitializeComponent();
        }
        //Metodo para LISTAR los clientes
        private void listarDatos()
        {
            ClienteDAO dao = new ClienteDAO(); //CRea objeto DAO 
            DataTable dt = dao.ListaClientes(); //Obtiene datos 

            listView1.Items.Clear(); //Limpia el listView
            //Crea las columnas del ListView
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("NIT", 100);
                listView1.Columns.Add("Nombre", 120);
                listView1.Columns.Add("Apellidos", 120);
            }
            //Recorre las filas del listView
            foreach (DataRow fila in dt.Rows)
            {
                //Crea el Item 
                ListViewItem item = new ListViewItem(fila["NitCliente"].ToString());
                //Agrega los subItems 
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Apellidos"].ToString());

                listView1.Items.Add(item); //Agrega item al listView
            }
        }
        //Evento Load del formulario
        private void FrmCliente_Load(object sender, EventArgs e)
        {
            listarDatos();
        }
        //Evento click del botón para GUARDAR clientes 
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente(txtNit.Text, txtNombre.Text, txtApellido.Text); //Crea objeto cliente
            ClienteDAO dao = new ClienteDAO(); //Crea objeto DAO 

            int resultado = dao.GuardarCliente(cliente); //Guarda los datos 

            if (resultado > 0) //Verifica el resultado 
            {
                MessageBox.Show("Cliente Guardado");
                listarDatos();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //Evento Clcik del botón para ACTUZALIZAR un cliente 
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (nitSeleccionado != "") //Verificar que exista un registro seleccionado
            {
                Cliente cliente = new Cliente(txtNit.Text, txtNombre.Text, txtApellido.Text); //Crea objeto cliente 
                ClienteDAO dao = new ClienteDAO(); //Crea objeto DAO 

                int resultado = dao.ActualizarCliente(cliente, nitSeleccionado); //Actuzaliza los datos 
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
        //Evento Click del botón para ELIMINAR un cliente 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (nitSeleccionado != "") //Verificar que exista un registro seleccionado
            {
                ClienteDAO dao = new ClienteDAO(); //Crea objeto DAO 

                int resultado = dao.EliminarCliente(nitSeleccionado); //Elimina el registro del cliente 
                //Verifica el resultado 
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
            if (listView1.SelectedItems.Count > 0) //Verifica que exista una fila seleccionada
            {
                ListViewItem item = listView1.SelectedItems[0]; //Obtene el item seleccionado

                nitSeleccionado = item.Text; //Obtiene el NIT
                //Muestra los datos en los TextBox
                txtNit.Text = item.SubItems[0].Text;
                txtNombre.Text = item.SubItems[1].Text;
                txtApellido.Text = item.SubItems[2].Text;
            }
        }
        //Evento Click del boton para regresar al menú principal 
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}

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
    public partial class FrmDireccionCliente : Form
    {
        int idSeleccionado = 0; //Variable para almacenar el ID seleccionado
        public FrmDireccionCliente()
        {
            InitializeComponent();
        }
        //Método para cargar los clientes en el ComboBox
        private void cargarClientes()
        {
            DireccionClienteDAO dao = new DireccionClienteDAO(); //Crea objeto DAO

            cboCliente.DataSource = dao.CargarClientes(); //Carga datos al ComboBox

            cboCliente.DisplayMember = "Nombre"; //Muestra el nombre del cliente
            cboCliente.ValueMember = "NitCliente";//Guarda el nit como un valor
        }
        //Método para listar las direcciones
        private void listarDatos()
        {
            DireccionClienteDAO dao = new DireccionClienteDAO(); //Crea objeto DAO 

            DataTable dt = dao.ListaDirecciones(); //Obtiene los datos 

            listView1.Items.Clear(); //Limpa el ListView
            //Recorre las filas del DataTable
            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdDireccion"].ToString()); //Crea el item 
                //Agrega los subitems
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Calle"].ToString());
                item.SubItems.Add(fila["Ciudad"].ToString());
                item.SubItems.Add(fila["Comuna"].ToString());

                listView1.Items.Add(item); //Agrega el item al ListView
            }
        }
        //Evento Load del formulario
        private void FrmDireccionCliente_Load(object sender, EventArgs e)
        {
            cargarClientes(); //Carga los clientes 
            listarDatos(); //Lista los datos 
            //Crea las columnas del ListView
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("ID", 50);
                listView1.Columns.Add("Cliente", 150);
                listView1.Columns.Add("Calle", 120);
                listView1.Columns.Add("Ciudad", 120);
                listView1.Columns.Add("Comuna", 120);
            }

        }
        //Evento click del botón para GUARDAR una direccion del cliente 
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            DireccionCliente obj = new DireccionCliente(cboCliente.SelectedValue.ToString(), 
                txtCalle.Text, txtCiudad.Text, txtComuna.Text); //Crea objeto dirección

            DireccionClienteDAO dao = new DireccionClienteDAO(); //Objeto DAO 

            int resultado = dao.GuardarDireccion(obj); //Guarda los datos 
            //Verifica el resultado 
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
        //Evento al seleccionar un registro del ListView
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0) //Verifica que exista una fila seleccionada
            {
                ListViewItem item = listView1.SelectedItems[0]; //Obtene el item seleccionado

                idSeleccionado = Convert.ToInt32(item.SubItems[0].Text); //Obtiene el ID 
                //Muestra los datos 
                cboCliente.Text = item.SubItems[1].Text;
                txtCalle.Text = item.SubItems[2].Text;
                txtCiudad.Text = item.SubItems[3].Text;
                txtComuna.Text = item.SubItems[4].Text;
            }
        }
        //Evento click del botón para ACTUALIZAR la dirección 
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            DireccionCliente obj = new DireccionCliente(cboCliente.SelectedValue.ToString(),
            txtCalle.Text, txtCiudad.Text, txtComuna.Text); //Crea objeto dirección

            DireccionClienteDAO dao = new DireccionClienteDAO(); //Objeto DAO 

            int resultado = dao.ActualizarDireccion(obj, idSeleccionado); //Actualiza el dato
            //Verifica el resultado 
            if (resultado > 0)
            {
                MessageBox.Show("Direccion Actualizada");
                listarDatos();
            }
        }
        //Evento Click para ELIMINAR una dirección 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DireccionClienteDAO dao = new DireccionClienteDAO(); //Objeto DAO 

            int resultado = dao.EliminarDireccion(idSeleccionado); //Elimina el registro 
            //Verifica el resultado 
            if (resultado > 0)
            {
                MessageBox.Show("Dirección Eliminada");
                listarDatos();
            }
        }
        //Evento Click par regresar al menú principal 
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}

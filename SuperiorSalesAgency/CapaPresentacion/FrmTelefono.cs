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
    public partial class FrmTelefono : Form
    {
        int idSeleccionado = 0; //Variable para almacenar el ID seleccionado
        public FrmTelefono()
        {
            InitializeComponent();
        }
        //Metodo para CARGAR los clientes
        private void cargarClientes()
        {
            TelefonoDAO dao = new TelefonoDAO(); //Objeto DAO 

            cboCliente.DataSource = dao.CargarClientes();  //Carga los abjetos al combobox

            cboCliente.DisplayMember = "Nombre"; //Muestra el nombre del Cliente 
            cboCliente.ValueMember = "NitCliente"; //Muestra el NIT del cliente 
        }
        //Metodo para LISTAR los datos 
        private void listarDatos()
        {
            TelefonoDAO dao = new TelefonoDAO(); //Objeto DAO 

            DataTable dt = dao.ListaTelefonos(); //Obtiene los datos 

            listView1.Items.Clear(); //Limpia el ListView
            //Crea las columnas del ListView
            if (listView1.Columns.Count == 0) 
            {
                listView1.Columns.Add("ID", 50);
                listView1.Columns.Add("Cliente", 150);
                listView1.Columns.Add("Numero", 120);
            }
            //Recorre las filas del DataTable
            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdTelefono"].ToString()); //Crea el item
                //Agrega los SubItems 
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Numero"].ToString());
                //Agrega el Item al ListView
                listView1.Items.Add(item);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }

        private void FrmTelefono_Load(object sender, EventArgs e)
        {
            cargarClientes();
            listarDatos();
        }
        //Evento Click del botón pra GUARDAR un telefono
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Telefono obj = new Telefono(cboCliente.SelectedValue.ToString(), txtNumero.Text); //Objeto Telefono 

            TelefonoDAO dao = new TelefonoDAO(); //Objeto DAO 
            //Verifica los resultados
            int resultado = dao.GuardarTelefono(obj);

            if (resultado > 0)
            {
                MessageBox.Show("Teléfono Guardado");

                listarDatos();
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            

            if (listView1.SelectedItems.Count > 0) //Verifica si exista una fila seleccionada
            {
                ListViewItem item = listView1.SelectedItems[0];  //Obtiene item seleccionado 

                idSeleccionado = Convert.ToInt32(item.SubItems[0].Text); //Obtiene el ID
                //Muestra los datos 
                cboCliente.Text = item.SubItems[1].Text;
                txtNumero.Text = item.SubItems[2].Text;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Telefono obj = new Telefono(cboCliente.SelectedValue.ToString(), txtNumero.Text);  //Objeto Telefono 

            TelefonoDAO dao = new TelefonoDAO();//Objeto DAO 

            int resultado = dao.ActualizarTelefono(obj, idSeleccionado); //Actualiza el telefono 
            //Verifica los resultados 
            if (resultado > 0)
            {
                MessageBox.Show("Teléfono Actualizado");

                listarDatos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            TelefonoDAO dao = new TelefonoDAO(); //Objeto DAO 

            int resultado = dao.EliminarTelefono(idSeleccionado);  //Elimina un telefono 
            //Verifica los resultados 
            if (resultado > 0)
            {
                MessageBox.Show("Teléfono Eliminado");
                listarDatos();
            }
        }
    }
}

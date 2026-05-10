using SuperiorSalesAgency.CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaDatos
{
    public class DireccionClienteDAO //Clase DireccionClienteDAO se encarga de realizar las operaciones de la tabla DirecciónCliente en la base de datos
    {
        //Métod para GUARDAR una dirección de un cliente 
        public int GuardarDireccion(DireccionCliente obj)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea una conxion con la BD
            //Consulta SQL para ingresar los datos 
            string query = @"INSERT INTO DireccionCliente (NitCliente, Calle, Ciudad, Comuna) VALUES
                            (@nitcliente, @calle, @ciudad, @comuna)";
            //Crea comando SQL
            SqlCommand cmd = new SqlCommand(query, conex);
            //Envia lso parametros 
            cmd.Parameters.AddWithValue("@nitcliente", obj.NitCliente);
            cmd.Parameters.AddWithValue("@calle", obj.Calle);
            cmd.Parameters.AddWithValue("@ciudad", obj.Ciudad);
            cmd.Parameters.AddWithValue("@comuna", obj.Comuna);

            conex.Open(); //Abre la conexion
            //Ejecuta la consulta 
            resultado = cmd.ExecuteNonQuery();
            conex.Close(); //Cierra la conexión 

            return resultado;
        }

        //Metodo para LISTAR todas las direciones de los clientes
        public DataTable ListaDirecciones()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion 

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consulta SQL para mostrar los datos 
            string consulta = @"SELECT d.IdDireccion, c.Nombre, d.Calle, d.Ciudad, d.Comuna FROM DireccionCliente d
            INNER JOIN Cliente c ON d.NitCliente = c.NitCliente";
            //Adaptador SQL 
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            //Llena el DataTable
            da.Fill(dt);
            return dt;
        }

        //Método para cargar los clientes
        public DataTable CargarClientes()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crear conexión

            DataTable dt = new DataTable(); //Crea tabla temporal
            //Consulta SQL 
            string consulta = "SELECT NitCliente, Nombre FROM Cliente";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 
            da.Fill(dt); //Llena DataTable 
            return dt;
        }

        //Método para actualizar una dirección
        public int ActualizarDireccion(DireccionCliente obj, int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql para actualizar una direción de un cliente 
            string query = @"UPDATE DireccionCliente SET NitCliente=@nitcliente, Calle=@calle, Ciudad=@ciudad, Comuna=@comuna
             WHERE IdDireccion=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea comando sql 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nitcliente", obj.NitCliente);
            cmd.Parameters.AddWithValue("@calle", obj.Calle);
            cmd.Parameters.AddWithValue("@ciudad", obj.Ciudad);
            cmd.Parameters.AddWithValue("@comuna", obj.Comuna);
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open();//Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la actualización 
            conex.Close(); //Cierra la conexión

            return resultado;
        }

        //Método para ELIMINAR una dirección 
        public int EliminarDireccion(int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql para eliminar 
            string query = "DELETE FROM DireccionCliente WHERE IdDireccion=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea comando sql 
            //envia un parametro 
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open();//abrea la conexión
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la eliminación 
            conex.Close(); //Cierra la conexion 

            return resultado;
        }
    }
}

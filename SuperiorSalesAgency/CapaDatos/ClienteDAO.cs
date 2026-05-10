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
    public class ClienteDAO //Clase ClienteDAO se encarga de realizar las operaciones de la tabla Cliente en la base de datos
    {
        //Método para GUARDAR un cliente 
        public int GuardarCliente(Cliente obj)
        {
            int resultado = 0;

            SqlConnection conexSQL = Conexion.GetConexion().crearConexion(); //Permite la conexion en la Base de Datos
            //Consulta a Sql para insertar datos
            string query = "INSERT INTO Cliente (NitCliente, Nombre, Apellidos) VALUES(@nit, @nombre, @apellidos)";
            //Crea comando Sql
            SqlCommand cmd = new SqlCommand(query, conexSQL);
            //Envia los parametros
            cmd.Parameters.AddWithValue("@nit", obj.Nit);
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", obj.Apellidos);

            conexSQL.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta 
            conexSQL.Close(); //Cierra la conexion 

            return resultado;
        }

        //Método para listar todos los clientes
        public DataTable ListaClientes()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexión
            DataTable dt = new DataTable();//Crea una tabla temporal
            //Consulta en sql
            string consulta = "SELECT * FROM Cliente";
            //Adaptador sql
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt); //Llena el DataTable

            return dt;
        }

        //Método para  ACTUALIZAR un cliente 
        public int ActualizarCliente(Cliente obj, string nit)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta en sql que permite actualizar un cliente 
            string query = "UPDATE Cliente SET Nombre=@nombre, Apellidos=@apellidos WHERE NitCliente=@nit";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea comando 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nit", nit);
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", obj.Apellidos);

            conex.Open(); //Abre la conexion 
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la actualización 
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Método para ELIMINAR un cliente 
        public int EliminarCliente(string nit)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta en sql que permite la eliminación de un cliente 
            string query = "DELETE FROM Cliente WHERE NitCliente=@nit";

            SqlCommand cmd = new SqlCommand(query, conex); //Cea comando 
            cmd.Parameters.AddWithValue("@nit", nit); //Envia el parametro 

            conex.Open(); //Abre la conexio
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la eliminación 
            conex.Close(); //Cierra la conexion 

            return resultado;
        }
    }
}

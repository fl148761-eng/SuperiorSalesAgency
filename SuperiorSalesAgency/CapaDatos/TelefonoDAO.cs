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
    public class TelefonoDAO
    {
        //Metodo para GUARDAR un telefono
        public int GuardarTelefono(Telefono obj)
        {
            int resultado = 0; 

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta SQL 
            string query = @"INSERT INTO Telefono (NitCliente, Numero) VALUES (@nitcliente, @numero)";
            //Comando sql 
            SqlCommand cmd = new SqlCommand(query, conex);
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nitcliente", obj.NitCliente);
            cmd.Parameters.AddWithValue("@numero", obj.Numero);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta 
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metodo para LISTAR los telefonos 
        public DataTable ListaTelefonos()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consulta SQL 
            string consulta = @"SELECT t.IdTelefono, c.Nombre, t.Numero FROM Telefono t INNER JOIN Cliente c ON t.NitCliente = c.NitCliente";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 

            da.Fill(dt); //Llena el DataTable

            return dt;
        }

        //Metodo para CARGAR los clientes 
        public DataTable CargarClientes()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion();//Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 

            string consulta = "SELECT NitCliente, Nombre FROM Cliente"; //Consulta SQL 

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 

            da.Fill(dt); //Llena el DataTable

            return dt;
        }

        //Metodo para ELIMINAR telefono
        public int EliminarTelefono(int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Crea la conexion 
            //Consulta Sql para eliminar el registro de un telefono 
            string query = "DELETE FROM Telefono WHERE IdTelefono=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL 
            //Envia el parametro 
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open();//Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la eliminacion 

            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metodo para ACTUALIZAR el telefono
        public int ActualizarTelefono(Telefono obj, int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Crea la conexion

            string query = @"UPDATE Telefono SET NitCliente=@nitcliente, Numero=@numero WHERE IdTelefono=@id"; //Cosnulta SQL 

            SqlCommand cmd = new SqlCommand(query, conex); //Crea Comando sql 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nitcliente", obj.NitCliente);
            cmd.Parameters.AddWithValue("@numero", obj.Numero);
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open();//Abre la conexion
            //Ejecuta la actualizacion 
            resultado = cmd.ExecuteNonQuery();

            conex.Close();//Cierra la conexion

            return resultado;
        }
    }
}

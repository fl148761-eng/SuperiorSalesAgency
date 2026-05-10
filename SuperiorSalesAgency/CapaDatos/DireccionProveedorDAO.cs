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
    public class DireccionProveedorDAO //Clase DireccionProveedorDAO se encarga de realizar las operaciones de la tabla DireccionProveedor en la base de datos
    {
        //Método para GUARDAR una direccion de proveedores
        public int GuardarDireccion(DireccionProveedor obj)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion con la BD
            //Consulta sql para ingresar datos 
            string query = @"INSERT INTO DireccionProveedor (NitProveedor, Calle, Ciudad, Comuna) VALUES
             (@nitproveedor, @calle, @ciudad, @comuna)";
            SqlCommand cmd = new SqlCommand(query, conex); //Crea un comando sql 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nitproveedor", obj.NitProveedor);
            cmd.Parameters.AddWithValue("@calle", obj.Calle);
            cmd.Parameters.AddWithValue("@ciudad", obj.Ciudad);
            cmd.Parameters.AddWithValue("@comuna", obj.Comuna);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta 
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Método para LISTAR todas las direciones de los clientes
        public DataTable ListaDirecciones()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consulta SQL para mostrar los datos 
            string consulta = @"SELECT d.IdDireccion, p.Nombre, d.Calle, d.Ciudad, d.Comuna FROM DireccionProveedor d
                INNER JOIN Proveedor p ON d.NitProveedor = p.NitProveedor";
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 

            da.Fill(dt); //Llena el DataTAble

            return dt;
        }

        //Método para cargar los clientes
        public DataTable CargarProveedores()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable();//Crea tabla temporal
            //Consulta SQL 
            string consulta = "SELECT NitProveedor, Nombre FROM Proveedor";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 
            da.Fill(dt); //Llena DataTable

            return dt;
        }

        ////Método para actualizar una dirección
        public int ActualizarDireccion(DireccionProveedor obj, int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta SQL para actualizar una direccion de un proveedor
            string query = @"UPDATE DireccionProveedor SET NitProveedor=@nitproveedor, Calle=@calle, Ciudad=@ciudad,
             Comuna=@comuna WHERE IdDireccion=@id";

            SqlCommand cmd = new SqlCommand(query, conex);  //Crea comando sql 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nitproveedor", obj.NitProveedor);
            cmd.Parameters.AddWithValue("@calle", obj.Calle);
            cmd.Parameters.AddWithValue("@ciudad", obj.Ciudad);
            cmd.Parameters.AddWithValue("@comuna", obj.Comuna);
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta para actualizar
            conex.Close(); //Cierra la conexión

            return resultado;
        }

        //Método para ELIMINAR una dirección 
        public int EliminarDireccion(int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta SQL para la eliminación
            string query = "DELETE FROM DireccionProveedor WHERE IdDireccion=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea el comando SQL 
            //Envia el parametro 
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //ejecuta la consulta
            conex.Close(); //Cierra la conexion

            return resultado;
        }
    }
}

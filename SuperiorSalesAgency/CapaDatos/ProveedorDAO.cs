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
    public class ProveedorDAO
    {
        //Metodo para GUARDAR proveedores
        public int GuardarProveedor(Proveedor obj)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql 
            string query = "INSERT INTO Proveedor (NitProveedor, Nombre, Telefono, PaginaWeb) VALUES (@nit, @nombre, @telefono, @paginaweb)";
            //Comando sql 
            SqlCommand cmd = new SqlCommand(query, conex);
            //Envia los parametros
            cmd.Parameters.AddWithValue("@nit", obj.NitProveedor);
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@telefono", obj.Telefono);
            cmd.Parameters.AddWithValue("@paginaweb", obj.PaginaWeb);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta 
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metodo para lsitar los proveedores
        public DataTable ListaProveedores()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consulta sql 
            string consulta = "SELECT * FROM Proveedor";
            //Adaptador sql 
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt); //Llena el DataTable 

            return dt;
        }

        //Metod para ACTUALIZAR proveedor
        public int ActualizarProveedor(Proveedor obj, string nit)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consuta sql 
            string query = "UPDATE Proveedor SET Nombre=@nombre, Telefono=@telefono, PaginaWeb=@paginaweb WHERE NitProveedor=@nit";
            //Comando sql 
            SqlCommand cmd = new SqlCommand(query, conex);
            //envia los parametros 
            cmd.Parameters.AddWithValue("@nit", nit);
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@telefono", obj.Telefono);
            cmd.Parameters.AddWithValue("@paginaweb", obj.PaginaWeb);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta para actualizar
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metod para ELIMINAR proveedor
        public int EliminarProveedor(string nit)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql 
            string query = "DELETE FROM Proveedor WHERE NitProveedor=@nit";
            //Comando sql 
            SqlCommand cmd = new SqlCommand(query, conex);
            //Envia el parametro 
            cmd.Parameters.AddWithValue("@nit", nit);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //ejecuta la consulta para la eliminacion 
            conex.Close(); //Cierra la conexion

            return resultado;
        }
    }
}

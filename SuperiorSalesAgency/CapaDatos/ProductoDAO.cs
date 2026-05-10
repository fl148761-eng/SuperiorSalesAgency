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
    public class ProductoDAO
    {
        //Metodo para GUARDAR un producto 
        public int GuardarProducto(Producto obj)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql
            string query = @"INSERT INTO Producto (IdCategoria, NitProveedor, Nombre, Precio, Stock) 
                VALUES (@idcategoria, @nitproveedor, @nombre, @precio, @stock)";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea un comando sql 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@idcategoria", obj.IdCategoria);
            cmd.Parameters.AddWithValue("@nitproveedor", obj.NitProveedor);
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@precio", obj.Precio);
            cmd.Parameters.AddWithValue("@stock", obj.Stock);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta 
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metod para listar todos los productos 
        public DataTable ListaProductos()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consulta sql 
            string consulta = @"SELECT p.IdProducto, c.Nombre AS Categoria, pr.Nombre AS Proveedor, p.Nombre, p.Precio, p.Stock
             FROM Producto p INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria
             INNER JOIN Proveedor pr ON p.NitProveedor = pr.NitProveedor";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 
            da.Fill(dt); //Llena el DataTable 

            return dt;
        }

        //Metodo pata ACTUALIZAR un producto
        public int ActualizarProducto(Producto obj, int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql 
            string query = @"UPDATE Producto SET IdCategoria=@idcategoria, NitProveedor=@nitproveedor, Nombre=@nombre,
             Precio=@precio, Stock=@stock WHERE IdProducto=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando sql 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@idcategoria", obj.IdCategoria);
            cmd.Parameters.AddWithValue("@nitproveedor", obj.NitProveedor);
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@precio", obj.Precio);
            cmd.Parameters.AddWithValue("@stock", obj.Stock);
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta para actualizar un producto 
            conex.Close(); //cierra la conexion

            return resultado;
        }

        //Metodo para ELIMINAR un producto 
        public int EliminarProducto(int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql 
            string query = "DELETE FROM Producto WHERE IdProducto=@id";
            //Comando sql 
            SqlCommand cmd = new SqlCommand(query, conex);
            //Envia el parametro 
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta para la eliminación
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metodo para cargar las categorias
        public DataTable CargarCategorias()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consulta sql 
            string consulta = "SELECT IdCategoria, Nombre FROM Categoria";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 

            da.Fill(dt); //Llena el DataTable 

            return dt;
        }

        //Metodo para cargar los proveedores
        public DataTable CargarProveedores()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consuta sql 
            string consulta = "SELECT NitProveedor, Nombre FROM Proveedor";
            //Adaptador sql 
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt);//Llena DataTable

            return dt;
        }
    }
}

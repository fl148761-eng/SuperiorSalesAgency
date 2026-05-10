using SuperiorSalesAgency.CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaDatos
{
    public class DetalleVentaDAO //Clase DetalleVentaDAO se encarga de realizar las operaciones relacionadas con los datalles de las ventas
    {
        //Metodo para GUARDAR un detalle de venta 
        public int GuardarDetalle(DetalleVenta obj)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion con la base de datos 
            //Consulta de sql para ingresar un detalle de venta 
            string query = @"INSERT INTO DetalleVenta (IdVenta, IdProducto, Precio, Cantidad, Subtotal) VALUES 
            (@idventa, @idproducto, @precio, @cantidad, @subtotal)";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea un comando SQL 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@idventa", obj.IdVenta);
            cmd.Parameters.AddWithValue("@idproducto", obj.IdProducto);
            cmd.Parameters.AddWithValue("@precio", obj.Precio);
            cmd.Parameters.AddWithValue("@cantidad", obj.Cantidad);
            cmd.Parameters.AddWithValue("@subtotal", obj.Subtotal);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta para guardar
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Método para descontar stock del producto
        public int DescontarStock(int idProducto, int cantidad)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //CRea la conexion
            //Consulta sql para actuzalizar el STOCK 
            string query = @"UPDATE Producto SET Stock = Stock - @cantidad WHERE IdProducto = @idproducto";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea el comnado sql 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@idproducto", idProducto);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la actualización 
            conex.Close(); //Cierra la conexion

            return resultado;
        }
    }
}

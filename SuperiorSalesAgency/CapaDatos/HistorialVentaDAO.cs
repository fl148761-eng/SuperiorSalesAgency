using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaDatos
{
    public class HistorialVentaDAO //Clase HistolialVentaDAO se encarga de mostrar las ventas realizadas
    {
        //Método para LISTAR todas la ventas 
        public DataTable ListaVentas()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal 
            //Consta sql 
            string consulta = @"SELECT v.IdVenta, c.Nombre, v.Fecha, v.Descuento, v.Total
                FROM Venta v INNER JOIN Cliente c ON v.NitCliente = c.NitCliente";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql
            da.Fill(dt); //Llena el DataTable

            return dt;
        }

        //Método para el detalle de venta 
        public DataTable DetalleVenta(int idVenta)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion

            DataTable dt = new DataTable(); //Crea una tabla temporal
            //Consulta sql 
            string consulta = @"SELECT p.Nombre, d.Precio, d.Cantidad, d.Subtotal FROM DetalleVenta d
                INNER JOIN Producto p ON d.IdProducto = p.IdProducto WHERE d.IdVenta = @idventa";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Crea un comando sql 
            //Envia el parametro 
            cmd.Parameters.AddWithValue("@idventa", idVenta);

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador sql 
            da.Fill(dt); //Llena el DataTable
            return dt;
        }
    }
}

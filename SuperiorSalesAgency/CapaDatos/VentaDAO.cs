using SuperiorSalesAgency.CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaDatos
{
    public class VentaDAO
    {
        //Metod para GUARDAR una venta 
        public int GuardarVenta(Venta obj)
        {
            int idVentaGenerado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta sql 
            string query = @"INSERT INTO Venta (NitCliente, Fecha, Descuento, Total) VALUES (@nitcliente, @fecha, @descuento, @total);
             SELECT SCOPE_IDENTITY();";
            //Comando sql 
            SqlCommand cmd = new SqlCommand(query, conex);
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nitcliente", obj.NitCliente);
            cmd.Parameters.AddWithValue("@fecha", obj.Fecha);
            cmd.Parameters.AddWithValue("@descuento", obj.Descuento);
            cmd.Parameters.AddWithValue("@total", obj.Total);

            conex.Open(); //Abre la conexion
            idVentaGenerado = Convert.ToInt32(cmd.ExecuteScalar()); //Obtiene el ID generado automáticamente
            conex.Close(); //Cierra la conexión

            return idVentaGenerado;
        }
    }
}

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
    public class CategoriaDAO //Clase CategoriaDAO se encarga de realizar las operaciones de la tabla Categoria en la base de datos
    {
        //Metodo para GUARDAR una categoria
        public int GuardarCategoria(Categoria obj)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion a la base de datos
            //Consulta a Sql para insertar datos
            string query = "INSERT INTO Categoria (Nombre, Descripcion) VALUES (@nombre, @descripcion)";
            //Crea comando Sql
            SqlCommand cmd = new SqlCommand(query, conex);
            //Envia los parametros
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", obj.Descripcion);

            conex.Open(); //Abre la conexion
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metodo para listar todas las categorias
        public DataTable ListaCategorias()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion 
            DataTable dt = new DataTable();//Crea la tabla temporal 

            string consulta = "SELECT * FROM Categoria"; //Consulta en Sql 

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador sql 
            da.Fill(dt); //Llena el DataTable

            return dt;
        }

        //Metodo para ACTUALIZAR una categoria
        public int ActualizarCategoria(Categoria obj, int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea la conexion
            //Consulta en sql que permite actualizar una categoría 
            string query = "UPDATE Categoria SET Nombre=@nombre, Descripcion=@descripcion WHERE IdCategoria=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea comando 
            //Envia los parametros 
            cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", obj.Descripcion);
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open(); //Abre la conexion 
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la actualización 
            conex.Close(); //Cierra la conexion

            return resultado;
        }

        //Metodo para ELIMINAR una categoría 
        public int EliminarCategoria(int id)
        {
            int resultado = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Crea una conexion
            //Cosulta en sql que permite la eliminación de una categoría 
            string query = "DELETE FROM Categoria WHERE IdCategoria=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Crea comando 
            //Envia el parametro 
            cmd.Parameters.AddWithValue("@id", id);

            conex.Open(); //Abre la conexion 
            resultado = cmd.ExecuteNonQuery(); //Ejecuta la elimnación 
            conex.Close(); //Cierra la conexion

            return resultado;
        }
    }
}

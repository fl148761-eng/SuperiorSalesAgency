using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class Categoria //Clase de Ctaegoria
    {
        //Propiedades de categoria 
        public int IdCategoria { get; set; } //Propiedad donde se almacema el id de categoria 
        public string Nombre { get; set; } //Propiedad donde se almacena el nombre
        public string Descripcion { get; set; } //Propiedad que almacena la descrpcion

        public Categoria() { } //Constructor vacío

        //Constructor con parámetros
        public Categoria(string nombre, string descripcion)
        {
            this.Nombre = nombre;
            this.Descripcion = descripcion;
        }
    }
}

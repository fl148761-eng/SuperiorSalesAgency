using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class Proveedor //Clase Proveedor
    {
        //Propiedades del Proveedor
        public string NitProveedor { get; set; } //Propiedad que almacena el Nit de proveedor
        public string Nombre { get; set; } //Propiedad que almacena el nombre
        public string Telefono { get; set; } ///Propiedad que almacena el telefono
        public string PaginaWeb { get; set; } //Propiedad que almacena la pagina web

        public Proveedor() { } //Constructor vacío

        //Constructor con parámetros
        public Proveedor(string nitProveedor, string nombre, string telefono, string paginaWeb)
        {
            this.NitProveedor = nitProveedor;
            this.Nombre = nombre;
            this.Telefono = telefono;
            this.PaginaWeb = paginaWeb;
        }
    }
}

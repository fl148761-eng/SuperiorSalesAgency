using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{

    public class Cliente //Clase Cliente 
    {
        //Propiedades de cliente
        public string Nit { get; set; } //Propiedad para almacenar el NIT de cliente
        public string Nombre { get; set; } //Propiedad para almacenar Nombre
        public string Apellidos { get; set; } //Propiedad para almacenar Apellidos

        public Cliente() { } //Contructor vacio para crear objetos sin enviar datos inicialmente

        //Constructor con parametros que ayuda a inicializar los datos del cliente al crear el objeto
        public Cliente(string nit, string nombre, string apellidos)
        {
            this.Nit = nit;
            this.Nombre = nombre;
            this.Apellidos = apellidos;
        }
    }
}

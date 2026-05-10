using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class Telefono //Clase Telefono 
    {
        //Propiedades de Telefono
        public int IdTelefono { get; set; } //Propiedad que almacena el Id de Telefono
        public string NitCliente { get; set; } //Propiedad que almacena el nombre
        public string Numero { get; set; } //Propiedad que almacna el numero 

        public Telefono() { } //Constructor vacio 
        //Constructor con parámetros
        public Telefono(string nitCliente, string numero) 
        {
            this.NitCliente = nitCliente;
            this.Numero = numero;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class DireccionCliente //Clase de Direccion del cliente 
    {
        //Propiedades de Direccion Cliente
        public int IdDireccion { get; set; } //Propiedad que almacena id de Direccion cliente
        public string NitCliente { get; set; } //Propiedad que alamcena el nit del cliente
        public string Calle { get; set; } //Propiedad que almacena la calle del cliente
        public string Ciudad { get; set; } //Propiedad que almacena la ciudad 
        public string Comuna { get; set; } //Propiedad que almacena la comuna

        public DireccionCliente() { } //Constructor vacío

        //Constructor con parametros 
        public DireccionCliente(string nitCliente, string calle, string ciudad, string comuna)
        {
            this.NitCliente = nitCliente;
            this.Calle = calle;
            this.Ciudad = ciudad;
            this.Comuna = comuna;
        }
    }
}

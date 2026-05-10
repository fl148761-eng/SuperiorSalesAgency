using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class DireccionProveedor 
    {
        //Propiedades de Direccion del proveedor
        public int IdDireccion { get; set; } //Propiedad que almacena Id de la direccion del proveedor
        public string NitProveedor { get; set; } //Propiedad que almacena el nit
        public string Calle { get; set; } //propiedad que almacena la calle
        public string Ciudad { get; set; } //propiedad que almacena la cuidad
        public string Comuna { get; set; } //Propiedad que almacena la comuna

        public DireccionProveedor() { } //Constructor vacío

        //Constructor con parametros
        public DireccionProveedor(string nitProveedor, string calle, string ciudad,string comuna)
        {
            this.NitProveedor = nitProveedor;
            this.Calle = calle;
            this.Ciudad = ciudad;
            this.Comuna = comuna;
        }
    }
}

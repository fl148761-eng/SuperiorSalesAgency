using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class Venta
    {
        //Propiedades de Venta
        public int IdVenta { get; set; } //Propiedad que amacena el Id de venta
        public string NitCliente { get; set; } //propiedad que almacena el Nut de Cliente
        public DateTime Fecha { get; set; } //Propiedad que almacena Fecha
        public decimal Descuento { get; set; } //Propiedad que almacena el descuento
        public decimal Total { get; set; } //Propiedad que almacena el total 

        public Venta() { } //Constructor vacío

        //Constructor sin ID
        public Venta(string nitCliente, DateTime fecha, decimal descuento, decimal total)
        {
            this.NitCliente = nitCliente;
            this.Fecha = fecha;
            this.Descuento = descuento;
            this.Total = total;
        }

        //Constructor completo
        public Venta(int idVenta, string nitCliente, DateTime fecha, decimal descuento, decimal total)
        {
            this.IdVenta = idVenta;
            this.NitCliente = nitCliente;
            this.Fecha = fecha;
            this.Descuento = descuento;
            this.Total = total;
        }
    }
}

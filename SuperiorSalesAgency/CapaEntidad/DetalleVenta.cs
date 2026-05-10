using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class DetalleVenta //Enesta clase se almacenara la informcaion de los productos vendidos en cada venta
    {
        //Propiedades de DetalleVenta
        public int IdVenta { get; set; } //propiedad que almacena el Id de la venta
        public int IdProducto { get; set; } //Propiedad que almacena el Id del producto 
        public decimal Precio { get; set; } //Propiedad que almacena el precio del producto
        public int Cantidad { get; set; } //Propiedad que almacena la cantidad que se vendio
        public decimal Subtotal { get; set; } //Propiedad que almacena el subtotal 

        public DetalleVenta() { } //Constructor vacío

        //Constructor sin ID Venta que ayuda q cuando no se ha generado una venta
        public DetalleVenta(int idProducto, decimal precio, int cantidad, decimal subtotal)
        {
            this.IdProducto = idProducto;
            this.Precio = precio;
            this.Cantidad = cantidad;
            this.Subtotal = subtotal;
        }

        //Constructor completo que ayuda a guardar la informacion de la venta
        public DetalleVenta(int idVenta, int idProducto, decimal precio, int cantidad,decimal subtotal)
        {
            this.IdVenta = idVenta;
            this.IdProducto = idProducto;
            this.Precio = precio;
            this.Cantidad = cantidad;
            this.Subtotal = subtotal;
        }
    }
}

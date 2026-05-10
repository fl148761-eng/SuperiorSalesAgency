using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperiorSalesAgency.CapaEntidad
{
    public class Producto
    {
        //Propiedades del producto
        public int IdProducto { get; set; } //Propiedad que almacena el Id del producto
        public int IdCategoria { get; set; } //Propiedad que almacena el Id de la categoria
        public string NitProveedor { get; set; } //propiedad que almacena el Nit del proveedor
        public string Nombre { get; set; } //Propiedad que almacena el nombre
        public decimal Precio { get; set; } //Propiedad que almacena el precio
        public int Stock { get; set; } //Propiedad que almacena el Stock

        public Producto() { } //Constructor vacío

        //Constructor sin el ID
        public Producto(int idCategoria, string nitProveedor, string nombre, decimal precio, int stock)
        {
            this.IdCategoria = idCategoria;
            this.NitProveedor = nitProveedor;
            this.Nombre = nombre;
            this.Precio = precio;
            this.Stock = stock;
        }

        //Constructor completo
        public Producto(int idProducto, int idCategoria, string nitProveedor, string nombre, decimal precio, int stock)
        {
            this.IdProducto = idProducto;
            this.IdCategoria = idCategoria;
            this.NitProveedor = nitProveedor;
            this.Nombre = nombre;
            this.Precio = precio;
            this.Stock = stock;
        }
    }
}

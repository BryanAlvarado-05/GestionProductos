using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProductos.Class.Producto
{
    public class ProductoService
    {
        private List<ProductoListCLS> lista;

        public ProductoService()
        {
            lista = new List<ProductoListCLS>
            {
                new ProductoListCLS
                {
                    Id = 1,
                    Nombre = "Laptop",
                    Categoria = "Computadoras",
                    Precio = 850000m,
                    Stock = 10
                },
                new ProductoListCLS
                {
                    Id = 2,
                    Nombre = "Mouse",
                    Categoria = "Accesorios",
                    Precio = 15000m,
                    Stock = 50
                },
                new ProductoListCLS
                {
                    Id = 3,
                    Nombre = "Teclado",
                    Categoria = "Accesorios",
                    Precio = 25000m,
                    Stock = 25
                }
            };
        }

        public async Task<List<ProductoListCLS>> listaProductos()
        {
            return await Task.FromResult(lista);
        }

        public async Task<ProductoListCLS> recuperarProductoId(int id)
        {
            var producto = lista.FirstOrDefault(p => p.Id == id);
            return await Task.FromResult(producto!);
        }

        public void agregarProducto(ProductoListCLS producto)
        {
            producto.Id = lista.Count > 0 ? lista.Max(p => p.Id) + 1 : 1;
            lista.Add(producto);
        }

        public void actualizarProducto(ProductoListCLS producto)
        {
            var item = lista.FirstOrDefault(p => p.Id == producto.Id);
            if (item != null)
            {
                item.Nombre = producto.Nombre;
                item.Categoria = producto.Categoria;
                item.Precio = producto.Precio;
                item.Stock = producto.Stock;
            }
        }

        public void eliminarProducto(int id)
        {
            var item = lista.FirstOrDefault(p => p.Id == id);
            if (item != null)
            {
                lista.Remove(item);
            }
        }
    }
}
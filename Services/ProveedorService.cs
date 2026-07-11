using ProveedorBackend.Models;

namespace ProveedorBackend.Services
{
    public class ProveedorService
    {
        private readonly List<Proveedor> proveedores = new()
        {
            new Proveedor { Id = 1, Nombre = "TecnoSoft", Correo = "contacto@tecnosoft.com", Activo = true },
            new Proveedor { Id = 2, Nombre = "Importadora Global", Correo = "ventas@global.com", Activo = true },
            new Proveedor { Id = 3, Nombre = "Distribuciones Andinas", Correo = "info@andinas.com", Activo = false }
        };

        public List<Proveedor> ObtenerTodos()
        {
            return proveedores;
        }

        public Proveedor? ObtenerPorId(int id)
        {
            return proveedores.FirstOrDefault(x => x.Id == id);
        }

        public Proveedor Crear(Proveedor proveedor)
        {
            proveedor.Id = proveedores.Any() ? proveedores.Max(x => x.Id) + 1 : 1;
            proveedores.Add(proveedor);
            return proveedor;
        }

        public bool Actualizar(int id, Proveedor proveedor)
        {
            var existente = proveedores.FirstOrDefault(x => x.Id == id);
            if (existente == null) return false;

            existente.Nombre = proveedor.Nombre;
            existente.Correo = proveedor.Correo;
            existente.Activo = proveedor.Activo;
            return true;
        }

        public bool Eliminar(int id)
        {
            var proveedor = proveedores.FirstOrDefault(x => x.Id == id);
            if (proveedor == null) return false;

            proveedores.Remove(proveedor);
            return true;
        }
    }
}
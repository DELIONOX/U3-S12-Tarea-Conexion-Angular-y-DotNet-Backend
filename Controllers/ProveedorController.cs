using Microsoft.AspNetCore.Mvc;
using ProveedorBackend.Models;
using ProveedorBackend.Services;

namespace ProveedorBackend.Controllers
{
    [ApiController]
    [Route("api/proveedores")]
    public class ProveedorController : ControllerBase
    {
        private readonly ProveedorService _service;

        public ProveedorController(ProveedorService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<Proveedor>> ObtenerTodos()
        {
            return Ok(_service.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public ActionResult<Proveedor> ObtenerPorId(int id)
        {
            var proveedor = _service.ObtenerPorId(id);
            if (proveedor == null) return NotFound("Proveedor no encontrado.");

            return Ok(proveedor);
        }

        [HttpPost]
        public ActionResult<Proveedor> Crear([FromBody] Proveedor proveedor)
        {
            var nuevo = _service.Crear(proveedor);
            return Ok(nuevo);
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Proveedor proveedor)
        {
            var actualizado = _service.Actualizar(id, proveedor);
            if (!actualizado) return NotFound("Proveedor no encontrado.");

            return Ok(new { message = "Proveedor actualizado correctamente." });
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var eliminado = _service.Eliminar(id);
            if (!eliminado) return NotFound("Proveedor no encontrado.");

            return Ok(new { message = "Proveedor eliminado correctamente." });
        }
    }
}
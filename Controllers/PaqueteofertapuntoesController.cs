using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AnitaSpa.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AnitaSpa.Controllers
{
    public class PaqueteofertapuntoesController : Controller
    {
        private readonly AnitaSpaDbContext _context;

        public PaqueteofertapuntoesController(AnitaSpaDbContext context)
        {
            _context = context;
        }

        // GET: Paqueteofertapuntoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Paqueteofertapuntos.ToListAsync());
        }

        // GET: Paqueteofertapuntoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paqueteofertapunto = await _context.Paqueteofertapuntos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paqueteofertapunto == null)
            {
                return NotFound();
            }

            return View(paqueteofertapunto);
        }

        // GET: Paqueteofertapuntoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Paqueteofertapuntoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = ("Admin"))]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,Cantidadpuntos,Precio,Estado")] Paqueteofertapunto paqueteofertapunto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(paqueteofertapunto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(paqueteofertapunto);
        }

        // GET: Paqueteofertapuntoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paqueteofertapunto = await _context.Paqueteofertapuntos.FindAsync(id);
            if (paqueteofertapunto == null)
            {
                return NotFound();
            }
            return View(paqueteofertapunto);
        }

        // POST: Paqueteofertapuntoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = ("Admin"))]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Cantidadpuntos,Precio,Estado")] Paqueteofertapunto paqueteofertapunto)
        {
            if (id != paqueteofertapunto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paqueteofertapunto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaqueteofertapuntoExists(paqueteofertapunto.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(paqueteofertapunto);
        }

        // GET: Paqueteofertapuntoes/Delete/5
        [Authorize(Roles = ("Admin"))]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paqueteofertapunto = await _context.Paqueteofertapuntos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paqueteofertapunto == null)
            {
                return NotFound();
            }

            return View(paqueteofertapunto);
        }

        // POST: Paqueteofertapuntoes/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paqueteofertapunto = await _context.Paqueteofertapuntos.FindAsync(id);
            if (paqueteofertapunto != null)
            {
                _context.Paqueteofertapuntos.Remove(paqueteofertapunto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaqueteofertapuntoExists(int id)
        {
            return _context.Paqueteofertapuntos.Any(e => e.Id == id);
        }
        [Authorize]
        [HttpGet]
        public IActionResult obtenerTodos()
        {
            var servicioResultado = from sp in _context.Paqueteofertapuntos
                                    where sp.Estado != "I"
                                    select new
                                    {
                                        id = sp.Id,
                                        rnombre = sp.Nombre,
                                        rdescripcion = sp.Descripcion,
                                        rcantidadpuntos = sp.Cantidadpuntos,
                                        rprecio = sp.Precio,
                                    };
            return Json(new { data = servicioResultado });
        }
        [Authorize(Roles="Admin")]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var servicioParqueo = await _context.Paqueteofertapuntos.FindAsync(id);
            if (servicioParqueo != null)
            {
                servicioParqueo.Estado = "I";
                //_context.Servicioparqueos.Remove(servicioParqueo);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Paquete borrado correctamente" });
            }
            else
            {
                return Json(new { success = false, message = "Error al borrar el paquete" });
            }
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ObtenerStockPuntos()
        {
            // Obtener el ID del usuario desde los claims usando el claim del ID personal
            var usuarioIdClaim = User.FindFirstValue("PersonalId"); // Asegúrate de que sea el nombre correcto del claim

            if (string.IsNullOrEmpty(usuarioIdClaim))
            {
                return Json(new { error = "ID de usuario no encontrado." });
            }

            // Consultar los puntos del cliente asociado al usuario
            var stockPuntos = await (from u in _context.Usuarios
                                     join c in _context.Clientes on u.Id equals c.Id
                                     where u.Id.ToString() == usuarioIdClaim // Comparar correctamente
                                     select c.StockPuntos).FirstOrDefaultAsync();

            // Devolver como JSON
            if (stockPuntos == null)
            {
                return Json(new { error = "Cliente no encontrado." });
            }

            return Json(new { stockPuntos });
        }



    }
}

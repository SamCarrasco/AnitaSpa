using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AnitaSpa.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AnitaSpa.Controllers
{
    [Authorize(Roles = ("Admin,Vendedor"))]
    public class ComprasController : Controller
    {
        private readonly AnitaSpaDbContext _context;

        public ComprasController(AnitaSpaDbContext context)
        {
            _context = context;
        }

        // GET: Compras
        public async Task<IActionResult> Index()
        {
            var anitaSpaDbContext = _context.Compras.Include(c => c.IdClienteNavigation).Include(c => c.IdPaquetesofertapuntosNavigation).Include(c => c.IdPersonalNavigation);
            return View(await anitaSpaDbContext.ToListAsync());
        }

        // GET: Compras/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compra = await _context.Compras
                .Include(c => c.IdClienteNavigation)
                .Include(c => c.IdPaquetesofertapuntosNavigation)
                .Include(c => c.IdPersonalNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (compra == null)
            {
                return NotFound();
            }

            return View(compra);
        }

        // GET: Compras/Create
        public IActionResult Create()
        {
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id");
            ViewData["IdPaquetesofertapuntos"] = new SelectList(_context.Paqueteofertapuntos, "Id", "Id");
            ViewData["IdPersonal"] = new SelectList(_context.Personals, "Id", "Id");
            ViewBag.PaqueteOfertaPuntos = _context.Paqueteofertapuntos.ToList();
            ViewBag.Usuarios = _context.Usuarios.ToList();
            return View();
        }

        // POST: Compras/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CantidadPuntos,Precio,PuntosCompartir,Estado,Fecha,Comprobante,IdPaquetesofertapuntos,IdCliente,IdPersonal")] Compra compra)
        {
            ModelState.Remove("IdClienteNavigation");
            ModelState.Remove("IdPersonalNavigation");
            ModelState.Remove("IdPaquetesofertapuntosNavigation");
            if (compra.IdCliente == null)
            {
                ModelState.AddModelError("IdCliente", "El cliente seleccionado no es válido.");
                return View(compra);
            }
            if (ModelState.IsValid)
            {
                _context.Add(compra);
                await _context.SaveChangesAsync();

                // Obtener el login del cliente
                var cliente = await _context.Clientes.FindAsync(compra.IdCliente);
                if (cliente != null)
                {
                    var usuario = await _context.Usuarios.FindAsync(cliente.Id);
                    if (usuario != null)
                    {
                        // Actualizar el stock de puntos
                        await ActualizarStockPuntos(usuario.Login, compra.CantidadPuntos);
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", compra.IdCliente);
            ViewData["IdPaquetesofertapuntos"] = new SelectList(_context.Paqueteofertapuntos, "Id", "Id", compra.IdPaquetesofertapuntos);
            ViewData["IdPersonal"] = new SelectList(_context.Personals, "Id", "Id", compra.IdPersonal);
            return View(compra);
        }

        // GET: Compras/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compra = await _context.Compras.FindAsync(id);
            if (compra == null)
            {
                return NotFound();
            }
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", compra.IdCliente);
            ViewData["IdPaquetesofertapuntos"] = new SelectList(_context.Paqueteofertapuntos, "Id", "Id", compra.IdPaquetesofertapuntos);
            ViewData["IdPersonal"] = new SelectList(_context.Personals, "Id", "Id", compra.IdPersonal);
            return View(compra);
        }

        // POST: Compras/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CantidadPuntos,Precio,PuntosCompartir,Estado,Fecha,Comprobante,IdPaquetesofertapuntos,IdCliente,IdPersonal")] Compra compra)
        {
            if (id != compra.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(compra);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompraExists(compra.Id))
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
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", compra.IdCliente);
            ViewData["IdPaquetesofertapuntos"] = new SelectList(_context.Paqueteofertapuntos, "Id", "Id", compra.IdPaquetesofertapuntos);
            ViewData["IdPersonal"] = new SelectList(_context.Personals, "Id", "Id", compra.IdPersonal);
            return View(compra);
        }

        // GET: Compras/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compra = await _context.Compras
                .Include(c => c.IdClienteNavigation)
                .Include(c => c.IdPaquetesofertapuntosNavigation)
                .Include(c => c.IdPersonalNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (compra == null)
            {
                return NotFound();
            }

            return View(compra);
        }

        // POST: Compras/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra != null)
            {
                _context.Compras.Remove(compra);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CompraExists(int id)
        {
            return _context.Compras.Any(e => e.Id == id);
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult obtenerTodos()
        {
            var servicioResultado = from cp in _context.Compras
                                    join po in _context.Paqueteofertapuntos on cp.IdPaquetesofertapuntos equals po.Id
                                    join cl in _context.Clientes on cp.IdCliente equals cl.Id
                                    join per in _context.Personals on cp.IdPersonal equals per.Id
                                    join personaCliente in _context.Personas on cl.Id equals personaCliente.Id
                                    join personaPersonal in _context.Personas on per.Id equals personaPersonal.Id
                                    join usuarioCliente in _context.Usuarios on cl.Id equals usuarioCliente.Id
                                    where cp.Estado != "I"
                                    select new
                                    {
                                        id = cp.Id,
                                        rcantidadpuntos = cp.CantidadPuntos,
                                        rprecio = cp.Precio,
                                        rpuntoscompartir = cp.PuntosCompartir,
                                        rfecha = cp.Fecha,
                                        rcomprobante = cp.Comprobante,
                                        rpaqueteofertapunto = po.Nombre,
                                        rclienteNombre = personaCliente.Nombre,
                                        rclienteLogin = usuarioCliente.Login,
                                        rpersonalNombre = personaPersonal.Nombre                                            
                                    };


            return Json(new { data = servicioResultado });
        }



        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var servicioParqueo = await _context.Compras.FindAsync(id);
            if (servicioParqueo != null)
            {
                servicioParqueo.Estado = "I";
                //_context.compras.Remove(servicioParqueo);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Compra borrada correctamente" });
            }
            else
            {
                return Json(new { success = false, message = "Error al borrar la compra" });
            }
        }
        [Authorize(Roles ="Admin,Vendedor")]
        [HttpPost]
        public async Task<IActionResult> ActualizarStockPuntos(string login, decimal puntos)
        {
            // Busca el usuario por su login
            var usuario = await _context.Usuarios
                                         .FirstOrDefaultAsync(u => u.Login == login);

            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            // Busca el cliente asociado al usuario
            var cliente = await _context.Clientes
                                         .FirstOrDefaultAsync(c => c.Id == usuario.Id);

            if (cliente == null)
            {
                return NotFound("Cliente no encontrado.");
            }

            // Actualiza el stock de puntos
            cliente.StockPuntos += puntos;

            // Guarda los cambios en la base de datos
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();

            return Ok("Stock de puntos actualizado correctamente.");
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerDetallesDelPaquete(int id)
        {
            var paquete = await _context.Paqueteofertapuntos.FindAsync(id);
            if (paquete == null)
            {
                return NotFound();
            }

            return Json(new
            {
                cantidadPuntos = paquete.Cantidadpuntos,
                precio = paquete.Precio
            });
        }

        // GET: Clientes/VerificarPorCorreo
        [HttpGet]
        public IActionResult VerificarPorCorreo(string email)
        {
            // Busca el usuario en la tabla de usuarios por el correo (login)
            var usuario = _context.Usuarios.FirstOrDefault(c => c.Login == email);

            if (usuario != null)
            {
                // Si se encuentra el usuario, busca si su ID existe en la tabla Cliente
                var cliente = _context.Clientes.FirstOrDefault(c => c.Id == usuario.Id);

                if (cliente != null)
                {
                    // Obtener el nombre completo del cliente desde la tabla persona
                    var persona = _context.Personas.FirstOrDefault(p => p.Id == cliente.Id);
                    string nombreCompleto = $"{persona.Nombre} {persona.ApPaterno} {persona.ApMaterno}";

                    // Si el cliente existe, devuelve que existe, el ID del cliente y su nombre
                    return Json(new { existe = true, id = cliente.Id, nombre = nombreCompleto });
                }
            }

            // Si no se encuentra el usuario o el cliente, devuelve que no existe
            return Json(new { existe = false });
        }





    }
}

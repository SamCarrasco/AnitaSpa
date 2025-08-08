using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AnitaSpa.Models;
using Microsoft.AspNetCore.Authorization;

namespace AnitaSpa.Controllers
{
    [Authorize(Roles =("Admin,Vendedor"))]
    public class CitumsController : Controller
    {
        private readonly AnitaSpaDbContext _context;

        public CitumsController(AnitaSpaDbContext context)
        {
            _context = context;
        }

        // GET: Citums
        public async Task<IActionResult> Index()
        {
            var anitaSpaDbContext = _context.Cita.Include(c => c.IdClienteNavigation).Include(c => c.IdDoctorNavigation);
            return View(await anitaSpaDbContext.ToListAsync());
        }

        // GET: Citums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var citum = await _context.Cita
                .Include(c => c.IdClienteNavigation)
                .Include(c => c.IdDoctorNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (citum == null)
            {
                return NotFound();
            }

            return View(citum);
        }

        // GET: Citums/Create
        public IActionResult Create()
        {
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id");
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id");
            ViewBag.Doctores = _context.Doctors
        .Join(_context.Personas,
              doctor => doctor.Id,
              persona => persona.Id,
              (doctor, persona) => new {
                  Id = doctor.Id,
                  NombreCompleto = $"{persona.Nombre} {persona.ApPaterno} {persona.ApMaterno}"
              })
        .Select(d => new SelectListItem
        {
            Value = d.Id.ToString(),
            Text = d.NombreCompleto
        })
        .ToList();

            return View();
        }

        // POST: Citums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaHora,Estado,Descripcion,IdCliente,IdDoctor")] Citum citum)
        {
            ModelState.Remove("IdDoctorNavigation");
            ModelState.Remove("IdClienteNavigation");
            if (ModelState.IsValid)
            {
                _context.Add(citum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", citum.IdCliente);
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id", citum.IdDoctor);
            ViewBag.Doctores = _context.Doctors.ToList();
            return View(citum);
        }

        // GET: Citums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var citum = await _context.Cita.FindAsync(id);
            if (citum == null)
            {
                return NotFound();
            }
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", citum.IdCliente);
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id", citum.IdDoctor);
            ViewBag.Doctores = _context.Doctors.ToList();
            return View(citum);
        }

        // POST: Citums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaHora,Estado,Descripcion,IdCliente,IdDoctor")] Citum citum)
        {
            if (id != citum.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(citum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CitumExists(citum.Id))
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
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", citum.IdCliente);
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id", citum.IdDoctor);
            return View(citum);
        }

        // GET: Citums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var citum = await _context.Cita
                .Include(c => c.IdClienteNavigation)
                .Include(c => c.IdDoctorNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (citum == null)
            {
                return NotFound();
            }

            return View(citum);
        }

        // POST: Citums/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var citum = await _context.Cita.FindAsync(id);
            if (citum != null)
            {
                _context.Cita.Remove(citum);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CitumExists(int id)
        {
            return _context.Cita.Any(e => e.Id == id);
        }

        [Authorize(Roles = "Admin,Doctor,Vendedor")]
        [HttpGet]
        public IActionResult obtenerTodos()
        {
            var servicioResultado = from ci in _context.Cita
                                    join cliente in _context.Clientes on ci.IdCliente equals cliente.Id
                                    join doctor in _context.Doctors on ci.IdDoctor equals doctor.Id
                                    join persona in _context.Personas on cliente.Id equals persona.Id
                                    join nombredoctor in _context.Personas on doctor.Id equals nombredoctor.Id 
                                    where ci.Estado != "A"
                                    select new
                                    {
                                        id = ci.Id,
                                        rfecha = ci.FechaHora,
                                        rdescripcion = ci.Descripcion,
                                        rcliente = persona.Nombre + " " + persona.ApPaterno,
                                        rdoctor = "Dr. "+nombredoctor.Nombre + " "+ nombredoctor.ApPaterno
                                    };
            return Json(new { data = servicioResultado });
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var servicioParqueo = await _context.Cita.FindAsync(id);
            if (servicioParqueo != null)
            {
                servicioParqueo.Estado = "A";
                //_context.Cita.Remove(Cita);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Cita Eliminada correctamente" });
            }
            else
            {
                return Json(new { success = false, message = "Error al borrar la cita" });
            }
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

        [Authorize(Roles = "Admin,Doctor,Vendedor")]
        [HttpGet]
        public IActionResult obtenerDoctores()
        {
            var servicioResultado = from doc in _context.Doctors
                                    join per in _context.Personas on doc.Id equals per.Id
                                    select new
                                    {
                                        rid = doc.Id,
                                        rdoctor = "Dr. " + per.Nombre + " " + per.ApPaterno
                                    };
            return Json(new { data = servicioResultado });
        }
    }
}

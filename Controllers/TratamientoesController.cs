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
    public class TratamientoesController : Controller
    {
        private readonly AnitaSpaDbContext _context;

        public TratamientoesController(AnitaSpaDbContext context)
        {
            _context = context;
        }

        // GET: Tratamientoes
        public async Task<IActionResult> Index()
        {
            var anitaSpaDbContext = _context.Tratamientos.Include(t => t.IdCitaNavigation).Include(t => t.IdClienteNavigation).Include(t => t.IdDoctorNavigation).Include(t => t.IdTiposServicioNavigation);
            return View(await anitaSpaDbContext.ToListAsync());
        }

        // GET: Tratamientoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tratamiento = await _context.Tratamientos
                .Include(t => t.IdCitaNavigation)
                .Include(t => t.IdClienteNavigation)
                .Include(t => t.IdDoctorNavigation)
                .Include(t => t.IdTiposServicioNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tratamiento == null)
            {
                return NotFound();
            }

            return View(tratamiento);
        }


        [Authorize(Roles ="Doctor")]
        // GET: Tratamientoes/Create
        public IActionResult Create()
        {
            ViewData["IdCita"] = new SelectList(_context.Cita, "Id", "Id");
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id");
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id");
            ViewData["IdTiposServicio"] = new SelectList(_context.Tiposervicios, "Id", "Id");
            // Obtén el ID del usuario loggeado desde los claims
            var personalId = User.Claims.FirstOrDefault(c => c.Type == "PersonalId")?.Value;

            // Pasa el ID al ViewBag para usarlo en la vista
            ViewBag.DoctorIdLogueado = personalId;
            return View();
        }

        // POST: Tratamientoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CostoPuntosFinal,FechaHora,Estado,Descripcion,IdCliente,IdDoctor,IdCita,IdTiposServicio")] Tratamiento tratamiento)
        {
            ModelState.Remove("IdCitaNavigation");
            ModelState.Remove("IdClienteNavigation");
            ModelState.Remove("IdDoctorNavigation");
            ModelState.Remove("IdTiposServicioNavigation");
            if (ModelState.IsValid)
            {
                _context.Add(tratamiento);
                await _context.SaveChangesAsync();

                // Verifica si el cliente existe
                var cliente = await _context.Clientes.FindAsync(tratamiento.IdCliente);
                if (cliente != null)
                {
                    var usuario = await _context.Usuarios.FindAsync(cliente.Id);
                    if (usuario != null)
                    {
                        // Actualizar el stock de puntos del cliente
                        await ActualizarStockPuntos(usuario.Login, tratamiento.CostoPuntosFinal);
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["IdCita"] = new SelectList(_context.Cita, "Id", "Id", tratamiento.IdCita);
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", tratamiento.IdCliente);
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id", tratamiento.IdDoctor);
            ViewData["IdTiposServicio"] = new SelectList(_context.Tiposervicios, "Id", "Id", tratamiento.IdTiposServicio);

            return View(tratamiento);
        }


        // GET: Tratamientoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tratamiento = await _context.Tratamientos.FindAsync(id);
            if (tratamiento == null)
            {
                return NotFound();
            }
            ViewData["IdCita"] = new SelectList(_context.Cita, "Id", "Id", tratamiento.IdCita);
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", tratamiento.IdCliente);
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id", tratamiento.IdDoctor);
            ViewData["IdTiposServicio"] = new SelectList(_context.Tiposervicios, "Id", "Id", tratamiento.IdTiposServicio);
            return View(tratamiento);
        }

        // POST: Tratamientoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CostoPuntosFinal,FechaHora,Estado,Descripcion,IdCliente,IdDoctor,IdCita,IdTiposServicio")] Tratamiento tratamiento)
        {
            if (id != tratamiento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tratamiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TratamientoExists(tratamiento.Id))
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
            ViewData["IdCita"] = new SelectList(_context.Cita, "Id", "Id", tratamiento.IdCita);
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "Id", "Id", tratamiento.IdCliente);
            ViewData["IdDoctor"] = new SelectList(_context.Doctors, "Id", "Id", tratamiento.IdDoctor);
            ViewData["IdTiposServicio"] = new SelectList(_context.Tiposervicios, "Id", "Id", tratamiento.IdTiposServicio);
            return View(tratamiento);
        }

        // GET: Tratamientoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tratamiento = await _context.Tratamientos
                .Include(t => t.IdCitaNavigation)
                .Include(t => t.IdClienteNavigation)
                .Include(t => t.IdDoctorNavigation)
                .Include(t => t.IdTiposServicioNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tratamiento == null)
            {
                return NotFound();
            }

            return View(tratamiento);
        }

        // POST: Tratamientoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tratamiento = await _context.Tratamientos.FindAsync(id);
            if (tratamiento != null)
            {
                _context.Tratamientos.Remove(tratamiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TratamientoExists(int id)
        {
            return _context.Tratamientos.Any(e => e.Id == id);
        }

        //obtener todos los tratamientos
        [Authorize(Roles ="Admin")]
        [HttpGet]
        public IActionResult obtenerTodos()
        {
            var servicioResultado = from trata in _context.Tratamientos
                                    join cli in _context.Clientes on trata.IdCliente equals cli.Id
                                    join persona in _context.Personas on cli.Id equals persona.Id
                                    join user in _context.Usuarios on cli.Id equals user.Id
                                    join cita in _context.Cita on trata.IdCita equals cita.Id
                                    join tiposerv in _context.Tiposervicios on trata.IdTiposServicio equals tiposerv.Id
                                    join doctor in _context.Doctors on trata.IdDoctor equals doctor.Id
                                    join nombreDoctor in _context.Personas on doctor.Id equals nombreDoctor.Id
                                    where trata.Estado != "A"
                                    select new
                                    {
                                        id = trata.Id,
                                        rcostoPuntosFinal = trata.CostoPuntosFinal,
                                        rfecha_hora = trata.FechaHora,
                                        restado = trata.Estado,
                                        rdescripcion = trata.Descripcion,
                                        rclienteNombre = persona.Nombre + " "+ persona.ApPaterno + " "+ persona.ApMaterno,
                                        rclientemail = user.Login,
                                        rdoctor = "Dr. "+nombreDoctor.Nombre + " "+ nombreDoctor.ApPaterno,
                                        rcita = cita.Id,
                                        rtiposervicio = tiposerv.Tipo
                                    };


            return Json(new { data = servicioResultado });
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var contTratamiento = await _context.Tratamientos.FindAsync(id);
            if (contTratamiento != null)
            {
                contTratamiento.Estado = "A";
                //_context.compras.Remove(servicioParqueo);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Compra borrada correctamente" });
            }
            else
            {
                return Json(new { success = false, message = "Error al borrar la compra" });
            }
        }

        //Actualzar los puntos del usuario
        [Authorize(Roles ="Admin,Doctor")]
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

            // Verifica que el stock de puntos sea suficiente antes de restar
            if (cliente.StockPuntos >= puntos)
            {
                // Resta los puntos
                cliente.StockPuntos -= puntos;

                // Guarda los cambios en la base de datos
                _context.Clientes.Update(cliente);
                await _context.SaveChangesAsync();

                return Ok("Stock de puntos actualizado correctamente.");
            }
            else
            {
                return BadRequest("No hay suficiente stock de puntos para realizar la operación.");
            }
        }


        //Vista de tratamientos cuando el que se loggea es un doctor
        // GET: Tratamientoes/TratamientoDoctor
        [Authorize(Roles ="Doctor")]
        public async Task<IActionResult> TratamientoDoctor()
        {
            var anitaSpaDbContext = _context.Tratamientos
                .Include(t => t.IdCitaNavigation)
                .Include(t => t.IdClienteNavigation)
                .Include(t => t.IdDoctorNavigation)
                .Include(t => t.IdTiposServicioNavigation);

            return View("TratamientoDoctor", await anitaSpaDbContext.ToListAsync());
        }
        
        //Funcion para obtener los tratamientos por doctor
        [Authorize(Roles ="Doctor")]
        [HttpGet]
        public IActionResult obtenerTratamientosPorDoctor()
        {
            // Obtiene el ID del doctor logueado desde los claims
            var doctorId = User.Claims.FirstOrDefault(c => c.Type == "PersonalId")?.Value;

            if (string.IsNullOrEmpty(doctorId))
            {
                return Unauthorized("No se pudo obtener el ID del doctor.");
            }

            // Convierte el ID del doctor a un valor entero
            int doctorIdInt = int.Parse(doctorId);

            // Filtra los tratamientos según el ID del doctor logueado
            var servicioResultado = from trata in _context.Tratamientos
                                    join cli in _context.Clientes on trata.IdCliente equals cli.Id
                                    join persona in _context.Personas on cli.Id equals persona.Id
                                    join user in _context.Usuarios on cli.Id equals user.Id
                                    join cita in _context.Cita on trata.IdCita equals cita.Id
                                    join tiposerv in _context.Tiposervicios on trata.IdTiposServicio equals tiposerv.Id
                                    join doctor in _context.Doctors on trata.IdDoctor equals doctor.Id
                                    join nombreDoctor in _context.Personas on doctor.Id equals nombreDoctor.Id
                                    where trata.Estado != "A" && trata.IdDoctor == doctorIdInt
                                    select new
                                    {
                                        id = trata.Id,
                                        rcostoPuntosFinal = trata.CostoPuntosFinal,
                                        rfecha_hora = trata.FechaHora,
                                        restado = trata.Estado,
                                        rdescripcion = trata.Descripcion,
                                        rclienteNombre = persona.Nombre + " " + persona.ApPaterno + " " + persona.ApMaterno,
                                        rclientemail = user.Login,
                                        rdoctor = "Dr. " + nombreDoctor.Nombre + " " + nombreDoctor.ApPaterno,
                                        rcita = cita.Id,
                                        rtiposervicio = tiposerv.Tipo
                                    };

            return Json(new { data = servicioResultado });
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ObtenerStockPuntos(string email)
        {
            // Validar que el correo electrónico no esté vacío
            if (string.IsNullOrEmpty(email))
            {
                return Json(new { error = "Correo de cliente no proporcionado." });
            }

            // Buscar el usuario por su correo (login) y obtener el stock de puntos del cliente
            var stockPuntos = await (from u in _context.Usuarios
                                     join c in _context.Clientes on u.Id equals c.Id
                                     where u.Login == email // Compara usando el correo electrónico
                                     select c.StockPuntos).FirstOrDefaultAsync();

            // Verificar si se encontró el cliente
            if (stockPuntos == null)
            {
                return Json(new { error = "Cliente no encontrado." });
            }

            // Devolver el stock de puntos del cliente
            return Json(new { stockPuntos });
        }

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

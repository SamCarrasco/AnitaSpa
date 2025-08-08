using AnitaSpa.Clases;
using AnitaSpa.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace AnitaSpa.Controllers
{
    //cualquier usuario autenticado puede usar [Authorize]
    //para que sea solo un rol:Authorize(Roles="Admin,Vendedor,..."
    //[Authorize(Roles ="Admin")] se puede poner a nivel de clase como tambien a nivel de metodo
    public class AccountController : Controller
    {
        private readonly AnitaSpaDbContext _context;

        public AccountController(AnitaSpaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Verificar el usuario en la base de datos
                //var usuario = _context.Usuarios
                //    .FirstOrDefault(u => u.Login == model.Login && u.Estado == "A");

                // Verificar el usuario en la base de datos
                var usuario = _context.Usuarios
                    .Include(u => u.IdNavigation) // Incluir la relación con Personal
                    .FirstOrDefault(u => u.Login == model.Login && u.Estado == "A");

                if (usuario != null)
                {
                    // Verificar la contraseña ingresada contra la contraseña encriptada
                    var passwordHasher = new PasswordHasher<Usuario>();
                    var result = passwordHasher.VerifyHashedPassword(usuario, usuario.Password, model.Password);

                    if (result == PasswordVerificationResult.Success)
                    {
                        // Crear los claims para la identidad
                        var claims = new List<Claim>
                        {
                             new Claim(ClaimTypes.Name, usuario.Login),
                             new Claim(ClaimTypes.Role, usuario.Rol), // Rol del usuario
                             new Claim("PersonalName", usuario.IdNavigation.Nombre),
                             new Claim("PersonalId", usuario.IdNavigation.Id.ToString())
                         };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                        // Iniciar sesión
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

                        // Redirigir a la página principal
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        //para registro de nuevos usuarios
        // Método GET para mostrar el formulario de registro
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Register()
        {
            //Cargar solo las personas que no tienen usuario y no son Clientes
            //var personalSinUsuario = _context.Personas
            //.Where(p => !_context.Usuarios.Any(u => u.IdNavigation.Id == p.Id) && p.Tipopersona != "Cliente")
            //.Select(p => new SelectListItem
            //{
            //    Value = p.Id.ToString(),
            //    Text = p.Nombre
            //}).ToList();
            // Cargar solo el personal que no tiene un usuario asociado
            var personalSinUsuario = _context.Personas
            .Where(p => !_context.Usuarios.Any(u => u.IdNavigation.Id == p.Id))
            .Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Nombre
            }).ToList();

            var model = new RegisterViewModel
            {
                PersonalList = personalSinUsuario
            };

            return View(model);
        }

        // Método POST para procesar el registro
        //ModelState.Remove("PersonalList");
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            ModelState.Remove("PersonalList");
            if (ModelState.IsValid)
            {
                // Verifica que las contraseñas coincidan
                if (model.Password != model.ConfirmPassword)
                {
                    ModelState.AddModelError(string.Empty, "Las contraseñas no coinciden.");
                    // Re-cargar la lista de personal en caso de error
                    model.PersonalList = _context.Personas
                        .Select(p => new SelectListItem
                        {
                            Value = p.Id.ToString(),
                            Text = p.Nombre
                        }).ToList();
                    return View(model);
                }

                // Crear el nuevo usuario
                var usuario = new Usuario
                {
                    Login = model.Login,
                    Password = model.Password, // Aquí puedes encriptar la contraseña antes de guardarla
                    Estado = model.Estado,
                    Rol = model.Rol,
                    IdNavigation = _context.Personas.Find(model.PersonalId) // Relacionar con el Personal seleccionado
                };

                // Encriptar la contraseña
                var passwordHasher = new PasswordHasher<Usuario>();
                usuario.Password = passwordHasher.HashPassword(usuario, model.Password);

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");
            }

            // Re-cargar la lista de personal en caso de error
            model.PersonalList = _context.Personas
                .Where(p => !_context.Usuarios.Any(u => u.IdNavigation.Id == p.Id))
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Nombre
                }).ToList();

            return View(model);
        }
    }


}

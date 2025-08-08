using AnitaSpa.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnitaSpa.Clases
{
    public class DbInitializer
    {
        public static async Task Initialize(AnitaSpaDbContext context)
        {
            // Si ya hay usuarios en la base de datos, no hacemos nada
            if (context.Usuarios.Any())
            {
                return; // DB has been seeded
            }

            var passwordHasher = new PasswordHasher<Usuario>();

            // Obtener el personal con el ID más bajo
            var personal = await context.Personas.OrderBy(p => p.Id).FirstOrDefaultAsync();

            // Crear el primer usuario
            var usuario = new Usuario
            {
                Login = "admin@gmail.com",
                Password = passwordHasher.HashPassword(null, "Admin@123"), // Cambia la contraseña por defecto si es necesario
                Estado = "A",
                Rol = "Admin",
                IdNavigation = personal // Asignar el personal con el ID más bajo
            };

            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();
        }
    }
}

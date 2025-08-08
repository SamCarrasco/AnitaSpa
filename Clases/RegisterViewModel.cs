using Microsoft.AspNetCore.Mvc.Rendering;

namespace AnitaSpa.Clases
{
    public class RegisterViewModel
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; } // Campo para confirmar la contraseña
        public string Estado { get; set; }
        public string Rol { get; set; }

        public int PersonalId { get; set; }
        public IEnumerable<SelectListItem> PersonalList { get; set; }
    }
}

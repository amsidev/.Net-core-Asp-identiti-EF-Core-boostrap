using _03_pages_manual.Authorization;
using _03_pages_manual.Data;
using _03_pages_manual.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _03_pages_manual.Pages
{
    public class UpdateModel : PageModel
    {
        [BindProperty]
        public AlumnosModel alumno { get; set; }
        public SelectList carreras { get; set; }

        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuthorizationService _authorizationService;

        public UpdateModel(ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IAuthorizationService authorizationService)
        {
            _context = context;
            _userManager = userManager;
            _authorizationService = authorizationService;
        }
        public async Task<IActionResult> OnGet(int ID)
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                //return RedirectToPage("/Index");
                return Forbid();
            }

            if (User.IsInRole(Roles.Secretarias) || User.IsInRole(Roles.Administradores))
            {
                try
                {
                    if (_context.Carreras == null)
                    {
                        TempData["errors"] = "Error al leer las carreras";
                        return RedirectToPage("/Index");
                    }
                    carreras = new SelectList(
                    await _context.Carreras
                    .Where(c => c.Borrado == false)
                    .OrderBy(c => c.Carrera).ToListAsync(), "ID", "Carrera");

                    alumno = await _context.Alumnos.FindAsync(ID);
                    if (alumno == null)
                    {
                        TempData["errors"] = "Alumno desconocido";
                        return RedirectToPage("/Index");
                    }
                }
                catch (Exception ex)
                {
                    TempData["errors"] = ex.Message + " " + ex.InnerException;
                    return RedirectToPage("/Index");
                }
            }
            else
            {
                TempData["errores"] = "No tienes permisos para crear alumnos. ";
                return RedirectToPage("/Index");
            }
            return Page();
        }

        //Recibe datos del formulario o de otras fuentes
        public async Task<IActionResult> OnPost()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Forbid();
            }
            if (!User.IsInRole(Roles.Secretarias) && !User.IsInRole(Roles.Administradores)) // negue
            {
                TempData["errores"] = "No tienes permisos para creaaa alumnos. ";
                return RedirectToPage("/Index");
            }
            if (_context == null || _context.Alumnos == null || _context.Carreras == null)
            {
                TempData["errores"] = "No se pudo acceder a la base de datos. ";
                return RedirectToPage("/Index");
            }
            if (!ModelState.IsValid)
            {
                carreras = new SelectList(await _context.Carreras
                                          .Where(c => c.Borrado == false)
                                          .OrderBy(c => c.Carrera).ToListAsync(),
                                "ID", "Carrera");
                return Page();
            }
            // Si para las validaciones y teien el rol requerido, podemos avanzar
            try
            {
                //ALumno esta ligado al formulario pero no al registro
                // desde el formulario usando alumno.ID
                // creamos alumnoU que si esta lifado al registro
                var alumnoU = await _context.Alumnos.FindAsync(alumno.ID);
                if (alumnoU == null)
                {
                    TempData["errores"] = "Error desconocido ";
                    return RedirectToPage("/Index");
                }

                // y si no estaa del todo autorizado ??
                var isAuthorized = await _authorizationService.AuthorizeAsync(
                    User, alumnoU,
                    Operaciones.Actualizar);

                if (!isAuthorized.Succeeded)
                { ///adf
                    return Forbid();
                }

                alumnoU.NC = alumno.NC;
                alumnoU.Nombre = alumno.Nombre;
                alumnoU.Genero = alumno.Genero;
                alumnoU.FechaNacimiento = alumno.FechaNacimiento;
                alumnoU.Promedio = alumno.Promedio;
                alumnoU.Telefono = alumno.Telefono;
                alumnoU.Correo = alumno.Correo;
                alumnoU.Deuda = alumno.Deuda;
                alumnoU.CarreraID = alumno.CarreraID;
                // otros datos

                await _context.SaveChangesAsync();
                TempData["mensajes"] = $"Alumno {alumno.Nombre} actualizado correctamente.";
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                TempData["errors"] = ex.Message + " " + ex.InnerException;
                return RedirectToPage("/Index");
            }
        }



    }
}

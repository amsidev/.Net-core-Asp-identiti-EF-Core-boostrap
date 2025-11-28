using _03_pages_manual.Authorization;
using _03_pages_manual.Data;
using _03_pages_manual.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace _03_pages_manual.Pages
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public AlumnosModel alumno { get; set; }
        public SelectList carreras { get; set; }

        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuthorizationService _authorizationService;

        public CreateModel(ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IAuthorizationService authorizationService)
        {
            _context = context;
            _userManager = userManager;
            _authorizationService = authorizationService;
        }
        public async Task<IActionResult> OnGet()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated) {
                //return RedirectToPage("/Index");
                return Forbid();
            }

            if (User.IsInRole(Roles.Secretarias) || User.IsInRole(Roles.Administradores)) {
                try
                {
                    if (_context.Carreras == null) {
                        TempData["errors"] = "Error al leer las carreras";
                        return RedirectToPage("/Index");
                    }
                    carreras = new SelectList(
                    await _context.Carreras
                    .Where(c => c.Borrado == false)
                    .OrderBy(c => c.Carrera).ToListAsync(), "ID", "Carrera");
                }
                catch (Exception ex) {
                    TempData["errors"] = ex.Message+" "+ex.InnerException;
                    return RedirectToPage("/Index");
                }
            } else
            {
                TempData["errores"] = "No tienes permisos para crear alumnos. ";
                return RedirectToPage("/Index");
            }
                return Page();
        }

        //Recibe datos del formulario o de otras fuentes
        public async Task<IActionResult> OnPost() {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Forbid();
            }
            if (!User.IsInRole(Roles.Secretarias) && !User.IsInRole(Roles.Administradores)) // negue
            {
                TempData["errores"] = "No tienes permisos para creaaa alumnos. ";
                return RedirectToPage("/Index");
            }
            if (_context == null || _context.Alumnos == null || _context.Carreras == null) {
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
                if (alumno != null)
                {
                    alumno.Borrado = false;
                    alumno.Estado = AlumnosModel.AlumnosEstados.Aspirante;
                    alumno.OwnerID = _userManager.GetUserId(User);
                    // y si no estaa del todo autorizado ??
                    var isAuthorized = await _authorizationService.AuthorizeAsync(
                        User, alumno,
                        Operaciones.Agrear);

                    if (!isAuthorized.Succeeded)
                    { ///adf
                        return Forbid();
                    }

                    _context.Alumnos.Add(alumno);
                    await _context.SaveChangesAsync();
                }

                TempData["mensajes"] = $"Alumno {alumno.Nombre} creado correctamente.";
                return RedirectToPage("/Index");
            }
            catch (Exception ex) {
                TempData["errors"] = ex.Message + " " + ex.InnerException;
                return RedirectToPage("/Index");
            }
        }


    } //fin class
}

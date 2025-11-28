using _03_pages_manual.Authorization;
using _03_pages_manual.Data;
using _03_pages_manual.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _03_pages_manual.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuthorizationService _authorizationService;

        public IList<AlumnosModel> Alumnos { get; set; }
        public IList<CarrerasModel> Carreras { get; set; }

        public IndexModel(ILogger<IndexModel> logger, ApplicationDbContext context,
            UserManager<IdentityUser> userManager, IAuthorizationService authorizationService)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
            _authorizationService = authorizationService;
        }

        // OnGet : sirve para cargar todo lo necesario cuando se accede a la pagina
        // GET : SELECT
        public async Task<ActionResult> OnGet()
        {
            try
            {
                if (User.Identity.IsAuthenticated && (User.IsInRole(Roles.Administradores)))
                {
                    Alumnos = await _context.Alumnos.ToListAsync();
                } else
                {
                    Alumnos = await _context.Alumnos.Where(a => a.Borrado == false).ToListAsync();
                }
                Carreras = await _context.Carreras.ToListAsync();
            }
            catch (Exception ex)
            {
                TempData["errores"] = ex.Message + "" + ex.InnerException;
                return Page();
            }
            return Page();
        }

        // INSERT Handler Delete
        public async Task<IActionResult> OnPostDelete(int ID)
        {
            try
            {
                var alumno = await _context.Alumnos.FindAsync(ID);
                if (alumno == null)
                {
                    TempData["errores"] = "Alumno desconocido";
                    return Page();
                }
                
                var isAuthorized = await _authorizationService.AuthorizeAsync(User, alumno, Operaciones.Borrar);

                if(!isAuthorized.Succeeded)
                {
                    TempData["errores"] = "NO tienes permiso para borrar";
                    return Page();
                }
                alumno.Borrado = true;
                await _context.SaveChangesAsync();
                TempData["mensaje"] = alumno.Nombre + " " + "fue borrado exitosamente";
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                TempData["errores"] = ex.Message + " " + ex.InnerException;
                return Page();
            }

        }

        // INSERT Handler PUT
        public async Task<IActionResult> OnPostPut(int ID)
        {
            try
            {
                var alumno = await _context.Alumnos.FindAsync(ID);
                if (alumno == null)
                {
                    TempData["errores"] = "Alumno desconocido";
                    return Page();
                }

                var isAuthorized = await _authorizationService.AuthorizeAsync(User, alumno, Operaciones.Recuperar);

                if (!isAuthorized.Succeeded)
                {
                    TempData["errores"] = "NO tienes permiso para recuperar";
                    return Page();
                }
                alumno.Borrado = false;
                await _context.SaveChangesAsync();
                TempData["mensaje"] = alumno.Nombre + " " + "fue recuperado exitosamente";
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                TempData["errores"] = ex.Message + " " + ex.InnerException;
                return Page();
            }

        }

    }// clase
}
using _03_pages_manual.Authorization;
using _03_pages_manual.Data;
using _03_pages_manual.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace _03_pages_manual.Pages
{
    public class DetailsModel : PageModel
    {
        [BindProperty]
        public AlumnosModel alumno { get; set; }
        public SelectList carreras { get; set; }

        public string OwnerUserName { get; set; }

        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuthorizationService _authorizationService;

        public DetailsModel(ApplicationDbContext context,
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
                return RedirectToPage("/Index");
            }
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

                if(User.IsInRole(Roles.Administradores))
                {
                    //alumno = await _context.Alumnos.FindAsync(ID);
                    // 
                    alumno = await _context.Alumnos
                    .Include(al => al.Carrera)
                    .FirstOrDefaultAsync(al => al.ID == ID);
                }
                else
                {
                    //alumno = await _context.Alumnos.Where(a => a.Borrado == false && a.ID == ID).FirstOrDefaultAsync();
                    alumno = await _context.Alumnos
                   .Include(al => al.Carrera)
                   .Where(al => al.Borrado == false && al.ID == ID)
                   .FirstOrDefaultAsync();
                }

                // seleccionamos al usrManager para compararsdf
                if (!string.IsNullOrEmpty(alumno.OwnerID))
                {
                    var ownerUser = await _userManager.FindByIdAsync(alumno.OwnerID);
                    // si prefieres Email en lugar de UserName, usa ownerUser?.Email
                    OwnerUserName = ownerUser?.UserName ?? ownerUser?.Email ?? "Propietario no encontrado";
                }
                else
                {
                    OwnerUserName = "No asignado";
                }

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
            return Page();
        }

        //Recibe datos del formulario o de otras fuentes
        public async Task<IActionResult> OnPost(int ID, AlumnosModel.AlumnosEstados status)
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Forbid();
            }
            if (_context == null || _context.Alumnos == null)
            {
                TempData["errores"] = "No se pudo acceder a la base de datos. ";
                return RedirectToPage("/Index");
            }
            try
            {
                var alumnoU = await _context.Alumnos.FindAsync(ID);
                if (alumnoU == null)
                {
                    TempData["errores"] = "Error desconocido ";
                    return RedirectToPage("/Index");
                }
                
                var operacion = (status == AlumnosModel.AlumnosEstados.Inscrito) ? Operaciones.Inscribir :
                    (status == AlumnosModel.AlumnosEstados.No_Aceptado) ? Operaciones.Rechazar :
                    (status == AlumnosModel.AlumnosEstados.Baja_Temporal) ? Operaciones.Suspender :
                    (status == AlumnosModel.AlumnosEstados.Baja_Definitiva) ? Operaciones.Expulsar :
                    (status == AlumnosModel.AlumnosEstados.Egreesado) ? Operaciones.Egresar :
                    (status == AlumnosModel.AlumnosEstados.Titulado) ? Operaciones.Titular :
                    Operaciones.Suspender;

                // y si no estaa del todo autorizado ??
                var isAuthorized = await _authorizationService.AuthorizeAsync(User, alumnoU, operacion);
                
                if (!isAuthorized.Succeeded)
                { ///adf
                    return Forbid();
                }
                alumnoU.Estado = status;
                //alumnoU.NC = alumno.NC;
                //alumnoU.Nombre = alumno.Nombre;
                //alumnoU.Genero = alumno.Genero;
                //alumnoU.FechaNacimiento = alumno.FechaNacimiento;
                //alumnoU.Promedio = alumno.Promedio;
                //alumnoU.Telefono = alumno.Telefono;
                //alumnoU.Correo = alumno.Correo;
                //alumnoU.Deuda = alumno.Deuda;
                //alumnoU.CarreraID = alumno.CarreraID;
                //// otros datos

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

                if (!isAuthorized.Succeeded)
                {
                    TempData["errores"] = "NO tienes permiso para borrar";
                    return Page();
                }
                alumno.Borrado = true;
                await _context.SaveChangesAsync();
                TempData["mensaje"] = alumno.Nombre + " " + "fue borrado exitosamente";
                return RedirectToPage("/Details?id="+alumno.ID);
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
                return RedirectToPage("/Details?id=" + alumno.ID);
            }
            catch (Exception ex)
            {
                TempData["errores"] = ex.Message + " " + ex.InnerException;
                return Page();
            }

        }

    }
}

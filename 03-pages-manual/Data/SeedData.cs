using _03_pages_manual.Authorization;
using _03_pages_manual.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace _03_pages_manual.Data
{
    public class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider,
            string clAdmin, string clCo1, string clsec1, string clsec2, string cluser)
        {

            using (var context = new ApplicationDbContext(serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Para fines de este ejemplo, todos los usuarios tendran el mismo password.
                // el Password se establecio con el comando :
                // dotnet user-secrets set SeedUserPW <pw>

                // Admin users pueden hacer lo que quieran
                var adminID = await EnsureUser(serviceProvider, clAdmin, "admin@net.com");
                await EnsureRole(serviceProvider, adminID, Roles.Administradores);

                // Coordinadores pueden Inscirbir y NoInscribir alumnos ya registrador por secretarias
                var coordinadorID = await EnsureUser(serviceProvider, clCo1, "coordinador1@net.com");
                await EnsureRole(serviceProvider, coordinadorID, Roles.Cordinadores);

                // Secretarias pueden Crear y Editar solo los datos que les pertenecen
                var secretaria1ID = await EnsureUser(serviceProvider, clsec1, "secretaria1@net.com");
                await EnsureRole(serviceProvider, secretaria1ID, Roles.Secretarias);

                var secretaria2ID = await EnsureUser(serviceProvider, clsec2, "secretaria2@net.com");
                await EnsureRole(serviceProvider, secretaria2ID, Roles.Secretarias);

                var userID = await EnsureUser(serviceProvider, cluser, "user@net.com");
                //await EnsureRole(serviceProvider, secretaria2ID, Roles.Alumnos);

                SeedDBCarreras(context);
                SeedDbAlumnosSecretaria(context, secretaria1ID, secretaria2ID);
            }
        }
        private static async Task<string> EnsureUser(IServiceProvider serviceProvider, string testUserPw, string UserName)
        {
            var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();

            var user = await userManager.FindByNameAsync(UserName);
            if (user == null)
            {
                user = new IdentityUser { UserName = UserName, EmailConfirmed = true };
                await userManager.CreateAsync(user, testUserPw);
            }
            if (user == null)
            {
                throw new Exception("No es una contrasea fuerte!");
            }
            return user.Id;
        }
        private static async Task<IdentityResult> EnsureRole(IServiceProvider serviceProvider, string uid, string role)
        {
            var roleManager = serviceProvider.GetService<RoleManager<IdentityRole>>();

            if (roleManager == null)
            {
                throw new Exception("roleManager null");
            }

            IdentityResult IR;
            if (!await roleManager.RoleExistsAsync(role))
            {
                IR = await roleManager.CreateAsync(new IdentityRole(role));
            }

            var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();
            var user = await userManager.FindByIdAsync(uid);
            if (user == null)
            {
                throw new Exception("The testUserPw password was probably not strong enough!");
            }

            IR = await userManager.AddToRoleAsync(user, role);
            return IR;
        }
        public static void SeedDBCarreras(ApplicationDbContext context)
        {
            if (!context.Carreras.Any())
            {
                context.Carreras.AddRange(
                    new CarrerasModel { Carrera = "Ingenieria en Sistemas Computacionales", Borrado = false },
                    new CarrerasModel { Carrera = "Ingenieria Industrial", Borrado = false },
                    new CarrerasModel { Carrera = "Ingenieria Civil", Borrado = false },
                    new CarrerasModel { Carrera = "Licenciatura en Turismo", Borrado = false },
                    new CarrerasModel { Carrera = "Ingenieria en Ciencias de Datos", Borrado = false },
                    new CarrerasModel { Carrera = "Ingenieria Quimica", Borrado = false },
                    new CarrerasModel { Carrera = "Ingenieria Bioquimica", Borrado = false }
                );
                
            }
            context.SaveChanges();

        }
        public static void SeedDbAlumnosSecretaria(ApplicationDbContext context, string secretaria1ID, string secretaria2ID)
        {
            if (!context.Alumnos.Any())
            {
                context.Alumnos.AddRange(
                    new AlumnosModel
                    {
                        NC = "00090001",
                        Nombre = "Boris Aranda",
                        Correo = "boris@mail.com",
                        Telefono = "777-777-0001",
                        FechaNacimiento = DateTime.Now,
                        Promedio = 70.0f,
                        Deuda = 900.0f,
                        Borrado = false,
                        CarreraID = 1,
                        OwnerID = secretaria1ID,
                        Estado = AlumnosModel.AlumnosEstados.Aspirante,
                        Genero = AlumnosModel.nombresGeneros.Masculino
                    },
                    new AlumnosModel
                    {
                        NC = "00090002",
                        Nombre = "Miguel Delgado",
                        Correo = "miguel@mail.com",
                        Telefono = "777-777-0002",
                        FechaNacimiento = new DateTime(2008, 6, 1, 7, 47, 0),
                        Promedio = 71.0f,
                        Deuda = 901.0f,
                        Borrado = false,
                        CarreraID = 1,
                        OwnerID = secretaria1ID,
                        Estado = AlumnosModel.AlumnosEstados.Inscrito,
                        Genero = AlumnosModel.nombresGeneros.Masculino
                    },
                    new AlumnosModel
                    {
                        NC = "00090003",
                        Nombre = "Rene Rosales",
                        Correo = "rene@mail.com",
                        Telefono = "777-777-0003",
                        FechaNacimiento = new DateTime(2009, 6, 1, 7, 47, 0),
                        Promedio = 72.0f,
                        Deuda = 902.0f,
                        Borrado = false,
                        CarreraID = 1,
                        OwnerID = secretaria1ID,
                        Estado = AlumnosModel.AlumnosEstados.Inscrito,
                        Genero = AlumnosModel.nombresGeneros.Masculino
                    },
                    new AlumnosModel
                    {
                        NC = "00090004",
                        Nombre = "Jesus Peña",
                        Correo = "pena@mail.com",
                        Telefono = "777-777-0004",
                        FechaNacimiento = new DateTime(2010, 6, 1, 7, 47, 0),
                        Promedio = 50.0f,
                        Deuda = 999.0f,
                        Borrado = false,
                        CarreraID = 1,
                        OwnerID = secretaria1ID,
                        Estado = AlumnosModel.AlumnosEstados.Baja_Temporal,
                        Genero = AlumnosModel.nombresGeneros.Sin_Especificar
                    },
                    new AlumnosModel
                    {
                        NC = "00090012",
                        Nombre = "Diana Torres",
                        Correo = "Diana@mail.com",
                        Telefono = "777-777-0021",
                        FechaNacimiento = new DateTime(2010, 6, 1, 7, 47, 0),
                        Promedio = 80.0f,
                        Deuda = 100.0f,
                        Borrado = false,
                        CarreraID = 4,
                        OwnerID = secretaria2ID,
                        Estado = AlumnosModel.AlumnosEstados.Inscrito,
                        Genero = AlumnosModel.nombresGeneros.Femenino
                    },
                    new AlumnosModel
                    {
                        NC = "00090022",
                        Nombre = "Juan Escutia",
                        Correo = "Juan@mail.com",
                        Telefono = "777-777-0121",
                        FechaNacimiento = new DateTime(2010, 7, 1, 7, 47, 0),
                        Promedio = 80.0f,
                        Deuda = 100.0f,
                        Borrado = false,
                        CarreraID = 2,
                        OwnerID = secretaria2ID,
                        Estado = AlumnosModel.AlumnosEstados.Baja_Definitiva,
                        Genero = AlumnosModel.nombresGeneros.Sin_Especificar
                    }
                );
                context.SaveChanges();
            }
        }
    }

}

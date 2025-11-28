using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace _03_pages_manual.Authorization
{
    public class Operaciones
    {
        public static OperationAuthorizationRequirement Agrear  = new OperationAuthorizationRequirement { Name = Constantes.ActualizarOperationName };

        public static OperationAuthorizationRequirement Leer
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.LeerOperacionesName
            };

        public static OperationAuthorizationRequirement Actualizar
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.ActualizarOperationName
            };

        public static OperationAuthorizationRequirement Borrar
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.BorrarOperationName
            };

        public static OperationAuthorizationRequirement Recuperar
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.RecuperarOperationName
            };

        public static OperationAuthorizationRequirement Inscribir
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.InscribirOperationName
            };

        public static OperationAuthorizationRequirement Suspender
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.SuspenderOperationName
            };

        public static OperationAuthorizationRequirement Expulsar
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.ExpulsarOperationName
            };

        public static OperationAuthorizationRequirement Egresar
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.EgresarOperationName
            };

        public static OperationAuthorizationRequirement Titular
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.TitularrOperationName
            };

        public static OperationAuthorizationRequirement Rechazar
            = new OperationAuthorizationRequirement
            {
                Name = Constantes.RechazarOperationName
            };
    }
}

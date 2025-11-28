using _03_pages_manual.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace _03_pages_manual.Authorization
{
    public class AdministradoresAuthorizationHandler
        : AuthorizationHandler<OperationAuthorizationRequirement, AlumnosModel>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, 
            OperationAuthorizationRequirement requirement, AlumnosModel resource)
        {
            if (context == null || context.User == null || requirement == null || resource == null) { 
                return Task.CompletedTask;
            }
            if (requirement.Name != Constantes.AgregarOperationName &&
                requirement.Name != Constantes.ActualizarOperationName &&
                requirement.Name != Constantes.LeerOperacionesName &&
                requirement.Name != Constantes.BorrarOperationName &&
                requirement.Name != Constantes.RecuperarOperationName &&
                requirement.Name != Constantes.InscribirOperationName) {
                return Task.CompletedTask;
            }
            if (context.User.IsInRole(Roles.Administradores)) {
                context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }


    }
}

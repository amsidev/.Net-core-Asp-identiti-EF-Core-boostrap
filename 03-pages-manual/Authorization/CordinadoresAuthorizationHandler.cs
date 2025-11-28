using _03_pages_manual.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace _03_pages_manual.Authorization
{
    public class CordinadoresAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement, AlumnosModel>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OperationAuthorizationRequirement requirement, AlumnosModel resource)
        {
            if (context == null || context.User == null || requirement == null || resource == null)
            {
                return Task.CompletedTask;
            }
            if (requirement.Name != Constantes.LeerOperacionesName &&
                requirement.Name != Constantes.InscribirOperationName &&
                requirement.Name != Constantes.SuspenderOperationName &&
                requirement.Name != Constantes.ExpulsarOperationName &&
                requirement.Name != Constantes.RechazarOperationName &&
                requirement.Name != Constantes.TitularrOperationName &&
                requirement.Name != Constantes.EgresarOperationName)
            {
                return Task.CompletedTask;
            }
            if (context.User.IsInRole(Roles.Cordinadores))
            {
                context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }

    }
}

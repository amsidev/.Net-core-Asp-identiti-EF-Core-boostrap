using _03_pages_manual.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Identity;

namespace _03_pages_manual.Authorization
{
    public class SecretariasAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement, AlumnosModel>
    {
        UserManager<IdentityUser> userManager;

        public SecretariasAuthorizationHandler(UserManager<IdentityUser> userManager)
        {
            this.userManager = userManager;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OperationAuthorizationRequirement requirement, AlumnosModel resource)
        {
            if (context == null || context.User == null || requirement == null || resource == null)
            {
                return Task.CompletedTask;
            }
            if (requirement.Name != Constantes.AgregarOperationName &&
                requirement.Name != Constantes.ActualizarOperationName &&
                requirement.Name != Constantes.LeerOperacionesName &&
                requirement.Name != Constantes.BorrarOperationName)
            {
                return Task.CompletedTask;
            }
            if (context.User.IsInRole(Roles.Secretarias))
            {
                if (resource.OwnerID == userManager.GetUserId(context.User)) {
                    context.Succeed(requirement);
                }
            }
            return Task.CompletedTask;
        }

    }
}

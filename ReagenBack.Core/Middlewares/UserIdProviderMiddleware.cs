using ReagenBack.Core.Repositories;
using ReagenBack.Core.Utils;

namespace ReagenBack.Core.Middlewares;

// FIXME: Isso pode bloquear requisições que devem aconttecer sem autenticação
// adicionar um teste

public class UserIdProviderMiddleware(
    UserRepository userRepository,
    IStructuredHttpContext structuredHttpContext
) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var authProviderId = structuredHttpContext.AuthProviderId;

        if (authProviderId != null)
        {
            var user = await userRepository.GetByProviderIdAsync(authProviderId);

            if (user == null)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }

            structuredHttpContext.UserId = user.Id;
        }

        await next(context);
    }
}

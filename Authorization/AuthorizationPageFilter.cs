using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection;

namespace PreasticWeb.Authorization
{
    public class AuthorizationPageFilter : IAsyncPageFilter
    {
        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            return Task.CompletedTask;
        }

        public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            var handlerType = context.HandlerInstance?.GetType();
            if (handlerType == null)
            {
                await next();
                return;
            }

            var attribute = handlerType.GetCustomAttribute<RequireRoleAttribute>();

            // If no attribute, allow access
            if (attribute == null)
            {
                await next();
                return;
            }

            var session = context.HttpContext.Session;
            var userId = session.GetString("UserId");
            var userRole = session.GetString("UserRole");

            // Not logged in → redirect to login
            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new RedirectToPageResult("/Login");
                return;
            }

            // Role required but doesn't match
            if (!string.IsNullOrEmpty(attribute.Role) && attribute.Role != userRole)
            {
                // If admin tries to access a client-only page, send to admin panel
                if (userRole == "Admin")
                {
                    context.Result = new RedirectToPageResult("/Admin");
                    return;
                }

                // Otherwise send to their dashboard
                context.Result = new RedirectToPageResult("/Dashboard");
                return;
            }

            await next();
        }
    }
}
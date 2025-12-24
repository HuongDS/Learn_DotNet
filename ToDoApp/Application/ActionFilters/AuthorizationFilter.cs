using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ToDoApp.Application.ActionFilters
{
    public class AuthorizationFilter : IAuthorizationFilter
    {
        private readonly string[] _roles;
        public AuthorizationFilter(string role)
        {
            _roles = role.Split(",");

        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //var userId = context.HttpContext.Session.GetInt32("UserId");
            //if (userId == null)
            //{
            //    context.Result = new StatusCodeResult(401);
            //    return;
            //}

            //var role = context.HttpContext.Session.GetString("Role");
            //if (!_roles.Contains(role))
            //{
            //    context.Result = new StatusCodeResult(403);
            //}

            context.HttpContext.Request.Headers.TryGetValue("Authorization", out var authorizationHeader);
            var accessToken = authorizationHeader.FirstOrDefault().Split(" ").Last();



        }
    }
}

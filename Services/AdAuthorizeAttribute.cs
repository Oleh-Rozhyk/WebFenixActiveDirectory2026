using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebFenixActiveDirectory2026.Services
{
    public class AdAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
    {
        var username = context.HttpContext.Session.GetString("User");

        if (string.IsNullOrEmpty(username))
        {
            // Користувач не залогінений → редірект на Login
            context.Result = new RedirectToActionResult("LogIn", "Home", null);
        }
    }
    }
}
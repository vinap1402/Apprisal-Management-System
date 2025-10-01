using ApprSystem_Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;


namespace DL_ApprSystem.DB_Utility
{
    public class CustomAuthorizeAttribute: Attribute, IAuthorizationFilter
    {
        private readonly UserRoles[] _allowedRoles;

        public CustomAuthorizeAttribute(params UserRoles[] roles)
        {
            _allowedRoles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Access the session from HttpContext
            var session = context.HttpContext.Session;
            var userRolestring = session.GetString("UserRole");

            if (string.IsNullOrEmpty(userRolestring) || !Enum.TryParse<UserRoles>(userRolestring, out var userRole))
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
                return;
            }

            if (!_allowedRoles.Contains(userRole))
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
            }
        }
    }
}

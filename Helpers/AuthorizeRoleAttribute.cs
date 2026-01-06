using System;
using System.Web;
using System.Web.Mvc;

namespace NammaVeeduRGCET.Helpers
{
    public class AuthorizeRoleAttribute : AuthorizeAttribute
    {
        private readonly string[] _roles;

        public AuthorizeRoleAttribute(params string[] roles)
        {
            _roles = roles;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext.Session["UserId"] == null)
                return false;

            var userRole = httpContext.Session["UserRole"]?.ToString();
            
            if (string.IsNullOrEmpty(userRole))
                return false;

            foreach (var role in _roles)
            {
                if (userRole.Equals(role, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.Session["UserId"] == null)
            {
                // User not logged in, redirect to login
                filterContext.Result = new RedirectResult("~/Account/Login?returnUrl=" + 
                    HttpUtility.UrlEncode(filterContext.HttpContext.Request.RawUrl));
            }
            else
            {
                // User logged in but doesn't have required role
                filterContext.Result = new RedirectResult("~/Home/AccessDenied");
            }
        }
    }

    public class AdminAuthorizeAttribute : AuthorizeRoleAttribute
    {
        public AdminAuthorizeAttribute() : base("Admin")
        {
        }
    }

    public class CustomerAuthorizeAttribute : AuthorizeRoleAttribute
    {
        public CustomerAuthorizeAttribute() : base("Customer")
        {
        }
    }

    public class AuthenticatedUserAttribute : AuthorizeRoleAttribute
    {
        public AuthenticatedUserAttribute() : base("Admin", "Customer")
        {
        }
    }
}

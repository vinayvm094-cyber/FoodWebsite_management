using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Helpers;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;

namespace NammaVeeduRGCET
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Configure Anti-Forgery Token
            AntiForgeryConfig.UniqueClaimTypeIdentifier = System.Security.Claims.ClaimTypes.NameIdentifier;
            AntiForgeryConfig.CookieName = "__RequestVerificationToken";
            AntiForgeryConfig.RequireSsl = false; // Set to true in production with HTTPS

            // Initialize Entity Framework Database
            Database.SetInitializer(new NammaVeeduRGCETInitializer());

            // Connect to existing NammaVeeduRGCET database
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Just verify connection to existing database - don't force initialization
                    var canConnect = context.Database.Exists();
                    System.Diagnostics.Debug.WriteLine($"Connected to NammaVeeduRGCET database: {canConnect}");
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't crash the application
                System.Diagnostics.Debug.WriteLine($"Database connection error: {ex.Message}");
            }
        }

        protected void Application_Error()
        {
            var exception = Server.GetLastError();

            // Handle anti-forgery token errors
            if (exception is HttpAntiForgeryException)
            {
                Server.ClearError();
                Response.Redirect("~/Home/Index?error=token");
            }
        }
    }
}

using System;
using System.Web;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Helpers
{
    public static class SessionHelper
    {
        // Session Keys
        private const string USER_ID_KEY = "UserId";
        private const string USER_NAME_KEY = "UserName";
        private const string USER_EMAIL_KEY = "UserEmail";
        private const string USER_ROLE_KEY = "UserRole";
        private const string USER_FULL_NAME_KEY = "UserFullName";

        // Set user session
        public static void SetUserSession(User user)
        {
            HttpContext.Current.Session[USER_ID_KEY] = user.UserId;
            HttpContext.Current.Session[USER_NAME_KEY] = user.FirstName;
            HttpContext.Current.Session[USER_EMAIL_KEY] = user.Email;
            HttpContext.Current.Session[USER_ROLE_KEY] = user.Role;
            HttpContext.Current.Session[USER_FULL_NAME_KEY] = user.FullName;
        }

        // Clear user session
        public static void ClearUserSession()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }

        // Get user session properties
        public static int? GetUserId()
        {
            return HttpContext.Current.Session[USER_ID_KEY] as int?;
        }

        public static string GetUserName()
        {
            return HttpContext.Current.Session[USER_NAME_KEY]?.ToString();
        }

        public static string GetUserEmail()
        {
            return HttpContext.Current.Session[USER_EMAIL_KEY]?.ToString();
        }

        public static string GetUserRole()
        {
            return HttpContext.Current.Session[USER_ROLE_KEY]?.ToString();
        }

        public static string GetUserFullName()
        {
            return HttpContext.Current.Session[USER_FULL_NAME_KEY]?.ToString();
        }

        // Check user authentication and role
        public static bool IsUserLoggedIn()
        {
            return GetUserId().HasValue;
        }

        public static bool IsAdmin()
        {
            return GetUserRole()?.Equals("Admin", System.StringComparison.OrdinalIgnoreCase) == true;
        }

        public static bool IsCustomer()
        {
            return GetUserRole()?.Equals("Customer", System.StringComparison.OrdinalIgnoreCase) == true;
        }

        // Cart session management
        private const string CART_COUNT_KEY = "CartCount";

        public static void SetCartCount(int count)
        {
            HttpContext.Current.Session[CART_COUNT_KEY] = count;
        }

        public static int GetCartCount()
        {
            return (int)(HttpContext.Current.Session[CART_COUNT_KEY] ?? 0);
        }

        public static void UpdateCartCount(int change)
        {
            var currentCount = GetCartCount();
            var newCount = currentCount + change;
            SetCartCount(newCount < 0 ? 0 : newCount);
        }
    }
}

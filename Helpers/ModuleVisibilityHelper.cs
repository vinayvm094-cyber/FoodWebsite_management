using System.Collections.Generic;
using System.Configuration;

namespace NammaVeeduRGCET.Helpers
{
    public static class ModuleVisibilityHelper
    {
        // Define which modules should be visible by default
        private static readonly Dictionary<string, bool> DefaultModuleVisibility = new Dictionary<string, bool>
        {
            // Core Customer Modules (Always Visible)
            {"Menu", true},
            {"Cart", true},
            {"MyOrders", true},
            {"Wallet", true},
            
            // Optional Customer Modules (Can be hidden)
            {"OrderTracking", true},
            {"Referral", false},        // Hidden by default
            {"Coupons", true},
            {"Favorites", false},       // Hidden by default
            {"Notifications", true},
            
            // Admin Modules (Admin only)
            {"AdminDashboard", true},
            {"ActivityLogs", false},    // Hidden by default
            {"ThemeCustomizer", false}, // Hidden by default
            {"CouponManagement", true},
            
            // General Modules
            {"DatabaseStatus", false},  // Hidden by default
            {"AllModules", false},      // Hidden by default
            {"Search", true}
        };

        /// <summary>
        /// Check if a module should be visible
        /// </summary>
        public static bool IsModuleVisible(string moduleName)
        {
            // Check web.config for override
            var configValue = ConfigurationManager.AppSettings[$"Module_{moduleName}_Visible"];
            if (!string.IsNullOrEmpty(configValue))
            {
                bool.TryParse(configValue, out bool configVisible);
                return configVisible;
            }

            // Use default visibility
            return DefaultModuleVisibility.ContainsKey(moduleName) && DefaultModuleVisibility[moduleName];
        }

        /// <summary>
        /// Get all visible customer modules
        /// </summary>
        public static List<string> GetVisibleCustomerModules()
        {
            var visibleModules = new List<string>();
            
            var customerModules = new[]
            {
                "Menu", "Cart", "MyOrders", "Wallet", "OrderTracking", 
                "Referral", "Coupons", "Favorites", "Notifications"
            };

            foreach (var module in customerModules)
            {
                if (IsModuleVisible(module))
                {
                    visibleModules.Add(module);
                }
            }

            return visibleModules;
        }

        /// <summary>
        /// Get all visible admin modules
        /// </summary>
        public static List<string> GetVisibleAdminModules()
        {
            var visibleModules = new List<string>();
            
            var adminModules = new[]
            {
                "AdminDashboard", "ActivityLogs", "ThemeCustomizer", "CouponManagement"
            };

            foreach (var module in adminModules)
            {
                if (IsModuleVisible(module))
                {
                    visibleModules.Add(module);
                }
            }

            return visibleModules;
        }

        /// <summary>
        /// Check if advanced modules should be shown
        /// </summary>
        public static bool ShowAdvancedModules()
        {
            var showAdvanced = ConfigurationManager.AppSettings["ShowAdvancedModules"];
            return !string.IsNullOrEmpty(showAdvanced) && bool.Parse(showAdvanced);
        }

        /// <summary>
        /// Check if debug modules should be shown
        /// </summary>
        public static bool ShowDebugModules()
        {
            var showDebug = ConfigurationManager.AppSettings["ShowDebugModules"];
            return !string.IsNullOrEmpty(showDebug) && bool.Parse(showDebug);
        }
    }
}

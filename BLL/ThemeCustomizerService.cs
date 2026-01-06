using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.IO;
using System.Web;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class ThemeCustomizerService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public ThemeCustomizerService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public ThemeCustomizerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get all theme settings
        public List<ThemeSettings> GetAllSettings()
        {
            try
            {
                return _unitOfWork.ThemeSettingsRepository
                    .GetAll()
                    .OrderBy(ts => ts.Category).ThenBy(ts => ts.SettingKey)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting theme settings: {ex.Message}");
            }
        }

        // Get settings by category
        public List<ThemeSettings> GetSettingsByCategory(string category)
        {
            try
            {
                return _unitOfWork.ThemeSettingsRepository
                    .Find(ts => ts.Category == category)
                    .OrderBy(ts => ts.SettingKey)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting settings by category: {ex.Message}");
            }
        }

        // Get setting by key
        public ThemeSettings GetSettingByKey(string settingKey)
        {
            try
            {
                return _unitOfWork.ThemeSettingsRepository
                    .FirstOrDefault(ts => ts.SettingKey == settingKey);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting setting by key: {ex.Message}");
            }
        }

        // Get setting value by key
        public string GetSettingValue(string settingKey, string defaultValue = null)
        {
            try
            {
                var setting = GetSettingByKey(settingKey);
                return setting?.SettingValue ?? defaultValue;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting setting value: {ex.Message}");
            }
        }

        // Update or create setting
        public bool UpdateSetting(string settingKey, string settingValue, string settingType = "Text", 
            string category = "General", string description = null, int? updatedBy = null)
        {
            try
            {
                var existingSetting = GetSettingByKey(settingKey);

                if (existingSetting != null)
                {
                    existingSetting.SettingValue = settingValue;
                    existingSetting.SettingType = settingType;
                    existingSetting.Category = category;
                    existingSetting.Description = description;
                    existingSetting.UpdatedBy = updatedBy;
                    existingSetting.UpdatedDate = DateTime.Now;

                    _unitOfWork.ThemeSettingsRepository.Update(existingSetting);
                }
                else
                {
                    var newSetting = new ThemeSettings
                    {
                        SettingKey = settingKey,
                        SettingValue = settingValue,
                        SettingType = settingType,
                        Category = category,
                        Description = description,
                        UpdatedBy = updatedBy,
                        UpdatedDate = DateTime.Now
                    };

                    _unitOfWork.ThemeSettingsRepository.Insert(newSetting);
                }

                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating setting: {ex.Message}");
            }
        }

        // Update multiple settings
        public bool UpdateMultipleSettings(Dictionary<string, string> settings, int? updatedBy = null)
        {
            try
            {
                foreach (var setting in settings)
                {
                    var existingSetting = GetSettingByKey(setting.Key);
                    
                    if (existingSetting != null)
                    {
                        existingSetting.SettingValue = setting.Value;
                        existingSetting.UpdatedBy = updatedBy;
                        existingSetting.UpdatedDate = DateTime.Now;
                        _unitOfWork.ThemeSettingsRepository.Update(existingSetting);
                    }
                }

                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating multiple settings: {ex.Message}");
            }
        }

        // Initialize default theme settings
        public bool InitializeDefaultSettings(int? updatedBy = null)
        {
            try
            {
                var defaultSettings = new Dictionary<string, (string value, string type, string category, string description, string settingName, string possibleValues, int? minValue, int? maxValue)>
                {
                    // Brand Settings
                    { "site_name", ("Namma Veedu RGCET", "Text", "Brand", "Website name", "Site Name", null, null, null) },
                    { "site_tagline", ("Delicious Food Delivered", "Text", "Brand", "Website tagline", "Site Tagline", null, null, null) },
                    { "site_logo", ("/Content/images/logo.png", "File", "Brand", "Website logo", "Site Logo", null, null, null) },
                    { "site_favicon", ("/Content/images/favicon.ico", "File", "Brand", "Website favicon", "Site Favicon", null, null, null) },

                    // Color Settings
                    { "primary_color", ("#007bff", "Color", "Colors", "Primary brand color", "Primary Color", null, null, null) },
                    { "secondary_color", ("#6c757d", "Color", "Colors", "Secondary color", "Secondary Color", null, null, null) },
                    { "success_color", ("#28a745", "Color", "Colors", "Success color", "Success Color", null, null, null) },
                    { "danger_color", ("#dc3545", "Color", "Colors", "Danger color", "Danger Color", null, null, null) },
                    { "warning_color", ("#ffc107", "Color", "Colors", "Warning color", "Warning Color", null, null, null) },
                    { "info_color", ("#17a2b8", "Color", "Colors", "Info color", "Info Color", null, null, null) },

                    // Layout Settings
                    { "header_style", ("fixed", "Select", "Layout", "Header style (fixed/static)", "Header Style", "fixed,static", null, null) },
                    { "footer_style", ("dark", "Select", "Layout", "Footer style (dark/light)", "Footer Style", "dark,light", null, null) },
                    { "sidebar_position", ("left", "Select", "Layout", "Sidebar position (left/right)", "Sidebar Position", "left,right", null, null) },
                    { "container_width", ("1200", "Number", "Layout", "Container max width in pixels", "Container Width", null, 800, 1920) },

                    // Typography
                    { "font_family", ("'Segoe UI', Tahoma, Geneva, Verdana, sans-serif", "Select", "Typography", "Primary font family", "Font Family", "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif,Arial, sans-serif,'Times New Roman', serif,'Courier New', monospace", null, null) },
                    { "font_size_base", ("16", "Number", "Typography", "Base font size in pixels", "Base Font Size", null, 12, 24) },
                    { "heading_font_family", ("'Segoe UI', Tahoma, Geneva, Verdana, sans-serif", "Select", "Typography", "Heading font family", "Heading Font Family", "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif,Arial, sans-serif,'Times New Roman', serif,'Courier New', monospace", null, null) },

                    // Banner Settings
                    { "hero_banner_image", ("/Content/images/hero-banner.jpg", "File", "Banner", "Hero banner image", "Hero Banner Image", null, null, null) },
                    { "hero_banner_title", ("Welcome to Namma Veedu RGCET", "Text", "Banner", "Hero banner title", "Hero Banner Title", null, null, null) },
                    { "hero_banner_subtitle", ("Experience the best of South Indian flavors and mouth-watering fast food, made with traditional recipes, fresh ingredients, and home-style cooking — delivered straight to your doorstep", "Text", "Banner", "Hero banner subtitle", "Hero Banner Subtitle", null, null, null) },
                    { "show_hero_banner", ("true", "Select", "Banner", "Show hero banner on homepage", "Show Hero Banner", "true,false", null, null) },

                    // Contact Information
                    { "contact_phone", ("+91 98765 43210", "Text", "Contact", "Contact phone number", "Contact Phone", null, null, null) },
                    { "contact_email", ("info@nammaveedurgcet.com", "Text", "Contact", "Contact email address", "Contact Email", null, null, null) },
                    { "contact_address", ("RGCET Campus, Hyderabad", "Textarea", "Contact", "Contact address", "Contact Address", null, null, null) },
                    { "business_hours", ("Mon-Sun: 9:00 AM - 11:00 PM", "Text", "Contact", "Business hours", "Business Hours", null, null, null) },

                    // Social Media
                    { "facebook_url", ("https://facebook.com/nammaveedurgcet", "Text", "Social", "Facebook page URL", "Facebook URL", null, null, null) },
                    { "twitter_url", ("https://twitter.com/nammaveedurgcet", "Text", "Social", "Twitter profile URL", "Twitter URL", null, null, null) },
                    { "instagram_url", ("https://instagram.com/nammaveedurgcet", "Text", "Social", "Instagram profile URL", "Instagram URL", null, null, null) },
                    { "youtube_url", ("", "Text", "Social", "YouTube channel URL", "YouTube URL", null, null, null) },

                    // Features
                    { "enable_online_payment", ("true", "Select", "Features", "Enable online payment", "Enable Online Payment", "true,false", null, null) },
                    { "enable_cash_on_delivery", ("true", "Select", "Features", "Enable cash on delivery", "Enable Cash on Delivery", "true,false", null, null) },
                    { "enable_user_registration", ("true", "Select", "Features", "Enable user registration", "Enable User Registration", "true,false", null, null) },
                    { "enable_reviews", ("true", "Select", "Features", "Enable food item reviews", "Enable Reviews", "true,false", null, null) },
                    { "enable_wishlist", ("true", "Select", "Features", "Enable wishlist/favorites", "Enable Wishlist", "true,false", null, null) },
                    { "enable_referral_program", ("true", "Select", "Features", "Enable referral program", "Enable Referral Program", "true,false", null, null) },

                    // SEO Settings
                    { "meta_title", ("Namma Veedu RGCET - Online Food Ordering", "Text", "SEO", "Default meta title", "Meta Title", null, null, null) },
                    { "meta_description", ("Experience the best of South Indian flavors and mouth-watering fast food, made with traditional recipes, fresh ingredients, and home-style cooking — delivered straight to your doorstep", "Textarea", "SEO", "Default meta description", "Meta Description", null, null, null) },
                    { "meta_keywords", ("food delivery, online ordering, RGCET, Hyderabad", "Text", "SEO", "Default meta keywords", "Meta Keywords", null, null, null) },

                    // Email Settings
                    { "smtp_host", ("smtp.gmail.com", "Text", "Email", "SMTP host", "SMTP Host", null, null, null) },
                    { "smtp_port", ("587", "Number", "Email", "SMTP port", "SMTP Port", null, 1, 65535) },
                    { "smtp_username", ("", "Text", "Email", "SMTP username", "SMTP Username", null, null, null) },
                    { "smtp_password", ("", "Text", "Email", "SMTP password", "SMTP Password", null, null, null) },
                    { "from_email", ("noreply@nammaveedurgcet.com", "Text", "Email", "From email address", "From Email", null, null, null) },
                    { "from_name", ("Namma Veedu RGCET", "Text", "Email", "From name", "From Name", null, null, null) }
                };

                foreach (var setting in defaultSettings)
                {
                    var existingSetting = GetSettingByKey(setting.Key);
                    if (existingSetting == null)
                    {
                        var newSetting = new ThemeSettings
                        {
                            SettingKey = setting.Key,
                            SettingValue = setting.Value.value,
                            SettingType = setting.Value.type,
                            Category = setting.Value.category,
                            Description = setting.Value.description,
                            SettingName = setting.Value.settingName,
                            PossibleValues = setting.Value.possibleValues,
                            MinValue = setting.Value.minValue,
                            MaxValue = setting.Value.maxValue,
                            UpdatedBy = updatedBy,
                            UpdatedDate = DateTime.Now
                        };

                        _unitOfWork.ThemeSettingsRepository.Insert(newSetting);
                    }
                }

                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error initializing default settings: {ex.Message}");
            }
        }

        // Get theme configuration for frontend
        public dynamic GetThemeConfiguration()
        {
            try
            {
                var settings = GetAllSettings();
                var config = new Dictionary<string, object>();

                foreach (var setting in settings)
                {
                    var value = setting.SettingValue;
                    
                    // Convert boolean strings to actual booleans
                    if (setting.SettingType == "Boolean")
                    {
                        config[setting.SettingKey] = value.ToLower() == "true";
                    }
                    // Convert number strings to numbers
                    else if (setting.SettingType == "Number")
                    {
                        if (int.TryParse(value, out int intValue))
                            config[setting.SettingKey] = intValue;
                        else if (decimal.TryParse(value, out decimal decimalValue))
                            config[setting.SettingKey] = decimalValue;
                        else
                            config[setting.SettingKey] = value;
                    }
                    else
                    {
                        config[setting.SettingKey] = value;
                    }
                }

                return config;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting theme configuration: {ex.Message}");
            }
        }

        // Generate CSS from theme settings
        public string GenerateCustomCSS()
        {
            try
            {
                var settings = GetAllSettings().ToDictionary(s => s.SettingKey, s => s.SettingValue);
                var css = new System.Text.StringBuilder();

                css.AppendLine("/* Auto-generated CSS from Theme Customizer */");
                css.AppendLine(":root {");

                // CSS Variables
                if (settings.ContainsKey("primary_color"))
                    css.AppendLine($"  --primary-color: {settings["primary_color"]};");
                if (settings.ContainsKey("secondary_color"))
                    css.AppendLine($"  --secondary-color: {settings["secondary_color"]};");
                if (settings.ContainsKey("success_color"))
                    css.AppendLine($"  --success-color: {settings["success_color"]};");
                if (settings.ContainsKey("danger_color"))
                    css.AppendLine($"  --danger-color: {settings["danger_color"]};");
                if (settings.ContainsKey("warning_color"))
                    css.AppendLine($"  --warning-color: {settings["warning_color"]};");
                if (settings.ContainsKey("info_color"))
                    css.AppendLine($"  --info-color: {settings["info_color"]};");

                if (settings.ContainsKey("font_family"))
                    css.AppendLine($"  --font-family: {settings["font_family"]};");
                if (settings.ContainsKey("font_size_base"))
                    css.AppendLine($"  --font-size-base: {settings["font_size_base"]};");
                if (settings.ContainsKey("heading_font_family"))
                    css.AppendLine($"  --heading-font-family: {settings["heading_font_family"]};");

                css.AppendLine("}");
                css.AppendLine();

                // Body styles
                css.AppendLine("body {");
                if (settings.ContainsKey("font_family"))
                    css.AppendLine($"  font-family: var(--font-family);");
                if (settings.ContainsKey("font_size_base"))
                    css.AppendLine($"  font-size: var(--font-size-base);");
                css.AppendLine("}");
                css.AppendLine();

                // Heading styles
                css.AppendLine("h1, h2, h3, h4, h5, h6 {");
                if (settings.ContainsKey("heading_font_family"))
                    css.AppendLine($"  font-family: var(--heading-font-family);");
                css.AppendLine("}");
                css.AppendLine();

                // Primary color overrides
                css.AppendLine(".btn-primary, .bg-primary { background-color: var(--primary-color) !important; }");
                css.AppendLine(".text-primary { color: var(--primary-color) !important; }");
                css.AppendLine(".border-primary { border-color: var(--primary-color) !important; }");
                css.AppendLine();

                // Container width
                if (settings.ContainsKey("container_width"))
                {
                    css.AppendLine($".container {{ max-width: {settings["container_width"]}; }}");
                    css.AppendLine();
                }

                // Header styles
                if (settings.ContainsKey("header_style") && settings["header_style"] == "fixed")
                {
                    css.AppendLine(".navbar { position: fixed; top: 0; width: 100%; z-index: 1030; }");
                    css.AppendLine("body { padding-top: 70px; }");
                    css.AppendLine();
                }

                return css.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating custom CSS: {ex.Message}");
            }
        }

        // Save custom CSS to file
        public bool SaveCustomCSSToFile()
        {
            try
            {
                var css = GenerateCustomCSS();
                var cssPath = HttpContext.Current.Server.MapPath("~/Content/css/custom-theme.css");
                
                // Ensure directory exists
                var directory = Path.GetDirectoryName(cssPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(cssPath, css);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving custom CSS to file: {ex.Message}");
            }
        }

        // Reset to default theme
        public bool ResetToDefault(int? updatedBy = null)
        {
            try
            {
                // Delete all existing settings
                var allSettings = _unitOfWork.ThemeSettingsRepository.GetAll().ToList();
                foreach (var setting in allSettings)
                {
                    _unitOfWork.ThemeSettingsRepository.Delete(setting);
                }

                _unitOfWork.Save();

                // Initialize default settings
                return InitializeDefaultSettings(updatedBy);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error resetting to default theme: {ex.Message}");
            }
        }

        // Export theme settings
        public string ExportThemeSettings()
        {
            try
            {
                var settings = GetAllSettings();
                var exportData = settings.Select(s => new
                {
                    s.SettingKey,
                    s.SettingValue,
                    s.SettingType,
                    s.Category,
                    s.Description
                }).ToList();

                return Newtonsoft.Json.JsonConvert.SerializeObject(exportData, Newtonsoft.Json.Formatting.Indented);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error exporting theme settings: {ex.Message}");
            }
        }

        // Import theme settings
        public bool ImportThemeSettings(string jsonData, int? updatedBy = null)
        {
            try
            {
                var importData = Newtonsoft.Json.JsonConvert.DeserializeObject<List<dynamic>>(jsonData);
                
                foreach (var item in importData)
                {
                    UpdateSetting(
                        item.SettingKey.ToString(),
                        item.SettingValue.ToString(),
                        item.SettingType.ToString(),
                        item.Category.ToString(),
                        item.Description?.ToString(),
                        updatedBy
                    );
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error importing theme settings: {ex.Message}");
            }
        }

        // Get categories list
        public List<string> GetCategories()
        {
            try
            {
                return _unitOfWork.ThemeSettingsRepository
                    .GetAll()
                    .Select(ts => ts.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting categories: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

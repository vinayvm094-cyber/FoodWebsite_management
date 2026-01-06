using System;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    [AdminAuthorize]
    public class ThemeCustomizerController : BaseController
    {
        private readonly ThemeCustomizerService _themeService;

        public ThemeCustomizerController()
        {
            _themeService = new ThemeCustomizerService(_unitOfWork);
        }

        // GET: Theme Customizer Dashboard
        public ActionResult Index()
        {
            try
            {
                var categories = _themeService.GetCategories();
                ViewBag.Categories = categories;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading theme customizer: " + ex.Message;
                return View();
            }
        }

        // GET: Settings by Category
        public ActionResult Category(string category = "Brand")
        {
            try
            {
                var settings = _themeService.GetSettingsByCategory(category);
                var categories = _themeService.GetCategories();
                
                ViewBag.CurrentCategory = category;
                ViewBag.Categories = categories;
                
                return View(settings);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading category settings: " + ex.Message;
                return View();
            }
        }

        // AJAX: Get Settings by Category
        [HttpGet]
        public JsonResult GetSettingsByCategory(string category)
        {
            try
            {
                var settings = _themeService.GetSettingsByCategory(category);
                
                var settingsData = settings.Select(s => new
                {
                    settingId = s.SettingId,
                    settingKey = s.SettingKey,
                    settingValue = s.SettingValue,
                    settingType = s.SettingType,
                    category = s.Category,
                    description = s.Description,
                    updatedDate = s.UpdatedDate.ToString("dd MMM yyyy, hh:mm tt"),
                    updatedBy = s.UpdatedByUser?.FirstName + " " + s.UpdatedByUser?.LastName
                }).ToList();

                return Json(new { success = true, settings = settingsData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Update Setting
        [HttpPost]
        public JsonResult UpdateSetting(string settingKey, string settingValue, string settingType = "Text", 
            string category = "General", string description = null)
        {
            try
            {
                var adminUserId = SessionHelper.GetUserId();
                var success = _themeService.UpdateSetting(settingKey, settingValue, settingType, 
                    category, description, adminUserId);

                if (success)
                {
                    // Regenerate CSS file
                    _themeService.SaveCustomCSSToFile();
                    
                    return Json(new { success = true, message = "Setting updated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update setting" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Update Multiple Settings
        [HttpPost]
        public JsonResult UpdateMultipleSettings(Dictionary<string, string> settings)
        {
            try
            {
                var adminUserId = SessionHelper.GetUserId();
                var success = _themeService.UpdateMultipleSettings(settings, adminUserId);

                if (success)
                {
                    // Regenerate CSS file
                    _themeService.SaveCustomCSSToFile();
                    
                    return Json(new { success = true, message = "Settings updated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update settings" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Get Theme Configuration
        [HttpGet]
        public JsonResult GetThemeConfiguration()
        {
            try
            {
                var config = _themeService.GetThemeConfiguration();
                return Json(new { success = true, config = config }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Generate Custom CSS
        [HttpGet]
        public JsonResult GenerateCustomCSS()
        {
            try
            {
                var css = _themeService.GenerateCustomCSS();
                return Json(new { success = true, css = css }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Save CSS to File
        [HttpPost]
        public JsonResult SaveCSSToFile()
        {
            try
            {
                var success = _themeService.SaveCustomCSSToFile();
                
                if (success)
                {
                    return Json(new { success = true, message = "CSS file saved successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save CSS file" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Reset to Default Theme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetToDefault()
        {
            try
            {
                var adminUserId = SessionHelper.GetUserId();
                var success = _themeService.ResetToDefault(adminUserId);

                if (success)
                {
                    // Regenerate CSS file
                    _themeService.SaveCustomCSSToFile();
                    
                    TempData["SuccessMessage"] = "Theme reset to default successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to reset theme to default";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error resetting theme: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Initialize Default Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InitializeDefaults()
        {
            try
            {
                var adminUserId = SessionHelper.GetUserId();
                var success = _themeService.InitializeDefaultSettings(adminUserId);

                if (success)
                {
                    // Regenerate CSS file
                    _themeService.SaveCustomCSSToFile();
                    
                    TempData["SuccessMessage"] = "Default settings initialized successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to initialize default settings";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error initializing defaults: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Export Theme Settings
        public ActionResult ExportSettings()
        {
            try
            {
                var jsonData = _themeService.ExportThemeSettings();
                var fileName = $"theme-settings-{DateTime.Now:yyyyMMdd-HHmmss}.json";
                
                return File(System.Text.Encoding.UTF8.GetBytes(jsonData), "application/json", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting theme settings: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Import Theme Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportSettings()
        {
            try
            {
                var file = Request.Files["importFile"];
                
                if (file == null || file.ContentLength == 0)
                {
                    TempData["ErrorMessage"] = "Please select a file to import";
                    return RedirectToAction("Index");
                }

                if (!file.FileName.EndsWith(".json"))
                {
                    TempData["ErrorMessage"] = "Please select a valid JSON file";
                    return RedirectToAction("Index");
                }

                using (var reader = new System.IO.StreamReader(file.InputStream))
                {
                    var jsonData = reader.ReadToEnd();
                    var adminUserId = SessionHelper.GetUserId();
                    
                    var success = _themeService.ImportThemeSettings(jsonData, adminUserId);
                    
                    if (success)
                    {
                        // Regenerate CSS file
                        _themeService.SaveCustomCSSToFile();
                        
                        TempData["SuccessMessage"] = "Theme settings imported successfully";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to import theme settings";
                    }
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error importing theme settings: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Preview Theme
        public ActionResult Preview()
        {
            try
            {
                var config = _themeService.GetThemeConfiguration();
                ViewBag.ThemeConfig = config;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading theme preview: " + ex.Message;
                return View();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _themeService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Helper for accessing theme settings in views
    public static class ThemeHelper
    {
        private static ThemeCustomizerService _themeService;

        private static ThemeCustomizerService ThemeService
        {
            get
            {
                if (_themeService == null)
                {
                    _themeService = new ThemeCustomizerService();
                }
                return _themeService;
            }
        }

        public static string GetSetting(string key, string defaultValue = "")
        {
            try
            {
                return ThemeService.GetSettingValue(key, defaultValue);
            }
            catch
            {
                return defaultValue;
            }
        }

        public static bool GetBooleanSetting(string key, bool defaultValue = false)
        {
            try
            {
                var value = ThemeService.GetSettingValue(key, defaultValue.ToString());
                return value.ToLower() == "true";
            }
            catch
            {
                return defaultValue;
            }
        }

        public static int GetIntegerSetting(string key, int defaultValue = 0)
        {
            try
            {
                var value = ThemeService.GetSettingValue(key, defaultValue.ToString());
                return int.TryParse(value, out int result) ? result : defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }
    }
}

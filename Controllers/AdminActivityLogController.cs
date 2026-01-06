using System;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    [AdminAuthorize]
    public class AdminActivityLogController : BaseController
    {
        private readonly AdminActivityLogService _activityLogService;

        public AdminActivityLogController()
        {
            _activityLogService = new AdminActivityLogService(_unitOfWork);
        }

        // GET: Activity Logs Dashboard
        public ActionResult Index(int page = 1, int? adminUserId = null, string action = null, 
            string entityType = null, DateTime? fromDate = null, DateTime? toDate = null, bool? success = null)
        {
            try
            {
                var logs = _activityLogService.GetActivityLogs(page, 50, adminUserId, action, 
                    entityType, fromDate, toDate, success);

                // Get admin users for filter dropdown
                var adminUsers = _unitOfWork.UserRepository
                    .Find(u => u.Role == "Admin" && u.IsActive)
                    .Select(u => new { u.UserId, Name = u.FirstName + " " + u.LastName })
                    .ToList();

                // Get entity types for filter dropdown
                var entityTypes = _unitOfWork.AdminActivityLogRepository
                    .GetAll()
                    .Where(log => !string.IsNullOrEmpty(log.EntityType))
                    .Select(log => log.EntityType)
                    .Distinct()
                    .OrderBy(et => et)
                    .ToList();

                ViewBag.AdminUsers = adminUsers;
                ViewBag.EntityTypes = entityTypes;
                ViewBag.CurrentPage = page;
                ViewBag.HasMorePages = logs.Count == 50;
                ViewBag.Filters = new
                {
                    AdminUserId = adminUserId,
                    Action = action,
                    EntityType = entityType,
                    FromDate = fromDate,
                    ToDate = toDate,
                    Success = success
                };

                return View(logs);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading activity logs: " + ex.Message;
                return View();
            }
        }

        // GET: Activity Summary Dashboard
        public ActionResult Summary(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var summary = _activityLogService.GetActivitySummary(fromDate, toDate);
                ViewBag.Summary = summary;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading activity summary: " + ex.Message;
                return View();
            }
        }

        // GET: Failed Activities
        public ActionResult Failed(int page = 1)
        {
            try
            {
                var failedLogs = _activityLogService.GetFailedActivities(page, 20);
                ViewBag.CurrentPage = page;
                ViewBag.HasMorePages = failedLogs.Count == 20;
                return View(failedLogs);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading failed activities: " + ex.Message;
                return View();
            }
        }

        // GET: Search Activities
        public ActionResult Search(string searchTerm, int page = 1)
        {
            try
            {
                if (string.IsNullOrEmpty(searchTerm))
                {
                    return RedirectToAction("Index");
                }

                var searchResults = _activityLogService.SearchActivities(searchTerm, page, 20);
                ViewBag.SearchTerm = searchTerm;
                ViewBag.CurrentPage = page;
                ViewBag.HasMorePages = searchResults.Count == 20;
                return View(searchResults);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error searching activities: " + ex.Message;
                return View();
            }
        }

        // GET: Admin Specific Activities
        public ActionResult AdminActivities(int adminUserId, int page = 1)
        {
            try
            {
                var adminUser = _unitOfWork.UserRepository.GetById(adminUserId);
                if (adminUser == null)
                {
                    return HttpNotFound("Admin user not found");
                }

                var activities = _activityLogService.GetAdminActivities(adminUserId, page, 20);
                ViewBag.AdminUser = adminUser;
                ViewBag.CurrentPage = page;
                ViewBag.HasMorePages = activities.Count == 20;
                return View(activities);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading admin activities: " + ex.Message;
                return View();
            }
        }

        // AJAX: Get Recent Activities
        [HttpGet]
        public JsonResult GetRecentActivities(int count = 10)
        {
            try
            {
                var recentActivities = _activityLogService.GetRecentActivities(count);
                
                var activityData = recentActivities.Select(log => new
                {
                    logId = log.LogId,
                    adminName = log.AdminUser.FirstName + " " + log.AdminUser.LastName,
                    action = log.Action,
                    entityType = log.EntityType,
                    entityId = log.EntityId,
                    timestamp = log.Timestamp.ToString("dd MMM yyyy, hh:mm tt"),
                    success = log.Success,
                    ipAddress = log.IPAddress,
                    timeAgo = GetTimeAgo(log.Timestamp)
                }).ToList();

                return Json(new { success = true, activities = activityData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Get Activity Summary
        [HttpGet]
        public JsonResult GetActivitySummary(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var summary = _activityLogService.GetActivitySummary(fromDate, toDate);
                return Json(new { success = true, summary = summary }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Clean Old Logs
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CleanOldLogs(int daysToKeep = 90)
        {
            try
            {
                var currentAdminId = SessionHelper.GetUserId();

                // Log this maintenance activity
                _activityLogService.LogActivity(currentAdminId ?? 0, "Clean Old Activity Logs",
                    "AdminActivityLog", null, null, new { DaysToKeep = daysToKeep });

                var success = _activityLogService.CleanOldLogs(daysToKeep);
                
                if (success)
                {
                    TempData["SuccessMessage"] = $"Successfully cleaned activity logs older than {daysToKeep} days";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to clean old logs";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error cleaning old logs: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Log Details (Modal/Popup)
        public ActionResult Details(int logId)
        {
            try
            {
                var log = _unitOfWork.AdminActivityLogRepository
                    .FirstOrDefault(l => l.LogId == logId);

                if (log == null)
                {
                    return HttpNotFound("Activity log not found");
                }

                return PartialView("_LogDetails", log);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading log details: " + ex.Message;
                return PartialView("_LogDetails");
            }
        }

        // Helper method to get time ago string
        private string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;
            
            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            else if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} minutes ago";
            else if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} hours ago";
            else if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} days ago";
            else
                return dateTime.ToString("dd MMM yyyy");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _activityLogService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Extension to existing AdminController for logging activities
    public partial class AdminController
    {
        private AdminActivityLogService _activityLogService;

        private AdminActivityLogService ActivityLogService
        {
            get
            {
                if (_activityLogService == null)
                {
                    _activityLogService = new AdminActivityLogService(_unitOfWork);
                }
                return _activityLogService;
            }
        }

        // Helper method to log admin activities
        protected void LogAdminActivity(string action, string entityType = null, int? entityId = null, 
            object oldValues = null, object newValues = null, bool success = true, string errorMessage = null)
        {
            try
            {
                var adminUserId = SessionHelper.GetUserId();
                if (adminUserId.HasValue && adminUserId.Value > 0)
                {
                    ActivityLogService.LogActivity(adminUserId.Value, action, entityType, entityId,
                        oldValues, newValues, success, errorMessage);
                }
            }
            catch (Exception ex)
            {
                // Don't let logging failures break the main operation
                System.Diagnostics.Debug.WriteLine($"Error logging admin activity: {ex.Message}");
            }
        }

        // Override Dispose to clean up activity log service
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _activityLogService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

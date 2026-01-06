using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    [CustomerAuthorize]
    public class NotificationController : BaseController
    {
        private readonly NotificationService _notificationService;

        public NotificationController()
        {
            _notificationService = new NotificationService(_unitOfWork);
        }

        // GET: Notifications Dashboard
        public ActionResult Index(int page = 1, bool unreadOnly = false)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var notifications = _notificationService.GetUserNotifications(userId.Value, page, 20, unreadOnly);
                var unreadCount = _notificationService.GetUnreadCount(userId.Value);

                ViewBag.UnreadCount = unreadCount;
                ViewBag.CurrentPage = page;
                ViewBag.UnreadOnly = unreadOnly;
                ViewBag.HasMorePages = notifications.Count == 20;

                return View(notifications);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading notifications: " + ex.Message;
                return View();
            }
        }

        // AJAX: Get unread notifications count
        [HttpGet]
        public JsonResult GetUnreadCount()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (userId == 0)
                {
                    return Json(new { success = false, count = 0 }, JsonRequestBehavior.AllowGet);
                }

                var count = _notificationService.GetUnreadCount(userId.Value);
                return Json(new { success = true, count = count }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Get recent notifications
        [HttpGet]
        public JsonResult GetRecentNotifications(int count = 5)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, notifications = new object[0] }, JsonRequestBehavior.AllowGet);
                }

                var notifications = _notificationService.GetUserNotifications(userId.Value, 1, count);
                
                var notificationData = notifications.Select(n => new
                {
                    notificationId = n.NotificationId,
                    title = n.Title,
                    message = n.Message,
                    notificationType = n.NotificationType,
                    priority = n.Priority,
                    isRead = n.IsRead,
                    createdDate = n.CreatedDate.ToString("dd MMM yyyy, hh:mm tt"),
                    timeAgo = GetTimeAgo(n.CreatedDate)
                }).ToList();

                return Json(new { success = true, notifications = notificationData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Mark notification as read
        [HttpPost]
        public JsonResult MarkAsRead(int notificationId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var success = _notificationService.MarkAsRead(notificationId, userId.Value);
                
                if (success)
                {
                    var newUnreadCount = _notificationService.GetUnreadCount(userId.Value);
                    return Json(new { 
                        success = true, 
                        message = "Notification marked as read",
                        unreadCount = newUnreadCount
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Notification not found" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Mark all notifications as read
        [HttpPost]
        public JsonResult MarkAllAsRead()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var success = _notificationService.MarkAllAsRead(userId.Value);
                
                if (success)
                {
                    return Json(new { 
                        success = true, 
                        message = "All notifications marked as read",
                        unreadCount = 0
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to mark notifications as read" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Delete notification
        [HttpPost]
        public JsonResult DeleteNotification(int notificationId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var success = _notificationService.DeleteNotification(notificationId, userId.Value);
                
                if (success)
                {
                    var newUnreadCount = _notificationService.GetUnreadCount(userId.Value);
                    return Json(new { 
                        success = true, 
                        message = "Notification deleted",
                        unreadCount = newUnreadCount
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Notification not found" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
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
                _notificationService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Admin Notification Management
    public partial class AdminController
    {
        // GET: Admin Notifications Dashboard
        [AdminAuthorize]
        public ActionResult Notifications()
        {
            try
            {
                var notificationService = new NotificationService(_unitOfWork);
                var analytics = notificationService.GetNotificationAnalytics();
                ViewBag.Analytics = analytics;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading notification analytics: " + ex.Message;
                return View();
            }
        }

        // GET: Send Promotional Notification
        [AdminAuthorize]
        public ActionResult SendPromotion()
        {
            return View();
        }

        // POST: Send Promotional Notification
        [AdminAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendPromotion(string title, string message, string targetAudience = "all")
        {
            try
            {
                var notificationService = new NotificationService(_unitOfWork);
                
                List<int> targetUserIds = null;
                if (targetAudience != "all")
                {
                    // You can implement different targeting logic here
                    // For example: recent customers, high-value customers, etc.
                }

                var success = notificationService.SendPromotionalNotification(title, message, targetUserIds);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Promotional notification sent successfully!";
                    return RedirectToAction("Notifications");
                }
                else
                {
                    ViewBag.ErrorMessage = "Failed to send promotional notification";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error sending notification: " + ex.Message;
                return View();
            }
        }

        // AJAX: Get Notification Analytics
        [AdminAuthorize]
        [HttpGet]
        public JsonResult GetNotificationAnalytics()
        {
            try
            {
                var notificationService = new NotificationService(_unitOfWork);
                var analytics = notificationService.GetNotificationAnalytics();
                return Json(new { success = true, analytics = analytics }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}

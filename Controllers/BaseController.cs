using System;
using System.Web.Mvc;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.BLL;

namespace NammaVeeduRGCET.Controllers
{
    public class BaseController : Controller
    {
        protected IUnitOfWork _unitOfWork;

        public BaseController()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Set ViewBag properties for layout
            ViewBag.IsUserLoggedIn = SessionHelper.IsUserLoggedIn();
            ViewBag.UserName = SessionHelper.GetUserName();
            ViewBag.UserFullName = SessionHelper.GetUserFullName();
            ViewBag.UserRole = SessionHelper.GetUserRole();
            ViewBag.IsAdmin = SessionHelper.IsAdmin();
            ViewBag.IsCustomer = SessionHelper.IsCustomer();
            ViewBag.CartCount = SessionHelper.GetCartCount();

            // Enhanced topbar data
            if (SessionHelper.IsUserLoggedIn() && SessionHelper.IsCustomer())
            {
                var userId = SessionHelper.GetUserId();
                if (userId.HasValue)
                {
                    try
                    {
                        // Get wallet balance for topbar display
                        var walletService = new WalletService(_unitOfWork);
                        ViewBag.WalletBalance = walletService.GetWalletBalance(userId.Value);

                        // Get unread notifications count
                        var notificationService = new NotificationService(_unitOfWork);
                        ViewBag.UnreadNotifications = notificationService.GetUnreadCount(userId.Value);
                    }
                    catch (System.Data.Entity.Core.EntityCommandExecutionException ex)
                    {
                        // Handle database errors gracefully
                        System.Diagnostics.Debug.WriteLine($"BaseController: Database error loading wallet/notifications: {ex.Message}");
                        ViewBag.WalletBalance = 0;
                        ViewBag.UnreadNotifications = 0;
                    }
                    catch (Exception ex)
                    {
                        // Fallback values if services fail
                        System.Diagnostics.Debug.WriteLine($"BaseController: Error loading wallet/notifications: {ex.Message}");
                        ViewBag.WalletBalance = 0;
                        ViewBag.UnreadNotifications = 0;
                    }
                }
            }
            else
            {
                ViewBag.WalletBalance = 0;
                ViewBag.UnreadNotifications = 0;
            }

            base.OnActionExecuting(filterContext);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _unitOfWork?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

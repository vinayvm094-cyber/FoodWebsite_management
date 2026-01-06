using System;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    public class CouponController : BaseController
    {
        private readonly CouponService _couponService;

        public CouponController()
        {
            _couponService = new CouponService(_unitOfWork);
        }

        // AJAX: Validate coupon code
        [HttpPost]
        public JsonResult ValidateCoupon(string couponCode, decimal orderAmount)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login to apply coupons" });
                }

                if (string.IsNullOrEmpty(couponCode))
                {
                    return Json(new { success = false, message = "Please enter a coupon code" });
                }

                var result = _couponService.ValidateAndApplyCoupon(couponCode, userId.Value, orderAmount);
                
                return Json(new
                {
                    success = result.IsValid,
                    message = result.Message,
                    couponData = result.IsValid ? new
                    {
                        couponId = result.CouponId,
                        couponCode = result.CouponCode,
                        couponName = result.CouponName,
                        discountAmount = result.DiscountAmount,
                        finalAmount = result.FinalAmount
                    } : null
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error validating coupon: " + ex.Message });
            }
        }

        // AJAX: Get available coupons for user
        [HttpGet]
        public JsonResult GetAvailableCoupons(decimal? orderAmount = null)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" }, JsonRequestBehavior.AllowGet);
                }

                var coupons = _couponService.GetAvailableCoupons(userId.Value, orderAmount);
                
                var couponData = coupons.Select(c => new
                {
                    couponId = c.CouponId,
                    couponCode = c.CouponCode,
                    couponName = c.CouponName,
                    description = c.Description,
                    discountType = c.DiscountType,
                    discountValue = c.DiscountValue,
                    maximumDiscount = c.MaximumDiscount,
                    minimumOrderAmount = c.MinimumOrderAmount,
                    validUntil = c.ValidUntil.ToString("dd MMM yyyy"),
                    usageLeft = c.UsageLimit.HasValue ? (c.UsageLimit.Value - c.UsageCount) : (int?)null
                }).ToList();

                return Json(new { success = true, coupons = couponData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Customer: View available coupons
        [CustomerAuthorize]
        public ActionResult Index()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                var coupons = _couponService.GetAvailableCoupons(userId ?? 0);
                return View(coupons);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading coupons: " + ex.Message;
                return View();
            }
        }

        // Customer: Coupon usage history
        [CustomerAuthorize]
        public ActionResult History(int page = 1)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                var history = _couponService.GetUserCouponHistory(userId ?? 0, page, 20);
                
                ViewBag.CurrentPage = page;
                ViewBag.HasMorePages = history.Count == 20;
                
                return View(history);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading coupon history: " + ex.Message;
                return View();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _couponService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Admin Coupon Management
    public partial class AdminController
    {
        // GET: Admin Coupon Management
        [AdminAuthorize]
        public ActionResult ManageCoupons()
        {
            try
            {
                var couponService = new CouponService(_unitOfWork);
                var coupons = couponService.GetAllCoupons();
                return View(coupons);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading coupons: " + ex.Message;
                return View();
            }
        }

        // GET: Create Coupon
        [AdminAuthorize]
        public ActionResult CreateCoupon()
        {
            return View();
        }

        // POST: Create Coupon
        [AdminAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCoupon(string couponCode, string couponName, string description,
            string discountType, decimal discountValue, decimal? maximumDiscount,
            decimal minimumOrderAmount, int? usageLimit, int? userLimit,
            DateTime validFrom, DateTime validUntil)
        {
            try
            {
                var adminUserId = SessionHelper.GetUserId();
                var couponService = new CouponService(_unitOfWork);
                
                var success = couponService.CreateCoupon(couponCode, couponName, description,
                    discountType, discountValue, maximumDiscount, minimumOrderAmount,
                    usageLimit, userLimit, validFrom, validUntil, adminUserId ?? 0);

                if (success)
                {
                    TempData["SuccessMessage"] = "Coupon created successfully!";
                    return RedirectToAction("ManageCoupons");
                }
                else
                {
                    ViewBag.ErrorMessage = "Failed to create coupon";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error creating coupon: " + ex.Message;
                return View();
            }
        }

        // AJAX: Update Coupon Status
        [AdminAuthorize]
        [HttpPost]
        public JsonResult UpdateCouponStatus(int couponId, bool isActive)
        {
            try
            {
                var couponService = new CouponService(_unitOfWork);
                var success = couponService.UpdateCouponStatus(couponId, isActive);

                if (success)
                {
                    return Json(new { success = true, message = "Coupon status updated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update coupon status" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Get Coupon Analytics
        [AdminAuthorize]
        [HttpGet]
        public JsonResult GetCouponAnalytics()
        {
            try
            {
                var couponService = new CouponService(_unitOfWork);
                var analytics = couponService.GetCouponAnalytics();
                return Json(new { success = true, analytics = analytics }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Generate Coupon Code
        [AdminAuthorize]
        [HttpGet]
        public JsonResult GenerateCouponCode()
        {
            try
            {
                var random = new Random();
                var code = "";

                // Generate random coupon code
                var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                for (int i = 0; i < 8; i++)
                {
                    code += chars[random.Next(chars.Length)];
                }

                // Add prefix for better branding
                code = "NV" + code;

                return Json(new { success = true, couponCode = code }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Test Coupon Database
        [AdminAuthorize]
        [HttpGet]
        public JsonResult TestCouponDatabase()
        {
            try
            {
                var couponService = new CouponService(_unitOfWork);
                var success = couponService.TestCouponDatabase();

                if (success)
                {
                    return Json(new { success = true, message = "Coupon database is working correctly" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "Coupon database test failed" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Recreate Database (for fixing schema issues)
        [AdminAuthorize]
        [HttpPost]
        public JsonResult RecreateDatabase()
        {
            try
            {
                var couponService = new CouponService(_unitOfWork);
                var success = couponService.RecreateDatabase();

                if (success)
                {
                    return Json(new { success = true, message = "Database recreated successfully with correct schema" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to recreate database" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}

using System;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    [CustomerAuthorize]
    public class ReferralController : BaseController
    {
        private readonly ReferralService _referralService;

        public ReferralController()
        {
            _referralService = new ReferralService(_unitOfWork);
        }

        // GET: Referral Dashboard
        public ActionResult Index()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var referralStats = _referralService.GetUserReferralStats(userId.Value);
                var activeProgram = _referralService.GetActiveReferralProgram();

                ViewBag.ReferralStats = referralStats;
                ViewBag.ActiveProgram = activeProgram;

                return View();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException ex)
            {
                System.Diagnostics.Debug.WriteLine($"ReferralController: Database error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"ReferralController: Inner exception: {ex.InnerException.Message}");
                }

                ViewBag.ErrorMessage = "Referral system is currently unavailable. Please try again later or contact support.";
                ViewBag.TechnicalError = ex.InnerException?.Message ?? ex.Message;
                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ReferralController: General error: {ex.Message}");
                ViewBag.ErrorMessage = "Error loading referral information: " + ex.Message;
                return View();
            }
        }

        // GET: Referral Leaderboard
        public ActionResult Leaderboard()
        {
            try
            {
                var leaderboard = _referralService.GetReferralLeaderboard(20);
                var userId = SessionHelper.GetUserId();

                // Find current user's position
                var userPosition = leaderboard.FindIndex(x => x.UserId == (userId ?? 0)) + 1;
                ViewBag.UserPosition = userPosition > 0 ? (int?)userPosition : null;

                return View(leaderboard);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading leaderboard: " + ex.Message;
                return View();
            }
        }

        // AJAX: Get Referral Code
        [HttpGet]
        public JsonResult GetReferralCode()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" }, JsonRequestBehavior.AllowGet);
                }

                var referralCode = _referralService.GenerateReferralCode(userId.Value);
                var shareUrl = Url.Action("Register", "Account", new { referralCode = referralCode }, Request.Url.Scheme);

                return Json(new
                {
                    success = true,
                    referralCode = referralCode,
                    shareUrl = shareUrl,
                    shareText = $"Join Namma Veedu RGCET using my referral code {referralCode} and get amazing rewards! {shareUrl}"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Get Referral Stats
        [HttpGet]
        public JsonResult GetReferralStats()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" }, JsonRequestBehavior.AllowGet);
                }

                var stats = _referralService.GetUserReferralStats(userId.Value);
                return Json(new { success = true, stats = stats }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Process referral during registration (called from AccountController)
        public static bool ProcessRegistrationReferral(int newUserId, string referralCode, UnitOfWork unitOfWork)
        {
            try
            {
                if (string.IsNullOrEmpty(referralCode)) return false;

                var referralService = new ReferralService(unitOfWork);
                return referralService.ProcessReferral(newUserId, referralCode);
            }
            catch
            {
                return false;
            }
        }

        // Process referral rewards after first order (called from OrderService)
        public static bool ProcessFirstOrderReferral(int userId, int orderId, UnitOfWork unitOfWork)
        {
            try
            {
                var referralService = new ReferralService(unitOfWork);
                return referralService.ProcessReferralRewards(userId, orderId);
            }
            catch
            {
                return false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _referralService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Admin Referral Management
    public partial class AdminController
    {
        // GET: Admin Referral Programs
        [AdminAuthorize]
        public ActionResult ReferralPrograms()
        {
            try
            {
                var programs = _unitOfWork.ReferralProgramRepository
                    .GetAll()
                    .OrderByDescending(rp => rp.CreatedDate)
                    .ToList();

                return View(programs);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading referral programs: " + ex.Message;
                return View();
            }
        }

        // GET: Create Referral Program
        [AdminAuthorize]
        public ActionResult CreateReferralProgram()
        {
            return View();
        }

        // POST: Create Referral Program
        [AdminAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateReferralProgram(string programName, decimal referrerReward, 
            decimal refereeReward, string rewardType, decimal minimumOrderAmount, 
            int? maximumReferrals, DateTime? validUntil)
        {
            try
            {
                var referralService = new ReferralService(_unitOfWork);
                var success = referralService.CreateReferralProgram(programName, referrerReward, 
                    refereeReward, rewardType, minimumOrderAmount, maximumReferrals, validUntil);

                if (success)
                {
                    TempData["SuccessMessage"] = "Referral program created successfully!";
                    return RedirectToAction("ReferralPrograms");
                }
                else
                {
                    ViewBag.ErrorMessage = "Failed to create referral program";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error creating referral program: " + ex.Message;
                return View();
            }
        }

        // AJAX: Get Referral Analytics
        [AdminAuthorize]
        [HttpGet]
        public JsonResult GetReferralAnalytics()
        {
            try
            {
                var totalReferrals = _unitOfWork.UserReferralRepository.Count();
                var completedReferrals = _unitOfWork.UserReferralRepository
                    .Count(ur => ur.Status == "Completed");
                var pendingReferrals = _unitOfWork.UserReferralRepository
                    .Count(ur => ur.Status == "Pending");

                var totalRewardsGiven = _unitOfWork.UserReferralRepository
                    .Find(ur => ur.Status == "Completed")
                    .Sum(ur => (ur.ReferrerRewardGiven ? ur.Program.ReferrerReward : 0) +
                              (ur.RefereeRewardGiven ? ur.Program.RefereeReward : 0));

                var monthlyReferrals = _unitOfWork.UserReferralRepository
                    .Count(ur => ur.CreatedDate >= DateTime.Now.AddDays(-30));

                return Json(new
                {
                    success = true,
                    analytics = new
                    {
                        TotalReferrals = totalReferrals,
                        CompletedReferrals = completedReferrals,
                        PendingReferrals = pendingReferrals,
                        TotalRewardsGiven = totalRewardsGiven,
                        MonthlyReferrals = monthlyReferrals,
                        ConversionRate = totalReferrals > 0 ? (completedReferrals * 100.0 / totalReferrals) : 0
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}

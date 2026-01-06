using System;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    [CustomerAuthorize]
    public class WalletController : BaseController
    {
        private readonly WalletService _walletService;

        public WalletController()
        {
            _walletService = new WalletService(_unitOfWork);
        }

        // GET: Wallet Dashboard
        public ActionResult Index()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var walletSummary = _walletService.GetWalletSummary(userId.Value);
                ViewBag.WalletSummary = walletSummary;

                return View();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException ex)
            {
                System.Diagnostics.Debug.WriteLine($"WalletController: Database error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"WalletController: Inner exception: {ex.InnerException.Message}");
                }

                ViewBag.ErrorMessage = "Wallet system is currently unavailable. Please try again later or contact support.";
                ViewBag.TechnicalError = ex.InnerException?.Message ?? ex.Message;
                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WalletController: General error: {ex.Message}");
                ViewBag.ErrorMessage = "Error loading wallet information: " + ex.Message;
                return View();
            }
        }

        // GET: Add Money to Wallet
        public ActionResult AddMoney()
        {
            var userId = SessionHelper.GetUserId();
            if (!userId.HasValue || userId.Value == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.CurrentBalance = _walletService.GetWalletBalance(userId.Value);
            return View();
        }

        // POST: Process Add Money
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddMoney(decimal amount, string paymentMethod)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login to continue" });
                }

                if (amount <= 0 || amount > 10000)
                {
                    return Json(new { success = false, message = "Please enter amount between ₹1 and ₹10,000" });
                }

                // In a real implementation, you would integrate with payment gateway here
                // For now, we'll simulate a successful payment
                var paymentReference = "PAY_" + DateTime.Now.Ticks;
                
                var success = _walletService.ProcessTopUp(userId.Value, amount, paymentMethod, paymentReference);
                
                if (success)
                {
                    return Json(new { 
                        success = true, 
                        message = $"₹{amount} added to your wallet successfully!",
                        newBalance = _walletService.GetWalletBalance(userId.Value)
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to add money to wallet" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // GET: Wallet Transactions
        public ActionResult Transactions(int page = 1)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var transactions = _walletService.GetWalletTransactions(userId.Value, page, 20);
                ViewBag.CurrentPage = page;
                ViewBag.HasMorePages = transactions.Count == 20;
                ViewBag.CurrentBalance = _walletService.GetWalletBalance(userId.Value);

                return View(transactions);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading transactions: " + ex.Message;
                return View();
            }
        }

        // AJAX: Get Wallet Balance
        [HttpGet]
        public JsonResult GetBalance()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" }, JsonRequestBehavior.AllowGet);
                }

                var balance = _walletService.GetWalletBalance(userId.Value);
                return Json(new { success = true, balance = balance }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Check if can pay from wallet
        [HttpPost]
        public JsonResult CanPayFromWallet(decimal amount)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var canPay = _walletService.CanPayFromWallet(userId.Value, amount);
                var currentBalance = _walletService.GetWalletBalance(userId.Value);

                return Json(new { 
                    success = true, 
                    canPay = canPay, 
                    currentBalance = currentBalance,
                    shortfall = canPay ? 0 : (amount - currentBalance)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Process Wallet Payment (called from checkout)
        [HttpPost]
        public JsonResult ProcessWalletPayment(int orderId, decimal amount)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var success = _walletService.DeductMoney(userId.Value, amount,
                    $"Payment for Order #{orderId}", "Order", orderId);

                if (success)
                {
                    return Json(new {
                        success = true,
                        message = "Payment successful",
                        newBalance = _walletService.GetWalletBalance(userId.Value)
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Payment failed" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _walletService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

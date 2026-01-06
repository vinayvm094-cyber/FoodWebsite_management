using System;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    public class OrderTrackingController : BaseController
    {
        private readonly OrderTrackingService _trackingService;

        public OrderTrackingController()
        {
            _trackingService = new OrderTrackingService(_unitOfWork);
        }

        // GET: Track Order (Public - can be accessed with order ID and phone)
        public ActionResult Track(int? orderId, string phone)
        {
            try
            {
                if (!orderId.HasValue)
                {
                    ViewBag.ErrorMessage = "Please provide a valid order ID";
                    return View();
                }

                // If user is logged in, verify order belongs to them
                var userId = SessionHelper.GetUserId();
                if (userId.HasValue && userId.Value > 0)
                {
                    var trackingData = _trackingService.GetCustomerOrderTracking(orderId.Value, userId.Value);
                    return View(trackingData);
                }

                // For guest users, verify with phone number
                if (string.IsNullOrEmpty(phone))
                {
                    ViewBag.ErrorMessage = "Please provide your phone number to track the order";
                    return View();
                }

                // Get order and verify phone number
                var order = _unitOfWork.OrderRepository
                    .FirstOrDefault(o => o.OrderId == orderId.Value);

                if (order == null || order.User.PhoneNumber != phone)
                {
                    ViewBag.ErrorMessage = "Order not found or phone number doesn't match";
                    return View();
                }

                var guestTrackingData = _trackingService.GetCustomerOrderTracking(orderId.Value, order.UserId);
                return View(guestTrackingData);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error tracking order: " + ex.Message;
                return View();
            }
        }

        // GET: Track Order Form
        public ActionResult TrackOrder()
        {
            return View();
        }

        // POST: Track Order Form Submission
        [HttpPost]
        public ActionResult TrackOrder(int orderId, string phone)
        {
            return RedirectToAction("Track", new { orderId = orderId, phone = phone });
        }

        // AJAX: Get Live Order Status
        [HttpGet]
        public JsonResult GetOrderStatus(int orderId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login to track orders" }, JsonRequestBehavior.AllowGet);
                }

                // Verify order belongs to user
                var order = _unitOfWork.OrderRepository
                    .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId.Value);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found" }, JsonRequestBehavior.AllowGet);
                }

                var currentStatus = _trackingService.GetCurrentOrderStatus(orderId);
                
                return Json(new
                {
                    success = true,
                    status = currentStatus?.Status,
                    description = currentStatus?.StatusDescription,
                    location = currentStatus?.Location,
                    estimatedTime = currentStatus?.EstimatedTime?.ToString("hh:mm tt"),
                    lastUpdated = currentStatus?.UpdatedDate.ToString("dd MMM yyyy, hh:mm tt"),
                    progressPercentage = CalculateProgressPercentage(currentStatus?.Status)
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Get Order Tracking History
        [HttpGet]
        public JsonResult GetTrackingHistory(int orderId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" }, JsonRequestBehavior.AllowGet);
                }

                // Verify order belongs to user
                var order = _unitOfWork.OrderRepository
                    .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId.Value);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found" }, JsonRequestBehavior.AllowGet);
                }

                var history = _trackingService.GetOrderTrackingHistory(orderId);
                
                var trackingData = history.Select(h => new
                {
                    status = h.Status,
                    description = h.StatusDescription,
                    location = h.Location,
                    estimatedTime = h.EstimatedTime?.ToString("hh:mm tt"),
                    updatedDate = h.UpdatedDate.ToString("dd MMM yyyy, hh:mm tt"),
                    notes = h.Notes,
                    isCurrent = h.IsCurrentStatus
                }).ToList();

                return Json(new { success = true, tracking = trackingData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Admin: Update Order Status
        [AdminAuthorize]
        [HttpPost]
        public JsonResult UpdateOrderStatus(int orderId, string status, string notes = null)
        {
            try
            {
                var adminUserId = SessionHelper.GetUserId();
                var success = _trackingService.UpdateOrderStatus(orderId, status, adminUserId ?? 0, notes);

                if (success)
                {
                    return Json(new { success = true, message = "Order status updated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update order status" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Admin: Get Orders by Status
        [AdminAuthorize]
        public JsonResult GetOrdersByStatus(string status)
        {
            try
            {
                var orders = _trackingService.GetOrdersByStatus(status);
                
                var orderData = orders.Select(o => new
                {
                    orderId = o.OrderId,
                    customerName = o.User.FirstName + " " + o.User.LastName,
                    customerPhone = o.User.PhoneNumber,
                    orderDate = o.OrderDate.ToString("dd MMM yyyy, hh:mm tt"),
                    totalAmount = o.TotalAmount,
                    itemCount = o.OrderItems.Count,
                    deliveryAddress = o.DeliveryAddress
                }).ToList();

                return Json(new { success = true, orders = orderData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Admin: Get Orders Requiring Update
        [AdminAuthorize]
        public JsonResult GetOrdersRequiringUpdate()
        {
            try
            {
                var orders = _trackingService.GetOrdersRequiringUpdate();
                return Json(new { success = true, orders = orders }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Helper method to calculate progress percentage
        private int CalculateProgressPercentage(string status)
        {
            var progressMap = new System.Collections.Generic.Dictionary<string, int>
            {
                { "Placed", 10 },
                { "Confirmed", 25 },
                { "Preparing", 50 },
                { "Ready", 75 },
                { "OutForDelivery", 90 },
                { "Delivered", 100 },
                { "Cancelled", 0 }
            };

            return progressMap.ContainsKey(status) ? progressMap[status] : 0;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _trackingService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

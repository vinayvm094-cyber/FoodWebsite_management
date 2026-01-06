using System;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    [CustomerAuthorize]
    public class ReviewController : BaseController
    {
        private readonly FoodService _foodService;
        private readonly OrderService _orderService;

        public ReviewController()
        {
            _foodService = new FoodService(_unitOfWork);
            _orderService = new OrderService(_unitOfWork);
        }

        // GET: Review/Index
        public ActionResult Index()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue)
                {
                    return RedirectToAction("Login", "Account");
                }

                var userReviews = _unitOfWork.ReviewRepository
                    .Find(r => r.UserId == userId.Value)
                    .OrderByDescending(r => r.CreatedDate)
                    .ToList();

                return View(userReviews);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading reviews: " + ex.Message;
                return View();
            }
        }

        // GET: Review/Create/5
        public ActionResult Create(int foodItemId, int orderId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Check if user has already reviewed this item
                var existingReview = _unitOfWork.ReviewRepository
                    .FirstOrDefault(r => r.FoodItemId == foodItemId && r.UserId == userId.Value && r.OrderId == orderId);

                if (existingReview != null)
                {
                    TempData["ErrorMessage"] = "You have already reviewed this item.";
                    return RedirectToAction("MyOrders", "Customer");
                }

                var foodItem = _foodService.GetFoodItemById(foodItemId);
                var order = _orderService.GetOrderById(orderId);

                if (foodItem == null || order == null)
                {
                    TempData["ErrorMessage"] = "Invalid food item or order.";
                    return RedirectToAction("MyOrders", "Customer");
                }

                ViewBag.FoodItem = foodItem;
                ViewBag.Order = order;

                var review = new Review
                {
                    FoodItemId = foodItemId,
                    OrderId = orderId,
                    UserId = userId.Value
                };

                return View(review);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return RedirectToAction("MyOrders", "Customer");
            }
        }

        // POST: Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Review review)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue)
                {
                    return RedirectToAction("Login", "Account");
                }

                if (ModelState.IsValid)
                {
                    review.UserId = userId.Value;
                    review.CreatedDate = DateTime.Now;
                    review.IsVerifiedPurchase = true;
                    review.IsApproved = true;

                    _unitOfWork.ReviewRepository.Insert(review);
                    _unitOfWork.Save();

                    TempData["SuccessMessage"] = "Review submitted successfully!";
                    return RedirectToAction("MyOrders", "Customer");
                }

                // Reload data for view
                var foodItem = _foodService.GetFoodItemById(review.FoodItemId);
                var order = _orderService.GetOrderById(review.OrderId);
                ViewBag.FoodItem = foodItem;
                ViewBag.Order = order;

                return View(review);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error submitting review: " + ex.Message;
                return RedirectToAction("MyOrders", "Customer");
            }
        }

        // GET: Review/FoodItemReviews/5
        public ActionResult FoodItemReviews(int id)
        {
            try
            {
                var foodItem = _foodService.GetFoodItemById(id);
                if (foodItem == null)
                {
                    return HttpNotFound();
                }

                var reviews = _unitOfWork.ReviewRepository
                    .Find(r => r.FoodItemId == id && r.IsApproved)
                    .OrderByDescending(r => r.CreatedDate)
                    .ToList();

                ViewBag.FoodItem = foodItem;
                ViewBag.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
                ViewBag.TotalReviews = reviews.Count;

                return View(reviews);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading reviews: " + ex.Message;
                return View();
            }
        }

        // POST: Review/MarkHelpful
        [HttpPost]
        public JsonResult MarkHelpful(int reviewId, bool isHelpful)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                // Check if user already voted
                var existingVote = _unitOfWork.ReviewHelpfulRepository
                    .FirstOrDefault(rh => rh.ReviewId == reviewId && rh.UserId == userId.Value);

                if (existingVote != null)
                {
                    return Json(new { success = false, message = "You have already voted on this review" });
                }

                // Add vote
                var vote = new ReviewHelpful
                {
                    ReviewId = reviewId,
                    UserId = userId.Value,
                    IsHelpful = isHelpful,
                    CreatedDate = DateTime.Now
                };

                _unitOfWork.ReviewHelpfulRepository.Insert(vote);

                // Update review helpful count
                var review = _unitOfWork.ReviewRepository.GetByID(reviewId);
                if (review != null && isHelpful)
                {
                    review.HelpfulVotes++;
                    _unitOfWork.ReviewRepository.Update(review);
                }

                _unitOfWork.Save();

                return Json(new { success = true, message = "Thank you for your feedback!" });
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
                _foodService?.Dispose();
                _orderService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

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
    public class FavoritesController : BaseController
    {
        private readonly FavoritesService _favoritesService;

        public FavoritesController()
        {
            _favoritesService = new FavoritesService(_unitOfWork);
        }

        // GET: Favorites Dashboard
        public ActionResult Index(int page = 1)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var favorites = _favoritesService.GetFavoritesWithStatus(userId.Value);
                var favoritesCount = _favoritesService.GetFavoritesCount(userId.Value);
                var favoritesOnDiscount = _favoritesService.GetFavoritesOnDiscount(userId.Value);

                ViewBag.FavoritesCount = favoritesCount;
                ViewBag.FavoritesOnDiscount = favoritesOnDiscount;
                ViewBag.CurrentPage = page;

                return View(favorites);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading favorites: " + ex.Message;
                return View();
            }
        }

        // AJAX: Add to favorites
        [HttpPost]
        public JsonResult AddToFavorites(int foodItemId, string notes = null)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login to add favorites" });
                }

                var success = _favoritesService.AddToFavorites(userId.Value, foodItemId, notes);

                if (success)
                {
                    var newCount = _favoritesService.GetFavoritesCount(userId.Value);
                    return Json(new { 
                        success = true, 
                        message = "Added to favorites!", 
                        favoritesCount = newCount 
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Item already in favorites" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Remove from favorites
        [HttpPost]
        public JsonResult RemoveFromFavorites(int foodItemId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var success = _favoritesService.RemoveFromFavorites(userId.Value, foodItemId);

                if (success)
                {
                    var newCount = _favoritesService.GetFavoritesCount(userId.Value);
                    return Json(new { 
                        success = true, 
                        message = "Removed from favorites", 
                        favoritesCount = newCount 
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Item not in favorites" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Toggle favorite status
        [HttpPost]
        public JsonResult ToggleFavorite(int foodItemId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var isInFavorites = _favoritesService.IsInFavorites(userId.Value, foodItemId);
                bool success;
                string message;

                if (isInFavorites)
                {
                    success = _favoritesService.RemoveFromFavorites(userId.Value, foodItemId);
                    message = success ? "Removed from favorites" : "Failed to remove from favorites";
                }
                else
                {
                    success = _favoritesService.AddToFavorites(userId.Value, foodItemId);
                    message = success ? "Added to favorites!" : "Failed to add to favorites";
                }

                if (success)
                {
                    var newCount = _favoritesService.GetFavoritesCount(userId.Value);
                    return Json(new { 
                        success = true, 
                        message = message, 
                        isInFavorites = !isInFavorites,
                        favoritesCount = newCount 
                    });
                }
                else
                {
                    return Json(new { success = false, message = message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Check if item is in favorites
        [HttpGet]
        public JsonResult IsInFavorites(int foodItemId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, isInFavorites = false }, JsonRequestBehavior.AllowGet);
                }

                var isInFavorites = _favoritesService.IsInFavorites(userId.Value, foodItemId);
                return Json(new { success = true, isInFavorites = isInFavorites }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // AJAX: Update favorite notes
        [HttpPost]
        public JsonResult UpdateNotes(int foodItemId, string notes)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, message = "Please login" });
                }

                var success = _favoritesService.UpdateFavoriteNotes(userId.Value, foodItemId, notes);
                
                if (success)
                {
                    return Json(new { success = true, message = "Notes updated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Item not in favorites" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Get favorites count
        [HttpGet]
        public JsonResult GetFavoritesCount()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return Json(new { success = false, count = 0 }, JsonRequestBehavior.AllowGet);
                }

                var count = _favoritesService.GetFavoritesCount(userId.Value);
                return Json(new { success = true, count = count }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Favorites by category
        public ActionResult ByCategory(int categoryId)
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var favorites = _favoritesService.GetFavoritesByCategory(userId.Value, categoryId);
                var category = _unitOfWork.CategoryRepository.GetById(categoryId);
                
                ViewBag.Category = category;
                return View(favorites);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading favorites: " + ex.Message;
                return View();
            }
        }

        // GET: Favorites on discount
        public ActionResult OnDiscount()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var favorites = _favoritesService.GetFavoritesOnDiscount(userId.Value);
                return View(favorites);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading discounted favorites: " + ex.Message;
                return View();
            }
        }

        // POST: Clear all favorites
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearAll()
        {
            try
            {
                var userId = SessionHelper.GetUserId();
                if (!userId.HasValue || userId.Value == 0)
                {
                    return RedirectToAction("Login", "Account");
                }

                var success = _favoritesService.ClearAllFavorites(userId.Value);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "All favorites cleared successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to clear favorites";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error clearing favorites: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _favoritesService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Admin Analytics for Favorites
    public partial class AdminController
    {
        // AJAX: Get Favorites Analytics
        [AdminAuthorize]
        [HttpGet]
        public JsonResult GetFavoritesAnalytics()
        {
            try
            {
                var favoritesService = new FavoritesService(_unitOfWork);
                var analytics = favoritesService.GetFavoritesAnalytics();
                return Json(new { success = true, analytics = analytics }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Most Favorited Items
        [AdminAuthorize]
        public ActionResult MostFavoritedItems()
        {
            try
            {
                var favoritesService = new FavoritesService(_unitOfWork);
                var mostFavorited = favoritesService.GetMostFavoritedItems(20);
                return View(mostFavorited);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading most favorited items: " + ex.Message;
                return View();
            }
        }
    }
}

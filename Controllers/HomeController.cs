using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    public class HomeController : BaseController
    {
        private readonly FoodService _foodService;

        public HomeController()
        {
            _foodService = new FoodService(_unitOfWork);
        }

        // GET: Home
        public ActionResult Index()
        {
            try
            {
                // Get featured items for homepage
                var featuredItems = _foodService.GetFeaturedItems(6);
                var categories = _foodService.GetAllCategories().Take(4);

                ViewBag.FeaturedItems = featuredItems;
                ViewBag.Categories = categories;
                ViewBag.DatabaseStatus = "Entity Framework decimal configuration fixed successfully!";
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseStatus = $"Database error: {ex.Message}";
                ViewBag.FeaturedItems = new List<FoodItem>();
                ViewBag.Categories = new List<Category>();
            }

            return View();
        }

        // GET: Home/About
        public ActionResult About()
        {
            ViewBag.Message = "Learn more about our delicious food and excellent service.";
            return View();
        }

        // GET: Home/Contact
        public ActionResult Contact()
        {
            ViewBag.Message = "Get in touch with us for any questions or feedback.";
            return View();
        }

        // POST: Home/Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(string name, string email, string subject, string message)
        {
            if (ModelState.IsValid)
            {
                // In a real application, you would send an email or save to database
                TempData["SuccessMessage"] = "Thank you for your message! We'll get back to you soon.";
                return RedirectToAction("Contact");
            }

            ViewBag.Message = "Get in touch with us for any questions or feedback.";
            return View();
        }

        // GET: Home/Menu
        public ActionResult Menu(int? categoryId, string search)
        {
            var categories = _foodService.GetAllCategories();
            var foodItems = _foodService.GetAllFoodItems();

            if (categoryId.HasValue)
            {
                foodItems = _foodService.GetFoodItemsByCategory(categoryId.Value);
                ViewBag.SelectedCategoryId = categoryId.Value;
            }

            if (!string.IsNullOrEmpty(search))
            {
                foodItems = _foodService.SearchFoodItems(search);
                ViewBag.SearchTerm = search;
            }

            ViewBag.Categories = categories;
            return View(foodItems);
        }

        // GET: Home/FoodDetails/5
        public ActionResult FoodDetails(int id)
        {
            var foodItem = _foodService.GetFoodItemById(id);
            if (foodItem == null)
            {
                return HttpNotFound();
            }

            // Get related items from same category
            var relatedItems = _foodService.GetFoodItemsByCategory(foodItem.CategoryId)
                .Where(f => f.FoodItemId != id)
                .Take(4);

            ViewBag.RelatedItems = relatedItems;
            return View(foodItem);
        }

        // GET: Home/Search
        public ActionResult Search(string q)
        {
            if (string.IsNullOrEmpty(q))
            {
                return RedirectToAction("Menu");
            }

            var searchResults = _foodService.SearchFoodItems(q);
            ViewBag.SearchTerm = q;
            ViewBag.ResultsCount = searchResults.Count();

            return View(searchResults);
        }

        // GET: Home/AccessDenied
        public ActionResult AccessDenied()
        {
            return View();
        }

        // GET: Home/Error
        public ActionResult Error()
        {
            return View();
        }

        // GET: Home/Modules
        public ActionResult Modules()
        {
            return View();
        }

        // GET: Database Status (for debugging)
        public ActionResult DatabaseStatus()
        {
            try
            {
                var status = NammaVeeduRGCET.Helpers.DatabaseHelper.GetDatabaseStatus();
                ViewBag.DatabaseStatus = status;

                // Test wallet functionality
                if (SessionHelper.IsUserLoggedIn() && SessionHelper.IsCustomer())
                {
                    var userId = SessionHelper.GetUserId();
                    if (userId.HasValue)
                    {
                        try
                        {
                            var walletService = new NammaVeeduRGCET.BLL.WalletService(_unitOfWork);
                            var balance = walletService.GetWalletBalance(userId.Value);
                            ViewBag.WalletTest = $"Wallet Balance: ₹{balance:F2}";
                        }
                        catch (Exception ex)
                        {
                            ViewBag.WalletTest = $"Wallet Error: {ex.Message}";
                        }
                    }
                }
                else
                {
                    ViewBag.WalletTest = "Not logged in as customer";
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseStatus = $"Error: {ex.Message}";
                ViewBag.WalletTest = "Could not test wallet";
                return View();
            }
        }

        // POST: Initialize Database
        [HttpPost]
        public ActionResult InitializeDatabase()
        {
            try
            {
                // Force database initialization
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Delete and recreate database
                    if (context.Database.Exists())
                    {
                        context.Database.Delete();
                    }

                    context.Database.Create();

                    // Run seed data
                    var initializer = new NammaVeeduRGCETInitializer();
                    initializer.InitializeDatabase(context);
                }

                TempData["SuccessMessage"] = "Database initialized successfully! All tables created and sample data added.";
                return RedirectToAction("DatabaseStatus");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error initializing database: {ex.Message}";
                return RedirectToAction("DatabaseStatus");
            }
        }

        // POST: Initialize Wallet System Only
        [HttpPost]
        public ActionResult InitializeWalletSystem()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Ensure database exists
                    if (!context.Database.Exists())
                    {
                        context.Database.Create();
                    }

                    // Initialize wallet system for existing users
                    var usersWithoutWallets = context.Users
                        .Where(u => u.Role == "Customer" && u.IsActive)
                        .Where(u => !context.Wallets.Any(w => w.UserId == u.UserId))
                        .ToList();

                    foreach (var user in usersWithoutWallets)
                    {
                        var wallet = new Wallet
                        {
                            UserId = user.UserId,
                            Balance = 0.00m,
                            IsActive = true,
                            CreatedDate = DateTime.Now
                        };

                        context.Wallets.Add(wallet);
                    }

                    context.SaveChanges();

                    TempData["SuccessMessage"] = $"Wallet system initialized successfully! Created wallets for {usersWithoutWallets.Count} users.";
                }

                return RedirectToAction("DatabaseStatus");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error initializing wallet system: {ex.Message}";
                return RedirectToAction("DatabaseStatus");
            }
        }

        // POST: Initialize Referral System Only
        [HttpPost]
        public ActionResult InitializeReferralSystem()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Ensure database exists
                    if (!context.Database.Exists())
                    {
                        context.Database.Create();
                    }

                    // Check if referral programs already exist
                    if (context.ReferralPrograms.Any())
                    {
                        TempData["InfoMessage"] = "Referral system is already initialized.";
                        return RedirectToAction("DatabaseStatus");
                    }

                    // Create default referral program
                    var defaultProgram = new ReferralProgram
                    {
                        ProgramName = "Welcome Referral Program",
                        ReferrerReward = 50.00m,
                        RefereeReward = 25.00m,
                        RewardType = "Wallet",
                        MinimumOrderAmount = 100.00m,
                        MaximumReferrals = null,
                        ValidFrom = DateTime.Now,
                        ValidUntil = DateTime.Now.AddYears(1),
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    context.ReferralPrograms.Add(defaultProgram);
                    context.SaveChanges();

                    TempData["SuccessMessage"] = "Referral system initialized successfully! Default referral program created.";
                }

                return RedirectToAction("DatabaseStatus");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error initializing referral system: {ex.Message}";
                return RedirectToAction("DatabaseStatus");
            }
        }

        // GET: Test Your Existing Database
        public ActionResult TestExistingDatabase()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    ViewBag.DatabaseExists = context.Database.Exists();
                    ViewBag.DatabaseName = "NammaVeeduRGCET";
                    ViewBag.ServerName = "VINAY\\SQLEXPRESS";

                    if (ViewBag.DatabaseExists)
                    {
                        // Get your existing data
                        var foodItems = context.FoodItems.Include("Category").ToList();
                        var categories = context.Categories.ToList();
                        var users = context.Users.ToList();
                        var orders = context.Orders.ToList();

                        ViewBag.UserCount = users.Count;
                        ViewBag.CategoryCount = categories.Count;
                        ViewBag.FoodItemCount = foodItems.Count;
                        ViewBag.OrderCount = orders.Count;

                        // Show your existing food items
                        ViewBag.YourFoodItems = foodItems.Select(f => new {
                            f.FoodItemId,
                            f.FoodName,
                            f.Description,
                            f.Price,
                            f.DiscountPercentage,
                            f.FoodImage,
                            f.IsAvailable,
                            CategoryName = f.Category?.CategoryName ?? "Unknown",
                            f.CreatedDate
                        }).OrderBy(f => f.FoodName).ToList();

                        ViewBag.YourCategories = categories.Select(c => new {
                            c.CategoryId,
                            c.CategoryName,
                            c.Description,
                            c.IsActive
                        }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                ViewBag.InnerException = ex.InnerException?.Message;
                ViewBag.DatabaseExists = false;
            }

            return View();
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    [AdminAuthorize]
    public partial class AdminController : BaseController
    {
        private readonly FoodService _foodService;
        private readonly OrderService _orderService;
        private readonly UserService _userService;

        public AdminController()
        {
            _foodService = new FoodService(_unitOfWork);
            _orderService = new OrderService(_unitOfWork);
            _userService = new UserService(_unitOfWork);
        }

        // GET: Admin/Dashboard
        public ActionResult Dashboard()
        {
            var stats = _orderService.GetOrderStatistics();
            var recentOrders = _orderService.GetAllOrders().Take(5);
            var lowStockItems = _foodService.GetLowStockItems(10);
            
            ViewBag.Stats = stats;
            ViewBag.RecentOrders = recentOrders;
            ViewBag.LowStockItems = lowStockItems;
            ViewBag.TotalCustomers = _userService.GetTotalCustomersCount();
            ViewBag.ActiveCustomers = _userService.GetActiveCustomersCount();
            ViewBag.TotalFoodItems = _foodService.GetTotalFoodItemsCount();
            ViewBag.TotalCategories = _foodService.GetTotalCategoriesCount();

            return View();
        }

        // GET: Admin/ManageCategories
        public ActionResult ManageCategories()
        {
            var categories = _foodService.GetAllCategories();
            return View(categories);
        }

        // GET: Admin/CreateCategory
        public ActionResult CreateCategory()
        {
            return View();
        }

        // POST: Admin/CreateCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCategory(Category category, HttpPostedFileBase categoryImage)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (categoryImage != null && categoryImage.ContentLength > 0)
                {
                    string uploadResult = HandleImageUpload(categoryImage, "Categories");
                    if (uploadResult.StartsWith("Error:"))
                    {
                        ModelState.AddModelError("", uploadResult);
                        return View(category);
                    }
                    category.CategoryImage = uploadResult;
                }

                if (_foodService.CreateCategory(category))
                {
                    TempData["SuccessMessage"] = "Category created successfully!";
                    return RedirectToAction("ManageCategories");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create category.");
                }
            }
            return View(category);
        }

        // GET: Admin/EditCategory/5
        public ActionResult EditCategory(int id)
        {
            var category = _foodService.GetCategoryById(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: Admin/EditCategory/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCategory(Category category, HttpPostedFileBase categoryImage)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (categoryImage != null && categoryImage.ContentLength > 0)
                {
                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(category.CategoryImage))
                    {
                        DeleteOldImage(category.CategoryImage, "Categories");
                    }

                    string uploadResult = HandleImageUpload(categoryImage, "Categories");
                    if (uploadResult.StartsWith("Error:"))
                    {
                        ModelState.AddModelError("", uploadResult);
                        return View(category);
                    }
                    category.CategoryImage = uploadResult;
                }

                if (_foodService.UpdateCategory(category))
                {
                    TempData["SuccessMessage"] = "Category updated successfully!";
                    return RedirectToAction("ManageCategories");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update category.");
                }
            }
            return View(category);
        }

        // POST: Admin/DeleteCategory/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCategory(int id)
        {
            try
            {
                // Check if user is still authenticated
                if (!SessionHelper.IsUserLoggedIn() || !SessionHelper.IsAdmin())
                {
                    TempData["ErrorMessage"] = "Session expired. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                if (_foodService.DeleteCategory(id))
                {
                    TempData["SuccessMessage"] = "Category deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Cannot delete category. It may have associated food items.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the category: " + ex.Message;
            }

            return RedirectToAction("ManageCategories");
        }

        // GET: Admin/ManageFoodItems
        public ActionResult ManageFoodItems(int? categoryId, string search)
        {
            try
            {
                var categories = _foodService.GetAllCategories();
                IEnumerable<FoodItem> foodItems;

                // Use admin-specific methods that include unavailable items
                if (categoryId.HasValue && !string.IsNullOrEmpty(search))
                {
                    // Both category and search filters
                    foodItems = _foodService.SearchFoodItemsForAdmin(search)
                        .Where(f => f.CategoryId == categoryId.Value);
                    ViewBag.SelectedCategoryId = categoryId.Value;
                    ViewBag.SearchTerm = search;
                }
                else if (categoryId.HasValue)
                {
                    // Category filter only
                    foodItems = _foodService.GetFoodItemsByCategoryForAdmin(categoryId.Value);
                    ViewBag.SelectedCategoryId = categoryId.Value;
                }
                else if (!string.IsNullOrEmpty(search))
                {
                    // Search filter only
                    foodItems = _foodService.SearchFoodItemsForAdmin(search);
                    ViewBag.SearchTerm = search;
                }
                else
                {
                    // No filters - get all items
                    foodItems = _foodService.GetAllFoodItemsForAdmin();
                }

                ViewBag.Categories = categories;
                return View(foodItems);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading food items: " + ex.Message;
                return View(new List<FoodItem>());
            }
        }

        // GET: Admin/CreateFoodItem
        public ActionResult CreateFoodItem()
        {
            ViewBag.Categories = _foodService.GetAllCategories();
            return View();
        }

        // POST: Admin/CreateFoodItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateFoodItem(FoodItem foodItem, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    string uploadResult = HandleImageUpload(imageFile, "FoodItems");
                    if (uploadResult.StartsWith("Error:"))
                    {
                        ModelState.AddModelError("", uploadResult);
                        ViewBag.Categories = _foodService.GetAllCategories();
                        return View(foodItem);
                    }
                    foodItem.FoodImage = uploadResult;
                }

                if (_foodService.CreateFoodItem(foodItem))
                {
                    TempData["SuccessMessage"] = "Food item created successfully!";
                    return RedirectToAction("ManageFoodItems");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create food item.");
                }
            }
            ViewBag.Categories = _foodService.GetAllCategories();
            return View(foodItem);
        }

        // GET: Admin/EditFoodItem/5
        public ActionResult EditFoodItem(int id)
        {
            var foodItem = _foodService.GetFoodItemById(id);
            if (foodItem == null)
            {
                return HttpNotFound();
            }
            ViewBag.Categories = _foodService.GetAllCategories();
            return View(foodItem);
        }

        // POST: Admin/EditFoodItem/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditFoodItem(FoodItem foodItem, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(foodItem.FoodImage))
                    {
                        DeleteOldImage(foodItem.FoodImage, "FoodItems");
                    }

                    string uploadResult = HandleImageUpload(imageFile, "FoodItems");
                    if (uploadResult.StartsWith("Error:"))
                    {
                        ModelState.AddModelError("", uploadResult);
                        ViewBag.Categories = _foodService.GetAllCategories();
                        return View(foodItem);
                    }
                    foodItem.FoodImage = uploadResult;
                }

                if (_foodService.UpdateFoodItem(foodItem))
                {
                    TempData["SuccessMessage"] = "Food item updated successfully!";
                    return RedirectToAction("ManageFoodItems");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update food item.");
                }
            }
            ViewBag.Categories = _foodService.GetAllCategories();
            return View(foodItem);
        }

        // POST: Admin/DeleteFoodItem/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteFoodItem(int id)
        {
            try
            {
                // Get the food item first to check if it exists
                var foodItem = _foodService.GetFoodItemById(id);
                if (foodItem == null)
                {
                    TempData["ErrorMessage"] = "Food item not found.";
                    return RedirectToAction("ManageFoodItems");
                }

                if (_foodService.DeleteFoodItem(id))
                {
                    TempData["SuccessMessage"] = $"Food item '{foodItem.FoodName}' deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Failed to delete food item '{foodItem.FoodName}'. Please try again.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the food item: " + ex.Message;
                System.Diagnostics.Debug.WriteLine($"DeleteFoodItem Controller Error: {ex.Message}");
            }

            return RedirectToAction("ManageFoodItems");
        }



        // GET: Admin/ManageCustomers
        public ActionResult ManageCustomers(int page = 1, int pageSize = 10)
        {
            var customers = _userService.GetCustomersPaged(page, pageSize);
            var totalCustomers = _userService.GetTotalCustomersCount();
            
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.TotalPages = (totalCustomers + pageSize - 1) / pageSize;
            
            return View(customers);
        }

        // POST: Admin/BlockCustomer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BlockCustomer(int id)
        {
            if (_userService.BlockUser(id))
            {
                TempData["SuccessMessage"] = "Customer blocked successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to block customer.";
            }
            return RedirectToAction("ManageCustomers");
        }

        // POST: Admin/UnblockCustomer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UnblockCustomer(int id)
        {
            if (_userService.UnblockUser(id))
            {
                TempData["SuccessMessage"] = "Customer unblocked successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to unblock customer.";
            }
            return RedirectToAction("ManageCustomers");
        }

        // GET: Admin/ManageOrders
        public ActionResult ManageOrders(string status, int page = 1, int pageSize = 10)
        {
            var orders = string.IsNullOrEmpty(status) ?
                _orderService.GetAllOrders() :
                _orderService.GetOrdersByStatus(status);

            // Convert to list first to avoid LINQ to Entities issues
            var ordersList = orders.ToList();
            var pagedOrders = ordersList.Skip((page - 1) * pageSize).Take(pageSize);
            var totalOrders = ordersList.Count();

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalPages = (totalOrders + pageSize - 1) / pageSize;
            ViewBag.SelectedStatus = status;

            return View(pagedOrders);
        }

        // POST: Admin/UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: UpdateOrderStatus called - OrderId: {orderId}, Status: {status}");
                System.Diagnostics.Debug.WriteLine($"AdminController: User session - UserId: {Session["UserId"]}, UserRole: {Session["UserRole"]}");
                System.Diagnostics.Debug.WriteLine($"AdminController: Request method: {Request.HttpMethod}");
                System.Diagnostics.Debug.WriteLine($"AdminController: Request URL: {Request.Url}");

                // Validate input parameters
                if (orderId <= 0)
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Invalid order ID: {orderId}");
                    TempData["ErrorMessage"] = "Invalid order ID.";
                    return RedirectToAction("ManageOrders");
                }

                if (string.IsNullOrEmpty(status))
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Empty status provided");
                    TempData["ErrorMessage"] = "Status cannot be empty.";
                    return RedirectToAction("ManageOrders");
                }

                // Check if order exists
                var order = _orderService.GetOrderById(orderId);
                if (order == null)
                {
                    TempData["ErrorMessage"] = $"Order {orderId} not found.";
                    return RedirectToAction("ManageOrders");
                }

                System.Diagnostics.Debug.WriteLine($"AdminController: Order found - Current status: {order.OrderStatus}");

                if (_orderService.UpdateOrderStatus(orderId, status))
                {
                    TempData["SuccessMessage"] = $"Order {order.OrderNumber} status updated to {status} successfully!";
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order status updated successfully");
                }
                else
                {
                    TempData["ErrorMessage"] = $"Failed to update order status from {order.OrderStatus} to {status}. Please check if this transition is valid.";
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order status update failed");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Exception updating order status: {ex.Message}");
                TempData["ErrorMessage"] = $"An error occurred while updating order status: {ex.Message}";
            }

            return RedirectToAction("ManageOrders");
        }

        // TEST METHOD: Update order status without strict authorization (for debugging)
        [HttpPost]
        public ActionResult TestUpdateOrderStatus(int orderId, string status)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: TEST UpdateOrderStatus called - OrderId: {orderId}, Status: {status}");
                System.Diagnostics.Debug.WriteLine($"AdminController: User session - UserId: {Session["UserId"]}, UserRole: {Session["UserRole"]}");

                // Check if user is logged in as admin
                if (Session["UserId"] == null || Session["UserRole"]?.ToString() != "Admin")
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Authorization failed - not admin");
                    return Json(new { success = false, message = "Not authorized" });
                }

                var order = _orderService.GetOrderById(orderId);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order {orderId} not found");
                    return Json(new { success = false, message = "Order not found" });
                }

                System.Diagnostics.Debug.WriteLine($"AdminController: Order found - Current status: {order.OrderStatus}");

                if (_orderService.UpdateOrderStatus(orderId, status))
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order status updated successfully");
                    return Json(new { success = true, message = $"Order status updated to {status}" });
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order status update failed");
                    return Json(new { success = false, message = "Failed to update order status" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Exception in test update: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/OrderDetails/5
        public ActionResult OrderDetails(int id)
        {
            var order = _orderService.GetOrderById(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            var orderItems = _orderService.GetOrderItems(id);
            ViewBag.OrderItems = orderItems;
            
            return View(order);
        }

        // GET: Admin/SalesReports
        public ActionResult SalesReports()
        {
            var stats = _orderService.GetOrderStatistics();
            ViewBag.Stats = stats;
            
            return View();
        }

        // GET: Admin/StockManagement
        public ActionResult StockManagement()
        {
            var lowStockItems = _foodService.GetLowStockItems(50);
            return View(lowStockItems);
        }

        // POST: Admin/UpdateStock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult UpdateStock(int foodItemId, int quantity)
        {
            try
            {
                if (_foodService.UpdateStock(foodItemId, quantity))
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update stock." });
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "An error occurred while updating stock." });
            }
        }

        // POST: Admin/BulkRestock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult BulkRestock(int restockAmount)
        {
            try
            {
                var lowStockItems = _foodService.GetLowStockItems(20); // Items with stock <= 20
                int updatedCount = 0;

                foreach (var item in lowStockItems)
                {
                    if (_foodService.UpdateStock(item.FoodItemId, item.StockQuantity + restockAmount))
                    {
                        updatedCount++;
                    }
                }

                return Json(new {
                    success = true,
                    message = $"Successfully restocked {updatedCount} items with {restockAmount} units each.",
                    updatedCount = updatedCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred during bulk restock: " + ex.Message });
            }
        }

        // GET: Admin/GenerateStockReport
        [HttpGet]
        public ActionResult GenerateStockReport()
        {
            try
            {
                var allItems = _foodService.GetAllFoodItems();
                var reportData = allItems.Select(item => new
                {
                    FoodName = item.FoodName,
                    Category = item.Category?.CategoryName ?? "No Category",
                    CurrentStock = item.StockQuantity,
                    Price = item.Price.ToString("F2"),
                    Status = item.StockQuantity == 0 ? "Out of Stock" :
                             item.StockQuantity <= 5 ? "Low Stock" :
                             item.StockQuantity <= 20 ? "Medium Stock" : "Well Stocked",
                    LastUpdated = item.UpdatedDate?.ToString("yyyy-MM-dd") ?? item.CreatedDate.ToString("yyyy-MM-dd")
                }).ToList();

                var reportHtml = GenerateStockReportHtml(reportData);
                var fileName = $"Stock-Report-{DateTime.Now:yyyyMMdd-HHmmss}.html";

                return Content(reportHtml, "text/html");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to generate stock report: " + ex.Message;
                return RedirectToAction("StockManagement");
            }
        }

        // GET: Admin/ExportStockData
        [HttpGet]
        public ActionResult ExportStockData()
        {
            try
            {
                var allItems = _foodService.GetAllFoodItems();
                var csvContent = GenerateStockCsv(allItems);
                var fileName = $"Stock-Data-Export-{DateTime.Now:yyyyMMdd-HHmmss}.csv";

                return File(System.Text.Encoding.UTF8.GetBytes(csvContent), "text/csv", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to export stock data: " + ex.Message;
                return RedirectToAction("StockManagement");
            }
        }

        // GET: Admin/ManageAdmins
        public ActionResult ManageAdmins()
        {
            var admins = _userService.GetAllAdmins();
            ViewBag.CurrentUserId = SessionHelper.GetUserId();
            return View(admins);
        }

        // GET: Admin/CreateAdmin
        public ActionResult CreateAdmin()
        {
            return View();
        }

        // POST: Admin/CreateAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateAdmin(User admin, string password, string confirmPassword)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (password != confirmPassword)
                    {
                        ModelState.AddModelError("", "Password and confirm password do not match.");
                        return View(admin);
                    }

                    if (string.IsNullOrEmpty(password) || password.Length < 6)
                    {
                        ModelState.AddModelError("", "Password must be at least 6 characters long.");
                        return View(admin);
                    }

                    // Check if email already exists
                    if (_userService.GetUserByEmail(admin.Email) != null)
                    {
                        ModelState.AddModelError("", "An account with this email already exists.");
                        return View(admin);
                    }

                    // Set admin properties
                    admin.Role = "Admin";
                    admin.IsActive = true;
                    admin.IsBlocked = false;
                    admin.CreatedDate = DateTime.Now;
                    admin.Password = password; // Will be hashed in CreateUser method

                    if (_userService.CreateUser(admin))
                    {
                        TempData["SuccessMessage"] = "Admin account created successfully!";
                        return RedirectToAction("ManageAdmins");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to create admin account. Please check the details and try again.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while creating admin account: " + ex.Message);
                }
            }
            return View(admin);
        }

        // GET: Admin/EditAdmin/5
        public ActionResult EditAdmin(int id)
        {
            var admin = _userService.GetUserById(id);
            if (admin == null || admin.Role != "Admin")
            {
                return HttpNotFound();
            }
            ViewBag.CurrentUserId = SessionHelper.GetUserId();
            return View(admin);
        }

        // POST: Admin/EditAdmin/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAdmin(User admin)
        {
            if (ModelState.IsValid)
            {
                // Don't allow changing user type or password through this form
                var existingAdmin = _userService.GetUserById(admin.UserId);
                if (existingAdmin == null || existingAdmin.Role != "Admin")
                {
                    return HttpNotFound();
                }

                existingAdmin.FirstName = admin.FirstName;
                existingAdmin.LastName = admin.LastName;
                existingAdmin.Email = admin.Email;
                existingAdmin.PhoneNumber = admin.PhoneNumber;
                existingAdmin.IsActive = admin.IsActive;

                if (_userService.UpdateUser(existingAdmin))
                {
                    TempData["SuccessMessage"] = "Admin account updated successfully!";
                    return RedirectToAction("ManageAdmins");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update admin account.");
                }
            }
            return View(admin);
        }

        // POST: Admin/DeleteAdmin/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAdmin(int id)
        {
            var currentUserId = SessionHelper.GetUserId();
            if (currentUserId == id)
            {
                TempData["ErrorMessage"] = "You cannot delete your own admin account.";
                return RedirectToAction("ManageAdmins");
            }

            var admin = _userService.GetUserById(id);
            if (admin == null || admin.Role != "Admin")
            {
                TempData["ErrorMessage"] = "Admin account not found.";
                return RedirectToAction("ManageAdmins");
            }

            if (_userService.DeleteUser(id))
            {
                TempData["SuccessMessage"] = "Admin account deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete admin account.";
            }
            return RedirectToAction("ManageAdmins");
        }

        // POST: Admin/ResetAdminPassword/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetAdminPassword(int id, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrEmpty(newPassword) || newPassword != confirmPassword)
            {
                TempData["ErrorMessage"] = "Invalid password or passwords do not match.";
                return RedirectToAction("EditAdmin", new { id = id });
            }

            if (newPassword.Length < 6)
            {
                TempData["ErrorMessage"] = "Password must be at least 6 characters long.";
                return RedirectToAction("EditAdmin", new { id = id });
            }

            if (_userService.ResetPassword(id, newPassword))
            {
                TempData["SuccessMessage"] = "Password reset successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to reset password.";
            }
            return RedirectToAction("EditAdmin", new { id = id });
        }

        // GET: Admin/CheckNotifications - For live notification polling
        [HttpGet]
        public JsonResult CheckNotifications()
        {
            try
            {
                var notifications = new List<object>();

                // Check for new orders (orders placed in last 5 minutes)
                var recentOrders = _orderService.GetAllOrders()
                    .Where(o => o.OrderDate >= DateTime.Now.AddMinutes(-5) && o.OrderStatus == "Pending")
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5);

                foreach (var order in recentOrders)
                {
                    notifications.Add(new
                    {
                        type = "order",
                        title = "New Order Received!",
                        message = $"Order {order.OrderNumber} from {order.CustomerName}",
                        time = order.OrderDate,
                        priority = "high",
                        action = new
                        {
                            text = "View Order",
                            url = Url.Action("OrderDetails", "Admin", new { id = order.OrderId })
                        }
                    });
                }

                // Check for low stock items
                var lowStockItems = _foodService.GetLowStockItems(5);
                foreach (var item in lowStockItems.Take(3))
                {
                    notifications.Add(new
                    {
                        type = "stock",
                        title = "Low Stock Alert",
                        message = $"{item.FoodName} is running low ({item.StockQuantity} left)",
                        time = DateTime.Now,
                        priority = "medium",
                        action = new
                        {
                            text = "Manage Stock",
                            url = Url.Action("StockManagement", "Admin")
                        }
                    });
                }

                return Json(new { success = true, notifications = notifications }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Admin/GetNotificationStats - Get notification statistics
        [HttpGet]
        public JsonResult GetNotificationStats()
        {
            try
            {
                var stats = new
                {
                    pendingOrders = _orderService.GetAllOrders().Count(o => o.OrderStatus == "Pending"),
                    preparingOrders = _orderService.GetAllOrders().Count(o => o.OrderStatus == "Preparing"),
                    lowStockItems = _foodService.GetLowStockItems(10).Count(),
                    totalCustomers = _userService.GetTotalCustomersCount(),
                    todayOrders = _orderService.GetAllOrders().Count(o => o.OrderDate.Date == DateTime.Today)
                };

                return Json(new { success = true, stats = stats }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #region Stock Report Helper Methods

        private string GenerateStockReportHtml(IEnumerable<object> reportData)
        {
            var html = @"
<!DOCTYPE html>
<html>
<head>
    <title>Stock Report - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + @"</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .header { text-align: center; margin-bottom: 30px; }
        .summary { background: #f8f9fa; padding: 15px; border-radius: 5px; margin-bottom: 20px; }
        table { width: 100%; border-collapse: collapse; margin-top: 20px; }
        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        th { background-color: #007bff; color: white; }
        .status-out { background-color: #f8d7da; }
        .status-low { background-color: #fff3cd; }
        .status-medium { background-color: #d1ecf1; }
        .status-good { background-color: #d4edda; }
        @media print { body { margin: 0; } }
    </style>
</head>
<body>
    <div class='header'>
        <h1>Food Website - Stock Report</h1>
        <p>Generated on: " + DateTime.Now.ToString("MMMM dd, yyyy at HH:mm:ss") + @"</p>
    </div>
    <div class='summary'>
        <h3>Summary</h3>
        <p>Total Items: " + reportData.Count() + @"</p>
        <p>Report includes current stock levels, pricing, and status for all food items.</p>
    </div>
    <table>
        <thead>
            <tr>
                <th>Food Item</th>
                <th>Category</th>
                <th>Current Stock</th>
                <th>Price (₹)</th>
                <th>Status</th>
                <th>Last Updated</th>
            </tr>
        </thead>
        <tbody>";

            foreach (dynamic item in reportData)
            {
                var statusClass = item.Status == "Out of Stock" ? "status-out" :
                                 item.Status == "Low Stock" ? "status-low" :
                                 item.Status == "Medium Stock" ? "status-medium" : "status-good";

                html += $@"
            <tr class='{statusClass}'>
                <td>{item.FoodName}</td>
                <td>{item.Category}</td>
                <td>{item.CurrentStock}</td>
                <td>₹{item.Price}</td>
                <td>{item.Status}</td>
                <td>{item.LastUpdated}</td>
            </tr>";
            }

            html += @"
        </tbody>
    </table>
    <div style='margin-top: 30px; text-align: center; color: #666;'>
        <p>This report was generated automatically by Food Website Stock Management System</p>
    </div>
</body>
</html>";

            return html;
        }

        private string GenerateStockCsv(IEnumerable<NammaVeeduRGCET.Models.FoodItem> items)
        {
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Food Item,Category,Current Stock,Price,Status,Is Available,Last Updated");

            foreach (var item in items)
            {
                var status = item.StockQuantity == 0 ? "Out of Stock" :
                            item.StockQuantity <= 5 ? "Low Stock" :
                            item.StockQuantity <= 20 ? "Medium Stock" : "Well Stocked";

                var lastUpdated = item.UpdatedDate?.ToString("yyyy-MM-dd") ?? item.CreatedDate.ToString("yyyy-MM-dd");
                var categoryName = item.Category?.CategoryName ?? "No Category";

                csv.AppendLine($"\"{item.FoodName}\",\"{categoryName}\",{item.StockQuantity},₹{item.Price:F2},\"{status}\",{item.IsAvailable},\"{lastUpdated}\"");
            }

            return csv.ToString();
        }

        #endregion

        #region Image Upload Helper Methods

        /// <summary>
        /// Handles image upload for food items, categories, and users
        /// </summary>
        /// <param name="imageFile">The uploaded image file</param>
        /// <param name="folder">Target folder (FoodItems, Categories, Users)</param>
        /// <returns>Filename if successful, error message if failed</returns>
        private string HandleImageUpload(HttpPostedFileBase imageFile, string folder)
        {
            try
            {
                // Validate file
                if (imageFile == null || imageFile.ContentLength == 0)
                {
                    return "Error: No file selected.";
                }

                // Check file size (5MB limit)
                if (imageFile.ContentLength > 5 * 1024 * 1024)
                {
                    return "Error: File size cannot exceed 5MB.";
                }

                // Check file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return "Error: Only JPG, PNG, and GIF files are allowed.";
                }

                // Generate unique filename
                var fileName = Guid.NewGuid().ToString() + fileExtension;

                // Create directory path
                var uploadPath = Server.MapPath($"~/Images/{folder}/");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Save file
                var filePath = Path.Combine(uploadPath, fileName);
                imageFile.SaveAs(filePath);

                return fileName;
            }
            catch (Exception ex)
            {
                return $"Error: Failed to upload image. {ex.Message}";
            }
        }

        /// <summary>
        /// Deletes an old image file
        /// </summary>
        /// <param name="fileName">Name of the file to delete</param>
        /// <param name="folder">Folder containing the file</param>
        private void DeleteOldImage(string fileName, string folder)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName) || fileName == "default.jpg")
                    return;

                var filePath = Server.MapPath($"~/Images/{folder}/{fileName}");
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (Exception)
            {
                // Log error but don't throw - deletion failure shouldn't stop the update
            }
        }

        #endregion

        #region Debugging Methods

        // Test endpoint to diagnose order status update issues
        public ActionResult TestOrderUpdate(int? orderId)
        {
            if (!orderId.HasValue)
            {
                TempData["ErrorMessage"] = "Please provide an order ID to test.";
                return RedirectToAction("ManageOrders");
            }

            try
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Starting test for order {orderId.Value}");

                // Test database connection
                if (!_orderService.TestDatabaseConnection())
                {
                    TempData["ErrorMessage"] = "Database connection test failed. Check server logs.";
                    return RedirectToAction("ManageOrders");
                }

                // Test order retrieval and update
                if (!_orderService.TestOrderUpdate(orderId.Value))
                {
                    TempData["ErrorMessage"] = $"Order update test failed for order {orderId.Value}. Check server logs.";
                    return RedirectToAction("ManageOrders");
                }

                TempData["SuccessMessage"] = $"Order update test passed for order {orderId.Value}. Check server logs for details.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Test exception: {ex.Message}");
                TempData["ErrorMessage"] = $"Test failed with exception: {ex.Message}";
            }

            return RedirectToAction("ManageOrders");
        }

        // Debug endpoint to show order details
        public ActionResult DebugOrder(int? orderId)
        {
            if (!orderId.HasValue)
            {
                TempData["ErrorMessage"] = "Please provide an order ID to debug.";
                return RedirectToAction("ManageOrders");
            }

            try
            {
                var order = _orderService.GetOrderById(orderId.Value);
                if (order == null)
                {
                    TempData["ErrorMessage"] = $"Order {orderId.Value} not found.";
                    return RedirectToAction("ManageOrders");
                }

                var debugInfo = $"Order Debug Info:\n" +
                               $"ID: {order.OrderId}\n" +
                               $"Number: {order.OrderNumber}\n" +
                               $"Status: {order.OrderStatus}\n" +
                               $"Payment Status: {order.PaymentStatus}\n" +
                               $"Created: {order.OrderDate}\n" +
                               $"Updated: {order.UpdatedDate}\n" +
                               $"User ID: {order.UserId}";

                System.Diagnostics.Debug.WriteLine($"AdminController: {debugInfo}");
                TempData["SuccessMessage"] = $"Debug info logged for order {order.OrderNumber}. Check server logs.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Debug exception: {ex.Message}");
                TempData["ErrorMessage"] = $"Debug failed: {ex.Message}";
            }

            return RedirectToAction("ManageOrders");
        }

        // GET: Admin/ViewInvoice/5 - View invoice in browser
        [AdminAuthorize]
        public ActionResult ViewInvoice(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: View invoice request for Order {id}");

                var order = _orderService.GetOrderById(id);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order {id} not found");
                    TempData["ErrorMessage"] = "Order not found.";
                    return RedirectToAction("ManageOrders");
                }

                using (var invoiceService = new NammaVeeduRGCET.BLL.SimpleInvoiceService())
                {
                    var invoiceHtml = invoiceService.GenerateInvoiceHTML(id);
                    System.Diagnostics.Debug.WriteLine($"AdminController: Invoice HTML generated for viewing, length: {invoiceHtml.Length} characters");

                    // Return HTML content for viewing/printing in browser
                    return Content(invoiceHtml, "text/html");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Error viewing invoice for Order {id}: {ex.Message}");
                TempData["ErrorMessage"] = "Error generating invoice. Please try again later.";
                return RedirectToAction("ManageOrders");
            }
        }

        // GET: Admin/DownloadInvoice/5 - Download invoice as HTML file
        [AdminAuthorize]
        public ActionResult DownloadInvoice(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Download invoice request for Order {id}");

                var order = _orderService.GetOrderById(id);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order {id} not found");
                    TempData["ErrorMessage"] = "Order not found.";
                    return RedirectToAction("ManageOrders");
                }

                System.Diagnostics.Debug.WriteLine($"AdminController: Generating invoice file for Order {id}");

                using (var invoiceService = new NammaVeeduRGCET.BLL.SimpleInvoiceService())
                {
                    var invoiceHtml = invoiceService.GenerateInvoiceHTML(id);
                    var fileName = $"Invoice-{order.OrderNumber}-{DateTime.Now:yyyyMMdd}.html";

                    System.Diagnostics.Debug.WriteLine($"AdminController: Invoice HTML generated for download, filename: {fileName}");

                    // Force download with proper headers
                    var bytes = System.Text.Encoding.UTF8.GetBytes(invoiceHtml);

                    Response.Clear();
                    Response.ContentType = "application/octet-stream";
                    Response.AddHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                    Response.AddHeader("Content-Length", bytes.Length.ToString());
                    Response.BinaryWrite(bytes);
                    Response.End();

                    return new EmptyResult();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Error downloading invoice for Order {id}: {ex.Message}");
                TempData["ErrorMessage"] = "Error generating invoice. Please try again later.";
                return RedirectToAction("ManageOrders");
            }
        }

        // GET: Admin/DownloadInvoicePdf/5 - Download invoice as PDF-ready HTML
        [AdminAuthorize]
        public ActionResult DownloadInvoicePdf(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Download PDF invoice request for Order {id}");

                var order = _orderService.GetOrderById(id);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order {id} not found");
                    TempData["ErrorMessage"] = "Order not found.";
                    return RedirectToAction("ManageOrders");
                }

                using (var invoiceService = new NammaVeeduRGCET.BLL.SimpleInvoiceService())
                {
                    var invoiceHtml = invoiceService.GenerateInvoiceHTML(id);

                    // Add PDF-specific styling and auto-print script
                    var pdfReadyHtml = AddPdfStyling(invoiceHtml, order.OrderNumber);
                    var fileName = $"Invoice-PDF-{order.OrderNumber}-{DateTime.Now:yyyyMMdd}.html";

                    System.Diagnostics.Debug.WriteLine($"AdminController: PDF-ready invoice generated, filename: {fileName}");

                    // Force download with proper headers
                    var bytes = System.Text.Encoding.UTF8.GetBytes(pdfReadyHtml);

                    Response.Clear();
                    Response.ContentType = "application/octet-stream";
                    Response.AddHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                    Response.AddHeader("Content-Length", bytes.Length.ToString());
                    Response.BinaryWrite(bytes);
                    Response.End();

                    return new EmptyResult();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Error downloading PDF invoice for Order {id}: {ex.Message}");
                TempData["ErrorMessage"] = "Error generating PDF invoice. Please try again later.";
                return RedirectToAction("ManageOrders");
            }
        }

        // GET: Admin/DownloadInvoiceText/5 - Download invoice as text file (alternative)
        [AdminAuthorize]
        public ActionResult DownloadInvoiceText(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Download text invoice request for Order {id}");

                var order = _orderService.GetOrderById(id);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"AdminController: Order {id} not found");
                    TempData["ErrorMessage"] = "Order not found.";
                    return RedirectToAction("ManageOrders");
                }

                using (var invoiceService = new NammaVeeduRGCET.BLL.SimpleInvoiceService())
                {
                    var invoiceHtml = invoiceService.GenerateInvoiceHTML(id);
                    var fileName = $"Invoice-{order.OrderNumber}-{DateTime.Now:yyyyMMdd}.txt";

                    System.Diagnostics.Debug.WriteLine($"AdminController: Text invoice generated, filename: {fileName}");

                    // Convert HTML to plain text for text file download
                    var textContent = ConvertHtmlToText(invoiceHtml);
                    var bytes = System.Text.Encoding.UTF8.GetBytes(textContent);

                    return File(bytes, "text/plain", fileName);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminController: Error downloading text invoice for Order {id}: {ex.Message}");
                TempData["ErrorMessage"] = "Error generating text invoice. Please try again later.";
                return RedirectToAction("ManageOrders");
            }
        }

        private string AddPdfStyling(string invoiceHtml, string orderNumber)
        {
            // Add PDF-specific styling and auto-print functionality
            var pdfScript = @"
<script>
    window.onload = function() {
        // Auto-print when page loads
        setTimeout(function() {
            if (confirm('Invoice loaded. Click OK to print as PDF, or Cancel to save the file.')) {
                window.print();
            }
        }, 1000);
    };

    // Add print styles
    var style = document.createElement('style');
    style.textContent = `
        @media print {
            body { margin: 0; padding: 20px; }
            .no-print { display: none !important; }
            .page-break { page-break-before: always; }
        }
        @page {
            size: A4;
            margin: 1cm;
        }
    `;
    document.head.appendChild(style);
</script>";

            // Insert the script before closing body tag
            if (invoiceHtml.Contains("</body>"))
            {
                invoiceHtml = invoiceHtml.Replace("</body>", pdfScript + "</body>");
            }
            else
            {
                invoiceHtml += pdfScript;
            }

            return invoiceHtml;
        }

        private string ConvertHtmlToText(string html)
        {
            // Simple HTML to text conversion
            var text = html;

            // Remove HTML tags
            text = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]*>", "");

            // Decode HTML entities
            text = System.Web.HttpUtility.HtmlDecode(text);

            // Clean up whitespace
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");
            text = text.Trim();

            return text;
        }

        #endregion

        #region Database Management

        // Check Database Compatibility
        [AdminAuthorize]
        [HttpGet]
        public JsonResult CheckDatabaseCompatibility()
        {
            try
            {
                var results = new List<string>();
                var errors = new List<string>();

                using (var context = new NammaVeeduRGCETContext())
                {
                    // Check if database exists
                    if (!context.Database.Exists())
                    {
                        return Json(new {
                            success = false,
                            message = "NammaVeeduRGCET database does not exist. Please create it first."
                        }, JsonRequestBehavior.AllowGet);
                    }

                    results.Add("✓ NammaVeeduRGCET database exists");

                    // Check core tables
                    try
                    {
                        var userCount = context.Users.Count();
                        results.Add($"✓ Users table: {userCount} records");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"✗ Users table: {ex.Message}");
                    }

                    try
                    {
                        var categoryCount = context.Categories.Count();
                        results.Add($"✓ Categories table: {categoryCount} records");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"✗ Categories table: {ex.Message}");
                    }

                    try
                    {
                        var foodItemCount = context.FoodItems.Count();
                        results.Add($"✓ FoodItems table: {foodItemCount} records");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"✗ FoodItems table: {ex.Message}");
                    }

                    try
                    {
                        var orderCount = context.Orders.Count();
                        results.Add($"✓ Orders table: {orderCount} records");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"✗ Orders table: {ex.Message}");
                    }

                    // Check new tables (optional)
                    try
                    {
                        var couponCount = context.Coupons.Count();
                        results.Add($"✓ Coupons table: {couponCount} records");
                    }
                    catch (Exception ex)
                    {
                        results.Add($"⚠ Coupons table: Not available ({ex.Message})");
                    }

                    try
                    {
                        var walletCount = context.Wallets.Count();
                        results.Add($"✓ Wallets table: {walletCount} records");
                    }
                    catch (Exception ex)
                    {
                        results.Add($"⚠ Wallets table: Not available ({ex.Message})");
                    }
                }

                return Json(new {
                    success = errors.Count == 0,
                    results = results,
                    errors = errors,
                    message = errors.Count == 0 ? "Database is compatible!" : "Some tables are missing or have issues"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new {
                    success = false,
                    message = $"Database check failed: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // View Current Database Data
        [AdminAuthorize]
        public ActionResult ViewDatabaseData()
        {
            try
            {
                var foodItems = _unitOfWork.FoodItemRepository.GetAll().ToList();
                var categories = _unitOfWork.CategoryRepository.GetAll().ToList();

                ViewBag.FoodItems = foodItems;
                ViewBag.Categories = categories;
                ViewBag.TotalFoodItems = foodItems.Count;
                ViewBag.TotalCategories = categories.Count;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error loading database data from NammaVeeduRGCET: {ex.Message}";
                return View();
            }
        }

        // View Image Status
        [AdminAuthorize]
        public ActionResult ViewImageStatus()
        {
            try
            {
                var foodItems = _unitOfWork.FoodItemRepository.GetAll().ToList();
                var imageStatus = new List<object>();

                foreach (var item in foodItems)
                {
                    var exists = FoodImageExists(item.FoodImage);
                    imageStatus.Add(new
                    {
                        FoodItemId = item.FoodItemId,
                        FoodName = item.FoodName,
                        ImageName = item.FoodImage,
                        ImageExists = exists,
                        ImageUrl = GetFoodImageUrl(item.FoodImage)
                    });
                }

                ViewBag.ImageStatus = imageStatus;
                ViewBag.TotalItems = foodItems.Count;
                ViewBag.ItemsWithImages = imageStatus.Count(i => (bool)((dynamic)i).ImageExists);
                ViewBag.ItemsWithoutImages = foodItems.Count - ViewBag.ItemsWithImages;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error checking image status: {ex.Message}";
                return View();
            }
        }

        // AJAX: Get Food Item Details
        [AdminAuthorize]
        [HttpGet]
        public JsonResult GetFoodItemDetails(int id)
        {
            try
            {
                var foodItem = _unitOfWork.FoodItemRepository.GetById(id);
                if (foodItem == null)
                {
                    return Json(new { success = false, message = "Food item not found" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new {
                    success = true,
                    foodItem = new {
                        FoodItemId = foodItem.FoodItemId,
                        FoodName = foodItem.FoodName,
                        Description = foodItem.Description,
                        Price = foodItem.Price,
                        DiscountPercentage = foodItem.DiscountPercentage,
                        FoodImage = foodItem.FoodImage,
                        IsAvailable = foodItem.IsAvailable,
                        CategoryName = foodItem.Category?.CategoryName ?? "Unknown"
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Export Food Data as JSON (for backup)
        [AdminAuthorize]
        [HttpGet]
        public JsonResult ExportFoodData()
        {
            try
            {
                var foodItems = _unitOfWork.FoodItemRepository.GetAll().Select(f => new {
                    FoodName = f.FoodName,
                    Description = f.Description,
                    Price = f.Price,
                    DiscountPercentage = f.DiscountPercentage,
                    CategoryId = f.CategoryId,
                    CategoryName = f.Category?.CategoryName,
                    IsAvailable = f.IsAvailable,
                    IsVegetarian = f.IsVegetarian,
                    IsSpicy = f.IsSpicy,
                    PreparationTime = f.PreparationTime,
                    StockQuantity = f.StockQuantity,
                    Ingredients = f.Ingredients,
                    NutritionalInfo = f.NutritionalInfo,
                    FoodImage = f.FoodImage
                }).ToList();

                return Json(new {
                    success = true,
                    data = foodItems,
                    exportDate = DateTime.Now,
                    databaseName = "NammaVeeduRGCET"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Image Management Helpers

        // Check if food image exists
        private bool FoodImageExists(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
                return false;

            var imagePath = Server.MapPath($"~/Images/FoodItems/{imageName}");
            return System.IO.File.Exists(imagePath);
        }

        // Get food image URL with fallback
        private string GetFoodImageUrl(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
                return Url.Content("~/Images/no-image.png");

            if (imageName.StartsWith("http"))
                return imageName;

            var imagePath = $"~/Images/FoodItems/{imageName}";
            var physicalPath = Server.MapPath(imagePath);

            if (System.IO.File.Exists(physicalPath))
                return Url.Content(imagePath);

            return Url.Content("~/Images/no-image.png");
        }

        // AJAX: Check Image Status
        [AdminAuthorize]
        [HttpGet]
        public JsonResult CheckImageStatus()
        {
            try
            {
                var foodItems = _unitOfWork.FoodItemRepository.GetAll().ToList();
                var imageStatus = new List<object>();

                foreach (var item in foodItems)
                {
                    var exists = FoodImageExists(item.FoodImage);
                    imageStatus.Add(new
                    {
                        FoodItemId = item.FoodItemId,
                        FoodName = item.FoodName,
                        ImageName = item.FoodImage,
                        ImageExists = exists,
                        ImageUrl = GetFoodImageUrl(item.FoodImage)
                    });
                }

                var totalItems = foodItems.Count;
                var itemsWithImages = imageStatus.Count(i => (bool)((dynamic)i).ImageExists);
                var itemsWithoutImages = totalItems - itemsWithImages;

                return Json(new
                {
                    success = true,
                    totalItems = totalItems,
                    itemsWithImages = itemsWithImages,
                    itemsWithoutImages = itemsWithoutImages,
                    imageStatus = imageStatus
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Test Coupon Creation

        // Create Test Coupons
        [AdminAuthorize]
        [HttpPost]
        public JsonResult CreateTestCoupons()
        {
            try
            {
                var couponService = new CouponService(_unitOfWork);
                var createdCoupons = new List<string>();

                // Create a few test coupons
                var testCoupons = new[]
                {
                    new { Code = "WELCOME10", Name = "Welcome Discount", Description = "10% off for new customers", Type = "Percentage", Value = 10m, MinOrder = 50m, MaxDiscount = 100m },
                    new { Code = "SAVE20", Name = "Save 20 Rupees", Description = "Flat ₹20 off on orders above ₹100", Type = "Fixed", Value = 20m, MinOrder = 100m, MaxDiscount = 20m },
                    new { Code = "BIGSAVE", Name = "Big Savings", Description = "15% off on orders above ₹200", Type = "Percentage", Value = 15m, MinOrder = 200m, MaxDiscount = 200m },
                    new { Code = "FIRSTORDER", Name = "First Order Special", Description = "₹50 off on your first order", Type = "Fixed", Value = 50m, MinOrder = 150m, MaxDiscount = 50m }
                };

                foreach (var coupon in testCoupons)
                {
                    try
                    {
                        var success = couponService.CreateCoupon(
                            coupon.Code,
                            coupon.Name,
                            coupon.Description,
                            coupon.Type,
                            coupon.Value,
                            coupon.MaxDiscount,
                            coupon.MinOrder,
                            null, // No usage limit
                            null, // No user limit
                            DateTime.Now,
                            DateTime.Now.AddMonths(3), // Valid for 3 months
                            1 // Created by admin user ID 1
                        );

                        if (success)
                        {
                            createdCoupons.Add(coupon.Code);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Skip if coupon already exists
                        if (!ex.Message.Contains("already exists"))
                        {
                            throw;
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    message = $"Created {createdCoupons.Count} test coupons successfully!",
                    coupons = createdCoupons
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion
    }
}

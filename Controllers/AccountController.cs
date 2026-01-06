using System;
using System.Linq;
using System.Web.Mvc;
using NammaVeeduRGCET.BLL;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Helpers;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.Controllers
{
    public class AccountController : BaseController
    {
        private readonly UserService _userService;

        public AccountController()
        {
            _userService = new UserService(_unitOfWork);
        }

        // GET: Account/Login
        public ActionResult Login(string returnUrl)
        {
            // If user is already logged in, redirect appropriately
            if (SessionHelper.IsUserLoggedIn())
            {
                if (SessionHelper.IsAdmin())
                    return RedirectToAction("Dashboard", "Admin");
                else
                    return RedirectToAction("Dashboard", "Customer");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.AuthenticateUser(model.Email, model.Password);
                
                if (user != null)
                {
                    SessionHelper.SetUserSession(user);
                    
                    // Redirect based on role
                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
                    else
                    {
                        // Load cart count for customer
                        var cartCount = _unitOfWork.CartItemRepository.Count(c => c.UserId == user.UserId);
                        SessionHelper.SetCartCount(cartCount);
                        
                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                            return Redirect(returnUrl);
                        else
                            return RedirectToAction("Dashboard", "Customer");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                }
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            if (SessionHelper.IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Test database connection first
                    if (!_userService.TestDatabaseConnection())
                    {
                        ModelState.AddModelError("", "Database connection failed. Please try again later.");
                        return View(model);
                    }

                    // Check if email already exists
                    if (_userService.GetUserByEmail(model.Email) != null)
                    {
                        ModelState.AddModelError("", "An account with this email already exists.");
                        return View(model);
                    }

                    var user = new User
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        Password = model.Password,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        Role = "Customer",
                        IsActive = true,
                        IsBlocked = false,
                        CreatedDate = DateTime.Now
                    };

                    if (_userService.RegisterUser(user))
                    {
                        TempData["SuccessMessage"] = "Registration successful! Please login to continue.";
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Registration failed. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred during registration: " + ex.Message);
                }
            }

            return View(model);
        }

        // GET: Account/Profile
        [AuthenticatedUser]
        public new ActionResult Profile()
        {
            var userId = SessionHelper.GetUserId();
            if (!userId.HasValue)
                return RedirectToAction("Login");

            var user = _userService.GetUserById(userId.Value);
            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }

        // POST: Account/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthenticatedUser]
        public new ActionResult Profile(User model)
        {
            var userId = SessionHelper.GetUserId();
            if (!userId.HasValue)
                return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                var user = _userService.GetUserById(userId.Value);
                if (user != null)
                {
                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.PhoneNumber = model.PhoneNumber;
                    user.Address = model.Address;

                    if (_userService.UpdateUser(user))
                    {
                        // Update session
                        SessionHelper.SetUserSession(user);
                        TempData["SuccessMessage"] = "Profile updated successfully!";
                        return RedirectToAction("Profile");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to update profile.");
                    }
                }
            }

            return View(model);
        }

        // GET: Account/ChangePassword
        [AuthenticatedUser]
        public ActionResult ChangePassword()
        {
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthenticatedUser]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            var userId = SessionHelper.GetUserId();
            if (!userId.HasValue)
                return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                if (_userService.ChangePassword(userId.Value, model.CurrentPassword, model.NewPassword))
                {
                    TempData["SuccessMessage"] = "Password changed successfully!";
                    return RedirectToAction("Profile");
                }
                else
                {
                    ModelState.AddModelError("", "Current password is incorrect.");
                }
            }

            return View(model);
        }

        // GET/POST: Account/Logout
        public ActionResult Logout()
        {
            try
            {
                // Clear user session
                SessionHelper.ClearUserSession();

                // Set success message
                TempData["SuccessMessage"] = "You have been logged out successfully.";

                // Redirect to home page
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                // If logout fails, still redirect to home
                TempData["InfoMessage"] = "Logout completed.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Account/AuthDebug
        public ActionResult AuthDebug()
        {
            // This method will automatically get ViewBag properties from BaseController
            return View();
        }

        // GET: Account/QuickAdminLogin (for testing only)
        public ActionResult QuickAdminLogin()
        {
            try
            {
                // Find admin user
                var adminUser = _unitOfWork.UserRepository.FirstOrDefault(u => u.Role == "Admin" && u.IsActive);

                if (adminUser != null)
                {
                    SessionHelper.SetUserSession(adminUser);
                    TempData["SuccessMessage"] = "Logged in as admin for testing";
                    return RedirectToAction("AuthDebug");
                }
                else
                {
                    TempData["ErrorMessage"] = "No admin user found in database";
                    return RedirectToAction("AuthDebug");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error during quick login: " + ex.Message;
                return RedirectToAction("AuthDebug");
            }
        }

        // GET: Account/TestDatabase
        public ActionResult TestDatabase()
        {
            // Add some basic info to help with testing
            ViewBag.DatabaseStatus = _userService.TestDatabaseConnection() ? "Connected" : "Disconnected";
            ViewBag.UserCount = 0;

            try
            {
                ViewBag.UserCount = _unitOfWork.UserRepository.Count();
                // Test LINQ methods to ensure they work
                var adminCount = _unitOfWork.UserRepository.Count(u => u.Role == "Admin");
                ViewBag.AdminCount = adminCount;
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseError = ex.Message;
            }

            return View();
        }

        // POST: Account/TestDatabaseConnection
        [HttpPost]
        public JsonResult TestDatabaseConnection()
        {
            try
            {
                bool isConnected = _userService.TestDatabaseConnection();
                return Json(new { success = isConnected, message = isConnected ? "Connected" : "Connection failed" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Account/TestUserCreation
        [HttpPost]
        public JsonResult TestUserCreation()
        {
            try
            {
                var testUser = new User
                {
                    FirstName = "Test",
                    LastName = "User",
                    Email = "test" + DateTime.Now.Ticks + "@test.com",
                    Password = "test123",
                    PhoneNumber = "1234567890",
                    Address = "Test Address",
                    Role = "Customer",
                    IsActive = true,
                    IsBlocked = false,
                    CreatedDate = DateTime.Now
                };

                if (_userService.RegisterUser(testUser))
                {
                    var savedUser = _userService.GetUserByEmail(testUser.Email);
                    return Json(new { success = true, userId = savedUser?.UserId, message = "User created successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to create user" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Account/ListUsers
        public JsonResult ListUsers()
        {
            try
            {
                var users = _unitOfWork.UserRepository.GetAll().Select(u => new {
                    u.UserId,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.Role,
                    u.CreatedDate,
                    u.IsActive
                }).ToList();

                return Json(new { success = true, users = users }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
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

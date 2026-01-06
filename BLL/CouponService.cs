using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class CouponService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public CouponService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public CouponService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Validate and apply coupon
        public dynamic ValidateAndApplyCoupon(string couponCode, int userId, decimal orderAmount)
        {
            try
            {
                var coupon = _unitOfWork.CouponRepository
                    .FirstOrDefault(c => c.CouponCode.ToUpper() == couponCode.ToUpper() && c.IsActive);

                if (coupon == null)
                {
                    return new { IsValid = false, Message = "Invalid coupon code" };
                }

                // Check if coupon is expired
                if (coupon.ValidUntil < DateTime.Now)
                {
                    return new { IsValid = false, Message = "Coupon has expired" };
                }

                // Check if coupon is not yet valid
                if (coupon.ValidFrom > DateTime.Now)
                {
                    return new { IsValid = false, Message = "Coupon is not yet valid" };
                }

                // Check minimum order amount
                if (orderAmount < coupon.MinimumOrderAmount)
                {
                    return new { IsValid = false, Message = $"Minimum order amount is ₹{coupon.MinimumOrderAmount}" };
                }

                // Check usage limit
                if (coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
                {
                    return new { IsValid = false, Message = "Coupon usage limit exceeded" };
                }

                // Check user usage limit
                if (coupon.UserLimit.HasValue)
                {
                    var userUsageCount = _unitOfWork.CouponUsageRepository
                        .Count(cu => cu.CouponId == coupon.CouponId && cu.UserId == userId);

                    if (userUsageCount >= coupon.UserLimit.Value)
                    {
                        return new { IsValid = false, Message = "You have already used this coupon maximum times" };
                    }
                }

                // Calculate discount
                decimal discountAmount = 0;
                if (coupon.DiscountType == "Percentage")
                {
                    discountAmount = (orderAmount * coupon.DiscountValue) / 100;
                    if (coupon.MaximumDiscount.HasValue && discountAmount > coupon.MaximumDiscount.Value)
                    {
                        discountAmount = coupon.MaximumDiscount.Value;
                    }
                }
                else if (coupon.DiscountType == "Fixed")
                {
                    discountAmount = coupon.DiscountValue;
                    if (discountAmount > orderAmount)
                    {
                        discountAmount = orderAmount;
                    }
                }

                return new
                {
                    IsValid = true,
                    Message = "Coupon applied successfully",
                    CouponId = coupon.CouponId,
                    CouponCode = coupon.CouponCode,
                    CouponName = coupon.CouponName,
                    DiscountAmount = discountAmount,
                    DiscountType = coupon.DiscountType,
                    DiscountValue = coupon.DiscountValue,
                    FinalAmount = orderAmount - discountAmount
                };
            }
            catch (Exception ex)
            {
                return new { IsValid = false, Message = "Error validating coupon: " + ex.Message };
            }
        }

        // Record coupon usage
        public bool RecordCouponUsage(int couponId, int userId, int orderId, decimal discountAmount)
        {
            try
            {
                var couponUsage = new CouponUsage
                {
                    CouponId = couponId,
                    UserId = userId,
                    OrderId = orderId,
                    DiscountAmount = discountAmount,
                    UsedDate = DateTime.Now
                };

                _unitOfWork.CouponUsageRepository.Insert(couponUsage);

                // Update coupon usage count
                var coupon = _unitOfWork.CouponRepository.GetById(couponId);
                if (coupon != null)
                {
                    coupon.UsageCount++;
                    _unitOfWork.CouponRepository.Update(coupon);
                }

                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error recording coupon usage: {ex.Message}");
            }
        }

        // Get available coupons for user
        public List<Coupon> GetAvailableCoupons(int userId, decimal? orderAmount = null)
        {
            try
            {
                var now = DateTime.Now;
                var coupons = _unitOfWork.CouponRepository
                    .Find(c => c.IsActive &&
                             c.ValidFrom <= now &&
                             c.ValidUntil >= now &&
                             (!c.UsageLimit.HasValue || c.UsageCount < c.UsageLimit.Value))
                    .ToList();

                // Filter by user usage limit
                var availableCoupons = new List<Coupon>();
                foreach (var coupon in coupons)
                {
                    if (coupon.UserLimit.HasValue)
                    {
                        var userUsageCount = _unitOfWork.CouponUsageRepository
                            .Count(cu => cu.CouponId == coupon.CouponId && cu.UserId == userId);

                        if (userUsageCount >= coupon.UserLimit.Value)
                            continue;
                    }

                    // Filter by minimum order amount if provided
                    if (orderAmount.HasValue && orderAmount.Value < coupon.MinimumOrderAmount)
                        continue;

                    availableCoupons.Add(coupon);
                }

                return availableCoupons.OrderBy(c => c.MinimumOrderAmount).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting available coupons: {ex.Message}");
            }
        }

        // Get user's coupon usage history
        public List<CouponUsage> GetUserCouponHistory(int userId, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                return _unitOfWork.CouponUsageRepository
                    .Find(cu => cu.UserId == userId)
                    .OrderByDescending(cu => cu.UsedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting user coupon history: {ex.Message}");
            }
        }

        // Admin: Create new coupon
        public bool CreateCoupon(string couponCode, string couponName, string description,
            string discountType, decimal discountValue, decimal? maximumDiscount,
            decimal minimumOrderAmount, int? usageLimit, int? userLimit,
            DateTime validFrom, DateTime validUntil, int createdBy)
        {
            try
            {
                // Use existing NammaVeeduRGCET database - no recreation needed
                // EnsureCouponTablesExist(); // Commented out to preserve existing data

                // Check if coupon code already exists
                var existingCoupon = _unitOfWork.CouponRepository
                    .FirstOrDefault(c => c.CouponCode.ToUpper() == couponCode.ToUpper());

                if (existingCoupon != null)
                {
                    throw new Exception("Coupon code already exists");
                }

                var coupon = new Coupon
                {
                    CouponCode = couponCode.ToUpper(),
                    CouponName = couponName,
                    Description = description,
                    DiscountType = discountType,
                    DiscountValue = discountValue,
                    MaximumDiscount = maximumDiscount,
                    MinimumOrderAmount = minimumOrderAmount,
                    UsageLimit = usageLimit,
                    UserLimit = userLimit,
                    ValidFrom = validFrom,
                    ValidUntil = validUntil,
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedDate = DateTime.Now
                };

                System.Diagnostics.Debug.WriteLine($"CouponService: Creating coupon with code: {couponCode}");

                _unitOfWork.CouponRepository.Insert(coupon);

                System.Diagnostics.Debug.WriteLine("CouponService: Coupon inserted, saving changes...");

                _unitOfWork.Save();

                System.Diagnostics.Debug.WriteLine("CouponService: Coupon created successfully");

                return true;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                var errorMessages = dbEx.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);
                var fullErrorMessage = string.Join("; ", errorMessages);
                System.Diagnostics.Debug.WriteLine($"CouponService: Validation error: {fullErrorMessage}");
                throw new Exception($"Validation error creating coupon: {fullErrorMessage}");
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbUpdateEx)
            {
                var innerMessage = dbUpdateEx.InnerException?.InnerException?.Message ?? dbUpdateEx.InnerException?.Message ?? dbUpdateEx.Message;
                System.Diagnostics.Debug.WriteLine($"CouponService: Database update error: {innerMessage}");
                throw new Exception($"Database error creating coupon: {innerMessage}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CouponService: General error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"CouponService: Inner exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Error creating coupon: {ex.Message}");
            }
        }

        // Admin: Get all coupons
        public List<Coupon> GetAllCoupons()
        {
            try
            {
                // Use existing NammaVeeduRGCET database - no recreation needed
                // EnsureCouponTablesExist(); // Commented out to preserve existing data

                return _unitOfWork.CouponRepository
                    .GetAll()
                    .OrderByDescending(c => c.CreatedDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all coupons: {ex.Message}");
            }
        }

        // Admin: Update coupon status
        public bool UpdateCouponStatus(int couponId, bool isActive)
        {
            try
            {
                var coupon = _unitOfWork.CouponRepository.GetById(couponId);
                if (coupon == null)
                {
                    throw new Exception("Coupon not found");
                }

                coupon.IsActive = isActive;
                _unitOfWork.CouponRepository.Update(coupon);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating coupon status: {ex.Message}");
            }
        }

        // Get coupon analytics
        public dynamic GetCouponAnalytics()
        {
            try
            {
                var totalCoupons = _unitOfWork.CouponRepository.Count();
                var activeCoupons = _unitOfWork.CouponRepository.Count(c => c.IsActive);
                var totalUsages = _unitOfWork.CouponUsageRepository.Count();
                var totalDiscountGiven = _unitOfWork.CouponUsageRepository.GetAll()
                    .Sum(cu => (decimal?)cu.DiscountAmount) ?? 0;

                var monthlyUsages = _unitOfWork.CouponUsageRepository
                    .Count(cu => cu.UsedDate >= DateTime.Now.AddDays(-30));

                var topCoupons = _unitOfWork.CouponUsageRepository
                    .GetAll()
                    .GroupBy(cu => cu.CouponId)
                    .Select(g => new
                    {
                        CouponCode = g.First().Coupon.CouponCode,
                        CouponName = g.First().Coupon.CouponName,
                        UsageCount = g.Count(),
                        TotalDiscount = g.Sum(cu => cu.DiscountAmount)
                    })
                    .OrderByDescending(x => x.UsageCount)
                    .Take(5)
                    .ToList();

                return new
                {
                    TotalCoupons = totalCoupons,
                    ActiveCoupons = activeCoupons,
                    TotalUsages = totalUsages,
                    TotalDiscountGiven = totalDiscountGiven,
                    MonthlyUsages = monthlyUsages,
                    TopCoupons = topCoupons
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting coupon analytics: {ex.Message}");
            }
        }

        // Test coupon database connection and tables
        public bool TestCouponDatabase()
        {
            try
            {
                EnsureCouponTablesExist();

                using (var context = new NammaVeeduRGCETContext())
                {
                    var couponCount = context.Coupons.Count();
                    var usageCount = context.CouponUsages.Count();

                    System.Diagnostics.Debug.WriteLine($"CouponService: Database test successful. Coupons: {couponCount}, Usages: {usageCount}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CouponService: Database test failed: {ex.Message}");
                return false;
            }
        }

        // Force recreate database with correct schema (for admin use)
        public bool RecreateDatabase()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    System.Diagnostics.Debug.WriteLine("CouponService: Force recreating database...");

                    // Delete existing database
                    if (context.Database.Exists())
                    {
                        context.Database.Delete();
                        System.Diagnostics.Debug.WriteLine("CouponService: Existing database deleted");
                    }

                    // Create new database with correct schema
                    context.Database.Create();
                    System.Diagnostics.Debug.WriteLine("CouponService: New database created");

                    // Run seed data
                    var initializer = new NammaVeeduRGCETInitializer();
                    initializer.InitializeDatabase(context);
                    System.Diagnostics.Debug.WriteLine("CouponService: Database seeded successfully");

                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CouponService: Error recreating database: {ex.Message}");
                return false;
            }
        }

        // Ensure coupon database tables exist
        private void EnsureCouponTablesExist()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Check if database exists
                    if (!context.Database.Exists())
                    {
                        System.Diagnostics.Debug.WriteLine("CouponService: Database does not exist, creating...");
                        context.Database.Create();

                        // Run seed data
                        var initializer = new NammaVeeduRGCETInitializer();
                        initializer.InitializeDatabase(context);

                        System.Diagnostics.Debug.WriteLine("CouponService: Database created and seeded successfully");
                    }
                    else
                    {
                        // Test if coupon tables exist and have correct schema
                        try
                        {
                            var couponCount = context.Coupons.Count();
                            var usageCount = context.CouponUsages.Count();
                            System.Diagnostics.Debug.WriteLine($"CouponService: Coupon tables exist. Coupons: {couponCount}, Usages: {usageCount}");
                        }
                        catch (Exception tableEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"CouponService: Coupon tables issue detected, recreating database. Error: {tableEx.Message}");

                            // Delete and recreate database if tables are missing or have schema issues
                            try
                            {
                                context.Database.Delete();
                                System.Diagnostics.Debug.WriteLine("CouponService: Old database deleted");
                            }
                            catch (Exception deleteEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"CouponService: Error deleting database: {deleteEx.Message}");
                            }

                            context.Database.Create();
                            System.Diagnostics.Debug.WriteLine("CouponService: New database created");

                            // Run seed data
                            var initializer = new NammaVeeduRGCETInitializer();
                            initializer.InitializeDatabase(context);

                            System.Diagnostics.Debug.WriteLine("CouponService: Database recreated with correct coupon table schema");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CouponService: Error ensuring coupon tables exist: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"CouponService: Inner exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Database initialization error: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

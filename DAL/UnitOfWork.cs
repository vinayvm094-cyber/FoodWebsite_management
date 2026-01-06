using System;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NammaVeeduRGCETContext _context;
        private IRepository<User> _userRepository;
        private IRepository<Category> _categoryRepository;
        private IRepository<FoodItem> _foodItemRepository;
        private IRepository<Order> _orderRepository;
        private IRepository<OrderItem> _orderItemRepository;
        private IRepository<CartItem> _cartItemRepository;
        private IRepository<Feedback> _feedbackRepository;
        private IRepository<Payment> paymentRepository;
        private IRepository<Discount> _discountRepository;
        private IRepository<SiteSetting> _siteSettingRepository;

        // New repositories for additional modules
        private IRepository<Wallet> walletRepository;
        private IRepository<WalletTransaction> walletTransactionRepository;
        private IRepository<WalletTopUp> walletTopUpRepository;
        private IRepository<OrderTracking> orderTrackingRepository;
        private IRepository<DeliveryBoy> deliveryBoyRepository;
        private IRepository<OrderDelivery> orderDeliveryRepository;
        private IRepository<ReferralProgram> referralProgramRepository;
        private IRepository<UserReferral> userReferralRepository;
        private IRepository<Coupon> couponRepository;
        private IRepository<CouponUsage> couponUsageRepository;
        private IRepository<UserFavorite> userFavoriteRepository;
        private IRepository<Notification> notificationRepository;
        private IRepository<AdminActivityLog> adminActivityLogRepository;
        private IRepository<Location> locationRepository;
        private IRepository<ThemeSettings> themeSettingsRepository;

        public UnitOfWork(NammaVeeduRGCETContext context)
        {
            _context = context;
        }

        public IRepository<User> UserRepository
        {
            get
            {
                if (_userRepository == null)
                    _userRepository = new Repository<User>(_context);
                return _userRepository;
            }
        }

        public IRepository<Category> CategoryRepository
        {
            get
            {
                if (_categoryRepository == null)
                    _categoryRepository = new Repository<Category>(_context);
                return _categoryRepository;
            }
        }

        public IRepository<FoodItem> FoodItemRepository
        {
            get
            {
                if (_foodItemRepository == null)
                    _foodItemRepository = new Repository<FoodItem>(_context);
                return _foodItemRepository;
            }
        }

        public IRepository<Order> OrderRepository
        {
            get
            {
                if (_orderRepository == null)
                    _orderRepository = new Repository<Order>(_context);
                return _orderRepository;
            }
        }

        public IRepository<OrderItem> OrderItemRepository
        {
            get
            {
                if (_orderItemRepository == null)
                    _orderItemRepository = new Repository<OrderItem>(_context);
                return _orderItemRepository;
            }
        }

        public IRepository<CartItem> CartItemRepository
        {
            get
            {
                if (_cartItemRepository == null)
                    _cartItemRepository = new Repository<CartItem>(_context);
                return _cartItemRepository;
            }
        }

        public IRepository<Feedback> FeedbackRepository
        {
            get
            {
                if (_feedbackRepository == null)
                    _feedbackRepository = new Repository<Feedback>(_context);
                return _feedbackRepository;
            }
        }

        public IRepository<Payment> PaymentRepository
        {
            get
            {
                if (paymentRepository == null)
                    paymentRepository = new Repository<Payment>(_context);
                return paymentRepository;
            }
        }

        public IRepository<Discount> DiscountRepository
        {
            get
            {
                if (_discountRepository == null)
                    _discountRepository = new Repository<Discount>(_context);
                return _discountRepository;
            }
        }

        public IRepository<SiteSetting> SiteSettingRepository
        {
            get
            {
                if (_siteSettingRepository == null)
                    _siteSettingRepository = new Repository<SiteSetting>(_context);
                return _siteSettingRepository;
            }
        }

        // Wallet System Repositories
        public IRepository<Wallet> WalletRepository
        {
            get
            {
                if (walletRepository == null)
                    walletRepository = new Repository<Wallet>(_context);
                return walletRepository;
            }
        }

        public IRepository<WalletTransaction> WalletTransactionRepository
        {
            get
            {
                if (walletTransactionRepository == null)
                    walletTransactionRepository = new Repository<WalletTransaction>(_context);
                return walletTransactionRepository;
            }
        }

        public IRepository<WalletTopUp> WalletTopUpRepository
        {
            get
            {
                if (walletTopUpRepository == null)
                    walletTopUpRepository = new Repository<WalletTopUp>(_context);
                return walletTopUpRepository;
            }
        }

        // Order Tracking & Delivery Repositories
        public IRepository<OrderTracking> OrderTrackingRepository
        {
            get
            {
                if (orderTrackingRepository == null)
                    orderTrackingRepository = new Repository<OrderTracking>(_context);
                return orderTrackingRepository;
            }
        }

        public IRepository<DeliveryBoy> DeliveryBoyRepository
        {
            get
            {
                if (deliveryBoyRepository == null)
                    deliveryBoyRepository = new Repository<DeliveryBoy>(_context);
                return deliveryBoyRepository;
            }
        }

        public IRepository<OrderDelivery> OrderDeliveryRepository
        {
            get
            {
                if (orderDeliveryRepository == null)
                    orderDeliveryRepository = new Repository<OrderDelivery>(_context);
                return orderDeliveryRepository;
            }
        }

        // Referral & Coupon Repositories
        public IRepository<ReferralProgram> ReferralProgramRepository
        {
            get
            {
                if (referralProgramRepository == null)
                    referralProgramRepository = new Repository<ReferralProgram>(_context);
                return referralProgramRepository;
            }
        }

        public IRepository<UserReferral> UserReferralRepository
        {
            get
            {
                if (userReferralRepository == null)
                    userReferralRepository = new Repository<UserReferral>(_context);
                return userReferralRepository;
            }
        }

        public IRepository<Coupon> CouponRepository
        {
            get
            {
                if (couponRepository == null)
                    couponRepository = new Repository<Coupon>(_context);
                return couponRepository;
            }
        }

        public IRepository<CouponUsage> CouponUsageRepository
        {
            get
            {
                if (couponUsageRepository == null)
                    couponUsageRepository = new Repository<CouponUsage>(_context);
                return couponUsageRepository;
            }
        }

        // Favorites & Notification Repositories
        public IRepository<UserFavorite> UserFavoriteRepository
        {
            get
            {
                if (userFavoriteRepository == null)
                    userFavoriteRepository = new Repository<UserFavorite>(_context);
                return userFavoriteRepository;
            }
        }

        public IRepository<Notification> NotificationRepository
        {
            get
            {
                if (notificationRepository == null)
                    notificationRepository = new Repository<Notification>(_context);
                return notificationRepository;
            }
        }

        // Admin & System Repositories
        public IRepository<AdminActivityLog> AdminActivityLogRepository
        {
            get
            {
                if (adminActivityLogRepository == null)
                    adminActivityLogRepository = new Repository<AdminActivityLog>(_context);
                return adminActivityLogRepository;
            }
        }

        public IRepository<Location> LocationRepository
        {
            get
            {
                if (locationRepository == null)
                    locationRepository = new Repository<Location>(_context);
                return locationRepository;
            }
        }

        public IRepository<ThemeSettings> ThemeSettingsRepository
        {
            get
            {
                if (themeSettingsRepository == null)
                    themeSettingsRepository = new Repository<ThemeSettings>(_context);
                return themeSettingsRepository;
            }
        }



        public void Save()
        {
            _context.SaveChanges();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}

using System;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.DAL
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> UserRepository { get; }
        IRepository<Category> CategoryRepository { get; }
        IRepository<FoodItem> FoodItemRepository { get; }
        IRepository<Order> OrderRepository { get; }
        IRepository<OrderItem> OrderItemRepository { get; }
        IRepository<CartItem> CartItemRepository { get; }
        IRepository<Feedback> FeedbackRepository { get; }
        IRepository<Payment> PaymentRepository { get; }
        IRepository<Discount> DiscountRepository { get; }
        IRepository<SiteSetting> SiteSettingRepository { get; }

        // Wallet System Repositories
        IRepository<Wallet> WalletRepository { get; }
        IRepository<WalletTransaction> WalletTransactionRepository { get; }
        IRepository<WalletTopUp> WalletTopUpRepository { get; }

        // Order Tracking Repositories
        IRepository<OrderTracking> OrderTrackingRepository { get; }
        IRepository<DeliveryBoy> DeliveryBoyRepository { get; }
        IRepository<OrderDelivery> OrderDeliveryRepository { get; }

        // Referral & Coupon Repositories
        IRepository<ReferralProgram> ReferralProgramRepository { get; }
        IRepository<UserReferral> UserReferralRepository { get; }
        IRepository<Coupon> CouponRepository { get; }
        IRepository<CouponUsage> CouponUsageRepository { get; }

        // Other New Repositories
        IRepository<UserFavorite> UserFavoriteRepository { get; }
        IRepository<Notification> NotificationRepository { get; }
        IRepository<AdminActivityLog> AdminActivityLogRepository { get; }
        IRepository<Location> LocationRepository { get; }
        IRepository<ThemeSettings> ThemeSettingsRepository { get; }

        void Save();
    }
}

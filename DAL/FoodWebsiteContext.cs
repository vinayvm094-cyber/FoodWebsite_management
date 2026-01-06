using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.DAL
{
    public class NammaVeeduRGCETContext : DbContext
    {
        public NammaVeeduRGCETContext() : base("DefaultConnection")
        {
            // Enable automatic database creation and seeding
            Database.SetInitializer(new NammaVeeduRGCETInitializer());
        }

        // DbSets for all entities
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }

        // Wallet System
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<WalletTopUp> WalletTopUps { get; set; }

        // Order Tracking & Delivery
        public DbSet<OrderTracking> OrderTrackings { get; set; }
        public DbSet<DeliveryBoy> DeliveryBoys { get; set; }
        public DbSet<OrderDelivery> OrderDeliveries { get; set; }

        // Referral & Coupons
        public DbSet<ReferralProgram> ReferralPrograms { get; set; }
        public DbSet<UserReferral> UserReferrals { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<CouponUsage> CouponUsages { get; set; }

        // Reviews & Ratings (commented out due to namespace issues)
        // public DbSet<Review> Reviews { get; set; }
        // public DbSet<ReviewHelpful> ReviewHelpfuls { get; set; }

        // Favorites & Notifications
        public DbSet<UserFavorite> UserFavorites { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // Admin & System
        public DbSet<AdminActivityLog> AdminActivityLogs { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<ThemeSettings> ThemeSettings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Remove pluralizing table name convention
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Configure User entity
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Configure Category entity
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.CategoryName)
                .IsUnique();

            // Configure FoodItem entity
            modelBuilder.Entity<FoodItem>()
                .HasRequired(f => f.Category)
                .WithMany(c => c.FoodItems)
                .HasForeignKey(f => f.CategoryId)
                .WillCascadeOnDelete(false);

            // Configure Order entity
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .WillCascadeOnDelete(false);

            // Configure OrderItem entity
            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.FoodItem)
                .WithMany(f => f.OrderItems)
                .HasForeignKey(oi => oi.FoodItemId)
                .WillCascadeOnDelete(false);

            // Configure CartItem entity
            modelBuilder.Entity<CartItem>()
                .HasRequired(ci => ci.User)
                .WithMany(u => u.CartItems)
                .HasForeignKey(ci => ci.UserId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<CartItem>()
                .HasRequired(ci => ci.FoodItem)
                .WithMany(f => f.CartItems)
                .HasForeignKey(ci => ci.FoodItemId)
                .WillCascadeOnDelete(false);

            // Configure Feedback entity
            modelBuilder.Entity<Feedback>()
                .HasRequired(f => f.User)
                .WithMany(u => u.Feedbacks)
                .HasForeignKey(f => f.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Feedback>()
                .HasOptional(f => f.FoodItem)
                .WithMany(fi => fi.Feedbacks)
                .HasForeignKey(f => f.FoodItemId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Feedback>()
                .HasOptional(f => f.Order)
                .WithMany()
                .HasForeignKey(f => f.OrderId)
                .WillCascadeOnDelete(false);

            // Configure Discount entity
            modelBuilder.Entity<Discount>()
                .HasIndex(d => d.DiscountCode)
                .IsUnique();

            // Configure decimal precision using HasPrecision (Entity Framework 6 approach)
            modelBuilder.Entity<FoodItem>()
                .Property(f => f.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<FoodItem>()
                .Property(f => f.DiscountPercentage)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TaxAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.DeliveryCharges)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.FinalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.TotalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Discount>()
                .Property(d => d.DiscountValue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Discount>()
                .Property(d => d.MinimumOrderAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Discount>()
                .Property(d => d.MaximumDiscountAmount)
                .HasPrecision(18, 2);

            // Configure Payment entity
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.Order)
                .WithMany()
                .HasForeignKey(p => p.OrderId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .WillCascadeOnDelete(false);

            // Configure decimal precision for new modules
            // Wallet System
            modelBuilder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WalletTransaction>()
                .Property(wt => wt.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WalletTransaction>()
                .Property(wt => wt.BalanceBefore)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WalletTransaction>()
                .Property(wt => wt.BalanceAfter)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WalletTopUp>()
                .Property(wtu => wtu.Amount)
                .HasPrecision(18, 2);

            // Location System
            modelBuilder.Entity<Location>()
                .Property(l => l.Latitude)
                .HasPrecision(11, 8);

            modelBuilder.Entity<Location>()
                .Property(l => l.Longitude)
                .HasPrecision(11, 8);

            modelBuilder.Entity<Location>()
                .Property(l => l.DeliveryRadius)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Location>()
                .Property(l => l.MinimumOrderAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Location>()
                .Property(l => l.DeliveryCharge)
                .HasPrecision(18, 2);

            // Coupon System
            modelBuilder.Entity<Coupon>()
                .Property(c => c.DiscountValue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Coupon>()
                .Property(c => c.MaximumDiscount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Coupon>()
                .Property(c => c.MinimumOrderAmount)
                .HasPrecision(18, 2);

            // Configure CouponUsage foreign key relationships to prevent cascade delete conflicts
            modelBuilder.Entity<CouponUsage>()
                .HasRequired(cu => cu.Coupon)
                .WithMany(c => c.CouponUsages)
                .HasForeignKey(cu => cu.CouponId)
                .WillCascadeOnDelete(false); // NO ACTION on delete

            modelBuilder.Entity<CouponUsage>()
                .HasRequired(cu => cu.User)
                .WithMany()
                .HasForeignKey(cu => cu.UserId)
                .WillCascadeOnDelete(false); // NO ACTION on delete

            modelBuilder.Entity<CouponUsage>()
                .HasRequired(cu => cu.Order)
                .WithMany()
                .HasForeignKey(cu => cu.OrderId)
                .WillCascadeOnDelete(false); // NO ACTION on delete

            modelBuilder.Entity<CouponUsage>()
                .Property(cu => cu.DiscountAmount)
                .HasPrecision(18, 2);

            // Configure Coupon's CreatedBy relationship to prevent cascade delete conflicts
            modelBuilder.Entity<Coupon>()
                .HasRequired(c => c.CreatedByUser)
                .WithMany()
                .HasForeignKey(c => c.CreatedBy)
                .WillCascadeOnDelete(false); // NO ACTION on delete

            // Configure UserReferral foreign key relationships to prevent cascade delete conflicts
            modelBuilder.Entity<UserReferral>()
                .HasRequired(ur => ur.Referrer)
                .WithMany()
                .HasForeignKey(ur => ur.ReferrerId)
                .WillCascadeOnDelete(false); // NO ACTION on delete

            modelBuilder.Entity<UserReferral>()
                .HasRequired(ur => ur.Referee)
                .WithMany()
                .HasForeignKey(ur => ur.RefereeId)
                .WillCascadeOnDelete(false); // NO ACTION on delete

            modelBuilder.Entity<UserReferral>()
                .HasRequired(ur => ur.Program)
                .WithMany(rp => rp.UserReferrals)
                .HasForeignKey(ur => ur.ProgramId)
                .WillCascadeOnDelete(false); // NO ACTION on delete

            // Configure other potential cascade delete conflicts

            // Order-related foreign keys
            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .WillCascadeOnDelete(true); // Keep cascade for OrderItems when Order is deleted

            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.FoodItem)
                .WithMany()
                .HasForeignKey(oi => oi.FoodItemId)
                .WillCascadeOnDelete(false); // NO ACTION - don't delete OrderItems when FoodItem is deleted

            // Review foreign keys (commented out due to namespace issues)
            // modelBuilder.Entity<Review>()
            //     .HasRequired(r => r.User)
            //     .WithMany()
            //     .HasForeignKey(r => r.UserId)
            //     .WillCascadeOnDelete(false); // NO ACTION - preserve reviews

            // modelBuilder.Entity<Review>()
            //     .HasRequired(r => r.FoodItem)
            //     .WithMany()
            //     .HasForeignKey(r => r.FoodItemId)
            //     .WillCascadeOnDelete(false); // NO ACTION - preserve reviews

            // modelBuilder.Entity<Review>()
            //     .HasRequired(r => r.Order)
            //     .WithMany()
            //     .HasForeignKey(r => r.OrderId)
            //     .WillCascadeOnDelete(false); // NO ACTION - preserve reviews

            // Wallet foreign keys
            modelBuilder.Entity<Wallet>()
                .HasRequired(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .WillCascadeOnDelete(false); // NO ACTION - preserve wallet data

            modelBuilder.Entity<WalletTransaction>()
                .HasRequired(wt => wt.Wallet)
                .WithMany(w => w.WalletTransactions)
                .HasForeignKey(wt => wt.WalletId)
                .WillCascadeOnDelete(true); // Keep cascade for transactions when wallet is deleted

            // Referral System
            modelBuilder.Entity<ReferralProgram>()
                .Property(rp => rp.ReferrerReward)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ReferralProgram>()
                .Property(rp => rp.RefereeReward)
                .HasPrecision(18, 2);

            // Delivery System
            modelBuilder.Entity<DeliveryBoy>()
                .Property(db => db.Rating)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }

        // Helper method to manually initialize database
        public static void InitializeDatabase()
        {
            using (var context = new NammaVeeduRGCETContext())
            {
                // This will create the database if it doesn't exist and run the seed method
                context.Database.Initialize(force: false);
            }
        }

        // Helper method to force recreate database (use with caution)
        public static void RecreateDatabase()
        {
            using (var context = new NammaVeeduRGCETContext())
            {
                if (context.Database.Exists())
                {
                    context.Database.Delete();
                }
                context.Database.Create();

                // Manually run seed
                var initializer = new NammaVeeduRGCETInitializer();
                initializer.InitializeDatabase(context);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.DAL
{
    public class NammaVeeduRGCETInitializer : CreateDatabaseIfNotExists<NammaVeeduRGCETContext>
    {
        protected override void Seed(NammaVeeduRGCETContext context)
        {
            // Create Admin User
            var adminUser = new User
            {
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@nammaveedu.rgcet.edu.in",
                Password = "admin123", // In production, this should be hashed
                PhoneNumber = "9876543210",
                Address = "Admin Office, Rajiv Gandhi College of Engineering and Technology",
                Role = "Admin",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            // Create Sample Customers
            var customers = new List<User>
            {
                new User
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@email.com",
                    Password = "customer123", // In production, this should be hashed
                    PhoneNumber = "9876543211",
                    Address = "123 Main Street, City, State - 12345",
                    Role = "Customer",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@email.com",
                    Password = "customer123", // In production, this should be hashed
                    PhoneNumber = "9876543212",
                    Address = "456 Oak Avenue, City, State - 12346",
                    Role = "Customer",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    FirstName = "Mike",
                    LastName = "Johnson",
                    Email = "mike.johnson@email.com",
                    Password = "customer123", // In production, this should be hashed
                    PhoneNumber = "9876543213",
                    Address = "789 Pine Road, City, State - 12347",
                    Role = "Customer",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                }
            };

            context.Users.Add(adminUser);
            context.Users.AddRange(customers);

            // Create Categories
            var categories = new List<Category>
            {
                new Category
                {
                    CategoryName = "Appetizers",
                    Description = "Delicious starters to begin your meal",
                    CategoryImage = "appetizers.jpg",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedDate = DateTime.Now
                },
                new Category
                {
                    CategoryName = "Main Course",
                    Description = "Hearty main dishes for a satisfying meal",
                    CategoryImage = "maincourse.jpg",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedDate = DateTime.Now
                },
                new Category
                {
                    CategoryName = "Desserts",
                    Description = "Sweet treats to end your meal perfectly",
                    CategoryImage = "desserts.jpg",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedDate = DateTime.Now
                },
                new Category
                {
                    CategoryName = "Beverages",
                    Description = "Refreshing drinks and beverages",
                    CategoryImage = "beverages.jpg",
                    IsActive = true,
                    DisplayOrder = 4,
                    CreatedDate = DateTime.Now
                },
                new Category
                {
                    CategoryName = "Pizza",
                    Description = "Delicious pizzas with various toppings",
                    CategoryImage = "pizza.jpg",
                    IsActive = true,
                    DisplayOrder = 5,
                    CreatedDate = DateTime.Now
                }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges(); // Save to get CategoryIds

            // Create Food Items
            var foodItems = new List<FoodItem>
            {
                // Appetizers
                new FoodItem
                {
                    FoodName = "Chicken Wings",
                    Description = "Crispy chicken wings with spicy sauce",
                    Price = 12.99m,
                    DiscountPercentage = 10,
                    CategoryId = categories[0].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = false,
                    IsSpicy = true,
                    PreparationTime = 15,
                    StockQuantity = 50,
                    Ingredients = "Chicken wings, spices, sauce",
                    NutritionalInfo = "Calories: 250, Protein: 20g, Fat: 15g",
                    FoodImage = "chicken-wings.jpg",
                    CreatedDate = DateTime.Now
                },
                new FoodItem
                {
                    FoodName = "Mozzarella Sticks",
                    Description = "Golden fried mozzarella cheese sticks",
                    Price = 8.99m,
                    CategoryId = categories[0].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = true,
                    IsSpicy = false,
                    PreparationTime = 10,
                    StockQuantity = 30,
                    Ingredients = "Mozzarella cheese, breadcrumbs, oil",
                    NutritionalInfo = "Calories: 180, Protein: 12g, Fat: 10g",
                    FoodImage = "mozzarella-sticks.jpg",
                    CreatedDate = DateTime.Now
                },
                // Main Course
                new FoodItem
                {
                    FoodName = "Grilled Chicken Breast",
                    Description = "Tender grilled chicken breast with herbs",
                    Price = 18.99m,
                    CategoryId = categories[1].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = false,
                    IsSpicy = false,
                    PreparationTime = 25,
                    StockQuantity = 25,
                    Ingredients = "Chicken breast, herbs, olive oil",
                    NutritionalInfo = "Calories: 350, Protein: 35g, Fat: 8g",
                    FoodImage = "grilled-chicken.jpg",
                    CreatedDate = DateTime.Now
                },
                new FoodItem
                {
                    FoodName = "Vegetable Pasta",
                    Description = "Fresh pasta with seasonal vegetables",
                    Price = 14.99m,
                    DiscountPercentage = 15,
                    CategoryId = categories[1].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = true,
                    IsSpicy = false,
                    PreparationTime = 20,
                    StockQuantity = 40,
                    Ingredients = "Pasta, vegetables, olive oil, herbs",
                    NutritionalInfo = "Calories: 280, Protein: 8g, Fat: 5g",
                    FoodImage = "vegetable-pasta.jpg",
                    CreatedDate = DateTime.Now
                },
                // Pizza
                new FoodItem
                {
                    FoodName = "Margherita Pizza",
                    Description = "Classic pizza with tomato, mozzarella, and basil",
                    Price = 16.99m,
                    CategoryId = categories[4].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = true,
                    IsSpicy = false,
                    PreparationTime = 18,
                    StockQuantity = 20,
                    Ingredients = "Pizza dough, tomato sauce, mozzarella, basil",
                    NutritionalInfo = "Calories: 320, Protein: 15g, Fat: 12g",
                    FoodImage = "margherita-pizza.jpg",
                    CreatedDate = DateTime.Now
                },
                new FoodItem
                {
                    FoodName = "Pepperoni Pizza",
                    Description = "Delicious pizza topped with pepperoni",
                    Price = 19.99m,
                    CategoryId = categories[4].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = false,
                    IsSpicy = true,
                    PreparationTime = 18,
                    StockQuantity = 15,
                    Ingredients = "Pizza dough, tomato sauce, mozzarella, pepperoni",
                    NutritionalInfo = "Calories: 380, Protein: 18g, Fat: 16g",
                    FoodImage = "pepperoni-pizza.jpg",
                    CreatedDate = DateTime.Now
                },
                // Desserts
                new FoodItem
                {
                    FoodName = "Chocolate Cake",
                    Description = "Rich chocolate cake with chocolate frosting",
                    Price = 6.99m,
                    CategoryId = categories[2].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = true,
                    IsSpicy = false,
                    PreparationTime = 5,
                    StockQuantity = 12,
                    Ingredients = "Chocolate, flour, sugar, eggs, butter",
                    NutritionalInfo = "Calories: 450, Protein: 6g, Fat: 20g",
                    FoodImage = "chocolate-cake.jpg",
                    CreatedDate = DateTime.Now
                },
                new FoodItem
                {
                    FoodName = "Ice Cream Sundae",
                    Description = "Vanilla ice cream with chocolate sauce and nuts",
                    Price = 5.99m,
                    CategoryId = categories[2].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = true,
                    IsSpicy = false,
                    PreparationTime = 3,
                    StockQuantity = 25,
                    Ingredients = "Vanilla ice cream, chocolate sauce, nuts",
                    NutritionalInfo = "Calories: 280, Protein: 4g, Fat: 12g",
                    FoodImage = "ice-cream-sundae.jpg",
                    CreatedDate = DateTime.Now
                },
                // Beverages
                new FoodItem
                {
                    FoodName = "Fresh Orange Juice",
                    Description = "Freshly squeezed orange juice",
                    Price = 4.99m,
                    CategoryId = categories[3].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = true,
                    IsSpicy = false,
                    PreparationTime = 2,
                    StockQuantity = 50,
                    Ingredients = "Fresh oranges",
                    NutritionalInfo = "Calories: 110, Protein: 2g, Fat: 0g",
                    FoodImage = "orange-juice.jpg",
                    CreatedDate = DateTime.Now
                },
                new FoodItem
                {
                    FoodName = "Coffee",
                    Description = "Freshly brewed coffee",
                    Price = 2.99m,
                    CategoryId = categories[3].CategoryId,
                    IsAvailable = true,
                    IsVegetarian = true,
                    IsSpicy = false,
                    PreparationTime = 3,
                    StockQuantity = 100,
                    Ingredients = "Coffee beans, water",
                    NutritionalInfo = "Calories: 5, Protein: 0g, Fat: 0g",
                    FoodImage = "coffee.jpg",
                    CreatedDate = DateTime.Now
                }
            };

            context.FoodItems.AddRange(foodItems);
            context.SaveChanges();

            // Create Sample Discounts
            var discounts = new List<Discount>
            {
                new Discount
                {
                    DiscountName = "Welcome Offer",
                    DiscountCode = "WELCOME10",
                    Description = "10% off on first order",
                    DiscountType = "Percentage",
                    DiscountValue = 10,
                    MinimumOrderAmount = 20,
                    MaximumDiscountAmount = 50,
                    UsageLimit = 100,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(3),
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Discount
                {
                    DiscountName = "Free Delivery",
                    DiscountCode = "FREEDEL",
                    Description = "Free delivery on orders above $30",
                    DiscountType = "FixedAmount",
                    DiscountValue = 5,
                    MinimumOrderAmount = 30,
                    UsageLimit = 0,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(6),
                    IsActive = true,
                    CreatedDate = DateTime.Now
                }
            };

            context.Discounts.AddRange(discounts);

            // Create Site Settings
            var siteSettings = new List<SiteSetting>
            {
                new SiteSetting
                {
                    SettingKey = "SiteName",
                    SettingValue = "Namma Veedu RGCET",
                    SettingDescription = "Name of the website",
                    SettingCategory = "General"
                },
                new SiteSetting
                {
                    SettingKey = "SiteTagline",
                    SettingValue = "Experience the best of South Indian flavors and mouth-watering fast food, made with traditional recipes, fresh ingredients, and home-style cooking — delivered straight to your doorstep",
                    SettingDescription = "Website tagline",
                    SettingCategory = "General"
                },
                new SiteSetting
                {
                    SettingKey = "ContactEmail",
                    SettingValue = "vfire71@gmail.com",
                    SettingDescription = "Contact email address",
                    SettingCategory = "Contact"
                },
                new SiteSetting
                {
                    SettingKey = "ContactPhone",
                    SettingValue = "+91-9876543210",
                    SettingDescription = "Contact phone number",
                    SettingCategory = "Contact"
                },
                new SiteSetting
                {
                    SettingKey = "DeliveryCharges",
                    SettingValue = "5.00",
                    SettingDescription = "Standard delivery charges",
                    SettingCategory = "Pricing"
                },
                new SiteSetting
                {
                    SettingKey = "TaxPercentage",
                    SettingValue = "8.5",
                    SettingDescription = "Tax percentage on orders",
                    SettingCategory = "Pricing"
                },
                new SiteSetting
                {
                    SettingKey = "MinOrderAmount",
                    SettingValue = "10.00",
                    SettingDescription = "Minimum order amount",
                    SettingCategory = "Pricing"
                },
                new SiteSetting
                {
                    SettingKey = "FacebookUrl",
                    SettingValue = "https://facebook.com/nammaveedu.rgcet",
                    SettingDescription = "Facebook page URL",
                    SettingCategory = "Social"
                },
                new SiteSetting
                {
                    SettingKey = "TwitterUrl",
                    SettingValue = "https://twitter.com/nammaveedu_rgcet",
                    SettingDescription = "Twitter page URL",
                    SettingCategory = "Social"
                },
                new SiteSetting
                {
                    SettingKey = "InstagramUrl",
                    SettingValue = "https://instagram.com/nammaveedu.rgcet",
                    SettingDescription = "Instagram page URL",
                    SettingCategory = "Social"
                }
            };

            context.SiteSettings.AddRange(siteSettings);
            context.SaveChanges();

            // Initialize Wallet System for existing users
            InitializeWalletSystem(context);

            // Initialize Referral System
            InitializeReferralSystem(context);
        }

        private void InitializeWalletSystem(NammaVeeduRGCETContext context)
        {
            try
            {
                // Get all users who don't have wallets yet
                var usersWithoutWallets = context.Users
                    .Where(u => u.Role == "Customer" && u.IsActive)
                    .Where(u => !context.Wallets.Any(w => w.UserId == u.UserId))
                    .ToList();

                foreach (var user in usersWithoutWallets)
                {
                    // Create wallet for each customer
                    var wallet = new Wallet
                    {
                        UserId = user.UserId,
                        Balance = 0.00m,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    context.Wallets.Add(wallet);
                }

                // Create sample wallet transactions for demo purposes
                if (usersWithoutWallets.Any())
                {
                    context.SaveChanges(); // Save wallets first to get IDs

                    // Add sample top-up for first customer
                    var firstCustomer = usersWithoutWallets.FirstOrDefault();
                    if (firstCustomer != null)
                    {
                        var wallet = context.Wallets.FirstOrDefault(w => w.UserId == firstCustomer.UserId);
                        if (wallet != null)
                        {
                            // Add welcome bonus
                            var welcomeTransaction = new WalletTransaction
                            {
                                WalletId = wallet.WalletId,
                                TransactionType = "Credit",
                                Amount = 100.00m,
                                Description = "Welcome Bonus",
                                ReferenceType = "Bonus",
                                BalanceBefore = 0.00m,
                                BalanceAfter = 100.00m,
                                TransactionDate = DateTime.Now,
                                Status = "Completed"
                            };

                            wallet.Balance = 100.00m;
                            wallet.UpdatedDate = DateTime.Now;

                            context.WalletTransactions.Add(welcomeTransaction);
                        }
                    }
                }

                context.SaveChanges();
                System.Diagnostics.Debug.WriteLine($"Wallet system initialized for {usersWithoutWallets.Count} users");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing wallet system: {ex.Message}");
                // Don't throw here to avoid breaking the entire seed process
            }
        }

        private void InitializeReferralSystem(NammaVeeduRGCETContext context)
        {
            try
            {
                // Check if referral programs already exist
                if (context.ReferralPrograms.Any())
                {
                    System.Diagnostics.Debug.WriteLine("Referral programs already exist, skipping initialization");
                    return;
                }

                // Create default referral program
                var defaultProgram = new ReferralProgram
                {
                    ProgramName = "Welcome Referral Program",
                    ReferrerReward = 50.00m,
                    RefereeReward = 25.00m,
                    RewardType = "Wallet",
                    MinimumOrderAmount = 100.00m,
                    MaximumReferrals = null, // No limit
                    ValidFrom = DateTime.Now,
                    ValidUntil = DateTime.Now.AddYears(1),
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };

                context.ReferralPrograms.Add(defaultProgram);

                // Create sample referral for demo purposes
                var customers = context.Users.Where(u => u.Role == "Customer" && u.IsActive).ToList();
                if (customers.Count >= 2)
                {
                    context.SaveChanges(); // Save program first to get ID

                    var referrer = customers.First();
                    var referee = customers.Skip(1).First();

                    var sampleReferral = new UserReferral
                    {
                        ReferrerId = referrer.UserId,
                        RefereeId = referee.UserId,
                        ReferralCode = $"REF{referrer.UserId:D4}",
                        ProgramId = defaultProgram.ProgramId,
                        Status = "Completed",
                        ReferrerRewardGiven = true,
                        RefereeRewardGiven = true,
                        FirstOrderDate = DateTime.Now.AddDays(-10),
                        CreatedDate = DateTime.Now.AddDays(-15),
                        CompletedDate = DateTime.Now.AddDays(-5)
                    };

                    context.UserReferrals.Add(sampleReferral);
                }

                context.SaveChanges();
                System.Diagnostics.Debug.WriteLine("Referral system initialized successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing referral system: {ex.Message}");
                // Don't throw here to avoid breaking the entire seed process
            }
        }
    }
}

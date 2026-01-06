using System;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;

namespace NammaVeeduRGCET.Helpers
{
    public static class DatabaseHelper
    {
        /// <summary>
        /// Ensures the database and all tables are properly created
        /// </summary>
        public static bool EnsureDatabaseExists()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Check if database exists
                    if (!context.Database.Exists())
                    {
                        System.Diagnostics.Debug.WriteLine("DatabaseHelper: Database does not exist, creating...");
                        context.Database.Create();
                        System.Diagnostics.Debug.WriteLine("DatabaseHelper: Database created successfully");
                    }
                    else
                    {
                        // Ensure all tables exist by initializing
                        context.Database.Initialize(force: false);
                        System.Diagnostics.Debug.WriteLine("DatabaseHelper: Database initialized successfully");
                    }

                    // Test basic connectivity
                    var userCount = context.Users.Count();
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Database connection test successful. User count: {userCount}");

                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Error ensuring database exists: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        /// <summary>
        /// Tests if wallet tables exist and are accessible
        /// </summary>
        public static bool TestWalletTablesExist()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Try to access wallet tables
                    var walletCount = context.Wallets.Count();
                    var transactionCount = context.WalletTransactions.Count();
                    var topUpCount = context.WalletTopUps.Count();

                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Wallet tables test successful. Wallets: {walletCount}, Transactions: {transactionCount}, TopUps: {topUpCount}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Wallet tables test failed: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        /// <summary>
        /// Tests if referral tables exist and are accessible
        /// </summary>
        public static bool TestReferralTablesExist()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Try to access referral tables
                    var programCount = context.ReferralPrograms.Count();
                    var referralCount = context.UserReferrals.Count();

                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Referral tables test successful. Programs: {programCount}, Referrals: {referralCount}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Referral tables test failed: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        /// <summary>
        /// Gets database connection status information
        /// </summary>
        public static string GetDatabaseStatus()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    var exists = context.Database.Exists();
                    if (!exists)
                    {
                        return "Database does not exist";
                    }

                    // Test basic connectivity
                    var userCount = context.Users.Count();

                    // Test wallet tables
                    var walletTablesExist = TestWalletTablesExist();

                    // Test referral tables
                    var referralTablesExist = TestReferralTablesExist();

                    return $"Database: Connected, Users: {userCount}, Wallet System: {(walletTablesExist ? "Available" : "Not Available")}, Referral System: {(referralTablesExist ? "Available" : "Not Available")}";
                }
            }
            catch (Exception ex)
            {
                return $"Database Error: {ex.Message}";
            }
        }

        /// <summary>
        /// Recreates the database (use with caution - will delete all data)
        /// </summary>
        public static bool RecreateDatabase()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    if (context.Database.Exists())
                    {
                        System.Diagnostics.Debug.WriteLine("DatabaseHelper: Deleting existing database...");
                        context.Database.Delete();
                    }

                    System.Diagnostics.Debug.WriteLine("DatabaseHelper: Creating new database...");
                    context.Database.Create();

                    // Run seed data
                    var initializer = new NammaVeeduRGCETInitializer();
                    initializer.InitializeDatabase(context);

                    System.Diagnostics.Debug.WriteLine("DatabaseHelper: Database recreated successfully");
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Error recreating database: {ex.Message}");
                return false;
            }
        }
    }
}

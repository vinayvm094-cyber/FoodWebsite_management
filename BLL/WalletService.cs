using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class WalletService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public WalletService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public WalletService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get or Create Wallet for User
        public Wallet GetOrCreateWallet(int userId)
        {
            try
            {
                // Use existing NammaVeeduRGCET database - no recreation needed
                // EnsureDatabaseTablesExist(); // Commented out to preserve existing data

                var wallet = _unitOfWork.WalletRepository.FirstOrDefault(w => w.UserId == userId && w.IsActive);

                if (wallet == null)
                {
                    wallet = new Wallet
                    {
                        UserId = userId,
                        Balance = 0.00m,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    _unitOfWork.WalletRepository.Insert(wallet);
                    _unitOfWork.Save();
                }

                return wallet;
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException ex)
            {
                // Handle case where Wallet tables don't exist
                if (ex.InnerException?.Message?.Contains("Invalid object name") == true)
                {
                    System.Diagnostics.Debug.WriteLine("WalletService: Wallet tables do not exist in database");
                    throw new Exception("Wallet system is not properly initialized. Please contact administrator.");
                }
                System.Diagnostics.Debug.WriteLine($"WalletService: Entity command execution error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"WalletService: Inner exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WalletService: General error: {ex.Message}");
                throw new Exception($"Error getting/creating wallet: {ex.Message}");
            }
        }

        // Ensure database tables exist
        private void EnsureDatabaseTablesExist()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Check if database exists
                    if (!context.Database.Exists())
                    {
                        System.Diagnostics.Debug.WriteLine("WalletService: Database does not exist, creating...");
                        context.Database.Create();

                        // Run seed data
                        var initializer = new NammaVeeduRGCETInitializer();
                        initializer.InitializeDatabase(context);

                        System.Diagnostics.Debug.WriteLine("WalletService: Database created and seeded successfully");
                    }
                    else
                    {
                        // Test if wallet tables exist by trying to access them
                        try
                        {
                            var walletCount = context.Wallets.Count();
                            System.Diagnostics.Debug.WriteLine($"WalletService: Wallet tables accessible, count: {walletCount}");
                        }
                        catch (Exception)
                        {
                            // Wallet tables don't exist, initialize them
                            System.Diagnostics.Debug.WriteLine("WalletService: Wallet tables don't exist, initializing...");
                            context.Database.Initialize(force: false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WalletService: Error ensuring database tables exist: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"WalletService: Inner exception: {ex.InnerException.Message}");
                }
                // Don't throw here, let the main operation continue and handle the error there
            }
        }

        // Get Wallet Balance
        public decimal GetWalletBalance(int userId)
        {
            try
            {
                var wallet = GetOrCreateWallet(userId);
                return wallet?.Balance ?? 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WalletService: Error getting wallet balance: {ex.Message}");
                // Return 0 instead of throwing to prevent crashes
                return 0;
            }
        }

        // Add Money to Wallet
        public bool AddMoney(int userId, decimal amount, string description = "Wallet Top-up", string referenceType = "TopUp", int? referenceId = null)
        {
            try
            {
                var wallet = GetOrCreateWallet(userId);
                var balanceBefore = wallet.Balance;
                var balanceAfter = balanceBefore + amount;

                // Create transaction record
                var transaction = new WalletTransaction
                {
                    WalletId = wallet.WalletId,
                    TransactionType = "Credit",
                    Amount = amount,
                    Description = description,
                    ReferenceType = referenceType,
                    ReferenceId = referenceId,
                    BalanceBefore = balanceBefore,
                    BalanceAfter = balanceAfter,
                    TransactionDate = DateTime.Now,
                    Status = "Completed"
                };

                // Update wallet balance
                wallet.Balance = balanceAfter;
                wallet.UpdatedDate = DateTime.Now;

                _unitOfWork.WalletTransactionRepository.Insert(transaction);
                _unitOfWork.WalletRepository.Update(wallet);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding money to wallet: {ex.Message}");
            }
        }

        // Deduct Money from Wallet
        public bool DeductMoney(int userId, decimal amount, string description = "Payment", string referenceType = "Order", int? referenceId = null)
        {
            try
            {
                var wallet = GetOrCreateWallet(userId);
                
                if (wallet.Balance < amount)
                {
                    throw new Exception("Insufficient wallet balance");
                }

                var balanceBefore = wallet.Balance;
                var balanceAfter = balanceBefore - amount;

                // Create transaction record
                var transaction = new WalletTransaction
                {
                    WalletId = wallet.WalletId,
                    TransactionType = "Debit",
                    Amount = amount,
                    Description = description,
                    ReferenceType = referenceType,
                    ReferenceId = referenceId,
                    BalanceBefore = balanceBefore,
                    BalanceAfter = balanceAfter,
                    TransactionDate = DateTime.Now,
                    Status = "Completed"
                };

                // Update wallet balance
                wallet.Balance = balanceAfter;
                wallet.UpdatedDate = DateTime.Now;

                _unitOfWork.WalletTransactionRepository.Insert(transaction);
                _unitOfWork.WalletRepository.Update(wallet);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deducting money from wallet: {ex.Message}");
            }
        }

        // Get Wallet Transactions
        public List<WalletTransaction> GetWalletTransactions(int userId, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var wallet = GetOrCreateWallet(userId);
                
                return _unitOfWork.WalletTransactionRepository
                    .Find(wt => wt.WalletId == wallet.WalletId)
                    .OrderByDescending(wt => wt.TransactionDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting wallet transactions: {ex.Message}");
            }
        }

        // Process Wallet Top-up
        public bool ProcessTopUp(int userId, decimal amount, string paymentMethod, string paymentReference)
        {
            try
            {
                // Create top-up record
                var topUp = new WalletTopUp
                {
                    UserId = userId,
                    Amount = amount,
                    PaymentMethod = paymentMethod,
                    PaymentReference = paymentReference,
                    Status = "Completed",
                    CreatedDate = DateTime.Now,
                    CompletedDate = DateTime.Now
                };

                _unitOfWork.WalletTopUpRepository.Insert(topUp);
                
                // Add money to wallet
                var success = AddMoney(userId, amount, $"Top-up via {paymentMethod}", "TopUp", topUp.TopUpId);
                
                if (success)
                {
                    _unitOfWork.Save();
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error processing wallet top-up: {ex.Message}");
            }
        }

        // Check if user can pay from wallet
        public bool CanPayFromWallet(int userId, decimal amount)
        {
            try
            {
                var balance = GetWalletBalance(userId);
                return balance >= amount;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking wallet payment capability: {ex.Message}");
            }
        }

        // Get Wallet Summary
        public WalletSummary GetWalletSummary(int userId)
        {
            try
            {
                var wallet = GetOrCreateWallet(userId);
                var recentTransactions = GetWalletTransactions(userId, 1, 5);

                var totalCredits = _unitOfWork.WalletTransactionRepository
                    .Find(wt => wt.WalletId == wallet.WalletId && wt.TransactionType == "Credit")
                    .Sum(wt => (decimal?)wt.Amount) ?? 0;

                var totalDebits = _unitOfWork.WalletTransactionRepository
                    .Find(wt => wt.WalletId == wallet.WalletId && wt.TransactionType == "Debit")
                    .Sum(wt => (decimal?)wt.Amount) ?? 0;

                return new WalletSummary
                {
                    Balance = wallet.Balance,
                    TotalCredits = totalCredits,
                    TotalDebits = totalDebits,
                    RecentTransactions = recentTransactions.ToList(),
                    WalletCreatedDate = wallet.CreatedDate
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WalletService: Error getting wallet summary: {ex.Message}");

                // Return a default wallet summary instead of throwing
                return new WalletSummary
                {
                    Balance = 0,
                    TotalCredits = 0,
                    TotalDebits = 0,
                    RecentTransactions = new List<WalletTransaction>(),
                    WalletCreatedDate = DateTime.Now
                };
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class ReferralService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly WalletService _walletService;

        public ReferralService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
            _walletService = new WalletService(_unitOfWork);
        }

        public ReferralService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _walletService = new WalletService(unitOfWork);
        }

        // Generate unique referral code for user
        public string GenerateReferralCode(int userId)
        {
            try
            {
                var user = _unitOfWork.UserRepository.GetById(userId);
                if (user == null) return null;

                // Create referral code based on user name and ID
                var code = (user.FirstName.Substring(0, Math.Min(3, user.FirstName.Length)) + 
                           user.UserId.ToString()).ToUpper();
                
                // Ensure uniqueness
                var existingCode = _unitOfWork.UserReferralRepository
                    .FirstOrDefault(ur => ur.ReferralCode == code);

                if (existingCode != null)
                {
                    code += DateTime.Now.Ticks.ToString().Substring(0, 3);
                }

                return code;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating referral code: {ex.Message}");
            }
        }

        // Create referral when new user registers with referral code
        public bool ProcessReferral(int refereeId, string referralCode)
        {
            try
            {
                // Find active referral program
                var program = _unitOfWork.ReferralProgramRepository
                    .FirstOrDefault(rp => rp.IsActive &&
                              rp.ValidFrom <= DateTime.Now &&
                              (rp.ValidUntil == null || rp.ValidUntil >= DateTime.Now));

                if (program == null)
                {
                    throw new Exception("No active referral program found");
                }

                // Find referrer by checking if any user has this as their referral code pattern
                // For simplicity, we'll assume referral codes are stored in user profiles
                // In a real implementation, you might have a separate referral codes table
                
                // For now, let's create a referral record and handle rewards later
                var referral = new UserReferral
                {
                    RefereeId = refereeId,
                    ReferralCode = referralCode,
                    ProgramId = program.ProgramId,
                    Status = "Pending",
                    CreatedDate = DateTime.Now
                };

                // Try to find referrer (this is a simplified approach)
                // In production, you'd have a proper referral code mapping
                var potentialReferrers = _unitOfWork.UserRepository
                    .Find(u => u.IsActive && u.UserId != refereeId)
                    .ToList();

                foreach (var user in potentialReferrers)
                {
                    var userCode = GenerateReferralCode(user.UserId);
                    if (userCode == referralCode)
                    {
                        referral.ReferrerId = user.UserId;
                        break;
                    }
                }

                if (referral.ReferrerId == 0)
                {
                    throw new Exception("Invalid referral code");
                }

                _unitOfWork.UserReferralRepository.Insert(referral);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error processing referral: {ex.Message}");
            }
        }

        // Process referral rewards when referee places first order
        public bool ProcessReferralRewards(int refereeId, int orderId)
        {
            try
            {
                var referral = _unitOfWork.UserReferralRepository
                    .FirstOrDefault(ur => ur.RefereeId == refereeId && ur.Status == "Pending");

                if (referral == null) return false;

                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order == null || order.TotalAmount < referral.Program.MinimumOrderAmount)
                {
                    return false; // Order doesn't meet minimum amount requirement
                }

                // Give reward to referrer
                if (!referral.ReferrerRewardGiven && referral.Program.ReferrerReward > 0)
                {
                    if (referral.Program.RewardType == "Wallet")
                    {
                        _walletService.AddMoney(referral.ReferrerId, referral.Program.ReferrerReward,
                            $"Referral reward for inviting user #{refereeId}", "Referral", referral.ReferralId);
                    }
                    referral.ReferrerRewardGiven = true;
                }

                // Give reward to referee
                if (!referral.RefereeRewardGiven && referral.Program.RefereeReward > 0)
                {
                    if (referral.Program.RewardType == "Wallet")
                    {
                        _walletService.AddMoney(refereeId, referral.Program.RefereeReward,
                            $"Welcome bonus for using referral code {referral.ReferralCode}", "Referral", referral.ReferralId);
                    }
                    referral.RefereeRewardGiven = true;
                }

                // Update referral status
                referral.Status = "Completed";
                referral.FirstOrderDate = order.OrderDate;
                referral.CompletedDate = DateTime.Now;

                _unitOfWork.UserReferralRepository.Update(referral);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error processing referral rewards: {ex.Message}");
            }
        }

        // Get user's referral statistics
        public dynamic GetUserReferralStats(int userId)
        {
            try
            {
                // First, ensure database tables exist
                EnsureReferralTablesExist();

                var referralsGiven = _unitOfWork.UserReferralRepository
                    .Find(ur => ur.ReferrerId == userId)
                    .ToList();

                var completedReferrals = referralsGiven.Where(r => r.Status == "Completed").ToList();
                var pendingReferrals = referralsGiven.Where(r => r.Status == "Pending").ToList();

                var totalRewardsEarned = completedReferrals
                    .Where(r => r.ReferrerRewardGiven)
                    .Sum(r => r.Program?.ReferrerReward ?? 0);

                var userReferralCode = GenerateReferralCode(userId);

                return new
                {
                    ReferralCode = userReferralCode,
                    TotalReferrals = referralsGiven.Count,
                    CompletedReferrals = completedReferrals.Count,
                    PendingReferrals = pendingReferrals.Count,
                    TotalRewardsEarned = totalRewardsEarned,
                    RecentReferrals = completedReferrals
                        .OrderByDescending(r => r.CompletedDate)
                        .Take(5)
                        .Select(r => new
                        {
                            RefereeId = r.RefereeId,
                            RefereeName = r.Referee?.FirstName + " " + r.Referee?.LastName,
                            CompletedDate = r.CompletedDate,
                            RewardEarned = r.Program?.ReferrerReward ?? 0
                        })
                        .ToList()
                };
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException ex)
            {
                // Handle case where Referral tables don't exist
                if (ex.InnerException?.Message?.Contains("Invalid object name") == true)
                {
                    System.Diagnostics.Debug.WriteLine("ReferralService: Referral tables do not exist in database");
                    throw new Exception("Referral system is not properly initialized. Please contact administrator.");
                }
                System.Diagnostics.Debug.WriteLine($"ReferralService: Entity command execution error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"ReferralService: Inner exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ReferralService: General error: {ex.Message}");
                throw new Exception($"Error getting referral stats: {ex.Message}");
            }
        }

        // Ensure referral database tables exist
        private void EnsureReferralTablesExist()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Check if database exists
                    if (!context.Database.Exists())
                    {
                        System.Diagnostics.Debug.WriteLine("ReferralService: Database does not exist, creating...");
                        context.Database.Create();

                        // Run seed data
                        var initializer = new NammaVeeduRGCETInitializer();
                        initializer.InitializeDatabase(context);

                        System.Diagnostics.Debug.WriteLine("ReferralService: Database created and seeded successfully");
                    }
                    else
                    {
                        // Test if referral tables exist by trying to access them
                        try
                        {
                            var programCount = context.ReferralPrograms.Count();
                            var referralCount = context.UserReferrals.Count();
                            System.Diagnostics.Debug.WriteLine($"ReferralService: Referral tables accessible, programs: {programCount}, referrals: {referralCount}");
                        }
                        catch (Exception)
                        {
                            // Referral tables don't exist, initialize them
                            System.Diagnostics.Debug.WriteLine("ReferralService: Referral tables don't exist, initializing...");
                            context.Database.Initialize(force: false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ReferralService: Error ensuring referral tables exist: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"ReferralService: Inner exception: {ex.InnerException.Message}");
                }
                // Don't throw here, let the main operation continue and handle the error there
            }
        }

        // Get active referral program details
        public ReferralProgram GetActiveReferralProgram()
        {
            try
            {
                return _unitOfWork.ReferralProgramRepository
                    .FirstOrDefault(rp => rp.IsActive &&
                              rp.ValidFrom <= DateTime.Now &&
                              (rp.ValidUntil == null || rp.ValidUntil >= DateTime.Now));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting active referral program: {ex.Message}");
            }
        }

        // Admin: Create new referral program
        public bool CreateReferralProgram(string programName, decimal referrerReward, decimal refereeReward,
            string rewardType, decimal minimumOrderAmount, int? maximumReferrals, DateTime? validUntil)
        {
            try
            {
                // Deactivate existing programs
                var existingPrograms = _unitOfWork.ReferralProgramRepository
                    .Find(rp => rp.IsActive)
                    .ToList();

                foreach (var program in existingPrograms)
                {
                    program.IsActive = false;
                    _unitOfWork.ReferralProgramRepository.Update(program);
                }

                // Create new program
                var newProgram = new ReferralProgram
                {
                    ProgramName = programName,
                    ReferrerReward = referrerReward,
                    RefereeReward = refereeReward,
                    RewardType = rewardType,
                    MinimumOrderAmount = minimumOrderAmount,
                    MaximumReferrals = maximumReferrals,
                    ValidFrom = DateTime.Now,
                    ValidUntil = validUntil,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };

                _unitOfWork.ReferralProgramRepository.Insert(newProgram);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating referral program: {ex.Message}");
            }
        }

        // Get referral leaderboard
        public List<dynamic> GetReferralLeaderboard(int topCount = 10)
        {
            try
            {
                var leaderboard = _unitOfWork.UserReferralRepository
                    .Find(ur => ur.Status == "Completed")
                    .GroupBy(ur => ur.ReferrerId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        UserName = g.First().Referrer.FirstName + " " + g.First().Referrer.LastName,
                        TotalReferrals = g.Count(),
                        TotalRewards = g.Sum(ur => ur.Program.ReferrerReward)
                    })
                    .OrderByDescending(x => x.TotalReferrals)
                    .Take(topCount)
                    .ToList<dynamic>();

                return leaderboard;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting referral leaderboard: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _walletService?.Dispose();
            _unitOfWork?.Dispose();
        }
    }
}

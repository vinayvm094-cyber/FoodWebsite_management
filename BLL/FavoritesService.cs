using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class FavoritesService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public FavoritesService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public FavoritesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Add item to favorites
        public bool AddToFavorites(int userId, int foodItemId, string notes = null)
        {
            try
            {
                // Check if already in favorites
                var existingFavorite = _unitOfWork.UserFavoriteRepository
                    .FirstOrDefault(uf => uf.UserId == userId && uf.FoodItemId == foodItemId);

                if (existingFavorite != null)
                {
                    return false; // Already in favorites
                }

                // Verify food item exists and is available
                var foodItem = _unitOfWork.FoodItemRepository.GetById(foodItemId);
                if (foodItem == null || !foodItem.IsAvailable)
                {
                    throw new Exception("Food item not available");
                }

                var favorite = new UserFavorite
                {
                    UserId = userId,
                    FoodItemId = foodItemId,
                    Notes = notes,
                    AddedDate = DateTime.Now
                };

                _unitOfWork.UserFavoriteRepository.Insert(favorite);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding to favorites: {ex.Message}");
            }
        }

        // Remove item from favorites
        public bool RemoveFromFavorites(int userId, int foodItemId)
        {
            try
            {
                var favorite = _unitOfWork.UserFavoriteRepository
                    .FirstOrDefault(uf => uf.UserId == userId && uf.FoodItemId == foodItemId);

                if (favorite == null)
                {
                    return false; // Not in favorites
                }

                _unitOfWork.UserFavoriteRepository.Delete(favorite);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error removing from favorites: {ex.Message}");
            }
        }

        // Check if item is in user's favorites
        public bool IsInFavorites(int userId, int foodItemId)
        {
            try
            {
                return _unitOfWork.UserFavoriteRepository
                    .Any(uf => uf.UserId == userId && uf.FoodItemId == foodItemId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking favorites: {ex.Message}");
            }
        }

        // Get user's favorite items
        public List<UserFavorite> GetUserFavorites(int userId, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                return _unitOfWork.UserFavoriteRepository
                    .Find(uf => uf.UserId == userId)
                    .OrderByDescending(uf => uf.AddedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting user favorites: {ex.Message}");
            }
        }

        // Get favorite items by category
        public List<UserFavorite> GetFavoritesByCategory(int userId, int categoryId)
        {
            try
            {
                return _unitOfWork.UserFavoriteRepository
                    .Find(uf => uf.UserId == userId && uf.FoodItem.CategoryId == categoryId)
                    .OrderByDescending(uf => uf.AddedDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting favorites by category: {ex.Message}");
            }
        }

        // Get user's favorite count
        public int GetFavoritesCount(int userId)
        {
            try
            {
                return _unitOfWork.UserFavoriteRepository
                    .Count(uf => uf.UserId == userId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting favorites count: {ex.Message}");
            }
        }

        // Get most favorited items (popular items)
        public List<dynamic> GetMostFavoritedItems(int topCount = 10)
        {
            try
            {
                return _unitOfWork.UserFavoriteRepository
                    .GetAll()
                    .Where(uf => uf.FoodItem.IsAvailable)
                    .GroupBy(uf => uf.FoodItemId)
                    .Select(g => new
                    {
                        FoodItemId = g.Key,
                        FoodItem = g.First().FoodItem,
                        FavoriteCount = g.Count(),
                        Category = g.First().FoodItem.Category
                    })
                    .OrderByDescending(x => x.FavoriteCount)
                    .Take(topCount)
                    .ToList<dynamic>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting most favorited items: {ex.Message}");
            }
        }

        // Get favorites with availability status
        public List<dynamic> GetFavoritesWithStatus(int userId)
        {
            try
            {
                var favorites = _unitOfWork.UserFavoriteRepository
                    .Find(uf => uf.UserId == userId)
                    .OrderByDescending(uf => uf.AddedDate)
                    .ToList();

                return favorites.Select(f => new
                {
                    FavoriteId = f.FavoriteId,
                    FoodItemId = f.FoodItemId,
                    FoodItem = f.FoodItem,
                    Category = f.FoodItem.Category,
                    AddedDate = f.AddedDate,
                    Notes = f.Notes,
                    IsAvailable = f.FoodItem.IsAvailable,
                    IsInStock = f.FoodItem.StockQuantity > 0,
                    HasDiscount = f.FoodItem.DiscountPercentage > 0,
                    DiscountedPrice = f.FoodItem.Price - (f.FoodItem.Price * f.FoodItem.DiscountPercentage / 100)
                }).ToList<dynamic>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting favorites with status: {ex.Message}");
            }
        }

        // Update favorite notes
        public bool UpdateFavoriteNotes(int userId, int foodItemId, string notes)
        {
            try
            {
                var favorite = _unitOfWork.UserFavoriteRepository
                    .FirstOrDefault(uf => uf.UserId == userId && uf.FoodItemId == foodItemId);

                if (favorite == null)
                {
                    return false;
                }

                favorite.Notes = notes;
                _unitOfWork.UserFavoriteRepository.Update(favorite);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating favorite notes: {ex.Message}");
            }
        }

        // Clear all favorites for user
        public bool ClearAllFavorites(int userId)
        {
            try
            {
                var favorites = _unitOfWork.UserFavoriteRepository
                    .Find(uf => uf.UserId == userId)
                    .ToList();

                foreach (var favorite in favorites)
                {
                    _unitOfWork.UserFavoriteRepository.Delete(favorite);
                }

                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error clearing favorites: {ex.Message}");
            }
        }

        // Get favorite items that are currently on discount
        public List<UserFavorite> GetFavoritesOnDiscount(int userId)
        {
            try
            {
                return _unitOfWork.UserFavoriteRepository
                    .Find(uf => uf.UserId == userId &&
                              uf.FoodItem.IsAvailable &&
                              uf.FoodItem.DiscountPercentage > 0)
                    .OrderByDescending(uf => uf.FoodItem.DiscountPercentage)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting favorites on discount: {ex.Message}");
            }
        }

        // Get recently added favorites
        public List<UserFavorite> GetRecentFavorites(int userId, int days = 7)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-days);
                
                return _unitOfWork.UserFavoriteRepository
                    .Find(uf => uf.UserId == userId && uf.AddedDate >= cutoffDate)
                    .OrderByDescending(uf => uf.AddedDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting recent favorites: {ex.Message}");
            }
        }

        // Get favorites analytics for admin
        public dynamic GetFavoritesAnalytics()
        {
            try
            {
                var totalFavorites = _unitOfWork.UserFavoriteRepository.Count();
                var uniqueUsers = _unitOfWork.UserFavoriteRepository.GetAll()
                    .Select(uf => uf.UserId)
                    .Distinct()
                    .Count();

                var uniqueItems = _unitOfWork.UserFavoriteRepository.GetAll()
                    .Select(uf => uf.FoodItemId)
                    .Distinct()
                    .Count();

                var recentFavorites = _unitOfWork.UserFavoriteRepository
                    .Count(uf => uf.AddedDate >= DateTime.Now.AddDays(-30));

                var topCategories = _unitOfWork.UserFavoriteRepository
                    .GetAll()
                    .GroupBy(uf => uf.FoodItem.CategoryId)
                    .Select(g => new
                    {
                        CategoryName = g.First().FoodItem.Category.CategoryName,
                        FavoriteCount = g.Count()
                    })
                    .OrderByDescending(x => x.FavoriteCount)
                    .Take(5)
                    .ToList();

                return new
                {
                    TotalFavorites = totalFavorites,
                    UniqueUsers = uniqueUsers,
                    UniqueItems = uniqueItems,
                    RecentFavorites = recentFavorites,
                    TopCategories = topCategories,
                    AverageFavoritesPerUser = uniqueUsers > 0 ? (double)totalFavorites / uniqueUsers : 0
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting favorites analytics: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

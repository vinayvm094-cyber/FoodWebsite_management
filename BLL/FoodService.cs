using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class FoodService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FoodService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Category Methods
        public IEnumerable<Category> GetAllCategories()
        {
            return _unitOfWork.CategoryRepository.Find(c => c.IsActive).OrderBy(c => c.DisplayOrder);
        }

        public Category GetCategoryById(int categoryId)
        {
            return _unitOfWork.CategoryRepository.GetById(categoryId);
        }

        public bool CreateCategory(Category category)
        {
            try
            {
                category.CreatedDate = DateTime.Now;
                _unitOfWork.CategoryRepository.Insert(category);
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateCategory(Category category)
        {
            try
            {
                category.UpdatedDate = DateTime.Now;
                _unitOfWork.CategoryRepository.Update(category);
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteCategory(int categoryId)
        {
            try
            {
                // Check if category has food items
                var hasItems = _unitOfWork.FoodItemRepository.Any(f => f.CategoryId == categoryId);
                if (hasItems)
                {
                    return false; // Cannot delete category with items
                }

                _unitOfWork.CategoryRepository.Delete(categoryId);
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Food Item Methods
        public IEnumerable<FoodItem> GetAllFoodItems()
        {
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .Where(f => f.IsAvailable)
                .OrderBy(f => f.FoodName)
                .ToList();
        }

        // Admin method to get ALL food items (including unavailable)
        public IEnumerable<FoodItem> GetAllFoodItemsForAdmin()
        {
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .OrderBy(f => f.FoodName)
                .ToList();
        }

        public FoodItem GetFoodItemById(int foodItemId)
        {
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .FirstOrDefault(f => f.FoodItemId == foodItemId);
        }

        public IEnumerable<FoodItem> GetFoodItemsByCategory(int categoryId)
        {
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .Where(f => f.CategoryId == categoryId && f.IsAvailable)
                .ToList();
        }

        // Admin method to get food items by category (including unavailable)
        public IEnumerable<FoodItem> GetFoodItemsByCategoryForAdmin(int categoryId)
        {
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .Where(f => f.CategoryId == categoryId)
                .OrderBy(f => f.FoodName)
                .ToList();
        }

        public IEnumerable<FoodItem> SearchFoodItems(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllFoodItems();

            searchTerm = searchTerm.ToLower();
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .Where(f => f.IsAvailable &&
                    (f.FoodName.ToLower().Contains(searchTerm) ||
                     f.Description.ToLower().Contains(searchTerm) ||
                     f.Ingredients.ToLower().Contains(searchTerm)))
                .ToList();
        }

        // Admin method to search food items (including unavailable)
        public IEnumerable<FoodItem> SearchFoodItemsForAdmin(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllFoodItemsForAdmin();

            searchTerm = searchTerm.ToLower();
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .Where(f => f.FoodName.ToLower().Contains(searchTerm) ||
                     f.Description.ToLower().Contains(searchTerm) ||
                     f.Ingredients.ToLower().Contains(searchTerm))
                .OrderBy(f => f.FoodName)
                .ToList();
        }

        public IEnumerable<FoodItem> GetFoodItemsPaged(int pageNumber, int pageSize)
        {
            return _unitOfWork.FoodItemRepository.GetPaged(pageNumber, pageSize, f => f.IsAvailable);
        }

        public bool CreateFoodItem(FoodItem foodItem)
        {
            try
            {
                foodItem.CreatedDate = DateTime.Now;
                _unitOfWork.FoodItemRepository.Insert(foodItem);
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateFoodItem(FoodItem foodItem)
        {
            try
            {
                foodItem.UpdatedDate = DateTime.Now;
                _unitOfWork.FoodItemRepository.Update(foodItem);
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteFoodItem(int foodItemId)
        {
            try
            {
                // First check if the food item exists
                var foodItem = _unitOfWork.FoodItemRepository.GetById(foodItemId);
                if (foodItem == null)
                {
                    return false;
                }

                // Remove from cart items first to avoid foreign key constraints
                var cartItems = _unitOfWork.CartItemRepository.GetAllQueryable()
                    .Where(c => c.FoodItemId == foodItemId).ToList();

                foreach (var cartItem in cartItems)
                {
                    _unitOfWork.CartItemRepository.Delete(cartItem.CartItemId);
                }

                // Delete the food item from database
                _unitOfWork.FoodItemRepository.Delete(foodItemId);
                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                System.Diagnostics.Debug.WriteLine($"DeleteFoodItem Error: {ex.Message}");
                return false;
            }
        }



        public bool UpdateStock(int foodItemId, int quantity)
        {
            try
            {
                var foodItem = _unitOfWork.FoodItemRepository.GetById(foodItemId);
                if (foodItem != null)
                {
                    foodItem.StockQuantity = quantity;
                    foodItem.UpdatedDate = DateTime.Now;
                    _unitOfWork.FoodItemRepository.Update(foodItem);
                    _unitOfWork.Save();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool ReduceStock(int foodItemId, int quantity)
        {
            try
            {
                var foodItem = _unitOfWork.FoodItemRepository.GetById(foodItemId);
                if (foodItem != null && foodItem.StockQuantity >= quantity)
                {
                    foodItem.StockQuantity -= quantity;
                    foodItem.UpdatedDate = DateTime.Now;
                    _unitOfWork.FoodItemRepository.Update(foodItem);
                    _unitOfWork.Save();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<FoodItem> GetLowStockItems(int threshold = 10)
        {
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .Where(f => f.StockQuantity <= threshold && f.IsAvailable)
                .ToList();
        }

        public IEnumerable<FoodItem> GetFeaturedItems(int count = 6)
        {
            return _unitOfWork.FoodItemRepository.GetAllQueryable()
                .Include(f => f.Category)
                .Where(f => f.IsAvailable && f.DiscountPercentage > 0)
                .OrderByDescending(f => f.DiscountPercentage)
                .Take(count)
                .ToList();
        }

        public int GetTotalFoodItemsCount()
        {
            return _unitOfWork.FoodItemRepository.Count(f => f.IsAvailable);
        }

        public int GetTotalCategoriesCount()
        {
            return _unitOfWork.CategoryRepository.Count(c => c.IsActive);
        }
    }
}

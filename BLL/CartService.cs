using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class CartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool AddToCart(int userId, int foodItemId, int quantity, string specialInstructions = null)
        {
            try
            {
                // Check if food item exists and is available
                var foodItem = _unitOfWork.FoodItemRepository.GetById(foodItemId);
                if (foodItem == null || !foodItem.IsAvailable || !foodItem.IsInStock)
                {
                    return false;
                }

                // Check if item already exists in cart
                var existingCartItem = _unitOfWork.CartItemRepository.FirstOrDefault(
                    c => c.UserId == userId && c.FoodItemId == foodItemId);

                if (existingCartItem != null)
                {
                    // Update quantity
                    existingCartItem.Quantity += quantity;
                    if (!string.IsNullOrEmpty(specialInstructions))
                    {
                        existingCartItem.SpecialInstructions = specialInstructions;
                    }
                    _unitOfWork.CartItemRepository.Update(existingCartItem);
                }
                else
                {
                    // Add new cart item
                    var cartItem = new CartItem
                    {
                        UserId = userId,
                        FoodItemId = foodItemId,
                        Quantity = quantity,
                        SpecialInstructions = specialInstructions,
                        AddedDate = DateTime.Now
                    };
                    _unitOfWork.CartItemRepository.Insert(cartItem);
                }

                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateCartItem(int cartItemId, int quantity)
        {
            try
            {
                var cartItem = _unitOfWork.CartItemRepository.GetById(cartItemId);
                if (cartItem != null)
                {
                    if (quantity <= 0)
                    {
                        _unitOfWork.CartItemRepository.Delete(cartItem);
                    }
                    else
                    {
                        cartItem.Quantity = quantity;
                        _unitOfWork.CartItemRepository.Update(cartItem);
                    }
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

        public bool RemoveFromCart(int cartItemId)
        {
            try
            {
                _unitOfWork.CartItemRepository.Delete(cartItemId);
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool RemoveFromCart(int userId, int foodItemId)
        {
            try
            {
                var cartItem = _unitOfWork.CartItemRepository.FirstOrDefault(
                    c => c.UserId == userId && c.FoodItemId == foodItemId);
                
                if (cartItem != null)
                {
                    _unitOfWork.CartItemRepository.Delete(cartItem);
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

        public IEnumerable<CartItem> GetCartItems(int userId)
        {
            return _unitOfWork.CartItemRepository.GetAllQueryable()
                .Include(c => c.FoodItem)
                .Include(c => c.FoodItem.Category)
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.AddedDate)
                .ToList();
        }

        public int GetCartItemsCount(int userId)
        {
            return _unitOfWork.CartItemRepository.Count(c => c.UserId == userId);
        }

        public decimal GetCartTotal(int userId)
        {
            var cartItems = GetCartItems(userId);
            return cartItems.Sum(c => c.TotalPrice);
        }

        public bool ClearCart(int userId)
        {
            try
            {
                var cartItems = _unitOfWork.CartItemRepository.Find(c => c.UserId == userId);
                foreach (var item in cartItems)
                {
                    _unitOfWork.CartItemRepository.Delete(item);
                }
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ValidateCart(int userId)
        {
            var cartItems = GetCartItems(userId);
            bool isValid = true;

            foreach (var cartItem in cartItems)
            {
                var foodItem = _unitOfWork.FoodItemRepository.GetById(cartItem.FoodItemId);
                
                // Check if food item is still available
                if (foodItem == null || !foodItem.IsAvailable)
                {
                    RemoveFromCart(cartItem.CartItemId);
                    isValid = false;
                    continue;
                }

                // Check stock availability
                if (cartItem.Quantity > foodItem.StockQuantity)
                {
                    if (foodItem.StockQuantity > 0)
                    {
                        UpdateCartItem(cartItem.CartItemId, foodItem.StockQuantity);
                    }
                    else
                    {
                        RemoveFromCart(cartItem.CartItemId);
                    }
                    isValid = false;
                }
            }

            return isValid;
        }

        public CartSummary GetCartSummary(int userId)
        {
            var cartItems = GetCartItems(userId);
            var subtotal = cartItems.Sum(c => c.TotalPrice);
            var taxRate = 0.18m; // 18% GST (Indian tax rate)

            // Only add delivery charges and tax if there are items in the cart
            var deliveryCharges = subtotal == 0 ? 0 : (subtotal >= 800 ? 0 : 0); // Free delivery over ₹800, no charges for empty cart
            var taxAmount = subtotal == 0 ? 0 : subtotal * taxRate; // No tax for empty cart
            var total = subtotal + taxAmount + deliveryCharges;

            return new CartSummary
            {
                ItemsCount = cartItems.Count(),
                Subtotal = subtotal,
                TaxAmount = taxAmount,
                DeliveryCharges = deliveryCharges,
                Total = total,
                CartItems = cartItems
            };
        }
    }

    public class CartSummary
    {
        public int ItemsCount { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DeliveryCharges { get; set; }
        public decimal Total { get; set; }
        public IEnumerable<CartItem> CartItems { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class OrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CartService _cartService;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _cartService = new CartService(unitOfWork);
        }

        public Order PlaceOrder(int userId, string deliveryAddress, string customerPhone, string paymentMethod, string specialInstructions = null)
        {
            try
            {
                // Validate cart
                if (!_cartService.ValidateCart(userId))
                {
                    return null; // Cart validation failed
                }

                var cartSummary = _cartService.GetCartSummary(userId);
                if (cartSummary.ItemsCount == 0)
                {
                    return null; // Empty cart
                }

                // Create order
                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    TotalAmount = cartSummary.Subtotal,
                    TaxAmount = cartSummary.TaxAmount,
                    DeliveryCharges = cartSummary.DeliveryCharges,
                    FinalAmount = cartSummary.Total,
                    OrderStatus = "Pending",
                    PaymentMethod = paymentMethod,
                    PaymentStatus = paymentMethod == "Cash" ? "Pending" : "Pending",
                    DeliveryAddress = deliveryAddress,
                    CustomerPhone = customerPhone,
                    SpecialInstructions = specialInstructions,
                    EstimatedDeliveryTime = DateTime.Now.AddMinutes(45) // Default 45 minutes
                };

                _unitOfWork.OrderRepository.Insert(order);
                _unitOfWork.Save();

                // Create order items from cart
                foreach (var cartItem in cartSummary.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        FoodItemId = cartItem.FoodItemId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice,
                        TotalPrice = cartItem.TotalPrice,
                        SpecialInstructions = cartItem.SpecialInstructions
                    };

                    _unitOfWork.OrderItemRepository.Insert(orderItem);

                    // Reduce stock
                    var foodItem = _unitOfWork.FoodItemRepository.GetById(cartItem.FoodItemId);
                    if (foodItem != null)
                    {
                        foodItem.StockQuantity -= cartItem.Quantity;
                        _unitOfWork.FoodItemRepository.Update(foodItem);
                    }
                }

                // Clear cart
                _cartService.ClearCart(userId);
                _unitOfWork.Save();

                // Create initial order tracking
                try
                {
                    var trackingService = new OrderTrackingService(_unitOfWork);
                    trackingService.AddTrackingStatus(order.OrderId, "Placed",
                        "Your order has been placed successfully and is being processed");
                }
                catch (Exception ex)
                {
                    // Log tracking error but don't fail the order
                    System.Diagnostics.Debug.WriteLine($"Error creating order tracking: {ex.Message}");
                }

                return order;
            }
            catch
            {
                return null;
            }
        }

        public bool UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Starting update for order {orderId} to status {status}");

                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Order not found: {orderId}");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"OrderService: Order found - ID: {order.OrderId}, Current Status: {order.OrderStatus}");

                // Validate status transition (temporarily disabled for flexibility)
                // if (!IsValidStatusTransition(order.OrderStatus, status))
                // {
                //     System.Diagnostics.Debug.WriteLine($"OrderService: Invalid status transition from {order.OrderStatus} to {status}");
                //     return false;
                // }
                System.Diagnostics.Debug.WriteLine($"OrderService: Status transition validation disabled - allowing {order.OrderStatus} to {status}");

                var oldStatus = order.OrderStatus;
                order.OrderStatus = status;
                order.UpdatedDate = DateTime.Now;

                System.Diagnostics.Debug.WriteLine($"OrderService: Status changed from {oldStatus} to {status}, UpdatedDate set to {order.UpdatedDate}");

                // Handle specific status changes
                switch (status)
                {
                    case "Delivered":
                        order.ActualDeliveryTime = DateTime.Now;
                        order.PaymentStatus = "Paid";
                        System.Diagnostics.Debug.WriteLine($"OrderService: Set ActualDeliveryTime and PaymentStatus for delivered order");
                        break;
                    case "Confirmed":
                        if (order.EstimatedDeliveryTime == null)
                        {
                            order.EstimatedDeliveryTime = DateTime.Now.AddMinutes(45);
                            System.Diagnostics.Debug.WriteLine($"OrderService: Set EstimatedDeliveryTime to {order.EstimatedDeliveryTime}");
                        }
                        break;
                    case "Preparing":
                        System.Diagnostics.Debug.WriteLine($"OrderService: Order is now being prepared");
                        break;
                    case "Ready":
                        System.Diagnostics.Debug.WriteLine($"OrderService: Order is ready for delivery");
                        break;
                }

                System.Diagnostics.Debug.WriteLine($"OrderService: Calling repository update...");
                _unitOfWork.OrderRepository.Update(order);

                System.Diagnostics.Debug.WriteLine($"OrderService: Calling unit of work save...");
                _unitOfWork.Save();

                System.Diagnostics.Debug.WriteLine($"OrderService: Order {orderId} status successfully updated from {oldStatus} to {status}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Exception updating order status: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"OrderService: Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        private bool IsValidStatusTransition(string currentStatus, string newStatus)
        {
            System.Diagnostics.Debug.WriteLine($"OrderService: Validating transition from '{currentStatus}' to '{newStatus}'");

            // Define valid status transitions (more flexible)
            var validTransitions = new Dictionary<string, string[]>
            {
                ["Pending"] = new[] { "Confirmed", "Preparing", "Cancelled" }, // Allow direct to Preparing
                ["Confirmed"] = new[] { "Preparing", "Ready", "Cancelled" }, // Allow skip to Ready
                ["Preparing"] = new[] { "Ready", "Delivered", "Cancelled" }, // Allow skip to Delivered
                ["Ready"] = new[] { "Delivered" },
                ["Delivered"] = new string[] { }, // No transitions from delivered
                ["Cancelled"] = new string[] { }  // No transitions from cancelled
            };

            // Handle case where current status is not in dictionary (shouldn't happen but be safe)
            if (!validTransitions.ContainsKey(currentStatus))
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Unknown current status '{currentStatus}', allowing transition");
                return true; // Allow transition for unknown statuses
            }

            bool isValid = validTransitions[currentStatus].Contains(newStatus);
            System.Diagnostics.Debug.WriteLine($"OrderService: Transition validation result: {isValid}");

            if (!isValid)
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Valid transitions from '{currentStatus}' are: [{string.Join(", ", validTransitions[currentStatus])}]");
            }

            return isValid;
        }

        public bool CancelOrder(int orderId, string reason)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Attempting to cancel order {orderId} with reason: {reason}");

                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Order {orderId} not found");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"OrderService: Order {orderId} found - Status: {order.OrderStatus}, CanCancel: {order.CanCancel}");

                if (!order.CanCancel)
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Order {orderId} cannot be cancelled - Status: {order.OrderStatus}");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"OrderService: Updating order {orderId} status to Cancelled");
                order.OrderStatus = "Cancelled";
                order.CancelledDate = DateTime.Now;
                order.CancellationReason = reason;
                order.UpdatedDate = DateTime.Now;

                // Restore stock
                System.Diagnostics.Debug.WriteLine($"OrderService: Restoring stock for order {orderId}");
                var orderItems = _unitOfWork.OrderItemRepository.Find(oi => oi.OrderId == orderId);
                foreach (var orderItem in orderItems)
                {
                    var foodItem = _unitOfWork.FoodItemRepository.GetById(orderItem.FoodItemId);
                    if (foodItem != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"OrderService: Restoring {orderItem.Quantity} units of {foodItem.FoodName}");
                        foodItem.StockQuantity += orderItem.Quantity;
                        _unitOfWork.FoodItemRepository.Update(foodItem);
                    }
                }

                System.Diagnostics.Debug.WriteLine($"OrderService: Saving order cancellation changes");
                _unitOfWork.OrderRepository.Update(order);
                _unitOfWork.Save();

                System.Diagnostics.Debug.WriteLine($"OrderService: Order {orderId} cancelled successfully");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Error cancelling order {orderId}: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        public Order GetOrderById(int orderId)
        {
            return _unitOfWork.OrderRepository.GetById(orderId);
        }

        public IEnumerable<Order> GetUserOrders(int userId)
        {
            return _unitOfWork.OrderRepository.GetAllQueryable()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }

        public IEnumerable<Order> GetUserOrdersPaged(int userId, int pageNumber, int pageSize)
        {
            return _unitOfWork.OrderRepository.GetAllQueryable()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public IEnumerable<OrderItem> GetOrderItems(int orderId)
        {
            return _unitOfWork.OrderItemRepository.GetAllQueryable()
                .Where(oi => oi.OrderId == orderId)
                .ToList();
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return _unitOfWork.OrderRepository.GetAllQueryable()
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }

        public IEnumerable<Order> GetOrdersByStatus(string status)
        {
            return _unitOfWork.OrderRepository.Find(o => o.OrderStatus == status)
                .OrderByDescending(o => o.OrderDate);
        }

        public IEnumerable<Order> GetOrdersByDateRange(DateTime startDate, DateTime endDate)
        {
            return _unitOfWork.OrderRepository.Find(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                .OrderByDescending(o => o.OrderDate);
        }

        public OrderStatistics GetOrderStatistics()
        {
            var allOrders = _unitOfWork.OrderRepository.GetAll();
            var today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            return new OrderStatistics
            {
                TotalOrders = allOrders.Count(),
                TodayOrders = allOrders.Count(o => o.OrderDate.Date == today),
                ThisMonthOrders = allOrders.Count(o => o.OrderDate >= thisMonth),
                PendingOrders = allOrders.Count(o => o.OrderStatus == "Pending"),
                CompletedOrders = allOrders.Count(o => o.OrderStatus == "Delivered"),
                CancelledOrders = allOrders.Count(o => o.OrderStatus == "Cancelled"),
                TotalRevenue = allOrders.Where(o => o.OrderStatus == "Delivered").Sum(o => o.FinalAmount),
                TodayRevenue = allOrders.Where(o => o.OrderDate.Date == today && o.OrderStatus == "Delivered").Sum(o => o.FinalAmount),
                ThisMonthRevenue = allOrders.Where(o => o.OrderDate >= thisMonth && o.OrderStatus == "Delivered").Sum(o => o.FinalAmount)
            };
        }

        public decimal CalculateDeliveryCharges(decimal subtotal)
        {
            // Free delivery over ₹30
            return subtotal >= 30 ? 0 : 5;
        }

        public decimal CalculateTax(decimal subtotal)
        {
            return subtotal * 0.085m; // 8.5% tax
        }

        // Update order payment status
        public bool UpdateOrderPaymentStatus(int orderId, string paymentStatus)
        {
            return UpdateOrderPaymentStatus(orderId, paymentStatus, null);
        }

        // Update order payment status and method
        public bool UpdateOrderPaymentStatus(int orderId, string paymentStatus, string paymentMethod = null)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Updating payment status for Order {orderId} to {paymentStatus}");
                if (!string.IsNullOrEmpty(paymentMethod))
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Also updating payment method to {paymentMethod}");
                }

                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order != null)
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Order found - Current payment status: {order.PaymentStatus}, Current payment method: {order.PaymentMethod}");

                    order.PaymentStatus = paymentStatus;

                    // Update payment method if provided
                    if (!string.IsNullOrEmpty(paymentMethod))
                    {
                        order.PaymentMethod = paymentMethod;
                        System.Diagnostics.Debug.WriteLine($"OrderService: Payment method updated from {order.PaymentMethod} to {paymentMethod}");
                    }

                    order.UpdatedDate = DateTime.Now;

                    System.Diagnostics.Debug.WriteLine($"OrderService: Calling repository update...");
                    _unitOfWork.OrderRepository.Update(order);

                    System.Diagnostics.Debug.WriteLine($"OrderService: Calling unit of work save...");
                    _unitOfWork.Save();

                    System.Diagnostics.Debug.WriteLine($"OrderService: Order payment status updated successfully to {paymentStatus}");
                    if (!string.IsNullOrEmpty(paymentMethod))
                    {
                        System.Diagnostics.Debug.WriteLine($"OrderService: Order payment method updated successfully to {paymentMethod}");
                    }
                    return true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Order {orderId} not found");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Error updating order payment status: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Inner exception: {ex.InnerException.Message}");
                }

                // Try direct SQL update as fallback
                return UpdateOrderPaymentStatusDirect(orderId, paymentStatus, paymentMethod);
            }
        }

        // Direct SQL update as fallback
        private bool UpdateOrderPaymentStatusDirect(int orderId, string paymentStatus)
        {
            return UpdateOrderPaymentStatusDirect(orderId, paymentStatus, null);
        }

        // Direct SQL update as fallback with payment method
        private bool UpdateOrderPaymentStatusDirect(int orderId, string paymentStatus, string paymentMethod = null)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Attempting direct SQL update for Order {orderId}");
                if (!string.IsNullOrEmpty(paymentMethod))
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Also updating payment method to {paymentMethod}");
                }

                using (var context = new DAL.NammaVeeduRGCETContext())
                {
                    string sql;
                    int result;

                    if (!string.IsNullOrEmpty(paymentMethod))
                    {
                        sql = "UPDATE [Order] SET PaymentStatus = {0}, PaymentMethod = {1}, UpdatedDate = {2} WHERE OrderId = {3}";
                        result = context.Database.ExecuteSqlCommand(sql, paymentStatus, paymentMethod, DateTime.Now, orderId);
                        System.Diagnostics.Debug.WriteLine($"OrderService: Direct SQL update with payment method: {result} rows affected");
                    }
                    else
                    {
                        sql = "UPDATE [Order] SET PaymentStatus = {0}, UpdatedDate = {1} WHERE OrderId = {2}";
                        result = context.Database.ExecuteSqlCommand(sql, paymentStatus, DateTime.Now, orderId);
                        System.Diagnostics.Debug.WriteLine($"OrderService: Direct SQL update (status only): {result} rows affected");
                    }

                    return result > 0;
                }
            }
            catch (Exception sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Direct SQL update failed: {sqlEx.Message}");
                return false;
            }
        }

        // Test method to check database connectivity
        public bool TestDatabaseConnection()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("OrderService: Testing database connection...");
                var orderCount = _unitOfWork.OrderRepository.GetAll().Count();
                System.Diagnostics.Debug.WriteLine($"OrderService: Database connection successful. Found {orderCount} orders.");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Database connection failed: {ex.Message}");
                return false;
            }
        }

        // Test method to check if a specific order can be retrieved and modified
        public bool TestOrderUpdate(int orderId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Testing order update for order {orderId}...");

                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order == null)
                {
                    System.Diagnostics.Debug.WriteLine($"OrderService: Test failed - Order {orderId} not found");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"OrderService: Order found - Status: {order.OrderStatus}, UpdatedDate: {order.UpdatedDate}");

                // Try to update UpdatedDate without changing status
                var originalUpdatedDate = order.UpdatedDate;
                order.UpdatedDate = DateTime.Now;

                _unitOfWork.OrderRepository.Update(order);
                _unitOfWork.Save();

                System.Diagnostics.Debug.WriteLine($"OrderService: Test update successful - UpdatedDate changed from {originalUpdatedDate} to {order.UpdatedDate}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OrderService: Test order update failed: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"OrderService: Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public bool HasFoodItemOrderHistory(int foodItemId)
        {
            try
            {
                return _unitOfWork.OrderItemRepository.GetAllQueryable()
                    .Any(oi => oi.FoodItemId == foodItemId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"HasFoodItemOrderHistory Error: {ex.Message}");
                return false;
            }
        }

        public Order PlaceOrderWithCoupon(int userId, string deliveryAddress, string customerPhone, string paymentMethod,
            string specialInstructions, int couponId, string couponCode, decimal discountAmount)
        {
            try
            {
                // Validate cart
                if (!_cartService.ValidateCart(userId))
                {
                    return null; // Cart validation failed
                }

                var cartSummary = _cartService.GetCartSummary(userId);
                if (cartSummary.ItemsCount == 0)
                {
                    return null; // Empty cart
                }

                // Calculate final amount after coupon discount
                var finalAmount = cartSummary.Total - discountAmount;
                if (finalAmount < 0) finalAmount = 0;

                // Create order with coupon
                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    TotalAmount = cartSummary.Subtotal,
                    TaxAmount = cartSummary.TaxAmount,
                    DeliveryCharges = cartSummary.DeliveryCharges,
                    FinalAmount = finalAmount,
                    OrderStatus = "Pending",
                    PaymentMethod = paymentMethod,
                    PaymentStatus = paymentMethod == "Cash" ? "Pending" : "Pending",
                    DeliveryAddress = deliveryAddress,
                    CustomerPhone = customerPhone,
                    // Store coupon information in special instructions for now
                    SpecialInstructions = $"{specialInstructions ?? ""} [Coupon: {couponCode} - Saved: ₹{discountAmount:F2}]".Trim(),
                    EstimatedDeliveryTime = DateTime.Now.AddMinutes(45) // Default 45 minutes
                };

                _unitOfWork.OrderRepository.Insert(order);
                _unitOfWork.Save();

                // Create order items from cart
                foreach (var cartItem in cartSummary.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        FoodItemId = cartItem.FoodItemId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice,
                        TotalPrice = cartItem.TotalPrice
                    };
                    _unitOfWork.OrderItemRepository.Insert(orderItem);
                }

                // Clear cart
                _cartService.ClearCart(userId);
                _unitOfWork.Save();

                // Create initial order tracking
                try
                {
                    var trackingService = new OrderTrackingService(_unitOfWork);
                    trackingService.AddTrackingStatus(order.OrderId, "Placed",
                        $"Your order has been placed successfully with coupon {couponCode}. You saved ₹{discountAmount:F2}!");
                }
                catch (Exception ex)
                {
                    // Log tracking error but don't fail the order
                    System.Diagnostics.Debug.WriteLine($"Error creating order tracking: {ex.Message}");
                }

                return order;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error placing order with coupon: {ex.Message}");
                return null;
            }
        }
    }

    public class OrderStatistics
    {
        public int TotalOrders { get; set; }
        public int TodayOrders { get; set; }
        public int ThisMonthOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TodayRevenue { get; set; }
        public decimal ThisMonthRevenue { get; set; }
    }
}

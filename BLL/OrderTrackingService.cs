using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class OrderTrackingService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderTrackingService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public OrderTrackingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Add new tracking status
        public bool AddTrackingStatus(int orderId, string status, string description = null, 
            string location = null, DateTime? estimatedTime = null, int? updatedBy = null, string notes = null)
        {
            try
            {
                // Mark previous status as not current
                var previousTracking = _unitOfWork.OrderTrackingRepository
                    .Find(ot => ot.OrderId == orderId && ot.IsCurrentStatus)
                    .ToList();

                foreach (var prev in previousTracking)
                {
                    prev.IsCurrentStatus = false;
                    _unitOfWork.OrderTrackingRepository.Update(prev);
                }

                // Add new tracking status
                var tracking = new OrderTracking
                {
                    OrderId = orderId,
                    Status = status,
                    StatusDescription = description ?? GetDefaultStatusDescription(status),
                    Location = location,
                    EstimatedTime = estimatedTime,
                    UpdatedBy = updatedBy,
                    UpdatedDate = DateTime.Now,
                    IsCurrentStatus = true,
                    Notes = notes
                };

                _unitOfWork.OrderTrackingRepository.Insert(tracking);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding tracking status: {ex.Message}");
            }
        }

        // Get current order status
        public OrderTracking GetCurrentOrderStatus(int orderId)
        {
            try
            {
                return _unitOfWork.OrderTrackingRepository
                    .FirstOrDefault(ot => ot.OrderId == orderId && ot.IsCurrentStatus);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting current order status: {ex.Message}");
            }
        }

        // Get complete order tracking history
        public List<OrderTracking> GetOrderTrackingHistory(int orderId)
        {
            try
            {
                return _unitOfWork.OrderTrackingRepository
                    .Find(ot => ot.OrderId == orderId)
                    .OrderBy(ot => ot.UpdatedDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting order tracking history: {ex.Message}");
            }
        }

        // Get orders by status
        public List<Order> GetOrdersByStatus(string status)
        {
            try
            {
                var orderIds = _unitOfWork.OrderTrackingRepository
                    .Find(ot => ot.Status == status && ot.IsCurrentStatus)
                    .Select(ot => ot.OrderId)
                    .ToList();

                return _unitOfWork.OrderRepository
                    .Find(o => orderIds.Contains(o.OrderId))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting orders by status: {ex.Message}");
            }
        }

        // Update order status with automatic progression
        public bool UpdateOrderStatus(int orderId, string newStatus, int? updatedBy = null, string notes = null)
        {
            try
            {
                var currentStatus = GetCurrentOrderStatus(orderId);
                
                // Validate status progression
                if (!IsValidStatusProgression(currentStatus?.Status, newStatus))
                {
                    throw new Exception($"Invalid status progression from {currentStatus?.Status} to {newStatus}");
                }

                // Calculate estimated time based on status
                DateTime? estimatedTime = CalculateEstimatedTime(newStatus);

                return AddTrackingStatus(orderId, newStatus, null, null, estimatedTime, updatedBy, notes);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating order status: {ex.Message}");
            }
        }

        // Get order tracking for customer view
        public dynamic GetCustomerOrderTracking(int orderId, int customerId)
        {
            try
            {
                // Verify order belongs to customer
                var order = _unitOfWork.OrderRepository
                    .FirstOrDefault(o => o.OrderId == orderId && o.UserId == customerId);

                if (order == null)
                {
                    throw new Exception("Order not found or access denied");
                }

                var trackingHistory = GetOrderTrackingHistory(orderId);
                var currentStatus = GetCurrentOrderStatus(orderId);

                return new
                {
                    Order = order,
                    CurrentStatus = currentStatus,
                    TrackingHistory = trackingHistory,
                    ProgressPercentage = CalculateProgressPercentage(currentStatus?.Status),
                    EstimatedDeliveryTime = currentStatus?.EstimatedTime,
                    CanCancel = CanCancelOrder(currentStatus?.Status)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting customer order tracking: {ex.Message}");
            }
        }

        // Get default status description
        private string GetDefaultStatusDescription(string status)
        {
            var descriptions = new Dictionary<string, string>
            {
                { "Placed", "Your order has been placed successfully" },
                { "Confirmed", "Your order has been confirmed by the restaurant" },
                { "Preparing", "Your delicious food is being prepared" },
                { "Ready", "Your order is ready for pickup" },
                { "OutForDelivery", "Your order is on the way" },
                { "Delivered", "Your order has been delivered successfully" },
                { "Cancelled", "Your order has been cancelled" }
            };

            return descriptions.ContainsKey(status) ? descriptions[status] : status;
        }

        // Validate status progression
        private bool IsValidStatusProgression(string currentStatus, string newStatus)
        {
            var validProgressions = new Dictionary<string, List<string>>
            {
                { null, new List<string> { "Placed" } },
                { "Placed", new List<string> { "Confirmed", "Cancelled" } },
                { "Confirmed", new List<string> { "Preparing", "Cancelled" } },
                { "Preparing", new List<string> { "Ready", "Cancelled" } },
                { "Ready", new List<string> { "OutForDelivery", "Cancelled" } },
                { "OutForDelivery", new List<string> { "Delivered", "Cancelled" } },
                { "Delivered", new List<string>() }, // Final status
                { "Cancelled", new List<string>() }  // Final status
            };

            return validProgressions.ContainsKey(currentStatus) && 
                   validProgressions[currentStatus].Contains(newStatus);
        }

        // Calculate estimated delivery time
        private DateTime? CalculateEstimatedTime(string status)
        {
            var now = DateTime.Now;
            
            switch (status)
            {
                case "Confirmed":
                    return now.AddMinutes(5); // 5 minutes to start preparing
                case "Preparing":
                    return now.AddMinutes(20); // 20 minutes to prepare
                case "Ready":
                    return now.AddMinutes(5); // 5 minutes to dispatch
                case "OutForDelivery":
                    return now.AddMinutes(25); // 25 minutes for delivery
                default:
                    return null;
            }
        }

        // Calculate progress percentage
        private int CalculateProgressPercentage(string status)
        {
            var progressMap = new Dictionary<string, int>
            {
                { "Placed", 10 },
                { "Confirmed", 25 },
                { "Preparing", 50 },
                { "Ready", 75 },
                { "OutForDelivery", 90 },
                { "Delivered", 100 },
                { "Cancelled", 0 }
            };

            return progressMap.ContainsKey(status) ? progressMap[status] : 0;
        }

        // Check if order can be cancelled
        private bool CanCancelOrder(string status)
        {
            var cancellableStatuses = new List<string> { "Placed", "Confirmed", "Preparing" };
            return cancellableStatuses.Contains(status);
        }

        // Get orders requiring status update (for admin dashboard)
        public List<dynamic> GetOrdersRequiringUpdate()
        {
            try
            {
                var cutoffTime = DateTime.Now.AddMinutes(-30); // Orders older than 30 minutes
                
                return _unitOfWork.OrderTrackingRepository
                    .Find(ot => ot.IsCurrentStatus &&
                              ot.UpdatedDate < cutoffTime &&
                              ot.Status != "Delivered" &&
                              ot.Status != "Cancelled")
                    .Select(ot => new
                    {
                        OrderId = ot.OrderId,
                        CustomerName = ot.Order.User.FirstName + " " + ot.Order.User.LastName,
                        CurrentStatus = ot.Status,
                        LastUpdated = ot.UpdatedDate,
                        MinutesSinceUpdate = (int)(DateTime.Now - ot.UpdatedDate).TotalMinutes
                    })
                    .ToList<dynamic>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting orders requiring update: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

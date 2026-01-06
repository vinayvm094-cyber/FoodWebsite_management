using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class DeliveryBoyService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeliveryBoyService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public DeliveryBoyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Add new delivery boy
        public bool AddDeliveryBoy(string name, string phone, string email, string address, 
            string vehicleType, string vehicleNumber, string licenseNumber, int? locationId = null)
        {
            try
            {
                // Check if phone number already exists
                var existingDeliveryBoy = _unitOfWork.DeliveryBoyRepository
                    .FirstOrDefault(db => db.Phone == phone);

                if (existingDeliveryBoy != null)
                {
                    throw new Exception("Phone number already registered");
                }

                var deliveryBoy = new DeliveryBoy
                {
                    Name = name,
                    Phone = phone,
                    Email = email,
                    Address = address,
                    VehicleType = vehicleType,
                    VehicleNumber = vehicleNumber,
                    LicenseNumber = licenseNumber,
                    LocationId = locationId,
                    IsActive = true,
                    IsAvailable = true,
                    JoinDate = DateTime.Now,
                    CreatedDate = DateTime.Now
                };

                _unitOfWork.DeliveryBoyRepository.Insert(deliveryBoy);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding delivery boy: {ex.Message}");
            }
        }

        // Update delivery boy information
        public bool UpdateDeliveryBoy(int deliveryBoyId, string name, string phone, string email, 
            string address, string vehicleType, string vehicleNumber, string licenseNumber, int? locationId = null)
        {
            try
            {
                var deliveryBoy = _unitOfWork.DeliveryBoyRepository.GetById(deliveryBoyId);
                if (deliveryBoy == null)
                {
                    throw new Exception("Delivery boy not found");
                }

                // Check if phone number is being changed and if it already exists
                if (deliveryBoy.Phone != phone)
                {
                    var existingDeliveryBoy = _unitOfWork.DeliveryBoyRepository
                        .FirstOrDefault(db => db.Phone == phone && db.DeliveryBoyId != deliveryBoyId);

                    if (existingDeliveryBoy != null)
                    {
                        throw new Exception("Phone number already registered");
                    }
                }

                deliveryBoy.Name = name;
                deliveryBoy.Phone = phone;
                deliveryBoy.Email = email;
                deliveryBoy.Address = address;
                deliveryBoy.VehicleType = vehicleType;
                deliveryBoy.VehicleNumber = vehicleNumber;
                deliveryBoy.LicenseNumber = licenseNumber;
                deliveryBoy.LocationId = locationId;
                deliveryBoy.UpdatedDate = DateTime.Now;

                _unitOfWork.DeliveryBoyRepository.Update(deliveryBoy);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating delivery boy: {ex.Message}");
            }
        }

        // Update delivery boy status
        public bool UpdateDeliveryBoyStatus(int deliveryBoyId, bool isActive, bool isAvailable)
        {
            try
            {
                var deliveryBoy = _unitOfWork.DeliveryBoyRepository.GetById(deliveryBoyId);
                if (deliveryBoy == null)
                {
                    throw new Exception("Delivery boy not found");
                }

                deliveryBoy.IsActive = isActive;
                deliveryBoy.IsAvailable = isAvailable;
                deliveryBoy.UpdatedDate = DateTime.Now;

                _unitOfWork.DeliveryBoyRepository.Update(deliveryBoy);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating delivery boy status: {ex.Message}");
            }
        }

        // Get all delivery boys
        public List<DeliveryBoy> GetAllDeliveryBoys(bool activeOnly = false)
        {
            try
            {
                var query = _unitOfWork.DeliveryBoyRepository
                    .GetAll();

                if (activeOnly)
                {
                    query = query.Where(db => db.IsActive);
                }

                return query.OrderBy(db => db.Name).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting delivery boys: {ex.Message}");
            }
        }

        // Get available delivery boys
        public List<DeliveryBoy> GetAvailableDeliveryBoys(int? locationId = null)
        {
            try
            {
                var query = _unitOfWork.DeliveryBoyRepository
                    .Find(db => db.IsActive && db.IsAvailable);

                if (locationId.HasValue)
                {
                    query = query.Where(db => db.LocationId == locationId.Value || db.LocationId == null);
                }

                return query.OrderBy(db => db.Name).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting available delivery boys: {ex.Message}");
            }
        }

        // Assign delivery boy to order
        public bool AssignDeliveryBoy(int orderId, int deliveryBoyId, string notes = null)
        {
            try
            {
                // Check if order exists and is ready for delivery
                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("Order not found");
                }

                // Check if delivery boy is available
                var deliveryBoy = _unitOfWork.DeliveryBoyRepository.GetById(deliveryBoyId);
                if (deliveryBoy == null || !deliveryBoy.IsActive || !deliveryBoy.IsAvailable)
                {
                    throw new Exception("Delivery boy not available");
                }

                // Check if order already has a delivery assignment
                var existingDelivery = _unitOfWork.OrderDeliveryRepository
                    .FirstOrDefault(od => od.OrderId == orderId);

                if (existingDelivery != null)
                {
                    // Update existing assignment
                    existingDelivery.DeliveryBoyId = deliveryBoyId;
                    existingDelivery.AssignedDate = DateTime.Now;
                    existingDelivery.Status = "Assigned";
                    existingDelivery.Notes = notes;
                    _unitOfWork.OrderDeliveryRepository.Update(existingDelivery);
                }
                else
                {
                    // Create new delivery assignment
                    var orderDelivery = new OrderDelivery
                    {
                        OrderId = orderId,
                        DeliveryBoyId = deliveryBoyId,
                        AssignedDate = DateTime.Now,
                        Status = "Assigned",
                        Notes = notes
                    };
                    _unitOfWork.OrderDeliveryRepository.Insert(orderDelivery);
                }

                // Mark delivery boy as unavailable
                deliveryBoy.IsAvailable = false;
                deliveryBoy.CurrentOrderId = orderId;
                _unitOfWork.DeliveryBoyRepository.Update(deliveryBoy);

                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error assigning delivery boy: {ex.Message}");
            }
        }

        // Update delivery status
        public bool UpdateDeliveryStatus(int orderId, string status, string notes = null, 
            DateTime? pickedUpTime = null, DateTime? deliveredTime = null)
        {
            try
            {
                var orderDelivery = _unitOfWork.OrderDeliveryRepository
                    .FirstOrDefault(od => od.OrderId == orderId);

                if (orderDelivery == null)
                {
                    throw new Exception("Delivery assignment not found");
                }

                orderDelivery.Status = status;
                orderDelivery.Notes = notes;

                if (pickedUpTime.HasValue)
                {
                    orderDelivery.PickedUpTime = pickedUpTime.Value;
                }

                if (deliveredTime.HasValue)
                {
                    orderDelivery.DeliveredTime = deliveredTime.Value;
                    
                    // Mark delivery boy as available again
                    var deliveryBoy = orderDelivery.DeliveryBoy;
                    deliveryBoy.IsAvailable = true;
                    deliveryBoy.CurrentOrderId = null;
                    deliveryBoy.TotalDeliveries++;
                    _unitOfWork.DeliveryBoyRepository.Update(deliveryBoy);
                }

                _unitOfWork.OrderDeliveryRepository.Update(orderDelivery);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating delivery status: {ex.Message}");
            }
        }

        // Get delivery boy performance
        public dynamic GetDeliveryBoyPerformance(int deliveryBoyId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var deliveryBoy = _unitOfWork.DeliveryBoyRepository.GetById(deliveryBoyId);
                if (deliveryBoy == null)
                {
                    throw new Exception("Delivery boy not found");
                }

                var startDate = fromDate ?? DateTime.Now.AddDays(-30);
                var endDate = toDate ?? DateTime.Now;

                var deliveries = _unitOfWork.OrderDeliveryRepository
                    .Find(od => od.DeliveryBoyId == deliveryBoyId &&
                              od.AssignedDate >= startDate &&
                              od.AssignedDate <= endDate)
                    .ToList();

                var totalDeliveries = deliveries.Count;
                var completedDeliveries = deliveries.Count(d => d.Status == "Delivered");
                var pendingDeliveries = deliveries.Count(d => d.Status != "Delivered" && d.Status != "Cancelled");
                var cancelledDeliveries = deliveries.Count(d => d.Status == "Cancelled");

                var averageDeliveryTime = deliveries
                    .Where(d => d.PickedUpTime.HasValue && d.DeliveredTime.HasValue)
                    .Select(d => (d.DeliveredTime.Value - d.PickedUpTime.Value).TotalMinutes)
                    .DefaultIfEmpty(0)
                    .Average();

                var totalEarnings = deliveries
                    .Where(d => d.Status == "Delivered")
                    .Sum(d => d.Order?.TotalAmount ?? 0);

                return new
                {
                    DeliveryBoy = deliveryBoy,
                    TotalDeliveries = totalDeliveries,
                    CompletedDeliveries = completedDeliveries,
                    PendingDeliveries = pendingDeliveries,
                    CancelledDeliveries = cancelledDeliveries,
                    SuccessRate = totalDeliveries > 0 ? (completedDeliveries * 100.0 / totalDeliveries) : 0,
                    AverageDeliveryTime = Math.Round(averageDeliveryTime, 2),
                    TotalEarnings = totalEarnings,
                    DateRange = new { From = startDate, To = endDate }
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting delivery boy performance: {ex.Message}");
            }
        }

        // Get delivery analytics
        public dynamic GetDeliveryAnalytics(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var startDate = fromDate ?? DateTime.Now.AddDays(-30);
                var endDate = toDate ?? DateTime.Now;

                var totalDeliveryBoys = _unitOfWork.DeliveryBoyRepository.Count();
                var activeDeliveryBoys = _unitOfWork.DeliveryBoyRepository.Count(db => db.IsActive);
                var availableDeliveryBoys = _unitOfWork.DeliveryBoyRepository.Count(db => db.IsActive && db.IsAvailable);

                var deliveries = _unitOfWork.OrderDeliveryRepository
                    .Find(od => od.AssignedDate >= startDate && od.AssignedDate <= endDate)
                    .ToList();

                var totalDeliveries = deliveries.Count;
                var completedDeliveries = deliveries.Count(d => d.Status == "Delivered");
                var pendingDeliveries = deliveries.Count(d => d.Status != "Delivered" && d.Status != "Cancelled");

                var topPerformers = deliveries
                    .Where(d => d.Status == "Delivered")
                    .GroupBy(d => new { d.DeliveryBoyId, d.DeliveryBoy.Name })
                    .Select(g => new
                    {
                        DeliveryBoyId = g.Key.DeliveryBoyId,
                        DeliveryBoyName = g.Key.Name,
                        DeliveryCount = g.Count(),
                        TotalEarnings = g.Sum(d => d.Order.TotalAmount)
                    })
                    .OrderByDescending(x => x.DeliveryCount)
                    .Take(5)
                    .ToList();

                var averageDeliveryTime = deliveries
                    .Where(d => d.PickedUpTime.HasValue && d.DeliveredTime.HasValue)
                    .Select(d => (d.DeliveredTime.Value - d.PickedUpTime.Value).TotalMinutes)
                    .DefaultIfEmpty(0)
                    .Average();

                return new
                {
                    TotalDeliveryBoys = totalDeliveryBoys,
                    ActiveDeliveryBoys = activeDeliveryBoys,
                    AvailableDeliveryBoys = availableDeliveryBoys,
                    TotalDeliveries = totalDeliveries,
                    CompletedDeliveries = completedDeliveries,
                    PendingDeliveries = pendingDeliveries,
                    SuccessRate = totalDeliveries > 0 ? (completedDeliveries * 100.0 / totalDeliveries) : 0,
                    AverageDeliveryTime = Math.Round(averageDeliveryTime, 2),
                    TopPerformers = topPerformers,
                    DateRange = new { From = startDate, To = endDate }
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting delivery analytics: {ex.Message}");
            }
        }

        // Get current deliveries
        public List<OrderDelivery> GetCurrentDeliveries()
        {
            try
            {
                return _unitOfWork.OrderDeliveryRepository
                    .Find(od => od.Status != "Delivered" && od.Status != "Cancelled")
                    .OrderBy(od => od.AssignedDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting current deliveries: {ex.Message}");
            }
        }

        // Get delivery history
        public List<OrderDelivery> GetDeliveryHistory(int pageNumber = 1, int pageSize = 20, int? deliveryBoyId = null)
        {
            try
            {
                var query = _unitOfWork.OrderDeliveryRepository
                    .GetAll();

                if (deliveryBoyId.HasValue)
                {
                    query = query.Where(od => od.DeliveryBoyId == deliveryBoyId.Value);
                }

                return query.OrderByDescending(od => od.AssignedDate)
                           .Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize)
                           .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting delivery history: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

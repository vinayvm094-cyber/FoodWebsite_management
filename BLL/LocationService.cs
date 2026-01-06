using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class LocationService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public LocationService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public LocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Add new location
        public bool AddLocation(string locationName, string address, string city, string state, 
            string pincode, string phone, string email, decimal? latitude, decimal? longitude,
            decimal deliveryRadius, decimal minimumOrderAmount, decimal deliveryCharge, string operatingHours)
        {
            try
            {
                var location = new Location
                {
                    LocationName = locationName,
                    Address = address,
                    City = city,
                    State = state,
                    Pincode = pincode,
                    Phone = phone,
                    Email = email,
                    Latitude = latitude,
                    Longitude = longitude,
                    DeliveryRadius = deliveryRadius,
                    MinimumOrderAmount = minimumOrderAmount,
                    DeliveryCharge = deliveryCharge,
                    OperatingHours = operatingHours,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };

                _unitOfWork.LocationRepository.Insert(location);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding location: {ex.Message}");
            }
        }

        // Update location
        public bool UpdateLocation(int locationId, string locationName, string address, string city, 
            string state, string pincode, string phone, string email, decimal? latitude, decimal? longitude,
            decimal deliveryRadius, decimal minimumOrderAmount, decimal deliveryCharge, string operatingHours)
        {
            try
            {
                var location = _unitOfWork.LocationRepository.GetById(locationId);
                if (location == null)
                {
                    throw new Exception("Location not found");
                }

                location.LocationName = locationName;
                location.Address = address;
                location.City = city;
                location.State = state;
                location.Pincode = pincode;
                location.Phone = phone;
                location.Email = email;
                location.Latitude = latitude;
                location.Longitude = longitude;
                location.DeliveryRadius = deliveryRadius;
                location.MinimumOrderAmount = minimumOrderAmount;
                location.DeliveryCharge = deliveryCharge;
                location.OperatingHours = operatingHours;

                _unitOfWork.LocationRepository.Update(location);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating location: {ex.Message}");
            }
        }

        // Update location status
        public bool UpdateLocationStatus(int locationId, bool isActive)
        {
            try
            {
                var location = _unitOfWork.LocationRepository.GetById(locationId);
                if (location == null)
                {
                    throw new Exception("Location not found");
                }

                location.IsActive = isActive;
                _unitOfWork.LocationRepository.Update(location);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating location status: {ex.Message}");
            }
        }

        // Get all locations
        public List<Location> GetAllLocations(bool activeOnly = false)
        {
            try
            {
                var query = _unitOfWork.LocationRepository.GetAll();

                if (activeOnly)
                {
                    query = query.Where(l => l.IsActive);
                }

                return query.OrderBy(l => l.LocationName).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting locations: {ex.Message}");
            }
        }

        // Get location by ID
        public Location GetLocationById(int locationId)
        {
            try
            {
                return _unitOfWork.LocationRepository.GetById(locationId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting location: {ex.Message}");
            }
        }

        // Find nearest location based on coordinates
        public Location FindNearestLocation(decimal userLatitude, decimal userLongitude)
        {
            try
            {
                var activeLocations = _unitOfWork.LocationRepository
                    .Find(l => l.IsActive && l.Latitude.HasValue && l.Longitude.HasValue)
                    .ToList();

                if (!activeLocations.Any())
                {
                    return null;
                }

                Location nearestLocation = null;
                double minDistance = double.MaxValue;

                foreach (var location in activeLocations)
                {
                    var distance = CalculateDistance(
                        (double)userLatitude, (double)userLongitude,
                        (double)location.Latitude.Value, (double)location.Longitude.Value);

                    if (distance < minDistance && distance <= (double)location.DeliveryRadius)
                    {
                        minDistance = distance;
                        nearestLocation = location;
                    }
                }

                return nearestLocation;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error finding nearest location: {ex.Message}");
            }
        }

        // Check if delivery is available to a location
        public dynamic CheckDeliveryAvailability(string pincode, decimal? latitude = null, decimal? longitude = null)
        {
            try
            {
                var availableLocations = new List<dynamic>();

                // First try to find by pincode
                var locationsByPincode = _unitOfWork.LocationRepository
                    .Find(l => l.IsActive && l.Pincode == pincode)
                    .ToList();

                foreach (var location in locationsByPincode)
                {
                    availableLocations.Add(new
                    {
                        LocationId = location.LocationId,
                        LocationName = location.LocationName,
                        DeliveryCharge = location.DeliveryCharge,
                        MinimumOrderAmount = location.MinimumOrderAmount,
                        OperatingHours = location.OperatingHours,
                        Distance = 0.0, // Same pincode, assume minimal distance
                        MatchType = "Pincode"
                    });
                }

                // If coordinates are provided, also check by distance
                if (latitude.HasValue && longitude.HasValue)
                {
                    var allActiveLocations = _unitOfWork.LocationRepository
                        .Find(l => l.IsActive && l.Latitude.HasValue && l.Longitude.HasValue)
                        .ToList();

                    foreach (var location in allActiveLocations)
                    {
                        var distance = CalculateDistance(
                            (double)latitude.Value, (double)longitude.Value,
                            (double)location.Latitude.Value, (double)location.Longitude.Value);

                        if (distance <= (double)location.DeliveryRadius)
                        {
                            // Check if not already added by pincode
                            if (!availableLocations.Any(al => al.LocationId == location.LocationId))
                            {
                                availableLocations.Add(new
                                {
                                    LocationId = location.LocationId,
                                    LocationName = location.LocationName,
                                    DeliveryCharge = location.DeliveryCharge,
                                    MinimumOrderAmount = location.MinimumOrderAmount,
                                    OperatingHours = location.OperatingHours,
                                    Distance = Math.Round(distance, 2),
                                    MatchType = "Distance"
                                });
                            }
                        }
                    }
                }

                return new
                {
                    IsDeliveryAvailable = availableLocations.Any(),
                    AvailableLocations = availableLocations.OrderBy(al => al.Distance).ToList(),
                    Message = availableLocations.Any() 
                        ? "Delivery available in your area" 
                        : "Sorry, we don't deliver to your area yet"
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking delivery availability: {ex.Message}");
            }
        }

        // Get location statistics
        public dynamic GetLocationStatistics(int locationId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var location = _unitOfWork.LocationRepository.GetById(locationId);
                if (location == null)
                {
                    throw new Exception("Location not found");
                }

                var startDate = fromDate ?? DateTime.Now.AddDays(-30);
                var endDate = toDate ?? DateTime.Now;

                // Get orders for this location (assuming orders have location info)
                // This would need to be implemented based on how you track orders by location
                var totalOrders = 0; // Placeholder
                var totalRevenue = 0m; // Placeholder
                var averageOrderValue = 0m; // Placeholder

                // Get delivery boys assigned to this location
                var deliveryBoys = _unitOfWork.DeliveryBoyRepository
                    .Find(db => db.LocationId == locationId)
                    .ToList();

                var activeDeliveryBoys = deliveryBoys.Count(db => db.IsActive);
                var availableDeliveryBoys = deliveryBoys.Count(db => db.IsActive && db.IsAvailable);

                return new
                {
                    Location = location,
                    TotalOrders = totalOrders,
                    TotalRevenue = totalRevenue,
                    AverageOrderValue = averageOrderValue,
                    TotalDeliveryBoys = deliveryBoys.Count,
                    ActiveDeliveryBoys = activeDeliveryBoys,
                    AvailableDeliveryBoys = availableDeliveryBoys,
                    DateRange = new { From = startDate, To = endDate }
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting location statistics: {ex.Message}");
            }
        }

        // Get locations analytics
        public dynamic GetLocationsAnalytics()
        {
            try
            {
                var totalLocations = _unitOfWork.LocationRepository.Count();
                var activeLocations = _unitOfWork.LocationRepository.Count(l => l.IsActive);

                var locationsByCity = _unitOfWork.LocationRepository
                    .Find(l => l.IsActive)
                    .GroupBy(l => l.City)
                    .Select(g => new
                    {
                        City = g.Key,
                        LocationCount = g.Count(),
                        AverageDeliveryCharge = g.Average(l => l.DeliveryCharge),
                        AverageMinOrderAmount = g.Average(l => l.MinimumOrderAmount)
                    })
                    .OrderByDescending(x => x.LocationCount)
                    .ToList();

                var locationsByState = _unitOfWork.LocationRepository
                    .Find(l => l.IsActive)
                    .GroupBy(l => l.State)
                    .Select(g => new
                    {
                        State = g.Key,
                        LocationCount = g.Count()
                    })
                    .OrderByDescending(x => x.LocationCount)
                    .ToList();

                return new
                {
                    TotalLocations = totalLocations,
                    ActiveLocations = activeLocations,
                    InactiveLocations = totalLocations - activeLocations,
                    LocationsByCity = locationsByCity,
                    LocationsByState = locationsByState,
                    AverageDeliveryCharge = _unitOfWork.LocationRepository.Find(l => l.IsActive).Average(l => (decimal?)l.DeliveryCharge) ?? 0,
                    AverageMinOrderAmount = _unitOfWork.LocationRepository.Find(l => l.IsActive).Average(l => (decimal?)l.MinimumOrderAmount) ?? 0
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting locations analytics: {ex.Message}");
            }
        }

        // Calculate distance between two coordinates using Haversine formula
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Earth's radius in kilometers

            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            var distance = R * c;

            return distance;
        }

        private double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }

        // Get delivery areas coverage
        public List<dynamic> GetDeliveryAreasCoverage()
        {
            try
            {
                var locations = _unitOfWork.LocationRepository
                    .Find(l => l.IsActive && l.Latitude.HasValue && l.Longitude.HasValue)
                    .ToList();

                return locations.Select(l => new
                {
                    LocationId = l.LocationId,
                    LocationName = l.LocationName,
                    Latitude = l.Latitude,
                    Longitude = l.Longitude,
                    DeliveryRadius = l.DeliveryRadius,
                    Address = l.Address,
                    City = l.City,
                    State = l.State,
                    Pincode = l.Pincode
                }).ToList<dynamic>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting delivery areas coverage: {ex.Message}");
            }
        }

        // Check if location can be deleted
        public bool CanDeleteLocation(int locationId)
        {
            try
            {
                // Check if any delivery boys are assigned to this location
                var hasDeliveryBoys = _unitOfWork.DeliveryBoyRepository
                    .Any(db => db.LocationId == locationId);

                // Add other checks as needed (orders, etc.)
                
                return !hasDeliveryBoys;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking if location can be deleted: {ex.Message}");
            }
        }

        // Delete location
        public bool DeleteLocation(int locationId)
        {
            try
            {
                if (!CanDeleteLocation(locationId))
                {
                    throw new Exception("Cannot delete location. It has associated records.");
                }

                var location = _unitOfWork.LocationRepository.GetById(locationId);
                if (location == null)
                {
                    throw new Exception("Location not found");
                }

                _unitOfWork.LocationRepository.Delete(location);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting location: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

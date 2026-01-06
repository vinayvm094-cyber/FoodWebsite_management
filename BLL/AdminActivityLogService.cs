using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Web;
using Newtonsoft.Json;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class AdminActivityLogService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminActivityLogService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public AdminActivityLogService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Log admin activity
        public bool LogActivity(int adminUserId, string action, string entityType = null, 
            int? entityId = null, object oldValues = null, object newValues = null, 
            bool success = true, string errorMessage = null)
        {
            try
            {
                var httpContext = HttpContext.Current;
                var ipAddress = GetClientIPAddress();
                var userAgent = httpContext?.Request.UserAgent;
                var sessionId = httpContext?.Session?.SessionID;

                var log = new AdminActivityLog
                {
                    AdminUserId = adminUserId,
                    Action = action,
                    EntityType = entityType,
                    EntityId = entityId,
                    OldValues = oldValues != null ? JsonConvert.SerializeObject(oldValues, Formatting.Indented) : null,
                    NewValues = newValues != null ? JsonConvert.SerializeObject(newValues, Formatting.Indented) : null,
                    IPAddress = ipAddress,
                    UserAgent = userAgent,
                    SessionId = sessionId,
                    Timestamp = DateTime.Now,
                    Success = success,
                    ErrorMessage = errorMessage
                };

                _unitOfWork.AdminActivityLogRepository.Insert(log);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                // Don't throw exception for logging failures to avoid breaking the main operation
                System.Diagnostics.Debug.WriteLine($"Error logging admin activity: {ex.Message}");
                return false;
            }
        }

        // Get activity logs with filtering
        public List<AdminActivityLog> GetActivityLogs(int pageNumber = 1, int pageSize = 50, 
            int? adminUserId = null, string action = null, string entityType = null, 
            DateTime? fromDate = null, DateTime? toDate = null, bool? success = null)
        {
            try
            {
                var query = _unitOfWork.AdminActivityLogRepository
                    .GetAll();

                // Apply filters
                if (adminUserId.HasValue)
                    query = query.Where(log => log.AdminUserId == adminUserId.Value);

                if (!string.IsNullOrEmpty(action))
                    query = query.Where(log => log.Action.Contains(action));

                if (!string.IsNullOrEmpty(entityType))
                    query = query.Where(log => log.EntityType == entityType);

                if (fromDate.HasValue)
                    query = query.Where(log => log.Timestamp >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(log => log.Timestamp <= toDate.Value);

                if (success.HasValue)
                    query = query.Where(log => log.Success == success.Value);

                return query.OrderByDescending(log => log.Timestamp)
                           .Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize)
                           .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting activity logs: {ex.Message}");
            }
        }

        // Get activity summary for dashboard
        public dynamic GetActivitySummary(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var startDate = fromDate ?? DateTime.Now.AddDays(-30);
                var endDate = toDate ?? DateTime.Now;

                var logs = _unitOfWork.AdminActivityLogRepository
                    .Find(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
                    .ToList();

                var totalActivities = logs.Count;
                var successfulActivities = logs.Count(log => log.Success);
                var failedActivities = logs.Count(log => !log.Success);

                var activitiesByAdmin = logs
                    .GroupBy(log => new { log.AdminUserId, AdminName = log.AdminUser.FirstName + " " + log.AdminUser.LastName })
                    .Select(g => new
                    {
                        AdminId = g.Key.AdminUserId,
                        AdminName = g.Key.AdminName,
                        ActivityCount = g.Count(),
                        SuccessRate = g.Count() > 0 ? (g.Count(l => l.Success) * 100.0 / g.Count()) : 0
                    })
                    .OrderByDescending(x => x.ActivityCount)
                    .Take(10)
                    .ToList();

                var activitiesByType = logs
                    .Where(log => !string.IsNullOrEmpty(log.EntityType))
                    .GroupBy(log => log.EntityType)
                    .Select(g => new
                    {
                        EntityType = g.Key,
                        ActivityCount = g.Count()
                    })
                    .OrderByDescending(x => x.ActivityCount)
                    .Take(10)
                    .ToList();

                var activitiesByAction = logs
                    .GroupBy(log => log.Action)
                    .Select(g => new
                    {
                        Action = g.Key,
                        ActivityCount = g.Count()
                    })
                    .OrderByDescending(x => x.ActivityCount)
                    .Take(10)
                    .ToList();

                var dailyActivities = logs
                    .GroupBy(log => log.Timestamp.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        ActivityCount = g.Count(),
                        SuccessCount = g.Count(l => l.Success),
                        FailureCount = g.Count(l => !l.Success)
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                return new
                {
                    TotalActivities = totalActivities,
                    SuccessfulActivities = successfulActivities,
                    FailedActivities = failedActivities,
                    SuccessRate = totalActivities > 0 ? (successfulActivities * 100.0 / totalActivities) : 0,
                    ActivitiesByAdmin = activitiesByAdmin,
                    ActivitiesByType = activitiesByType,
                    ActivitiesByAction = activitiesByAction,
                    DailyActivities = dailyActivities,
                    DateRange = new { From = startDate, To = endDate }
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting activity summary: {ex.Message}");
            }
        }

        // Get recent activities for dashboard
        public List<AdminActivityLog> GetRecentActivities(int count = 10)
        {
            try
            {
                return _unitOfWork.AdminActivityLogRepository
                    .GetAll()
                    .OrderByDescending(log => log.Timestamp)
                    .Take(count)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting recent activities: {ex.Message}");
            }
        }

        // Get activities by specific admin
        public List<AdminActivityLog> GetAdminActivities(int adminUserId, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                return _unitOfWork.AdminActivityLogRepository
                    .Find(log => log.AdminUserId == adminUserId)
                    .OrderByDescending(log => log.Timestamp)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting admin activities: {ex.Message}");
            }
        }

        // Get failed activities for monitoring
        public List<AdminActivityLog> GetFailedActivities(int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                return _unitOfWork.AdminActivityLogRepository
                    .Find(log => !log.Success)
                    .OrderByDescending(log => log.Timestamp)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting failed activities: {ex.Message}");
            }
        }

        // Search activities
        public List<AdminActivityLog> SearchActivities(string searchTerm, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                return _unitOfWork.AdminActivityLogRepository
                    .Find(log => log.Action.Contains(searchTerm) ||
                               log.EntityType.Contains(searchTerm) ||
                               log.AdminUser.FirstName.Contains(searchTerm) ||
                               log.AdminUser.LastName.Contains(searchTerm))
                    .OrderByDescending(log => log.Timestamp)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching activities: {ex.Message}");
            }
        }

        // Clean old logs (for maintenance)
        public bool CleanOldLogs(int daysToKeep = 90)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                var oldLogs = _unitOfWork.AdminActivityLogRepository
                    .Find(log => log.Timestamp < cutoffDate)
                    .ToList();

                foreach (var log in oldLogs)
                {
                    _unitOfWork.AdminActivityLogRepository.Delete(log);
                }

                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error cleaning old logs: {ex.Message}");
            }
        }

        // Get client IP address
        private string GetClientIPAddress()
        {
            try
            {
                var httpContext = HttpContext.Current;
                if (httpContext == null) return "Unknown";

                var request = httpContext.Request;
                
                // Check for IP in various headers (for load balancers, proxies)
                var ipAddress = request.Headers["X-Forwarded-For"] ??
                               request.Headers["X-Real-IP"] ??
                               request.Headers["CF-Connecting-IP"] ??
                               request.UserHostAddress;

                // Handle comma-separated IPs (X-Forwarded-For can contain multiple IPs)
                if (!string.IsNullOrEmpty(ipAddress) && ipAddress.Contains(","))
                {
                    ipAddress = ipAddress.Split(',')[0].Trim();
                }

                return ipAddress ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        // Helper method to log CRUD operations
        public bool LogCRUDOperation(int adminUserId, string operation, string entityType, 
            int? entityId, object entity, object originalEntity = null)
        {
            try
            {
                var action = $"{operation} {entityType}";
                
                object oldValues = null;
                object newValues = null;

                switch (operation.ToUpper())
                {
                    case "CREATE":
                        newValues = entity;
                        break;
                    case "UPDATE":
                        oldValues = originalEntity;
                        newValues = entity;
                        break;
                    case "DELETE":
                        oldValues = entity;
                        break;
                }

                return LogActivity(adminUserId, action, entityType, entityId, oldValues, newValues);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error logging CRUD operation: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

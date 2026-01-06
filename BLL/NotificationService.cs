using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Net.Mail;
using System.Text;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class NotificationService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public NotificationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Create notification
        public bool CreateNotification(int userId, string title, string message, 
            string notificationType = "System", string referenceType = null, int? referenceId = null, 
            string priority = "Normal")
        {
            try
            {
                var notification = new Notification
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    NotificationType = notificationType,
                    ReferenceType = referenceType,
                    ReferenceId = referenceId,
                    Priority = priority,
                    IsRead = false,
                    CreatedDate = DateTime.Now
                };

                _unitOfWork.NotificationRepository.Insert(notification);
                _unitOfWork.Save();

                // Send email/SMS if required
                ProcessNotificationDelivery(notification);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating notification: {ex.Message}");
            }
        }

        // Get user notifications
        public List<Notification> GetUserNotifications(int userId, int pageNumber = 1, int pageSize = 20, bool unreadOnly = false)
        {
            try
            {
                var query = _unitOfWork.NotificationRepository
                    .Find(n => n.UserId == userId && (!unreadOnly || !n.IsRead))
                    .OrderByDescending(n => n.CreatedDate);

                return query.Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize)
                           .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting user notifications: {ex.Message}");
            }
        }

        // Mark notification as read
        public bool MarkAsRead(int notificationId, int userId)
        {
            try
            {
                var notification = _unitOfWork.NotificationRepository
                    .FirstOrDefault(n => n.NotificationId == notificationId && n.UserId == userId);

                if (notification == null)
                {
                    return false;
                }

                notification.IsRead = true;
                notification.ReadDate = DateTime.Now;
                _unitOfWork.NotificationRepository.Update(notification);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error marking notification as read: {ex.Message}");
            }
        }

        // Mark all notifications as read
        public bool MarkAllAsRead(int userId)
        {
            try
            {
                var unreadNotifications = _unitOfWork.NotificationRepository
                    .Find(n => n.UserId == userId && !n.IsRead)
                    .ToList();

                foreach (var notification in unreadNotifications)
                {
                    notification.IsRead = true;
                    notification.ReadDate = DateTime.Now;
                    _unitOfWork.NotificationRepository.Update(notification);
                }

                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error marking all notifications as read: {ex.Message}");
            }
        }

        // Get unread notifications count
        public int GetUnreadCount(int userId)
        {
            try
            {
                return _unitOfWork.NotificationRepository
                    .Count(n => n.UserId == userId && !n.IsRead);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting unread count: {ex.Message}");
            }
        }

        // Delete notification
        public bool DeleteNotification(int notificationId, int userId)
        {
            try
            {
                var notification = _unitOfWork.NotificationRepository
                    .FirstOrDefault(n => n.NotificationId == notificationId && n.UserId == userId);

                if (notification == null)
                {
                    return false;
                }

                _unitOfWork.NotificationRepository.Delete(notification);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting notification: {ex.Message}");
            }
        }

        // Send order status notifications
        public bool SendOrderStatusNotification(int orderId, string status)
        {
            try
            {
                var order = _unitOfWork.OrderRepository
                    .FirstOrDefault(o => o.OrderId == orderId);

                if (order == null) return false;

                var statusMessages = new Dictionary<string, (string title, string message)>
                {
                    { "Placed", ("Order Placed", $"Your order #{orderId} has been placed successfully!") },
                    { "Confirmed", ("Order Confirmed", $"Your order #{orderId} has been confirmed and is being prepared.") },
                    { "Preparing", ("Order Being Prepared", $"Your delicious food is being prepared! Order #{orderId}") },
                    { "Ready", ("Order Ready", $"Your order #{orderId} is ready for pickup/delivery!") },
                    { "OutForDelivery", ("Out for Delivery", $"Your order #{orderId} is on the way to you!") },
                    { "Delivered", ("Order Delivered", $"Your order #{orderId} has been delivered successfully. Enjoy your meal!") },
                    { "Cancelled", ("Order Cancelled", $"Your order #{orderId} has been cancelled.") }
                };

                if (statusMessages.ContainsKey(status))
                {
                    var (title, message) = statusMessages[status];
                    return CreateNotification(order.UserId, title, message, "Order", "Order", orderId, "High");
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending order status notification: {ex.Message}");
            }
        }

        // Send promotional notifications
        public bool SendPromotionalNotification(string title, string message, List<int> userIds = null)
        {
            try
            {
                var targetUsers = userIds ?? _unitOfWork.UserRepository
                    .Find(u => u.IsActive && u.Role == "Customer")
                    .Select(u => u.UserId)
                    .ToList();

                foreach (var userId in targetUsers)
                {
                    CreateNotification(userId, title, message, "Promotion", null, null, "Normal");
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending promotional notification: {ex.Message}");
            }
        }

        // Send referral notifications
        public bool SendReferralNotification(int referrerId, int refereeId, decimal rewardAmount)
        {
            try
            {
                var referrer = _unitOfWork.UserRepository.GetById(referrerId);
                var referee = _unitOfWork.UserRepository.GetById(refereeId);

                if (referrer == null || referee == null) return false;

                // Notify referrer
                CreateNotification(referrerId, 
                    "Referral Reward Earned!", 
                    $"Congratulations! You've earned ₹{rewardAmount} for referring {referee.FirstName}. The reward has been added to your wallet.",
                    "Referral", "Referral", refereeId, "High");

                // Notify referee
                CreateNotification(refereeId,
                    "Welcome Bonus!",
                    $"Welcome to Namma Veedu RGCET! You've received ₹{rewardAmount} welcome bonus in your wallet.",
                    "Referral", "Referral", referrerId, "High");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending referral notification: {ex.Message}");
            }
        }

        // Process notification delivery (Email/SMS)
        private void ProcessNotificationDelivery(Notification notification)
        {
            try
            {
                var user = _unitOfWork.UserRepository.GetById(notification.UserId);
                if (user == null) return;

                // Send email for high priority notifications
                if (notification.Priority == "High" || notification.Priority == "Critical")
                {
                    SendEmailNotification(user, notification);
                }

                // Send SMS for critical notifications
                if (notification.Priority == "Critical")
                {
                    SendSMSNotification(user, notification);
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the notification creation
                System.Diagnostics.Debug.WriteLine($"Error processing notification delivery: {ex.Message}");
            }
        }

        // Send email notification
        private bool SendEmailNotification(User user, Notification notification)
        {
            try
            {
                // This is a simplified email sending implementation
                // In production, you would use a proper email service like SendGrid, AWS SES, etc.
                
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new System.Net.NetworkCredential("your-email@gmail.com", "your-password"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("noreply@nammaveedurgcet.com", "Namma Veedu RGCET"),
                    Subject = notification.Title,
                    Body = GenerateEmailBody(user, notification),
                    IsBodyHtml = true
                };

                mailMessage.To.Add(user.Email);

                // Uncomment to actually send emails
                // smtpClient.Send(mailMessage);

                // Update notification status
                notification.IsEmailSent = true;
                notification.EmailSentDate = DateTime.Now;
                _unitOfWork.NotificationRepository.Update(notification);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending email: {ex.Message}");
                return false;
            }
        }

        // Send SMS notification
        private bool SendSMSNotification(User user, Notification notification)
        {
            try
            {
                // This is a placeholder for SMS implementation
                // In production, you would integrate with SMS services like Twilio, AWS SNS, etc.
                
                var smsMessage = $"Namma Veedu RGCET: {notification.Title} - {notification.Message}";
                
                // Placeholder for actual SMS sending
                System.Diagnostics.Debug.WriteLine($"SMS to {user.PhoneNumber}: {smsMessage}");

                // Update notification status
                notification.IsSMSSent = true;
                notification.SMSSentDate = DateTime.Now;
                _unitOfWork.NotificationRepository.Update(notification);
                _unitOfWork.Save();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending SMS: {ex.Message}");
                return false;
            }
        }

        // Generate email body
        private string GenerateEmailBody(User user, Notification notification)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html><head><style>");
            sb.AppendLine("body { font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }");
            sb.AppendLine(".container { max-width: 600px; margin: 0 auto; background: white; padding: 20px; border-radius: 10px; }");
            sb.AppendLine(".header { background: #007bff; color: white; padding: 20px; text-align: center; border-radius: 10px 10px 0 0; }");
            sb.AppendLine(".content { padding: 20px; }");
            sb.AppendLine(".footer { background: #f8f9fa; padding: 15px; text-align: center; border-radius: 0 0 10px 10px; }");
            sb.AppendLine("</style></head><body>");
            
            sb.AppendLine("<div class='container'>");
            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<h1>Namma Veedu RGCET</h1>");
            sb.AppendLine("</div>");
            
            sb.AppendLine("<div class='content'>");
            sb.AppendLine($"<h2>Hello {user.FirstName},</h2>");
            sb.AppendLine($"<h3>{notification.Title}</h3>");
            sb.AppendLine($"<p>{notification.Message}</p>");
            sb.AppendLine("</div>");
            
            sb.AppendLine("<div class='footer'>");
            sb.AppendLine("<p>Thank you for choosing Namma Veedu RGCET!</p>");
            sb.AppendLine("<p><small>This is an automated message. Please do not reply.</small></p>");
            sb.AppendLine("</div>");
            sb.AppendLine("</div>");
            
            sb.AppendLine("</body></html>");
            
            return sb.ToString();
        }

        // Get notification analytics
        public dynamic GetNotificationAnalytics()
        {
            try
            {
                var totalNotifications = _unitOfWork.NotificationRepository.Count();
                var unreadNotifications = _unitOfWork.NotificationRepository.Count(n => !n.IsRead);
                var emailsSent = _unitOfWork.NotificationRepository.Count(n => n.IsEmailSent);
                var smsSent = _unitOfWork.NotificationRepository.Count(n => n.IsSMSSent);

                var notificationsByType = _unitOfWork.NotificationRepository.GetAll()
                    .GroupBy(n => n.NotificationType)
                    .Select(g => new { Type = g.Key, Count = g.Count() })
                    .ToList();

                var recentNotifications = _unitOfWork.NotificationRepository
                    .Count(n => n.CreatedDate >= DateTime.Now.AddDays(-7));

                return new
                {
                    TotalNotifications = totalNotifications,
                    UnreadNotifications = unreadNotifications,
                    EmailsSent = emailsSent,
                    SMSSent = smsSent,
                    NotificationsByType = notificationsByType,
                    RecentNotifications = recentNotifications,
                    ReadRate = totalNotifications > 0 ? ((totalNotifications - unreadNotifications) * 100.0 / totalNotifications) : 0
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting notification analytics: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}

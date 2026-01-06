using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class UserFavorite
    {
        [Key]
        public int FavoriteId { get; set; }

        [Required]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Food Item")]
        public int FoodItemId { get; set; }

        [Display(Name = "Added Date")]
        public DateTime AddedDate { get; set; } = DateTime.Now;

        [Display(Name = "Notes")]
        [StringLength(200)]
        public string Notes { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("FoodItemId")]
        public virtual FoodItem FoodItem { get; set; }
    }

    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Title")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Message")]
        [StringLength(1000)]
        public string Message { get; set; }

        [Display(Name = "Notification Type")]
        [StringLength(50)]
        public string NotificationType { get; set; } // Order, Promotion, System, Referral

        [Display(Name = "Reference Type")]
        [StringLength(50)]
        public string ReferenceType { get; set; } // Order, Coupon, etc.

        [Display(Name = "Reference ID")]
        public int? ReferenceId { get; set; }

        [Display(Name = "Is Read")]
        public bool IsRead { get; set; } = false;

        [Display(Name = "Is Email Sent")]
        public bool IsEmailSent { get; set; } = false;

        [Display(Name = "Is SMS Sent")]
        public bool IsSMSSent { get; set; } = false;

        [Display(Name = "Email Sent Date")]
        public DateTime? EmailSentDate { get; set; }

        [Display(Name = "SMS Sent Date")]
        public DateTime? SMSSentDate { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Read Date")]
        public DateTime? ReadDate { get; set; }

        [Display(Name = "Priority")]
        [StringLength(20)]
        public string Priority { get; set; } = "Normal"; // Low, Normal, High, Critical

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }

    public class AdminActivityLog
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        [Display(Name = "Admin User")]
        public int AdminUserId { get; set; }

        [Required]
        [Display(Name = "Action")]
        [StringLength(100)]
        public string Action { get; set; }

        [Display(Name = "Entity Type")]
        [StringLength(50)]
        public string EntityType { get; set; } // User, Order, FoodItem, Category, etc.

        [Display(Name = "Entity ID")]
        public int? EntityId { get; set; }

        [Display(Name = "Old Values")]
        [Column(TypeName = "ntext")]
        public string OldValues { get; set; }

        [Display(Name = "New Values")]
        [Column(TypeName = "ntext")]
        public string NewValues { get; set; }

        [Display(Name = "IP Address")]
        [StringLength(50)]
        public string IPAddress { get; set; }

        [Display(Name = "User Agent")]
        [StringLength(500)]
        public string UserAgent { get; set; }

        [Display(Name = "Session ID")]
        [StringLength(100)]
        public string SessionId { get; set; }

        [Display(Name = "Timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.Now;

        [Display(Name = "Success")]
        public bool Success { get; set; } = true;

        [Display(Name = "Error Message")]
        [StringLength(1000)]
        public string ErrorMessage { get; set; }

        // Navigation Properties
        [ForeignKey("AdminUserId")]
        public virtual User AdminUser { get; set; }
    }
}

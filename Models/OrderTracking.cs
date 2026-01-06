using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class OrderTracking
    {
        [Key]
        public int TrackingId { get; set; }

        [Required]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Required]
        [Display(Name = "Status")]
        [StringLength(50)]
        public string Status { get; set; } // Placed, Confirmed, Preparing, Ready, OutForDelivery, Delivered, Cancelled

        [Display(Name = "Status Description")]
        [StringLength(200)]
        public string StatusDescription { get; set; }

        [Display(Name = "Location")]
        [StringLength(200)]
        public string Location { get; set; }

        [Display(Name = "Estimated Time")]
        public DateTime? EstimatedTime { get; set; }

        [Display(Name = "Updated By")]
        public int? UpdatedBy { get; set; } // Admin or Delivery Boy ID

        [Display(Name = "Updated Date")]
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Is Current Status")]
        public bool IsCurrentStatus { get; set; } = true;

        [Display(Name = "Notes")]
        [StringLength(500)]
        public string Notes { get; set; }

        // Navigation Properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("UpdatedBy")]
        public virtual User UpdatedByUser { get; set; }
    }

    public class DeliveryBoy
    {
        [Key]
        public int DeliveryBoyId { get; set; }

        [Required]
        [Display(Name = "Name")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Phone")]
        [StringLength(15)]
        public string Phone { get; set; }

        [Display(Name = "Email")]
        [StringLength(100)]
        public string Email { get; set; }

        [Display(Name = "Address")]
        [StringLength(500)]
        public string Address { get; set; }

        [Display(Name = "User")]
        public int? UserId { get; set; }

        [Display(Name = "Vehicle Type")]
        [StringLength(50)]
        public string VehicleType { get; set; } // Bike, Car, Bicycle

        [Display(Name = "Vehicle Number")]
        [StringLength(20)]
        public string VehicleNumber { get; set; }

        [Display(Name = "License Number")]
        [StringLength(50)]
        public string LicenseNumber { get; set; }

        [Display(Name = "Location")]
        public int? LocationId { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Is Available")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Current Order")]
        public int? CurrentOrderId { get; set; }

        [Display(Name = "Total Deliveries")]
        public int TotalDeliveries { get; set; } = 0;

        [Display(Name = "Rating")]
        public decimal Rating { get; set; } = 0;

        [Display(Name = "Join Date")]
        public DateTime JoinDate { get; set; } = DateTime.Now;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Updated Date")]
        public DateTime? UpdatedDate { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }

        [ForeignKey("CurrentOrderId")]
        public virtual Order CurrentOrder { get; set; }
    }

    public class OrderDelivery
    {
        [Key]
        public int DeliveryId { get; set; }

        [Required]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Display(Name = "Delivery Boy")]
        public int? DeliveryBoyId { get; set; }

        [Display(Name = "Assigned Date")]
        public DateTime? AssignedDate { get; set; }

        [Display(Name = "Pickup Time")]
        public DateTime? PickupTime { get; set; }

        [Display(Name = "Delivery Time")]
        public DateTime? DeliveryTime { get; set; }

        [Display(Name = "Delivery Status")]
        [StringLength(50)]
        public string DeliveryStatus { get; set; } = "Pending"; // Pending, Assigned, PickedUp, Delivered

        [Display(Name = "Status")]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Alias for DeliveryStatus

        [Display(Name = "Delivery Notes")]
        [StringLength(500)]
        public string DeliveryNotes { get; set; }

        [Display(Name = "Notes")]
        [StringLength(500)]
        public string Notes { get; set; } // Alias for DeliveryNotes

        [Display(Name = "Picked Up Time")]
        public DateTime? PickedUpTime { get; set; }

        [Display(Name = "Delivered Time")]
        public DateTime? DeliveredTime { get; set; }

        [Display(Name = "Customer Rating")]
        public int? CustomerRating { get; set; } // 1-5 stars

        [Display(Name = "Customer Feedback")]
        [StringLength(500)]
        public string CustomerFeedback { get; set; }

        // Navigation Properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("DeliveryBoyId")]
        public virtual DeliveryBoy DeliveryBoy { get; set; }
    }
}

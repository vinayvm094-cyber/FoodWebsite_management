using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        [Display(Name = "Order Number")]
        [StringLength(50)]
        public string OrderNumber { get; set; }

        [Required(ErrorMessage = "Customer is required")]
        [Display(Name = "Customer")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Order date is required")]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Total amount is required")]
        [Display(Name = "Total Amount")]
        [Range(0.01, 99999.99, ErrorMessage = "Total amount must be greater than 0")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Discount Amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [Display(Name = "Tax Amount")]
        public decimal TaxAmount { get; set; } = 0;

        [Display(Name = "Delivery Charges")]
        public decimal DeliveryCharges { get; set; } = 0;

        [Display(Name = "Final Amount")]
        public decimal FinalAmount { get; set; }

        [Required(ErrorMessage = "Order status is required")]
        [Display(Name = "Order Status")]
        [StringLength(50)]
        public string OrderStatus { get; set; } = "Pending"; // Pending, Confirmed, Preparing, Ready, Delivered, Cancelled

        [Required(ErrorMessage = "Payment method is required")]
        [Display(Name = "Payment Method")]
        [StringLength(50)]
        public string PaymentMethod { get; set; } // Cash, Card, Online

        [Display(Name = "Payment Status")]
        [StringLength(50)]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Failed, Refunded

        [Display(Name = "Transaction ID")]
        [StringLength(100)]
        public string TransactionId { get; set; }

        [Required(ErrorMessage = "Delivery address is required")]
        [Display(Name = "Delivery Address")]
        [StringLength(1000)]
        public string DeliveryAddress { get; set; }

        [Display(Name = "Customer Phone")]
        [StringLength(15)]
        public string CustomerPhone { get; set; }

        [Display(Name = "Special Instructions")]
        [StringLength(500)]
        public string SpecialInstructions { get; set; }

        [Display(Name = "Estimated Delivery Time")]
        public DateTime? EstimatedDeliveryTime { get; set; }

        [Display(Name = "Actual Delivery Time")]
        public DateTime? ActualDeliveryTime { get; set; }

        [Display(Name = "Cancelled Date")]
        public DateTime? CancelledDate { get; set; }

        [Display(Name = "Cancellation Reason")]
        [StringLength(500)]
        public string CancellationReason { get; set; }

        [Display(Name = "Updated Date")]
        public DateTime? UpdatedDate { get; set; }

        // Foreign Key
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Navigation Properties
        public virtual ICollection<OrderItem> OrderItems { get; set; }

        // Computed Properties
        [NotMapped]
        [Display(Name = "Customer Name")]
        public string CustomerName => User?.FullName ?? "";

        [NotMapped]
        [Display(Name = "Items Count")]
        public int ItemsCount { get; set; } = 0;

        [NotMapped]
        [Display(Name = "Status Display")]
        public string StatusDisplay
        {
            get
            {
                switch (OrderStatus)
                {
                    case "Pending":
                        return "Order Placed";
                    case "Confirmed":
                        return "Order Confirmed";
                    case "Preparing":
                        return "Being Prepared";
                    case "Ready":
                        return "Ready for Pickup/Delivery";
                    case "Delivered":
                        return "Delivered";
                    case "Cancelled":
                        return "Cancelled";
                    default:
                        return OrderStatus;
                }
            }
        }

        [NotMapped]
        [Display(Name = "Can Cancel")]
        public bool CanCancel => OrderStatus == "Pending" || OrderStatus == "Confirmed";

        [NotMapped]
        [Display(Name = "Is Completed")]
        public bool IsCompleted => OrderStatus == "Delivered" || OrderStatus == "Cancelled";

        public Order()
        {
            OrderItems = new HashSet<OrderItem>();
            OrderNumber = GenerateOrderNumber();
        }

        private string GenerateOrderNumber()
        {
            return "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100, 999);
        }
    }
}

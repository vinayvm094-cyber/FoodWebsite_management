using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } // Credit Card, Debit Card, UPI, Cash on Delivery

        [Required]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; } // Pending, Processing, Completed, Failed, Refunded

        [StringLength(100)]
        [Display(Name = "Transaction ID")]
        public string TransactionId { get; set; }

        [StringLength(50)]
        [Display(Name = "Payment Gateway")]
        public string PaymentGateway { get; set; } // Razorpay, Stripe, PayPal, etc.

        // Card Details (encrypted/tokenized in production)
        [StringLength(4)]
        [Display(Name = "Card Last 4 Digits")]
        public string CardLastFourDigits { get; set; }

        [StringLength(20)]
        [Display(Name = "Card Type")]
        public string CardType { get; set; } // Visa, MasterCard, Amex, etc.

        // UPI Details
        [StringLength(100)]
        [Display(Name = "UPI ID")]
        public string UpiId { get; set; }

        [Display(Name = "Payment Date")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Display(Name = "Processing Date")]
        public DateTime? ProcessingDate { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Payment Notes")]
        public string PaymentNotes { get; set; }

        [StringLength(1000)]
        [Display(Name = "Payment Details")]
        public string PaymentDetails { get; set; }

        [StringLength(200)]
        [Display(Name = "Failure Reason")]
        public string FailureReason { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Updated Date")]
        public DateTime? UpdatedDate { get; set; }

        // Navigation Properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Computed Properties
        [NotMapped]
        public string StatusBadgeClass
        {
            get
            {
                return PaymentStatus?.ToLower() switch
                {
                    "completed" => "bg-success",
                    "processing" => "bg-warning",
                    "pending" => "bg-info",
                    "failed" => "bg-danger",
                    "refunded" => "bg-secondary",
                    _ => "bg-light"
                };
            }
        }

        [NotMapped]
        public string StatusIcon
        {
            get
            {
                return PaymentStatus?.ToLower() switch
                {
                    "completed" => "fas fa-check-circle",
                    "processing" => "fas fa-spinner fa-spin",
                    "pending" => "fas fa-clock",
                    "failed" => "fas fa-times-circle",
                    "refunded" => "fas fa-undo",
                    _ => "fas fa-question-circle"
                };
            }
        }

        [NotMapped]
        public string PaymentMethodIcon
        {
            get
            {
                return PaymentMethod?.ToLower() switch
                {
                    "credit card" => "fas fa-credit-card",
                    "debit card" => "fas fa-credit-card",
                    "upi" => "fas fa-mobile-alt",
                    "cash on delivery" => "fas fa-money-bill-wave",
                    "net banking" => "fas fa-university",
                    "wallet" => "fas fa-wallet",
                    _ => "fas fa-payment"
                };
            }
        }

        [NotMapped]
        [Display(Name = "Masked Card Number")]
        public string MaskedCardNumber
        {
            get
            {
                if (!string.IsNullOrEmpty(CardLastFourDigits))
                {
                    return $"**** **** **** {CardLastFourDigits}";
                }
                return string.Empty;
            }
        }
    }
}

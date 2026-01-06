using System;
using System.ComponentModel.DataAnnotations;

namespace NammaVeeduRGCET.Models
{
    public class PaymentViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        [Required(ErrorMessage = "Please select a payment method")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        // Card Payment Fields
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; }

        [Display(Name = "Cardholder Name")]
        public string CardHolderName { get; set; }

        [Display(Name = "Expiry Month")]
        public string ExpiryMonth { get; set; }

        [Display(Name = "Expiry Year")]
        public string ExpiryYear { get; set; }

        [Display(Name = "CVV")]
        public string CVV { get; set; }

        // UPI Payment Fields
        [Display(Name = "UPI ID")]
        public string UpiId { get; set; }

        // Net Banking Fields
        [Display(Name = "Bank")]
        public string BankName { get; set; }

        // Additional Fields
        [Display(Name = "Save Card for Future Use")]
        public bool SaveCard { get; set; }

        public string ReturnUrl { get; set; }
    }

    public class PaymentProcessViewModel
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; }
        public string TransactionId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string StatusMessage { get; set; }
        public bool IsSuccess { get; set; }
    }

    public class PaymentReceiptViewModel
    {
        public Payment Payment { get; set; }
        public Order Order { get; set; }
        public User Customer { get; set; }
        public System.Collections.Generic.List<OrderItem> OrderItems { get; set; }
        public string CompanyName { get; set; } = "FoodHub Restaurant";
        public string CompanyAddress { get; set; } = "123 Food Street, Cuisine City, FC 12345";
        public string CompanyPhone { get; set; } = "+1 (555) 123-4567";
        public string CompanyEmail { get; set; } = "info@foodhub.com";
        public string ReceiptNumber { get; set; }
        public DateTime GeneratedDate { get; set; } = DateTime.Now;
    }

    public class CardPaymentRequest
    {
        [Required]
        public string CardNumber { get; set; }

        [Required]
        public string CardHolderName { get; set; }

        [Required]
        public string ExpiryMonth { get; set; }

        [Required]
        public string ExpiryYear { get; set; }

        [Required]
        public string CVV { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public int OrderId { get; set; }
    }

    public class UpiPaymentRequest
    {
        [Required]
        public string UpiId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public int OrderId { get; set; }
    }

    public class PaymentResponse
    {
        public bool Success { get; set; }
        public string TransactionId { get; set; }
        public string PaymentStatus { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public DateTime ProcessedAt { get; set; } = DateTime.Now;
    }
}

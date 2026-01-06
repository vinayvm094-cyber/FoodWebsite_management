using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class Wallet
    {
        [Key]
        public int WalletId { get; set; }

        [Required]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Balance")]
        public decimal Balance { get; set; } = 0.00m;

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Updated Date")]
        public DateTime? UpdatedDate { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<WalletTransaction> WalletTransactions { get; set; }

        public Wallet()
        {
            WalletTransactions = new HashSet<WalletTransaction>();
        }
    }

    public class WalletTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        [Display(Name = "Wallet")]
        public int WalletId { get; set; }

        [Required]
        [Display(Name = "Transaction Type")]
        [StringLength(20)]
        public string TransactionType { get; set; } // Credit, Debit, Refund

        [Required]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Display(Name = "Description")]
        [StringLength(500)]
        public string Description { get; set; }

        [Display(Name = "Reference Type")]
        [StringLength(50)]
        public string ReferenceType { get; set; } // Order, TopUp, Refund, Referral

        [Display(Name = "Reference ID")]
        public int? ReferenceId { get; set; }

        [Display(Name = "Balance Before")]
        public decimal BalanceBefore { get; set; }

        [Display(Name = "Balance After")]
        public decimal BalanceAfter { get; set; }

        [Display(Name = "Transaction Date")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Display(Name = "Status")]
        [StringLength(20)]
        public string Status { get; set; } = "Completed"; // Pending, Completed, Failed

        // Navigation Properties
        [ForeignKey("WalletId")]
        public virtual Wallet Wallet { get; set; }
    }

    public class WalletTopUp
    {
        [Key]
        public int TopUpId { get; set; }

        [Required]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Display(Name = "Payment Method")]
        [StringLength(50)]
        public string PaymentMethod { get; set; } // UPI, Card, NetBanking

        [Display(Name = "Payment Reference")]
        [StringLength(100)]
        public string PaymentReference { get; set; }

        [Display(Name = "Status")]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Completed Date")]
        public DateTime? CompletedDate { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}

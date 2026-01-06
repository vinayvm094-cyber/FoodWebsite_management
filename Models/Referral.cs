using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class ReferralProgram
    {
        [Key]
        public int ProgramId { get; set; }

        [Required]
        [Display(Name = "Program Name")]
        [StringLength(100)]
        public string ProgramName { get; set; }

        [Display(Name = "Referrer Reward")]
        public decimal ReferrerReward { get; set; } = 50.00m;

        [Display(Name = "Referee Reward")]
        public decimal RefereeReward { get; set; } = 25.00m;

        [Display(Name = "Reward Type")]
        [StringLength(20)]
        public string RewardType { get; set; } = "Wallet"; // Wallet, Discount, Points

        [Display(Name = "Minimum Order Amount")]
        public decimal MinimumOrderAmount { get; set; } = 100.00m;

        [Display(Name = "Maximum Referrals")]
        public int? MaximumReferrals { get; set; }

        [Display(Name = "Valid From")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "Valid Until")]
        public DateTime? ValidUntil { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<UserReferral> UserReferrals { get; set; }

        public ReferralProgram()
        {
            UserReferrals = new HashSet<UserReferral>();
        }
    }

    public class UserReferral
    {
        [Key]
        public int ReferralId { get; set; }

        [Required]
        [Display(Name = "Referrer")]
        public int ReferrerId { get; set; }

        [Required]
        [Display(Name = "Referee")]
        public int RefereeId { get; set; }

        [Required]
        [Display(Name = "Referral Code")]
        [StringLength(20)]
        public string ReferralCode { get; set; }

        [Display(Name = "Program")]
        public int ProgramId { get; set; }

        [Display(Name = "Status")]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Expired

        [Display(Name = "Referrer Reward Given")]
        public bool ReferrerRewardGiven { get; set; } = false;

        [Display(Name = "Referee Reward Given")]
        public bool RefereeRewardGiven { get; set; } = false;

        [Display(Name = "First Order Date")]
        public DateTime? FirstOrderDate { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Completed Date")]
        public DateTime? CompletedDate { get; set; }

        // Navigation Properties
        [ForeignKey("ReferrerId")]
        public virtual User Referrer { get; set; }

        [ForeignKey("RefereeId")]
        public virtual User Referee { get; set; }

        [ForeignKey("ProgramId")]
        public virtual ReferralProgram Program { get; set; }
    }

    public class Coupon
    {
        [Key]
        public int CouponId { get; set; }

        [Required]
        [Display(Name = "Coupon Code")]
        [StringLength(20)]
        public string CouponCode { get; set; }

        [Required]
        [Display(Name = "Coupon Name")]
        [StringLength(100)]
        public string CouponName { get; set; }

        [Display(Name = "Description")]
        [StringLength(500)]
        public string Description { get; set; }

        [Display(Name = "Discount Type")]
        [StringLength(20)]
        public string DiscountType { get; set; } = "Percentage"; // Percentage, Fixed

        [Display(Name = "Discount Value")]
        public decimal DiscountValue { get; set; }

        [Display(Name = "Maximum Discount")]
        public decimal? MaximumDiscount { get; set; }

        [Display(Name = "Minimum Order Amount")]
        public decimal MinimumOrderAmount { get; set; } = 0.00m;

        [Display(Name = "Usage Limit")]
        public int? UsageLimit { get; set; }

        [Display(Name = "Usage Count")]
        public int UsageCount { get; set; } = 0;

        [Display(Name = "User Limit")]
        public int? UserLimit { get; set; } = 1;

        [Display(Name = "Valid From")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "Valid Until")]
        public DateTime ValidUntil { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created By")]
        public int CreatedBy { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }

        public virtual ICollection<CouponUsage> CouponUsages { get; set; }

        public Coupon()
        {
            CouponUsages = new HashSet<CouponUsage>();
        }
    }

    public class CouponUsage
    {
        [Key]
        public int UsageId { get; set; }

        [Required]
        [Display(Name = "Coupon")]
        public int CouponId { get; set; }

        [Required]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Display(Name = "Discount Amount")]
        public decimal DiscountAmount { get; set; }

        [Display(Name = "Used Date")]
        public DateTime UsedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("CouponId")]
        public virtual Coupon Coupon { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
    }
}

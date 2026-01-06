using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class Discount
    {
        [Key]
        public int DiscountId { get; set; }

        [Required(ErrorMessage = "Discount name is required")]
        [Display(Name = "Discount Name")]
        [StringLength(100, ErrorMessage = "Discount name cannot exceed 100 characters")]
        public string DiscountName { get; set; }

        [Required(ErrorMessage = "Discount code is required")]
        [Display(Name = "Discount Code")]
        [StringLength(50, ErrorMessage = "Discount code cannot exceed 50 characters")]
        [Index(IsUnique = true)]
        public string DiscountCode { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Discount type is required")]
        [Display(Name = "Discount Type")]
        [StringLength(20)]
        public string DiscountType { get; set; } // Percentage, FixedAmount

        [Required(ErrorMessage = "Discount value is required")]
        [Display(Name = "Discount Value")]
        [Range(0.01, 9999.99, ErrorMessage = "Discount value must be greater than 0")]
        public decimal DiscountValue { get; set; }

        [Display(Name = "Minimum Order Amount")]
        public decimal MinimumOrderAmount { get; set; } = 0;

        [Display(Name = "Maximum Discount Amount")]
        public decimal MaximumDiscountAmount { get; set; } = 0;

        [Display(Name = "Usage Limit")]
        public int UsageLimit { get; set; } = 0; // 0 means unlimited

        [Display(Name = "Used Count")]
        public int UsedCount { get; set; } = 0;

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Updated Date")]
        public DateTime? UpdatedDate { get; set; }

        // Computed Properties
        [NotMapped]
        [Display(Name = "Is Valid")]
        public bool IsValid
        {
            get
            {
                return IsActive &&
                       DateTime.Now >= StartDate &&
                       DateTime.Now <= EndDate &&
                       (UsageLimit == 0 || UsedCount < UsageLimit);
            }
        }

        [NotMapped]
        [Display(Name = "Remaining Uses")]
        public int RemainingUses
        {
            get
            {
                if (UsageLimit == 0) return int.MaxValue;
                var remaining = UsageLimit - UsedCount;
                return remaining < 0 ? 0 : remaining;
            }
        }

        [NotMapped]
        [Display(Name = "Status")]
        public string Status
        {
            get
            {
                if (!IsActive) return "Inactive";
                if (DateTime.Now < StartDate) return "Not Started";
                if (DateTime.Now > EndDate) return "Expired";
                if (UsageLimit > 0 && UsedCount >= UsageLimit) return "Limit Reached";
                return "Active";
            }
        }
    }
}

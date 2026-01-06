using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required(ErrorMessage = "User is required")]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Display(Name = "Food Item")]
        public int? FoodItemId { get; set; }

        [Display(Name = "Order")]
        public int? OrderId { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Display(Name = "Rating")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Review title is required")]
        [Display(Name = "Review Title")]
        [StringLength(200, ErrorMessage = "Review title cannot exceed 200 characters")]
        public string ReviewTitle { get; set; }

        [Required(ErrorMessage = "Review comment is required")]
        [Display(Name = "Review Comment")]
        [StringLength(2000, ErrorMessage = "Review comment cannot exceed 2000 characters")]
        public string ReviewComment { get; set; }

        [Display(Name = "Is Approved")]
        public bool IsApproved { get; set; } = false;

        [Display(Name = "Is Featured")]
        public bool IsFeatured { get; set; } = false;

        [Display(Name = "Admin Response")]
        [StringLength(1000, ErrorMessage = "Admin response cannot exceed 1000 characters")]
        public string AdminResponse { get; set; }

        [Display(Name = "Response Date")]
        public DateTime? ResponseDate { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Updated Date")]
        public DateTime? UpdatedDate { get; set; }

        // Foreign Keys
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("FoodItemId")]
        public virtual FoodItem FoodItem { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        // Computed Properties
        [NotMapped]
        [Display(Name = "Customer Name")]
        public string CustomerName => User?.FullName ?? "";

        [NotMapped]
        [Display(Name = "Food Name")]
        public string FoodName => FoodItem?.FoodName ?? "General Feedback";

        [NotMapped]
        [Display(Name = "Rating Stars")]
        public string RatingStars
        {
            get
            {
                string stars = "";
                for (int i = 1; i <= 5; i++)
                {
                    stars += i <= Rating ? "★" : "☆";
                }
                return stars;
            }
        }

        [NotMapped]
        [Display(Name = "Status")]
        public string Status => IsApproved ? "Approved" : "Pending";

        [NotMapped]
        [Display(Name = "Has Response")]
        public bool HasResponse => !string.IsNullOrEmpty(AdminResponse);
    }
}

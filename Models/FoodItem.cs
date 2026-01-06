using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }

        [Required(ErrorMessage = "Food name is required")]
        [StringLength(100, ErrorMessage = "Food name cannot exceed 100 characters")]
        [Display(Name = "Food Name")]
        public string FoodName { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 9999.99, ErrorMessage = "Price must be between 0.01 and 9999.99")]
        public decimal Price { get; set; }

        [Display(Name = "Discount Percentage")]
        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
        public decimal DiscountPercentage { get; set; } = 0;

        [Display(Name = "Food Image")]
        public string FoodImage { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Is Available")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Is Vegetarian")]
        public bool IsVegetarian { get; set; } = false;

        [Display(Name = "Is Spicy")]
        public bool IsSpicy { get; set; } = false;

        [Display(Name = "Preparation Time (minutes)")]
        [Range(1, 300, ErrorMessage = "Preparation time must be between 1 and 300 minutes")]
        public int PreparationTime { get; set; } = 30;

        [Display(Name = "Stock Quantity")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set; } = 0;

        [Display(Name = "Ingredients")]
        [StringLength(2000, ErrorMessage = "Ingredients cannot exceed 2000 characters")]
        public string Ingredients { get; set; }

        [Display(Name = "Nutritional Info")]
        [StringLength(1000, ErrorMessage = "Nutritional info cannot exceed 1000 characters")]
        public string NutritionalInfo { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Updated Date")]
        public DateTime? UpdatedDate { get; set; }

        // Foreign Key
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        // Navigation Properties
        public virtual ICollection<OrderItem> OrderItems { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }
        public virtual ICollection<Feedback> Feedbacks { get; set; }

        // Computed Properties
        [NotMapped]
        [Display(Name = "Discounted Price")]
        public decimal DiscountedPrice
        {
            get
            {
                if (DiscountPercentage > 0)
                {
                    return Price - (Price * DiscountPercentage / 100);
                }
                return Price;
            }
        }

        [NotMapped]
        [Display(Name = "Discount Amount")]
        public decimal DiscountAmount => Price - DiscountedPrice;

        [NotMapped]
        [Display(Name = "Average Rating")]
        public double AverageRating { get; set; } = 0;

        [NotMapped]
        [Display(Name = "Total Reviews")]
        public int TotalReviews { get; set; } = 0;

        [NotMapped]
        public bool IsInStock => StockQuantity > 0;

        public FoodItem()
        {
            OrderItems = new HashSet<OrderItem>();
            CartItems = new HashSet<CartItem>();
            Feedbacks = new HashSet<Feedback>();
        }
    }
}

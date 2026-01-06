using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        [Required(ErrorMessage = "User is required")]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Food item is required")]
        [Display(Name = "Food Item")]
        public int FoodItemId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Display(Name = "Quantity")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }

        [Display(Name = "Special Instructions")]
        [StringLength(500)]
        public string SpecialInstructions { get; set; }

        [Display(Name = "Added Date")]
        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Foreign Keys
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("FoodItemId")]
        public virtual FoodItem FoodItem { get; set; }

        // Computed Properties
        [NotMapped]
        [Display(Name = "Food Name")]
        public string FoodName => FoodItem?.FoodName ?? "";

        [NotMapped]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice => FoodItem?.DiscountedPrice ?? 0;

        [NotMapped]
        [Display(Name = "Total Price")]
        public decimal TotalPrice => UnitPrice * Quantity;

        [NotMapped]
        [Display(Name = "Food Image")]
        public string FoodImage => FoodItem?.FoodImage ?? "";

        [NotMapped]
        [Display(Name = "Is Available")]
        public bool IsAvailable => FoodItem?.IsAvailable ?? false;

        [NotMapped]
        [Display(Name = "Is In Stock")]
        public bool IsInStock => FoodItem?.IsInStock ?? false;
    }
}

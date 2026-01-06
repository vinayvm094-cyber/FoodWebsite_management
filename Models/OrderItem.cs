using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        [Required(ErrorMessage = "Order is required")]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Food item is required")]
        [Display(Name = "Food Item")]
        public int FoodItemId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Display(Name = "Quantity")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Unit price is required")]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "Discount Amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [Display(Name = "Total Price")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Special Instructions")]
        [StringLength(500)]
        public string SpecialInstructions { get; set; }

        // Foreign Keys
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("FoodItemId")]
        public virtual FoodItem FoodItem { get; set; }

        // Computed Properties
        [NotMapped]
        [Display(Name = "Food Name")]
        public string FoodName => FoodItem?.FoodName ?? "";

        [NotMapped]
        [Display(Name = "Subtotal")]
        public decimal Subtotal => (UnitPrice * Quantity) - DiscountAmount;
    }
}

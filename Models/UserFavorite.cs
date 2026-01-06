// This file is a duplicate - the UserFavorite class is already defined in Favorites.cs
// This file should be removed from the project
    {
        [Key]
        public int FavoriteId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int FoodItemId { get; set; }

        [Required]
        public DateTime AddedDate { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("FoodItemId")]
        public virtual FoodItem FoodItem { get; set; }
    }
}

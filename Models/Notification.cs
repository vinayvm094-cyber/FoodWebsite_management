// This file is a duplicate - removing to avoid conflicts
// The Notification class should be defined elsewhere or this file should be removed from the project
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(1000)]
        public string Message { get; set; }

        [StringLength(50)]
        public string NotificationType { get; set; } = "System"; // System, Order, Promotion, etc.

        [StringLength(50)]
        public string ReferenceType { get; set; }

        public int? ReferenceId { get; set; }

        [StringLength(20)]
        public string Priority { get; set; } = "Normal"; // Low, Normal, High, Critical

        public bool IsRead { get; set; } = false;

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? ReadDate { get; set; }

        public bool IsEmailSent { get; set; } = false;

        public DateTime? EmailSentDate { get; set; }

        public bool IsSMSSent { get; set; } = false;

        public DateTime? SMSSentDate { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}

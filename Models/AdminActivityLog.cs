// This file is a duplicate - removing to avoid conflicts
// The AdminActivityLog class should be defined elsewhere or this file should be removed from the project
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public int AdminUserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Action { get; set; }

        [StringLength(100)]
        public string EntityType { get; set; }

        public int? EntityId { get; set; }

        [Column(TypeName = "ntext")]
        public string OldValues { get; set; }

        [Column(TypeName = "ntext")]
        public string NewValues { get; set; }

        [StringLength(45)]
        public string IPAddress { get; set; }

        [StringLength(500)]
        public string UserAgent { get; set; }

        [StringLength(100)]
        public string SessionId { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

        public bool Success { get; set; } = true;

        [StringLength(1000)]
        public string ErrorMessage { get; set; }

        // Navigation Properties
        [ForeignKey("AdminUserId")]
        public virtual User AdminUser { get; set; }
    }
}

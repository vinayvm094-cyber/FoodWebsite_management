// This file is a duplicate - the DeliveryBoy class is already defined in OrderTracking.cs
// This file should be removed from the project
    {
        [Key]
        public int DeliveryBoyId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(15)]
        public string Phone { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(50)]
        public string VehicleType { get; set; }

        [StringLength(20)]
        public string VehicleNumber { get; set; }

        [StringLength(50)]
        public string LicenseNumber { get; set; }

        public int? LocationId { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsAvailable { get; set; } = true;

        public int? CurrentOrderId { get; set; }

        public int TotalDeliveries { get; set; } = 0;

        public decimal Rating { get; set; } = 0;

        public DateTime JoinDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        // Navigation Properties
        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }

        [ForeignKey("CurrentOrderId")]
        public virtual Order CurrentOrder { get; set; }
    }
}

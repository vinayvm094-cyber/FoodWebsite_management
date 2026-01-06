// This file is a duplicate - the UserReferral class is already defined in Referral.cs
// This file should be removed from the project
// All content commented out to avoid conflicts

/*
    {
        [Key]
        public int ReferralId { get; set; }

        [Required]
        public int ReferrerId { get; set; }

        [Required]
        public int RefereeId { get; set; }

        [Required]
        public int ProgramId { get; set; }

        [Required]
        [StringLength(20)]
        public string ReferralCode { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Expired

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? FirstOrderDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        public bool ReferrerRewardGiven { get; set; } = false;

        public bool RefereeRewardGiven { get; set; } = false;

        [StringLength(500)]
        public string Notes { get; set; }

        // Navigation Properties
        [ForeignKey("ReferrerId")]
        public virtual User Referrer { get; set; }

        [ForeignKey("RefereeId")]
        public virtual User Referee { get; set; }

        [ForeignKey("ProgramId")]
        public virtual ReferralProgram Program { get; set; }
    }
}
*/

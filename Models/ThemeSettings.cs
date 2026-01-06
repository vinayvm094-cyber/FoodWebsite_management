using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class ThemeSettings
    {
        [Key]
        public int SettingId { get; set; }

        [Required]
        [Display(Name = "Setting Key")]
        [StringLength(100)]
        public string SettingKey { get; set; }

        [Required]
        [Display(Name = "Setting Value")]
        [StringLength(1000)]
        public string SettingValue { get; set; }

        [Display(Name = "Setting Type")]
        [StringLength(50)]
        public string SettingType { get; set; } // Color, Image, Text, Number

        [Display(Name = "Category")]
        [StringLength(50)]
        public string Category { get; set; } // Theme, Layout, Banner

        [Display(Name = "Description")]
        [StringLength(200)]
        public string Description { get; set; }

        [Display(Name = "Setting Name")]
        [StringLength(100)]
        public string SettingName { get; set; }

        [Display(Name = "Possible Values")]
        [StringLength(500)]
        public string PossibleValues { get; set; } // Comma-separated values for select options

        [Display(Name = "Minimum Value")]
        public int? MinValue { get; set; } // For number inputs

        [Display(Name = "Maximum Value")]
        public int? MaxValue { get; set; } // For number inputs

        [Display(Name = "Updated By")]
        public int? UpdatedBy { get; set; }

        [Display(Name = "Updated Date")]
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("UpdatedBy")]
        public virtual User UpdatedByUser { get; set; }
    }
}

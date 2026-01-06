using System;
using System.ComponentModel.DataAnnotations;

namespace NammaVeeduRGCET.Models
{
    public class SiteSetting
    {
        [Key]
        public int SettingId { get; set; }

        [Required(ErrorMessage = "Setting key is required")]
        [Display(Name = "Setting Key")]
        [StringLength(100, ErrorMessage = "Setting key cannot exceed 100 characters")]
        public string SettingKey { get; set; }

        [Required(ErrorMessage = "Setting value is required")]
        [Display(Name = "Setting Value")]
        [StringLength(2000, ErrorMessage = "Setting value cannot exceed 2000 characters")]
        public string SettingValue { get; set; }

        [Display(Name = "Setting Description")]
        [StringLength(500, ErrorMessage = "Setting description cannot exceed 500 characters")]
        public string SettingDescription { get; set; }

        [Display(Name = "Setting Category")]
        [StringLength(50, ErrorMessage = "Setting category cannot exceed 50 characters")]
        public string SettingCategory { get; set; } = "General";

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Updated Date")]
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Updated By")]
        [StringLength(100)]
        public string UpdatedBy { get; set; }
    }
}

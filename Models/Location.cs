using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NammaVeeduRGCET.Models
{
    public class Location
    {
        [Key]
        public int LocationId { get; set; }

        [Required]
        [Display(Name = "Location Name")]
        [StringLength(100)]
        public string LocationName { get; set; }

        [Required]
        [Display(Name = "Address")]
        [StringLength(500)]
        public string Address { get; set; }

        [Display(Name = "City")]
        [StringLength(100)]
        public string City { get; set; }

        [Display(Name = "State")]
        [StringLength(100)]
        public string State { get; set; }

        [Display(Name = "Pincode")]
        [StringLength(10)]
        public string Pincode { get; set; }

        [Display(Name = "Phone")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Display(Name = "Email")]
        [StringLength(100)]
        public string Email { get; set; }

        [Display(Name = "Latitude")]
        public decimal? Latitude { get; set; }

        [Display(Name = "Longitude")]
        public decimal? Longitude { get; set; }

        [Display(Name = "Delivery Radius")]
        public decimal DeliveryRadius { get; set; } = 5.00m; // in KM

        [Display(Name = "Minimum Order Amount")]
        public decimal MinimumOrderAmount { get; set; } = 100.00m;

        [Display(Name = "Delivery Charge")]
        public decimal DeliveryCharge { get; set; } = 30.00m;

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Operating Hours")]
        [StringLength(200)]
        public string OperatingHours { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

using System.ComponentModel.DataAnnotations;

namespace ASP_Net_MVC.Models
{
    public class AddressModel
    {
        [Required]
        [Display(Name = "Street Address")]
        public int StreetAddress { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Province { get; set; }

        [Display(Name = "Zip Code")]
        [StringLength(7, MinimumLength = 6)]
        public string ZipCode { get; set; }
    }
}

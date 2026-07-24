using System.ComponentModel.DataAnnotations;

namespace BloodBankApp.Models
{
    // This class mirrors what "dotnet ef dbcontext scaffold" generates
    // from the Donor table created in SSMS.
    public class Donor
    {
        [Key]
        public int DonorId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Blood group is required.")]
        [StringLength(5)]
        public string BloodGroup { get; set; }

        [Required(ErrorMessage = "Contact number is required.")]
        [StringLength(20)]
        public string ContactNo { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50)]
        public string City { get; set; }

        public DateTime? LastDonationDate { get; set; }

        // Navigation property (one Donor -> many Donations)
        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}

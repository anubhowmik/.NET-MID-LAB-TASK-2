using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodBankApp.Models
{
    // This class mirrors what "dotnet ef dbcontext scaffold" generates
    // from the Donation table created in SSMS.
    public class Donation
    {
        [Key]
        public int DonationId { get; set; }

        [Required(ErrorMessage = "Donor is required.")]
        public int DonorId { get; set; }

        [Required(ErrorMessage = "Donation date is required.")]
        [DataType(DataType.Date)]
        public DateTime DonationDate { get; set; }

        [Required(ErrorMessage = "Volume (mL) is required.")]
        [Range(1, 2000, ErrorMessage = "Volume must be between 1 and 2000 mL.")]
        public int VolumeMl { get; set; }

        [StringLength(100)]
        public string? CampName { get; set; }

        // Navigation property (many Donations -> one Donor)
        [ForeignKey("DonorId")]
        public virtual Donor Donor { get; set; }
    }
}

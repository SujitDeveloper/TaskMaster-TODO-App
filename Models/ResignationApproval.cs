using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResignationAPI.Models
{
    public class ResignationApproval
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(ResignationRequest))]
        public int ResignationRequestId { get; set; }

        public ResignationRequest? ResignationRequest { get; set; }

        [Required]
        [StringLength(50)]
        public string ApproverRole { get; set; } = string.Empty; // Manager | HR

        [Required]
        [StringLength(256)]
        public string ApproverEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Decision { get; set; } = string.Empty; // Approved | Rejected

        [StringLength(2000)]
        public string? Comments { get; set; }

        [Required]
        public DateTime DecidedAt { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ResignationAPI.Dtos
{
    public class ResignationDecisionDto
    {
        [Required]
        [StringLength(200)]
        public string Token { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Comments { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ResignationAPI.Dtos
{
    public class ResignationCreateDto
    {
        [Required]
        [StringLength(50)]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string EmployeeName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string EmployeeEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string ManagerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string ManagerEmail { get; set; } = string.Empty;

        [Required]
        public DateTime LastWorkingDay { get; set; }

        [Required]
        [StringLength(2000)]
        public string Reason { get; set; } = string.Empty;
    }
}

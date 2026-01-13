using System.ComponentModel.DataAnnotations;

namespace ResignationAPI.Models
{
    public class ResignationRequest
    {
        [Key]
        public int Id { get; set; }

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
        public DateTime RequestDate { get; set; }

        [Required]
        public DateTime LastWorkingDay { get; set; }

        [Required]
        [StringLength(2000)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = WorkflowStatuses.PendingManager;

        public string? ManagerComments { get; set; }
        public string? HrComments { get; set; }

        // Approval tokens (never return these to clients)
        [StringLength(200)]
        public string? ManagerApprovalToken { get; set; }
        public DateTime? ManagerTokenExpiresAt { get; set; }

        [StringLength(200)]
        public string? HrApprovalToken { get; set; }
        public DateTime? HrTokenExpiresAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }
    }

    public static class WorkflowStatuses
    {
        public const string PendingManager = "PendingManager";
        public const string RejectedByManager = "RejectedByManager";
        public const string PendingHR = "PendingHR";
        public const string RejectedByHR = "RejectedByHR";
        public const string Approved = "Approved";
    }
}

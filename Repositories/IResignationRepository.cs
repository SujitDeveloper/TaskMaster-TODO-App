using ResignationAPI.Models;

namespace ResignationAPI.Repositories
{
    public interface IResignationRepository
    {
        Task<IEnumerable<ResignationRequest>> GetAllAsync();
        Task<ResignationRequest?> GetByIdAsync(int id);
        Task<IEnumerable<ResignationRequest>> GetByEmployeeIdAsync(string employeeId);
        Task<ResignationRequest> CreateAsync(ResignationRequest request);
        Task<ResignationRequest> UpdateAsync(ResignationRequest request);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ResignationRequest>> GetByStatusAsync(string status);

        Task AddApprovalAsync(ResignationApproval approval);
        Task<IReadOnlyList<ResignationApproval>> GetApprovalsAsync(int resignationRequestId);
    }
} 
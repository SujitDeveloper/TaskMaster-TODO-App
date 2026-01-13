using Microsoft.EntityFrameworkCore;
using ResignationAPI.Data;
using ResignationAPI.Models;

namespace ResignationAPI.Repositories
{
    public class ResignationRepository : IResignationRepository
    {
        private readonly ApplicationDbContext _context;

        public ResignationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ResignationRequest>> GetAllAsync()
        {
            return await _context.ResignationRequests
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task<ResignationRequest?> GetByIdAsync(int id)
        {
            return await _context.ResignationRequests.FindAsync(id);
        }

        public async Task<IEnumerable<ResignationRequest>> GetByEmployeeIdAsync(string employeeId)
        {
            return await _context.ResignationRequests
                .Where(r => r.EmployeeId == employeeId)
                .ToListAsync();
        }

        public async Task<ResignationRequest> CreateAsync(ResignationRequest request)
        {
            _context.ResignationRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<ResignationRequest> UpdateAsync(ResignationRequest request)
        {
            request.UpdatedAt = DateTime.UtcNow;
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _context.ResignationRequests.FindAsync(id);
            if (request == null)
                return false;

            _context.ResignationRequests.Remove(request);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ResignationRequest>> GetByStatusAsync(string status)
        {
            return await _context.ResignationRequests
                .Where(r => r.Status == status)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task AddApprovalAsync(ResignationApproval approval)
        {
            _context.ResignationApprovals.Add(approval);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<ResignationApproval>> GetApprovalsAsync(int resignationRequestId)
        {
            return await _context.ResignationApprovals
                .Where(a => a.ResignationRequestId == resignationRequestId)
                .OrderBy(a => a.DecidedAt)
                .ToListAsync();
        }
    }
} 